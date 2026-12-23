using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Vortex.Application.Dtos;
using Vortex.Application.Tenancy;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Moq;
using Xunit;

namespace Vortex.Tests.Features;

public partial class FreightOrderTests
{
    internal readonly VortexDbContext _dbContext;
    internal readonly Mock<ITenantPolicyProvider> _policyProviderMock;
    internal readonly FreightOrderService _service;

    public FreightOrderTests()
    {
        var options = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase(databaseName: $"FreightOrderTests_{Guid.NewGuid()}")
            .Options;

        var tenantContextMock = new Mock<ITenantContext>();
        tenantContextMock.Setup(tc => tc.CurrentCompanyId).Returns(0); 

        _dbContext = new VortexDbContext(options, tenantContextMock.Object);

        _policyProviderMock = new Mock<ITenantPolicyProvider>();
        _policyProviderMock.Setup(p => p.GetPolicy<IFreightOrderPolicy>(1))
            .Returns(new DefaultFreightOrderPolicy());
        _policyProviderMock.Setup(p => p.GetPolicy<IFreightOrderPolicy>(2))
            .Returns(new StrictProfileFreightOrderPolicy());

        _service = new FreightOrderService(_dbContext, _policyProviderMock.Object);
    }

    [Fact]
    public async Task CreateOrder_ShouldCalculateTaxesAndGenerateCanonicalFolio()
    {
        var dto = new CreateFreightOrderDto(
            CompanyId: 1,
            BookingReference: "BKG-TEST-001",
            CustomerId: 101,
            CustomerName: "Cervecería Modelo de México",
            CustomerPurchaseOrder: "PO-MOD-101",
            CommercialAgreementCode: "CONV-BEV",
            CommercialAgreementName: "Convenio Bebidas",
            CargoType: FreightCargoType.GeneralSeca,
            ScheduledLoadingDateUtc: DateTime.UtcNow.AddDays(2),
            EstimatedDeliveryDateUtc: DateTime.UtcNow.AddDays(3),
            OriginLocationName: "Zacatecas",
            OriginAddress: "Planta Calera",
            DestinationLocationName: "Monterrey",
            DestinationAddress: "Cedis Norte",
            TotalWeightKg: 20000,
            TotalPieces: 1000,
            EstimatedKm: 450,
            IsFullTrip: true,
            ContainerNumber: null,
            ContainerType: null,
            FreightRateAmount: 30000.00m,
            Currency: "MXN",
            Notes: "Flete prueba 1"
        );

        var result = await _service.CreateOrderAsync(dto);

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value.Folio.Should().StartWith($"PED-{DateTime.UtcNow.Year}-");
        result.Value.Status.Should().Be(FreightOrderStatus.Borrador);
        result.Value.VatPercentage.Should().Be(16.0m);
        result.Value.VatAmount.Should().Be(4800.00m);
        result.Value.VatRetentionPercentage.Should().Be(4.0m);
        result.Value.VatRetentionAmount.Should().Be(1200.00m);
        result.Value.TotalAmount.Should().Be(33600.00m);
        result.Value.Charges.Should().HaveCount(1);
    }

    [Fact]
    public async Task ConfirmOrder_ShouldEnforceWeightAndLocations_AndGenerateSha256Seal()
    {
        var createDto = new CreateFreightOrderDto(
            CompanyId: 1,
            BookingReference: "BKG-TEST-002",
            CustomerId: 101,
            CustomerName: "Cliente Test",
            CustomerPurchaseOrder: null,
            CommercialAgreementCode: null,
            CommercialAgreementName: null,
            CargoType: FreightCargoType.GeneralSeca,
            ScheduledLoadingDateUtc: DateTime.UtcNow.AddDays(1),
            EstimatedDeliveryDateUtc: DateTime.UtcNow.AddDays(2),
            OriginLocationName: "San Luis Potosí",
            OriginAddress: "Zona Industrial",
            DestinationLocationName: "Laredo TX",
            DestinationAddress: "Mines Rd",
            TotalWeightKg: 15000,
            TotalPieces: 500,
            EstimatedKm: 500,
            IsFullTrip: false,
            ContainerNumber: null,
            ContainerType: null,
            FreightRateAmount: 25000.00m,
            Currency: "MXN",
            Notes: null
        );

        var created = await _service.CreateOrderAsync(createDto);
        created.IsSuccess.Should().BeTrue();

        var confirmResult = await _service.ConfirmOrderAsync(created.Value.Id, "SUPERVISOR_E1");

        confirmResult.IsSuccess.Should().BeTrue();
        confirmResult.Value.Status.Should().Be(FreightOrderStatus.ConfirmadoPendienteAsignar);
        confirmResult.Value.ConfirmationDigitalSealSha256.Should().NotBeNullOrWhiteSpace();
        confirmResult.Value.ConfirmationDigitalSealSha256.Length.Should().Be(64); 
    }

