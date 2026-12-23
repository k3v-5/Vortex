using System;
using System.Linq;
using System.Threading.Tasks;
using Vortex.Application.Dtos;
using Vortex.Domain.Entities;
using Vortex.Infrastructure.Policies;
using FluentAssertions;
using Xunit;

namespace Vortex.Tests.Features;

public class TripTrackingPolicyTests : TripTrackingTestBase
{
    [Fact]
    public async Task IngestGpsPingAsync_SpeedViolation_E1_DetectsSpeedingAbove95Kph()
    {
        var (_, service, _) = CreateTestEnvironment(1);

        var createResult = await service.CreateTrackingAsync(new CreateTripTrackingMasterRequest(
            CompanyId: 1,
            AssignmentOrderId: 506,
            AssignmentOrderFolio: "ORD-2026-00506",
            EmployeeId: 16,
            EmployeeNumber: "EMP-0016",
            EmployeeFullName: "Oscar Pineda",
            VehiclePlate: "67-FF-6U",
            VehicleEconomicNumber: "TR-106",
            TrailerPlate: "",
            TrailerEconomicNumber: "",
            OriginCity: "CDMX",
            DestinationCity: "Guadalajara",
            TotalDistanceKm: 550m,
            PlannedDepartureUtc: DateTime.UtcNow,
            PlannedEtaUtc: DateTime.UtcNow.AddHours(7),
            FirstControllerName: "monitoreo_central",
            Observations: "",
            Checkpoints: null
        ));

        var pingResult = await service.IngestGpsPingAsync(new IngestGpsPingRequest(
            MasterTrackingId: createResult.Value!.Id,
            Latitude: 19.85m,
            Longitude: -100.25m,
            SpeedKph: 105.0m,
            HeadingDegrees: 270.0m,
            OdometerKm: 230100m,
            FuelLevelPercentage: 75m,
            BatteryVoltage: 24.1m,
            InGeofence: true,
            GeofenceName: "Autopista de Occidente",
            PanicButtonPressed: false,
            DoorSensorOpen: false,
            JammerSignalDetected: false,
            AddressReverseGeocoded: "Km 110 Autopista México-Guadalajara",
            RecordedAtUtc: DateTime.UtcNow
        ));

        pingResult.IsSuccess.Should().BeTrue();

        var master = await service.GetByIdAsync(createResult.Value.Id);
        master.Value!.Incidents.Should().HaveCount(1);
        master.Value.Incidents.First().Description.Should().Contain("Exceso de velocidad: 105.0 km/h supera el límite normativo de 95.0 km/h");
    }

    [Fact]
    public async Task IngestGpsPingAsync_SpeedViolation_E2_CtpatStrictHazardousSpeedAbove80Kph()
    {
        var (_, service, _) = CreateTestEnvironment(2);

        var createResult = await service.CreateTrackingAsync(new CreateTripTrackingMasterRequest(
            CompanyId: 2,
            AssignmentOrderId: 507,
            AssignmentOrderFolio: "ORD-2026-00507",
            EmployeeId: 17,
            EmployeeNumber: "EMP-0017",
            EmployeeFullName: "Luis Morales",
            VehiclePlate: "78-GG-7T",
            VehicleEconomicNumber: "TR-201",
            TrailerPlate: "99-TT-2A",
            TrailerEconomicNumber: "TANK-301",
            OriginCity: "Altamira, TAMPS",
            DestinationCity: "Monterrey, N.L.",
            TotalDistanceKm: 520m,
            PlannedDepartureUtc: DateTime.UtcNow,
            PlannedEtaUtc: DateTime.UtcNow.AddHours(8),
            FirstControllerName: "monitoreo_ctpat",
            Observations: "Carga HazMat Químicos",
            Checkpoints: null
        ));

        var pingResult = await service.IngestGpsPingAsync(new IngestGpsPingRequest(
            MasterTrackingId: createResult.Value!.Id,
            Latitude: 23.55m,
            Longitude: -98.85m,
            SpeedKph: 86.0m,
            HeadingDegrees: 310.0m,
            OdometerKm: 180500m,
            FuelLevelPercentage: 90m,
            BatteryVoltage: 24.3m,
            InGeofence: true,
            GeofenceName: "Corredor HazMat Altamira",
            PanicButtonPressed: false,
            DoorSensorOpen: false,
            JammerSignalDetected: false,
            AddressReverseGeocoded: "Km 75 Carr. Tampico-Victoria",
            RecordedAtUtc: DateTime.UtcNow
        ));

        pingResult.IsSuccess.Should().BeTrue();

        var master = await service.GetByIdAsync(createResult.Value.Id);
        master.Value!.Incidents.Should().HaveCount(1);
        master.Value.Incidents.First().Description.Should().Contain("[TRACKING_SPEED_LIMIT_EXCEEDED]");
        master.Value.SecurityRiskLevel.Should().BeGreaterThanOrEqualTo(2);
    }

