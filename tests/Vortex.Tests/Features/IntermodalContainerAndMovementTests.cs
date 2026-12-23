using System;
using System.Linq;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Xunit;
using Vortex.Application.Features.Intermodal.Dtos;
using Vortex.Domain.Entities;

namespace Vortex.Tests.Features;

public class IntermodalContainerAndMovementTests : IntermodalTestBase
{
    [Fact]
    public async Task GetContainersAsync_ReturnsFilteredByStatus()
    {
        _dbContext.IntermodalContainers.AddRange(
            new IntermodalContainer
            {
                CompanyId = 1,
                ContainerNumber = "MSCU1234567",
                ShippingLine = "MSC",
                SizeType = ContainerSizeType.DRY_40HC,
                Status = "IN_YARD",
                TareWeightKg = 3800m,
                MaxPayloadKg = 28000m
            },
            new IntermodalContainer
            {
                CompanyId = 1,
                ContainerNumber = "MAEU7654321",
                ShippingLine = "MAERSK",
                SizeType = ContainerSizeType.DRY_40FT,
                Status = "IN_TRANSIT",
                TareWeightKg = 3700m,
                MaxPayloadKg = 27000m
            }
        );
        await _dbContext.SaveChangesAsync();

        var resultInYard = await _service.GetContainersAsync("IN_YARD");
        var resultAll = await _service.GetContainersAsync(null);

        resultInYard.Should().HaveCount(1);
        resultInYard.First().ContainerNumber.Should().Be("MSCU1234567");
        resultAll.Should().HaveCount(2);
    }

    [Fact]
    public async Task CreateOrUpdateContainer_ValidPayload_ReturnsSuccessAndPersists()
    {
        var payload = new CreateOrUpdateContainerPayload(
            ContainerNumber: "CMAU9876543",
            SizeType: "DRY_40HC",
            ShippingLine: "CMA CGM",
            OwnerOrLessor: "Beacon Intermodal",
            TareWeightKg: 3900m,
            MaxPayloadKg: 28500m,
            SealNumber: "SL-998822",
            CustomsDeclarationNumber: "24-47-3021-00129",
            CurrentLocationOrHub: "PATIO MANZANILLO",
            Status: "IN_YARD",
            IsDamaged: false,
            DamageNotes: null
        );

        var result = await _service.CreateOrUpdateContainerAsync(null, payload);

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value!.ContainerNumber.Should().Be("CMAU9876543");

        var persisted = await _dbContext.IntermodalContainers.FirstOrDefaultAsync(c => c.ContainerNumber == "CMAU9876543");
        persisted.Should().NotBeNull();
        persisted!.ShippingLine.Should().Be("CMA CGM");
    }

    [Fact]
    public async Task CreateOrUpdateContainer_InvalidPayload_ReturnsValidationError()
    {
        var invalidPayload = new CreateOrUpdateContainerPayload(
            ContainerNumber: "", 
            SizeType: "DRY_40HC",
            ShippingLine: "",   
            OwnerOrLessor: "Triton",
            TareWeightKg: -100m, 
            MaxPayloadKg: 28000m,
            SealNumber: null,
            CustomsDeclarationNumber: null,
            CurrentLocationOrHub: "PATIO LAREDO",
            Status: "IN_YARD",
            IsDamaged: false,
            DamageNotes: null
        );

        var result = await _service.CreateOrUpdateContainerAsync(null, invalidPayload);

        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Contain("número de contenedor");
    }

    [Fact]
    public async Task RegisterMovement_ValidPayload_CalculatesCostsAndPersists()
    {
        var unit = new ForeignUnitInterchange
        {
            CompanyId = 1,
            UnitEconomicNumber = "SWFT-531024",
            ForeignCarrierLine = "SWIFT TRANSPORT",
            ForeignPlateNumber = "TX-88392",
            PlateState = "TX",
            UnitType = "DRY_VAN_53",
            InterchangeStatus = "AUTHORIZED"
        };
        _dbContext.ForeignUnitInterchanges.Add(unit);
        await _dbContext.SaveChangesAsync();

        var payload = new RegisterForeignBoxMovementPayload(
            ForeignUnitId: unit.Id,
            BoxEconomicNumber: "SWFT-531024",
            ForeignCarrierLine: "SWIFT TRANSPORT",
            MovementType: "COLOCACION",
            MovementDateUtc: DateTime.UtcNow,
            TripAssignmentId: 101,
            TripFolio: "VIAJE-2026-9001",
            CustomerId: 55,
            CustomerName: "ACME LOGISTICS MX",
            SubCustomer: "PLANTA QUERETARO",
            DestinationWarehouse: "BODEGA LAREDO CROSS-DOCK",
            TransferCarrierName: "TRANS-BORDER EXPRESS",
            BorderCrossingDateUtc: DateTime.UtcNow.AddHours(2),
            PendingCustomsClearance: false,
            PendingDataSubmission: false,
            MovementCostMxn: 4500.00m,
            MovementCostUsd: 250.00m,
            Comments: "Colocación prioritaria para exportación"
        );

        var result = await _service.CreateMovementAsync(payload);

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value!.BoxEconomicNumber.Should().Be("SWFT-531024");
        result.Value.MovementFolio.Should().StartWith("MOV-");

        var persisted = await _dbContext.ForeignBoxMovements.FirstOrDefaultAsync(m => m.ForeignUnitId == unit.Id);
        persisted.Should().NotBeNull();
        persisted!.CustomerName.Should().Be("ACME LOGISTICS MX");
    }

    [Fact]
    public async Task RegisterMovement_InvalidForeignUnit_Fails()
    {
        var payload = new RegisterForeignBoxMovementPayload(
            ForeignUnitId: 9999, 
            BoxEconomicNumber: "UNKNOWN-99",
            ForeignCarrierLine: "UNKNOWN",
            MovementType: "CRUCE",
            MovementDateUtc: DateTime.UtcNow,
            TripAssignmentId: null,
            TripFolio: null,
            CustomerId: null,
            CustomerName: "CLIENTE TEST",
            SubCustomer: "",
            DestinationWarehouse: "BODEGA FRONTERA",
            TransferCarrierName: null,
            BorderCrossingDateUtc: null,
            PendingCustomsClearance: true,
            PendingDataSubmission: false,
            MovementCostMxn: 0m,
            MovementCostUsd: 0m,
            Comments: null
        );

        var result = await _service.CreateMovementAsync(payload);

        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Contain("no existe");
    }
}
