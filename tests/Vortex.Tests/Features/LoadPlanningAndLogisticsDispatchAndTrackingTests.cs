using System;
using System.Threading.Tasks;
using FluentAssertions;
using Xunit;
using Vortex.Application.Features.LoadPlanningAndLogistics.DTOs;
using Vortex.Domain.Entities;

namespace Vortex.Tests.Features;

public class LoadPlanningAndLogisticsDispatchAndTrackingTests : LoadPlanningAndLogisticsTestBase
{
    [Fact]
    public async Task ValidateAndDispatchLoadPlanAsync_ShouldGenerateSha256SignatureAndSetInTransit()
    {
        var plan = new LogisticsLoadPlan
        {
            CompanyId = 1,
            PlanFolio = "PLAN-DISPATCH-01",
            AssignedCarHaulerMadrinaNumber = "MAD-77",
            MaxVehicleCapacity = 10,
            LoadedVehicleCount = 6,
            Status = "EnCarga"
        };
        _dbContext.LogisticsLoadPlans.Add(plan);

        var order = new TransportOrderRequest
        {
            CompanyId = 1,
            OrderFolio = "ORD-DSP-01",
            AssociatedLoadPlanId = 0,
            Status = "Asignado"
        };
        _dbContext.TransportOrderRequests.Add(order);

        var madrina = new CarHaulerMadrinaYardItem
        {
            CompanyId = 1,
            MadrinaNumber = "MAD-77",
            OperationalStatus = "Disponible"
        };
        _dbContext.CarHaulerMadrinaYardItems.Add(madrina);

        await _dbContext.SaveChangesAsync();

        order.AssociatedLoadPlanId = plan.Id;
        await _dbContext.SaveChangesAsync();

        var dispatchRequest = new ValidateAndDispatchLoadPlanRequest(
            plan.Id,
            "Ing. Roberto Garza",
            "Inspección física y estiba correcta de vehículos aprobada"
        );

        var result = await _service.ValidateAndDispatchLoadPlanAsync(dispatchRequest, 1);

        result.IsSuccess.Should().BeTrue();
        result.Value.Status.Should().Be("Despachado");
        result.Value.SupervisorValidationSignature.Should().NotBeNullOrEmpty();
        result.Value.ActualDepartureDateUtc.Should().NotBeNull();

        var updatedOrder = await _dbContext.TransportOrderRequests.FindAsync(order.Id);
        updatedOrder!.Status.Should().Be("EnTransito");

        var updatedMadrina = await _dbContext.CarHaulerMadrinaYardItems.FindAsync(madrina.Id);
        updatedMadrina!.OperationalStatus.Should().Be("EnRuta");
        updatedMadrina.CurrentOccupiedSlots.Should().Be(6);
    }

    [Fact]
    public async Task CreateCarHaulerAsync_ShouldRegisterMadrinaInYard()
    {
        var request = new CreateCarHaulerMadrinaYardItemRequest(
            1,
            "MAD-108",
            "44-UA-8B",
            "SERIE-DOL-9901",
            10,
            "Patio Central Monterrey",
            DateTime.UtcNow.AddMonths(6),
            true,
            "Madrina de 2 niveles en excelente estado estructural"
        );

        var result = await _service.CreateCarHaulerAsync(request, "JefeDePatio");

        result.IsSuccess.Should().BeTrue();
        result.Value.MadrinaNumber.Should().Be("MAD-108");
        result.Value.OperationalStatus.Should().Be("Disponible");
        result.Value.CurrentYardLocation.Should().Be("Patio Central Monterrey");
    }

    [Fact]
    public async Task RegisterVehicleVinAsync_StrictValidation_WithInvalidLength_ShouldFail()
    {
        var invalidRequest = new CreateVehicleVinTrackingItemRequest(
            1,
            "SHORT_VIN",
            "Ford",
            "Mustang Dark Horse",
            2025,
            "Azul Atlas",
            null,
            null,
            "",
            1,
            "Recibido"
        );

        var result = await _service.CreateVehicleVinAsync(invalidRequest, "InspectorPatio");

        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Contain("17 caracteres");
    }

    [Fact]
    public async Task RegisterVehicleVinAsync_WithValid17Chars_ShouldSucceed()
    {
        var validRequest = new CreateVehicleVinTrackingItemRequest(
            1,
            "3FA6P0H78HR123456",
            "Ford",
            "Fusion Hybrid",
            2024,
            "Plata",
            null,
            null,
            "MAD-55",
            2,
            "Recibido"
        );

        var result = await _service.CreateVehicleVinAsync(validRequest, "InspectorPatio");

        result.IsSuccess.Should().BeTrue();
        result.Value.VinNumber.Should().Be("3FA6P0H78HR123456");
        result.Value.Brand.Should().Be("Ford");
        result.Value.PositionDeckIndex.Should().Be(2);
    }

    [Fact]
    public async Task CreateEquipmentAssignmentAsync_And_CargoClassification_ShouldSucceed()
    {
        var eqRequest = new CreateCargoRiggingEquipmentAssignmentRequest(
            1,
            "RIG-2026-001",
            "BandaTensora",
            "BT-4IN-5000",
            12,
            "MAD-77",
            "Juan Perez",
            "Bandas de 4 pulgadas con matraca en perfecto estado"
        );

        var eqResult = await _service.CreateEquipmentAssignmentAsync(eqRequest, "AlmacenistaRigging");
        eqResult.IsSuccess.Should().BeTrue();
        eqResult.Value.AssignmentFolio.Should().Be("RIG-2026-001");
        eqResult.Value.Quantity.Should().Be(12);

        var classRequest = new CreateCargoTypeClassificationRequest(
            1,
            "AUTO-SEDAN",
            "Automóviles Tipo Sedán y Compactos",
            "Automotriz",
            22000m,
            false,
            "Vehículos ligeros de pasajeros transportados en madrinas de doble piso"
        );

        var classResult = await _service.CreateCargoClassificationAsync(classRequest, "IngLogistica");
        classResult.IsSuccess.Should().BeTrue();
        classResult.Value.CargoCode.Should().Be("AUTO-SEDAN");
        classResult.Value.RequiresSpecialRiggingPermit.Should().BeFalse();
    }
}
