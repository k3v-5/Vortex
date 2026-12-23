using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Vortex.Application.Features.RoutePlanning;
using Vortex.Application.Tenancy;
using Vortex.Domain.Entities;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;
using FluentAssertions;
using Moq;
using Xunit;

namespace Vortex.Tests.Features;

public class RoutePlanningWorkflowTests : IDisposable
{
    private readonly VortexDbContext _context;
    private readonly Mock<ITenantContext> _tenantContextMock;
    private readonly RoutePlanningService _service;

    public RoutePlanningWorkflowTests()
    {
        _context = RoutePlanningTestHelper.CreateInMemoryContext();
        _tenantContextMock = new Mock<ITenantContext>();
        _tenantContextMock.Setup(t => t.CurrentCompanyId).Returns(1);

        _service = RoutePlanningTestHelper.BuildService(_context, _tenantContextMock);
    }

    public void Dispose()
    {
        _context.Database.EnsureDeleted();
        _context.Dispose();
    }

    [Fact]
    public async Task CreateLegAsync_ShouldCreateRouteLegSuccessfully()
    {
        var command = new CreateRouteLegCommand(
            LegCode: "TRAMO-SLW-APO",
            LegName: "Saltillo - Apodaca Industrial",
            OriginLocationId: 101,
            OriginLocationName: "Saltillo Parque Ramos Arizpe",
            DestinationLocationId: 102,
            DestinationLocationName: "Parque Industrial Apodaca",
            DistanceKm: 110.0m,
            StandardTimeMinutes: 90,
            FullTimeMinutes: 110,
            SingleFuelEfficiencyKmpl: 2.9m,
            FullFuelEfficiencyKmpl: 2.1m,
            IsCriticalLeg: false,
            RoadType: "Cuota",
            MaxSpeedLimitKmH: 95,
            Comments: "Tramo de autopista"
        );

        var result = await _service.CreateLegAsync(command);

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value.LegCode.Should().Be("TRAMO-SLW-APO");
        result.Value.DistanceKm.Should().Be(110.0m);
        result.Value.RoadType.Should().Be("Cuota");
    }

    [Fact]
    public async Task ConfigureRouteLegsSequenceAsync_ShouldUpdateSequence()
    {
        var routeResult = await _service.CreateRouteAsync(new CreateMasterRouteCommand(
            RouteCode: "RUT-MTY-NVO-LAREDO",
            RouteName: "Monterrey a Nuevo Laredo Express",
            OriginLocationId: 1,
            OriginLocationName: "Monterrey",
            DestinationLocationId: 2,
            DestinationLocationName: "Nuevo Laredo",
            TotalDistanceKm: 220m,
            EstimatedDurationMinutes: 160,
            TollBoothsCount: 1,
            EstimatedTollCostSingle: 340m,
            EstimatedTollCostFull: 450m,
            RouteType: RouteCategory.Highway,
            IsCriticalRoute: true,
            Comments: "Ruta fronteriza"
        ));
        routeResult.IsSuccess.Should().BeTrue();
        var routeId = routeResult.Value.Id;

        var leg1Result = await _service.CreateLegAsync(new CreateRouteLegCommand(
            LegCode: "LEG-MTY-CIENEGA",
            LegName: "Monterrey a Ciénega de Flores",
            OriginLocationId: 1,
            OriginLocationName: "Monterrey",
            DestinationLocationId: 3,
            DestinationLocationName: "Ciénega de Flores",
            DistanceKm: 42.0m,
            StandardTimeMinutes: 40,
            FullTimeMinutes: 50,
            SingleFuelEfficiencyKmpl: 3.1m,
            FullFuelEfficiencyKmpl: 2.3m,
            IsCriticalLeg: false,
            RoadType: "Libre",
            MaxSpeedLimitKmH: 80,
            Comments: "Tramo libre"
        ));

        var leg2Result = await _service.CreateLegAsync(new CreateRouteLegCommand(
            LegCode: "LEG-CIENEGA-LAREDO",
            LegName: "Ciénega de Flores a Nuevo Laredo Caseta",
            OriginLocationId: 3,
            OriginLocationName: "Ciénega de Flores",
            DestinationLocationId: 2,
            DestinationLocationName: "Nuevo Laredo",
            DistanceKm: 178.0m,
            StandardTimeMinutes: 120,
            FullTimeMinutes: 140,
            SingleFuelEfficiencyKmpl: 2.8m,
            FullFuelEfficiencyKmpl: 2.0m,
            IsCriticalLeg: true,
            RoadType: "Cuota",
            MaxSpeedLimitKmH: 95,
            Comments: "Tramo cuota autopista"
        ));

        var seqCommand = new ConfigureRouteLegsSequenceCommand(
            MasterRouteId: routeId,
            Legs: new List<RouteLegSequenceItem>
            {
                new(leg1Result.Value.Id, 1, 42.0m, 40, true),
                new(leg2Result.Value.Id, 2, 178.0m, 120, true)
            }
        );

        var seqResult = await _service.ConfigureRouteLegsSequenceAsync(seqCommand);

        seqResult.IsSuccess.Should().BeTrue();
        seqResult.Value.Should().HaveCount(2);
        seqResult.Value.First().SequenceOrder.Should().Be(1);
        seqResult.Value.Last().SequenceOrder.Should().Be(2);
    }

