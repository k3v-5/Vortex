using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Moq;
using Xunit;
using FluentAssertions;
using Vortex.Application.Features.WorkshopAndWarehouse.DTOs;
using Vortex.Application.Features.WorkshopAndWarehouse.Services;
using Vortex.Application.Features.WorkshopAndWarehouse.Validators;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Application.Tenancy;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Policies;
using Vortex.Infrastructure.Services;

namespace Vortex.Tests.Features;

public class WorkshopAndWarehousePhase172Tests
{
    private readonly VortexDbContext _dbContext;
    private readonly Mock<ITenantPolicyProvider> _policyProviderMock;
    private readonly WorkshopAndWarehouseService _service;

    public WorkshopAndWarehousePhase172Tests()
    {
        var options = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase(databaseName: $"WorkshopWarehouseDb_{Guid.NewGuid()}")
            .Options;

        _dbContext = new VortexDbContext(options);

        _policyProviderMock = new Mock<ITenantPolicyProvider>();
        _policyProviderMock.Setup(p => p.GetPolicy<IWorkshopAndWarehousePolicy>(1))
            .Returns(new DefaultWorkshopAndWarehousePolicy());
        _policyProviderMock.Setup(p => p.GetPolicy<IWorkshopAndWarehousePolicy>(2))
            .Returns(new StrictProfileWorkshopAndWarehousePolicy());

        _service = new WorkshopAndWarehouseService(
            _dbContext,
            _policyProviderMock.Object,
            new CreateWorkshopWorkOrderValidator(),
            new CreatePartRequisitionValidator(),
            new CreateMechanicLaborActionValidator(),
            new CreateWarehouseStorageLocationValidator(),
            new CreateCatalogPartProductValidator(),
            new CreateMaintenanceKitValidator()
        );
    }

    [Fact]
    public void Policy_Default_HasExpectedValues()
    {
        var policy = new DefaultWorkshopAndWarehousePolicy();
        policy.EnforceStockVerificationBeforeDispatch(1).Should().BeTrue();
        policy.AllowEmergencyDirectRequisitionsWithoutOpenWorkOrder(1).Should().BeTrue();
        policy.GetStandardMechanicHourlyRate(1).Should().Be(180.00m);
        policy.EnforcePreventiveKitUsageForScheduledServices(1).Should().BeFalse();
        policy.GetMinimumStockAlertThresholdPercentage(1).Should().Be(15);
    }

    [Fact]
    public void Policy_Specialized_EnforcesZeroNegativeStock_And_KitUsage()
    {
        var policy = new StrictProfileWorkshopAndWarehousePolicy();
        policy.EnforceStockVerificationBeforeDispatch(2).Should().BeTrue();
        policy.AllowEmergencyDirectRequisitionsWithoutOpenWorkOrder(2).Should().BeFalse();
        policy.GetStandardMechanicHourlyRate(2).Should().Be(250.00m);
        policy.EnforcePreventiveKitUsageForScheduledServices(2).Should().BeTrue();
        policy.GetMinimumStockAlertThresholdPercentage(2).Should().Be(25);
    }

    [Fact]
    public async Task CreateWorkOrder_WithValidData_ReturnsSuccess()
    {
        var payload = new CreateWorkshopWorkOrderPayload(
            UnitCode: "TR-101",
            TrailerCode: "REM-02",
            WorkOrderType: "Preventivo",
            Priority: "Media",
            OdometerReading: 125000,
            EstimatedCompletionUtc: DateTime.UtcNow.AddHours(6),
            DiagnosticNotes: "Servicio preventivo de 125,000 km, cambio de filtros y aceite",
            CreatedByMechanic: "Mecánico Principal"
        );

        var result = await _service.CreateWorkOrderAsync(payload, 1);

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value.UnitCode.Should().Be("TR-101");
        result.Value.Status.Should().Be("Abierta");
        result.Value.WorkOrderNumber.Should().StartWith("OT-");
    }

    [Fact]
    public async Task CreateWorkOrder_WithEmptyUnitCode_FailsValidation()
    {
        var payload = new CreateWorkshopWorkOrderPayload(
            UnitCode: "",
            TrailerCode: null,
            WorkOrderType: "Preventivo",
            Priority: "Media",
            OdometerReading: 50000,
            EstimatedCompletionUtc: null,
            DiagnosticNotes: "Revisión rutinaria de frenos",
            CreatedByMechanic: "Mecánico Taller"
        );

        var result = await _service.CreateWorkOrderAsync(payload, 1);

        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Contain("La clave de la unidad es obligatoria");
    }

