using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using FluentAssertions;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Vortex.Application.Dtos;
using Vortex.Application.Features.AssignmentOrders.DTOs;
using Vortex.Application.Features.FleetMaster.DTOs;
using Vortex.Application.Features.FleetTeams.DTOs;
using Vortex.Application.Features.Settlement.DTOs;
using Vortex.Application.Features.Treasury.DTOs;
using Vortex.Application.Tenancy;
using Vortex.Domain.Entities;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;
using Vortex.Infrastructure.Tenancy;
using Vortex.PacEmulator.Contracts;
using Xunit;

namespace Vortex.Tests.Features;

public class SubLotD01125LegacyParityTests
{
    private const int CompanyOne = 1;
    private const int CompanyTwo = 2;

    private static VortexDbContext CreateDb(string name)
    {
        var opts = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase($"{name}_{Guid.NewGuid()}")
            .Options;
        return new VortexDbContext(opts);
    }

    private static async Task SeedCompaniesAsync(VortexDbContext db)
    {
        db.Companies.AddRange(
            new Company(CompanyOne, "Vortex Transportes Uno SA", "Vortex Uno", "VTU010101AAA", "V1"),
            new Company(CompanyTwo, "Vortex Transportes Dos SA", "Vortex Dos", "VTD020202BBB", "V2"));
        await db.SaveChangesAsync();
    }

    private static ITenantContext CreateTenant(int companyId = CompanyOne)
    {
        var tc = new TenantContext();
        tc.SetTenant(companyId, "qa.d01125");
        return tc;
    }

    private static FleetMasterService CreateFleetMasterService(VortexDbContext db, int companyId = CompanyOne) => new(
        db, Mock.Of<ITenantPolicyProvider>(), CreateTenant(companyId),
        NullLogger<FleetMasterService>.Instance,
        Mock.Of<IValidator<CreateUnitRequest>>(), Mock.Of<IValidator<UpdateUnitRequest>>(),
        Mock.Of<IValidator<CreateCompanyRequest>>(), Mock.Of<IValidator<UpdateCompanyRequest>>()
    );

    private static AssignmentOrderService CreateAssignmentOrderService(VortexDbContext db, int companyId = CompanyOne) => new(
        db, Mock.Of<ITenantPolicyProvider>(), NullLogger<AssignmentOrderService>.Instance
    );

    private static TreasuryService CreateTreasuryService(VortexDbContext db, int companyId = CompanyOne) => new(
        db, Mock.Of<ITenantPolicyProvider>(), CreateTenant(companyId),
        Mock.Of<IPacTimbradoService>(), NullLogger<TreasuryService>.Instance,
        Mock.Of<IValidator<CreateBankAccountRequest>>(), Mock.Of<IValidator<CreateBankMovementRequest>>(),
        Mock.Of<IValidator<ReconcileBankMovementRequest>>(), Mock.Of<IValidator<CreatePaymentComplementRequest>>()
    );

    private static FleetTeamAndCrewService CreateFleetTeamService(VortexDbContext db, int companyId = CompanyOne) => new(
        db, Mock.Of<ITenantPolicyProvider>(), CreateTenant(companyId),
        NullLogger<FleetTeamAndCrewService>.Instance,
        Mock.Of<IValidator<CreateOrUpdateFleetTeamCrewRequest>>(),
        Mock.Of<IValidator<CreateOrUpdateUnitStatusRequest>>(),
        Mock.Of<IValidator<RecordUnitStatusTransitionRequest>>(),
        Mock.Of<IValidator<CreateOrUpdateUnitGroupRequest>>(),
        Mock.Of<IValidator<CreateOrUpdateUnitCategoryRequest>>(),
        Mock.Of<IValidator<CreateOrUpdateForeignUnitRequest>>(),
        Mock.Of<IValidator<RegisterShiftLogRequest>>(),
        Mock.Of<IValidator<ModifyAssignedUnitOrOperatorRequest>>()
    );

