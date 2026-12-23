using System;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Features.CustomerPortalTracking.Dtos;
using Vortex.Application.Tenancy;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Policies;
using Vortex.Infrastructure.Services;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Moq;
using Xunit;

namespace Vortex.Tests.Features;

public class CustomerPortalTrackingPhase195Tests
{
    private VortexDbContext CreateInMemoryDbContext(string dbName)
    {
        var options = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase(databaseName: dbName)
            .Options;
        return new VortexDbContext(options);
    }

    private (CustomerPortalTrackingService service, VortexDbContext db, Mock<ITenantPolicyProvider> policyMock) CreateTestHarness(string dbName)
    {
        var db = CreateInMemoryDbContext(dbName);
        var policyMock = new Mock<ITenantPolicyProvider>();

        policyMock.Setup(p => p.GetPolicy<ICustomerPortalTrackingPolicy>(1))
            .Returns(new DefaultCustomerPortalTrackingPolicy());

        policyMock.Setup(p => p.GetPolicy<ICustomerPortalTrackingPolicy>(2))
            .Returns(new StrictProfileCustomerPortalTrackingPolicy());

        var service = new CustomerPortalTrackingService(db, policyMock.Object);
        return (service, db, policyMock);
    }

    [Fact]
    public async Task GetPortalKpisAsync_ReturnsCalculatedKpis_WhenInvoked()
    {

        var (service, db, _) = CreateTestHarness("KpisDb_" + Guid.NewGuid());
        db.CustomerPortalAccounts.Add(new CustomerPortalAccount { CompanyId = 1, Username = "user1", IsActive = true });
        db.CustomerPortalAccounts.Add(new CustomerPortalAccount { CompanyId = 1, Username = "user2", IsActive = true });
        db.FreightShipmentTrackings.Add(new FreightShipmentTracking { CompanyId = 1, ShipmentFolio = "SHP-001", CurrentStatus = "EN_TRANSITO" });
        db.FreightShipmentTrackings.Add(new FreightShipmentTracking { CompanyId = 1, ShipmentFolio = "SHP-002", CurrentStatus = "ENTREGADO" });
        db.DeliveryProofEvidences.Add(new DeliveryProofEvidence { CompanyId = 1, ShipmentFolio = "SHP-002", IsValidatedByAudit = true });
        db.SuatSecurityAlerts.Add(new SuatSecurityAlert { CompanyId = 1, ShipmentFolio = "SHP-001", IsResolved = false });
        await db.SaveChangesAsync();

        var result = await service.GetPortalKpisAsync(1);

        result.IsSuccess.Should().BeTrue();
        result.Value.TotalActivePortalUsers.Should().Be(2);
        result.Value.ActiveShipmentsInTransit.Should().Be(1);
        result.Value.DeliveredOnTimeCount.Should().Be(1);
        result.Value.VerifiedPodEvidencesCount.Should().Be(1);
        result.Value.ActiveSuatSecurityAlerts.Should().Be(1);
    }

    [Fact]
    public async Task CreatePortalAccount_CreatesAccount_WhenRequestIsValid()
    {

        var (service, _, _) = CreateTestHarness("CreateAccDb_" + Guid.NewGuid());
        var request = new CreateCustomerPortalAccountRequest(
            Username: "extranet.cliente",
            Email: "logistica@cliente.com",
            Password: "SecurePassword123!",
            CustomerId: 50,
            CustomerName: "Walmart México Logistics",
            ContactName: "Lic. Roberto González",
            PhoneNumber: "5512345678",
            AllowedModules: "TRACKING,POD,INVOICES",
            RestrictToOwnBranches: true,
            AllowedBranchCodes: "CEDIS_NORTE,CEDIS_SUR"
        );

        var result = await service.CreatePortalAccountAsync(1, request);

        result.IsSuccess.Should().BeTrue();
        result.Value.Username.Should().Be("extranet.cliente");
        result.Value.CustomerName.Should().Be("Walmart México Logistics");
        result.Value.IsActive.Should().BeTrue();
    }

    [Fact]
    public async Task CreatePortalAccount_Fails_WhenUsernameAlreadyExists()
    {

        var (service, _, _) = CreateTestHarness("DupAccDb_" + Guid.NewGuid());
        var request = new CreateCustomerPortalAccountRequest(
            Username: "user.duplicate",
            Email: "uno@correo.com",
            Password: "Pass",
            CustomerId: 10,
            CustomerName: "Cliente 1",
            ContactName: "Contacto",
            PhoneNumber: "123",
            AllowedModules: "ALL",
            RestrictToOwnBranches: false,
            AllowedBranchCodes: ""
        );
        await service.CreatePortalAccountAsync(1, request);

        var duplicateResult = await service.CreatePortalAccountAsync(1, request);

        duplicateResult.IsSuccess.Should().BeFalse();
        duplicateResult.Error.Should().Contain("Ya existe una cuenta de portal");
    }

