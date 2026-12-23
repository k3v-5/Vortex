using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Xunit;
using Vortex.Application.Features.CommercialAgreementsPricing.Dtos;
using Vortex.Application.Features.CommercialAgreementsPricing.Services;
using Vortex.Application.Features.CommercialAgreementsPricing.Validators;
using Vortex.Application.Tenancy;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Policies;
using Vortex.Infrastructure.Services;
using Vortex.Infrastructure.Tenancy;

namespace Vortex.Tests.Features;

public class CommercialAgreementsPricingPhase196Tests
{
    private VortexDbContext CreateInMemoryDbContext()
    {
        var options = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase(databaseName: $"Vortex_Pricing_Test_{Guid.NewGuid()}")
            .Options;

        return new VortexDbContext(options);
    }

    private ITenantPolicyProvider CreatePolicyProvider()
    {
        var mockProvider = new Mock<ITenantPolicyProvider>();
        mockProvider.Setup(p => p.GetPolicy<ICommercialAgreementsPricingPolicy>(1))
            .Returns(new DefaultCommercialAgreementsPricingPolicy());
        mockProvider.Setup(p => p.GetPolicy<ICommercialAgreementsPricingPolicy>(2))
            .Returns(new StrictProfileCommercialAgreementsPricingPolicy());

        return mockProvider.Object;
    }


    [Fact]
    public async Task CreateAgreement_ValidRequest_CreatesAgreementWithFolio()
    {
        using var dbContext = CreateInMemoryDbContext();
        var policyProvider = CreatePolicyProvider();
        var service = new CommercialAgreementsPricingService(dbContext, policyProvider, NullLogger<CommercialAgreementsPricingService>.Instance);

        var request = new CreateCommercialFreightAgreementRequest(
            CustomerId: 101,
            CustomerName: "Walmart México S.A. de C.V.",
            AgreementName: "Convenio Anual Distribución Seca 2026",
            AgreementType: "VENTA_DIRECTA",
            StartDateUtc: DateTime.UtcNow,
            EndDateUtc: DateTime.UtcNow.AddYears(1),
            Currency: "MXN",
            FuelSurchargeBasePercentage: 8.5m,
            TollsIncluded: true,
            ManueversIncluded: false,
            MinimumMonthlyBillingAmount: 250000m,
            PaymentCreditTermsDays: "30_DIAS"
        );

        var result = await service.CreateAgreementAsync(1, request);

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value.AgreementFolio.Should().StartWith($"CONV-{DateTime.UtcNow.Year}-");
        result.Value.Status.Should().Be("BORRADOR");
        result.Value.FuelSurchargeBasePercentage.Should().Be(8.5m);
    }

    [Fact]
    public void CreateAgreement_InvalidDates_FailsValidation()
    {
        var validator = new CreateCommercialFreightAgreementRequestValidator();

        var request = new CreateCommercialFreightAgreementRequest(
            CustomerId: 101,
            CustomerName: "Walmart México",
            AgreementName: "Convenio Fallido",
            AgreementType: "VENTA_DIRECTA",
            StartDateUtc: DateTime.UtcNow.AddDays(10),
            EndDateUtc: DateTime.UtcNow, 
            Currency: "MXN",
            FuelSurchargeBasePercentage: 5.0m,
            TollsIncluded: false,
            ManueversIncluded: false,
            MinimumMonthlyBillingAmount: 50000m,
            PaymentCreditTermsDays: "30_DIAS"
        );

        var validationResult = validator.Validate(request);
        validationResult.IsValid.Should().BeFalse();
        validationResult.Errors.Should().Contain(e => e.PropertyName == "StartDateUtc");
    }