    private static SettlementService CreateSettlementService(VortexDbContext db, int companyId = CompanyOne) => new(
        db, Mock.Of<ITenantPolicyProvider>(), CreateTenant(companyId),
        NullLogger<SettlementService>.Instance,
        Mock.Of<IValidator<CreateTripSettlementRequest>>(), Mock.Of<IValidator<AddSettlementExpenseRequest>>(),
        Mock.Of<IValidator<AddSettlementAdvanceRequest>>(), Mock.Of<IValidator<CreateFuelLoadRequest>>()
    );

    [Fact]
    public async Task CargoLashing_SaveAndCycleFactors_FollowsLegacyRules()
    {
        using var db = CreateDb("lashing_test");
        await SeedCompaniesAsync(db);
        var service = CreateFleetMasterService(db);

        var reqDiurno = new SaveCargoLashingAssignmentRequest(
            CompanyId: CompanyOne, AssignmentOrderId: 101, WorkerId: 5, Tipo: "Diurno",
            Diurno: 1.0m, Nocturno: 0m, Cena: true, Foraneo: false, Festivo: true, FechaAmarre: DateTime.UtcNow.Date);

        var saveResult = await service.SaveCargoLashingAssignmentAsync(reqDiurno, "operador1");
        saveResult.IsSuccess.Should().BeTrue();
        saveResult.Value.DiurnoFactor.Should().Be(1.0m);
        saveResult.Value.NocturnoFactor.Should().Be(0m);
        saveResult.Value.HasMealAllowance.Should().BeTrue();
        saveResult.Value.IsHolidayTrip.Should().BeTrue();

        var reqNocturno = reqDiurno with { Tipo = "Nocturno", Diurno = 0m, Nocturno = 1.5m };
        var saveNocturnoResult = await service.SaveCargoLashingAssignmentAsync(reqNocturno, "operador1");
        saveNocturnoResult.IsSuccess.Should().BeTrue();
        saveNocturnoResult.Value.NocturnoFactor.Should().Be(1.5m);
        saveNocturnoResult.Value.DiurnoFactor.Should().Be(0m);

        var query = await service.GetCargoLashingAssignmentsAsync(new CargoLashingAssignmentFilterDto(CompanyId: CompanyOne, IdTrabajador: 5));
        query.IsSuccess.Should().BeTrue();
        query.Value.Should().HaveCount(1);

        var delResult = await service.DeleteCargoLashingAssignmentAsync(101, 5, "admin");
        delResult.IsSuccess.Should().BeTrue();

        var queryAfterDel = await service.GetCargoLashingAssignmentsAsync(new CargoLashingAssignmentFilterDto(CompanyId: CompanyOne, IdTrabajador: 5));
        queryAfterDel.Value.Should().BeEmpty();
    }

