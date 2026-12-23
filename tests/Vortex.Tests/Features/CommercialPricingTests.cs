using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Application.Interfaces;
using Vortex.Application.Tenancy;
using Vortex.Application.Validators;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Policies;
using Vortex.Infrastructure.Services;
using Xunit;

namespace Vortex.Tests.Features;

public class CommercialPricingTests
{
    private readonly VortexDbContext _context;
    private readonly ITenantPolicyProvider _policyProvider;
    private readonly ICommercialPricingService _service;

    public CommercialPricingTests()
    {
        var options = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase(databaseName: $"Vortex_Pricing_Test_{Guid.NewGuid()}")
            .Options;

        _context = new VortexDbContext(options);
        _policyProvider = new TestTenantPolicyProvider();

        var createQuotationValidator = new CreateCommercialPricingQuotationValidator();
        var calcRouteQuoteValidator = new CalculateRoutePricingQuoteValidator();
        var authQuotationValidator = new AuthorizeCommercialQuotationValidator();
        var convertAgreementValidator = new ConvertToCommercialAgreementValidator();
        var rejectQuotationValidator = new RejectCommercialQuotationValidator();
        var createRateConfigValidator = new CreatePricingRateConfigValidator();
        var createManeuverRateValidator = new CreateCommercialManeuverRateValidator();
        var createClauseValidator = new CreateQuotationClauseValidator();

        _service = new CommercialPricingService(
            _context,
            _policyProvider,
            createQuotationValidator,
            calcRouteQuoteValidator,
            authQuotationValidator,
            convertAgreementValidator,
            rejectQuotationValidator,
            createRateConfigValidator,
            createManeuverRateValidator,
            createClauseValidator
        );
    }

    private class TestTenantPolicyProvider : ITenantPolicyProvider
    {
        public TPolicy GetPolicy<TPolicy>(int companyId) where TPolicy : class
        {
            if (typeof(TPolicy) == typeof(ICommercialPricingPolicy))
            {
                const int specializedCompanyId = 2;
                ICommercialPricingPolicy p = companyId == specializedCompanyId
                    ? new StrictProfileCommercialPricingPolicy()
                    : new DefaultCommercialPricingPolicy();
                return (p as TPolicy)!;
            }

            throw new NotSupportedException();
        }
    }

    [Fact]
    public async Task GetSummary_ReturnsAggregatedKpis()
    {
        _context.CommercialPricingQuotations.Add(new CommercialPricingQuotation
        {
            CompanyId = 1,
            QuotationFolio = "COT-202610-00001",
            CustomerCode = "CLI-01",
            CustomerName = "Cliente Test 1",
            OriginLocationName = "Monterrey",
            DestinationLocationName = "Laredo",
            TotalFreightOffered = 25000m,
            EstimatedTotalCost = 20000m,
            QuotedMarginPercent = 20m,
            Status = PricingQuotationStatus.Approved,
            ExpirationDateUtc = DateTime.UtcNow.AddDays(15)
        });

        _context.CommercialPricingQuotations.Add(new CommercialPricingQuotation
        {
            CompanyId = 1,
            QuotationFolio = "COT-202610-00002",
            CustomerCode = "CLI-02",
            CustomerName = "Cliente Test 2",
            OriginLocationName = "Saltillo",
            DestinationLocationName = "Querétaro",
            TotalFreightOffered = 35000m,
            EstimatedTotalCost = 31000m,
            QuotedMarginPercent = 11.43m,
            Status = PricingQuotationStatus.PendingMarginApproval,
            ExpirationDateUtc = DateTime.UtcNow.AddDays(15)
        });

        await _context.SaveChangesAsync();

        var summary = await _service.GetSummaryAsync(1);

        summary.TotalQuotationsCount.Should().Be(2);
        summary.ApprovedQuotationsCount.Should().Be(1);
        summary.PendingApprovalCount.Should().Be(1);
        summary.TotalQuotedAmount.Should().Be(60000m);
    }

