using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using FluentAssertions;
using Xunit;
using Vortex.Application.Dtos;
using Vortex.Domain.Entities;

namespace Vortex.Tests.Features;

public class TripSettlementAdvancedCalculationTests : TripSettlementAdvancedTestBase
{
    [Fact]
    public async Task CreateTripSettlementAsync_ValidRequest_SuccessWithCanonicalFolio()
    {
        var (_, service, _) = CreateTestEnvironment(companyId: 1);

        var request = new CreateTripSettlementMasterRequest(
            EmployeeId: 501,
            EmployeeNumber: "OP-9821",
            EmployeeFullName: "Carlos Mendoza Ramos",
            VehiclePlate: "52-AC-9B",
            VehicleEconomicNumber: "TR-204",
            AssignmentOrderId: 1042,
            AssignmentOrderFolio: "ASIG-2026-1042",
            TripStartDateUtc: DateTime.UtcNow.AddDays(-3),
            TripEndDateUtc: DateTime.UtcNow.AddDays(-1),
            LoadedDistanceKm: 850m,
            EmptyDistanceKm: 120m,
            GrossFreightBilledAmount: 45000.00m,
            CommissionPercentage: 0m,
            FuelEfficiencyKmPerLiter: 2.30m,
            Observations: "Ruta Monterrey - CDMX sin incidentes",
            Expenses: new List<CreateTripSettlementExpenseRequest>(),
            Bonuses: new List<CreateTripSettlementBonusRequest>()
        );

        var result = await service.CreateTripSettlementAsync(request);

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value.Folio.Should().StartWith("LIQ-");
        result.Value.Status.Should().Be(TripSettlementStatus.PendienteAutorizacion);
        result.Value.EmployeeFullName.Should().Be("Carlos Mendoza Ramos");
        result.Value.TotalDistanceKm.Should().Be(970m);
    }

    [Fact]
    public async Task CreateTripSettlementAsync_FreightCommissionCalculatedCorrectly()
    {
        var (_, service, _) = CreateTestEnvironment(companyId: 1);

        var request = new CreateTripSettlementMasterRequest(
            EmployeeId: 502,
            EmployeeNumber: "OP-9822",
            EmployeeFullName: "Roberto Garza",
            VehiclePlate: "78-AF-3X",
            VehicleEconomicNumber: "TR-205",
            AssignmentOrderId: 1043,
            AssignmentOrderFolio: "ASIG-2026-1043",
            TripStartDateUtc: DateTime.UtcNow.AddDays(-2),
            TripEndDateUtc: DateTime.UtcNow.AddDays(-1),
            LoadedDistanceKm: 600m,
            EmptyDistanceKm: 0m,
            GrossFreightBilledAmount: 50000.00m,
            CommissionPercentage: 0m,
            FuelEfficiencyKmPerLiter: 0m,
            Observations: "Flete directo",
            Expenses: new List<CreateTripSettlementExpenseRequest>(),
            Bonuses: new List<CreateTripSettlementBonusRequest>()
        );

        var result = await service.CreateTripSettlementAsync(request);

        result.IsSuccess.Should().BeTrue();
        result.Value.CommissionPercentage.Should().Be(0.15m);
        result.Value.CommissionAmount.Should().Be(7500.00m);
        result.Value.TotalPerceptionsAmount.Should().Be(7500.00m);
    }

    [Fact]
    public async Task CreateTripSettlementAsync_EmptyKilometersCalculatedCorrectly()
    {
        var (_, service, _) = CreateTestEnvironment(companyId: 1);

        var request = new CreateTripSettlementMasterRequest(
            EmployeeId: 503,
            EmployeeNumber: "OP-9823",
            EmployeeFullName: "David Salinas",
            VehiclePlate: "90-BA-4K",
            VehicleEconomicNumber: "TR-206",
            AssignmentOrderId: 1044,
            AssignmentOrderFolio: "ASIG-2026-1044",
            TripStartDateUtc: DateTime.UtcNow.AddDays(-2),
            TripEndDateUtc: DateTime.UtcNow.AddDays(-1),
            LoadedDistanceKm: 500m,
            EmptyDistanceKm: 250m,
            GrossFreightBilledAmount: 30000.00m,
            CommissionPercentage: 0m,
            FuelEfficiencyKmPerLiter: 0m,
            Observations: "Retorno en vacío autorizado por logística",
            Expenses: new List<CreateTripSettlementExpenseRequest>(),
            Bonuses: new List<CreateTripSettlementBonusRequest>()
        );

        var result = await service.CreateTripSettlementAsync(request);

        result.IsSuccess.Should().BeTrue();
        result.Value.EmptyKmEarningsAmount.Should().Be(450.00m);
        result.Value.CommissionAmount.Should().Be(4500.00m);
        result.Value.TotalPerceptionsAmount.Should().Be(4950.00m);
    }

