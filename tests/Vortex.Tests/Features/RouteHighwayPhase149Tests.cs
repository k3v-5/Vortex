using System;
using System.Linq;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Xunit;
using Vortex.Application.Features.RouteHighway.Dtos;
using Vortex.Application.Features.RouteHighway.Validators;
using Vortex.Application.Tenancy;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Policies;
using Vortex.Infrastructure.Services;

namespace Vortex.Tests.Features;

public class RouteHighwayPhase149Tests : IDisposable
{
    private readonly VortexDbContext _dbContext;
    private readonly Mock<ITenantContext> _tenantContextMock;
    private readonly Mock<ITenantPolicyProvider> _policyProviderMock;
    private readonly RouteHighwayService _service;

    public RouteHighwayPhase149Tests()
    {
        var options = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase(databaseName: $"RouteHighwayTests_{Guid.NewGuid()}")
            .Options;

        _tenantContextMock = new Mock<ITenantContext>();
        _tenantContextMock.Setup(s => s.CurrentCompanyId).Returns(1);

        _policyProviderMock = new Mock<ITenantPolicyProvider>();
        var defaultPolicy = new DefaultHighwaySegmentPolicy();
        var specializedPolicy = new StrictProfileHighwaySegmentPolicy();

        _policyProviderMock
            .Setup(p => p.GetPolicy<IHighwaySegmentPolicy>(1))
            .Returns(defaultPolicy);
        _policyProviderMock
            .Setup(p => p.GetPolicy<IHighwaySegmentPolicy>(2))
            .Returns(specializedPolicy);

        _dbContext = new VortexDbContext(options, _tenantContextMock.Object);

        _service = new RouteHighwayService(
            _dbContext,
            _tenantContextMock.Object,
            _policyProviderMock.Object,
            new CreateOrUpdateHighwaySegmentValidator(),
            new CreateOrUpdateGeographicLocalityValidator(),
            new RegisterMovementClassificationValidator(),
            new RegisterTrajectoryGeometryValidator(),
            new CreateHighwayRouteCheckpointValidator(),
            NullLogger<RouteHighwayService>.Instance);
    }

    public void Dispose()
    {
        _dbContext.Database.EnsureDeleted();
        _dbContext.Dispose();
    }

    [Fact]
    public async Task CreateSegment_ValidPayload_CreatesSegment_Successfully()
    {

        var origin = new GeographicLocality
        {
            CompanyId = 1,
            LocalityCode = "LOC-MTY",
            Name = "Monterrey Norte",
            State = "Nuevo León",
            Latitude = 25.6866,
            Longitude = -100.3161
        };
        var dest = new GeographicLocality
        {
            CompanyId = 1,
            LocalityCode = "LOC-NLD",
            Name = "Nuevo Laredo Puente III",
            State = "Tamaulipas",
            Latitude = 27.4862,
            Longitude = -99.5058
        };
        _dbContext.GeographicLocalities.AddRange(origin, dest);
        await _dbContext.SaveChangesAsync();

        var payload = new CreateOrUpdateHighwaySegmentPayload(
            SegmentCode: "TR-MTY-NLD-01",
            SegmentName: "Corredor Monterrey - Nuevo Laredo Autopista",
            OriginLocalityId: origin.Id,
            DestinationLocalityId: dest.Id,
            DistanceKm: 220.5m,
            DistanceMiles: 137.0m,
            StandardTransitHours: 2.75m,
            FullTransitHours: 3.5m,
            FuelEfficiencySingle: 2.85m,
            FuelEfficiencyFull: 2.10m,
            IsCriticalRoute: true,
            IsEmptyReturn: false,
            AvoidTollBooths: false,
            SctHighwayConfiguration: "T3S2R4",
            IsHazmatCertified: true,
            EncodedPolyline: "u}~vFvydzO...",
            HighwayGroup: "CORREDOR_NORESTE",
            TollBoothSummary: "Caseta Sabinas Hidalgo",
            EstimatedTollCostMxn: 450.0m,
            Notes: "Ruta de alta seguridad Seguridad"
        );

        var result = await _service.CreateOrUpdateSegmentAsync(null, payload);

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value!.SegmentCode.Should().Be("TR-MTY-NLD-01");
        result.Value.DistanceKm.Should().Be(220.5m);
        result.Value.IsCriticalRoute.Should().BeTrue();
    }

    [Fact]
    public async Task CreateSegment_EmptySegmentCode_ReturnsValidationError()
    {

        var payload = new CreateOrUpdateHighwaySegmentPayload(
            SegmentCode: "", 
            SegmentName: "Tramo Sin Codigo",
            OriginLocalityId: 1,
            DestinationLocalityId: 2,
            DistanceKm: 100m,
            DistanceMiles: 62m,
            StandardTransitHours: 1.5m,
            FullTransitHours: 2.0m,
            FuelEfficiencySingle: 2.8m,
            FuelEfficiencyFull: 2.1m,
            IsCriticalRoute: false,
            IsEmptyReturn: false,
            AvoidTollBooths: false,
            SctHighwayConfiguration: "T3S2",
            IsHazmatCertified: false,
            EncodedPolyline: null,
            HighwayGroup: null,
            TollBoothSummary: null,
            EstimatedTollCostMxn: null,
            Notes: null
        );

        var result = await _service.CreateOrUpdateSegmentAsync(null, payload);

        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Contain("El código del tramo carretero es obligatorio");
    }