    [Fact]
    public async Task TripDetailsReadOnly_AndTolls_CalculatesProperly()
    {
        using var db = CreateDb("trip_details_test");
        await SeedCompaniesAsync(db);

        var order = new AssignmentOrder(501, CompanyOne, "OA", "501", "SENCILLO", "Origen", "Destino");
        order.AssignResources(10, 20, "R-10", "R-20");
        db.AssignmentOrders.Add(order);

        db.Units.Add(new Unit(10, "ECO-100", "VIN100", "PLT-100", "Kenworth", 2023, "TRACTOCAMION", CompanyOne));
        await db.SaveChangesAsync();

        var service = CreateAssignmentOrderService(db);

        var toll1 = await service.SaveTripTollBoothAsync(new SaveTripTollBoothRequest(
            CompanyOne, 501, 1, 10, "Caseta Palmillas", 180m, "IAVE", HasAgreement: true), "supervisor");
        toll1.IsSuccess.Should().BeTrue();

        var toll2 = await service.SaveTripTollBoothAsync(new SaveTripTollBoothRequest(
            CompanyOne, 501, 2, 11, "Caseta Tepotzotlan", 120m, "EFECTIVO", HasAgreement: false), "supervisor");
        toll2.IsSuccess.Should().BeTrue();

        var valResult = await service.ValidateTripTollBoothsAsync(501, "auditor_casetas");
        valResult.IsSuccess.Should().BeTrue();

        var detailKm = await service.GetTripDetailReadOnlyAsync(501, useMiles: false);
        detailKm.IsSuccess.Should().BeTrue();
        detailKm.Value.TotalKilometers.Should().Be(200m);
        detailKm.Value.TotalTollAmount.Should().Be(300m);
        detailKm.Value.TotalAgreementAmount.Should().Be(180m);
        detailKm.Value.TotalCashAmount.Should().Be(120m);
        detailKm.Value.CasetaValidationActive.Should().BeTrue();
        detailKm.Value.CasetaValidationUser.Should().Be("auditor_casetas");

        var detailMiles = await service.GetTripDetailReadOnlyAsync(501, useMiles: true);
        detailMiles.IsSuccess.Should().BeTrue();
        detailMiles.Value.TotalMiles.Should().BeApproximately(200m * 0.621371m, 0.01m);
    }

    [Fact]
    public async Task LowesCards_AssignmentsAndBatchImport_WorksCorrectly()
    {
        using var db = CreateDb("lowes_test");
        await SeedCompaniesAsync(db);
        var service = CreateTreasuryService(db);

        var card = new LowesCorporateCard
        {
            CompanyId = CompanyOne, CardNumber = "LOWES-4455-8899",
            RegistrationDateUtc = DateTime.UtcNow, Status = "ACTIVO", CreatedAtUtc = DateTime.UtcNow, CreatedBy = "TEST"
        };
        db.LowesCorporateCards.Add(card);
        await db.SaveChangesAsync();

        var assignResult = await service.SaveLowesCardAssignmentAsync(new SaveLowesCardAssignmentRequest(
            CompanyOne, card.Id, 10, DateTime.UtcNow), "rrhh");
        assignResult.IsSuccess.Should().BeTrue();
        assignResult.Value.Status.Should().Be("ACTIVO");

        var bajaResult = await service.BajaLowesCardAsync(new LowesCardBajaRequest(card.Id, "Extravío"), "rrhh");
        bajaResult.IsSuccess.Should().BeTrue();

        var cardDb = await db.LowesCorporateCards.FindAsync(card.Id);
        cardDb!.Status.Should().Be("BAJA");
        cardDb.DeactivationReason.Should().Be("Extravío");

        var batchResult = await service.BatchSaveLowesCardAssignmentsAsync(new BatchSaveLowesCardAssignmentRequest(
            CompanyOne, new List<BatchLowesCardAssignmentItemDto> { new("LOWES-1111-2222", "HER900101XYZ", DateTime.UtcNow, null) }
        ), "admin");
        batchResult.IsSuccess.Should().BeTrue();
        batchResult.Value.Should().Be(1);
    }