    [Fact]
    public async Task CreateTripSettlementAsync_FuelBonusAwarded_WhenEfficiencyMeetsTargetE1()
    {
        var (_, service, _) = CreateTestEnvironment(companyId: 1);

        var request = new CreateTripSettlementMasterRequest(
            EmployeeId: 504,
            EmployeeNumber: "OP-9824",
            EmployeeFullName: "Fernando Torres",
            VehiclePlate: "11-AB-2C",
            VehicleEconomicNumber: "TR-207",
            AssignmentOrderId: 1045,
            AssignmentOrderFolio: "ASIG-2026-1045",
            TripStartDateUtc: DateTime.UtcNow.AddDays(-3),
            TripEndDateUtc: DateTime.UtcNow.AddDays(-1),
            LoadedDistanceKm: 700m,
            EmptyDistanceKm: 100m,
            GrossFreightBilledAmount: 40000.00m,
            CommissionPercentage: 0.15m,
            FuelEfficiencyKmPerLiter: 2.52m,
            Observations: "Excelente rendimiento de combustible",
            Expenses: new List<CreateTripSettlementExpenseRequest>(),
            Bonuses: new List<CreateTripSettlementBonusRequest>()
        );

        var result = await service.CreateTripSettlementAsync(request);

        result.IsSuccess.Should().BeTrue();
        result.Value.TotalBonusesAmount.Should().Be(500.00m);
        result.Value.Bonuses.Should().ContainSingle(b => b.BonusType == PerformanceBonusType.RendimientoDiesel);
    }

    [Fact]
    public async Task CreateTripSettlementAsync_FuelBonusNotAwarded_WhenEfficiencyBelowTargetE1()
    {
        var (_, service, _) = CreateTestEnvironment(companyId: 1);

        var request = new CreateTripSettlementMasterRequest(
            EmployeeId: 505,
            EmployeeNumber: "OP-9825",
            EmployeeFullName: "Manuel Castro",
            VehiclePlate: "33-XY-1Z",
            VehicleEconomicNumber: "TR-208",
            AssignmentOrderId: 1046,
            AssignmentOrderFolio: "ASIG-2026-1046",
            TripStartDateUtc: DateTime.UtcNow.AddDays(-3),
            TripEndDateUtc: DateTime.UtcNow.AddDays(-1),
            LoadedDistanceKm: 750m,
            EmptyDistanceKm: 50m,
            GrossFreightBilledAmount: 38000.00m,
            CommissionPercentage: 0.15m,
            FuelEfficiencyKmPerLiter: 2.15m,
            Observations: "Rendimiento deficiente",
            Expenses: new List<CreateTripSettlementExpenseRequest>(),
            Bonuses: new List<CreateTripSettlementBonusRequest>()
        );

        var result = await service.CreateTripSettlementAsync(request);

        result.IsSuccess.Should().BeTrue();
        result.Value.TotalBonusesAmount.Should().Be(0m);
        result.Value.Bonuses.Should().BeEmpty();
    }

    [Fact]
    public async Task CreateTripSettlementAsync_FuelBonusNotAwarded_WhenShortTripE1()
    {
        var (_, service, _) = CreateTestEnvironment(companyId: 1);

        var request = new CreateTripSettlementMasterRequest(
            EmployeeId: 506,
            EmployeeNumber: "OP-9826",
            EmployeeFullName: "Héctor Vidal",
            VehiclePlate: "44-KL-9M",
            VehicleEconomicNumber: "TR-209",
            AssignmentOrderId: 1047,
            AssignmentOrderFolio: "ASIG-2026-1047",
            TripStartDateUtc: DateTime.UtcNow.AddDays(-1),
            TripEndDateUtc: DateTime.UtcNow,
            LoadedDistanceKm: 120m,
            EmptyDistanceKm: 30m,
            GrossFreightBilledAmount: 12000.00m,
            CommissionPercentage: 0.15m,
            FuelEfficiencyKmPerLiter: 3.10m,
            Observations: "Ruta corta local",
            Expenses: new List<CreateTripSettlementExpenseRequest>(),
            Bonuses: new List<CreateTripSettlementBonusRequest>()
        );

        var result = await service.CreateTripSettlementAsync(request);

        result.IsSuccess.Should().BeTrue();
        result.Value.TotalBonusesAmount.Should().Be(0m);
    }

