using System;
using System.Linq;
using System.Threading.Tasks;
using Vortex.Application.Features.Accounting.Dtos;
using Vortex.Application.Features.Accounting.Services;
using Vortex.Application.Features.Accounting.Validators;
using Vortex.Application.Tenancy;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Policies;
using Vortex.Infrastructure.Services;
using Vortex.Infrastructure.Tenancy;
using FluentAssertions;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

using Vortex.Infrastructure.Data.Seeders.ServiceCatalogs;

namespace Vortex.Tests.Features;

public class ErpAccountingPhase187Tests
{
    private static (VortexDbContext Context, IErpAccountingService Service, IServiceProvider Provider) CreateTestEnvironment(int companyId = 1)
    {
        var services = new ServiceCollection();
        var dbName = Guid.NewGuid().ToString();
        services.AddDbContext<VortexDbContext>(options =>
            options.UseInMemoryDatabase(dbName));

        services.AddScoped<ITenantContext>(_ =>
        {
            var tc = new TenantContext();
            tc.SetTenant(companyId);
            return tc;
        });

        services.AddTransient<DefaultErpAccountingPolicy>();
        services.AddTransient<StrictProfileErpAccountingPolicy>();
        services.AddScoped<ITenantPolicyProvider, TenantPolicyProvider>();

        services.AddScoped<IValidator<CreateSapAccountConceptRequest>, CreateSapAccountConceptValidator>();
        services.AddScoped<IValidator<CreateAccountingPeriodRequest>, CreateAccountingPeriodValidator>();
        services.AddScoped<IValidator<CloseAccountingPeriodRequest>, CloseAccountingPeriodValidator>();
        services.AddScoped<IValidator<CreateInProcessVoucherRequest>, CreateInProcessVoucherValidator>();
        services.AddScoped<IValidator<PostAccountingVoucherRequest>, PostAccountingVoucherValidator>();
        services.AddScoped<IValidator<CreateCorporateBudgetRequest>, CreateCorporateBudgetValidator>();
        services.AddScoped<IValidator<ExecuteInterAccountTransferRequest>, ExecuteInterAccountTransferValidator>();
        services.AddScoped<IValidator<CreateFinancialBillingCutoffRequest>, CreateFinancialBillingCutoffValidator>();
        services.AddScoped<IValidator<RegisterLogisticsAgingBalanceRequest>, RegisterLogisticsAgingBalanceValidator>();
        services.AddScoped<IValidator<CreateCorporateExpenseCardRequest>, CreateCorporateExpenseCardValidator>();
        services.AddScoped<IValidator<AssignExpenseCardRequest>, AssignExpenseCardValidator>();

        services.AddScoped<IErpAccountingService, ErpAccountingService>();

        var provider = Vortex.Tests.Helpers.TenantTestRuleHelper.AddStrictProfileCache(services, 2).BuildServiceProvider();
        var context = provider.GetRequiredService<VortexDbContext>();
        var service = provider.GetRequiredService<IErpAccountingService>();

        ErpAccountingCatalogSeeder.SeedAsync(context, companyId).GetAwaiter().GetResult();
        return (context, service, provider);
    }

    [Fact]
    public async Task GetKpisAsync_ShouldReturnValidKpisAndSeedDefaults()
    {

        var (_, service, _) = CreateTestEnvironment(1);

        var kpis = await service.GetKpisAsync(1);

        kpis.Should().NotBeNull();
        kpis.TotalSapConceptsCount.Should().BeGreaterOrEqualTo(2);
        kpis.OpenPeriodsCount.Should().BeGreaterOrEqualTo(1);
        kpis.InProcessVouchersCount.Should().BeGreaterOrEqualTo(1);
        kpis.TotalVoucherDebitMxn.Should().BeGreaterThan(0);
        kpis.TotalBudgetAllocatedMxn.Should().BeGreaterThan(0);
        kpis.ClosedCutoffsCount.Should().BeGreaterOrEqualTo(1);
        kpis.ActiveExpenseCardsCount.Should().BeGreaterOrEqualTo(1);
    }

    [Fact]
    public async Task CreateSapConceptAsync_ShouldPersistNewConcept()
    {

        var (_, service, _) = CreateTestEnvironment(1);
        var request = new CreateSapAccountConceptRequest(
            ConceptCode: "SAP-MANTE-001",
            ConceptName: "Mantenimiento Preventivo Tractocamiones",
            SapAccountCode: "51020001",
            AccountType: "GASTO",
            CostCenterSapCode: "CC-TALLER-01",
            TaxIndicatorSap: "IVA_16",
            Description: "Costos de mantenimiento programado de unidades pesadas"
        );

        var result = await service.CreateSapConceptAsync(request, 1);

        result.Should().NotBeNull();
        result.Id.Should().BeGreaterThan(0);
        result.ConceptCode.Should().Be("SAP-MANTE-001");
        result.IsActive.Should().BeTrue();

        var allConcepts = await service.GetSapConceptsAsync(1);
        allConcepts.Should().Contain(c => c.ConceptCode == "SAP-MANTE-001");
    }

