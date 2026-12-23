using Vortex.Application.Features.Workshop.DTOs;
using Vortex.Application.Tenancy;
using Vortex.Common.Results;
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

namespace Vortex.Tests.Features;

public class WorkOrderServiceTests : IDisposable
{
    private readonly VortexDbContext _context;
    private readonly ITenantPolicyProvider _policyProvider;
    private readonly WorkOrderService _service;

    public WorkOrderServiceTests()
    {
        var services = new ServiceCollection();
        services.AddTransient<DefaultWorkshopApprovalPolicy>();
        services.AddTransient<StrictProfileWorkshopApprovalPolicy>();
        services.AddTransient<DefaultTripValidationPolicy>();
        services.AddTransient<StrictProfileTripValidationPolicy>();
        var sp = Vortex.Tests.Helpers.TenantTestRuleHelper.AddStrictProfileCache(services, 2).BuildServiceProvider();
        _policyProvider = new TenantPolicyProvider(sp);

        var options = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase($"WorkOrderTestDb_{Guid.NewGuid()}")
            .Options;

        _context = new VortexDbContext(options);
        _service = new WorkOrderService(_context, _policyProvider, NullLogger<WorkOrderService>.Instance);
    }

    public void Dispose()
    {
        _context.Database.EnsureDeleted();
        _context.Dispose();
    }

    [Fact]
    public async Task CreateAsync_WhenValidRequest_CreatesWorkOrderAndReturnsId()
    {

        var request = new CreateWorkOrderRequest
        {
            CompanyId = 1,
            Folio = "OT-2026-TEST-01",
            OrderType = "PREVENTIVO",
            UnitId = 10,
            UnitEconomicNumber = "T-100",
            WorkshopId = 1,
            WorkshopName = "Taller Central",
            Mileage = 50000,
            Comments = "Mantenimiento 50,000 km"
        };

        var result = await _service.CreateAsync(request, "TEST_USER");

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().BeGreaterThan(0);

        var order = await _context.WorkOrders.Include(o => o.Costs).FirstOrDefaultAsync(o => o.Id == result.Value);
        order.Should().NotBeNull();
        order!.Folio.Should().Be("OT-2026-TEST-01");
        order.Status.Should().Be("ABIERTA");
        order.Costs.TotalCost.Should().Be(0m);
    }

    [Fact]
    public async Task CreateAsync_DuplicateFolio_ReturnsFailure()
    {

        var request = new CreateWorkOrderRequest
        {
            CompanyId = 1,
            Folio = "OT-DUPLICATE",
            OrderType = "CORRECTIVO",
            UnitId = 10,
            UnitEconomicNumber = "T-100",
            WorkshopId = 1,
            WorkshopName = "Taller Central",
            Mileage = 20000
        };

        await _service.CreateAsync(request, "USER1");

        var result = await _service.CreateAsync(request, "USER2");

        result.IsFailure.Should().BeTrue();
        result.ErrorCode.Should().Be("DUPLICATE_FOLIO");
    }

    [Fact]
    public async Task AddTaskAndPart_RecalculatesCostsAndUpdatesTotal()
    {

        var orderId = (await _service.CreateAsync(new CreateWorkOrderRequest
        {
            CompanyId = 1,
            Folio = "OT-COSTS-01",
            OrderType = "CORRECTIVO",
            UnitId = 10,
            UnitEconomicNumber = "T-100",
            WorkshopId = 1,
            WorkshopName = "Taller Central",
            Mileage = 30000
        }, "USER")).Value;

        await _service.CreateTaskAsync(orderId, new AddWorkOrderTaskRequest
        {
            TaskId = 1,
            TaskName = "Alineación y Balanceo",
            MechanicId = 5,
            MechanicName = "Juan Pérez",
            EstimatedHours = 3.0m
        }, "USER");

        await _service.CreatePartAsync(orderId, new AddWorkOrderPartRequest
        {
            PartCode = "LLANTA-11R22",
            Description = "Llanta Radial Tracción",
            Quantity = 2,
            UnitPrice = 4500m
        }, "USER");

        var details = (await _service.GetByIdAsync(orderId)).Value;
        details.LaborCost.Should().Be(1050m);
        details.PartsCost.Should().Be(9000m);
        details.TotalCost.Should().Be(10050m);
        details.Tasks.Should().HaveCount(1);
        details.Parts.Should().HaveCount(1);
    }

