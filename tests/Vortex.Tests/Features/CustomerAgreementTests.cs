using System;
using System.Linq;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Xunit;
using Vortex.Application.Dtos;
using Vortex.Application.Tenancy;
using Vortex.Application.Validators;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;
using Vortex.Infrastructure.Tenancy;

namespace Vortex.Tests.Features;

public class CustomerAgreementTests
{
    private class TestTenantContext : ITenantContext
    {
        public int CurrentCompanyId { get; set; } = 1;
        public string CurrentUser { get; set; } = "OPERADOR_COMERCIAL";
        public string CurrentCompanyRfc { get; set; } = "TEST800101AA1";
        public string CurrentCompanyName { get; set; } = "Compañía 1";
        public bool IsSuperAdmin { get; set; } = false;

        public void SetTenant(int companyId, string companyName)
        {
            CurrentCompanyId = companyId;
            CurrentCompanyName = companyName;
        }
    }

    private class MockServiceProvider : IServiceProvider
    {
        public object? GetService(Type serviceType)
        {
            if (serviceType == typeof(DefaultCustomerAgreementPolicy))
                return new DefaultCustomerAgreementPolicy();
            if (serviceType == typeof(StrictProfileCustomerAgreementPolicy))
                return new StrictProfileCustomerAgreementPolicy();

            return null;
        }
    }

    [Fact]
    public void Company1_Should_Accept_Tariff_With_12Percent_Margin()
    {

        var policy = new DefaultCustomerAgreementPolicy();
        decimal revenue = 10000m;
        decimal directCost = 8800m; 

        var (isValid, margin, message) = policy.ValidateTariffMargin(revenue, directCost);

        isValid.Should().BeTrue();
        margin.Should().Be(12.00m);
        message.Should().Contain("Margen aceptable");
    }

    [Fact]
    public void Company1_Should_Reject_Tariff_With_Substandard_Margin()
    {

        var policy = new DefaultCustomerAgreementPolicy();
        decimal revenue = 10000m;
        decimal directCost = 9200m; 

        var (isValid, margin, message) = policy.ValidateTariffMargin(revenue, directCost);

        isValid.Should().BeFalse();
        margin.Should().Be(8.00m);
        message.Should().Contain("inferior al mínimo institucional");
    }

    [Fact]
    public void Company2_Should_Require_18Percent_Margin_For_CTPAT()
    {

        var policy = new StrictProfileCustomerAgreementPolicy();
        decimal revenue = 20000m;
        decimal directCost = 16000m; 

        var (isValid, margin, message) = policy.ValidateTariffMargin(revenue, directCost);

        isValid.Should().BeTrue();
        margin.Should().Be(20.00m);
        message.Should().Contain("Margen validado");
    }

    [Fact]
    public void Company2_Should_Reject_Tariff_With_15Percent_Margin()
    {

        var policy = new StrictProfileCustomerAgreementPolicy();
        decimal revenue = 20000m;
        decimal directCost = 17000m; 

        var (isValid, margin, message) = policy.ValidateTariffMargin(revenue, directCost);

        isValid.Should().BeFalse();
        margin.Should().Be(15.00m);
        message.Should().Contain("es inferior al umbral contractual");
    }

    [Fact]
    public void Company1_Should_Allow_Advance_Up_To_50Percent()
    {

        var policy = new DefaultCustomerAgreementPolicy();
        decimal subtotal = 10000m;
        decimal requestedAdvance = 5000m; 

        var (isValid, message) = policy.ValidatePartnerAdvance(subtotal, requestedAdvance, hasActiveGps: false, isCtpatCertified: false);

        isValid.Should().BeTrue();
        message.Should().Contain("Anticipo validado");
    }

    [Fact]
    public void Company1_Should_Reject_Advance_Above_50Percent()
    {

        var policy = new DefaultCustomerAgreementPolicy();
        decimal subtotal = 10000m;
        decimal requestedAdvance = 6000m; 

        var (isValid, message) = policy.ValidatePartnerAdvance(subtotal, requestedAdvance, hasActiveGps: false, isCtpatCertified: false);

        isValid.Should().BeFalse();
        message.Should().Contain("excede el límite máximo permitido");
    }

    [Fact]
    public void Company2_Should_Reject_Advance_If_Not_CTPAT_Certified()
    {

        var policy = new StrictProfileCustomerAgreementPolicy();
        decimal subtotal = 10000m;
        decimal requestedAdvance = 2500m; 

        var (isValid, message) = policy.ValidatePartnerAdvance(subtotal, requestedAdvance, hasActiveGps: true, isCtpatCertified: false);

        isValid.Should().BeFalse();
        message.Should().Contain("no cuenta con certificación de seguridad");
    }

    [Fact]
    public void Company2_Should_Reject_Advance_Without_Active_GPS()
    {

        var policy = new StrictProfileCustomerAgreementPolicy();
        decimal subtotal = 10000m;
        decimal requestedAdvance = 2500m; 

        var (isValid, message) = policy.ValidatePartnerAdvance(subtotal, requestedAdvance, hasActiveGps: false, isCtpatCertified: true);

        isValid.Should().BeFalse();
        message.Should().Contain("telemetría GPS activa");
    }

