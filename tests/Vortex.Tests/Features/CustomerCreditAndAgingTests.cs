using Vortex.Application.Features.Credit.DTOs;
using Vortex.Application.Features.Credit.Validators;
using Vortex.Application.Tenancy;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Policies;
using Vortex.Infrastructure.Services;
using Vortex.Infrastructure.Tenancy;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Moq;
using Xunit;

namespace Vortex.Tests.Features;

public class CustomerCreditAndAgingTests
{
    private readonly VortexDbContext _dbContext;
    private readonly Mock<ITenantContext> _tenantContextMock;
    private readonly ITenantPolicyProvider _policyProvider;
    private readonly CustomerCreditService _service;

    public CustomerCreditAndAgingTests()
    {
        var options = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase(databaseName: $"VortexCreditDb_{Guid.NewGuid()}")
            .Options;

        _tenantContextMock = new Mock<ITenantContext>();
        _tenantContextMock.Setup(t => t.CurrentCompanyId).Returns(1);
        _tenantContextMock.Setup(t => t.CurrentUser).Returns("cxc@vortextransportes.mx");

        _dbContext = new VortexDbContext(options, _tenantContextMock.Object);

        var serviceCollection = new ServiceCollection();
        serviceCollection.AddTransient<DefaultCustomerCreditPolicy>();
        serviceCollection.AddTransient<StrictProfileCustomerCreditPolicy>();
        var serviceProvider = serviceCollection.BuildServiceProvider();

        _policyProvider = new TenantPolicyProvider(serviceProvider);
        _service = new CustomerCreditService(_dbContext, _policyProvider);
    }

    [Fact]
    public void DefaultPolicy_WhenCreditSufficientAndNoOverdue_ApprovesCredit()
    {

        var policy = new DefaultCustomerCreditPolicy();
        var customer = new Customer(1, 1, "CLI-001", "Aceros Monterrey S.A. de C.V.", "Aceros MTY", "cxp@aceros.com", "8180001122")
        {
            CreditProfile = new CustomerCreditProfile(1, 1, 500000m, 30, 100000m)
        };

        var invoices = new List<Invoice>(); 

        var result = policy.ValidateCreditAvailability(customer, 150000m, invoices);

        result.IsApproved.Should().BeTrue();
        result.Decision.Should().Be("APROBADO");
        result.AvailableCredit.Should().Be(400000m);
    }

    [Fact]
    public void DefaultPolicy_WhenExceedsCreditLimit_RejectsWithLimitDecision()
    {

        var policy = new DefaultCustomerCreditPolicy();
        var customer = new Customer(1, 1, "CLI-001", "Aceros Monterrey S.A. de C.V.", "Aceros MTY", "cxp@aceros.com", "8180001122")
        {
            CreditProfile = new CustomerCreditProfile(1, 1, 500000m, 30, 450000m)
        };

        var invoices = new List<Invoice>();

        var result = policy.ValidateCreditAvailability(customer, 100000m, invoices);

        result.IsApproved.Should().BeFalse();
        result.Decision.Should().Be("BLOQUEO_POR_LIMITE");
        result.BlockingReasons.Should().Contain(r => r.Contains("excede el límite de crédito"));
    }

    [Fact]
    public void DefaultPolicy_WhenManualBlockActive_RejectsImmediately()
    {

        var policy = new DefaultCustomerCreditPolicy();
        var customer = new Customer(1, 1, "CLI-001", "Aceros Monterrey S.A. de C.V.", "Aceros MTY", "cxp@aceros.com", "8180001122")
        {
            CreditProfile = new CustomerCreditProfile(1, 1, 500000m, 30, 50000m)
            {
                IsCreditBlocked = true,
                CreditBlockReason = "Incumplimiento de acuerdo de pago previo"
            }
        };

        var result = policy.ValidateCreditAvailability(customer, 10000m, new List<Invoice>());

        result.IsApproved.Should().BeFalse();
        result.Decision.Should().Be("BLOQUEO_MANUAL");
        result.BlockingReasons.Should().Contain(r => r.Contains("bloqueo manual"));
    }

