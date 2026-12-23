using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Vortex.Application.Features.IndustrialMachineryWeighing.Dtos;
using Vortex.Application.Features.IndustrialMachineryWeighing.Validators;
using Vortex.Domain.Entities;
using FluentAssertions;
using Xunit;

namespace Vortex.Tests.Features;

public class IndustrialMachineryCollectionTests : IndustrialMachineryTestBase
{
    [Fact]
    public async Task CreateCollectionOrder_ShouldSucceed_WithItemsManifest()
    {
        var request = new CreateMaterialCollectionOrderRequest(
            CollectionFolio: "REC-2026-001",
            ShippingOrderId: 501,
            ClientId: 25,
            ClientName: "Industrias del Vidrio y Reciclaje",
            ScheduledDate: DateTime.UtcNow.AddDays(1),
            CollectionAddress: "Parque Industrial Escobedo, Bodega 4",
            RouteOrder: 1,
            EstimatedWeightKg: 12000m,
            AgreedAmount: 8500m,
            AssignedVehiclePlates: "44-CC-3D",
            DriverName: "Carlos Méndez",
            Observation: "Recolección de pedacería y desecho clasificado",
            Items: new List<CreateCollectionItemRequest>
            {
                new(
                    SatProductCode: "24112600",
                    SatUnitCode: "KGM",
                    ProductDescription: "Vidrio plano para reciclaje",
                    LoadingQuantity: 12000m,
                    UnloadingQuantity: 12000m,
                    UnitOfMeasure: "KG",
                    StccHazardousCode: null,
                    IsHazardousMaterial: false,
                    CofeprisSectorCode: null,
                    ActiveIngredientName: null,
                    ChemicalName: null,
                    BatchNumber: "LOT-VID-01",
                    ExpirationDate: null
                )
            }
        );

        var result = await _service.CreateCollectionOrderAsync(request);

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value.CollectionFolio.Should().Be("REC-2026-001");
        result.Value.Items.Should().HaveCount(1);
        result.Value.Items[0].ProductDescription.Should().Be("Vidrio plano para reciclaje");
    }

    [Fact]
    public async Task GetPendingCollections_ShouldReturnOnlyActiveOrders()
    {
        var order1 = new MaterialCollectionOrder
        {
            CompanyId = 1,
            CollectionFolio = "REC-ACTIVE",
            ClientId = 1,
            ClientName = "Cliente 1",
            ScheduledDate = DateTime.UtcNow,
            CollectionAddress = "Ruta 1",
            Status = "PROGRAMADA"
        };
        var order2 = new MaterialCollectionOrder
        {
            CompanyId = 1,
            CollectionFolio = "REC-DONE",
            ClientId = 2,
            ClientName = "Cliente 2",
            ScheduledDate = DateTime.UtcNow,
            CollectionAddress = "Ruta 2",
            Status = "RECOLECTADA" 
        };

        _dbContext.MaterialCollectionOrders.AddRange(order1, order2);
        await _dbContext.SaveChangesAsync();

        var result = await _service.GetPendingCollectionsAsync();

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().Contain(o => o.CollectionFolio == "REC-ACTIVE");
        result.Value.Should().NotContain(o => o.CollectionFolio == "REC-DONE");
    }

    [Fact]
    public async Task RegisterMachineryUnit_ShouldSucceed_WhenValid()
    {
        var request = new RegisterMachineryUnitRequest(
            EconomicNumber: "EXC-01",
            MachineryType: "EXCAVADORA",
            Brand: "Caterpillar",
            Model: "320D",
            ModelYear: 2022,
            SerialVinNumber: "CAT320D009871X",
            CurrentHourMeter: 2450.5m,
            OperatingCapacityTons: 22.5m,
            AssignedBaseLocation: "Base Minera Galeana",
            HourlyRentalRate: 1450m,
            Notes: "Excavadora con oruga metálica y cucharón de 1.2m3"
        );

        var result = await _service.CreateMachineryUnitAsync(request);

        result.IsSuccess.Should().BeTrue();
        result.Value.EconomicNumber.Should().Be("EXC-01");
        result.Value.CurrentHourMeter.Should().Be(2450.5m);
    }

