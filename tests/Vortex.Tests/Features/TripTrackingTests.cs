using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Vortex.Application.Dtos;
using Vortex.Domain.Entities;
using FluentAssertions;
using Xunit;

namespace Vortex.Tests.Features;

public class TripTrackingTests : TripTrackingTestBase
{
    [Fact]
    public async Task CreateTrackingAsync_ValidNationalTrip_CreatesMasterWithFolioAndPendingCheckpoints()
    {
        var (_, service, _) = CreateTestEnvironment(1);

        var request = new CreateTripTrackingMasterRequest(
            CompanyId: 1,
            AssignmentOrderId: 501,
            AssignmentOrderFolio: "ORD-2026-00501",
            EmployeeId: 10,
            EmployeeNumber: "EMP-0010",
            EmployeeFullName: "Carlos Mendoza Silva",
            VehiclePlate: "98-AA-1X",
            VehicleEconomicNumber: "TR-101",
            TrailerPlate: "77-TY-9Z",
            TrailerEconomicNumber: "REM-201",
            OriginCity: "Ciudad de México",
            DestinationCity: "Monterrey, N.L.",
            TotalDistanceKm: 920.00m,
            PlannedDepartureUtc: DateTime.UtcNow.AddHours(1),
            PlannedEtaUtc: DateTime.UtcNow.AddHours(16),
            FirstControllerName: "monitoreo_central",
            Observations: "Ruta prioritaria corredor industrial 57D",
            Checkpoints: new List<CreateTripTrackingCheckpointItem>
            {
                new(1, "Caseta Palmillas QRO", "San Juan del Río", "Querétaro", 160m, 20.35m, -99.98m, DateTime.UtcNow.AddHours(3), DateTime.UtcNow.AddHours(3).AddMinutes(15)),
                new(2, "Paradero San Luis Potosí", "San Luis Potosí", "SLP", 420m, 22.15m, -100.98m, DateTime.UtcNow.AddHours(7), DateTime.UtcNow.AddHours(7).AddMinutes(45)),
                new(3, "Caseta Los Chorros", "Arteaga", "Coahuila", 780m, 25.38m, -100.75m, DateTime.UtcNow.AddHours(13), DateTime.UtcNow.AddHours(13).AddMinutes(15))
            }
        );

        var result = await service.CreateTrackingAsync(request);

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value!.Folio.Should().StartWith($"TRK-{DateTime.UtcNow:yyyyMM}-");
        result.Value.Folio.Should().EndWith("00001");
        result.Value.Status.Should().Be(TripTrackingStatus.Programado);
        result.Value.CoveredDistanceKm.Should().Be(0m);
        result.Value.RemainingDistanceKm.Should().Be(920.00m);
        result.Value.Checkpoints.Should().HaveCount(3);
        result.Value.CurrentCheckpointName.Should().Be("Caseta Palmillas QRO");
        result.Value.Checkpoints.All(c => c.Status == CheckpointStatus.Pendiente).Should().BeTrue();
    }

    [Fact]
    public async Task CreateTrackingAsync_ValidationFails_WhenDestinationEmpty()
    {
        var (_, service, _) = CreateTestEnvironment(1);

        var invalidRequest = new CreateTripTrackingMasterRequest(
            CompanyId: 1,
            AssignmentOrderId: 502,
            AssignmentOrderFolio: "ORD-2026-00502",
            EmployeeId: 11,
            EmployeeNumber: "EMP-0011",
            EmployeeFullName: "Alejandro Ruiz",
            VehiclePlate: "12-BB-2Y",
            VehicleEconomicNumber: "TR-102",
            TrailerPlate: "",
            TrailerEconomicNumber: "",
            OriginCity: "Guadalajara",
            DestinationCity: "",
            TotalDistanceKm: 500m,
            PlannedDepartureUtc: DateTime.UtcNow.AddHours(1),
            PlannedEtaUtc: DateTime.UtcNow.AddHours(9),
            FirstControllerName: "monitoreo_central",
            Observations: "",
            Checkpoints: null
        );

        var result = await service.CreateTrackingAsync(invalidRequest);

        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Contain("ciudad de destino");
    }

