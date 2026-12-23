using System;
using System.Linq;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Xunit;
using Vortex.Application.Features.CommercialPricing.DTOs;
using Vortex.Application.Features.CommercialPricing.Validators;
using Vortex.Application.Tenancy;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Policies;
using Vortex.Infrastructure.Services;

namespace Vortex.Tests.Features;

public class CommercialPricingPhase152Tests
{
    private VortexDbContext CreateInMemoryDbContext()
    {
        var options = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        var tenantContextMock = new Mock<ITenantContext>();
        tenantContextMock.Setup(t => t.CurrentCompanyId).Returns(1);

        return new VortexDbContext(options, tenantContextMock.Object);
    }

    [Fact]
    public void ValidateRateMargin_StandardPolicy_RejectsLowMargin()
    {

        var policy = new DefaultPricingMatrixAndCustomerAgreementPolicy();

        var (isValid, errorMessage) = policy.ValidateRateMargin(20m, 19m, 15m);

        isValid.Should().BeFalse();
        errorMessage.Should().Contain("inferior al mínimo institucional");
    }

    [Fact]
    public void ValidateRateMargin_SpecializedPolicy_RejectsPriceBelowThreshold()
    {

        var policy = new StrictProfilePricingMatrixAndCustomerAgreementPolicy();

        var (isValid, errorMessage) = policy.ValidateRateMargin(30m, 20m, 25m);

        isValid.Should().BeFalse();
        errorMessage.Should().Contain("la tarifa base no puede ser inferior a $32.00 MXN/km");
    }

    [Fact]
    public void CalculateQuote_AppliesMinimumKmThreshold_WhenDistanceIsLower()
    {

        var policy = new DefaultPricingMatrixAndCustomerAgreementPolicy(); 

        var total = policy.CalculateQuoteTotal(20m, 25m, 0m, 0m, 0m, 0m);

        total.Should().Be(1450.00m);
    }

    [Fact]
    public void CalculateQuote_IncludesFuelSurchargeAndVat()
    {

        var policy = new DefaultPricingMatrixAndCustomerAgreementPolicy();

        var total = policy.CalculateQuoteTotal(100m, 30m, 500m, 500m, 10m, 0m);

        total.Should().Be(5104.00m);
    }

    [Fact]
    public void EvaluateDiscountAuthorization_RequiresDualApproval_WhenExceedsLimit()
    {

        var policy = new DefaultPricingMatrixAndCustomerAgreementPolicy();

        var (requiresDual, justification) = policy.EvaluateDiscountAuthorization(8m, 5m);

        requiresDual.Should().BeTrue();
        justification.Should().Contain("excede el límite asignado al ejecutivo");
    }

    [Fact]
    public async Task CreateOrUpdateParameterAsync_ValidatesInputAndPersists()
    {

        using var dbContext = CreateInMemoryDbContext();
        var tenantMock = new Mock<ITenantContext>();
        tenantMock.Setup(t => t.CurrentCompanyId).Returns(1);

        var policyProviderMock = new Mock<ITenantPolicyProvider>();
        policyProviderMock.Setup(p => p.GetPolicy<IPricingMatrixAndCustomerAgreementPolicy>(1))
            .Returns(new DefaultPricingMatrixAndCustomerAgreementPolicy());

        var service = new PricingMatrixAndCustomerAgreementService(
            dbContext,
            tenantMock.Object,
            policyProviderMock.Object,
            new CreateOrUpdateCommercialPricingParameterValidator(),
            new CreateOrUpdateCommercialPricingRateMatrixValidator(),
            new CreateOrUpdateCommercialCustomerAgreementValidator(),
            new AddVehicleCategoryRateValidator(),
            new RegisterCommercialCustomerIncidentValidator(),
            new ConfigureCommercialPricingAuthorizationValidator(),
            new QuoteCalculationRequestValidator(),
            NullLogger<PricingMatrixAndCustomerAgreementService>.Instance
        );

        var payload = new CreateOrUpdateCommercialPricingParameterPayload(
            null,
            "COST-MANIOBRA-ESTANDAR",
            "Costo Base de Maniobra de Carga",
            "Parámetro estándar de carga de tarimas",
            "VIAJE",
            true,
            750.00m,
            600.00m,
            1.0m,
            1.0m,
            true,
            "SUM(CARGA+DESCARGA)",
            1350.00m,
            DateTime.UtcNow
        );

        var result = await service.CreateOrUpdateParameterAsync(payload, "TEST_USER");

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value!.Code.Should().Be("COST-MANIOBRA-ESTANDAR");

        var inDb = await dbContext.CommercialPricingParameters.FirstOrDefaultAsync(p => p.Code == "COST-MANIOBRA-ESTANDAR");
        inDb.Should().NotBeNull();
        inDb!.CurrentValue.Should().Be(1350.00m);
    }