    [Fact]
    public async Task RequestPartForWorkOrder_WithValidData_ReturnsSuccess()
    {

        var orderRes = await _service.CreateWorkOrderAsync(new CreateWorkshopWorkOrderPayload(
            UnitCode: "TR-102",
            TrailerCode: null,
            WorkOrderType: "Correctivo",
            Priority: "Alta",
            OdometerReading: 98000,
            EstimatedCompletionUtc: null,
            DiagnosticNotes: "Falla en manguera de aire compresor",
            CreatedByMechanic: "Mecánico 2"
        ), 1);

        var reqPayload = new CreatePartRequisitionPayload(
            WorkOrderId: orderRes.Value.Id,
            ProductPartId: 1,
            ProductCode: "MANG-AIR-01",
            PartDescription: "Manguera reforzada 1/2 pulgada",
            QuantityRequested: 2.0m,
            UnitCost: 450.00m,
            WarehouseLocationCode: "BOD-CENTRAL"
        );

        var result = await _service.RequestPartForWorkOrderAsync(reqPayload, 1);

        result.IsSuccess.Should().BeTrue();
        result.Value.ProductCode.Should().Be("MANG-AIR-01");
        result.Value.Status.Should().Be("Pendiente");
    }

    [Fact]
    public async Task DispatchPartRequisition_DeductsStock_And_RecalculatesTotals()
    {

        await _service.CreatePartProductAsync(new CreateCatalogPartProductPayload(
            PartCode: "FILT-ACE-01",
            PartName: "Filtro de Aceite Sintético Fleetguard",
            BrandName: "Fleetguard",
            SatProductServiceCode: "25171700",
            SatUnitCode: "H87",
            BarcodeSku: "SKU-FILT-01",
            CurrentStock: 10.0m,
            MinimumStock: 2.0m,
            ReorderPoint: 4.0m,
            UnitCost: 350.00m,
            SalePrice: 500.00m,
            IsKit: false
        ), 1);

        var order = await _service.CreateWorkOrderAsync(new CreateWorkshopWorkOrderPayload(
            UnitCode: "TR-103",
            TrailerCode: null,
            WorkOrderType: "Preventivo",
            Priority: "Media",
            OdometerReading: 75000,
            EstimatedCompletionUtc: null,
            DiagnosticNotes: "Afinación básica",
            CreatedByMechanic: "Mecánico 1"
        ), 1);

        var req = await _service.RequestPartForWorkOrderAsync(new CreatePartRequisitionPayload(
            WorkOrderId: order.Value.Id,
            ProductPartId: 1,
            ProductCode: "FILT-ACE-01",
            PartDescription: "Filtro de Aceite Sintético Fleetguard",
            QuantityRequested: 2.0m,
            UnitCost: 350.00m,
            WarehouseLocationCode: "BOD-CENTRAL"
        ), 1);

        var dispatchRes = await _service.DispatchPartRequisitionAsync(req.Value.Id, 2.0m, "JefeAlmacen", 1);

        dispatchRes.IsSuccess.Should().BeTrue();
        dispatchRes.Value.Status.Should().Be("Surtida");
        dispatchRes.Value.QuantityDispatched.Should().Be(2.0m);
        dispatchRes.Value.TotalCost.Should().Be(700.00m);

        const int expectedCompanyId = 1;
        var part = await _dbContext.CatalogPartProductItems.FirstAsync(p => p.PartCode == "FILT-ACE-01" && p.CompanyId == expectedCompanyId);
        part.CurrentStock.Should().Be(8.0m);
    }

    [Fact]
    public async Task DispatchPartRequisition_WhenStockInsufficient_FailsValidation_UnderPolicy()
    {

        await _service.CreatePartProductAsync(new CreateCatalogPartProductPayload(
            PartCode: "BALAT-DEL-01",
            PartName: "Juego Balatas Delanteras Bendix",
            BrandName: "Bendix",
            SatProductServiceCode: "25171700",
            SatUnitCode: "H87",
            BarcodeSku: "SKU-BALAT-01",
            CurrentStock: 1.0m,
            MinimumStock: 2.0m,
            ReorderPoint: 4.0m,
            UnitCost: 1200.00m,
            SalePrice: 1800.00m,
            IsKit: false
        ), 1);

        var order = await _service.CreateWorkOrderAsync(new CreateWorkshopWorkOrderPayload(
            UnitCode: "TR-104",
            TrailerCode: null,
            WorkOrderType: "Correctivo",
            Priority: "Alta",
            OdometerReading: 110000,
            EstimatedCompletionUtc: null,
            DiagnosticNotes: "Cambio de frenos delanteros",
            CreatedByMechanic: "Mecánico Frenos"
        ), 1);

        var req = await _service.RequestPartForWorkOrderAsync(new CreatePartRequisitionPayload(
            WorkOrderId: order.Value.Id,
            ProductPartId: 1,
            ProductCode: "BALAT-DEL-01",
            PartDescription: "Juego Balatas Delanteras Bendix",
            QuantityRequested: 4.0m,
            UnitCost: 1200.00m,
            WarehouseLocationCode: "BOD-CENTRAL"
        ), 1);

        var result = await _service.DispatchPartRequisitionAsync(req.Value.Id, 4.0m, "JefeAlmacen", 1);

        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Contain("Existencias insuficientes");
    }