    [Fact]
    public async Task AddAgreementRouteItem_CalculatesRatePerKmIfZero()
    {
        using var dbContext = CreateInMemoryDbContext();
        var policyProvider = CreatePolicyProvider();
        var service = new CommercialAgreementsPricingService(dbContext, policyProvider, NullLogger<CommercialAgreementsPricingService>.Instance);

        var agreement = await service.CreateAgreementAsync(1, new CreateCommercialFreightAgreementRequest(
            CustomerId: 102,
            CustomerName: "Femsa Logística",
            AgreementName: "Ruta Troncal Monterrey - CDMX",
            AgreementType: "DEDICADO",
            StartDateUtc: DateTime.UtcNow,
            EndDateUtc: DateTime.UtcNow.AddYears(1),
            Currency: "MXN",
            FuelSurchargeBasePercentage: 6.0m,
            TollsIncluded: true,
            ManueversIncluded: true,
            MinimumMonthlyBillingAmount: 180000m,
            PaymentCreditTermsDays: "15_DIAS"
        ));

        var routeRequest = new CreateAgreementRouteTariffItemRequest(
            CommercialFreightAgreementId: agreement.Value.Id,
            RouteCode: "MTY-MEX-01",
            OriginCity: "Monterrey",
            OriginState: "Nuevo León",
            DestinationCity: "Ciudad de México",
            DestinationState: "CDMX",
            DistanceKm: 920m,
            VehicleType: "TRACTO_SENCILLO",
            AgreedBaseRate: 36800m,
            RatePerKm: 0m, 
            EmptyKmRate: 22.0m,
            LoadingHoursFree: 4,
            UnloadingHoursFree: 4,
            DemurrageRatePerHour: 600m
        );

        var routeResult = await service.CreateAgreementRouteItemAsync(1, routeRequest);

        routeResult.IsSuccess.Should().BeTrue();
        routeResult.Value.RatePerKm.Should().Be(40.00m);
        routeResult.Value.OriginCity.Should().Be("Monterrey");
        routeResult.Value.DestinationCity.Should().Be("Ciudad de México");
    }

    [Fact]
    public async Task ProcessAgreementApproval_Approved_TransitionsStatusToAutorizado()
    {
        using var dbContext = CreateInMemoryDbContext();
        var policyProvider = CreatePolicyProvider();
        var service = new CommercialAgreementsPricingService(dbContext, policyProvider, NullLogger<CommercialAgreementsPricingService>.Instance);

        var agreement = await service.CreateAgreementAsync(1, new CreateCommercialFreightAgreementRequest(
            CustomerId: 103,
            CustomerName: "Ternium México",
            AgreementName: "Convenio Acerero 2026",
            AgreementType: "VENTA_DIRECTA",
            StartDateUtc: DateTime.UtcNow,
            EndDateUtc: DateTime.UtcNow.AddMonths(6),
            Currency: "MXN",
            FuelSurchargeBasePercentage: 10.0m,
            TollsIncluded: true,
            ManueversIncluded: false,
            MinimumMonthlyBillingAmount: 500000m,
            PaymentCreditTermsDays: "45_DIAS"
        ));

        var approvalRequest = new ProcessAgreementApprovalRequest(
            CommercialFreightAgreementId: agreement.Value.Id,
            ApprovalLevel: "NIVEL_2_FINANZAS",
            ApproverUser: "DIRECTOR_FINANZAS",
            Decision: "APROBADO",
            DecisionNotes: "Cumple con rentabilidad esperada y garantías financieras solventes."
        );

        var approvalResult = await service.ProcessAgreementApprovalAsync(1, approvalRequest);

        approvalResult.IsSuccess.Should().BeTrue();
        var updated = await service.GetAgreementByIdAsync(1, agreement.Value.Id);
        updated.Value.Status.Should().Be("AUTORIZADO");
        updated.Value.ApprovedBy.Should().Be("DIRECTOR_FINANZAS");
    }