    [Fact]
    public void SpecializedVortexPolicy_WhenOverdueExceeds7Days_StrictStopRejects()
    {

        var policy = new StrictProfileCustomerCreditPolicy();
        var customer = new Customer(2, 2, "CLI-RL-001", "Logística Automotriz Nissan S.A. de C.V.", "Nissan Logistics", "cxp@nissan.com", "4499001122")
        {
            CreditProfile = new CustomerCreditProfile(2, 2, 1000000m, 30, 100000m)
        };

        var invoice = new Invoice("FAC-001", "A", 2, customer.Id, "LAN100520ABC", customer.LegalName, "601", "20000", "G03")
        {
            IssueDateUtc = DateTime.UtcNow.AddDays(-40)
        };
        invoice.AddItem("78101802", "Transporte nodriza", "E48", "Servicio", 1, 50000m);
        invoice.MarkAsStamped("UUID-1", DateTime.UtcNow.AddDays(-40), "CERT-1", "S1", "S2", "O1", "Q1", "<xml/>");

        var result = policy.ValidateCreditAvailability(customer, 50000m, new List<Invoice> { invoice });

        result.IsApproved.Should().BeFalse();
        result.Decision.Should().Be("BLOQUEO_POR_MORA");
        result.BlockingReasons.Should().Contain(r => r.Contains("Política Vortex Estricta") && r.Contains("mora > 7 días"));
    }

    [Fact]
    public void SpecializedVortexPolicy_WhenUtilizationExceeds90Percent_StrictStopRejects()
    {

        var policy = new StrictProfileCustomerCreditPolicy();
        var customer = new Customer(2, 2, "CLI-RL-001", "Logística Automotriz Nissan S.A. de C.V.", "Nissan Logistics", "cxp@nissan.com", "4499001122")
        {
            CreditProfile = new CustomerCreditProfile(2, 2, 1000000m, 30, 850000m)
        };

        var result = policy.ValidateCreditAvailability(customer, 100000m, new List<Invoice>());

        result.IsApproved.Should().BeFalse();
        result.Decision.Should().Be("BLOQUEO_POR_LIMITE");
        result.BlockingReasons.Should().Contain(r => r.Contains("umbral máximo de seguridad del 90%"));
    }

    [Fact]
    public void CalculateAgingReport_CorrectlyClassifiesAgingBuckets()
    {

        var policy = new DefaultCustomerCreditPolicy();
        var customer = new Customer(1, 1, "CLI-001", "Cliente Muestras S.A.", "Muestras", "c@m.com", "8180000000")
        {
            CreditProfile = new CustomerCreditProfile(1, 1, 1000000m, 30, 0m),
            TaxProfile = new CustomerTaxProfile(1, 1, "CMS010101XYZ", "601", "64000", "G03", "Calle 1", "Mty", "NL")
        };

        var now = DateTime.UtcNow;

        var invCurrent = new Invoice("INV-01", "A", 1, customer.Id, "CMS010101XYZ", customer.LegalName, "601", "64000", "G03")
        {
            IssueDateUtc = now.AddDays(-10)
        };
        invCurrent.AddItem("78101802", "Flete al corriente", "E48", "Servicio", 1, 10000m, 0m); 
        invCurrent.MarkAsStamped("U-1", now.AddDays(-10), "C-1", "S1", "S2", "O1", "Q1", "<xml/>");

        var inv1To30 = new Invoice("INV-02", "A", 1, customer.Id, "CMS010101XYZ", customer.LegalName, "601", "64000", "G03")
        {
            IssueDateUtc = now.AddDays(-45)
        };
        inv1To30.AddItem("78101802", "Flete 15d mora", "E48", "Servicio", 1, 20000m, 0m);
        inv1To30.MarkAsStamped("U-2", now.AddDays(-45), "C-1", "S1", "S2", "O1", "Q1", "<xml/>");

        var inv31To60 = new Invoice("INV-03", "A", 1, customer.Id, "CMS010101XYZ", customer.LegalName, "601", "64000", "G03")
        {
            IssueDateUtc = now.AddDays(-75)
        };
        inv31To60.AddItem("78101802", "Flete 45d mora", "E48", "Servicio", 1, 30000m, 0m);
        inv31To60.MarkAsStamped("U-3", now.AddDays(-75), "C-1", "S1", "S2", "O1", "Q1", "<xml/>");

        var invOver90 = new Invoice("INV-04", "A", 1, customer.Id, "CMS010101XYZ", customer.LegalName, "601", "64000", "G03")
        {
            IssueDateUtc = now.AddDays(-130)
        };
        invOver90.AddItem("78101802", "Flete 100d mora", "E48", "Servicio", 1, 40000m, 0m);
        invOver90.MarkAsStamped("U-4", now.AddDays(-130), "C-1", "S1", "S2", "O1", "Q1", "<xml/>");

        var invoices = new List<Invoice> { invCurrent, inv1To30, inv31To60, invOver90 };

        var report = policy.CalculateAgingReport(customer, invoices, now);

        report.CurrentAmount.Should().Be(10000m);
        report.Amount1To30.Should().Be(20000m);
        report.Amount31To60.Should().Be(30000m);
        report.Amount61To90.Should().Be(0m);
        report.AmountOver90.Should().Be(40000m);
        report.TotalBalance.Should().Be(100000m);
        report.OverdueInvoicesCount.Should().Be(3);
        report.RiskLevel.Should().Be("CRITICO"); 
    }

