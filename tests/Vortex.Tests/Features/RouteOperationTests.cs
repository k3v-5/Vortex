using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Xunit;
using Vortex.Application.Dtos;
using Vortex.Application.Tenancy;
using Vortex.Application.Validators;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;
using Vortex.Infrastructure.Tenancy;

namespace Vortex.Tests.Features;

public class RouteOperationTests
{
    private static VortexDbContext CreateInMemoryDbContext(string dbName, ITenantContext? tenantContext = null)
        => RouteOperationTestHelper.CreateInMemoryDbContext(dbName, tenantContext);

    private static RouteOperationService CreateService(VortexDbContext context, ITenantContext tenantContext)
        => RouteOperationTestHelper.CreateService(context, tenantContext);

    private class TestTenantContext : RouteOperationTestHelper.TestTenantContext { }

    [Fact]
    public async Task CreateRoute_Company1_Success_WithStandardSeal()
    {
        var dbName = Guid.NewGuid().ToString();
        using var context = CreateInMemoryDbContext(dbName);
        var tenantContext = new TestTenantContext { CurrentCompanyId = 1 };
        var service = CreateService(context, tenantContext);

        var request = new CreateOperationalRouteRequest(
            RouteCode: "RUT-MEX-QRO-01",
            Name: "México DF a Querétaro 57D",
            Description: "Ruta troncal del Bajío",
            OriginLocationId: 10,
            OriginLocationName: "CDMX Patio Central",
            DestinationLocationId: 20,
            DestinationLocationName: "Querétaro Parque Industrial",
            DistanceKm: 215.5m,
            EstimatedTransitHours: 3.5m,
            StandardTollCost: 350.0m,
            FullTollCost: 520.0m,
            RouteType: "Highway",
            SctAuthorizedRouteCode: "SCT-FED-057D",
            IsSecurityCorridor: false,
            HasDangerousMaterialsRestriction: false
        );

        var result = await service.CreateAsync(request);

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value.RouteCode.Should().Be("RUT-MEX-QRO-01");
        result.Value.DigitalSealSha256.Should().StartWith("STD-");
    }

    [Fact]
    public async Task CreateRoute_Company2_Requires_SctAuthorizedCode()
    {
        var dbName = Guid.NewGuid().ToString();
        using var context = CreateInMemoryDbContext(dbName);
        var tenantContext = new TestTenantContext { CurrentCompanyId = 2 };
        var service = CreateService(context, tenantContext);

        var request = new CreateOperationalRouteRequest(
            RouteCode: "RUT-MTY-NLD-01",
            Name: "Monterrey a Nuevo Laredo Corredor Seguridad",
            Description: "Ruta fronteriza de exportación",
            OriginLocationId: 100,
            OriginLocationName: "Monterrey Base",
            DestinationLocationId: 200,
            DestinationLocationName: "Puente III Nuevo Laredo",
            DistanceKm: 220.0m,
            EstimatedTransitHours: 3.0m,
            StandardTollCost: 450.0m,
            FullTollCost: 680.0m,
            RouteType: "BorderCrossing",
            SctAuthorizedRouteCode: "", 
            IsSecurityCorridor: true,
            HasDangerousMaterialsRestriction: false
        );

        var result = await service.CreateAsync(request);

        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Contain("requiere clave oficial de tramo SCT");
    }

    [Fact]
    public async Task CreateRoute_Company2_Success_WithCtpatSeal()
    {
        var dbName = Guid.NewGuid().ToString();
        using var context = CreateInMemoryDbContext(dbName);
        var tenantContext = new TestTenantContext { CurrentCompanyId = 2 };
        var service = CreateService(context, tenantContext);

        var request = new CreateOperationalRouteRequest(
            RouteCode: "RUT-MTY-NLD-01",
            Name: "Monterrey a Nuevo Laredo Corredor Seguridad",
            Description: "Ruta fronteriza de exportación",
            OriginLocationId: 100,
            OriginLocationName: "Monterrey Base",
            DestinationLocationId: 200,
            DestinationLocationName: "Puente III Nuevo Laredo",
            DistanceKm: 220.0m,
            EstimatedTransitHours: 3.0m,
            StandardTollCost: 450.0m,
            FullTollCost: 680.0m,
            RouteType: "BorderCrossing",
            SctAuthorizedRouteCode: "SCT-FED-085D",
            IsSecurityCorridor: true,
            HasDangerousMaterialsRestriction: false
        );

        var result = await service.CreateAsync(request);

        result.IsSuccess.Should().BeTrue();
        result.Value.DigitalSealSha256.Should().StartWith("VTXSEC-");
    }

    [Fact]
    public void GeofenceDeviation_Company1_Tolerance_2000Meters()
    {
        var policy = new DefaultRouteOperationPolicy();

        var checkWithin = policy.ValidateGeofenceDeviation(1500.0, false);
        checkWithin.IsValid.Should().BeTrue();

        var checkExceeded = policy.ValidateGeofenceDeviation(2200.0, false);
        checkExceeded.IsValid.Should().BeFalse();
        checkExceeded.Message.Should().Contain("tolerancia máxima estándar es de 2000m");
    }