    [Fact]
    public async Task CreateOrUpdateRateMatrixAsync_PersistsValidRateMatrix()
    {

        using var dbContext = CreateInMemoryDbContext();
        var tenantMock = new Mock<ITenantContext>();
        tenantMock.Setup(t => t.CurrentCompanyId).Returns(1);

        var policyProviderMock = new Mock<ITenantPolicyProvider>();
        policyProviderMock.Setup(p => p.GetPolicy<IPricingMatrixAndCustomerAgreementPolicy>(1))
            .Returns(new DefaultPricingMatrixAndCustomerAgreementPolicy());

        var service = new PricingMatrixAndCustomerAgreementService(
            dbContext,
            tenantMock.Object,
            policyProviderMock.Object,
            new CreateOrUpdateCommercialPricingParameterValidator(),
            new CreateOrUpdateCommercialPricingRateMatrixValidator(),
            new CreateOrUpdateCommercialCustomerAgreementValidator(),
            new AddVehicleCategoryRateValidator(),
            new RegisterCommercialCustomerIncidentValidator(),
            new ConfigureCommercialPricingAuthorizationValidator(),
            new QuoteCalculationRequestValidator(),
            NullLogger<PricingMatrixAndCustomerAgreementService>.Instance
        );

        var payload = new CreateOrUpdateCommercialPricingRateMatrixPayload(
            null,
            "FORANEO",
            "REFRIGERADA",
            "SENCILLO",
            36.50m,
            8.50m,
            1500.00m,
            24.0m,
            80.0m,
            "MXN"
        );

        var result = await service.CreateOrUpdateRateMatrixAsync(payload, "TEST_USER");

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value!.PricePerKm.Should().Be(36.50m);
    }

    [Fact]
    public async Task CreateOrUpdateAgreementAsync_PersistsCustomerAgreement()
    {

        using var dbContext = CreateInMemoryDbContext();
        var tenantMock = new Mock<ITenantContext>();
        tenantMock.Setup(t => t.CurrentCompanyId).Returns(1);

        var policyProviderMock = new Mock<ITenantPolicyProvider>();
        policyProviderMock.Setup(p => p.GetPolicy<IPricingMatrixAndCustomerAgreementPolicy>(1))
            .Returns(new DefaultPricingMatrixAndCustomerAgreementPolicy());

        var service = new PricingMatrixAndCustomerAgreementService(
            dbContext,
            tenantMock.Object,
            policyProviderMock.Object,
            new CreateOrUpdateCommercialPricingParameterValidator(),
            new CreateOrUpdateCommercialPricingRateMatrixValidator(),
            new CreateOrUpdateCommercialCustomerAgreementValidator(),
            new AddVehicleCategoryRateValidator(),
            new RegisterCommercialCustomerIncidentValidator(),
            new ConfigureCommercialPricingAuthorizationValidator(),
            new QuoteCalculationRequestValidator(),
            NullLogger<PricingMatrixAndCustomerAgreementService>.Instance
        );

        var payload = new CreateOrUpdateCommercialCustomerAgreementPayload(
            null,
            "CONV-2026-001",
            105,
            "DISTRIBUIDORA NACIONAL DE ALIMENTOS SA DE CV",
            "DEDICADO",
            DateTime.UtcNow,
            DateTime.UtcNow.AddMonths(12),
            30,
            45000.00m,
            8.5m,
            3.0m,
            "ACTIVO",
            "GERENTE_COMERCIAL",
            "Convenio anual de fletes refrigerados con tarifa fija."
        );

        var result = await service.CreateOrUpdateAgreementAsync(payload, "TEST_USER");

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value!.Folio.Should().Be("CONV-2026-001");
        result.Value.PaymentCreditDays.Should().Be(30);
    }