    [Fact]
    public async Task RecordCheckpointArrivalAsync_UpdatesProgressAndSetsStatusEnTransito()
    {
        var (_, service, _) = CreateTestEnvironment(1);

        var createResult = await service.CreateTrackingAsync(new CreateTripTrackingMasterRequest(
            CompanyId: 1,
            AssignmentOrderId: 503,
            AssignmentOrderFolio: "ORD-2026-00503",
            EmployeeId: 12,
            EmployeeNumber: "EMP-0012",
            EmployeeFullName: "Roberto Gomez",
            VehiclePlate: "34-CC-3Z",
            VehicleEconomicNumber: "TR-103",
            TrailerPlate: "55-KK-1A",
            TrailerEconomicNumber: "REM-203",
            OriginCity: "CDMX",
            DestinationCity: "Nuevo Laredo",
            TotalDistanceKm: 1100.00m,
            PlannedDepartureUtc: DateTime.UtcNow,
            PlannedEtaUtc: DateTime.UtcNow.AddHours(18),
            FirstControllerName: "monitoreo_central",
            Observations: "Ruta frontera",
            Checkpoints: new List<CreateTripTrackingCheckpointItem>
            {
                new(1, "Caseta Palmillas QRO", "San Juan del Río", "Querétaro", 160m, 20.35m, -99.98m, DateTime.UtcNow.AddHours(2), DateTime.UtcNow.AddHours(2).AddMinutes(15)),
                new(2, "Matehuala Paradero", "Matehuala", "SLP", 580m, 23.64m, -100.64m, DateTime.UtcNow.AddHours(9), DateTime.UtcNow.AddHours(9).AddMinutes(30))
            }
        ));

        createResult.IsSuccess.Should().BeTrue();
        int checkpointId = createResult.Value!.Checkpoints.First().Id;

        var arrivalTime = DateTime.UtcNow.AddHours(2);
        var arrivalResult = await service.CreateCheckpointArrivalAsync(new RecordCheckpointArrivalRequest(
            CheckpointId: checkpointId,
            ActualArrivalUtc: arrivalTime,
            ActualDepartureUtc: arrivalTime.AddMinutes(10),
            Notes: "Paso de caseta sin contratiempos"
        ));

        arrivalResult.IsSuccess.Should().BeTrue();
        arrivalResult.Value!.Status.Should().Be(CheckpointStatus.Completado);

        var updatedMaster = await service.GetByIdAsync(createResult.Value.Id);
        updatedMaster.IsSuccess.Should().BeTrue();
        updatedMaster.Value!.Status.Should().Be(TripTrackingStatus.EnTransito);
        updatedMaster.Value.CoveredDistanceKm.Should().Be(160m);
        updatedMaster.Value.RemainingDistanceKm.Should().Be(940m);
        updatedMaster.Value.CurrentCheckpointName.Should().Be("Caseta Palmillas QRO");
    }

