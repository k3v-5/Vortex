using System;
using System.Threading.Tasks;
using FluentAssertions;
using Xunit;
using Vortex.Application.Features.LoadPlanningAndLogistics.DTOs;
using Vortex.Domain.Entities;
using Vortex.Infrastructure.Policies;

namespace Vortex.Tests.Features;

public class LoadPlanningAndLogisticsPlanAndOrderTests : LoadPlanningAndLogisticsTestBase
{
    [Fact]
    public void Policies_DefaultAndSpecialized_ReturnExpectedMultiTenantRules()
    {
        var defaultPolicy = new DefaultLoadPlanningAndLogisticsPolicy();
        defaultPolicy.EnforceStrictIsoVinValidation(1).Should().BeTrue();
        defaultPolicy.EnforceRiggingEquipmentPreInspection(1).Should().BeFalse();
        defaultPolicy.GetMaxVehicleCapacityPerCarHauler(1).Should().Be(10);
        defaultPolicy.AllowPartialOrderBilling(1).Should().BeTrue();
        defaultPolicy.GetMaxLoadConsolidationWindowHours(1).Should().Be(48);

        var specPolicy = new StrictProfileLoadPlanningAndLogisticsPolicy();
        specPolicy.EnforceStrictIsoVinValidation(2).Should().BeTrue();
        specPolicy.EnforceRiggingEquipmentPreInspection(2).Should().BeTrue();
        specPolicy.GetMaxVehicleCapacityPerCarHauler(2).Should().Be(8);
        specPolicy.AllowPartialOrderBilling(2).Should().BeFalse();
        specPolicy.GetMaxLoadConsolidationWindowHours(2).Should().Be(24);
    }

    [Fact]
    public async Task GetKpisAsync_ShouldComputeOperationalMetrics()
    {
        _dbContext.LogisticsLoadPlans.Add(new LogisticsLoadPlan
        {
            CompanyId = 1,
            PlanFolio = "PLAN-001",
            Status = "EnCarga",
            OriginTerminal = "Monterrey",
            DestinationTerminal = "Laredo"
        });

        _dbContext.TransportOrderRequests.Add(new TransportOrderRequest
        {
            CompanyId = 1,
            OrderFolio = "ORD-001",
            ClientName = "General Motors",
            AgreedFreightRate = 45000m,
            Status = "Registrado"
        });

        _dbContext.CarHaulerMadrinaYardItems.Add(new CarHaulerMadrinaYardItem
        {
            CompanyId = 1,
            MadrinaNumber = "MAD-101",
            OperationalStatus = "Disponible"
        });

        _dbContext.VehicleVinTrackingItems.Add(new VehicleVinTrackingItem
        {
            CompanyId = 1,
            VinNumber = "1G1YC2D45J5100001",
            Status = "EnTransito"
        });

        await _dbContext.SaveChangesAsync();

        var result = await _service.GetKpisAsync(1);

        result.IsSuccess.Should().BeTrue();
        result.Value.ActiveLoadPlansCount.Should().Be(1);
        result.Value.PendingTransportOrdersCount.Should().Be(1);
        result.Value.AvailableCarHaulersCount.Should().Be(1);
        result.Value.TrackedVinsInTransitCount.Should().Be(1);
        result.Value.ActiveFreightRevenueMxn.Should().Be(45000m);
    }