    [Fact]
    public async Task CreateTripSettlementAsync_StrictProfilePolicyE2_UsesE2Parameters()
    {
        var (_, service, _) = CreateTestEnvironment(companyId: 2);

        var request = new CreateTripSettlementMasterRequest(
            EmployeeId: 601,
            EmployeeNumber: "OP-E2-10",
            EmployeeFullName: "Guillermo Ochoa",
            VehiclePlate: "99-CT-01",
            VehicleEconomicNumber: "TR-901",
            AssignmentOrderId: 2001,
            AssignmentOrderFolio: "ASIG-E2-2001",
            TripStartDateUtc: DateTime.UtcNow.AddDays(-4),
            TripEndDateUtc: DateTime.UtcNow.AddDays(-1),
            LoadedDistanceKm: 900m,
            EmptyDistanceKm: 200m,
            GrossFreightBilledAmount: 60000.00m,
            CommissionPercentage: 0m,
            FuelEfficiencyKmPerLiter: 2.30m,
            Observations: "Carga HazMat certificada Seguridad",
            Expenses: new List<CreateTripSettlementExpenseRequest>(),
            Bonuses: new List<CreateTripSettlementBonusRequest>()
        );

        var result = await service.CreateTripSettlementAsync(request);

        result.IsSuccess.Should().BeTrue();
        result.Value.CommissionPercentage.Should().Be(0.18m);
        result.Value.CommissionAmount.Should().Be(10800.00m);
        result.Value.EmptyKmEarningsAmount.Should().Be(440.00m);
        result.Value.TotalPerceptionsAmount.Should().Be(11240.00m);
    }

    [Fact]
    public async Task CreateTripSettlementAsync_StrictProfilePolicyE2_AwardsHighEcmFuelBonus()
    {
        var (_, service, _) = CreateTestEnvironment(companyId: 2);

        var request = new CreateTripSettlementMasterRequest(
            EmployeeId: 602,
            EmployeeNumber: "OP-E2-11",
            EmployeeFullName: "Alejandro Treviño",
            VehiclePlate: "99-CT-02",
            VehicleEconomicNumber: "TR-902",
            AssignmentOrderId: 2002,
            AssignmentOrderFolio: "ASIG-E2-2002",
            TripStartDateUtc: DateTime.UtcNow.AddDays(-3),
            TripEndDateUtc: DateTime.UtcNow.AddDays(-1),
            LoadedDistanceKm: 750m,
            EmptyDistanceKm: 50m,
            GrossFreightBilledAmount: 50000.00m,
            CommissionPercentage: 0.18m,
            FuelEfficiencyKmPerLiter: 2.72m,
            Observations: "Certificación ECM telemática validada",
            Expenses: new List<CreateTripSettlementExpenseRequest>(),
            Bonuses: new List<CreateTripSettlementBonusRequest>()
        );

        var result = await service.CreateTripSettlementAsync(request);

        result.IsSuccess.Should().BeTrue();
        result.Value.TotalBonusesAmount.Should().Be(1200.00m);
        result.Value.Bonuses.First().Description.Should().Contain("Bono Eficiencia Combustible");
    }

    [Fact]
    public async Task CreateTripSettlementAsync_NetPayableCalculatesDeductionsAccurately()
    {
        var (_, service, _) = CreateTestEnvironment(companyId: 1);

        var expenses = new List<CreateTripSettlementExpenseRequest>
        {
            new(SettlementExpenseCategory.AnticipoViaticosAmortizacion, "Anticipo viaje Monterrey-Querétaro", 3000.00m, "ANT-4412", true, "Anticipo en ruta"),
            new(SettlementExpenseCategory.ExcesoCombustible, "Desviación ruta no autorizada (18 lts)", 450.00m, "DEV-01", true, "Exceso auditado"),
            new(SettlementExpenseCategory.GastoRutaNoComprobado, "Pensión no deducible", 250.00m, "REM-99", true, "Gasto extraordinario")
        };

        var request = new CreateTripSettlementMasterRequest(
            EmployeeId: 507,
            EmployeeNumber: "OP-9827",
            EmployeeFullName: "Javier Hernández",
            VehiclePlate: "55-MN-2P",
            VehicleEconomicNumber: "TR-210",
            AssignmentOrderId: 1048,
            AssignmentOrderFolio: "ASIG-2026-1048",
            TripStartDateUtc: DateTime.UtcNow.AddDays(-2),
            TripEndDateUtc: DateTime.UtcNow.AddDays(-1),
            LoadedDistanceKm: 600m,
            EmptyDistanceKm: 100m,
            GrossFreightBilledAmount: 40000.00m,
            CommissionPercentage: 0.15m,
            FuelEfficiencyKmPerLiter: 2.20m,
            Observations: "Deducciones aplicadas por auditoría",
            Expenses: expenses,
            Bonuses: new List<CreateTripSettlementBonusRequest>()
        );

        var result = await service.CreateTripSettlementAsync(request);

        result.IsSuccess.Should().BeTrue();
        result.Value.TotalPerceptionsAmount.Should().Be(6180.00m);
        result.Value.TotalAdvancesDeductedAmount.Should().Be(3000.00m);
        result.Value.FuelExcessDeductionAmount.Should().Be(450.00m);
        result.Value.TotalExpensesDeductedAmount.Should().Be(250.00m);
        result.Value.TotalDeductionsAmount.Should().Be(3700.00m);
        result.Value.NetPayableAmount.Should().Be(2480.00m);
    }
}