    [Fact]
    public void GeofenceDeviation_Company2_Strict_300Meters_SecurityCorridor()
    {
        var policy = new StrictProfileRouteOperationPolicy();

        var checkWithin = policy.ValidateGeofenceDeviation(250.0, true);
        checkWithin.IsValid.Should().BeTrue();

        var checkExceeded = policy.ValidateGeofenceDeviation(400.0, true);
        checkExceeded.IsValid.Should().BeFalse();
        checkExceeded.Message.Should().Contain("ALERTA Seguridad: Desviación crítica");
    }

    [Fact]
    public void SpeedCompliance_Company1_Max95KmH()
    {
        var policy = new DefaultRouteOperationPolicy();

        var normalSpeed = policy.ValidateSpeedCompliance(92.0m, "Tracto");
        normalSpeed.IsValid.Should().BeTrue();

        var overSpeed = policy.ValidateSpeedCompliance(98.5m, "Tracto");
        overSpeed.IsValid.Should().BeFalse();
        overSpeed.Message.Should().Contain("Límite máximo autorizado: 95.0 km/h");
    }

    [Fact]
    public void SpeedCompliance_Company2_Strict80KmH()
    {
        var policy = new StrictProfileRouteOperationPolicy();

        var normalSpeed = policy.ValidateSpeedCompliance(78.0m, "Tracto");
        normalSpeed.IsValid.Should().BeTrue();

        var overSpeed = policy.ValidateSpeedCompliance(85.0m, "Tracto");
        overSpeed.IsValid.Should().BeFalse();
        overSpeed.Message.Should().Contain("BLOQUEO Seguridad: Velocidad telemetría 85.0 km/h excede el límite estricto de 80.0 km/h");
    }

    [Fact]
    public async Task RestStop_Company2_RequiresArmedSecurityAndCctv()
    {
        var dbName = Guid.NewGuid().ToString();
        using var context = CreateInMemoryDbContext(dbName);
        var tenantContext = new TestTenantContext { CurrentCompanyId = 2 };
        var service = CreateService(context, tenantContext);

        var routeRes = await service.CreateAsync(new CreateOperationalRouteRequest(
            RouteCode: "RUT-TEST-01",
            Name: "Ruta Test Seguridad",
            Description: "Desc",
            OriginLocationId: 1,
            OriginLocationName: "O",
            DestinationLocationId: 2,
            DestinationLocationName: "D",
            DistanceKm: 100m,
            EstimatedTransitHours: 1.5m,
            StandardTollCost: 100m,
            FullTollCost: 150m,
            RouteType: "Highway",
            SctAuthorizedRouteCode: "SCT-FED-001",
            IsSecurityCorridor: true,
            HasDangerousMaterialsRestriction: false
        ));
        routeRes.IsSuccess.Should().BeTrue();

        var uncertifiedCheckpoint = new CreateRouteCheckpointRequest(
            RouteId: routeRes.Value.Id,
            CheckpointCode: "PAR-001",
            Name: "Paradero Inseguro Km 50",
            CheckpointType: "AuthorizedRestStop",
            Latitude: 25.12345,
            Longitude: -100.12345,
            SequenceOrder: 1,
            IsMandatoryStop: false,
            MaxAllowedStayMinutes: 45,
            HasArmedSecurityGuard: false, 
            HasCctvSurveillance: true,
            HasFuelStation: true,
            HasSafeParking: true,
            TagIaveIdentifier: ""
        );

        var addRes = await service.CreateCheckpointAsync(uncertifiedCheckpoint);
        addRes.IsSuccess.Should().BeFalse();
        addRes.Error.Should().Contain("no certificado por Seguridad: requiere vigilancia armada");
    }

    [Fact]
    public void NightDriving_Company2_RestrictedInHighRiskRouteWithoutEscort()
    {
        var policy = new StrictProfileRouteOperationPolicy();

        var checkNoEscort = policy.ValidateTransitSchedule("23:30", isHighRiskRoute: true, hasArmedEscort: false);
        checkNoEscort.IsValid.Should().BeFalse();
        checkNoEscort.Message.Should().Contain("Prohibido transitar en ruta de alto riesgo entre 22:00 y 05:00 hrs sin unidad de escolta armada");

        var checkWithEscort = policy.ValidateTransitSchedule("23:30", isHighRiskRoute: true, hasArmedEscort: true);
        checkWithEscort.IsValid.Should().BeTrue();
    }