    [Fact]
    public async Task CalculateRouteQuote_ComputesBaseFreightAndProjectedMargin()
    {
        var dto = new CalculateRoutePricingQuoteDto(
            CompanyId: 1,
            OriginLocationName: "Monterrey, NL",
            OriginState: "Nuevo León",
            DestinationLocationName: "Nuevo Laredo, TAM",
            DestinationState: "Tamaulipas",
            DistanceKm: 220m,
            VehicleConfigurationType: PricingVehicleConfig.TractorSingleTrailer,
            CargoType: "GENERAL",
            WeightTons: 20m,
            DesiredMarginPercent: 20m,
            CurrentDieselPricePerLiter: 24.50m
        );

        var result = await _service.CalculateRouteQuoteAsync(dto);

        result.IsSuccess.Should().BeTrue();
        result.Value.TotalDistanceKm.Should().Be(220m);
        result.Value.CalculatedBaseFreight.Should().BeGreaterThan(0);
        result.Value.TotalEstimatedCost.Should().BeGreaterThan(0);
        result.Value.SuggestedFreightPrice.Should().BeGreaterThan(result.Value.TotalEstimatedCost);
        result.Value.RequiresPricingApproval.Should().BeFalse();
    }

    [Fact]
    public async Task CalculateRouteQuote_WithLowMargin_RequiresPricingApproval()
    {
        var dto = new CalculateRoutePricingQuoteDto(
            CompanyId: 1,
            OriginLocationName: "Guadalajara, JAL",
            OriginState: "Jalisco",
            DestinationLocationName: "Manzanillo, COL",
            DestinationState: "Colima",
            DistanceKm: 300m,
            VehicleConfigurationType: PricingVehicleConfig.TractorSingleTrailer,
            CargoType: "GENERAL",
            WeightTons: 15m,
            DesiredMarginPercent: 8m, 
            CurrentDieselPricePerLiter: 24.50m
        );

        var result = await _service.CalculateRouteQuoteAsync(dto);

        result.IsSuccess.Should().BeTrue();
        result.Value.RequiresPricingApproval.Should().BeTrue();
    }

    [Fact]
    public async Task CalculateRouteQuote_WithHazmatCargo_AppliesSurcharge()
    {
        var dtoNormal = new CalculateRoutePricingQuoteDto(
            CompanyId: 2,
            OriginLocationName: "Cadereyta, NL",
            OriginState: "Nuevo León",
            DestinationLocationName: "Altamira, TAM",
            DestinationState: "Tamaulipas",
            DistanceKm: 500m,
            VehicleConfigurationType: PricingVehicleConfig.TractorSingleTrailer,
            CargoType: "GENERAL",
            WeightTons: 20m,
            DesiredMarginPercent: 25m,
            CurrentDieselPricePerLiter: 24.50m
        );

        var dtoHazmat = dtoNormal with { CargoType = "HAZMAT_CLASE_3" };

        var resNormal = await _service.CalculateRouteQuoteAsync(dtoNormal);
        var resHazmat = await _service.CalculateRouteQuoteAsync(dtoHazmat);

        resNormal.IsSuccess.Should().BeTrue();
        resHazmat.IsSuccess.Should().BeTrue();
        resHazmat.Value.CalculatedBaseFreight.Should().BeGreaterThan(resNormal.Value.CalculatedBaseFreight);
    }

