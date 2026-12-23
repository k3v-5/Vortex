using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using FluentAssertions;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Vortex.Application.Dtos;
using Vortex.Application.Features.FleetMaster.DTOs;
using Vortex.Application.Features.Treasury.DTOs;
using Vortex.Application.Tenancy;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;
using Vortex.PacEmulator.Contracts;
using Xunit;

namespace Vortex.Tests.Features;

public class SubLotD01148CafeteriaFuelAndTrialBalanceTests
{
    private static VortexDbContext CreateDb(string prefix) =>
        new(new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase($"{prefix}_{Guid.NewGuid():N}")
            .Options);

    private static FleetMasterService CreateFleetService(VortexDbContext db, int companyId = 1)
    {
        var tenantMock = new Mock<ITenantContext>();
        tenantMock.SetupGet(x => x.CurrentCompanyId).Returns(companyId);
        tenantMock.SetupGet(x => x.CurrentUser).Returns("tester");

        return new FleetMasterService(
            db,
            new Mock<ITenantPolicyProvider>().Object,
            tenantMock.Object,
            NullLogger<FleetMasterService>.Instance,
            new Mock<IValidator<CreateUnitRequest>>().Object,
            new Mock<IValidator<UpdateUnitRequest>>().Object,
            new Mock<IValidator<CreateCompanyRequest>>().Object,
            new Mock<IValidator<UpdateCompanyRequest>>().Object);
    }

    private static FuelDieselService CreateFuelService(VortexDbContext db, int companyId = 1)
    {
        var tenantMock = new Mock<ITenantContext>();
        tenantMock.SetupGet(x => x.CurrentCompanyId).Returns(companyId);
        tenantMock.SetupGet(x => x.CurrentUser).Returns("tester");

        return new FuelDieselService(db, tenantMock.Object, new Mock<ITenantPolicyProvider>().Object);
    }

