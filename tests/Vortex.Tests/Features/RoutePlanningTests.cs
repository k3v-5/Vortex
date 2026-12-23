using System;
using System.Threading.Tasks;
using Vortex.Application.Features.RoutePlanning;
using Vortex.Application.Tenancy;
using Vortex.Domain.Entities;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Policies;
using Vortex.Infrastructure.Services;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Moq;
using Xunit;

namespace Vortex.Tests.Features;

public class RoutePlanningTests : IDisposable
{
    private readonly VortexDbContext _context;
    private readonly Mock<ITenantContext> _tenantContextMock;
    private readonly RoutePlanningService _service;
    private readonly DefaultRoutePlanningPolicy _defaultPolicy;
    private readonly StrictProfileRoutePlanningPolicy _specializedPolicy;

    public RoutePlanningTests()
    {
        _context = RoutePlanningTestHelper.CreateInMemoryContext();
        _tenantContextMock = new Mock<ITenantContext>();
        _tenantContextMock.Setup(t => t.CurrentCompanyId).Returns(1);

        _defaultPolicy = new DefaultRoutePlanningPolicy();
        _specializedPolicy = new StrictProfileRoutePlanningPolicy();

        _service = RoutePlanningTestHelper.BuildService(_context, _tenantContextMock);
    }

    public void Dispose()
    {
        _context.Database.EnsureDeleted();
        _context.Dispose();
    }

    [Fact]
    public async Task CreateRouteAsync_ShouldCreateRouteWithSha256Seal_WhenDataIsValid()
    {
        var command = new CreateMasterRouteCommand(
            RouteCode: "RUT-MTY-CDMX-01",
            RouteName: "Monterrey a Ciudad de México Directo",
            OriginLocationId: 10,
            OriginLocationName: "Monterrey",
            DestinationLocationId: 20,
            DestinationLocationName: "Ciudad de México",
            TotalDistanceKm: 920.5m,
            EstimatedDurationMinutes: 750,
            TollBoothsCount: 8,
            EstimatedTollCostSingle: 1450.00m,
            EstimatedTollCostFull: 1980.00m,
            RouteType: RouteCategory.Highway,
            IsCriticalRoute: true,
            Comments: "Ruta troncal de carga pesada"
        );

        var result = await _service.CreateRouteAsync(command);

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value.RouteCode.Should().Be("RUT-MTY-CDMX-01");
        result.Value.AuditSignatureSha256.Should().NotBeNullOrWhiteSpace();
        result.Value.TotalDistanceKm.Should().Be(920.5m);
        result.Value.TollBoothsCount.Should().Be(8);

        var savedRoute = await _context.MasterRoutes.FirstOrDefaultAsync(r => r.RouteCode == "RUT-MTY-CDMX-01");
        savedRoute.Should().NotBeNull();
        savedRoute!.TotalDistanceKm.Should().Be(920.5m);
        savedRoute.TollBoothsCount.Should().Be(8);
    }

    [Fact]
    public async Task CreateRouteAsync_ShouldFailValidation_WhenCodeOrNameIsEmpty()
    {
        var command = new CreateMasterRouteCommand(
            RouteCode: "",
            RouteName: "",
            OriginLocationId: 1,
            OriginLocationName: "Guadalajara",
            DestinationLocationId: 2,
            DestinationLocationName: "Manzanillo",
            TotalDistanceKm: 280.0m,
            EstimatedDurationMinutes: 270,
            TollBoothsCount: 4,
            EstimatedTollCostSingle: 650.00m,
            EstimatedTollCostFull: 850.00m,
            RouteType: RouteCategory.Highway,
            IsCriticalRoute: false,
            Comments: "Ruta portuaria"
        );

        var result = await _service.CreateRouteAsync(command);

        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Contain("obligatorio");
    }