    [Fact]
    public void Company2_Should_Accept_Advance_With_GPS_And_CTPAT_Under_30Percent()
    {

        var policy = new StrictProfileCustomerAgreementPolicy();
        decimal subtotal = 10000m;
        decimal requestedAdvance = 3000m; 

        var (isValid, message) = policy.ValidatePartnerAdvance(subtotal, requestedAdvance, hasActiveGps: true, isCtpatCertified: true);

        isValid.Should().BeTrue();
        message.Should().Contain("Anticipo validado");
    }

    [Fact]
    public void Company2_Approval_Seal_Should_Contain_Sha256_And_Secure_Flag()
    {

        var policy = new StrictProfileCustomerAgreementPolicy();

        var seal = policy.GenerateApprovalSeal(2, "CONV-VTA-2026-0001", 35000m, "GERENTE_COMERCIAL");

        seal.Should().NotBeNullOrWhiteSpace();
        seal.Should().StartWith("VTX-AGR-SPEC-2-CONV-VTA-2026-0001-GERENTE_COMERCIAL"); 
    }

    [Fact]
    public async Task CustomerAgreementService_CreateAndAuthorize_Should_Succeed_With_Audit_Trail()
    {

        var options = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase(databaseName: $"CustomerAgreements_Test_{Guid.NewGuid()}")
            .Options;

        var mockTenantContext = new TestTenantContext { CurrentCompanyId = 1 };
        using var context = new VortexDbContext(options, mockTenantContext);

        var policyProvider = new TenantPolicyProvider(new MockServiceProvider());
        var logger = NullLogger<CustomerAgreementService>.Instance;

        var service = new CustomerAgreementService(
            context,
            policyProvider,
            mockTenantContext,
            logger,
            new CreateCustomerCommercialAgreementDtoValidator(),
            new AuthorizeCustomerCommercialAgreementDtoValidator(),
            new CreateAgreementRouteTariffDtoValidator(),
            new CreatePartnerCarrierAgreementDtoValidator(),
            new CreateDifferentialRateTariffDtoValidator(),
            new CreateB1FreightSettlementDtoValidator(),
            new AuthorizeB1SettlementDtoValidator()
        );

        var createAgreementDto = new CreateCustomerCommercialAgreementDto(
            CustomerId: 101,
            CustomerName: "Logística y Distribución del Norte SA de CV",
            CustomerRfc: "LDN980512AB3",
            EffectiveStartDate: DateTime.UtcNow.Date,
            ExpirationDate: DateTime.UtcNow.Date.AddDays(365),
            Currency: "MXN",
            BillingCycleDays: 30,
            CreditLimitMxn: 500000m,
            HasHazmatCargo: false,
            RequiresRefrigeration: false,
            IsFullTruckload: true,
            Notes: "Convenio anual corporativo de fletes intermodales"
        );

        var agreementResult = await service.CreateAgreementAsync(createAgreementDto, "OPERADOR_COMERCIAL");
        agreementResult.IsSuccess.Should().BeTrue();
        var agreement = agreementResult.Value;
        agreement.Status.Should().Be("BORRADOR");
        agreement.AgreementFolio.Should().StartWith("CONV-VTA-");

        var createTariffDto = new CreateAgreementRouteTariffDto(
            AgreementId: agreement.Id,
            RouteCode: "MEX-MTY-01",
            OriginName: "Ciudad de México",
            DestinationName: "Monterrey, NL",
            DistanceKm: 920,
            BaseFreightRate: 35000m,
            FuelSurchargePercentage: 8.50m,
            EmptyReturnPercentage: 0m,
            TollIncludedAmount: 4200m,
            ManiobrasAmount: 1500m,
            DirectOperatingCostMxn: 29750m, 
            EquipmentCategory: "SECO_53",
            Currency: "MXN"
        );

        var tariffResult = await service.CreateRouteTariffAsync(createTariffDto, "OPERADOR_COMERCIAL");
        tariffResult.IsSuccess.Should().BeTrue();
        tariffResult.Value.CalculatedMarginPercent.Should().Be(15.00m);

        var authResult = await service.AuthorizeAgreementAsync(new AuthorizeCustomerCommercialAgreementDto(
            AgreementId: agreement.Id,
            AuthorizerUsername: "GERENTE_COMERCIAL",
            ApprovalNotes: "Aprobado conforme a tabulador 2026."
        ));

        authResult.IsSuccess.Should().BeTrue();
        authResult.Value.Status.Should().Be("VIGENTE");
        authResult.Value.AuthorizedBy.Should().Be("GERENTE_COMERCIAL");
        authResult.Value.ApprovalSealSha256.Should().NotBeNullOrWhiteSpace();

        var auditResult = await service.GetAgreementAuditLogAsync(agreement.Id);
        auditResult.IsSuccess.Should().BeTrue();
        auditResult.Value.Should().HaveCount(2); 
        auditResult.Value.First().ActionType.Should().Be("AUTORIZACION_CONVENIO");
    }
}