    [Fact]
    public async Task CloseAccountingPeriod_WithUnbalancedVoucher_ShouldThrowInvalidOperationException()
    {

        var (context, service, _) = CreateTestEnvironment(1);

        await service.GetKpisAsync(1);

        var period = await context.ErpAccountingPeriods.FirstAsync(p => !p.IsClosed);

        await service.CreateInProcessVoucherAsync(new CreateInProcessVoucherRequest(
            VoucherFolio: "POL-UNBAL-001",
            VoucherType: "DIARIO",
            PeriodId: period.Id,
            VoucherDateUtc: DateTime.UtcNow,
            ConceptDescription: "Póliza Descuadrada de Prueba",
            TotalDebitMxn: 1000m,
            TotalCreditMxn: 900m,
            CreatedBy: "AUDITOR.TEST"
        ), 1);

        var act = async () => await service.CloseAccountingPeriodAsync(new CloseAccountingPeriodRequest(
            PeriodId: period.Id,
            ClosedBy: "CONTRALORIA"
        ), 1);

        await act.Should().ThrowAsync<InvalidOperationException>()
            .WithMessage("*descuadradas*");
    }

    [Fact]
    public async Task CreateInProcessVoucher_Balanced_ShouldComputeIsBalancedTrue()
    {

        var (context, service, _) = CreateTestEnvironment(1);
        await service.GetKpisAsync(1);
        var period = await context.ErpAccountingPeriods.FirstAsync();

        var request = new CreateInProcessVoucherRequest(
            VoucherFolio: "POL-BAL-2026-001",
            VoucherType: "DIARIO",
            PeriodId: period.Id,
            VoucherDateUtc: DateTime.UtcNow,
            ConceptDescription: "Póliza Cuadrada de Compras",
            TotalDebitMxn: 25000.50m,
            TotalCreditMxn: 25000.50m,
            CreatedBy: "CONTADOR.SR"
        );

        var result = await service.CreateInProcessVoucherAsync(request, 1);

        result.Should().NotBeNull();
        result.IsBalanced.Should().BeTrue();
        result.Status.Should().Be("EN_PROCESO");
    }

    [Fact]
    public async Task PostAccountingVoucher_ShouldUpdateStatusToAplicada()
    {

        var (_, service, _) = CreateTestEnvironment(1);
        var kpis = await service.GetKpisAsync(1);
        var vouchers = await service.GetInProcessVouchersAsync(1);
        var voucherToPost = vouchers.First(v => v.Status == "EN_PROCESO");

        var result = await service.PostAccountingVoucherAsync(new PostAccountingVoucherRequest(
            VoucherId: voucherToPost.Id,
            ApprovedBy: "DIR.FINANZAS"
        ), 1);

        result.Should().NotBeNull();
        result.Status.Should().Be("APLICADA");
    }

    [Fact]
    public async Task ExecuteInterAccountTransfer_ShouldApplyTransferAndRecordFolio()
    {

        var (_, service, _) = CreateTestEnvironment(1);
        var request = new ExecuteInterAccountTransferRequest(
            TransferFolio: "TRF-CORP-2026-099",
            SourceBankAccountId: 1,
            SourceAccountNumber: "012345678901",
            DestinationBankAccountId: 2,
            DestinationAccountNumber: "987654321098",
            TransferAmountMxn: 35000m,
            CurrencyCode: "MXN",
            BankingReference: "REF-FONDEO-NOMINA",
            AuthorizationUser: "TESORERIA.SUP",
            Remarks: "Fondeo de cuenta de dispersión de nómina operativa"
        );

        var result = await service.ExecuteInterAccountTransferAsync(request, 1);

        result.Should().NotBeNull();
        result.Id.Should().BeGreaterThan(0);
        result.TransferFolio.Should().Be("TRF-CORP-2026-099");
        result.Status.Should().Be("APLICADO");

        var transfers = await service.GetInterAccountTransfersAsync(1);
        transfers.Should().Contain(t => t.TransferFolio == "TRF-CORP-2026-099");
    }