    [Fact]
    public async Task StartExecution_WhenCostExceedsDefaultPolicyThreshold_RequiresAuthorization()
    {

        var orderId = (await _service.CreateAsync(new CreateWorkOrderRequest
        {
            CompanyId = 1,
            Folio = "OT-EXPENSIVE-01",
            OrderType = "CORRECTIVO",
            UnitId = 10,
            UnitEconomicNumber = "T-100",
            WorkshopId = 1,
            WorkshopName = "Taller Central",
            Mileage = 80000
        }, "USER")).Value;

        await _service.CreatePartAsync(orderId, new AddWorkOrderPartRequest
        {
            PartCode = "TURBO-CAT-C15",
            Description = "Turbocargador Caterpillar C15",
            Quantity = 1,
            UnitPrice = 18000m
        }, "USER");

        var startResult = await _service.StartExecutionAsync(orderId, "MECANICO");

        startResult.IsFailure.Should().BeTrue();
        startResult.ErrorCode.Should().Be("POL_APPROVAL_REQUIRED");

        var authResult = await _service.AuthorizeAsync(orderId, "GERENTE_TALLER");
        authResult.IsSuccess.Should().BeTrue();

        var retryStart = await _service.StartExecutionAsync(orderId, "MECANICO");
        retryStart.IsSuccess.Should().BeTrue();

        var updated = (await _service.GetByIdAsync(orderId)).Value;
        updated.Status.Should().Be("EN_PROCESO");
        updated.IsApproved.Should().BeTrue();
        updated.ApprovedBy.Should().Be("GERENTE_TALLER");
    }

    [Fact]
    public async Task StartExecution_Company2SpecializedPolicy_EnforcesStrictCorrectiveThreshold()
    {

        var orderId = (await _service.CreateAsync(new CreateWorkOrderRequest
        {
            CompanyId = 2,
            Folio = "OT-COMP2-01",
            OrderType = "CORRECTIVO",
            UnitId = 20,
            UnitEconomicNumber = "T-200",
            WorkshopId = 2,
            WorkshopName = "Taller Especializado",
            Mileage = 120000
        }, "USER")).Value;

        await _service.CreatePartAsync(orderId, new AddWorkOrderPartRequest
        {
            PartCode = "INYECC-BOSCH",
            Description = "Bomba de Inyección Bosch",
            Quantity = 1,
            UnitPrice = 11000m
        }, "USER");

        var startResult = await _service.StartExecutionAsync(orderId, "OPERARIO");

        startResult.IsFailure.Should().BeTrue();
        startResult.ErrorCode.Should().Be("POL_SPECIAL_APPROVAL_REQUIRED");
    }

    [Fact]
    public async Task StartExecution_Company2SpecializedPolicy_RejectsZeroMileage()
    {

        var orderId = (await _service.CreateAsync(new CreateWorkOrderRequest
        {
            CompanyId = 2,
            Folio = "OT-ZERO-KM",
            OrderType = "PREVENTIVO",
            UnitId = 20,
            UnitEconomicNumber = "T-200",
            WorkshopId = 2,
            WorkshopName = "Taller Especializado",
            Mileage = 0 
        }, "USER")).Value;

        var startResult = await _service.StartExecutionAsync(orderId, "OPERARIO");

        startResult.IsFailure.Should().BeTrue();
        startResult.ErrorCode.Should().Be("POL_MILEAGE_MANDATORY");
    }

    [Fact]
    public async Task CreateAsync_WhenOdometerIsLowerThanHistoricalMax_ReturnsOdometerCheckFailure()
    {
        var first = await _service.CreateAsync(new CreateWorkOrderRequest
        {
            CompanyId = 1,
            Folio = "OT-ODO-1",
            OrderType = "PREVENTIVO",
            UnitId = 55,
            UnitEconomicNumber = "T-55",
            WorkshopId = 1,
            WorkshopName = "Taller Central",
            Mileage = 120000
        }, "USER");
        first.IsSuccess.Should().BeTrue();

        var regressed = await _service.CreateAsync(new CreateWorkOrderRequest
        {
            CompanyId = 1,
            Folio = "OT-ODO-2",
            OrderType = "CORRECTIVO",
            UnitId = 55,
            UnitEconomicNumber = "T-55",
            WorkshopId = 1,
            WorkshopName = "Taller Central",
            Mileage = 115000
        }, "USER");

        regressed.IsFailure.Should().BeTrue();
        regressed.ErrorCode.Should().Be("WO_ODOMETER_CHECK");
        regressed.Error.Should().Contain("menor al último kilometraje registrado");
    }
}