    [Fact]
    public async Task RegisterMachineryUnit_ShouldFail_WhenEconomicNumberDuplicate()
    {
        var request = new RegisterMachineryUnitRequest(
            EconomicNumber: "GRUA-50",
            MachineryType: "GRUA_INDUSTRIAL",
            Brand: "Liebherr",
            Model: "LTM 1050",
            ModelYear: 2021,
            SerialVinNumber: "LIEBHERR-50-X",
            CurrentHourMeter: 1200m,
            OperatingCapacityTons: 50m,
            AssignedBaseLocation: "Puerto Altamira",
            HourlyRentalRate: 3500m,
            Notes: null
        );

        var first = await _service.CreateMachineryUnitAsync(request);
        first.IsSuccess.Should().BeTrue();

        var second = await _service.CreateMachineryUnitAsync(request);
        second.IsSuccess.Should().BeFalse();
        second.Error.Should().Contain("ya existe");
    }

    [Fact]
    public async Task LogMachineryTask_ShouldCalculateHoursAndSubtotal_AndUpdateHourMeter()
    {
        var unitResult = await _service.CreateMachineryUnitAsync(new RegisterMachineryUnitRequest(
            EconomicNumber: "RETRO-03",
            MachineryType: "RETROEXCAVADORA",
            Brand: "John Deere",
            Model: "310SL",
            ModelYear: 2020,
            SerialVinNumber: "JD310SL-8871",
            CurrentHourMeter: 1500.0m,
            OperatingCapacityTons: 8m,
            AssignedBaseLocation: "Patio Central",
            HourlyRentalRate: 800m,
            Notes: null
        ));

        var logRequest = new LogMachineryWorkTaskRequest(
            MachineryUnitId: unitResult.Value.Id,
            ShippingOrderId: 301,
            TaskCode: "TSK-EXC-01",
            TaskDescription: "Excavación de zanja para tubería pluvial",
            WorkDate: DateTime.UtcNow,
            InitialHourMeter: 1500.0m,
            FinalHourMeter: 1508.5m, 
            HourlyRate: 800m,
            OperatorEmployeeId: 105,
            OperatorName: "Martín Rangel",
            SupervisorNotes: "Supervisado y avalado por Ing. Residente"
        );

        var taskResult = await _service.LogMachineryTaskAsync(logRequest);

        taskResult.IsSuccess.Should().BeTrue();
        taskResult.Value.TotalHoursWorked.Should().Be(8.5m);
        taskResult.Value.SubtotalAmount.Should().Be(6800.0m); 

        var updatedUnit = await _dbContext.IndustrialMachineryUnits.FindAsync(unitResult.Value.Id);
        updatedUnit!.CurrentHourMeter.Should().Be(1508.5m);
    }

    [Fact]
    public async Task LogMachineryTask_ShouldFail_WhenFinalHourMeterIsLowerThanInitial()
    {
        var unitResult = await _service.CreateMachineryUnitAsync(new RegisterMachineryUnitRequest(
            EconomicNumber: "TOLVA-09",
            MachineryType: "TOLVA_VOLTEO",
            Brand: "Kenworth",
            Model: "T880",
            ModelYear: 2023,
            SerialVinNumber: "KW-T880-9901",
            CurrentHourMeter: 500m,
            OperatingCapacityTons: 30m,
            AssignedBaseLocation: "Cantera Sur",
            HourlyRentalRate: 950m,
            Notes: null
        ));

        var invalidRequest = new LogMachineryWorkTaskRequest(
            MachineryUnitId: unitResult.Value.Id,
            ShippingOrderId: null,
            TaskCode: "TSK-ERR",
            TaskDescription: "Error de captura de horómetro",
            WorkDate: DateTime.UtcNow,
            InitialHourMeter: 500.0m,
            FinalHourMeter: 490.0m, 
            HourlyRate: 950m,
            OperatorEmployeeId: 101,
            OperatorName: "Operador",
            SupervisorNotes: null
        );

        var taskResult = await _service.LogMachineryTaskAsync(invalidRequest);

        taskResult.IsSuccess.Should().BeFalse();
        taskResult.Error.Should().Contain("superior");
    }

    [Fact]
    public void FluentValidators_TaskValidation_ShouldEnforceBusinessRules()
    {
        var taskValidator = new LogMachineryWorkTaskRequestValidator();
        var invalidTask = new LogMachineryWorkTaskRequest(
            MachineryUnitId: 0,
            ShippingOrderId: null,
            TaskCode: "",
            TaskDescription: "",
            WorkDate: DateTime.UtcNow,
            InitialHourMeter: 100m,
            FinalHourMeter: 90m, 
            HourlyRate: -10m,
            OperatorEmployeeId: 0,
            OperatorName: "",
            SupervisorNotes: null
        );

        var taskResult = taskValidator.Validate(invalidTask);
        taskResult.IsValid.Should().BeFalse();
        taskResult.Errors.Should().Contain(e => e.PropertyName == "FinalHourMeter");
    }
}
