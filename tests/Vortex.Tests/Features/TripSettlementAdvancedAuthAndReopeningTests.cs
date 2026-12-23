using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Xunit;
using Vortex.Application.Dtos;
using Vortex.Domain.Entities;

namespace Vortex.Tests.Features;

public class TripSettlementAdvancedAuthAndReopeningTests : TripSettlementAdvancedTestBase
{
    [Fact]
    public async Task AuthorizeTripSettlementAsync_BelowThreshold_AuthorizesSuccessfullyWithSha256()
    {
        var (_, service, _) = CreateTestEnvironment(companyId: 1);

        var createReq = new CreateTripSettlementMasterRequest(
            EmployeeId: 508,
            EmployeeNumber: "OP-9828",
            EmployeeFullName: "Sergio Pérez",
            VehiclePlate: "88-SP-11",
            VehicleEconomicNumber: "TR-211",
            AssignmentOrderId: 1049,
            AssignmentOrderFolio: "ASIG-2026-1049",
            TripStartDateUtc: DateTime.UtcNow.AddDays(-2),
            TripEndDateUtc: DateTime.UtcNow.AddDays(-1),
            LoadedDistanceKm: 500m,
            EmptyDistanceKm: 0m,
            GrossFreightBilledAmount: 30000.00m,
            CommissionPercentage: 0.15m,
            FuelEfficiencyKmPerLiter: 2.20m,
            Observations: "Liquidación estándar",
            Expenses: new List<CreateTripSettlementExpenseRequest>(),
            Bonuses: new List<CreateTripSettlementBonusRequest>()
        );

        var created = await service.CreateTripSettlementAsync(createReq);
        created.IsSuccess.Should().BeTrue();

        var authReq = new AuthorizeTripSettlementRequest(
            FirstAuthorizerName: "Lic. Andrea Morales (Jefe de Tráfico)",
            SecondAuthorizerName: string.Empty,
            Observations: "Autorizado para dispersión"
        );

        var authResult = await service.AuthorizeTripSettlementAsync(created.Value.Id, authReq);

        authResult.IsSuccess.Should().BeTrue();
        authResult.Value.Status.Should().Be(TripSettlementStatus.Autorizada);
        authResult.Value.FirstAuthorizerName.Should().Be("Lic. Andrea Morales (Jefe de Tráfico)");
        authResult.Value.DigitalSealSha256.Should().NotBeNullOrWhiteSpace();
        authResult.Value.DigitalSealSha256.Length.Should().Be(64);
    }

    [Fact]
    public async Task AuthorizeTripSettlementAsync_AboveThreshold_FailsWhenMissingSecondAuthorizer()
    {
        var (_, service, _) = CreateTestEnvironment(companyId: 1);

        var createReq = new CreateTripSettlementMasterRequest(
            EmployeeId: 509,
            EmployeeNumber: "OP-9829",
            EmployeeFullName: "Rodrigo Villegas",
            VehiclePlate: "77-RV-22",
            VehicleEconomicNumber: "TR-212",
            AssignmentOrderId: 1050,
            AssignmentOrderFolio: "ASIG-2026-1050",
            TripStartDateUtc: DateTime.UtcNow.AddDays(-10),
            TripEndDateUtc: DateTime.UtcNow.AddDays(-1),
            LoadedDistanceKm: 4000m,
            EmptyDistanceKm: 200m,
            GrossFreightBilledAmount: 260000.00m,
            CommissionPercentage: 0.15m,
            FuelEfficiencyKmPerLiter: 2.20m,
            Observations: "Circuito extendido multi-entrega",
            Expenses: new List<CreateTripSettlementExpenseRequest>(),
            Bonuses: new List<CreateTripSettlementBonusRequest>()
        );

        var created = await service.CreateTripSettlementAsync(createReq);
        created.IsSuccess.Should().BeTrue();
        created.Value.RequiresDualAuthorization.Should().BeTrue();

        var authReq = new AuthorizeTripSettlementRequest(
            FirstAuthorizerName: "Lic. Andrea Morales (Jefe de Tráfico)",
            SecondAuthorizerName: string.Empty,
            Observations: "Intento de autorización simple"
        );

        var authResult = await service.AuthorizeTripSettlementAsync(created.Value.Id, authReq);

        authResult.IsSuccess.Should().BeFalse();
        authResult.Error.Should().Contain("SETTLEMENT_DUAL_AUTHORIZATION_REQUIRED");
    }