    [Fact]
    public async Task IngestGpsPingAsync_PanicButtonPressed_ActivatesPanicAlertAndCriticalRiskLevel()
    {
        var (_, service, _) = CreateTestEnvironment(1);

        var createResult = await service.CreateTrackingAsync(new CreateTripTrackingMasterRequest(
            CompanyId: 1,
            AssignmentOrderId: 508,
            AssignmentOrderFolio: "ORD-2026-00508",
            EmployeeId: 18,
            EmployeeNumber: "EMP-0018",
            EmployeeFullName: "Héctor Valenzuela",
            VehiclePlate: "89-HH-8S",
            VehicleEconomicNumber: "TR-108",
            TrailerPlate: "",
            TrailerEconomicNumber: "",
            OriginCity: "Puebla",
            DestinationCity: "Veracruz",
            TotalDistanceKm: 280m,
            PlannedDepartureUtc: DateTime.UtcNow,
            PlannedEtaUtc: DateTime.UtcNow.AddHours(4),
            FirstControllerName: "monitoreo_central",
            Observations: "Ruta Cumbres de Maltrata",
            Checkpoints: null
        ));

        var pingResult = await service.IngestGpsPingAsync(new IngestGpsPingRequest(
            MasterTrackingId: createResult.Value!.Id,
            Latitude: 18.82m,
            Longitude: -97.28m,
            SpeedKph: 0m,
            HeadingDegrees: 90.0m,
            OdometerKm: 99400m,
            FuelLevelPercentage: 65m,
            BatteryVoltage: 24.0m,
            InGeofence: false,
            GeofenceName: "",
            PanicButtonPressed: true,
            DoorSensorOpen: true,
            JammerSignalDetected: false,
            AddressReverseGeocoded: "Km 242 Autopista Puebla-Orizaba",
            RecordedAtUtc: DateTime.UtcNow
        ));

        pingResult.IsSuccess.Should().BeTrue();

        var master = await service.GetByIdAsync(createResult.Value.Id);
        master.Value!.PanicAlertActive.Should().BeTrue();
        master.Value.Status.Should().Be(TripTrackingStatus.AlertaCritica);
        master.Value.SecurityRiskLevel.Should().Be(3);
        master.Value.Incidents.Any(i => i.IncidentType == TrackingIncidentType.BotonPanicoActivado).Should().BeTrue();
    }

    [Fact]
    public async Task ReportIncidentAsync_UnauthorizedRouteDeviation_SetsRouteDeviationDetectedFlag()
    {
        var (_, service, _) = CreateTestEnvironment(1);

        var createResult = await service.CreateTrackingAsync(new CreateTripTrackingMasterRequest(
            CompanyId: 1,
            AssignmentOrderId: 509,
            AssignmentOrderFolio: "ORD-2026-00509",
            EmployeeId: 19,
            EmployeeNumber: "EMP-0019",
            EmployeeFullName: "Javier Cárdenas",
            VehiclePlate: "90-II-9R",
            VehicleEconomicNumber: "TR-109",
            TrailerPlate: "",
            TrailerEconomicNumber: "",
            OriginCity: "Saltillo",
            DestinationCity: "Torreón",
            TotalDistanceKm: 260m,
            PlannedDepartureUtc: DateTime.UtcNow,
            PlannedEtaUtc: DateTime.UtcNow.AddHours(4),
            FirstControllerName: "monitoreo_central",
            Observations: "",
            Checkpoints: null
        ));

        var incidentResult = await service.ReportIncidentAsync(new ReportTrackingIncidentRequest(
            MasterTrackingId: createResult.Value!.Id,
            IncidentType: TrackingIncidentType.DesvioRutaNoAutorizado,
            Severity: TrackingIncidentSeverity.Alta,
            Description: "Unidad salió del tramo de cuota e ingresó a brecha rural no autorizada",
            ReportedByUsername: "operador_geocercas",
            Latitude: 25.65m,
            Longitude: -101.85m,
            LocationName: "Desvío Ejido Paila"
        ));

        incidentResult.IsSuccess.Should().BeTrue();

        var master = await service.GetByIdAsync(createResult.Value.Id);
        master.Value!.RouteDeviationDetected.Should().BeTrue();
        master.Value.SecurityRiskLevel.Should().BeGreaterThanOrEqualTo(2);
    }