    [Fact]
    public async Task CreateQuotation_WhenValid_CalculatesMarginAndSha256()
    {
        var dto = new CreateCommercialPricingQuotationDto(
            CompanyId: 1,
            CustomerCode: "CLI-BIMBO-01",
            CustomerName: "Grupo Bimbo S.A.B. de C.V.",
            CustomerContactEmail: "contacto@bimbo.com",
            CustomerContactPhone: "5555555555",
            OriginLocationName: "Toluca, MEX",
            OriginState: "Estado de México",
            DestinationLocationName: "Puebla, PUE",
            DestinationState: "Puebla",
            DistanceKm: 180m,
            VehicleConfigurationType: PricingVehicleConfig.TractorSingleTrailer,
            CargoType: "ALIMENTOS",
            WeightTons: 14m,
            BaseFreightPrice: 12000m,
            FuelSurchargeAmount: 800m,
            TollEstimateAmount: 1100m,
            ManeuversAmount: 500m,
            AdditionalServicesAmount: 0m,
            EstimatedTotalCost: 11000m,
            TargetMarginPercent: 18m,
            Currency: "MXN",
            ExchangeRate: 1.0m,
            ValidityDays: 30,
            TermsAndConditionsNotes: "Entrega nocturna garantizada",
            SalesRepresentativeUser: "VENDEDOR_CENTRO"
        );

        var result = await _service.CreateQuotationAsync(dto);

        result.IsSuccess.Should().BeTrue();
        result.Value.QuotationFolio.Should().StartWith("COT-");
        result.Value.TotalFreightOffered.Should().Be(14400m);
        result.Value.QuotedMarginPercent.Should().BeApproximately(23.61m, 0.1m);
        result.Value.DigitalSecurityHashSha256.Should().NotBeNullOrWhiteSpace();
        result.Value.Status.Should().Be(PricingQuotationStatus.Calculated);
    }

    [Fact]
    public async Task CreateQuotation_WhenMarginBelowThreshold_SetsStatusToPendingMarginApproval()
    {
        var dto = new CreateCommercialPricingQuotationDto(
            CompanyId: 2, 
            CustomerCode: "CLI-EXP-02",
            CustomerName: "Empresa Exportadora S.A.",
            CustomerContactEmail: "exp@empresa.com",
            CustomerContactPhone: "8181818181",
            OriginLocationName: "Monterrey, NL",
            OriginState: "Nuevo León",
            DestinationLocationName: "Reynosa, TAM",
            DestinationState: "Tamaulipas",
            DistanceKm: 230m,
            VehicleConfigurationType: PricingVehicleConfig.TractorSingleTrailer,
            CargoType: "GENERAL",
            WeightTons: 18m,
            BaseFreightPrice: 15000m,
            FuelSurchargeAmount: 0m,
            TollEstimateAmount: 0m,
            ManeuversAmount: 0m,
            AdditionalServicesAmount: 0m,
            EstimatedTotalCost: 13500m, 
            TargetMarginPercent: 22m,
            Currency: "MXN",
            ExchangeRate: 1.0m,
            ValidityDays: 15,
            TermsAndConditionsNotes: "Tarifa preferencial solicitada",
            SalesRepresentativeUser: "VENDEDOR_NORTE"
        );

        var result = await _service.CreateQuotationAsync(dto);

        result.IsSuccess.Should().BeTrue();
        result.Value.QuotedMarginPercent.Should().Be(10m);
        result.Value.Status.Should().Be(PricingQuotationStatus.PendingMarginApproval);
    }

    [Fact]
    public async Task AuthorizeQuotation_WhenPending_SetsStatusToApproved()
    {
        var quotation = new CommercialPricingQuotation
        {
            CompanyId = 1,
            QuotationFolio = "COT-202610-TEST01",
            CustomerCode = "CLI-TEST",
            CustomerName = "Cliente Prueba",
            OriginLocationName = "CDMX",
            DestinationLocationName = "Querétaro",
            TotalFreightOffered = 18000m,
            EstimatedTotalCost = 15000m,
            QuotedMarginPercent = 16.67m,
            Status = PricingQuotationStatus.PendingMarginApproval,
            ExpirationDateUtc = DateTime.UtcNow.AddDays(20)
        };
        _context.CommercialPricingQuotations.Add(quotation);
        await _context.SaveChangesAsync();

        var authDto = new AuthorizeCommercialQuotationDto(quotation.Id, "DIRECTOR_PRICING", false, "Margen aceptable");
        var result = await _service.AuthorizeQuotationAsync(authDto);

        result.IsSuccess.Should().BeTrue();
        result.Value.Status.Should().Be(PricingQuotationStatus.Approved);
        result.Value.AuthorizedByUser.Should().Be("DIRECTOR_PRICING");
    }