    [Fact]
    public void TenantPolicy_Company1_ShouldAllowHigherDetourAndNightDriving()
    {
        _defaultPolicy.MaxAllowedDistanceDeviationPercentage.Should().Be(10.0m);
        _defaultPolicy.LegTimeToleranceMinutes.Should().Be(45);
        _defaultPolicy.AllowNightDrivingOnCriticalRoutes.Should().BeTrue();
        _defaultPolicy.MaxGeofenceStopRadiusMeters.Should().Be(300);
        _defaultPolicy.RequireSupervisorApprovalForRouteActivation.Should().BeFalse();

        var detourAllowed = _defaultPolicy.IsDistanceDeviationAcceptable(100m, 108m);
        detourAllowed.Should().BeTrue("8% es menor que el 10% tolerado");

        var detourRejected = _defaultPolicy.IsDistanceDeviationAcceptable(100m, 115m);
        detourRejected.Should().BeFalse("15% excede el 10% tolerado");
    }

    [Fact]
    public void TenantPolicy_Company2_ShouldEnforceStrict3PercentDetourAndBlockNightDriving()
    {
        _specializedPolicy.MaxAllowedDistanceDeviationPercentage.Should().Be(3.0m);
        _specializedPolicy.LegTimeToleranceMinutes.Should().Be(15);
        _specializedPolicy.AllowNightDrivingOnCriticalRoutes.Should().BeFalse();
        _specializedPolicy.MaxGeofenceStopRadiusMeters.Should().Be(100);
        _specializedPolicy.RequireSupervisorApprovalForRouteActivation.Should().BeTrue();

        var detourAllowed = _specializedPolicy.IsDistanceDeviationAcceptable(100m, 102.5m);
        detourAllowed.Should().BeTrue("2.5% es menor que el 3% estricto");

        var detourRejected = _specializedPolicy.IsDistanceDeviationAcceptable(100m, 104m);
        detourRejected.Should().BeFalse("4% excede el 3% estricto Seguridad");

        var nightTime = new DateTime(2026, 10, 15, 23, 30, 0, DateTimeKind.Utc);
        _specializedPolicy.CanExecuteRouteAtTime(true, nightTime).Should().BeFalse("23:30 está en ventana restringida (22:00 a 05:00)");

        var dayTime = new DateTime(2026, 10, 15, 11, 0, 0, DateTimeKind.Utc);
        _specializedPolicy.CanExecuteRouteAtTime(true, dayTime).Should().BeTrue("11:00 está fuera de ventana restringida");
    }

    [Fact]
    public async Task ApproveRouteAsync_Company2_RequiresSupervisorApproval()
    {
        _tenantContextMock.Setup(t => t.CurrentCompanyId).Returns(2);

        var route = new MasterRoute
        {
            CompanyId = 2,
            RouteCode = "RUT-MAQUILA-VTXSEC",
            RouteName = "Ruta Maquiladora Frontera",
            OriginLocationId = 1,
            OriginLocationName = "Reynosa",
            DestinationLocationId = 2,
            DestinationLocationName = "McAllen Terminal",
            RouteType = RouteCategory.IndustrialStaff,
            TotalDistanceKm = 45.0m,
            EstimatedDurationMinutes = 90,
            AuditSignatureSha256 = "SEAL-PRE-APPROVE",
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "tester"
        };
        _context.MasterRoutes.Add(route);
        await _context.SaveChangesAsync();

        var failCommand = new ApproveRouteCommand(
            RouteId: route.Id,
            ApprovedByUser: "", 
            Comments: "Intento sin firma"
        );
        var failResult = await _service.ApproveRouteAsync(failCommand);
        failResult.IsSuccess.Should().BeFalse();
        failResult.Error.Should().Contain("supervisor");

        var okCommand = new ApproveRouteCommand(
            RouteId: route.Id,
            ApprovedByUser: "supervisor_garcia",
            Comments: "Aprobación conforme a protocolo Seguridad"
        );
        var okResult = await _service.ApproveRouteAsync(okCommand);
        okResult.IsSuccess.Should().BeTrue();
        okResult.Value.ApprovedByUser.Should().Be("supervisor_garcia");
        okResult.Value.ApprovalDateUtc.Should().NotBeNull();
    }
}
