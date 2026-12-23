using System;
using System.Linq;
using System.Threading.Tasks;
using Vortex.Application.Dtos;
using Vortex.Domain.Entities;
using FluentAssertions;
using Xunit;

namespace Vortex.Tests.Features;

public class TripTrackingWorkflowTests : TripTrackingTestBase
{
    [Fact]
    public async Task ResolveIncidentAsync_ResolvingPanicIncident_RestoresMasterToEnTransito()
    {
        var (_, service, _) = CreateTestEnvironment(1);

        var createResult = await service.CreateTrackingAsync(new CreateTripTrackingMasterRequest(
            CompanyId: 1,
            AssignmentOrderId: 510,
            AssignmentOrderFolio: "ORD-2026-00510",
            EmployeeId: 20,
            EmployeeNumber: "EMP-0020",
            EmployeeFullName: "Guillermo Treviño",
            VehiclePlate: "11-JJ-1Q",
            VehicleEconomicNumber: "TR-110",
            TrailerPlate: "",
            TrailerEconomicNumber: "",
            OriginCity: "Monterrey",
            DestinationCity: "Reynosa",
            TotalDistanceKm: 220m,
            PlannedDepartureUtc: DateTime.UtcNow,
            PlannedEtaUtc: DateTime.UtcNow.AddHours(3),
            FirstControllerName: "monitoreo_central",
            Observations: "",
            Checkpoints: null
        ));

        await service.IngestGpsPingAsync(new IngestGpsPingRequest(
            MasterTrackingId: createResult.Value!.Id,
            Latitude: 25.80m,
            Longitude: -99.20m,
            SpeedKph: 0m,
            HeadingDegrees: 0m,
            OdometerKm: 50000m,
            FuelLevelPercentage: 80m,
            BatteryVoltage: 24.0m,
            InGeofence: true,
            GeofenceName: "Autopista Reynosa",
            PanicButtonPressed: true,
            DoorSensorOpen: false,
            JammerSignalDetected: false,
            AddressReverseGeocoded: "Km 80 Carr. Mty-Reynosa",
            RecordedAtUtc: DateTime.UtcNow
        ));

        var masterWithPanic = await service.GetByIdAsync(createResult.Value.Id);
        masterWithPanic.Value!.PanicAlertActive.Should().BeTrue();
        int incidentId = masterWithPanic.Value.Incidents.First(i => i.IncidentType == TrackingIncidentType.BotonPanicoActivado).Id;

        var resolveResult = await service.ResolveIncidentAsync(new ResolveTrackingIncidentRequest(
            IncidentId: incidentId,
            ResolutionNotes: "Contacto telefónico y visual confirmado. Falsa alarma por activación accidental de operador. Código de seguridad validado.",
            ResolvedByUsername: "supervisor_seguridad"
        ));

        resolveResult.IsSuccess.Should().BeTrue();

        var masterRestored = await service.GetByIdAsync(createResult.Value.Id);
        masterRestored.Value!.PanicAlertActive.Should().BeFalse();
        masterRestored.Value.Status.Should().Be(TripTrackingStatus.EnTransito);
        masterRestored.Value.SecurityRiskLevel.Should().Be(1);
    }

    [Fact]
    public async Task CloseTripTrackingAsync_RejectsClosure_WhenPanicAlertIsActive()
    {
        var (_, service, _) = CreateTestEnvironment(1);

        var createResult = await service.CreateTrackingAsync(new CreateTripTrackingMasterRequest(
            CompanyId: 1,
            AssignmentOrderId: 511,
            AssignmentOrderFolio: "ORD-2026-00511",
            EmployeeId: 21,
            EmployeeNumber: "EMP-0021",
            EmployeeFullName: "Samuel Morales",
            VehiclePlate: "22-KK-2P",
            VehicleEconomicNumber: "TR-111",
            TrailerPlate: "",
            TrailerEconomicNumber: "",
            OriginCity: "CDMX",
            DestinationCity: "Toluca",
            TotalDistanceKm: 65m,
            PlannedDepartureUtc: DateTime.UtcNow,
            PlannedEtaUtc: DateTime.UtcNow.AddHours(2),
            FirstControllerName: "monitoreo_central",
            Observations: "",
            Checkpoints: null
        ));

        await service.ReportIncidentAsync(new ReportTrackingIncidentRequest(
            MasterTrackingId: createResult.Value!.Id,
            IncidentType: TrackingIncidentType.BotonPanicoActivado,
            Severity: TrackingIncidentSeverity.Critica,
            Description: "Alerta de pánico encendida",
            ReportedByUsername: "sensor_cabina",
            Latitude: 19.35m,
            Longitude: -99.30m,
            LocationName: "La Marquesa"
        ));

        var closeResult = await service.CloseTripTrackingAsync(new CloseTripTrackingRequest(
            MasterTrackingId: createResult.Value!.Id,
            ActualArrivalUtc: DateTime.UtcNow,
            FirstControllerSignature: "monitoreo_central",
            SecondSupervisorSignature: null,
            ClosureNotes: "Fin de ruta"
        ));

        closeResult.IsSuccess.Should().BeFalse();
        closeResult.Error.Should().Contain("alerta de pánico");
    }

