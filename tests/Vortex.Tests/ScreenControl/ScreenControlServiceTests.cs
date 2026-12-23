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

public class ScreenControlServiceTests
{
    private static VortexDbContext CreateDbContext()
    {
        var options = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        return new VortexDbContext(options);
    }

    private static ScreenControlService CreateService(VortexDbContext db, IPermissionService? permissionService = null)
    {
        var perm = permissionService ?? new Mock<IPermissionService>().Object;
        var cache = new MemoryCache(new MemoryCacheOptions());
        return new ScreenControlService(db, perm, cache);
    }

    [Fact]
    public async Task Seeder_ShouldPopulateAll201ActiveManifestsAndDefaultHybridFlags()
    {
        await using var db = CreateDbContext();
        var seeder = new DataSeederService(db);

        await seeder.SeedCoreAsync();

        var service = CreateService(db);
        var summaries = await service.GetAllManifestSummariesAsync(companyId: 1);
        summaries.IsSuccess.Should().BeTrue();
        summaries.Value.Should().HaveCount(201);
        summaries.Value.Should().Contain(x => x.ScreenKey == "Fleet.AssignmentOrderBrowser");
        summaries.Value.Should().Contain(x => x.ScreenKey == "Fleet.BordercrossingtransferManagement");
        summaries.Value.Should().Contain(x => x.ScreenKey == "Billing.CfdiInvoiceBrowser");
        summaries.Value.Should().Contain(x => x.ScreenKey == "Payroll.EmployeeBrowser");
        summaries.Value.Should().Contain(x => x.ScreenKey == "Master.TenantBusinessRuleBrowser");
        summaries.Value.Should().OnlyContain(x => x.FieldCount > 0 && x.ActionCount > 0 && x.RuleCount > 0);

        var flagsResult = await service.GetEffectiveFlagsAsync(companyId: 1);
        flagsResult.IsSuccess.Should().BeTrue();
        flagsResult.Value.LlmMode.Should().Be("LOCAL_LLM");
        flagsResult.Value.RagEnabled.Should().BeTrue();
        flagsResult.Value.UiFocusEnabled.Should().BeTrue();
        flagsResult.Value.VisualGuidesEnabled.Should().BeTrue();
        flagsResult.Value.AllowRecordLevelLookup.Should().BeTrue();
        flagsResult.Value.PiiMaskingRequired.Should().BeTrue();
    }

    [Fact]
    public async Task TenantFeatureFlagOverride_ShouldIsolatePerCompanyAndRevertOnDelete()
    {
        await using var db = CreateDbContext();
        var seeder = new DataSeederService(db);
        await seeder.SeedCoreAsync();

        var service = CreateService(db);

        // Override only Company 1 to CLOUD_HYBRID
        var upsert = await service.UpsertFlagAsync(
            targetCompanyId: 1,
            flagKey: "Copilot.LlmMode",
            new UpsertTenantFeatureFlagRequest(true, "CLOUD_HYBRID", "TENANT", null, null, null),
            actorUsername: "admin");

        upsert.IsSuccess.Should().BeTrue();
        upsert.Value.EffectiveScope.Should().Be("TENANT_OVERRIDE");
        upsert.Value.EffectiveValue.Should().Be("CLOUD_HYBRID");

        var company1Flags = await service.GetEffectiveFlagsAsync(companyId: 1);
        var company2Flags = await service.GetEffectiveFlagsAsync(companyId: 2);

        company1Flags.Value.LlmMode.Should().Be("CLOUD_HYBRID");
        company2Flags.Value.LlmMode.Should().Be("LOCAL_LLM");

        // Remove Company 1 override -> reverts to Global LOCAL_LLM
        var deleteRes = await service.DeleteTenantFlagOverrideAsync(companyId: 1, flagKey: "Copilot.LlmMode", actorUsername: "admin");
        deleteRes.IsSuccess.Should().BeTrue();

        var company1AfterRevert = await service.GetEffectiveFlagsAsync(companyId: 1);
        company1AfterRevert.Value.LlmMode.Should().Be("LOCAL_LLM");
    }