    [Fact]
    public async Task AddVehicleCategoryRateAsync_AttachesRateToAgreement()
    {

        using var dbContext = CreateInMemoryDbContext();
        var tenantMock = new Mock<ITenantContext>();
        tenantMock.Setup(t => t.CurrentCompanyId).Returns(1);

        var policyProviderMock = new Mock<ITenantPolicyProvider>();
        policyProviderMock.Setup(p => p.GetPolicy<IPricingMatrixAndCustomerAgreementPolicy>(1))
            .Returns(new DefaultPricingMatrixAndCustomerAgreementPolicy());

        var service = new PricingMatrixAndCustomerAgreementService(
            dbContext,
            tenantMock.Object,
            policyProviderMock.Object,
            new CreateOrUpdateCommercialPricingParameterValidator(),
            new CreateOrUpdateCommercialPricingRateMatrixValidator(),
            new CreateOrUpdateCommercialCustomerAgreementValidator(),
            new AddVehicleCategoryRateValidator(),
            new RegisterCommercialCustomerIncidentValidator(),
            new ConfigureCommercialPricingAuthorizationValidator(),
            new QuoteCalculationRequestValidator(),
            NullLogger<PricingMatrixAndCustomerAgreementService>.Instance
        );

        var agreement = new CommercialCustomerAgreement
        {
            CompanyId = 1,
            Folio = "CONV-2026-002",
            CustomerId = 201,
            CustomerName = "LOGISTICA TRANSFRONTERIZA SA",
            EffectiveFrom = DateTime.UtcNow,
            EffectiveTo = DateTime.UtcNow.AddMonths(6),
            Status = "ACTIVO"
        };
        await dbContext.CommercialCustomerAgreements.AddAsync(agreement);
        await dbContext.SaveChangesAsync();

        var payload = new AddVehicleCategoryRatePayload(
            agreement.Id,
            "TRACTOCAMION_FULL",
            2020,
            2026,
            4.50m,
            2.30m,
            15.0m,
            true
        );

        var result = await service.CreateVehicleCategoryRateAsync(payload, "TEST_USER");

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value!.VehicleCategory.Should().Be("TRACTOCAMION_FULL");
        result.Value.SurchargePerKm.Should().Be(4.50m);
    }

    [Fact]
    public async Task RegisterAndResolveIncidentAsync_UpdatesStatusAndAgreedAmount()
    {

        using var dbContext = CreateInMemoryDbContext();
        var tenantMock = new Mock<ITenantContext>();
        tenantMock.Setup(t => t.CurrentCompanyId).Returns(1);

        var policyProviderMock = new Mock<ITenantPolicyProvider>();
        policyProviderMock.Setup(p => p.GetPolicy<IPricingMatrixAndCustomerAgreementPolicy>(1))
            .Returns(new DefaultPricingMatrixAndCustomerAgreementPolicy());

        var service = new PricingMatrixAndCustomerAgreementService(
            dbContext,
            tenantMock.Object,
            policyProviderMock.Object,
            new CreateOrUpdateCommercialPricingParameterValidator(),
            new CreateOrUpdateCommercialPricingRateMatrixValidator(),
            new CreateOrUpdateCommercialCustomerAgreementValidator(),
            new AddVehicleCategoryRateValidator(),
            new RegisterCommercialCustomerIncidentValidator(),
            new ConfigureCommercialPricingAuthorizationValidator(),
            new QuoteCalculationRequestValidator(),
            NullLogger<PricingMatrixAndCustomerAgreementService>.Instance
        );

        var registerPayload = new RegisterCommercialCustomerIncidentPayload(
            "INC-2026-0099",
            105,
            "DISTRIBUIDORA NACIONAL",
            "VIAJE-7890",
            "DEMORA",
            "ALTA",
            12500.00m,
            "Demora de 6 horas en descarga en andén 4 debido a bloqueo."
        );

        var createResult = await service.CreateIncidentAsync(registerPayload, "OPERADOR_VIAJE");
        createResult.IsSuccess.Should().BeTrue();
        var incidentId = createResult.Value!.Id;

        var resolvePayload = new ResolveCommercialCustomerIncidentPayload(
            incidentId,
            8000.00m,
            "Se acuerda indemnización parcial de $8,000 MXN en nota de crédito.",
            "PROCEDENTE"
        );

        var resolveResult = await service.ResolveIncidentAsync(resolvePayload, "GERENTE_ATENCION_CLIENTES");

        resolveResult.IsSuccess.Should().BeTrue();
        resolveResult.Value!.Status.Should().Be("PROCEDENTE");
        resolveResult.Value.IndemnificationAgreedAmount.Should().Be(8000.00m);
    }
}
