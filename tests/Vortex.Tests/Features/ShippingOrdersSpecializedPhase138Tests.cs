using System;
using System.Linq;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Xunit;
using Vortex.Application.Features.ShippingOrdersSpecialized.Dtos;
using Vortex.Application.Features.ShippingOrdersSpecialized.Validators;
using Vortex.Application.Tenancy;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Policies;
using Vortex.Infrastructure.Services;

using Vortex.Infrastructure.Data.Seeders.ServiceCatalogs;

namespace Vortex.Tests.Features;

public class ShippingOrdersSpecializedPhase138Tests
{
    private VortexDbContext CreateInMemoryDbContext(string dbName)
    {
        var options = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase(databaseName: dbName)
            .Options;
        var db = new VortexDbContext(options);
        ShippingOrderSpecializedCatalogSeeder.SeedAsync(db, 1).GetAwaiter().GetResult();
        ShippingOrderSpecializedCatalogSeeder.SeedAsync(db, 2).GetAwaiter().GetResult();
        return db;
    }

    [Fact]
    public void DefaultPolicy_ShouldAllowStandardVariance_AndCheckReductionThreshold()
    {
        var policy = new DefaultShippingOrderPricingPolicy();

        policy.MaximumAllowedPriceVariancePercentage.Should().Be(5.0m);
        policy.RequiresDualApprovalForPriceReduction(100000m, 90000m).Should().BeFalse(); 
        policy.RequiresDualApprovalForPriceReduction(100000m, 70000m).Should().BeTrue();  
        policy.MaximumTankerWashCertificateValidityHours.Should().Be(72);

        var validWash = policy.IsTankerWashCertificateValid(DateTime.UtcNow.AddHours(-24), DateTime.UtcNow);
        validWash.Should().BeTrue();

        var expiredWash = policy.IsTankerWashCertificateValid(DateTime.UtcNow.AddHours(-80), DateTime.UtcNow);
        expiredWash.Should().BeFalse();
    }

    [Fact]
    public void SpecializedPolicy_ShouldEnforceZeroTolerance_And15DigitCustomsDeclaration()
    {
        var policy = new StrictProfileShippingOrderPricingPolicy();

        policy.MaximumAllowedPriceVariancePercentage.Should().Be(0.0m);
        policy.RequiresDualApprovalForPriceReduction(50000m, 42000m).Should().BeTrue(); 
        policy.MaximumTankerWashCertificateValidityHours.Should().Be(24);

        var invalidPedimento = new InternationalBondedCargoDetail
        {
            CustomsDeclarationNumber = "12345", 
            CustomsOfficeCode = "240"
        };
        var (isValid, reason) = policy.ValidateInternationalBondedCargo(invalidPedimento);
        isValid.Should().BeFalse();
        reason.Should().Contain("15 dígitos");

        var validPedimento = new InternationalBondedCargoDetail
        {
            CustomsDeclarationNumber = "262439996001234",
            CustomsOfficeCode = "240"
        };
        var (isValOk, reasonOk) = policy.ValidateInternationalBondedCargo(validPedimento);
        isValOk.Should().BeTrue();
    }

    [Fact]
    public void SpecializedPolicy_CofeprisValidation_ShouldRequireRegistrationAndBatch()
    {
        var policy = new StrictProfileShippingOrderPricingPolicy();

        var invalidCofepris = new CofeprisSanitarySectorDetail
        {
            SanitaryRegistrationNumber = "",
            BatchNumber = ""
        };
        var (isValid, _) = policy.ValidateCofeprisCargo(invalidCofepris);
        isValid.Should().BeFalse();

        var validCofepris = new CofeprisSanitarySectorDetail
        {
            SanitaryRegistrationNumber = "COFEPRIS-2026-REG-01",
            BatchNumber = "LOT-9988",
            ExpirationDate = DateTime.UtcNow.AddMonths(12),
            RequiredTemperatureMinC = 2.0m,
            RequiredTemperatureMaxC = 8.0m
        };
        var (isValOk, reasonOk) = policy.ValidateCofeprisCargo(validCofepris);
        isValOk.Should().BeTrue();
        reasonOk.Should().Contain("aprobada");
    }

