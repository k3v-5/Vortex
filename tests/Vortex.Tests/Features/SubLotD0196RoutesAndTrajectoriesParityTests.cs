using System;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Vortex.Application.Dtos;
using Vortex.Application.Features.RouteHighway.Validators;
using Vortex.Application.Tenancy;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Policies;
using Vortex.Infrastructure.Services;
using Xunit;

namespace Vortex.Tests.Features;

public class SubLotD0196RoutesAndTrajectoriesParityTests
{
    private static VortexDbContext CreateDb(string name)
    {
        var opts = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase($"{name}_{Guid.NewGuid()}")
            .Options;
        return new VortexDbContext(opts);
    }

    private static ITenantContext MockTenant(int companyId, string user = "ROUTE_USR")
    {
        var tenant = new Mock<ITenantContext>();
        tenant.Setup(t => t.CurrentCompanyId).Returns(companyId);
        tenant.Setup(t => t.CurrentUser).Returns(user);
        return tenant.Object;
    }

    private static SpecializedDispatchService CreateDispatchService(VortexDbContext db)
        => new(db, Mock.Of<ITenantPolicyProvider>(), NullLogger<SpecializedDispatchService>.Instance);

    private static RoutePlanningService CreateRoutePlanningService(VortexDbContext db, int companyId)
        => new(db, Mock.Of<ITenantPolicyProvider>(), MockTenant(companyId), NullLogger<RoutePlanningService>.Instance);

    private static RouteHighwayService CreateHighwayService(VortexDbContext db, int companyId)
    {
        var pp = new Mock<ITenantPolicyProvider>();
        pp.Setup(p => p.GetPolicy<IHighwaySegmentPolicy>(It.IsAny<int>())).Returns(new DefaultHighwaySegmentPolicy());
        return new RouteHighwayService(
            db,
            MockTenant(companyId),
            pp.Object,
            new CreateOrUpdateHighwaySegmentValidator(),
            new CreateOrUpdateGeographicLocalityValidator(),
            new RegisterMovementClassificationValidator(),
            new RegisterTrajectoryGeometryValidator(),
            new CreateHighwayRouteCheckpointValidator(),
            NullLogger<RouteHighwayService>.Instance);
    }

