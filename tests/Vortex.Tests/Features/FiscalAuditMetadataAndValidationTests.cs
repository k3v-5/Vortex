using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Vortex.Application.Dtos;
using Vortex.Application.Validators;
using Vortex.Domain.Entities;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace Vortex.Tests.Features;

public class FiscalAuditMetadataAndValidationTests : FiscalAuditTestBase
{
    [Fact]
    public async Task CreateDownloadRequest_WithValidDates_ShouldPersistSuccessfully()
    {
        var (context, service, _) = CreateTestEnvironment(1);
        var cmd = new CreateSatDownloadRequestCommand(
            1,
            "METADATA",
            "RECIBIDOS",
            new DateTime(2026, 10, 1, 0, 0, 0, DateTimeKind.Utc),
            new DateTime(2026, 10, 31, 23, 59, 59, DateTimeKind.Utc),
            null,
            "VTX901201XX1",
            "AUDITOR"
        );

        var result = await service.CreateDownloadRequestAsync(cmd);

        result.IsSuccess.Should().BeTrue();
        result.Value.RequestSatId.Should().NotBeNullOrEmpty();
        result.Value.Status.Should().Be("SOLICITADA");

        var persisted = await context.SatDownloadRequests.FirstOrDefaultAsync(r => r.Id == result.Value.Id);
        persisted.Should().NotBeNull();
        persisted!.RequestType.Should().Be("METADATA");
    }

    [Fact]
    public async Task ImportMetadataPackage_ShouldUpsertRecords()
    {
        var (context, service, _) = CreateTestEnvironment(1);
        var uuid = Guid.NewGuid().ToString();

        var initialList = new List<MetadataPackageItemDto>
        {
            new(uuid, "AAA010101AAA", "EMISOR 1", "VTX901201XX1", "RECEPTOR 1", "PAC010101000",
                DateTime.UtcNow, DateTime.UtcNow, 1200m, "I", "VIGENTE", null, null, "MXN", "A", "101")
        };

        var import1 = await service.ImportMetadataPackageAsync(new ImportMetadataPackageCommand(1, null, initialList, "TEST_USER"));
        import1.IsSuccess.Should().BeTrue();
        import1.Value.Should().Be(1);

        var updatedList = new List<MetadataPackageItemDto>
        {
            new(uuid, "AAA010101AAA", "EMISOR 1", "VTX901201XX1", "RECEPTOR 1", "PAC010101000",
                DateTime.UtcNow, DateTime.UtcNow, 1200m, "I", "CANCELADO", DateTime.UtcNow, "Cancelado sin aceptación", "MXN", "A", "101")
        };
        var import2 = await service.ImportMetadataPackageAsync(new ImportMetadataPackageCommand(1, null, updatedList, "TEST_USER"));
        import2.IsSuccess.Should().BeTrue();

        const int targetCompanyId = 1;
        var allRecords = await context.SatMetadataRecords.Where(m => m.CompanyId == targetCompanyId).ToListAsync();
        allRecords.Should().ContainSingle();
        allRecords[0].SatStatus.Should().Be("CANCELADO");
    }

    [Fact]
    public async Task RegisterBlacklistRecord_ShouldPersistAndCalculateActiveRisk()
    {
        var (context, service, _) = CreateTestEnvironment(1);
        var rfc = "EFOS990101XX1";

        var cmdPresunto = new RegisterBlacklistRecordCommand(
            rfc,
            "OPERACIONES INEXISTENTES SA",
            "ART_69B_EFOS",
            "PRESUNTO",
            "OF-500-2026-001",
            DateTime.UtcNow,
            null,
            null,
            DateTime.UtcNow,
            DateTime.UtcNow,
            "https://dof.gob.mx/test",
            null,
            "ADMIN"
        );
        var res1 = await service.CreateBlacklistRecordAsync(cmdPresunto);
        res1.IsSuccess.Should().BeTrue();
        res1.Value.IsActiveRisk.Should().BeTrue();

        var cmdDesvirtuado = new RegisterBlacklistRecordCommand(
            rfc,
            "OPERACIONES INEXISTENTES SA",
            "ART_69B_EFOS",
            "DESVIRTUADO",
            "OF-500-2026-001",
            DateTime.UtcNow,
            null,
            null,
            DateTime.UtcNow,
            DateTime.UtcNow,
            "https://dof.gob.mx/test",
            "DICTAMEN-LEGAL-789",
            "ADMIN"
        );
        var res2 = await service.CreateBlacklistRecordAsync(cmdDesvirtuado);
        res2.IsSuccess.Should().BeTrue();
        res2.Value.IsActiveRisk.Should().BeFalse();
        res2.Value.LegalClearanceFileNumber.Should().Be("DICTAMEN-LEGAL-789");
    }

    [Fact]
    public async Task MultiTenant_DataIsolation_SatDownloadRequests_ShouldFilterByCompany()
    {
        var (context, serviceC1, _) = CreateTestEnvironment(companyId: 1);

        context.SatDownloadRequests.Add(new SatDownloadRequest
        {
            CompanyId = 1,
            RequestSatId = "REQ-EMP-1",
            Status = "TERMINADA",
            RequestType = "METADATA",
            Direction = "RECIBIDOS"
        });

        context.SatDownloadRequests.Add(new SatDownloadRequest
        {
            CompanyId = 2,
            RequestSatId = "REQ-EMP-2",
            Status = "TERMINADA",
            RequestType = "METADATA",
            Direction = "RECIBIDOS"
        });

        await context.SaveChangesAsync();

        var c1Requests = await serviceC1.GetDownloadRequestsAsync(1);
        var c2Requests = await serviceC1.GetDownloadRequestsAsync(2);

        c1Requests.Value.Should().ContainSingle(r => r.RequestSatId == "REQ-EMP-1");
        c2Requests.Value.Should().BeEmpty();
    }

    [Fact]
    public void FluentValidation_InvalidRfc_ShouldFailValidation()
    {
        var validator = new CreateSatDownloadRequestValidator();
        var cmd = new CreateSatDownloadRequestCommand(
            1,
            "METADATA",
            "RECIBIDOS",
            DateTime.UtcNow.AddDays(-10),
            DateTime.UtcNow,
            "RFC_INVALIDO_LARGO_12345",
            null,
            "USER"
        );

        var validation = validator.Validate(cmd);

        validation.IsValid.Should().BeFalse();
        validation.Errors.Should().Contain(e => e.PropertyName == "IssuerRfc");
    }

    [Fact]
    public void FluentValidation_InvertedDates_ShouldFailValidation()
    {
        var validator = new CreateSatDownloadRequestValidator();
        var cmd = new CreateSatDownloadRequestCommand(
            1,
            "METADATA",
            "RECIBIDOS",
            DateTime.UtcNow,
            DateTime.UtcNow.AddDays(-5),
            null,
            null,
            "USER"
        );

        var validation = validator.Validate(cmd);

        validation.IsValid.Should().BeFalse();
        validation.Errors.Should().Contain(e => e.PropertyName == "StartDateUtc");
    }
}