    [Fact]
    public async Task AuthorizeTripSettlementAsync_AboveThreshold_SucceedsWithDualSignatures()
    {
        var (_, service, _) = CreateTestEnvironment(companyId: 1);

        var createReq = new CreateTripSettlementMasterRequest(
            EmployeeId: 510,
            EmployeeNumber: "OP-9830",
            EmployeeFullName: "Gustavo Adolfo",
            VehiclePlate: "12-GA-99",
            VehicleEconomicNumber: "TR-213",
            AssignmentOrderId: 1051,
            AssignmentOrderFolio: "ASIG-2026-1051",
            TripStartDateUtc: DateTime.UtcNow.AddDays(-10),
            TripEndDateUtc: DateTime.UtcNow.AddDays(-1),
            LoadedDistanceKm: 4200m,
            EmptyDistanceKm: 0m,
            GrossFreightBilledAmount: 280000.00m,
            CommissionPercentage: 0.15m,
            FuelEfficiencyKmPerLiter: 2.20m,
            Observations: "Viaje largo con alta facturación",
            Expenses: new List<CreateTripSettlementExpenseRequest>(),
            Bonuses: new List<CreateTripSettlementBonusRequest>()
        );

        var created = await service.CreateTripSettlementAsync(createReq);

        var authReq = new AuthorizeTripSettlementRequest(
            FirstAuthorizerName: "Lic. Andrea Morales (Jefe de Tráfico)",
            SecondAuthorizerName: "C.P. Fernando Elizondo (Director de Finanzas)",
            Observations: "Doble firma autorizada debidamente"
        );

        var authResult = await service.AuthorizeTripSettlementAsync(created.Value.Id, authReq);

        authResult.IsSuccess.Should().BeTrue();
        authResult.Value.Status.Should().Be(TripSettlementStatus.Autorizada);
        authResult.Value.SecondAuthorizerName.Should().Be("C.P. Fernando Elizondo (Director de Finanzas)");
        authResult.Value.DigitalSealSha256.Should().NotBeNullOrWhiteSpace();
    }

    [Fact]
    public async Task RequestSettlementReopeningAsync_Company1_AllowsReopeningAndAudits()
    {
        var (context, service, _) = CreateTestEnvironment(companyId: 1);

        var createReq = new CreateTripSettlementMasterRequest(
            EmployeeId: 511,
            EmployeeNumber: "OP-9831",
            EmployeeFullName: "Esteban Quispe",
            VehiclePlate: "34-EQ-88",
            VehicleEconomicNumber: "TR-214",
            AssignmentOrderId: 1052,
            AssignmentOrderFolio: "ASIG-2026-1052",
            TripStartDateUtc: DateTime.UtcNow.AddDays(-3),
            TripEndDateUtc: DateTime.UtcNow.AddDays(-1),
            LoadedDistanceKm: 600m,
            EmptyDistanceKm: 0m,
            GrossFreightBilledAmount: 30000.00m,
            CommissionPercentage: 0.15m,
            FuelEfficiencyKmPerLiter: 2.20m,
            Observations: "Liquidación preliminar",
            Expenses: new List<CreateTripSettlementExpenseRequest>(),
            Bonuses: new List<CreateTripSettlementBonusRequest>()
        );

        var created = await service.CreateTripSettlementAsync(createReq);

        var reopenReq = new RequestSettlementReopeningRequest(
            ReasonForChange: "Faltó amortizar vale de pensión en Querétaro de $400 MXN",
            ProposedNewNetPayable: 4100.00m,
            RequestedByUsername: "auditor_fiscal",
            DirectorApprovalSignature: ""
        );

        var reopenResult = await service.RequestSettlementReopeningAsync(created.Value.Id, reopenReq);

        reopenResult.IsSuccess.Should().BeTrue();
        reopenResult.Value.Status.Should().Be(TripSettlementStatus.EnRevision);
        reopenResult.Value.NetPayableAmount.Should().Be(4100.00m);

        var audit = await context.TripSettlementAuditModifications
            .FirstOrDefaultAsync(a => a.TripSettlementMasterId == created.Value.Id);
        audit.Should().NotBeNull();
        audit!.ReasonForChange.Should().Contain("Faltó amortizar vale");
    }

    [Fact]
    public async Task RequestSettlementReopeningAsync_StrictProfileE2_BlocksWithoutDirectorApproval()
    {
        var (_, service, _) = CreateTestEnvironment(companyId: 2);

        var createReq = new CreateTripSettlementMasterRequest(
            EmployeeId: 603,
            EmployeeNumber: "OP-E2-12",
            EmployeeFullName: "Mario Delgado",
            VehiclePlate: "99-CT-03",
            VehicleEconomicNumber: "TR-903",
            AssignmentOrderId: 2003,
            AssignmentOrderFolio: "ASIG-E2-2003",
            TripStartDateUtc: DateTime.UtcNow.AddDays(-3),
            TripEndDateUtc: DateTime.UtcNow.AddDays(-1),
            LoadedDistanceKm: 800m,
            EmptyDistanceKm: 0m,
            GrossFreightBilledAmount: 40000.00m,
            CommissionPercentage: 0.18m,
            FuelEfficiencyKmPerLiter: 2.30m,
            Observations: "Operación E2 Seguridad",
            Expenses: new List<CreateTripSettlementExpenseRequest>(),
            Bonuses: new List<CreateTripSettlementBonusRequest>()
        );

        var created = await service.CreateTripSettlementAsync(createReq);

        var reopenReq = new RequestSettlementReopeningRequest(
            ReasonForChange: "Ajuste manual de bonos",
            ProposedNewNetPayable: 8000.00m,
            RequestedByUsername: "operador_trafico",
            DirectorApprovalSignature: ""
        );

        var reopenResult = await service.RequestSettlementReopeningAsync(created.Value.Id, reopenReq);

        reopenResult.IsSuccess.Should().BeFalse();
        reopenResult.Error.Should().Contain("SETTLEMENT_REOPENING_REQUIRES_DIRECTOR_APPROVAL");
    }
}