    [Fact]
    public async Task RecordMechanicAction_CalculatesAmount_And_UpdatesWorkOrderStatus()
    {

        var order = await _service.CreateWorkOrderAsync(new CreateWorkshopWorkOrderPayload(
            UnitCode: "TR-105",
            TrailerCode: null,
            WorkOrderType: "Correctivo",
            Priority: "Media",
            OdometerReading: 60000,
            EstimatedCompletionUtc: null,
            DiagnosticNotes: "Fuga en sistema de enfriamiento",
            CreatedByMechanic: "Operario 1"
        ), 1);

        var laborRes = await _service.CreateMechanicActionAsync(new CreateMechanicLaborActionPayload(
            WorkOrderId: order.Value.Id,
            MechanicEmployeeId: 10,
            MechanicName: "Pedro Mecánico",
            ActionDescription: "Reemplazo de abrazaderas y termostato",
            Category: "Mecanica",
            HoursSpent: 3.0m,
            HourlyRate: null 
        ), 1);

        laborRes.IsSuccess.Should().BeTrue();
        laborRes.Value.HourlyRate.Should().Be(180.00m);
        laborRes.Value.TotalLaborAmount.Should().Be(540.00m);

        var updatedOrder = await _service.GetWorkOrderByIdAsync(order.Value.Id, 1);
        updatedOrder.Value.Status.Should().Be("EnProceso");
        updatedOrder.Value.TotalLaborCost.Should().Be(540.00m);
    }

    [Fact]
    public async Task CompleteWorkOrder_ComputesTotalCosts_And_GeneratesSupervisorSignature()
    {

        var order = await _service.CreateWorkOrderAsync(new CreateWorkshopWorkOrderPayload(
            UnitCode: "TR-106",
            TrailerCode: "REM-05",
            WorkOrderType: "Preventivo",
            Priority: "Media",
            OdometerReading: 150000,
            EstimatedCompletionUtc: null,
            DiagnosticNotes: "Servicio completo 150K",
            CreatedByMechanic: "Taller General"
        ), 1);

        await _service.CreateMechanicActionAsync(new CreateMechanicLaborActionPayload(
            WorkOrderId: order.Value.Id,
            MechanicEmployeeId: 11,
            MechanicName: "Juan Mecánico",
            ActionDescription: "Inspección y ajuste de frenos",
            Category: "Mecanica",
            HoursSpent: 2.0m,
            HourlyRate: 200.00m
        ), 1);

        var completeRes = await _service.CompleteWorkOrderAsync(order.Value.Id, "Pruebas de ruta aprobadas.", 1);

        completeRes.IsSuccess.Should().BeTrue();
        completeRes.Value.Status.Should().Be("Completada");
        completeRes.Value.TotalLaborCost.Should().Be(400.00m);
        completeRes.Value.SupervisorSignatureHash.Should().NotBeNullOrWhiteSpace();
        completeRes.Value.SupervisorSignatureHash!.Length.Should().Be(64); 
    }

    [Fact]
    public async Task CreateWarehouseLocation_And_CatalogPartProduct_Succeeds()
    {
        var locRes = await _service.CreateWarehouseLocationAsync(new CreateWarehouseStorageLocationPayload(
            WarehouseCode: "BOD-NORTE",
            WarehouseName: "Almacén Refacciones Norte",
            Aisle: "A-02",
            Rack: "R-03",
            Shelf: "N-01",
            Bin: "G-05",
            CapacityVolumeM3: 8.5m,
            IsHazardousMaterialStorage: false,
            ResponsiblePerson: "Encargado Norte"
        ), 1);

        locRes.IsSuccess.Should().BeTrue();
        locRes.Value.WarehouseCode.Should().Be("BOD-NORTE");

        var locations = await _service.GetWarehouseLocationsAsync(1);
        locations.Value.Should().Contain(l => l.WarehouseCode == "BOD-NORTE");
    }

    [Fact]
    public async Task CreateMaintenanceKit_And_GetKpis_ReturnsAggregatedMetrics()
    {

        var kitRes = await _service.CreateMaintenanceKitAsync(new CreateMaintenanceKitPayload(
            KitCode: "KIT-AFIN-01",
            KitName: "Kit Afinación Mayor Motores Cummins ISX",
            MaintenanceServiceType: "AfinacionMayor",
            EstimatedLaborHours: 5.0m,
            StandardKitCost: 4850.00m,
            IncludedItemsSummary: "Filtros de aceite, diesel, aire, refrigerante y anticongelante"
        ), 1);

        kitRes.IsSuccess.Should().BeTrue();
        kitRes.Value.KitCode.Should().Be("KIT-AFIN-01");

        var kpis = await _service.GetKpisAsync(1);
        kpis.IsSuccess.Should().BeTrue();
        kpis.Value.AvailableKitsCount.Should().BeGreaterThanOrEqualTo(1);
    }
}