    [Fact]
    public async Task CreateQuote_ValidRequest_CalculatesSubtotalVatAndTotal()
    {
        using var dbContext = CreateInMemoryDbContext();
        var policyProvider = CreatePolicyProvider();
        var service = new CommercialAgreementsPricingService(dbContext, policyProvider, NullLogger<CommercialAgreementsPricingService>.Instance);

        var request = new CreateFreightPricingQuoteRequest(
            CustomerId: 104,
            CustomerName: "Cervecería Cuauhtémoc Moctezuma",
            ContactName: "Ing. Roberto Garza",
            ContactEmail: "rgarza@cuauhtemoc.com",
            ContactPhone: "8181234567",
            ValidityDays: 15,
            OriginAddress: "Planta Monterrey, NL",
            DestinationAddress: "CEDIS Guadalajara, JAL",
            EstimatedDistanceKm: 780m,
            VehicleType: "TRACTO_FULL",
            CargoDescription: "Pallets Cerveza en Lata",
            CargoWeightTons: 52m,
            BaseRateAmount: 42000m,
            FuelSurchargeAmount: 4200m,
            TollsAmount: 6800m,
            ManueversAmount: 1500m,
            InsuranceFeeAmount: 850m,
            Currency: "MXN"
        );

        var result = await service.CreateQuoteAsync(1, request);

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();

        result.Value.SubtotalAmount.Should().Be(55350m);

        result.Value.VatAmount.Should().Be(8856m);

        result.Value.TotalAmount.Should().Be(64206m);
        result.Value.Status.Should().Be("BORRADOR");
    }

    [Fact]
    public async Task AcceptQuote_TransitionsStatusToAceptada()
    {
        using var dbContext = CreateInMemoryDbContext();
        var policyProvider = CreatePolicyProvider();
        var service = new CommercialAgreementsPricingService(dbContext, policyProvider, NullLogger<CommercialAgreementsPricingService>.Instance);

        var quote = await service.CreateQuoteAsync(1, new CreateFreightPricingQuoteRequest(
            CustomerId: 105,
            CustomerName: "Mabe México",
            ContactName: "Lic. Laura Cantú",
            ContactEmail: "lcantu@mabe.com",
            ContactPhone: "5551239876",
            ValidityDays: 15,
            OriginAddress: "Querétaro, QRO",
            DestinationAddress: "Nuevo Laredo, TAMPS",
            EstimatedDistanceKm: 850m,
            VehicleType: "TRACTO_SENCILLO",
            CargoDescription: "Línea Blanca",
            CargoWeightTons: 18m,
            BaseRateAmount: 34000m,
            FuelSurchargeAmount: 3400m,
            TollsAmount: 5200m,
            ManueversAmount: 0m,
            InsuranceFeeAmount: 500m,
            Currency: "MXN"
        ));

        var acceptResult = await service.AcceptQuoteAsync(1, quote.Value.Id, "CLIENTE_PORTAL");

        acceptResult.IsSuccess.Should().BeTrue();
        var updated = await service.GetQuoteByIdAsync(1, quote.Value.Id);
        updated.Value.Status.Should().Be("ACEPTADA");
        updated.Value.ApprovedBy.Should().Be("CLIENTE_PORTAL");
    }

    [Fact]
    public async Task RejectQuote_TransitionsStatusToRechazada()
    {
        using var dbContext = CreateInMemoryDbContext();
        var policyProvider = CreatePolicyProvider();
        var service = new CommercialAgreementsPricingService(dbContext, policyProvider, NullLogger<CommercialAgreementsPricingService>.Instance);

        var quote = await service.CreateQuoteAsync(1, new CreateFreightPricingQuoteRequest(
            CustomerId: 106,
            CustomerName: "Whirlpool México",
            ContactName: "Ing. Carlos Sada",
            ContactEmail: "csada@whirlpool.com",
            ContactPhone: "8189876543",
            ValidityDays: 15,
            OriginAddress: "Apodaca, NL",
            DestinationAddress: "Reynosa, TAMPS",
            EstimatedDistanceKm: 220m,
            VehicleType: "TRACTO_SENCILLO",
            CargoDescription: "Lavadoras",
            CargoWeightTons: 15m,
            BaseRateAmount: 18000m,
            FuelSurchargeAmount: 1800m,
            TollsAmount: 1200m,
            ManueversAmount: 0m,
            InsuranceFeeAmount: 300m,
            Currency: "MXN"
        ));

        var rejectResult = await service.RejectQuoteAsync(1, quote.Value.Id, "Tarifa fuera de presupuesto", "GERENCIA_LOGISTICA");

        rejectResult.IsSuccess.Should().BeTrue();
        var updated = await service.GetQuoteByIdAsync(1, quote.Value.Id);
        updated.Value.Status.Should().Be("RECHAZADA");
        updated.Value.RejectionReason.Should().Be("Tarifa fuera de presupuesto");
    }

