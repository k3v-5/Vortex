using Vortex.Application.Features.AssignmentOrders.DTOs;
using Vortex.Application.Tenancy;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Policies;
using Vortex.Infrastructure.Services;
using Vortex.Infrastructure.Tenancy;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;
using Xunit;

namespace Vortex.Tests.Infrastructure;

public class AssignmentOrderServiceTests
{
    private readonly ITenantPolicyProvider _policyProvider;

    public AssignmentOrderServiceTests()
    {
        var services = new ServiceCollection();
        services.AddTransient<DefaultTripValidationPolicy>();
        services.AddTransient<StrictProfileTripValidationPolicy>();
        _policyProvider = new TenantPolicyProvider(services.BuildServiceProvider());
    }

    private static VortexDbContext CreateInMemoryDbContext(string dbName)
    {
        var options = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase(databaseName: dbName)
            .Options;

        return new VortexDbContext(options);
    }

    [Fact]
    public async Task CreateAsync_WithValidRequest_PersistsOrderAndSatellites()
    {

        using var context = CreateInMemoryDbContext("CreateAsync_Success");
        var service = new AssignmentOrderService(context, _policyProvider, NullLogger<AssignmentOrderService>.Instance);

        var request = new CreateAssignmentOrderRequest
        {
            CompanyId = 1,
            Serie = "OA",
            Folio = "OA-TEST-001",
            TripType = "SENCILLO",
            Origin = "Monterrey, N.L.",
            Destination = "Saltillo, Coah.",
            UnitId = 10,
            DriverId = 20,
            Trailer1Number = "R-100",
            ScheduledDepartureUtc = DateTime.UtcNow.AddHours(1),
            ScheduledArrivalUtc = DateTime.UtcNow.AddHours(5),
            CartaPorteFolio = "CP-9901"
        };

        var result = await service.CreateAsync(request, "TEST_USER");

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().BeGreaterThan(0);

        var persisted = await context.AssignmentOrders
            .Include(o => o.Resources)
            .Include(o => o.Schedule)
            .Include(o => o.Tracking)
            .FirstOrDefaultAsync(o => o.Id == result.Value);

        persisted.Should().NotBeNull();
        persisted!.Folio.Should().Be("OA-TEST-001");
        persisted.CompanyId.Should().Be(1);
        persisted.CreatedBy.Should().Be("TEST_USER");

        persisted.Resources.Should().NotBeNull();
        persisted.Resources!.UnitId.Should().Be(10);
        persisted.Resources.PrimaryDriverId.Should().Be(20);
        persisted.Resources.Trailer1Number.Should().Be("R-100");

        persisted.Schedule.Should().NotBeNull();
        persisted.Schedule!.ScheduledDeparture.Should().BeCloseTo(request.ScheduledDepartureUtc.Value, TimeSpan.FromSeconds(1));

        persisted.Tracking.Should().NotBeNull();
        persisted.Tracking!.CartaPorteFolio.Should().Be("CP-9901");
    }

    [Fact]
    public async Task CreateAsync_WithDuplicateFolioInSameCompany_ReturnsFailure()
    {

        using var context = CreateInMemoryDbContext("CreateAsync_DuplicateFolio");
        var service = new AssignmentOrderService(context, _policyProvider, NullLogger<AssignmentOrderService>.Instance);

        var request = new CreateAssignmentOrderRequest
        {
            CompanyId = 1,
            Serie = "OA",
            Folio = "OA-DUP-01",
            TripType = "SENCILLO"
        };

        var firstResult = await service.CreateAsync(request, "USER1");
        firstResult.IsSuccess.Should().BeTrue();

        var secondResult = await service.CreateAsync(request, "USER2");

        secondResult.IsFailure.Should().BeTrue();
        secondResult.ErrorCode.Should().Be("DUPLICATE_FOLIO");
    }

    [Fact]
    public async Task GetByIdAsync_WhenExists_ReturnsCompleteDetailsWithCatalogLookups()
    {

        using var context = CreateInMemoryDbContext("GetByIdAsync_Success");
        var unit = new Unit(1, "T-700", "VIN12345678901234", "AA-11-BB", "Kenworth", 2024, "TRACTOCAMION", 1);
        var driver = new Employee(1, "OP-55", "Pedro Infante Cruz", "INCP500101XYZ", "INCP500101HDFRRN01", "OPERADOR", "LIC-1234", 1);
        context.Units.Add(unit);
        context.Employees.Add(driver);

        var order = new AssignmentOrder(1, 1, "OA", "OA-DETAIL-001", "SENCILLO", "Monterrey", "Guadalajara");
        order.AssignResources(unit.Id, driver.Id, "R-900");
        order.SetSchedule(DateTime.UtcNow.AddDays(1), DateTime.UtcNow.AddDays(2));
        order.SetTracking("CP-7711", "TIMBRADO_OK", "COMPLETAS");
        context.AssignmentOrders.Add(order);
        await context.SaveChangesAsync();

        var service = new AssignmentOrderService(context, _policyProvider, NullLogger<AssignmentOrderService>.Instance);

        var result = await service.GetByIdAsync(order.Id);

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value!.Folio.Should().Be("OA-DETAIL-001");
        result.Value.UnitEconomicNumber.Should().Be("T-700");
        result.Value.DriverFullName.Should().Be("Pedro Infante Cruz");
        result.Value.CartaPorteFolio.Should().Be("CP-7711");
        result.Value.Trailer1Number.Should().Be("R-900");
    }

    [Fact]
    public async Task GetByIdAsync_WhenNotFound_ReturnsFailure()
    {

        using var context = CreateInMemoryDbContext("GetByIdAsync_NotFound");
        var service = new AssignmentOrderService(context, _policyProvider, NullLogger<AssignmentOrderService>.Instance);

        var result = await service.GetByIdAsync(9999);

        result.IsFailure.Should().BeTrue();
        result.ErrorCode.Should().Be("NOT_FOUND");
    }

    [Fact]
    public async Task UpdateStatusAsync_WhenExists_UpdatesStatusAndUser()
    {

        using var context = CreateInMemoryDbContext("UpdateStatusAsync_Success");
        var order = new AssignmentOrder(1, 1, "OA", "OA-STATUS-01", "SENCILLO", "Origen", "Destino");
        context.AssignmentOrders.Add(order);
        await context.SaveChangesAsync();

        var service = new AssignmentOrderService(context, _policyProvider, NullLogger<AssignmentOrderService>.Instance);
        var request = new UpdateAssignmentOrderStatusRequest { NewStatus = "EN_RUTA" };

        var result = await service.UpdateStatusAsync(order.Id, request, "DESPACHO_USER");

        result.IsSuccess.Should().BeTrue();
        var updated = await context.AssignmentOrders.FindAsync(order.Id);
        updated!.Status.Should().Be("EN_RUTA");
        updated.UpdatedBy.Should().Be("DESPACHO_USER");
        updated.UpdatedAtUtc.Should().NotBeNull();
    }
}