    [Fact]
    public async Task RecordCheckpointArrivalAsync_DetectsDelayAndRegistersIncident_WhenDelayExceedsTolerance()
    {
        var (_, service, _) = CreateTestEnvironment(1);

        var plannedArrival = DateTime.UtcNow.AddHours(2);
        var createResult = await service.CreateTrackingAsync(new CreateTripTrackingMasterRequest(
            CompanyId: 1,
            AssignmentOrderId: 504,
            AssignmentOrderFolio: "ORD-2026-00504",
            EmployeeId: 14,
            EmployeeNumber: "EMP-0014",
            EmployeeFullName: "Francisco Vega",
            VehiclePlate: "45-DD-4W",
            VehicleEconomicNumber: "TR-104",
            TrailerPlate: "",
            TrailerEconomicNumber: "",
            OriginCity: "Toluca",
            DestinationCity: "Puebla",
            TotalDistanceKm: 200m,
            PlannedDepartureUtc: DateTime.UtcNow,
            PlannedEtaUtc: DateTime.UtcNow.AddHours(4),
            FirstControllerName: "monitoreo_central",
            Observations: "Carga consolidada",
            Checkpoints: new List<CreateTripTrackingCheckpointItem>
            {
                new(1, "Caseta Chalco", "Chalco", "EDOMEX", 50m, 19.26m, -98.89m, plannedArrival, plannedArrival.AddMinutes(15))
            }
        ));

        int checkpointId = createResult.Value!.Checkpoints.First().Id;

        var lateArrival = plannedArrival.AddMinutes(90);
        var arrivalResult = await service.CreateCheckpointArrivalAsync(new RecordCheckpointArrivalRequest(
            CheckpointId: checkpointId,
            ActualArrivalUtc: lateArrival,
            ActualDepartureUtc: null,
            Notes: "Tráfico detenido por obras en pista"
        ));

        arrivalResult.IsSuccess.Should().BeTrue();
        arrivalResult.Value!.DwellTimeMinutes.Should().Be(90);

        var master = await service.GetByIdAsync(createResult.Value.Id);
        master.Value!.DelayMinutes.Should().Be(90);
        master.Value.Incidents.Should().HaveCount(1);
        master.Value.Incidents.First().IncidentType.Should().Be(TrackingIncidentType.RetrasoCargaDescarga);
    }

    [Fact]
    public async Task IngestGpsPingAsync_NormalSpeed_UpdatesTelemetryAndPositions()
    {
        var (_, service, _) = CreateTestEnvironment(1);

        var createResult = await service.CreateTrackingAsync(new CreateTripTrackingMasterRequest(
            CompanyId: 1,
            AssignmentOrderId: 505,
            AssignmentOrderFolio: "ORD-2026-00505",
            EmployeeId: 15,
            EmployeeNumber: "EMP-0015",
            EmployeeFullName: "Manuel Serrano",
            VehiclePlate: "56-EE-5V",
            VehicleEconomicNumber: "TR-105",
            TrailerPlate: "",
            TrailerEconomicNumber: "",
            OriginCity: "Querétaro",
            DestinationCity: "San Luis Potosí",
            TotalDistanceKm: 210m,
            PlannedDepartureUtc: DateTime.UtcNow,
            PlannedEtaUtc: DateTime.UtcNow.AddHours(3),
            FirstControllerName: "monitoreo_central",
            Observations: "",
            Checkpoints: null
        ));

        var pingResult = await service.IngestGpsPingAsync(new IngestGpsPingRequest(
            MasterTrackingId: createResult.Value!.Id,
            Latitude: 21.1540m,
            Longitude: -100.8520m,
            SpeedKph: 78.5m,
            HeadingDegrees: 340.0m,
            OdometerKm: 145230m,
            FuelLevelPercentage: 88.0m,
            BatteryVoltage: 24.2m,
            InGeofence: true,
            GeofenceName: "Corredor Carretera 57",
            PanicButtonPressed: false,
            DoorSensorOpen: false,
            JammerSignalDetected: false,
            AddressReverseGeocoded: "Km 45 Carr. 57, San José Iturbide, GTO",
            RecordedAtUtc: DateTime.UtcNow
        ));

        pingResult.IsSuccess.Should().BeTrue();

        var master = await service.GetByIdAsync(createResult.Value.Id);
        master.Value!.LastSpeedKph.Should().Be(78.5m);
        master.Value.LastFuelLevelPercentage.Should().Be(88.0m);
        master.Value.LastLocationDescription.Should().Be("Km 45 Carr. 57, San José Iturbide, GTO");
        master.Value.Status.Should().Be(TripTrackingStatus.EnTransito);
    }
}