    [Fact]
    public void Validators_ShouldValidateRequestsCorrectly()
    {
        var updatePricingVal = new UpdateOrderPricingValidator();
        var badPricing = new UpdateOrderPricingRequest(0, "", 1, "", "", -5m, 16m, 4m, "MXN", "", false, "USER");
        var resPricing = updatePricingVal.Validate(badPricing);
        resPricing.IsValid.Should().BeFalse();

        var goodPricing = new UpdateOrderPricingRequest(101, "PED-101", 1, "FREIGHT", "Flete", 35000m, 16m, 4m, "MXN", "Ajuste comercial", false, "USER");
        var resGoodPricing = updatePricingVal.Validate(goodPricing);
        resGoodPricing.IsValid.Should().BeTrue();

        var addProductVal = new AddSpecializedProductValidator();
        var badProduct = new AddSpecializedProductRequest(0, "", "", "", 0, "H87", -10, 0, "PALLET", false, "", "GENERAL");
        var resBadProduct = addProductVal.Validate(badProduct);
        resBadProduct.IsValid.Should().BeFalse();

        var goodProduct = new AddSpecializedProductRequest(101, "Medicamentos", "51201600", "3002.20.99", 100, "H87", 500, 450, "PALLET", false, "", "COFEPRIS");
        var resGoodProduct = addProductVal.Validate(goodProduct);
        resGoodProduct.IsValid.Should().BeTrue();
    }

    [Fact]
    public async Task Service_EnsureSeeded_ShouldPopulateInitialData()
    {
        var db = CreateInMemoryDbContext("ShippingOrderPhase138_SeedTest");
        var mockPolicyProvider = new Mock<ITenantPolicyProvider>();
        mockPolicyProvider.Setup(p => p.GetPolicy<IShippingOrderPricingPolicy>(1))
            .Returns(new DefaultShippingOrderPricingPolicy());

        var service = new ShippingOrderSpecializedService(db, mockPolicyProvider.Object, NullLogger<ShippingOrderSpecializedService>.Instance);

        var pricing = await service.GetOrderPricingItemsAsync(1, 0);
        pricing.Should().NotBeEmpty();
        pricing.Count.Should().BeGreaterThanOrEqualTo(4);

        var products = await service.GetOrderProductsAsync(1, 0);
        products.Should().NotBeEmpty();

        var stops = await service.GetOrderPickupStopsAsync(1, 0);
        stops.Should().NotBeEmpty();

        var kpi = await service.GetPricingKpiSummaryAsync(1);
        kpi.TotalPendingInvoicingAmount.Should().BeGreaterThan(0);
        kpi.TotalPendingOrdersCount.Should().BeGreaterThan(0);
        kpi.SpecializedCofeprisOrdersCount.Should().BeGreaterThan(0);
    }

    [Fact]
    public async Task Service_UpdateOrderPricing_ShouldUpdateItemAndRecordHistory()
    {
        var db = CreateInMemoryDbContext("ShippingOrderPhase138_UpdateTest");
        var mockPolicyProvider = new Mock<ITenantPolicyProvider>();
        mockPolicyProvider.Setup(p => p.GetPolicy<IShippingOrderPricingPolicy>(1))
            .Returns(new DefaultShippingOrderPricingPolicy());

        var service = new ShippingOrderSpecializedService(db, mockPolicyProvider.Object, NullLogger<ShippingOrderSpecializedService>.Instance);

        await service.GetOrderPricingItemsAsync(1, 0);

        var updateReq = new UpdateOrderPricingRequest(
            201,
            "PED-2026-0201",
            1,
            "FREIGHT",
            "Flete Especializado Grado Químico",
            45000.0m, 
            16.0m,
            4.0m,
            "MXN",
            "Incremento por maniobra adicional en planta",
            false,
            "GERENTE_TRAFICO"
        );

        var updated = await service.UpdateOrderPricingAsync(1, updateReq);
        updated.Subtotal.Should().Be(45000.0m);
        updated.PricingStatus.Should().Be("MODIFIED");

        var history = await service.GetPricingHistoryAsync(1, 201);
        history.Should().NotBeEmpty();
        history.First().NewSubtotal.Should().Be(45000.0m);
        history.First().AuthorizedBy.Should().Be("GERENTE_TRAFICO");
    }