    [Fact]
    public async Task AbcRurtasEspeciales_Should_ManageSpecialRoutes_CalculateSegmentTotals_AndExtraDieselByFamily()
    {
        using var db = CreateDb("D0196_SpecialRoutes");
        var mtyBase = new OperatingBase { CompanyId = 7, Code = "MTY", Name = "BASE MONTERREY", Status = "ACTIVO" };
        db.OperatingBases.Add(mtyBase);
        await db.SaveChangesAsync();

        var service = CreateDispatchService(db);
        (await service.ListSpecialRouteBasesLegacyAsync(0)).IsSuccess.Should().BeFalse();

        var bases = await service.ListSpecialRouteBasesLegacyAsync(7);
        bases.IsSuccess.Should().BeTrue();
        bases.Value.Should().ContainSingle(b => b.Name == "BASE MONTERREY");

        var saved = await service.SaveSpecialRouteLegacyAsync(7, new SaveSpecialRouteLegacyRequest(
            0, 7, mtyBase.Id, true, 101, "Monterrey", 202, "Laredo", 230m, 1500m, 2200m, true, 40m, "Ruta nocturna", null), "DISPATCHER");
        saved.IsSuccess.Should().BeTrue();
        saved.Value!.Message.Should().Be($"El registro <b>{saved.Value.Id}</b> fue actualizado!.");
        saved.Value.Data.RetornoDefault.Should().BeTrue();
        saved.Value.Data.KilometrosDieselExtra.Should().Be(40m);

        // Seed fuel benchmark family on the special route
        db.SpecialRouteFuelBenchmarks.Add(new SpecialRouteFuelBenchmark
        {
            SpecialRouteId = saved.Value.Id,
            VehicleFamily = "TRACTO_5E",
            StandardKmPerLiter = 2.50m
        });
        await db.SaveChangesAsync();

        // Null/blank Tipo defaults to "CARGADO"; adding segment recalculates route TotalKilometers
        var seg1 = await service.AddSpecialRouteSegmentLegacyAsync(7, new AddSpecialRouteSegmentLegacyRequest(
            saved.Value.Id, 7, 501, "MTY - SABINAS", null, 105m, 1, 100m, 150m, 250m, 300m, 350m, 200m, 180m, null), "DISPATCHER");
        seg1.IsSuccess.Should().BeTrue();
        seg1.Value!.Message.Should().Be("El registro <b>501</b> fue Agregado!.");

        await service.AddSpecialRouteSegmentLegacyAsync(7, new AddSpecialRouteSegmentLegacyRequest(
            saved.Value.Id, 7, 502, "SABINAS - NLD", "VACIO", 125m, 2, 120m, 160m, 260m, 310m, 360m, 220m, 190m, null), "DISPATCHER");

        var detail = await service.GetSpecialRouteSegmentsDetailLegacyAsync(7, saved.Value.Id);
        detail.IsSuccess.Should().BeTrue();
        detail.Value!.TotalKilometros.Should().Be(230m);
        detail.Value.TotalCasetas.Should().Be(3);
        detail.Value.TotalEjes5.Should().Be(510m);
        detail.Value.TotalEfectivo.Should().Be(420m);
        detail.Value.TotalConvenio.Should().Be(370m);
        detail.Value.Segments[0].Tipo.Should().Be("CARGADO");

        var diesel = await service.CalculateExtraDieselByFamilyLegacyAsync(7, saved.Value.Id, 50m);
        diesel.IsSuccess.Should().BeTrue();
        diesel.Value.Should().ContainSingle(f => f.VehicleFamily == "TRACTO_5E" && f.ExtraDieselApprovedLiters == 20.00m);

        // Tenant isolation + soft-delete segment + route
        (await service.GetSpecialRouteLegacyByIdAsync(99, saved.Value.Id)).IsSuccess.Should().BeFalse();
        var delSeg = await service.DeleteSpecialRouteSegmentLegacyAsync(7, saved.Value.Id, seg1.Value.Id, "AUDITOR");
        delSeg.IsSuccess.Should().BeTrue();
        (await service.GetSpecialRouteLegacyByIdAsync(7, saved.Value.Id)).Value!.Kilometros.Should().Be(125m);

        var delRoute = await service.DeleteSpecialRouteLegacyAsync(7, saved.Value.Id, "AUDITOR");
        delRoute.IsSuccess.Should().BeTrue();
        (await service.GetSpecialRouteLegacyByIdAsync(7, saved.Value.Id)).IsSuccess.Should().BeFalse();
    }