    [Fact]
    public async Task GetEffectiveManifestForUser_WhenRbacViewDenied_ShouldReturnAuth403()
    {
        await using var db = CreateDbContext();
        var seeder = new DataSeederService(db);
        await seeder.SeedCoreAsync();

        var permMock = new Mock<IPermissionService>();
        permMock.Setup(p => p.HasPermissionAsync(42, 1, "Billing.CfdiInvoiceBrowser", "view", It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<bool>.Success(false));

        var service = CreateService(db, permMock.Object);

        var result = await service.GetEffectiveManifestForUserAsync(
            userId: 42,
            companyId: 1,
            screenKey: "Billing.CfdiInvoiceBrowser",
            isSuperAdmin: false,
            roles: ["OPERADOR"]);

        result.IsFailure.Should().BeTrue();
        result.ErrorCode.Should().Be("AUTH-403");
    }

    [Fact]
    public async Task GetEffectiveManifestForUser_ShouldFilterFieldsStrictlyByCallerSensitivityLevel()
    {
        await using var db = CreateDbContext();
        var seeder = new DataSeederService(db);
        await seeder.SeedCoreAsync();

        const string screenKey = "Payroll.EmployeeBrowser";
        // Lower floor temporarily on test copy so we can observe field-level filtering cleanly on the 4 tiers
        var empManifest = await db.ScreenManifests.FirstAsync(m => m.ScreenKey == screenKey);
        empManifest.MinSensitivityLevel = ScreenSensitivityLevels.Internal;
        await db.SaveChangesAsync();

        var matrix = new PermissionMatrixDto
        {
            UserId = 10,
            CompanyId = 1,
            Screens = new Dictionary<string, PermissionMatrixDto>(StringComparer.OrdinalIgnoreCase)
            {
                [screenKey] = new PermissionMatrixDto
                {
                    CanView = true,
                    CanCreate = true,
                    CanUpdate = true,
                    CanExecute = false
                }
            }
        };

        var permMock = new Mock<IPermissionService>();
        permMock.Setup(p => p.HasPermissionAsync(10, 1, screenKey, "view", It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<bool>.Success(true));
        permMock.Setup(p => p.GetUserPermissionsAsync(10, 1, It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<PermissionMatrixDto>.Success(matrix));

        var service = CreateService(db, permMock.Object);

        // 1. Standard Operator -> INTERNAL (gets employeeNumber, fullName; excludes CURP/NSS PII + dailyWage/clabe RESTRICTED)
        var internalRes = await service.GetEffectiveManifestForUserAsync(
            userId: 10, companyId: 1, screenKey, isSuperAdmin: false, roles: ["OPERADOR"]);
        internalRes.IsSuccess.Should().BeTrue();
        internalRes.Value.CallerSensitivityLevel.Should().Be("INTERNAL");
        internalRes.Value.FilteredOutFieldCount.Should().Be(4);
        internalRes.Value.Fields.Select(f => f.FieldKey).Should().NotContain(new[] { "curp", "nss", "dailyWage", "bankAccount" });

        // 2. HR Manager -> PII (gets INTERNAL + CURP/NSS; still excludes dailyWage/clabe RESTRICTED)
        var piiRes = await service.GetEffectiveManifestForUserAsync(
            userId: 10, companyId: 1, screenKey, isSuperAdmin: false, roles: ["GERENTE_RH"]);
        piiRes.IsSuccess.Should().BeTrue();
        piiRes.Value.CallerSensitivityLevel.Should().Be("PII");
        piiRes.Value.FilteredOutFieldCount.Should().Be(2);
        piiRes.Value.Fields.Select(f => f.FieldKey).Should().Contain(new[] { "curp", "nss" });
        piiRes.Value.Fields.Select(f => f.FieldKey).Should().NotContain(new[] { "dailyWage", "bankAccount" });

        // 3. SuperAdmin -> RESTRICTED (receives all 6 fields)
        var adminRes = await service.GetEffectiveManifestForUserAsync(
            userId: 10, companyId: 1, screenKey, isSuperAdmin: true, roles: ["SUPER_ADMIN"]);
        adminRes.IsSuccess.Should().BeTrue();
        adminRes.Value.CallerSensitivityLevel.Should().Be("RESTRICTED");
        adminRes.Value.FilteredOutFieldCount.Should().Be(0);
        adminRes.Value.Fields.Should().HaveCount(6);
    }

    [Fact]
    public async Task CompanyBusinessRuleOverride_ShouldReplaceGlobalRuleOnlyForTargetCompany()
    {
        await using var db = CreateDbContext();
        var seeder = new DataSeederService(db);
        await seeder.SeedCoreAsync();

        var service = CreateService(db);
        const string screenKey = "Fleet.AssignmentOrderBrowser";
        var detail = await service.GetManifestDetailForAdminAsync(companyId: 1, screenKey);
        detail.IsSuccess.Should().BeTrue();

        var d = detail.Value;
        var overrideRequest = new UpsertScreenManifestRequest(
            d.MenuNodeId,
            d.ModuleCode,
            d.RoutePath,
            d.TitleEs,
            d.TitleEn,
            d.PurposeEs,
            d.PurposeEn,
            d.RequiredPermission,
            d.MinSensitivityLevel,
            "1.0.1",
            true,
            null,
            null,
            [
                new UpsertScreenRuleBindingItem(
                    "FLEET_DISP_LICENSE",
                    "Vigencia Licencia Empresa 1 (Estricto)",
                    "Strict Federal License Policy Co.1",
                    "Regla específica de la Empresa 1 con tolerancia cero.",
                    "Zero tolerance rule for Company 1.",
                    "Licencia bloqueada por política interna de Empresa 1.",
                    null,
                    true)
            ]);

        var updated = await service.UpsertManifestAsync(companyId: 1, screenKey, overrideRequest, "admin");
        updated.IsSuccess.Should().BeTrue();

        var co1 = await service.GetManifestDetailForAdminAsync(companyId: 1, screenKey);
        var co2 = await service.GetManifestDetailForAdminAsync(companyId: 2, screenKey);

        co1.Value.BusinessRules.Single(r => r.RuleKey == "FLEET_DISP_LICENSE").IsCompanyOverride.Should().BeTrue();
        co1.Value.BusinessRules.Single(r => r.RuleKey == "FLEET_DISP_LICENSE").FriendlyTitleEs.Should().Contain("Empresa 1");

        co2.Value.BusinessRules.Single(r => r.RuleKey == "FLEET_DISP_LICENSE").IsCompanyOverride.Should().BeFalse();
        co2.Value.BusinessRules.Single(r => r.RuleKey == "FLEET_DISP_LICENSE").FriendlyTitleEs.Should().Be("Vigencia de Licencia Federal");
    }

    [Fact]
    public async Task GetEffectiveManifestForUser_ExtendedScreenShouldInheritParentMenuNodePermission()
    {
        await using var db = CreateDbContext();
        var seeder = new DataSeederService(db);
        await seeder.SeedCoreAsync();

        const string extendedFleetScreen = "Fleet.BordercrossingtransferManagement";
        const string extendedBillingScreen = "Billing.AdvancedBillingCfdiManagement";

        var matrix = new PermissionMatrixDto
        {
            UserId = 77,
            CompanyId = 1,
            Nodes = new Dictionary<int, PermissionMatrixDto>
            {
                [111] = new PermissionMatrixDto { CanView = true, CanCreate = true }
            }
        };

        var permMock = new Mock<IPermissionService>();
        permMock.Setup(p => p.HasPermissionAsync(77, 1, It.IsAny<string>(), "view", It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<bool>.Success(false));
        permMock.Setup(p => p.GetUserPermissionsAsync(77, 1, It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<PermissionMatrixDto>.Success(matrix));

        var service = CreateService(db, permMock.Object);

        var allowed = await service.GetEffectiveManifestForUserAsync(77, 1, extendedFleetScreen, false, ["OPERADOR"]);
        allowed.IsSuccess.Should().BeTrue();
        allowed.Value.ScreenKey.Should().Be(extendedFleetScreen);

        var deniedBilling = await service.GetEffectiveManifestForUserAsync(77, 1, extendedBillingScreen, false, ["OPERADOR"]);
        deniedBilling.IsFailure.Should().BeTrue();
        deniedBilling.ErrorCode.Should().Be("AUTH-403");
    }
}