    [Fact]
    public async Task DefaultPolicy_DoesNotMaskOperatorName()
    {

        var policy = new DefaultCustomerPortalTrackingPolicy();

        var masked = policy.MaskOperatorName("Juan Carlos Pérez");

        masked.Should().Be("Juan Carlos Pérez");
    }

    [Fact]
    public async Task SpecializedPolicy_MasksOperatorName_ForPrivacy()
    {

        var policy = new StrictProfileCustomerPortalTrackingPolicy();

        var masked = policy.MaskOperatorName("Juan Carlos Pérez");

        masked.Should().Be("Juan P. (CONFIDENCIAL)");
    }

    [Fact]
    public async Task CreateShipment_Succeeds_AndMasksOperatorUnderSpecializedPolicy()
    {

        var (service, _, _) = CreateTestHarness("ShipmentPolicyDb_" + Guid.NewGuid());
        var request = new CreateFreightShipmentRequest(
            ShipmentFolio: "FTE-2026-9901",
            OrderId: 101,
            CustomerId: 25,
            CustomerName: "Grupo Bimbo",
            OriginCity: "Monterrey",
            DestinationCity: "Guadalajara",
            VehicleUnitEconomic: "TR-105",
            TrailerEconomic: "REM-204",
            OperatorName: "Mateo Hernández",
            ScheduledPickupUtc: DateTime.UtcNow,
            EstimatedDeliveryUtc: DateTime.UtcNow.AddDays(1),
            TotalDistanceKm: 780m,
            IsHazmat: false,
            IsTemperatureControlled: true,
            DestinationAddress: "Parque Industrial El Salto, Nave 4"
        );

        var result = await service.CreateShipmentAsync(2, request);

        result.IsSuccess.Should().BeTrue();
        result.Value.ShipmentFolio.Should().Be("FTE-2026-9901");
        result.Value.OperatorName.Should().Be("Mateo H. (CONFIDENCIAL)");
    }

    [Fact]
    public async Task RecordGpsPosition_UpdatesLastKnownPositionInShipment()
    {

        var (service, db, _) = CreateTestHarness("GpsDb_" + Guid.NewGuid());
        var shipment = new FreightShipmentTracking
        {
            CompanyId = 1,
            ShipmentFolio = "FTE-GPS-10",
            CustomerName = "Cemex",
            VehicleUnitEconomic = "TR-50",
            CurrentStatus = "EN_TRANSITO"
        };
        db.FreightShipmentTrackings.Add(shipment);
        await db.SaveChangesAsync();

        var gpsRequest = new RecordGpsPositionRequest(
            VehicleUnitEconomic: "TR-50",
            TrailerEconomic: "REM-01",
            ShipmentId: shipment.Id,
            Latitude: 25.6866m,
            Longitude: -100.3161m,
            SpeedKmh: 82.5m,
            HeadingDegrees: 180m,
            BatteryPercent: 95,
            IgnitionOn: true,
            NearestLocationName: "Monterrey, N.L.",
            GeocodedAddress: "Autopista Monterrey-Saltillo Km 45",
            TelematicsProvider: "AVL_TRANSTEK",
            TemperatureSensorsAvg: -18.5m
        );

        var result = await service.CreateGpsPositionAsync(1, gpsRequest);

        result.IsSuccess.Should().BeTrue();
        var updatedShipment = await db.FreightShipmentTrackings.FindAsync(shipment.Id);
        updatedShipment!.LastKnownLatitude.Should().Be(25.6866m);
        updatedShipment.LastKnownLongitude.Should().Be(-100.3161m);
        updatedShipment.CurrentTemperatureCelsius.Should().Be(-18.5m);
    }

    [Fact]
    public async Task RecordCheckpointEvent_UpdatesShipmentStatusAndProgress_WhenPodSigned()
    {

        var (service, db, _) = CreateTestHarness("CheckpointDb_" + Guid.NewGuid());
        var shipment = new FreightShipmentTracking
        {
            CompanyId = 1,
            ShipmentFolio = "FTE-CHK-01",
            CustomerName = "Soriana",
            CurrentStatus = "EN_TRANSITO",
            ProgressPercent = 50m
        };
        db.FreightShipmentTrackings.Add(shipment);
        await db.SaveChangesAsync();

        var checkpointRequest = new RecordCheckpointEventRequest(
            ShipmentId: shipment.Id,
            EventCode: "POD_FIRMADO",
            EventDescription: "Entrega completa y firma de remisión con sello",
            LocationName: "CEDIS Soriana Salinas Victoria",
            Latitude: 25.95m,
            Longitude: -100.28m,
            RecordedBy: "OPERADOR",
            IsDeviation: false,
            Comments: "Recibió guardia nocturna conforme"
        );

        var result = await service.CreateCheckpointEventAsync(1, checkpointRequest);

        result.IsSuccess.Should().BeTrue();
        var updatedShipment = await db.FreightShipmentTrackings.FindAsync(shipment.Id);
        updatedShipment!.CurrentStatus.Should().Be("ENTREGADO");
        updatedShipment.ProgressPercent.Should().Be(100m);
        updatedShipment.ActualDeliveryUtc.Should().NotBeNull();
    }