    [Fact]
    public async Task UnitGroups_AssignAndUnlink_HandlesConcurrencyAndDuplicates()
    {
        using var db = CreateDb("unit_groups_test");
        await SeedCompaniesAsync(db);
        var service = CreateFleetTeamService(db);

        var group = new FleetUnitGroup
        {
            CompanyId = CompanyOne, Name = "Ruta Norte Especializada",
            Description = "Unidades asignadas a corredor Saltillo-Nuevo Laredo", CreatedAtUtc = DateTime.UtcNow, CreatedBy = "TEST"
        };
        db.FleetUnitGroups.Add(group);

        var unit = new Unit(0, "TRK-201", "VIN201", "PLT-201", "Kenworth", 2022, "TRACTOCAMION", CompanyOne);
        db.Units.Add(unit);
        await db.SaveChangesAsync();

        var assignRes = await service.AssignUnitToGroupAsync(new AssignUnitToGroupRequest(CompanyOne, group.Id, unit.Id), "despacho");
        assignRes.IsSuccess.Should().BeTrue();
        assignRes.Value.StatusCode.Should().Be(200);

        var dupRes = await service.AssignUnitToGroupAsync(new AssignUnitToGroupRequest(CompanyOne, group.Id, unit.Id), "despacho");
        dupRes.IsSuccess.Should().BeTrue();
        dupRes.Value.StatusCode.Should().Be(409);

        var assigned = await service.GetAssignedUnitsForGroupAsync(CompanyOne, group.Id, null);
        assigned.IsSuccess.Should().BeTrue();
        assigned.Value.Should().HaveCount(1);
        assigned.Value[0].EconomicNumber.Should().Be("TRK-201");

        var removeAll = await service.RemoveAllUnitsFromGroupAsync(group.Id, "despacho");
        removeAll.IsSuccess.Should().BeTrue();
        removeAll.Value.Should().Be(1);

        var assignedAfter = await service.GetAssignedUnitsForGroupAsync(CompanyOne, group.Id, null);
        assignedAfter.Value.Should().BeEmpty();
    }

    [Fact]
    public async Task FuelAudit_CalculatesVarianceAndDeductionsAccurately()
    {
        using var db = CreateDb("fuel_audit_test");
        await SeedCompaniesAsync(db);
        var service = CreateSettlementService(db);

        var deficitReq = new RegisterFuelTripAuditRequest(
            CompanyId: CompanyOne, SettlementId: 301, SettlementFolio: "LIQ-301",
            UnitId: 50, UnitEconomicNumber: "T-50", OperatorId: 7, OperatorName: "Pedro Sanchez",
            TotalKmTraveled: 1000m, TotalLitersLoaded: 500m, TargetEfficiencyKmPerLiter: 2.5m, DieselPricePerLiter: 24.50m);

        var auditDeficit = await service.RegisterFuelTripAuditAsync(deficitReq, "auditor_diesel");
        auditDeficit.IsSuccess.Should().BeTrue();
        auditDeficit.Value.ActualEfficiencyKmPerLiter.Should().Be(2.0m);
        auditDeficit.Value.EfficiencyVariancePercent.Should().Be(-20m);
        auditDeficit.Value.AuditStatus.Should().Be("ROJO");
        auditDeficit.Value.FuelDeductionAmount.Should().Be(2450m);
        auditDeficit.Value.FuelBonusAmount.Should().Be(0m);

        var savingReq = new RegisterFuelTripAuditRequest(
            CompanyId: CompanyOne, SettlementId: 302, SettlementFolio: "LIQ-302",
            UnitId: 51, UnitEconomicNumber: "T-51", OperatorId: 8, OperatorName: "Mateo Ruiz",
            TotalKmTraveled: 1000m, TotalLitersLoaded: 333.3333m, TargetEfficiencyKmPerLiter: 2.5m, BonusRatePerLiter: 2.00m);

        var auditSaving = await service.RegisterFuelTripAuditAsync(savingReq, "auditor_diesel");
        auditSaving.IsSuccess.Should().BeTrue();
        auditSaving.Value.AuditStatus.Should().Be("VERDE");
        auditSaving.Value.FuelBonusAmount.Should().BeGreaterThan(0m);
        auditSaving.Value.FuelDeductionAmount.Should().Be(0m);

        var summary = await service.GetFuelAuditSummaryAsync(CompanyOne);
        summary.IsSuccess.Should().BeTrue();
        summary.Value.TotalAuditedTrips.Should().Be(2);
        summary.Value.GreenCount.Should().Be(1);
        summary.Value.RedCount.Should().Be(1);
        summary.Value.TotalDeductionsAmount.Should().Be(2450m);
    }
}