    [Fact]
    public async Task Service_AddSpecializedProduct_AndCofeprisDetail_ShouldPersistSuccessfully()
    {
        var db = CreateInMemoryDbContext("ShippingOrderPhase138_ProductTest");
        var mockPolicyProvider = new Mock<ITenantPolicyProvider>();
        mockPolicyProvider.Setup(p => p.GetPolicy<IShippingOrderPricingPolicy>(1))
            .Returns(new DefaultShippingOrderPricingPolicy());

        var service = new ShippingOrderSpecializedService(db, mockPolicyProvider.Object, NullLogger<ShippingOrderSpecializedService>.Instance);

        var addProductReq = new AddSpecializedProductRequest(
            301,
            "Antibióticos Inyectables Cadena Fría",
            "51201600",
            "3004.20.01",
            500.0m,
            "H87",
            1200.0m,
            1050.0m,
            "PALLET",
            false,
            "",
            "COFEPRIS"
        );

        var prod = await service.AddSpecializedProductAsync(1, addProductReq);
        prod.Id.Should().BeGreaterThan(0);
        prod.ProductName.Should().Be("Antibióticos Inyectables Cadena Fría");

        var cofeprisReq = new RegisterCofeprisDetailRequest(
            301,
            prod.Id,
            "COFEPRIS-MED-2026-099",
            "LOTE-MED-4422",
            DateTime.UtcNow.AddYears(2),
            2.0m,
            8.0m,
            "Ampolletas",
            "Farmacéutica Continental SA",
            true
        );

        var cofeprisDetail = await service.RegisterCofeprisDetailAsync(1, cofeprisReq);
        cofeprisDetail.Id.Should().BeGreaterThan(0);
        cofeprisDetail.BatchNumber.Should().Be("LOTE-MED-4422");

        var orderProducts = await service.GetOrderProductsAsync(1, 301);
        orderProducts.Should().HaveCount(1);
        orderProducts[0].CofeprisDetail.Should().NotBeNull();
        orderProducts[0].CofeprisDetail!.SanitaryRegistrationNumber.Should().Be("COFEPRIS-MED-2026-099");
    }

    [Fact]
    public async Task Service_AddPickupStop_ShouldPersistStopWithSequence()
    {
        var db = CreateInMemoryDbContext("ShippingOrderPhase138_StopTest");
        var mockPolicyProvider = new Mock<ITenantPolicyProvider>();
        mockPolicyProvider.Setup(p => p.GetPolicy<IShippingOrderPricingPolicy>(1))
            .Returns(new DefaultShippingOrderPricingPolicy());

        var service = new ShippingOrderSpecializedService(db, mockPolicyProvider.Object, NullLogger<ShippingOrderSpecializedService>.Instance);

        var stopReq = new AddPickupStopRequest(
            401,
            1,
            "Bodega de Consolidación Laredo",
            "Blvd. Luis Donaldo Colosio 8800",
            "88270",
            "Nuevo Laredo",
            "Tamaulipas",
            DateTime.UtcNow.AddHours(5),
            "Ing. Mario Castañeda",
            "867-111-2233",
            "Acceso por puerta 4 con gafete de transportista"
        );

        var stop = await service.AddPickupStopAsync(1, stopReq);
        stop.Id.Should().BeGreaterThan(0);
        stop.FacilityName.Should().Be("Bodega de Consolidación Laredo");

        var stops = await service.GetOrderPickupStopsAsync(1, 401);
        stops.Should().HaveCount(1);
        stops[0].SequenceNumber.Should().Be(1);
    }
}