    [Fact]
    public async Task MultiTenant_DataIsolation_Company1CannotAccessCompany2Tracking()
    {
        string sharedDb = Guid.NewGuid().ToString();

        var (_, serviceCompany2, _) = CreateTestEnvironment(companyId: 2, dbName: sharedDb);
        var created = await serviceCompany2.CreateTrackingAsync(new CreateTripTrackingMasterRequest(
            CompanyId: 2,
            AssignmentOrderId: 701,
            AssignmentOrderFolio: "ORD-2026-00701",
            EmployeeId: 41,
            EmployeeNumber: "EMP-0041",
            EmployeeFullName: "David Silva",
            VehiclePlate: "55-PP-5K",
            VehicleEconomicNumber: "TR-501",
            TrailerPlate: "",
            TrailerEconomicNumber: "",
            OriginCity: "Monterrey",
            DestinationCity: "Laredo",
            TotalDistanceKm: 230m,
            PlannedDepartureUtc: DateTime.UtcNow,
            PlannedEtaUtc: DateTime.UtcNow.AddHours(3),
            FirstControllerName: "controlador_e2",
            Observations: "Viaje exclusivo Empresa 2",
            Checkpoints: null
        ));

        created.IsSuccess.Should().BeTrue();
        int tripId = created.Value!.Id;

        var (_, serviceCompany1, _) = CreateTestEnvironment(companyId: 1, dbName: sharedDb);
        var fetchResult = await serviceCompany1.GetByIdAsync(tripId);

        fetchResult.IsSuccess.Should().BeFalse();
        fetchResult.Error.Should().Contain("No se encontró la bitácora");
    }

    [Fact]
    public void Policy_SpecializedCtpatStrictRules_DirectUnitEvaluation()
    {
        var policy = new StrictProfileTripTrackingPolicy();

        var (speedingNormal, _) = policy.EvaluateSpeed(75m);
        speedingNormal.Should().BeFalse();

        var (speedingExcess, alertMsg) = policy.EvaluateSpeed(85m);
        speedingExcess.Should().BeTrue();
        alertMsg.Should().Contain("[TRACKING_SPEED_LIMIT_EXCEEDED]");

        var (deviatedNormal, _) = policy.EvaluateRouteDeviation(350m);
        deviatedNormal.Should().BeFalse();

        var (deviatedExcess, devMsg) = policy.EvaluateRouteDeviation(750m);
        deviatedExcess.Should().BeTrue();
        devMsg.Should().Contain("[TRACKING_UNAUTHORIZED_ROUTE_DEVIATION]");

        var planned = DateTime.UtcNow;
        var (delayedNormal, _, _) = policy.EvaluateCheckpointEta(planned, planned.AddMinutes(10));
        delayedNormal.Should().BeFalse();

        var (delayedExcess, delayMins, slaMsg) = policy.EvaluateCheckpointEta(planned, planned.AddMinutes(25));
        delayedExcess.Should().BeTrue();
        delayMins.Should().Be(25);
        slaMsg.Should().Contain("[TRACKING_STRICT_SLA_EXCEEDED]");

        var (closeAllowedPanic, codePanic, _) = policy.ValidateTripClosure(hasPanicAlert: true, hasUnresolvedCriticalIncidents: false, isDualAuthorized: true);
        closeAllowedPanic.Should().BeFalse();
        codePanic.Should().Be("TRACKING_PANIC_ALERT_ACTIVE");

        var (closeAllowedDual, codeDual, _) = policy.ValidateTripClosure(hasPanicAlert: false, hasUnresolvedCriticalIncidents: false, isDualAuthorized: false);
        closeAllowedDual.Should().BeFalse();
        codeDual.Should().Be("TRACKING_DUAL_CLOSURE_REQUIRED");
    }
}
