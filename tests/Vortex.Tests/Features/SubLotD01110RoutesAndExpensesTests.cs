using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Vortex.Application.Dtos;
using Vortex.Application.Tenancy;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;
using Xunit;

namespace Vortex.Tests.Features;

public class SubLotD01110RoutesAndExpensesTests
{
    private const int CompanyOne = 1;

    private static (VortexDbContext db, ITenantContext tenant) CreateDb(string prefix)
    {
        var tenantMock = new Mock<ITenantContext>();
        tenantMock.Setup(t => t.CurrentCompanyId).Returns(CompanyOne);
        var options = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase($"{prefix}_{Guid.NewGuid()}")
            .Options;
        return (new VortexDbContext(options, tenantMock.Object), tenantMock.Object);
    }

    [Fact]
    public async Task L543_AbctrabajadorViaticos_ShouldEnforceBankAndAccountingReadinessForCompanionAndSavePolicies()
    {
        var (db, _) = CreateDb("D01110_ViaticosPolicy");
        await using var _ = db;
        var svc = new DriverTravelExpenseService(
            db,
            Mock.Of<ITenantPolicyProvider>(),
            NullLogger<DriverTravelExpenseService>.Instance);

        var worker = new EmployeeMaster
        {
            CompanyId = CompanyOne,
            EmployeeNumber = "EMP-543",
            FirstName = "Mario",
            LastName = "Vega",
            FullName = "Mario Vega",
            WorkerType = "OPERADOR",
            EmploymentStatus = "ACTIVE"
        };
        var advance = new DriverTravelAdvance
        {
            CompanyId = CompanyOne,
            Folio = "VIA-543",
            OperatorEmployeeId = 10,
            OperatorName = "Titular",
            Status = DriverAdvanceStatus.DISPERSADO
        };
        db.EmployeeMasters.Add(worker);
        db.DriverTravelAdvances.Add(advance);
        await db.SaveChangesAsync();

        var ineligible = await svc.GetWorkerExpensePolicyByEmployeeLegacyAsync(CompanyOne, worker.Id);
        ineligible.IsSuccess.Should().BeTrue();
        ineligible.Value!.HasBankAccountReady.Should().BeFalse();
        ineligible.Value.HasAccountingAccountReady.Should().BeFalse();
        ineligible.Value.IsEligibleForExpenseSelection.Should().BeFalse();

        var blockedCompanion = await svc.AttachCompanionToAdvanceLegacyAsync(
            new AttachWorkerCompanionRequest(CompanyOne, advance.Id, worker.Id, "DISP"),
            "DISP");
        blockedCompanion.IsSuccess.Should().BeFalse();
        blockedCompanion.ErrorCode.Should().Be("VALIDATION_ERROR");
        blockedCompanion.Error.Should().Be("Debe agregar primero una Cuenta de Banco y Cuenta Contable para el trabajador");

        db.EmployeeBankAccounts.Add(new EmployeeBankAccount
        {
            CompanyId = CompanyOne,
            EmployeeId = worker.Id,
            BankId = 12,
            BankName = "BBVA",
            AccountNumber = "0011223344",
            ClabeNumber = "012180001122334455",
            IsPrimaryPayrollAccount = true,
            IsActive = true
        });
        db.EmployeeAccountingAccountLinks.Add(new EmployeeAccountingAccountLink
        {
            CompanyId = CompanyOne,
            EmployeeId = worker.Id,
            AccountingAccountId = 88,
            AccountCode = "1105-002",
            AccountName = "Viáticos Operador",
            AccountType = "VIATICOS",
            Status = "ACTIVO"
        });
        await db.SaveChangesAsync();

        var eligibleOnly = await svc.ListWorkerExpensePoliciesLegacyAsync(CompanyOne, "Mario", onlyEligible: true);
        eligibleOnly.IsSuccess.Should().BeTrue();
        eligibleOnly.Value!.Should().ContainSingle(p => p.EmployeeId == worker.Id && p.IsEligibleForExpenseSelection);

        var okCompanion = await svc.AttachCompanionToAdvanceLegacyAsync(
            new AttachWorkerCompanionRequest(CompanyOne, advance.Id, worker.Id, "DISP"),
            "DISP");
        okCompanion.IsSuccess.Should().BeTrue();
        await db.Entry(advance).ReloadAsync();
        advance.Comments.Should().Contain("Mario Vega");

        var negativeCap = await svc.SaveWorkerExpensePolicyLegacyAsync(
            CompanyOne,
            new SaveWorkerTravelExpensePolicyRequest(0, CompanyOne, worker.Id, true, "Política inválida", -50m),
            "FINANZAS");
        negativeCap.IsSuccess.Should().BeFalse();

        var savedPolicy = await svc.SaveWorkerExpensePolicyLegacyAsync(
            CompanyOne,
            new SaveWorkerTravelExpensePolicyRequest(
                0, CompanyOne, worker.Id, true, "Política Ruta Norte", 350m, 950m, 400m, 2500m, 150m, true, "SOLO_OPERADORES", "FINANZAS"),
            "FINANZAS");
        savedPolicy.IsSuccess.Should().BeTrue();
        savedPolicy.Value!.IsPolicyActive.Should().BeTrue();
        savedPolicy.Value.MaxDailyFoodAmount.Should().Be(350m);
        savedPolicy.Value.MaxDailyLodgingAmount.Should().Be(950m);
        savedPolicy.Value.AllowCompanionAssignment.Should().BeTrue();
        savedPolicy.Value.AllowedCompanionScope.Should().Be("SOLO_OPERADORES");

        var deleted = await svc.DeleteWorkerExpensePolicyLegacyAsync(CompanyOne, savedPolicy.Value.Id, "FINANZAS");
        deleted.IsSuccess.Should().BeTrue();
    }