    private static TreasuryService CreateTreasuryService(VortexDbContext db, int companyId = 1)
    {
        var tenantMock = new Mock<ITenantContext>();
        tenantMock.SetupGet(x => x.CurrentCompanyId).Returns(companyId);
        tenantMock.SetupGet(x => x.CurrentUser).Returns("tester");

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
    public async Task L772_CafeteriaTickets_ShouldEnforceDdMmYyyyAndHhMmFormatsOnBatchConfirm()
    {
        await using var db = CreateDb("D01148_Cafeteria");
        var service = CreateFleetService(db);

        var ticket = await service.UpsertCafeteriaTicketLegacyAsync(
            new UpsertCafeteriaTicketLegacyRequest(1, "COM-001", "Pedro Martinez", DateTime.UtcNow, 85m, "tester"));
        ticket.IsSuccess.Should().BeTrue();

        var badDate = await service.ConfirmCafeteriaTicketsBatchLegacyAsync(
            new ConfirmCafeteriaTicketsBatchLegacyRequest(1, new List<int> { ticket.Value!.Id }, "2026-11-21", "14:30", "tester"));
        badDate.IsSuccess.Should().BeFalse();
        badDate.ErrorCode.Should().Be("INVALID_DATE_FORMAT");
        badDate.Error.Should().Contain("dd/MM/yyyy");

        var badTime = await service.ConfirmCafeteriaTicketsBatchLegacyAsync(
            new ConfirmCafeteriaTicketsBatchLegacyRequest(1, new List<int> { ticket.Value.Id }, "21/11/2026", "25:99", "tester"));
        badTime.IsSuccess.Should().BeFalse();
        badTime.ErrorCode.Should().Be("INVALID_TIME_FORMAT");
        badTime.Error.Should().Contain("HH:mm");

        var confirmed = await service.ConfirmCafeteriaTicketsBatchLegacyAsync(
            new ConfirmCafeteriaTicketsBatchLegacyRequest(1, new List<int> { ticket.Value.Id }, "21/11/2026", "14:35", "comedor_admin"));
        confirmed.IsSuccess.Should().BeTrue();
        confirmed.Value.Should().ContainSingle(x => x.IsConfirmed && x.ConfirmedBy == "comedor_admin");
    }

    [Fact]
    public async Task L774_SelfConsumptionFuelTransfers_ShouldConfirmRejectAndBlockReprocessing()
    {
        await using var db = CreateDb("D01148_SelfFuel");
        var service = CreateFuelService(db);

        var req1 = await service.UpsertSelfConsumptionFuelTransferLegacyAsync(
            new UpsertSelfConsumptionFuelTransferLegacyRequest(1, "SOL-AUTO-1", 1, 5, "Patio Queretaro", 5000m, DateTime.UtcNow, "tester"));
        var req2 = await service.UpsertSelfConsumptionFuelTransferLegacyAsync(
            new UpsertSelfConsumptionFuelTransferLegacyRequest(1, "SOL-AUTO-2", 1, 6, "Patio Leon", 3000m, DateTime.UtcNow, "tester"));

        var confirmed = await service.ConfirmSelfConsumptionFuelTransferLegacyAsync(
            new ConfirmSelfConsumptionFuelTransferLegacyRequest(1, req1.Value!.Id, 4980m, DateTime.UtcNow, "jefe_diesel"));
        confirmed.IsSuccess.Should().BeTrue();
        confirmed.Value!.Status.Should().Be("CONFIRMADO");

        var duplicateConfirm = await service.ConfirmSelfConsumptionFuelTransferLegacyAsync(
            new ConfirmSelfConsumptionFuelTransferLegacyRequest(1, req1.Value.Id, 4980m, DateTime.UtcNow, "jefe_diesel"));
        duplicateConfirm.IsSuccess.Should().BeFalse();
        duplicateConfirm.ErrorCode.Should().Be("ALREADY_PROCESSED");

        var rejected = await service.RejectSelfConsumptionFuelTransferLegacyAsync(
            new RejectSelfConsumptionFuelTransferLegacyRequest(1, req2.Value!.Id, "jefe_diesel"));
        rejected.IsSuccess.Should().BeTrue();
        rejected.Value!.Status.Should().Be("RECHAZADO");
    }

    [Fact]
    public async Task L775_ElectronicAccountingTrialBalance_ShouldBlockExportWhenMissingSatGroupingCodeAndFormatSatFileName()
    {
        await using var db = CreateDb("D01148_Balanza");
        var service = CreateTreasuryService(db);

        // Account 1 with SAT code, Account 2 without SAT code
        await service.UpsertElectronicAccountingTrialBalanceLineLegacyAsync(
            new UpsertElectronicAccountingTrialBalanceLineLegacyRequest(1, 202611, 2026, 11, "VTX850101AAA", "N", "102-001", "Bancos Nacionales", "102.01", 1, 10000m, 5000m, 2000m, "tester"));
        await service.UpsertElectronicAccountingTrialBalanceLineLegacyAsync(
            new UpsertElectronicAccountingTrialBalanceLineLegacyRequest(1, 202611, 2026, 11, "VTX850101AAA", "N", "105-099", "Clientes Diversos", null, 1, 4000m, 1000m, 500m, "tester"));

        var blocked = await service.GenerateElectronicAccountingTrialBalanceFileLegacyAsync(
            new GenerateElectronicAccountingTrialBalanceFileLegacyRequest(1, 202611, "N", "XML", null, "contador"));
        blocked.IsSuccess.Should().BeFalse();
        blocked.ErrorCode.Should().Be("MISSING_SAT_GROUPING_CODE");
        blocked.Error.Should().Be("se encontraron 1 Cuentas sin Código agrupador de cuentas del SAT.");

        var missingList = await service.ListElectronicAccountingTrialBalanceLinesLegacyAsync(1, 202611, null, true);
        missingList.Value.Should().ContainSingle(x => x.AccountNumber == "105-099");

        // Fix missing SAT grouping code and generate official SAT XML filename {RFC}{Ano}{Mes:00}B{TipoEnvio}.xml
        await service.UpsertElectronicAccountingTrialBalanceLineLegacyAsync(
            new UpsertElectronicAccountingTrialBalanceLineLegacyRequest(1, 202611, 2026, 11, "VTX850101AAA", "N", "105-099", "Clientes Diversos", "105.01", 1, 4000m, 1000m, 500m, "contador"));

        var generated = await service.GenerateElectronicAccountingTrialBalanceFileLegacyAsync(
            new GenerateElectronicAccountingTrialBalanceFileLegacyRequest(1, 202611, "N", "XML", null, "contador"));
        generated.IsSuccess.Should().BeTrue();
        generated.Value!.FileName.Should().Be("VTX850101AAA202611BN.xml");
        generated.Value.TotalDebit.Should().Be(6000m);
        generated.Value.TotalCredit.Should().Be(2500m);
    }
}