    [Fact]
    public async Task CreateLoadPlanAsync_WithValidData_CreatesPlanAndEnforcesMaxCapacity()
    {
        var requestCompany1 = new CreateLogisticsLoadPlanRequest(
            1,
            "PLAN-MTY-001",
            "Flete consolidado autos nuevos",
            "Patio Huinala",
            "Patio Silao",
            DateTime.UtcNow.AddDays(1),
            "T-204",
            "MAD-88",
            "Juan Perez",
            12,
            18500m
        );

        var result = await _service.CreateLoadPlanAsync(requestCompany1, "OperadorTrafico");

        result.IsSuccess.Should().BeTrue();
        result.Value.PlanFolio.Should().Be("PLAN-MTY-001");
        result.Value.MaxVehicleCapacity.Should().Be(10);
        result.Value.Status.Should().Be("Borrador");

        var requestCompany2 = new CreateLogisticsLoadPlanRequest(
            2,
            "PLAN-SLW-002",
            "Flete automotriz especializado",
            "Patio Ramos Arizpe",
            "Patio Toluca",
            DateTime.UtcNow.AddDays(1),
            "T-305",
            "MAD-99",
            "Carlos Lopez",
            10,
            21000m
        );

        var result2 = await _service.CreateLoadPlanAsync(requestCompany2, "OperadorTrafico");
        result2.IsSuccess.Should().BeTrue();
        result2.Value.MaxVehicleCapacity.Should().Be(8);
    }

    [Fact]
    public async Task CreateTransportOrderAsync_ShouldRegisterOrderSuccessfully()
    {
        var request = new CreateTransportOrderRequest(
            1,
            "PED-2026-001",
            10,
            "Stellantis México",
            "Planta Derramadero",
            "Puerto Veracruz",
            DateTime.UtcNow.AddDays(3),
            8,
            68000m,
            "MXN",
            "Manejo con precaución, unidades último modelo"
        );

        var result = await _service.CreateTransportOrderAsync(request, "EjecutivoComercial");

        result.IsSuccess.Should().BeTrue();
        result.Value.OrderFolio.Should().Be("PED-2026-001");
        result.Value.ClientName.Should().Be("Stellantis México");
        result.Value.RequestedVehicleCount.Should().Be(8);
        result.Value.Status.Should().Be("Registrado");
    }

    [Fact]
    public async Task AssignOrderToLoadPlanAsync_WhenCapacityAvailable_ShouldAssignAndIncrementCount()
    {
        var plan = new LogisticsLoadPlan
        {
            CompanyId = 1,
            PlanFolio = "PLAN-ASG-01",
            MaxVehicleCapacity = 10,
            LoadedVehicleCount = 2,
            Status = "Borrador"
        };
        _dbContext.LogisticsLoadPlans.Add(plan);

        var order = new TransportOrderRequest
        {
            CompanyId = 1,
            OrderFolio = "PED-ASG-01",
            RequestedVehicleCount = 6,
            Status = "Registrado"
        };
        _dbContext.TransportOrderRequests.Add(order);
        await _dbContext.SaveChangesAsync();

        var result = await _service.AssignOrderToLoadPlanAsync(order.Id, plan.Id, 1, "PlanificadorLogistico");

        result.IsSuccess.Should().BeTrue();
        result.Value.Status.Should().Be("Asignado");
        result.Value.AssociatedLoadPlanId.Should().Be(plan.Id);

        var updatedPlan = await _dbContext.LogisticsLoadPlans.FindAsync(plan.Id);
        updatedPlan!.LoadedVehicleCount.Should().Be(8);
        updatedPlan.Status.Should().Be("EnCarga");
    }

    [Fact]
    public async Task AssignOrderToLoadPlanAsync_WhenExceedsCapacity_ShouldReturnFailure()
    {
        var plan = new LogisticsLoadPlan
        {
            CompanyId = 1,
            PlanFolio = "PLAN-FULL-01",
            MaxVehicleCapacity = 10,
            LoadedVehicleCount = 8,
            Status = "EnCarga"
        };
        _dbContext.LogisticsLoadPlans.Add(plan);

        var order = new TransportOrderRequest
        {
            CompanyId = 1,
            OrderFolio = "PED-OVER-01",
            RequestedVehicleCount = 4,
            Status = "Registrado"
        };
        _dbContext.TransportOrderRequests.Add(order);
        await _dbContext.SaveChangesAsync();

        var result = await _service.AssignOrderToLoadPlanAsync(order.Id, plan.Id, 1, "PlanificadorLogistico");

        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Contain("Capacidad excedida");
    }
}