    [Fact]
    public async Task CreateClientCommercialRouteAsync_ShouldRegisterAgreementWithTariff()
    {
        var routeResult = await _service.CreateRouteAsync(new CreateMasterRouteCommand(
            RouteCode: "RUT-SHUTTLE-KIA",
            RouteName: "Shuttle Ruta 4 Planta Pesquería",
            OriginLocationId: 50,
            OriginLocationName: "Apodaca Centro",
            DestinationLocationId: 51,
            DestinationLocationName: "Pesquería Planta Kia",
            TotalDistanceKm: 35.0m,
            EstimatedDurationMinutes: 60,
            TollBoothsCount: 0,
            EstimatedTollCostSingle: 0m,
            EstimatedTollCostFull: 0m,
            RouteType: RouteCategory.IndustrialStaff,
            IsCriticalRoute: false,
            Comments: "Turno matutino y vespertino"
        ));

        var command = new CreateClientCommercialRouteCommand(
            MasterRouteId: routeResult.Value.Id,
            CustomerId: 501,
            CustomerName: "Kia Motors México",
            AgreementFolio: "CONV-KIA-2026-R4",
            BillingType: RouteBillingType.PerPassenger,
            RatePerKm: 0m,
            RatePerTrip: 0m,
            RatePerPassenger: 48.50m,
            AdditionalChargeAmount: 0m,
            EffectiveStartDateUtc: DateTime.UtcNow.Date,
            EffectiveEndDateUtc: DateTime.UtcNow.AddYears(1).Date,
            Comments: "Convenio transporte de personal"
        );

        var result = await _service.CreateClientCommercialRouteAsync(command);

        result.IsSuccess.Should().BeTrue();
        result.Value.CustomerName.Should().Be("Kia Motors México");
        result.Value.BillingType.Should().Be(RouteBillingType.PerPassenger);
        result.Value.RatePerPassenger.Should().Be(48.50m);
        result.Value.AgreementFolio.Should().Be("CONV-KIA-2026-R4");
    }

    [Fact]
    public async Task SaveRouteParametersAsync_ShouldPersistOperationalConstraints()
    {
        var routeResult = await _service.CreateRouteAsync(new CreateMasterRouteCommand(
            RouteCode: "RUT-PAR-TEST",
            RouteName: "Ruta de Prueba para Parámetros",
            OriginLocationId: 10,
            OriginLocationName: "Querétaro",
            DestinationLocationId: 11,
            DestinationLocationName: "San Luis Potosí",
            TotalDistanceKm: 210.0m,
            EstimatedDurationMinutes: 168,
            TollBoothsCount: 2,
            EstimatedTollCostSingle: 220.00m,
            EstimatedTollCostFull: 310.00m,
            RouteType: RouteCategory.Highway,
            IsCriticalRoute: true,
            Comments: "Ruta de prueba"
        ));

        var command = new SaveRouteOperationalParametersCommand(
            MasterRouteId: routeResult.Value.Id,
            ParameterType: "Seguridad y Monitoreo",
            VehicleAssetType: "Tractocamión Full",
            IsHazardousMaterialAllowed: false,
            MaxAllowedStops: 3,
            GpsGeofenceRadiusMeters: 150,
            AllowNightDriving: false,
            MandatoryCheckpointsCount: 4
        );

        var result = await _service.UpdateRouteParametersAsync(command);

        result.IsSuccess.Should().BeTrue();
        result.Value.ParameterType.Should().Be("Seguridad y Monitoreo");
        result.Value.MaxAllowedStops.Should().Be(3);
        result.Value.AllowNightDriving.Should().BeFalse();

        var query = await _service.GetRouteParametersAsync(routeResult.Value.Id);
        query.IsSuccess.Should().BeTrue();
        query.Value.GpsGeofenceRadiusMeters.Should().Be(150);
        query.Value.MandatoryCheckpointsCount.Should().Be(4);
    }