    [Fact]
    public async Task TenantPolicy_ShouldEnforceDifferentTransferThresholds()
    {

        var (_, defaultService, defaultProvider) = CreateTestEnvironment(companyId: 1);
        var (_, specService, specProvider) = CreateTestEnvironment(companyId: 2);

        var defaultPolicy = defaultProvider.GetRequiredService<ITenantPolicyProvider>().GetPolicy<IErpAccountingPolicy>(1);
        var specPolicy = specProvider.GetRequiredService<ITenantPolicyProvider>().GetPolicy<IErpAccountingPolicy>(2);

        defaultPolicy.GetInterAccountTransferLimitWithoutDualAuth().Should().Be(50000m);
        specPolicy.GetInterAccountTransferLimitWithoutDualAuth().Should().Be(10000m);

        defaultPolicy.GetMaxOverdueDaysBeforeCreditHold().Should().Be(60);
        specPolicy.GetMaxOverdueDaysBeforeCreditHold().Should().Be(30);

        defaultPolicy.RequiresVoucherBalancedCheckBeforePosting().Should().BeTrue();
        specPolicy.RequiresVoucherBalancedCheckBeforePosting().Should().BeTrue();
    }

    [Fact]
    public async Task CreateCorporateBudget_ShouldCalculateRemainingAndVariance()
    {

        var (_, service, _) = CreateTestEnvironment(1);
        var request = new CreateCorporateBudgetRequest(
            FiscalYear: 2026,
            AccountId: 105,
            AccountCode: "5103-010-00",
            CostCenterCode: "CC-LLANTAS",
            AllocatedBudgetMxn: 500000m,
            Notes: "Presupuesto anual de neumáticos de flota pesada"
        );

        var result = await service.CreateCorporateBudgetAsync(request, 1);

        result.Should().NotBeNull();
        result.AllocatedBudgetMxn.Should().Be(500000m);
        result.RemainingBudgetMxn.Should().Be(500000m);
        result.ExecutedBudgetMxn.Should().Be(0m);
        result.VariancePercentage.Should().Be(0m);
    }

    [Fact]
    public async Task RegisterLogisticsAgingBalance_ShouldDetermineAgingBucketCorrectly()
    {

        var (_, service, _) = CreateTestEnvironment(1);
        var invoiceDate = DateTime.UtcNow.AddDays(-75);
        var dueDate = DateTime.UtcNow.AddDays(-45); 

        var request = new RegisterLogisticsAgingBalanceRequest(
            ClientId: 88,
            ClientName: "Logística Transfronteriza SA de CV",
            InvoiceId: 1005,
            InvoiceFolio: "FACT-LOG-2026-8801",
            FiscalUuid: "550e8400-e29b-41d4-a716-446655440000",
            InvoiceDateUtc: invoiceDate,
            DueDateUtc: dueDate,
            TotalAmountMxn: 85000m,
            CurrentBalanceMxn: 85000m
        );

        var result = await service.RegisterLogisticsAgingBalanceAsync(request, 1);

        result.Should().NotBeNull();
        result.DaysOverdue.Should().BeGreaterOrEqualTo(44);
        result.AgingBucket.Should().Be("31_60_DIAS");
    }

    [Fact]
    public async Task CreateCorporateExpenseCardAndAssign_ShouldLinkEmployee()
    {

        var (_, service, _) = CreateTestEnvironment(1);
        var cardRequest = new CreateCorporateExpenseCardRequest(
            CardNumberMasked: "****-****-****-9876",
            BankOrVendorName: "Lowe's Home Improvement",
            CardType: "COMPRAS_MANTENIMIENTO",
            CreditLimitMxn: 80000m,
            ExpirationDateUtc: DateTime.UtcNow.AddYears(2)
        );

        var card = await service.CreateCorporateExpenseCardAsync(cardRequest, 1);
        card.Should().NotBeNull();
        card.Id.Should().BeGreaterThan(0);

        var assignRequest = new AssignExpenseCardRequest(
            CardId: card.Id,
            EmployeeId: 42,
            EmployeeName: "Juan Pérez Taller",
            AssignedBy: "JEFE.COMPRAS",
            DailySpendingLimitMxn: 15000m,
            Notes: "Tarjeta autorizada para compra de refacciones de emergencia"
        );

        var assignment = await service.AssignExpenseCardAsync(assignRequest, 1);

        assignment.Should().NotBeNull();
        assignment.CardId.Should().Be(card.Id);
        assignment.EmployeeName.Should().Be("Juan Pérez Taller");

        var updatedCards = await service.GetCorporateExpenseCardsAsync(1);
        var assignedCard = updatedCards.First(c => c.Id == card.Id);
        assignedCard.AssignedEmployeeName.Should().Be("Juan Pérez Taller");
        assignedCard.AssignedEmployeeId.Should().Be(42);
    }
}