    [Fact]
    public async Task RegisterDeliveryProof_Fails_WhenFileExceedsPolicySizeLimit()
    {

        var (service, db, _) = CreateTestHarness("PodLimitDb_" + Guid.NewGuid());
        var shipment = new FreightShipmentTracking
        {
            CompanyId = 1,
            ShipmentFolio = "FTE-POD-LIMIT",
            CustomerName = "Oxxo"
        };
        db.FreightShipmentTrackings.Add(shipment);
        await db.SaveChangesAsync();

        var request = new RegisterDeliveryProofRequest(
            ShipmentId: shipment.Id,
            CustomerId: 1,
            DocumentType: "POD_FIRMADO",
            OriginalFileName: "evidencia_pesada.pdf",
            StorageRelativePath: "/pod/2026/evidencia_pesada.pdf",
            FileSizeBytes: 15 * 1024 * 1024,
            FileSha256Hash: "SHA256DUMMYHASH12345",
            ReceivedByPersonName: "Juan Pérez",
            ReceiverComments: "Sello legible"
        );

        var result = await service.CreateDeliveryProofEvidenceAsync(1, request);

        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Contain("tamaño máximo permitido");
    }

    [Fact]
    public async Task RegisterDeliveryProof_Succeeds_WhenWithinPolicyLimit()
    {

        var (service, db, _) = CreateTestHarness("PodOkDb_" + Guid.NewGuid());
        var shipment = new FreightShipmentTracking
        {
            CompanyId = 1,
            ShipmentFolio = "FTE-POD-OK",
            CustomerName = "Oxxo"
        };
        db.FreightShipmentTrackings.Add(shipment);
        await db.SaveChangesAsync();

        var request = new RegisterDeliveryProofRequest(
            ShipmentId: shipment.Id,
            CustomerId: 1,
            DocumentType: "SELLO_VIGILANCIA",
            OriginalFileName: "sello_vigilancia.jpg",
            StorageRelativePath: "/pod/2026/sello_vigilancia.jpg",
            FileSizeBytes: 2 * 1024 * 1024,
            FileSha256Hash: "SHA256OK123456",
            ReceivedByPersonName: "Vigilante Sánchez",
            ReceiverComments: "Entrada y salida sellada"
        );

        var result = await service.CreateDeliveryProofEvidenceAsync(1, request);

        result.IsSuccess.Should().BeTrue();
        result.Value.OriginalFileName.Should().Be("sello_vigilancia.jpg");
        result.Value.IsValidatedByAudit.Should().BeTrue();
    }

    [Fact]
    public async Task ResolveSuatAlertAsync_MarksAlertAsResolved_WithNotes()
    {

        var (service, db, _) = CreateTestHarness("SuatDb_" + Guid.NewGuid());
        var alert = new SuatSecurityAlert
        {
            CompanyId = 1,
            ShipmentFolio = "FTE-SUAT-10",
            AlertType = "PARADA_NO_AUTORIZADA",
            Severity = "ALTA",
            IsResolved = false
        };
        db.SuatSecurityAlerts.Add(alert);
        await db.SaveChangesAsync();

        var resolveRequest = new ResolveSuatAlertRequest(
            AlertId: alert.Id,
            ResolutionNotes: "Operador se comunicó por radio; parada técnica justificada por ponchadura de llanta",
            ResolvedBy: "MONITOR_CABINA"
        );

        var result = await service.ResolveSuatAlertAsync(1, resolveRequest);

        result.IsSuccess.Should().BeTrue();
        result.Value.IsResolved.Should().BeTrue();
        result.Value.ResolutionNotes.Should().Contain("parada técnica justificada");
        result.Value.ResolvedBy.Should().Be("MONITOR_CABINA");
    }

    [Fact]
    public void GeofencePolicy_IsWithinGeofence_EvaluatesCorrectly()
    {

        var policy = new DefaultCustomerPortalTrackingPolicy();
        decimal centerLat = 25.6866m;
        decimal centerLon = -100.3161m;
        decimal radiusMeters = 500m;

        decimal insideLat = 25.6870m;
        decimal insideLon = -100.3161m;

        decimal outsideLat = 25.7500m;
        decimal outsideLon = -100.3161m;

        policy.IsWithinGeofence(insideLat, insideLon, centerLat, centerLon, radiusMeters).Should().BeTrue();
        policy.IsWithinGeofence(outsideLat, outsideLon, centerLat, centerLon, radiusMeters).Should().BeFalse();
    }
}