    [Fact]
    public async Task CustomerCreditService_CreateCustomerAsync_CreatesWithCreditAndTaxProfiles()
    {

        var request = new CreateCustomerRequest(
            CompanyId: 1,
            CustomerCode: "CLI-NEW-01",
            LegalName: "Acabados y Estructuras Industriales S.A. de C.V.",
            TradeName: "Acabados Industriales",
            ContactEmail: "contacto@acabados.com",
            ContactPhone: "8183009900",
            CustomerType: "NACIONAL",
            CreditLimit: 750000m,
            CreditDays: 45,
            Rfc: "AEI120515ABC",
            FiscalRegime: "601",
            FiscalPostalCode: "64000",
            DefaultCfdiUsage: "G03",
            StreetAddress: "Av. Industrial 400",
            City: "Monterrey",
            State: "Nuevo León");

        var result = await _service.CreateCustomerAsync(request);

        result.IsSuccess.Should().BeTrue();
        result.Value.CustomerCode.Should().Be("CLI-NEW-01");
        result.Value.CreditProfile.Should().NotBeNull();
        result.Value.CreditProfile!.CreditLimit.Should().Be(750000m);
        result.Value.CreditProfile!.CreditDays.Should().Be(45);
        result.Value.TaxProfile.Should().NotBeNull();
        result.Value.TaxProfile!.Rfc.Should().Be("AEI120515ABC");
    }

    [Fact]
    public async Task CustomerCreditService_ApplyPaymentAsync_UpdatesRemainingBalanceAndCustomerCurrentBalance()
    {

        var customer = new Customer(10, 1, "CLI-PAY-01", "Industrias Químicas del Norte S.A.", "IQN", "pagos@iqn.com", "8181002000")
        {
            CreditProfile = new CustomerCreditProfile(10, 10, 1000000m, 30, 80000m),
            TaxProfile = new CustomerTaxProfile(10, 10, "IQN100203XYZ", "601", "64000", "G03", "Calle 5", "Mty", "NL")
        };
        _dbContext.Customers.Add(customer);

        var invoice = new Invoice("FAC-PAY-01", "A", 1, customer.Id, "IQN100203XYZ", customer.LegalName, "601", "64000", "G03");
        invoice.AddItem("78101802", "Servicio flete químico", "E48", "Servicio", 1, 80000m, 0m);
        invoice.MarkAsStamped("U-PAY-1", DateTime.UtcNow.AddDays(-10), "C-1", "S1", "S2", "O1", "Q1", "<xml/>");
        _dbContext.Invoices.Add(invoice);
        await _dbContext.SaveChangesAsync();

        var paymentRequest = new ApplyCustomerPaymentRequest(
            CompanyId: 1,
            CustomerId: customer.Id,
            InvoiceId: invoice.Id,
            AmountToApply: 50000m,
            PaymentDateUtc: DateTime.UtcNow,
            PaymentMethodSat: "03",
            ReferenceOrTrackingKey: "SPEI-BANORTE-992211",
            BankMovementId: null,
            ExchangeRate: 1.0m,
            Notes: "Abono parcial a flete");

        var result = await _service.ApplyPaymentAsync(paymentRequest);

        result.IsSuccess.Should().BeTrue();
        result.Value.PreviousBalance.Should().Be(80000m);
        result.Value.AmountApplied.Should().Be(50000m);
        result.Value.RemainingBalance.Should().Be(30000m);
        result.Value.InstallmentNumber.Should().Be(1);

        customer.CreditProfile!.CurrentBalance.Should().Be(30000m);
    }

