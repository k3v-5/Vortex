using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using Moq;
using Vortex.Application.Features.Authorization;
using Vortex.Application.Features.Identity.DTOs;
using Vortex.Application.Features.ScreenControl.DTOs;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services.ScreenControl;
using Xunit;

namespace Vortex.Tests.ScreenControl;

public class RagKnowledgeServiceTests
{
    private static VortexDbContext CreateDbContext()
    {
        var options = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        return new VortexDbContext(options);
    }

    private static (ScreenControlService ControlSvc, RagKnowledgeService RagSvc) CreateServices(
        VortexDbContext db,
        IPermissionService? permissionService = null)
    {
        var perm = permissionService ?? new Mock<IPermissionService>().Object;
        var cache = new MemoryCache(new MemoryCacheOptions());
        var control = new ScreenControlService(db, perm, cache);
        var rag = new RagKnowledgeService(
            db,
            perm,
            control,
            new DeterministicLocalEmbeddingProvider(),
            new PiiRedactionGuard());
        return (control, rag);
    }

    [Fact]
    public void PiiRedactionGuard_ShouldMaskMexicanTaxIdsClabeEmailsAndTokens()
    {
        var guard = new PiiRedactionGuard();
        string raw = "Cliente RFC XAXX010101000 CURP ABCD850101HDFRRL09 CLABE 012180001234567890 correo admin@vortex.mx token eyJhbGciOiJIUzI1NiJ9.eyJzdWIiOiIxIn0.sig1234";

        var result = guard.Redact(raw);

        result.RedactionCount.Should().BeGreaterThanOrEqualTo(5);
        result.RedactedText.Should().Contain("[RFC_REDACTADO]");
        result.RedactedText.Should().Contain("[CURP_REDACTADA]");
        result.RedactedText.Should().Contain("[CLABE_REDACTADA]");
        result.RedactedText.Should().Contain("[CORREO_REDACTADO]");
        result.RedactedText.Should().Contain("[TOKEN_REDACTADO]");
        result.RedactedText.Should().NotContain("XAXX010101000");
        result.RedactedText.Should().NotContain("012180001234567890");
    }

    [Fact]
    public async Task ReindexAsync_ShouldSeedAll26ScreensAndSkipUnchangedChunksOnSecondRun()
    {
        await using var db = CreateDbContext();
        var seeder = new DataSeederService(db);
        await seeder.SeedCoreAsync();

        var (_, rag) = CreateServices(db);
        var status = await rag.GetIndexStatusAsync(companyId: 1);
        status.IsSuccess.Should().BeTrue();
        status.Value.TotalActiveChunks.Should().BeGreaterThan(150);
        status.Value.ManifestChunks.Should().BeGreaterThan(100);

        // Second incremental re-index with zero changes -> inserted=0, updated=0, unchanged>150
        var run2 = await rag.ReindexAsync(0, "admin");
        run2.IsSuccess.Should().BeTrue();
        run2.Value.ChunksInserted.Should().Be(0);
        run2.Value.ChunksUpdated.Should().Be(0);
        run2.Value.ChunksUnchanged.Should().Be(status.Value.TotalActiveChunks);
    }

    [Fact]
    public async Task SearchAsync_ShouldIsolateTenantSpecificKnowledgeBetweenCompanies()
    {
        await using var db = CreateDbContext();
        var seeder = new DataSeederService(db);
        await seeder.SeedCoreAsync();

        const int tenantOneId = 1;
        const int tenantTwoId = 2;

        // Confidential tenant-only entry with synthetic keyword
        db.ScreenKnowledgeEntries.Add(new ScreenKnowledgeEntry
        {
            CompanyId = tenantOneId,
            ScreenKey = "Fleet.AssignmentOrderBrowser",
            Domain = "Fleet",
            TopicCode = "CO1_SECRET_BONO_QUIMICO",
            QuestionPattern = "Regla secreta bono químico Empresa 1",
            OfficialGuidanceEn = "Token exclusivo ALPHA_TENANT_UNO_9981 para despachos especiales de Empresa 1.",
            IsCompanyVerifiedOverride = true,
            IsActive = true,
            CreatedBy = "admin"
        });
        await db.SaveChangesAsync();

        var (_, rag) = CreateServices(db);
        var reindex1 = await rag.ReindexAsync(tenantOneId, "admin");
        reindex1.IsSuccess.Should().BeTrue();
        reindex1.Value.ChunksInserted.Should().Be(1);

        var co1Res = await rag.SearchAsync(1, tenantOneId, new RagSearchRequest("ALPHA_TENANT_UNO_9981 bono químico", TopK: 5), isSuperAdmin: true, roles: ["SUPER_ADMIN"]);
        co1Res.IsSuccess.Should().BeTrue();
        co1Res.Value.Hits.Should().Contain(h => h.CompanyId == tenantOneId && h.SourceKey == "CO1_SECRET_BONO_QUIMICO");

        var co2Res = await rag.SearchAsync(1, tenantTwoId, new RagSearchRequest("ALPHA_TENANT_UNO_9981 bono químico", TopK: 5), isSuperAdmin: true, roles: ["SUPER_ADMIN"]);
        co2Res.IsSuccess.Should().BeTrue();
        co2Res.Value.Hits.Should().NotContain(h => h.SourceKey == "CO1_SECRET_BONO_QUIMICO");
    }