    [Fact]
    public async Task CreateSegment_IdenticalOriginAndDestination_ReturnsValidationError()
    {

        var payload = new CreateOrUpdateHighwaySegmentPayload(
            SegmentCode: "TR-MISMA-LOC",
            SegmentName: "Tramo Origen Igual Destino",
            OriginLocalityId: 5,
            DestinationLocalityId: 5, 
            DistanceKm: 50m,
            DistanceMiles: 31m,
            StandardTransitHours: 1.0m,
            FullTransitHours: 1.2m,
            FuelEfficiencySingle: 2.8m,
            FuelEfficiencyFull: 2.1m,
            IsCriticalRoute: false,
            IsEmptyReturn: false,
            AvoidTollBooths: false,
            SctHighwayConfiguration: "T3S2",
            IsHazmatCertified: false,
            EncodedPolyline: null,
            HighwayGroup: null,
            TollBoothSummary: null,
            EstimatedTollCostMxn: null,
            Notes: null
        );

        var result = await _service.CreateOrUpdateSegmentAsync(null, payload);

        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Contain("La localidad de origen y destino no pueden ser iguales");
    }

    [Fact]
    public async Task CreateSegment_SpecializedPolicy_CriticalRouteWithoutTolls_IsRejected()
    {

        _tenantContextMock.Setup(s => s.CurrentCompanyId).Returns(2);

        var origin = new GeographicLocality { CompanyId = 2, LocalityCode = "LOC-QRO", Name = "Querétaro", State = "QRO" };
        var dest = new GeographicLocality { CompanyId = 2, LocalityCode = "LOC-SLP", Name = "San Luis Potosí", State = "SLP" };
        _dbContext.GeographicLocalities.AddRange(origin, dest);
        await _dbContext.SaveChangesAsync();

        var payload = new CreateOrUpdateHighwaySegmentPayload(
            SegmentCode: "TR-CRIT-LIBRE",
            SegmentName: "Ruta Crítica por Vía Libre",
            OriginLocalityId: origin.Id,
            DestinationLocalityId: dest.Id,
            DistanceKm: 200m,
            DistanceMiles: 124m,
            StandardTransitHours: 3.0m,
            FullTransitHours: 3.5m,
            FuelEfficiencySingle: 2.8m,
            FuelEfficiencyFull: 2.1m,
            IsCriticalRoute: true,
            IsEmptyReturn: false,
            AvoidTollBooths: true, 
            SctHighwayConfiguration: "T3S2",
            IsHazmatCertified: false,
            EncodedPolyline: null,
            HighwayGroup: null,
            TollBoothSummary: null,
            EstimatedTollCostMxn: 0m,
            Notes: null
        );

        var result = await _service.CreateOrUpdateSegmentAsync(null, payload);

        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Contain("Política Seguridad: Rutas críticas de alta seguridad no pueden omitir autopistas de cuota certificadas");
    }

    [Fact]
    public async Task CreateSegment_SpecializedPolicy_HazmatWithoutSctConfig_IsRejected()
    {

        _tenantContextMock.Setup(s => s.CurrentCompanyId).Returns(2);

        var origin = new GeographicLocality { CompanyId = 2, LocalityCode = "LOC-ALT", Name = "Altamira", State = "TAMPS" };
        var dest = new GeographicLocality { CompanyId = 2, LocalityCode = "LOC-VER", Name = "Veracruz", State = "VER" };
        _dbContext.GeographicLocalities.AddRange(origin, dest);
        await _dbContext.SaveChangesAsync();

        var payload = new CreateOrUpdateHighwaySegmentPayload(
            SegmentCode: "TR-HAZMAT-01",
            SegmentName: "Ruta Químicos Altamira-Veracruz",
            OriginLocalityId: origin.Id,
            DestinationLocalityId: dest.Id,
            DistanceKm: 480m,
            DistanceMiles: 298m,
            StandardTransitHours: 7.0m,
            FullTransitHours: 8.5m,
            FuelEfficiencySingle: 2.6m,
            FuelEfficiencyFull: 2.0m,
            IsCriticalRoute: false,
            IsEmptyReturn: false,
            AvoidTollBooths: false,
            SctHighwayConfiguration: "", 
            IsHazmatCertified: true, 
            EncodedPolyline: null,
            HighwayGroup: null,
            TollBoothSummary: null,
            EstimatedTollCostMxn: 800m,
            Notes: null
        );

        var result = await _service.CreateOrUpdateSegmentAsync(null, payload);

        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Contain("Política SCT/Hazmat: Los tramos con materiales peligrosos deben registrar la configuración SCT autorizada");
    }