    [Fact]
    public async Task CustomerCreditService_ApplyPaymentAsync_WhenExceedsInvoiceBalance_Fails()
    {

        var customer = new Customer(11, 1, "CLI-OVER-01", "Transportes Unidos del Centro S.A.", "TUC", "c@tuc.com", "8181003000")
        {
            CreditProfile = new CustomerCreditProfile(11, 11, 500000m, 30, 20000m),
            TaxProfile = new CustomerTaxProfile(11, 11, "TUC050505ABC", "601", "64000", "G03", "Calle 9", "Mty", "NL")
        };
        _dbContext.Customers.Add(customer);

        var invoice = new Invoice("FAC-OVER-01", "A", 1, customer.Id, "TUC050505ABC", customer.LegalName, "601", "64000", "G03");
        invoice.AddItem("78101802", "Servicio flete centro", "E48", "Servicio", 1, 20000m, 0m);
        invoice.MarkAsStamped("U-OVER-1", DateTime.UtcNow.AddDays(-5), "C-1", "S1", "S2", "O1", "Q1", "<xml/>");
        _dbContext.Invoices.Add(invoice);
        await _dbContext.SaveChangesAsync();

        var paymentRequest = new ApplyCustomerPaymentRequest(
            CompanyId: 1,
            CustomerId: customer.Id,
            InvoiceId: invoice.Id,
            AmountToApply: 25000m,
            PaymentDateUtc: DateTime.UtcNow,
            PaymentMethodSat: "03",
            ReferenceOrTrackingKey: "SPEI-001",
            BankMovementId: null);

        var result = await _service.ApplyPaymentAsync(paymentRequest);

        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Contain("no puede exceder el saldo insoluto");
    }

    [Fact]
    public async Task CustomerCreditService_ToggleCreditBlockAsync_UpdatesStatusAndReason()
    {

        var customer = new Customer(12, 1, "CLI-BLK-01", "Comercializadora de Granos S.A.", "Granos", "g@granos.com", "8181004000")
        {
            CreditProfile = new CustomerCreditProfile(12, 12, 300000m, 30, 100000m)
        };
        _dbContext.Customers.Add(customer);
        await _dbContext.SaveChangesAsync();

        var blockResult = await _service.ToggleCreditBlockAsync(customer.Id, new ToggleCreditBlockRequest(true, "Riesgo crediticio detectado"));

        blockResult.IsSuccess.Should().BeTrue();
        blockResult.Value.IsCreditBlocked.Should().BeTrue();
        blockResult.Value.CreditBlockReason.Should().Be("Riesgo crediticio detectado");

        var unblockResult = await _service.ToggleCreditBlockAsync(customer.Id, new ToggleCreditBlockRequest(false, "Acuerdo firmado"));
        unblockResult.IsSuccess.Should().BeTrue();
        unblockResult.Value.IsCreditBlocked.Should().BeFalse();
        unblockResult.Value.CreditBlockReason.Should().BeNull();
    }
}