    [Fact]
    public async Task SearchAsync_ShouldEnforceRbacViewAndUserSensitivityPreFilteringBeforeScoring()
    {
        await using var db = CreateDbContext();
        var seeder = new DataSeederService(db);
        await seeder.SeedCoreAsync();

        // Allow OPERADOR view on Payroll.EmployeeBrowser ONLY (floor lowered to INTERNAL in test); DENY Billing.CfdiInvoiceBrowser
        var empManifest = await db.ScreenManifests.FirstAsync(m => m.ScreenKey == "Payroll.EmployeeBrowser");
        empManifest.MinSensitivityLevel = ScreenSensitivityLevels.Internal;
        await db.SaveChangesAsync();

        var matrix = new PermissionMatrixDto
        {
            UserId = 50,
            CompanyId = 1,
            Screens = new Dictionary<string, PermissionMatrixDto>(StringComparer.OrdinalIgnoreCase)
            {
                ["Payroll.EmployeeBrowser"] = new PermissionMatrixDto { CanView = true, CanCreate = true, CanUpdate = true }
            }
        };

        var permMock = new Mock<IPermissionService>();
        permMock.Setup(p => p.GetUserPermissionsAsync(50, 1, It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<PermissionMatrixDto>.Success(matrix));

        var (_, rag) = CreateServices(db, permMock.Object);
        await rag.ReindexAsync(0, "admin");

        // Search for restricted/PII/unpermitted terms: RFC/CSD (Billing) + CURP/NSS/CLABE/salario (Payroll PII/RESTRICTED)
        var res = await rag.SearchAsync(
            userId: 50,
            companyId: 1,
            new RagSearchRequest("CURP NSS CLABE salario CSD timbre XAXX010101000", TopK: 15),
            isSuperAdmin: false,
            roles: ["OPERADOR"]);

        res.IsSuccess.Should().BeTrue();
        res.Value.CallerSensitivityLevel.Should().Be("INTERNAL");
        res.Value.SanitizedQuery.Should().Contain("[RFC_REDACTADO]");
        res.Value.FilteredOutBySecurityCount.Should().BeGreaterThan(100);
        res.Value.Hits.Should().OnlyContain(h => h.ScreenKey == "Payroll.EmployeeBrowser");
        res.Value.Hits.Should().OnlyContain(h =>
            h.SensitivityLevel == ScreenSensitivityLevels.Public ||
            h.SensitivityLevel == ScreenSensitivityLevels.Internal);
        res.Value.Hits.Should().NotContain(h => h.SourceKey == "curp" || h.SourceKey == "nss" || h.SourceKey == "bankAccount" || h.SourceKey == "dailyWage");
    }

    [Fact]
    public async Task SearchAsync_WhenRagFeatureFlagDisabled_ShouldReturnFeatureDisabled()
    {
        await using var db = CreateDbContext();
        var seeder = new DataSeederService(db);
        await seeder.SeedCoreAsync();

        var (control, rag) = CreateServices(db);
        await control.UpsertFlagAsync(
            1,
            "Copilot.RagEnabled",
            new UpsertTenantFeatureFlagRequest(false, "false", "TENANT", null, null, null),
            "admin");

        var blocked = await rag.SearchAsync(10, 1, new RagSearchRequest("licencia federal"), isSuperAdmin: false, roles: ["OPERADOR"]);
        blocked.IsFailure.Should().BeTrue();
        blocked.ErrorCode.Should().Be("FEATURE_DISABLED");
    }
}