    [Fact]
    public async Task CreateLocality_ValidPayload_CreatesLocality_WithAdjustedGeofence()
    {

        var payload = new CreateOrUpdateGeographicLocalityPayload(
            LocalityCode: "LOC-GTO",
            Name: "Parque Industrial Silao",
            State: "Guanajuato",
            Municipality: "Silao",
            PostalCode: "36275",
            Latitude: 20.9431,
            Longitude: -101.4272,
            HubType: "CEDIS_CLIENTE",
            ContactPhone: "472-100-2000",
            HasOperatingGeofence: true,
            GeofenceRadiusMeters: 1200 
        );

        var result = await _service.CreateOrUpdateLocalityAsync(null, payload);

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value!.LocalityCode.Should().Be("LOC-GTO");
        result.Value.GeofenceRadiusMeters.Should().BeLessOrEqualTo(500); 
    }

    [Fact]
    public async Task CreateMovementClassification_ValidPayload_CreatesClassification_Successfully()
    {

        var payload = new RegisterMovementClassificationPayload(
            ClassificationCode: "MOV-CARGADO-FULL",
            Description: "Movimiento de carga en configuración Full (Doble Semirremolque)",
            MovementType: "CARGADO",
            DriverPayRateMultiplier: 1.25m,
            FuelAllowanceFactor: 1.15m,
            RequiresAuthorizedSecurityEscort: false
        );

        var result = await _service.CreateMovementClassificationAsync(payload);

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value!.ClassificationCode.Should().Be("MOV-CARGADO-FULL");
        result.Value.DriverPayRateMultiplier.Should().Be(1.25m);
    }

    [Fact]
    public async Task RegisterTrajectory_ValidPayload_LinksToSegment_Successfully()
    {

        var segment = new HighwaySegment
        {
            CompanyId = 1,
            SegmentCode = "TR-MEX-GDL",
            SegmentName = "México a Guadalajara",
            DistanceKm = 540m
        };
        _dbContext.HighwaySegments.Add(segment);
        await _dbContext.SaveChangesAsync();

        var payload = new RegisterTrajectoryGeometryPayload(
            SegmentId: segment.Id,
            TrajectoryName: "Trayectoria Arco Norte y Occidente",
            RouteType: "P",
            OriginLat: 19.4326,
            OriginLon: -99.1332,
            OriginName: "CDMX Caseta Tepotzotlán",
            DestLat: 20.6597,
            DestLon: -103.3496,
            DestName: "Guadalajara Periférico Sur",
            DistanceKm: 540m,
            DurationFormatted: "06:15",
            EncodedWaypointsJson: "[{\"lat\":19.8,\"lon\":-100.2}]"
        );

        var result = await _service.CreateTrajectoryAsync(payload);

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value!.TrajectoryName.Should().Be("Trayectoria Arco Norte y Occidente");
        result.Value.DistanceKm.Should().Be(540m);
    }

    [Fact]
    public async Task CreateCheckpoint_ValidPayload_CreatesCheckpoint_Successfully()
    {

        var payload = new CreateRouteCheckpointPayload(
            SegmentId: 101,
            CheckpointName: "Parador Seguro Paraje San Juan",
            Latitude: 21.1234,
            Longitude: -101.5678,
            RadiusMeters: 300,
            GeofenceCategory: "PARADOR_SEGURO_CERTIFICADO",
            IsMandatoryReport: true,
            MaxDwellTimeMinutes: 45
        );

        var result = await _service.CreateCheckpointAsync(payload);

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value!.CheckpointName.Should().Be("Parador Seguro Paraje San Juan");
        result.Value.RadiusMeters.Should().Be(300);
    }

    [Fact]
    public async Task GetSummary_ReturnsCorrectAggregatedMetrics()
    {

        var s1 = new HighwaySegment { CompanyId = 1, SegmentCode = "S1", SegmentName = "Tramo 1", DistanceKm = 100m, IsCriticalRoute = true, IsHazmatCertified = true };
        var s2 = new HighwaySegment { CompanyId = 1, SegmentCode = "S2", SegmentName = "Tramo 2", DistanceKm = 200m, IsCriticalRoute = false, IsHazmatCertified = false };
        var loc = new GeographicLocality { CompanyId = 1, LocalityCode = "L1", Name = "Loc 1", State = "NL" };

        _dbContext.HighwaySegments.AddRange(s1, s2);
        _dbContext.GeographicLocalities.Add(loc);
        await _dbContext.SaveChangesAsync();

        var summary = await _service.GetSummaryAsync();

        summary.Should().NotBeNull();
        summary.TotalHighwaySegments.Should().Be(2);
        summary.TotalGeographicLocalities.Should().Be(1);
        summary.CriticalRoutesCount.Should().Be(1);
        summary.HazmatCertifiedSegmentsCount.Should().Be(1);
        summary.AverageDistanceKm.Should().Be(150m);
    }
}