    [Fact]
    public async Task AddSubSegments_And_Checkpoints_FullFlow()
    {
        var dbName = Guid.NewGuid().ToString();
        using var context = CreateInMemoryDbContext(dbName);
        var tenantContext = new TestTenantContext { CurrentCompanyId = 1 };
        var service = CreateService(context, tenantContext);

        var routeRes = await service.CreateAsync(new CreateOperationalRouteRequest(
            RouteCode: "RUT-TRONCAL-01",
            Name: "Troncal México - Guadalajara",
            Description: "Ruta autopista de cuota",
            OriginLocationId: 10,
            OriginLocationName: "Tepotzotlán",
            DestinationLocationId: 30,
            DestinationLocationName: "Guadalajara Periférico Sur",
            DistanceKm: 535.0m,
            EstimatedTransitHours: 6.5m,
            StandardTollCost: 890.0m,
            FullTollCost: 1420.0m,
            RouteType: "Highway",
            SctAuthorizedRouteCode: "SCT-FED-015D",
            IsSecurityCorridor: true,
            HasDangerousMaterialsRestriction: false
        ));
        routeRes.IsSuccess.Should().BeTrue();
        var routeId = routeRes.Value.Id;

        var subRes = await service.CreateSubSegmentAsync(new CreateRouteSubSegmentRequest(
            RouteId: routeId,
            SequenceOrder: 1,
            SegmentCode: "SEG-01",
            OriginPointName: "Tepotzotlán",
            DestinationPointName: "Palmillas",
            DistanceKm: 95.0m,
            EstimatedDurationMinutes: 75,
            RoadType: "Cuota",
            HasTollPlaza: true,
            TollCost: 198.0m,
            HighwayName: "Autopista 57D",
            ConcessionaireName: "CAPUFE",
            MaxAllowedSpeedKmH: 90.0m
        ));
        subRes.IsSuccess.Should().BeTrue();

        var cpRes = await service.CreateCheckpointAsync(new CreateRouteCheckpointRequest(
            RouteId: routeId,
            CheckpointCode: "CAS-PALMILLAS",
            Name: "Caseta Palmillas IAVE",
            CheckpointType: "TollPlaza",
            Latitude: 20.3211,
            Longitude: -99.9822,
            SequenceOrder: 1,
            IsMandatoryStop: false,
            MaxAllowedStayMinutes: 5,
            HasArmedSecurityGuard: false,
            HasCctvSurveillance: true,
            HasFuelStation: false,
            HasSafeParking: false,
            TagIaveIdentifier: "TAG-MX-8899"
        ));
        cpRes.IsSuccess.Should().BeTrue();

        var geoRes = await service.CreateGeofenceAsync(new CreateRouteGeofenceRequest(
            RouteId: routeId,
            GeofenceCode: "GEO-CORREDOR-57D",
            Name: "Buffer de Seguridad Autopista 57D",
            GeofenceType: "CorridorBuffer",
            CenterLatitude: 20.3211,
            CenterLongitude: -99.9822,
            RadiusMeters: 1000,
            PolygonCoordinatesGeoJson: "{\"type\":\"LineString\",\"coordinates\":[[-99.98,20.32],[-100.12,20.55]]}",
            MaxAllowedDeviationMeters: 1500,
            ActionOnDeviation: "AlertDispatcher"
        ));
        geoRes.IsSuccess.Should().BeTrue();

        var getRes = await service.GetByIdAsync(routeId);
        getRes.IsSuccess.Should().BeTrue();
        getRes.Value.SubSegmentsCount.Should().Be(1);
        getRes.Value.CheckpointsCount.Should().Be(1);
        getRes.Value.GeofencesCount.Should().Be(1);
    }

    [Fact]
    public async Task TenantIsolation_DoesNotLeakAcrossCompanies()
    {
        var dbName = Guid.NewGuid().ToString();

        var tenant1 = new TestTenantContext { CurrentCompanyId = 1 };
        using var context1 = CreateInMemoryDbContext(dbName, tenant1);
        var service1 = CreateService(context1, tenant1);
        var r1 = await service1.CreateAsync(new CreateOperationalRouteRequest(
            RouteCode: "RUT-E1-01",
            Name: "Ruta Exclusiva E1",
            Description: "Ruta E1",
            OriginLocationId: 1,
            OriginLocationName: "O1",
            DestinationLocationId: 2,
            DestinationLocationName: "D1",
            DistanceKm: 100m,
            EstimatedTransitHours: 2m,
            StandardTollCost: 50m,
            FullTollCost: 80m,
            RouteType: "Highway",
            SctAuthorizedRouteCode: "SCT-01",
            IsSecurityCorridor: false,
            HasDangerousMaterialsRestriction: false
        ));
        r1.IsSuccess.Should().BeTrue();

        var tenant2 = new TestTenantContext { CurrentCompanyId = 2 };
        using var context2 = CreateInMemoryDbContext(dbName, tenant2);
        var service2 = CreateService(context2, tenant2);
        var listE2 = await service2.GetAllPagedAsync(1, 20);

        listE2.Items.Any(r => r.RouteCode == "RUT-E1-01").Should().BeFalse(
            "Una empresa no debe tener visibilidad de las rutas creadas por otra empresa.");
    }
}