    [Fact]
    public async Task RejectQuotation_WhenPending_SetsStatusToRejected()
    {
        var quotation = new CommercialPricingQuotation
        {
            CompanyId = 1,
            QuotationFolio = "COT-202610-TEST02",
            CustomerCode = "CLI-TEST2",
            CustomerName = "Cliente Prueba 2",
            OriginLocationName = "CDMX",
            DestinationLocationName = "Toluca",
            TotalFreightOffered = 8000m,
            EstimatedTotalCost = 7500m,
            QuotedMarginPercent = 6.25m,
            Status = PricingQuotationStatus.PendingMarginApproval,
            ExpirationDateUtc = DateTime.UtcNow.AddDays(10)
        };
        _context.CommercialPricingQuotations.Add(quotation);
        await _context.SaveChangesAsync();

        var rejDto = new RejectCommercialQuotationDto(quotation.Id, "DIRECTOR_FINANZAS", "Margen insuficiente para cubrir costos indirectos");
        var result = await _service.RejectQuotationAsync(rejDto);

        result.IsSuccess.Should().BeTrue();
        result.Value.Status.Should().Be(PricingQuotationStatus.RejectedByCustomer);
        result.Value.RejectionReason.Should().Contain("Margen insuficiente");
    }

    [Fact]
    public async Task ConvertToAgreement_WhenApprovedAndValid_SetsStatusToConvertedWithAgreementCode()
    {
        var quotation = new CommercialPricingQuotation
        {
            CompanyId = 1,
            QuotationFolio = "COT-202610-TEST03",
            CustomerCode = "CLI-CONV",
            CustomerName = "Cliente Convenio",
            OriginLocationName = "Veracruz",
            DestinationLocationName = "Puebla",
            TotalFreightOffered = 22000m,
            EstimatedTotalCost = 17500m,
            QuotedMarginPercent = 20.45m,
            Status = PricingQuotationStatus.Approved,
            ExpirationDateUtc = DateTime.UtcNow.AddDays(15)
        };
        _context.CommercialPricingQuotations.Add(quotation);
        await _context.SaveChangesAsync();

        var convDto = new ConvertToCommercialAgreementDto(quotation.Id, "GERENTE_CONTRATOS");
        var result = await _service.ConvertToAgreementAsync(convDto);

        result.IsSuccess.Should().BeTrue();
        result.Value.Status.Should().Be(PricingQuotationStatus.ConvertedToAgreement);
        result.Value.ConvertedToAgreementCode.Should().StartWith("CONV-");
    }

    [Fact]
    public async Task ConvertToAgreement_WhenExpired_FailsWithPolicyError()
    {
        var quotation = new CommercialPricingQuotation
        {
            CompanyId = 2,
            QuotationFolio = "COT-202610-TEST04",
            CustomerCode = "CLI-EXP",
            CustomerName = "Cliente Vencido",
            OriginLocationName = "Tijuana",
            DestinationLocationName = "Mexicali",
            TotalFreightOffered = 15000m,
            EstimatedTotalCost = 11000m,
            QuotedMarginPercent = 26.67m,
            Status = PricingQuotationStatus.Approved,
            ExpirationDateUtc = DateTime.UtcNow.AddDays(-2) 
        };
        _context.CommercialPricingQuotations.Add(quotation);
        await _context.SaveChangesAsync();

        var convDto = new ConvertToCommercialAgreementDto(quotation.Id, "GERENTE_CONTRATOS");
        var result = await _service.ConvertToAgreementAsync(convDto);

        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Contain("vencida");
    }
}