    [Fact]
    public async Task L546_L547_AbcTramosAndCompleta_ShouldValidateCompleteModeExecutionLockCloneReturnSalaryPayRatesAndTolls()
    {
        var (db, tenant) = CreateDb("D01110_RouteLegs");
        await using var _ = db;
        var svc = new RoutePlanningService(
            db,
            Mock.Of<ITenantPolicyProvider>(),
            tenant,
            NullLogger<RoutePlanningService>.Instance);

        var zeroKm = await svc.SaveRouteLegCompleteLegacyAsync(
            CompanyOne,
            new SaveRouteLegCompleteLegacyRequest(CompanyId: CompanyOne, OriginLocationId: 1, OriginLocationName: "Monterrey", DestinationLocationId: 2, DestinationLocationName: "Laredo", DistanceKm: 0m),
            "RUTAS");
        zeroKm.IsSuccess.Should().BeFalse();
        zeroKm.Error.Should().Be("Debe capturar la cantidad de kilómetros.");

        var incompleteComplete = await svc.SaveRouteLegCompleteLegacyAsync(
            CompanyOne,
            new SaveRouteLegCompleteLegacyRequest(
                CompanyId: CompanyOne, OriginLocationId: 1, OriginLocationName: "Monterrey",
                DestinationLocationId: 2, DestinationLocationName: "Laredo", DistanceKm: 230m,
                EnforceCompleteValidations: true),
            "RUTAS");
        incompleteComplete.IsSuccess.Should().BeFalse();
        incompleteComplete.Error.Should().Be("Selecciona el Tipo de Activo.");

        var legResult = await svc.SaveRouteLegCompleteLegacyAsync(
            CompanyOne,
            new SaveRouteLegCompleteLegacyRequest(
                Id: 0,
                CompanyId: CompanyOne,
                LegCode: "MTY-LAR",
                OriginLocationId: 1,
                OriginLocationName: "Monterrey",
                DestinationLocationId: 2,
                DestinationLocationName: "Nuevo Laredo",
                DistanceKm: 230.50m,
                TransitTimeHours: 3.5m,
                StandardTimeMinutes: 210,
                FullTimeMinutes: 240,
                SingleFuelEfficiencyKmpl: 3.2m,
                FullFuelEfficiencyKmpl: 2.6m,
                GroupName: "NORTE",
                RouteStrategyType: "practical",
                VehicleAssetType: "TRACTO",
                SctConfigurationCode: "T3S2",
                MovementType: "CARGADO",
                DriverPayType: "POR_KILOMETRO",
                DriverPayRateAmount: 4.50m,
                DriverPayCurrency: "MXN",
                FuelYieldParam: 3.1m,
                FuelCostPerLiter: 24.50m,
                ExchangeRate: 20.00m,
                OriginLatitude: 25.6866m,
                OriginLongitude: -100.3161m,
                DestinationLatitude: 27.4763m,
                DestinationLongitude: -99.5164m,
                EnforceCompleteValidations: true,
                User: "RUTAS"),
            "RUTAS");
        legResult.IsSuccess.Should().BeTrue();
        var leg = legResult.Value!;
        leg.SctAxleCount.Should().Be(5);
        leg.DistanceMiles.Should().Be(Math.Round(230.50m * 0.621371m, 2, MidpointRounding.AwayFromZero));

        // Add Operator Pay Rate & 2 Toll Booths
        var payRate = await svc.SaveRouteLegOperatorPayRateLegacyAsync(
            CompanyOne,
            new SaveRouteLegOperatorPayRateRequest(0, CompanyOne, leg.Id, 1, "OPERADOR QUINTO", "FEDERAL B", "SENCILLO", "CARGADO", "NORMAL", null, null, 1150m, 0m, 14000m, "RUTAS"),
            "RUTAS");
        payRate.IsSuccess.Should().BeTrue();
        payRate.Value!.PaymentAmount.Should().Be(1150m);

        var syncedTolls = await svc.SyncRouteLegTollBoothsBatchLegacyAsync(
            CompanyOne,
            new SyncRouteLegTollBoothsBatchRequest(CompanyOne, leg.Id, 5,
            [
                new SaveRouteLegTollBoothRequest(CompanyOne, leg.Id, 101, "Caseta Sabinas", "Autopista 85D", "NL", "MEX", 5, 420m, 450m, false, "tollguru", "RUTAS"),
                new SaveRouteLegTollBoothRequest(CompanyOne, leg.Id, 102, "Caseta La Gloria", "Autopista 85D", "TAMPS", "MEX", 5, 0m, 280m, false, "tollguru", "RUTAS")
            ], "RUTAS"),
            "RUTAS");
        syncedTolls.IsSuccess.Should().BeTrue();
        syncedTolls.Value!.Should().HaveCount(2);
        syncedTolls.Value[1].UsesCashFallback.Should().BeTrue();
        syncedTolls.Value[1].EffectiveCost.Should().Be(280m);

        // Reorder UP on second toll booth
        var reordered = await svc.ReorderRouteLegTollBoothLegacyAsync(CompanyOne, leg.Id, syncedTolls.Value[1].Id, "UP", "RUTAS");
        reordered.IsSuccess.Should().BeTrue();
        reordered.Value![0].BoothName.Should().Be("Caseta La Gloria");

        var fullSummary = await svc.GetRouteLegCompleteLegacyByIdAsync(CompanyOne, leg.Id);
        fullSummary.Value!.TollSummary.Suma5Ejes.Should().Be(700m);

        // Clone & Return Leg (reverses direction & toll sequence)
        var returnLeg = await svc.CreateReturnRouteLegLegacyAsync(CompanyOne, leg.Id, "RUTAS");
        returnLeg.IsSuccess.Should().BeTrue();
        returnLeg.Value!.IsReturnLeg.Should().BeTrue();
        returnLeg.Value.OriginLocationName.Should().Be("Nuevo Laredo");
        returnLeg.Value.DestinationLocationName.Should().Be("Monterrey");
        returnLeg.Value.OriginLatitude.Should().Be(27.4763m);
        returnLeg.Value.DestinationLatitude.Should().Be(25.6866m);
        returnLeg.Value.TollBooths[0].BoothName.Should().Be("Caseta Sabinas");
        returnLeg.Value.TollBooths[1].BoothName.Should().Be("Caseta La Gloria");

        // Operator salary calculations MXN / USD
        var salMxn = await svc.CalculateOperatorLegSalaryLegacyAsync(
            new CalculateOperatorLegSalaryRequest("POR_KILOMETRO", 4.50m, "MXN", 20m, 200m, 124.27m));
        salMxn.Value!.SueldoOperadorMxn.Should().Be(900.00m);
        salMxn.Value.SueldoOperadorUsd.Should().Be(45.00m);

        var salUsd = await svc.CalculateOperatorLegSalaryLegacyAsync(
            new CalculateOperatorLegSalaryRequest("POR_MILLA", 0.55m, "USD", 20m, 200m, 100m));
        salUsd.Value!.SueldoOperadorUsd.Should().Be(55.00m);
        salUsd.Value.SueldoOperadorMxn.Should().Be(1100.00m);

        // Lock leg with ExecutionLog -> edit & delete must return CONFLICT
        db.RouteLegExecutionLogs.Add(new RouteLegExecutionLog
        {
            CompanyId = CompanyOne,
            TripAssignmentId = 777,
            TripFolio = "BIT-777",
            RouteLegId = leg.Id,
            DriverId = 1,
            DriverName = "Operador Test",
            VehicleEconomicNumber = "TR-01",
            ActualStartTimeUtc = DateTime.UtcNow
        });
        await db.SaveChangesAsync();

        var editLocked = await svc.SaveRouteLegCompleteLegacyAsync(
            CompanyOne,
            new SaveRouteLegCompleteLegacyRequest(Id: leg.Id, CompanyId: CompanyOne, OriginLocationId: 1, OriginLocationName: "Monterrey", DestinationLocationId: 2, DestinationLocationName: "Laredo", DistanceKm: 250m),
            "RUTAS");
        editLocked.IsSuccess.Should().BeFalse();
        editLocked.ErrorCode.Should().Be("CONFLICT");

        var deleteLocked = await svc.DeleteRouteLegSafeLegacyAsync(CompanyOne, leg.Id, "RUTAS");
        deleteLocked.IsSuccess.Should().BeFalse();
        deleteLocked.ErrorCode.Should().Be("CONFLICT");
        deleteLocked.Error.Should().Contain("bitacora ID: 777");

        // Unreferenced return leg can be safely deleted
        var deleteReturn = await svc.DeleteRouteLegSafeLegacyAsync(CompanyOne, returnLeg.Value.Id, "RUTAS");
        deleteReturn.IsSuccess.Should().BeTrue();
    }
}