    [Fact]
    public async Task RecordLegExecutionAsync_ShouldFlagDeviation_WhenExceedingPolicyMargin()
    {
        var legResult = await _service.CreateLegAsync(new CreateRouteLegCommand(
            LegCode: "LEG-AUDIT-DETOUR",
            LegName: "Tramo Toluca a Atlacomulco",
            OriginLocationId: 21,
            OriginLocationName: "Toluca",
            DestinationLocationId: 22,
            DestinationLocationName: "Atlacomulco",
            DistanceKm: 65.0m,
            StandardTimeMinutes: 50,
            FullTimeMinutes: 65,
            SingleFuelEfficiencyKmpl: 3.2m,
            FullFuelEfficiencyKmpl: 2.2m,
            IsCriticalLeg: false,
            RoadType: "Cuota",
            MaxSpeedLimitKmH: 95,
            Comments: "Tramo Toluca"
        ));

        var command = new RecordRouteLegExecutionCommand(
            TripAssignmentId: 88401,
            TripFolio: "VIAJE-2026-88401",
            RouteLegId: legResult.Value.Id,
            ActualStartTimeUtc: DateTime.UtcNow.AddHours(-2),
            ActualEndTimeUtc: DateTime.UtcNow,
            RecordedDistanceKm: 80.0m,
            FuelConsumedLiters: 28.0m,
            DriverId: 104,
            DriverName: "Juan Pérez Rosas",
            VehicleEconomicNumber: "ECO-104",
            ExecutionStatus: RouteExecutionStatus.InTransit,
            DeviationReason: "Desvío por reparación en autopista"
        );

        var result = await _service.CreateLegExecutionAsync(command);

        result.IsSuccess.Should().BeTrue();
        result.Value.ExecutionStatus.Should().Be(RouteExecutionStatus.CompletedWithDeviation);
        result.Value.LogSignatureSha256.Should().NotBeNullOrWhiteSpace();
        result.Value.DeviationReason.Should().Be("Desvío por reparación en autopista");
    }

    [Fact]
    public async Task GetKpisAsync_ShouldReturnAccurateMetrics()
    {
        var r1 = await _service.CreateRouteAsync(new CreateMasterRouteCommand(
            RouteCode: "KPI-RUT-1",
            RouteName: "Ruta KPI Uno",
            OriginLocationId: 30,
            OriginLocationName: "Mérida",
            DestinationLocationId: 31,
            DestinationLocationName: "Cancún",
            TotalDistanceKm: 310.0m,
            EstimatedDurationMinutes: 210,
            TollBoothsCount: 2,
            EstimatedTollCostSingle: 600.00m,
            EstimatedTollCostFull: 800.00m,
            RouteType: RouteCategory.Highway,
            IsCriticalRoute: false,
            Comments: "Ruta turística y comercial"
        ));

        var leg1 = await _service.CreateLegAsync(new CreateRouteLegCommand(
            LegCode: "KPI-LEG-1",
            LegName: "Mérida a Valladolid",
            OriginLocationId: 30,
            OriginLocationName: "Mérida",
            DestinationLocationId: 32,
            DestinationLocationName: "Valladolid",
            DistanceKm: 160.0m,
            StandardTimeMinutes: 100,
            FullTimeMinutes: 120,
            SingleFuelEfficiencyKmpl: 3.0m,
            FullFuelEfficiencyKmpl: 2.1m,
            IsCriticalLeg: false,
            RoadType: "Cuota",
            MaxSpeedLimitKmH: 95,
            Comments: "Tramo Valladolid"
        ));

        var kpisResult = await _service.GetKpisAsync();

        kpisResult.IsSuccess.Should().BeTrue();
        kpisResult.Value.TotalRoutes.Should().BeGreaterOrEqualTo(1);
        kpisResult.Value.TotalLegs.Should().BeGreaterOrEqualTo(1);
    }
}