    [Fact]
    public async Task RunSimulation_CalculatesDirectAndIndirectCostsAndTargetRate()
    {
        using var dbContext = CreateInMemoryDbContext();
        var policyProvider = CreatePolicyProvider();
        var service = new CommercialAgreementsPricingService(dbContext, policyProvider, NullLogger<CommercialAgreementsPricingService>.Instance);

        var request = new RunFreightPricingSimulationRequest(
            FreightPricingQuoteId: null,
            TotalKmRoundTrip: 1000m,
            EmptyKmPercent: 15.0m,
            DieselCostPerLiter: 24.50m,
            FuelEfficiencyKmPerLiter: 2.50m, 
            EstimatedTollsCost: 4500m,
            DriverWagesEstimated: 2500m,
            TargetProfitMarginPercentage: 20.0m
        );

        var result = await service.ProcessSimulationAsync(1, request);

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value.EstimatedFuelExpense.Should().Be(9800m);
        result.Value.MinimumViableRate.Should().BeGreaterThan(0m);
        result.Value.RecommendedCommercialRate.Should().BeGreaterThan(result.Value.MinimumViableRate);
        result.Value.ProjectedMarginAmount.Should().BeGreaterThan(0m);
    }

    [Fact]
    public async Task UpsertKmTariff_CreatesAndUpdatesTariff()
    {
        using var dbContext = CreateInMemoryDbContext();
        var policyProvider = CreatePolicyProvider();
        var service = new CommercialAgreementsPricingService(dbContext, policyProvider, NullLogger<CommercialAgreementsPricingService>.Instance);

        var request = new UpsertDynamicKmTariffRequest(
            VehicleType: "TRACTO_SENCILLO",
            MinKmRange: 501m,
            MaxKmRange: 800m,
            StandardRatePerKm: 38.50m,
            SpecializedRatePerKm: 44.00m,
            DeadheadRatePerKm: 22.00m,
            MinimumBaseFreightFee: 15000m,
            EffectiveFromUtc: DateTime.UtcNow,
            EffectiveToUtc: DateTime.UtcNow.AddYears(1)
        );

        var result = await service.UpdateKmTariffAsync(1, request);

        result.IsSuccess.Should().BeTrue();
        result.Value.StandardRatePerKm.Should().Be(38.50m);

        var updateRequest = request with { StandardRatePerKm = 39.50m };
        var updateResult = await service.UpdateKmTariffAsync(1, updateRequest);

        updateResult.IsSuccess.Should().BeTrue();
        updateResult.Value.StandardRatePerKm.Should().Be(39.50m);
    }

    [Fact]
    public async Task UpsertManueverTariff_CreatesAndUpdatesManuever()
    {
        using var dbContext = CreateInMemoryDbContext();
        var policyProvider = CreatePolicyProvider();
        var service = new CommercialAgreementsPricingService(dbContext, policyProvider, NullLogger<CommercialAgreementsPricingService>.Instance);

        var request = new UpsertManueverChargeTariffRequest(
            ManueverCode: "MAN-MONTACARGAS-01",
            ManueverName: "Descarga con Montacargas Patín Eléctrico",
            ServiceType: "DESCARGA_MONTACARGAS",
            BaseFee: 1250m,
            ExtraTonFee: 85m,
            NightShiftSurchargePercent: 20.0m,
            RequiresSupervisor: true
        );

        var result = await service.UpdateManueverTariffAsync(1, request);

        result.IsSuccess.Should().BeTrue();
        result.Value.ManueverCode.Should().Be("MAN-MONTACARGAS-01");
        result.Value.BaseFee.Should().Be(1250m);
    }
}
