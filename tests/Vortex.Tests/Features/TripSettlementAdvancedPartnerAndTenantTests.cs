using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using FluentAssertions;
using Xunit;
using Vortex.Application.Dtos;

namespace Vortex.Tests.Features;

public class TripSettlementAdvancedPartnerAndTenantTests : TripSettlementAdvancedTestBase
{
    [Fact]
    public async Task CreatePartnerSettlementAsync_ValidRequest_CalculatesManagementFeeAndIvaRetention()
    {
        var (_, service, _) = CreateTestEnvironment(companyId: 1);

        var trips = new List<CreatePartnerSettlementTripRequest>
        {
            new(101, "ASIG-SOC-101", "Monterrey", "San Luis Potosí", 520m, 35000.00m),
            new(102, "ASIG-SOC-102", "San Luis Potosí", "México Norte", 430m, 25000.00m)
        };

        var expenses = new List<CreatePartnerSettlementExpenseRequest>
        {
            new("DIESEL-01", "Consumo diésel estación propia", 8000.00m, "FAC-DIESEL-881"),
            new("CASETA-TAG", "Peajes IAVE tramo SLP-MEX", 2500.00m, "TAG-IAVE-9912")
        };

        var request = new CreatePartnerSettlementRequest(
            PartnerVendorId: 44,
            PartnerRfc: "TRA880912ABC",
            PartnerTradeName: "Transportes Aliados del Norte S.A. de C.V.",
            AssignedTractorPlate: "66-TA-11",
            PeriodStartDateUtc: DateTime.UtcNow.AddDays(-7),
            PeriodEndDateUtc: DateTime.UtcNow,
            ManagementFeePercentage: 0m,
            Observations: "Corte semanal de viajes socio permisionario",
            Trips: trips,
            Expenses: expenses
        );

        var result = await service.CreatePartnerSettlementAsync(request);

        result.IsSuccess.Should().BeTrue();
        result.Value.Folio.Should().StartWith("LIQ-SOC-");
        result.Value.GrossFreightAmount.Should().Be(60000.00m);
        result.Value.ManagementFeePercentage.Should().Be(0.10m);
        result.Value.ManagementFeeAmount.Should().Be(6000.00m);
        result.Value.TaxRetainedIvaAmount.Should().Be(2400.00m);
        result.Value.SubtotalPartnerEarnings.Should().Be(51600.00m);
        result.Value.TotalPartnerDeductionsAmount.Should().Be(10500.00m);
        result.Value.NetPayableToPartner.Should().Be(41100.00m);
    }

    [Fact]
    public async Task CreatePartnerSettlementAsync_InvalidRfc_FailsFluentValidation()
    {
        var (_, service, _) = CreateTestEnvironment(companyId: 1);

        var trips = new List<CreatePartnerSettlementTripRequest>
        {
            new(103, "ASIG-SOC-103", "Saltillo", "Guadalajara", 700m, 40000.00m)
        };

        var request = new CreatePartnerSettlementRequest(
            PartnerVendorId: 45,
            PartnerRfc: "RFC_INVALIDO_123",
            PartnerTradeName: "Autotransportes Rápidos",
            AssignedTractorPlate: "11-AR-22",
            PeriodStartDateUtc: DateTime.UtcNow.AddDays(-5),
            PeriodEndDateUtc: DateTime.UtcNow,
            ManagementFeePercentage: 0.10m,
            Observations: "Prueba RFC inválido",
            Trips: trips,
            Expenses: new List<CreatePartnerSettlementExpenseRequest>()
        );

        var result = await service.CreatePartnerSettlementAsync(request);

        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Contain("RFC del socio permisionario no cumple con el formato oficial del SAT");
    }

    [Fact]
    public async Task MultiTenantIsolation_GlobalQueryFilter_PreventsCrossTenantDataLeakage()
    {
        var dbName = Guid.NewGuid().ToString();
        var (_, serviceTenant1, _) = CreateTestEnvironment(companyId: 1, dbName: dbName);
        var (_, serviceTenant2, _) = CreateTestEnvironment(companyId: 2, dbName: dbName);

        var request = new CreateTripSettlementMasterRequest(
            EmployeeId: 512,
            EmployeeNumber: "OP-9832",
            EmployeeFullName: "León Larregui",
            VehiclePlate: "11-LL-33",
            VehicleEconomicNumber: "TR-215",
            AssignmentOrderId: 1053,
            AssignmentOrderFolio: "ASIG-2026-1053",
            TripStartDateUtc: DateTime.UtcNow.AddDays(-2),
            TripEndDateUtc: DateTime.UtcNow.AddDays(-1),
            LoadedDistanceKm: 500m,
            EmptyDistanceKm: 0m,
            GrossFreightBilledAmount: 25000.00m,
            CommissionPercentage: 0.15m,
            FuelEfficiencyKmPerLiter: 2.20m,
            Observations: "Liquidación confidencial Empresa 1",
            Expenses: new List<CreateTripSettlementExpenseRequest>(),
            Bonuses: new List<CreateTripSettlementBonusRequest>()
        );

        var created = await serviceTenant1.CreateTripSettlementAsync(request);
        created.IsSuccess.Should().BeTrue();

        var listTenant1 = await serviceTenant1.GetTripSettlementsAsync();
        listTenant1.Value.Should().Contain(s => s.Id == created.Value.Id);

        var listTenant2 = await serviceTenant2.GetTripSettlementsAsync();
        listTenant2.Value.Should().NotContain(s => s.Id == created.Value.Id);
    }
}
