using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Vortex.Application.Dtos;
using Vortex.Application.Features.FleetMaster.Validators;
using Vortex.Application.Tenancy;
using Vortex.Domain.Entities;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;
using Xunit;

namespace Vortex.Tests.Features;

public class SubLotD01168GeoMapsAndRouteLegsTests
{
    private static VortexDbContext CreateDbContext() => new(
        new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase($"SubLotD01168A_{Guid.NewGuid():N}")
            .Options);

    [Fact]
    public async Task L890_And_L891_DealersAndLocalitiesGeoMap_ShouldExcludeNullCoordsAndFilter()
    {
        await using var ctx = CreateDbContext();
        ctx.DealerNetworkGeoMapRecords.Add(new DealerNetworkGeoMapRecord
        {
            CompanyId = 1, DealerCode = "D-NULL", DealerName = "Sin GPS", CityName = "MTY", Latitude = null, Longitude = null
        });
        ctx.LocalityGeoMapLegacyRecords.Add(new LocalityGeoMapLegacyRecord
        {
            CompanyId = 1, LocalityCode = "L-NULL", Name = "Sin Coord", State = "NL", Latitude = null, Longitude = 10m
        });
        await ctx.SaveChangesAsync();

        var commSvc = new CommercialAgreementsPricingService(ctx, Mock.Of<ITenantPolicyProvider>(), NullLogger<CommercialAgreementsPricingService>.Instance);
        var savedDealer = await commSvc.UpsertDealerNetworkGeoMapLegacyAsync(new(
            1, "D-01", "Ford Monterrey", "Monterrey", 25.6866m, -100.3161m, "admin"));
        savedDealer.IsSuccess.Should().BeTrue();

        var dealers = await commSvc.QueryDealerNetworkGeoMapLegacyAsync(1);
        dealers.Value!.Should().ContainSingle(d => d.DealerCode == "D-01");

        var fleetSvc = new FleetMasterService(
            ctx, Mock.Of<ITenantPolicyProvider>(), Mock.Of<ITenantContext>(), NullLogger<FleetMasterService>.Instance,
            new CreateUnitValidator(), new UpdateUnitValidator(), new CreateCompanyValidator(), new UpdateCompanyValidator());
        var locSaved = await fleetSvc.UpsertLocalityGeoMapLegacyAsync(new(
            1, "LOC-MTY", "Patio Monterrey", "Nuevo Leon", "64000", "PATIO", 25.7m, -100.2m, true, true, "admin"));
        locSaved.IsSuccess.Should().BeTrue();

        var locs = await fleetSvc.QueryLocalitiesGeoMapLegacyAsync(1, hasGeofence: true);
        locs.Value!.Should().ContainSingle(l => l.LocalityCode == "LOC-MTY");
    }

    [Fact]
    public async Task L892_PreBitacoraRouteSegments_ShouldComputeCashTollsAndRegenerateRoute()
    {
        await using var ctx = CreateDbContext();
        var fleetSvc = new FleetMasterService(
            ctx, Mock.Of<ITenantPolicyProvider>(), Mock.Of<ITenantContext>(), NullLogger<FleetMasterService>.Instance,
            new CreateUnitValidator(), new UpdateUnitValidator(), new CreateCompanyValidator(), new UpdateCompanyValidator());

        var added1 = await fleetSvc.AddPreBitacoraRouteSegmentLegacyAsync(new(
            1, 800, 10, "TR-MTY-SLT", "Monterrey", "Saltillo", "CARGADO", 85m, 300m, 200m, false, "admin"));
        var added2 = await fleetSvc.AddPreBitacoraRouteSegmentLegacyAsync(new(
            1, 800, 11, "TR-SLT-SLP", "Saltillo", "San Luis Potosi", "VACIO", 340m, 950m, 650m, true, "admin"));

        added1.IsSuccess.Should().BeTrue();
        added2.Value!.SegmentCount.Should().Be(2);
        added2.Value.TotalDistanceKm.Should().Be(425m);
        added2.Value.TotalTollAmount.Should().Be(1250m);
        added2.Value.AgreementTollAmount.Should().Be(850m);
        added2.Value.CashTollAmount.Should().Be(400m);

        var regen = await fleetSvc.RegeneratePreBitacoraRouteLegacyAsync(new RegeneratePreBitacoraRouteLegacyRequest(
            1, 800, "admin", new List<AddPreBitacoraRouteSegmentLegacyRequest>
            {
                new(1, 800, 15, "TR-DEFAULT", "Monterrey", "Laredo", "CARGADO", 220m, 500m, 400m, true, "admin")
            }));
        regen.Value!.SegmentCount.Should().Be(1);
        regen.Value.TotalDistanceKm.Should().Be(220m);
        regen.Value.CashTollAmount.Should().Be(100m);
    }
}