    [Fact]
    public async Task E2Policy_ShouldRequireCustomerPurchaseOrderBeforeConfirmation()
    {
        var createDto = new CreateFreightOrderDto(
            CompanyId: 2,
            BookingReference: "BKG-E2-001",
            CustomerId: 201,
            CustomerName: "General Motors",
            CustomerPurchaseOrder: "", 
            CommercialAgreementCode: "CONV-GM",
            CommercialAgreementName: "Convenio Automotriz",
            CargoType: FreightCargoType.AutomotrizPartes,
            ScheduledLoadingDateUtc: DateTime.UtcNow.AddDays(2),
            EstimatedDeliveryDateUtc: DateTime.UtcNow.AddDays(3),
            OriginLocationName: "Ramos Arizpe",
            OriginAddress: "Planta GM",
            DestinationLocationName: "Arlington TX",
            DestinationAddress: "Plant Assembly",
            TotalWeightKg: 18000,
            TotalPieces: 400,
            EstimatedKm: 650,
            IsFullTrip: true,
            ContainerNumber: null,
            ContainerType: null,
            FreightRateAmount: 50000.00m,
            Currency: "MXN",
            Notes: null
        );

        var created = await _service.CreateOrderAsync(createDto);
        created.IsSuccess.Should().BeTrue();

        var confirmResult = await _service.ConfirmOrderAsync(created.Value.Id, "SUPERVISOR_E2");

        confirmResult.IsSuccess.Should().BeFalse();
        confirmResult.Error.Should().Contain("Orden de Compra");
    }

    [Fact]
    public async Task E2Policy_ShouldRequireHazmatCodeForHazardousCargo()
    {
        var createDto = new CreateFreightOrderDto(
            CompanyId: 2,
            BookingReference: "BKG-E2-HAZMAT",
            CustomerId: 202,
            CustomerName: "BASF Mexicana",
            CustomerPurchaseOrder: "PO-BASF-01",
            CommercialAgreementCode: "CONV-HAZMAT",
            CommercialAgreementName: "Convenio Químicos",
            CargoType: FreightCargoType.PeligrosaHazMat,
            ScheduledLoadingDateUtc: DateTime.UtcNow.AddDays(1),
            EstimatedDeliveryDateUtc: DateTime.UtcNow.AddDays(2),
            OriginLocationName: "Altamira",
            OriginAddress: "Puerto Industrial",
            DestinationLocationName: "Laredo TX",
            DestinationAddress: "Terminal Químicos",
            TotalWeightKg: 20000,
            TotalPieces: 80,
            EstimatedKm: 580,
            IsFullTrip: true,
            ContainerNumber: null,
            ContainerType: null,
            FreightRateAmount: 60000.00m,
            Currency: "MXN",
            Notes: null
        );

        var created = await _service.CreateOrderAsync(createDto);
        created.IsSuccess.Should().BeTrue();

        await _service.CreateProductAsync(new AddFreightOrderProductDto(
            FreightOrderId: created.Value.Id,
            SatProductServiceCode: "12142100",
            Description: "Resina líquida",
            Quantity: 80,
            UnitOfMeasure: "TAMBO",
            SatUnitCode: "XBX",
            WeightKg: 20000,
            VolumeM3: 40,
            PackagingType: FreightOrderPackagingType.TamboBarril,
            SatPackagingCode: "1A1",
            IsHazardousMaterial: true,
            HazMatCode: "", 
            CustomsPedimentoNumber: null,
            EstimatedValueMxn: 800000,
            Notes: null
        ));

        var confirmResult = await _service.ConfirmOrderAsync(created.Value.Id, "SUPERVISOR_HAZMAT");
        confirmResult.IsSuccess.Should().BeFalse();
        confirmResult.Error.Should().Contain("código UN de material peligroso");
    }
}
