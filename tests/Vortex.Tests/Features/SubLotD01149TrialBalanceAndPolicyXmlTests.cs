using System;
using System.Threading.Tasks;
using FluentAssertions;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Vortex.Application.Dtos;
using Vortex.Application.Features.Treasury.DTOs;
using Vortex.Application.Tenancy;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;
using Vortex.PacEmulator.Contracts;
using Xunit;

namespace Vortex.Tests.Features;

public class SubLotD01149TrialBalanceAndPolicyXmlTests
{
    private static TreasuryService CreateService(VortexDbContext db, int companyId = 1)
    {
        var tenantMock = new Mock<ITenantContext>();
        tenantMock.SetupGet(x => x.CurrentCompanyId).Returns(companyId);
        tenantMock.SetupGet(x => x.CurrentUser).Returns("contador");

        return new TreasuryService(
            db,
            new Mock<ITenantPolicyProvider>().Object,
            tenantMock.Object,
            new Mock<IPacTimbradoService>().Object,
            NullLogger<TreasuryService>.Instance,
            new Mock<IValidator<CreateBankAccountRequest>>().Object,
            new Mock<IValidator<CreateBankMovementRequest>>().Object,
            new Mock<IValidator<ReconcileBankMovementRequest>>().Object,
            new Mock<IValidator<CreatePaymentComplementRequest>>().Object);
    }

    [Fact]
    public async Task L776_TrialBalanceXml_ShouldPersistXmlPayloadAndEnforceSatCodeCheck()
    {
        var options = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase($"D01149_BalXml_{Guid.NewGuid():N}")
            .Options;
        await using var db = new VortexDbContext(options);
        var service = CreateService(db);

        var period = await service.UpsertElectronicAccountingFiscalPeriodLegacyAsync(
            new UpsertElectronicAccountingFiscalPeriodLegacyRequest(
                1, 2026, 11,
                new DateTime(2026, 11, 1, 0, 0, 0, DateTimeKind.Utc),
                new DateTime(2026, 11, 30, 0, 0, 0, DateTimeKind.Utc),
                "VTX850101AAA", "1.3", false, "contador"));

        await service.UpsertElectronicAccountingTrialBalanceLineLegacyAsync(
            new UpsertElectronicAccountingTrialBalanceLineLegacyRequest(
                1, period.Value!.Id, 2026, 11, "VTX850101AAA", "N", "102-001", "Bancos", "102.01", 1, 5000m, 2500m, 1000m, "contador"));

        var xml = await service.GenerateAndSaveTrialBalanceXmlLegacyAsync(
            new GenerateAndSaveTrialBalanceXmlLegacyRequest(1, period.Value.Id, "N", "XML", null, "contador"));
        xml.IsSuccess.Should().BeTrue();
        xml.Value!.FileName.Should().Be("VTX850101AAA202611BN.xml");
        xml.Value.XmlPayload.Should().Contain("BCE:Balanza").And.Contain("102-001");

        var persisted = await service.ListElectronicAccountingTrialBalanceXmlsLegacyAsync(1, period.Value.Id);
        persisted.Value.Should().ContainSingle(x => x.Id == xml.Value.Id);
    }

    [Fact]
    public async Task L780AndL781_PolicyXml_ShouldEnforceOrderAndProcessNumbersAndGeneratePlXml()
    {
        var options = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase($"D01149_PolXml_{Guid.NewGuid():N}")
            .Options;
        await using var db = new VortexDbContext(options);
        var service = CreateService(db);

        var period = await service.UpsertElectronicAccountingFiscalPeriodLegacyAsync(
            new UpsertElectronicAccountingFiscalPeriodLegacyRequest(
                1, 2026, 11,
                new DateTime(2026, 11, 1, 0, 0, 0, DateTimeKind.Utc),
                new DateTime(2026, 11, 30, 0, 0, 0, DateTimeKind.Utc),
                "VTX850101AAA", "1.3", false, "contador"));

        // AF requires NumOrden
        var missingOrder = await service.UpsertElectronicAccountingPolicyHeaderLegacyAsync(
            new UpsertElectronicAccountingPolicyHeaderLegacyRequest(1, period.Value!.Id, "AF", "", null, "contador"));
        missingOrder.IsSuccess.Should().BeFalse();
        missingOrder.Error.Should().Be("Num. Orden es requerido.");

        // DE requires NumTramite
        var missingProcess = await service.UpsertElectronicAccountingPolicyHeaderLegacyAsync(
            new UpsertElectronicAccountingPolicyHeaderLegacyRequest(1, period.Value.Id, "DE", null, "", "contador"));
        missingProcess.IsSuccess.Should().BeFalse();
        missingProcess.Error.Should().Be("Num. Tramite es requerido.");

        // Valid AF header + entries + XML generation
        var header = await service.UpsertElectronicAccountingPolicyHeaderLegacyAsync(
            new UpsertElectronicAccountingPolicyHeaderLegacyRequest(1, period.Value.Id, "AF", "ABC6987654/26", null, "contador"));
        header.IsSuccess.Should().BeTrue();

        await service.AddElectronicAccountingPolicyEntryLegacyAsync(
            new AddElectronicAccountingPolicyEntryLegacyRequest(1, header.Value!.Id, "POL-001", DateTime.UtcNow, "Pago Proveedor", "201-001", "Proveedores", 1500m, 0m, "UUID-1", "contador"));
        await service.AddElectronicAccountingPolicyEntryLegacyAsync(
            new AddElectronicAccountingPolicyEntryLegacyRequest(1, header.Value.Id, "POL-001", DateTime.UtcNow, "Pago Proveedor", "102-001", "Bancos", 0m, 1500m, "UUID-1", "contador"));

        var xml = await service.GenerateAndSaveElectronicAccountingPolicyXmlLegacyAsync(
            new GenerateElectronicAccountingPolicyXmlLegacyRequest(1, header.Value.Id, "contador"));
        xml.IsSuccess.Should().BeTrue();
        xml.Value!.FileName.Should().Be("VTX850101AAA202611PL.xml");
        xml.Value.TotalDebit.Should().Be(1500m);
        xml.Value.TotalCredit.Should().Be(1500m);
        xml.Value.XmlPayload.Should().Contain("PLZ:Polizas").And.Contain("NumOrden=\"ABC6987654/26\"");
    }
}