    [Fact]
    public async Task CloseTripTrackingAsync_RejectsClosure_WhenE2RequiresDualSignatureAndSecondMissing()
    {
        var (_, service, _) = CreateTestEnvironment(2);

        var createResult = await service.CreateTrackingAsync(new CreateTripTrackingMasterRequest(
            CompanyId: 2,
            AssignmentOrderId: 512,
            AssignmentOrderFolio: "ORD-2026-00512",
            EmployeeId: 22,
            EmployeeNumber: "EMP-0022",
            EmployeeFullName: "Gerardo Luna",
            VehiclePlate: "33-LL-3O",
            VehicleEconomicNumber: "TR-212",
            TrailerPlate: "44-MM-4N",
            TrailerEconomicNumber: "REM-312",
            OriginCity: "Manzanillo, COL",
            DestinationCity: "Guadalajara, JAL",
            TotalDistanceKm: 290m,
            PlannedDepartureUtc: DateTime.UtcNow,
            PlannedEtaUtc: DateTime.UtcNow.AddHours(5),
            FirstControllerName: "monitoreo_ctpat",
            Observations: "Contenedor marítimo Seguridad",
            Checkpoints: null
        ));

        var closeResult = await service.CloseTripTrackingAsync(new CloseTripTrackingRequest(
            MasterTrackingId: createResult.Value!.Id,
            ActualArrivalUtc: DateTime.UtcNow,
            FirstControllerSignature: "monitoreo_ctpat",
            SecondSupervisorSignature: null,
            ClosureNotes: "Llegada a patio GDL"
        ));

        closeResult.IsSuccess.Should().BeFalse();
        closeResult.Error.Should().Contain("doble firma");
    }

    [Fact]
    public async Task CloseTripTrackingAsync_SuccessfulClosure_GeneratesDigitalSealSha256AndConcludesTrip()
    {
        var (_, service, _) = CreateTestEnvironment(2);

        var createResult = await service.CreateTrackingAsync(new CreateTripTrackingMasterRequest(
            CompanyId: 2,
            AssignmentOrderId: 513,
            AssignmentOrderFolio: "ORD-2026-00513",
            EmployeeId: 23,
            EmployeeNumber: "EMP-0023",
            EmployeeFullName: "Armando Lozano",
            VehiclePlate: "44-NN-5M",
            VehicleEconomicNumber: "TR-213",
            TrailerPlate: "55-OO-6L",
            TrailerEconomicNumber: "REM-313",
            OriginCity: "Veracruz",
            DestinationCity: "Puebla",
            TotalDistanceKm: 280m,
            PlannedDepartureUtc: DateTime.UtcNow,
            PlannedEtaUtc: DateTime.UtcNow.AddHours(4),
            FirstControllerName: "controlador_ctpat",
            Observations: "Custodia satelital continua",
            Checkpoints: null
        ));

        var arrivalTime = DateTime.UtcNow;
        var closeResult = await service.CloseTripTrackingAsync(new CloseTripTrackingRequest(
            MasterTrackingId: createResult.Value!.Id,
            ActualArrivalUtc: arrivalTime,
            FirstControllerSignature: "controlador_ctpat_firma",
            SecondSupervisorSignature: "supervisor_ctpat_firma",
            ClosureNotes: "Entrega completa de carga sellada sin violaciones"
        ));

        closeResult.IsSuccess.Should().BeTrue();
        closeResult.Value!.Status.Should().Be(TripTrackingStatus.Concluido);
        closeResult.Value.RemainingDistanceKm.Should().Be(0m);
        closeResult.Value.CoveredDistanceKm.Should().Be(280m);
        closeResult.Value.DigitalSealSha256.Should().NotBeNullOrWhiteSpace();
        closeResult.Value.DigitalSealSha256.Length.Should().Be(64);
    }

    [Fact]
    public async Task GetDashboardSummaryAsync_CalculatesFleetMetricsAccurately()
    {
        var (_, service, _) = CreateTestEnvironment(1);

        var v1 = await service.CreateTrackingAsync(new CreateTripTrackingMasterRequest(
            1, 601, "ORD-2026-00601", 31, "EMP-0031", "Juan Perez", "11-AA-11", "TR-301", "", "",
            "CDMX", "QRO", 220m, DateTime.UtcNow, DateTime.UtcNow.AddHours(3), "c1", "", null));
        await service.IngestGpsPingAsync(new IngestGpsPingRequest(v1.Value!.Id, 20.1m, -99.5m, 80m, 0, 1000, 90, 24, true, "", false, false, false, "QRO", DateTime.UtcNow));

        var v2 = await service.CreateTrackingAsync(new CreateTripTrackingMasterRequest(
            1, 602, "ORD-2026-00602", 32, "EMP-0032", "Pedro Soto", "22-BB-22", "TR-302", "", "",
            "CDMX", "PUE", 130m, DateTime.UtcNow, DateTime.UtcNow.AddHours(2), "c1", "", null));
        await service.IngestGpsPingAsync(new IngestGpsPingRequest(v2.Value!.Id, 19.3m, -98.5m, 0m, 0, 2000, 70, 24, false, "", true, false, false, "Chalco", DateTime.UtcNow));

        var v3 = await service.CreateTrackingAsync(new CreateTripTrackingMasterRequest(
            1, 603, "ORD-2026-00603", 33, "EMP-0033", "Raul Diaz", "33-CC-33", "TR-303", "", "",
            "QRO", "SLP", 200m, DateTime.UtcNow.AddHours(-4), DateTime.UtcNow.AddHours(-1), "c1", "", null));
        await service.CloseTripTrackingAsync(new CloseTripTrackingRequest(v3.Value!.Id, DateTime.UtcNow, "c1", "s1", "Concluido en tiempo"));

        var summary = await service.GetDashboardSummaryAsync();

        summary.IsSuccess.Should().BeTrue();
        summary.Value!.TotalActiveTrips.Should().Be(2);
        summary.Value.HighRiskOrPanicTrips.Should().Be(1);
        summary.Value.CompletedTodayTrips.Should().Be(1);
        summary.Value.AverageFleetSpeedKph.Should().Be(80.0m);
    }
}