    [Fact]
    public async Task AbcRutasAndV2_Should_ManageRoutes_ApproveUnapproveWithExactMessages_AndRecalcKms()
    {
        using var db = CreateDb("D0196_MasterRoutes");
        var gdlBase = new OperatingBase { CompanyId = 8, Code = "GDL", Name = "BASE GUADALAJARA", Status = "ACTIVO" };
        db.OperatingBases.Add(gdlBase);
        await db.SaveChangesAsync();

        var service = CreateRoutePlanningService(db, 8);
        var saved = await service.SaveMasterRouteLegacyAsync(8, new SaveMasterRouteLegacyRequest(
            0, 8, gdlBase.Id, true, 301, "Guadalajara", 302, "Manzanillo", 320m, 1800m, 2600m, true, "Ruta port", "V2", null), "PLANNER");
        saved.IsSuccess.Should().BeTrue();
        saved.Value!.Message.Should().Be("Guardado Correctamente");
        saved.Value.Data.RouteVersion.Should().Be("V2");
        saved.Value.Data.CanApprove.Should().BeTrue();
        saved.Value.Data.CanUnapprove.Should().BeFalse();

        // Link 2 segments -> recalc total kms & tolls
        var s1 = await service.AddMasterRouteSegmentLegacyAsync(8, new AddMasterRouteSegmentLegacyRequest(
            saved.Value.Id, 8, 701, "GDL - COLIMA", "CARGADO", 1, 195m, 2, 410m, 790m, null), "PLANNER");
        s1.IsSuccess.Should().BeTrue();
        s1.Value.Should().Be("Guardado Correctamente");

        await service.AddMasterRouteSegmentLegacyAsync(8, new AddMasterRouteSegmentLegacyRequest(
            saved.Value.Id, 8, 702, "COLIMA - ZLO", "CARGADO", 2, 105m, 1, 220m, 430m, null), "PLANNER");

        var summary = await service.GetMasterRouteSegmentsDetailLegacyAsync(8, saved.Value.Id);
        summary.IsSuccess.Should().BeTrue();
        summary.Value!.TotalKilometros.Should().Be(300m);
        summary.Value.TotalCasetas.Should().Be(3);

        // Authorize = 1, then Unauthorize = -1
        var auth = await service.AuthorizeMasterRouteLegacyAsync(8, saved.Value.Id, 1, "SUPERVISOR");
        auth.IsSuccess.Should().BeTrue();
        auth.Value!.Message.Should().Be($"La Ruta <b>{saved.Value.Id}<b> fue Autorizada!.");
        auth.Value.IsApproved.Should().BeTrue();
        auth.Value.Route.CanUnapprove.Should().BeTrue();

        var unauth = await service.AuthorizeMasterRouteLegacyAsync(8, saved.Value.Id, -1, "SUPERVISOR");
        unauth.IsSuccess.Should().BeTrue();
        unauth.Value!.Message.Should().Be($"La Ruta <b>{saved.Value.Id}<b> ha quedado pendiente de autorización.");
        unauth.Value.IsApproved.Should().BeFalse();

        // Remove first segment + delete route
        var firstLinkId = summary.Value.Segments[0].Id;
        var delLink = await service.DeleteMasterRouteSegmentLegacyAsync(8, saved.Value.Id, firstLinkId, "SUPERVISOR");
        delLink.Value.Should().Be("El Detalle fue Eliminado!.");
        (await service.GetMasterRouteLegacyByIdAsync(8, saved.Value.Id)).Value!.Kilometros.Should().Be(105m);

        var delRoute = await service.DeleteMasterRouteLegacyAsync(8, saved.Value.Id, "SUPERVISOR");
        delRoute.Value.Should().Be("Eliminado Correctamente");
    }

    [Fact]
    public async Task AbcRutaTramos_Should_ExposeTollApiFlag_DefaultEmptyWayPointsJson_AndPersistTrajectory()
    {
        using var db = CreateDb("D0196_TramoTrajectory");
        db.CompanyParameterSettings.Add(new CompanyParameterSetting
        {
            CompanyId = 12,
            ParameterKey = "UsaApiActualizacionCasetas",
            ParameterName = "API Casetas",
            ParameterValue = "1"
        });
        var seg = new HighwaySegment
        {
            CompanyId = 12,
            SegmentCode = "TRM-01",
            SegmentName = "MEXICO - QUERETARO",
            DistanceKm = 215m,
            EncodedPolyline = "abcPolyline"
        };
        db.HighwaySegments.Add(seg);
        await db.SaveChangesAsync();

        var service = CreateHighwayService(db, 12);
        var info = await service.GetSegmentTrajectoryFullInfoLegacyAsync(12, seg.Id);
        info.IsSuccess.Should().BeTrue();
        info.Value!.UsaApiActualizacionCasetas.Should().BeTrue();
        info.Value.EncodedPolyline.Should().Be("abcPolyline");
        info.Value.WayPoints.Should().Be("[]");

        var saved = await service.SaveSegmentTrajectoryFullInfoLegacyAsync(12, seg.Id, new SaveSegmentTrajectoryLegacyRequest(
            12, "updatedPoly", "[{\"lat\":19.43,\"lng\":-99.13}]", "Trazo Principal", 19.43, -99.13, 20.58, -100.38, "MAP_USR"), "MAP_USR");
        saved.IsSuccess.Should().BeTrue();
        saved.Value!.EncodedPolyline.Should().Be("updatedPoly");
        saved.Value.WayPoints.Should().Contain("19.43");

        var del = await service.DeleteSegmentTrajectoryLegacyAsync(12, seg.Id, "MAP_USR");
        del.IsSuccess.Should().BeTrue();
        var afterDel = await service.GetSegmentTrajectoryFullInfoLegacyAsync(12, seg.Id);
        afterDel.Value!.EncodedPolyline.Should().BeEmpty();
        afterDel.Value.WayPoints.Should().Be("[]");
    }
}
