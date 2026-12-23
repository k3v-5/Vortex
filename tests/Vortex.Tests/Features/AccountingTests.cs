using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Vortex.Application.Contracts;
using Vortex.Application.Dtos;
using Vortex.Application.Features.Browsers.DTOs;
using Vortex.Application.Features.Browsers.Services;
using Vortex.Application.Features.Lookups.DTOs;
using Vortex.Application.Features.Lookups.Services;
using Vortex.Application.Interfaces;
using Vortex.Application.Tenancy;
using Vortex.Application.Validators;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;
using Vortex.Infrastructure.Tenancy;
using FluentAssertions;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Moq;
using Xunit;

namespace Vortex.Tests.Features;

public class AccountingTests
{
    private readonly DefaultAccountingPolicy _defaultPolicy = new();
    private readonly StrictProfileAccountingPolicy _specializedPolicy = new();

    private static (VortexDbContext Context, IAccountingService Service, ITenantPolicyProvider PolicyProvider) CreateTestEnvironment(int companyId = 1)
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

        services.AddTransient<DefaultAccountingPolicy>();
        services.AddTransient<StrictProfileAccountingPolicy>();
        services.AddScoped<ITenantPolicyProvider, TenantPolicyProvider>();

        services.AddScoped<IValidator<CreateChartOfAccountRequest>, CreateChartOfAccountValidator>();
        services.AddScoped<IValidator<GenerateTrialBalanceRequest>, GenerateTrialBalanceValidator>();
        services.AddScoped<IValidator<CreateAccountingVoucherRequest>, CreateAccountingVoucherValidator>();
        services.AddScoped<IValidator<ClosePeriodRequest>, ClosePeriodValidator>();
        services.AddScoped<IValidator<ReopenPeriodRequest>, ReopenPeriodValidator>();

        services.AddScoped<IAccountingService, AccountingService>();

        var provider = services.BuildServiceProvider();
        var context = provider.GetRequiredService<VortexDbContext>();
        var service = provider.GetRequiredService<IAccountingService>();
        var policyProvider = provider.GetRequiredService<ITenantPolicyProvider>();

        return (context, service, policyProvider);
    }

    [Fact]
    public void DefaultPolicy_ShouldValidateBalancedTrialBalance_AndSetSecondMonthDeadline()
    {

        var balance = new TrialBalance { FiscalYear = 2026, FiscalMonth = 1 };
        var items = new List<TrialBalanceItem>
        {
            new() { AccountNumber = "102.01", SatGroupingCode = "102.01", PeriodDebit = 1000m, PeriodCredit = 0m, EndingDebit = 1000m, EndingCredit = 0m },
            new() { AccountNumber = "201.01", SatGroupingCode = "201.01", PeriodDebit = 0m, PeriodCredit = 1000m, EndingDebit = 0m, EndingCredit = 1000m }
        };

        var result = _defaultPolicy.EvaluateTrialBalance(balance, items);

        result.IsValid.Should().BeTrue();
        result.Status.Should().Be("VALIDADA_SAT");
        result.ImbalanceAmount.Should().Be(0m);

        result.MaximumDeliveryDeadlineUtc.Month.Should().Be(3);
        result.MaximumDeliveryDeadlineUtc.Day.Should().Be(3);
    }

    [Fact]
    public void DefaultPolicy_ShouldRejectUnbalancedTrialBalance()
    {

        var balance = new TrialBalance { FiscalYear = 2026, FiscalMonth = 1 };
        var items = new List<TrialBalanceItem>
        {
            new() { AccountNumber = "102.01", SatGroupingCode = "102.01", PeriodDebit = 1500m, PeriodCredit = 0m, EndingDebit = 1500m, EndingCredit = 0m },
            new() { AccountNumber = "201.01", SatGroupingCode = "201.01", PeriodDebit = 0m, PeriodCredit = 1000m, EndingDebit = 0m, EndingCredit = 1000m }
        };

        var result = _defaultPolicy.EvaluateTrialBalance(balance, items);

        result.IsValid.Should().BeFalse();
        result.Status.Should().Be("RECHAZADA_DESCUADRADA");
        result.ImbalanceAmount.Should().Be(500m);
        result.Observations.Should().Contain(o => o.Contains("Descuadre"));
    }

    [Fact]
    public void SpecializedPolicy_ShouldEnforceZeroImbalanceTolerance_AndDetectAnomalousBankCreditBalance()
    {

        var balance = new TrialBalance { FiscalYear = 2026, FiscalMonth = 1 };
        var items = new List<TrialBalanceItem>
        {
            new() { AccountNumber = "102.01.001", AccountName = "Bancos Bajio", SatGroupingCode = "102.01", PeriodDebit = 1000m, PeriodCredit = 1000m, EndingDebit = 0m, EndingCredit = 500m },
            new() { AccountNumber = "201.01.001", AccountName = "Proveedores", SatGroupingCode = "201.01", PeriodDebit = 1000m, PeriodCredit = 1000m, EndingDebit = 500m, EndingCredit = 0m }
        };

        var result = _specializedPolicy.EvaluateTrialBalance(balance, items);

        result.Observations.Should().Contain(o => o.Contains("saldo acreedor anómalo"));

        result.MaximumDeliveryDeadlineUtc.Month.Should().Be(2);
        result.MaximumDeliveryDeadlineUtc.Day.Should().Be(20);
    }

    [Fact]
    public void DefaultPolicy_VoucherValidation_ShouldRequireCfdiForExpensesOver5000()
    {

        var voucher = new AccountingVoucher { VoucherType = "EGRESO" };
        var entries = new List<AccountingVoucherEntry>
        {
            new() { AccountNumber = "501.01", Debit = 8000m, Credit = 0m },
            new() { AccountNumber = "102.01", Debit = 0m, Credit = 8000m }
        };
        var supports = new List<VoucherFiscalSupport>(); 

        var result = _defaultPolicy.ValidateVoucher(voucher, entries, supports);

        result.IsValid.Should().BeFalse();
        result.ValidationErrors.Should().Contain(e => e.Contains("$5,000.00 MXN"));
    }

    [Fact]
    public void SpecializedPolicy_VoucherValidation_ShouldRequireBothCfdiAndSpeiForExpensesOver2000()
    {

        var voucher = new AccountingVoucher { VoucherType = "EGRESO" };
        var entries = new List<AccountingVoucherEntry>
        {
            new() { AccountNumber = "501.01", Debit = 3500m, Credit = 0m },
            new() { AccountNumber = "102.01", Debit = 0m, Credit = 3500m }
        };

        var supports = new List<VoucherFiscalSupport>
        {
            new() { SupportType = "CFDI_NACIONAL", Uuid = "12345678-1234-1234-1234-123456789012", Rfc = "PRO990101AA1", Amount = 3500m }
        };

        var result = _specializedPolicy.ValidateVoucher(voucher, entries, supports);

        result.IsValid.Should().BeFalse();
        result.ValidationErrors.Should().Contain(e => e.Contains("transferencia SPEI"));
    }

    [Fact]
    public void SpecializedPolicy_VoucherValidation_ShouldApproveWhenBothCfdiAndSpeiArePresent()
    {

        var voucher = new AccountingVoucher { VoucherType = "EGRESO" };
        var entries = new List<AccountingVoucherEntry>
        {
            new() { AccountNumber = "501.01", Debit = 4000m, Credit = 0m },
            new() { AccountNumber = "102.01", Debit = 0m, Credit = 4000m }
        };
        var supports = new List<VoucherFiscalSupport>
        {
            new() { SupportType = "CFDI_NACIONAL", Uuid = "12345678-1234-1234-1234-123456789012", Rfc = "PRO990101AA1", Amount = 4000m },
            new() { SupportType = "TRANSFERENCIA_SPEI", TargetAccount = "012180001234567890", TargetBank = "BBVA", Amount = 4000m }
        };

        var result = _specializedPolicy.ValidateVoucher(voucher, entries, supports);

        result.IsValid.Should().BeTrue();
        result.Status.Should().Be("APROBADA");
    }

    [Fact]
    public void SpecializedPolicy_PeriodClosure_ShouldNeverAllowReopeningDefinitiveClosedPeriod()
    {

        var period = new AccountingFiscalPeriod { FiscalYear = 2026, FiscalMonth = 8, PeriodStatus = "CERRADO_DEFINITIVO" };

        bool canReopenContralor = _specializedPolicy.CanReopenPeriod(period, "CONTRALOR");
        bool canReopenFinanzas = _specializedPolicy.CanReopenPeriod(period, "DIRECCION_FINANCIERA");

        canReopenContralor.Should().BeFalse();
        canReopenFinanzas.Should().BeFalse();
    }

    [Fact]
    public async Task CreateAccountAsync_ShouldSucceed_AndPreventDuplicates()
    {

        var (context, service, _) = CreateTestEnvironment(companyId: 1);
        var req = new CreateChartOfAccountRequest("102.01.001", "Bancos BBVA", "102.01", 3, "DEUDORA", "102.01", true);

        var result1 = await service.CreateAccountAsync(req);
        var result2 = await service.CreateAccountAsync(req);

        result1.IsSuccess.Should().BeTrue();
        result1.Value.AccountNumber.Should().Be("102.01.001");

        result2.IsSuccess.Should().BeFalse();
        result2.Error.Should().Contain("ya existe");
    }

    [Fact]
    public async Task GenerateSatAccountsCatalogXmlAsync_ShouldGenerateValidXml()
    {

        var (context, service, _) = CreateTestEnvironment(companyId: 1);
        await service.CreateAccountAsync(new CreateChartOfAccountRequest("102.01", "Bancos", "102.01", 2, "DEUDORA", null, false));
        await service.CreateAccountAsync(new CreateChartOfAccountRequest("102.01.001", "BBVA Bancomer", "102.01", 3, "DEUDORA", "102.01", true));

        var xmlResult = await service.GenerateSatAccountsCatalogXmlAsync();

        xmlResult.IsSuccess.Should().BeTrue();
        xmlResult.Value.Should().Contain("Catalogo");
        xmlResult.Value.Should().Contain("CodAgrup=\"102.01\"");
        xmlResult.Value.Should().Contain("NumCta=\"102.01.001\"");
    }

    [Fact]
    public async Task GenerateTrialBalanceAsync_ShouldGenerateBalanceAndAnexo24Xml()
    {

        var (context, service, _) = CreateTestEnvironment(companyId: 1);
        await service.CreateAccountAsync(new CreateChartOfAccountRequest("102.01", "Bancos", "102.01", 2, "DEUDORA", null, false));
        await service.CreateAccountAsync(new CreateChartOfAccountRequest("201.01", "Proveedores", "201.01", 2, "ACREEDORA", null, false));

        var req = new GenerateTrialBalanceRequest(2026, 10, "NORMAL");

        var result = await service.GenerateTrialBalanceAsync(req);

        result.IsSuccess.Should().BeTrue();
        result.Value.FiscalYear.Should().Be(2026);
        result.Value.FiscalMonth.Should().Be(10);
        result.Value.SatXmlContent.Should().NotBeNullOrWhiteSpace();
        result.Value.SatXmlContent.Should().Contain("Balanza");
    }

    [Fact]
    public async Task CreateVoucherAsync_ShouldBlockVoucher_WhenPeriodIsClosed()
    {

        var (context, service, _) = CreateTestEnvironment(companyId: 1);
        context.AccountingFiscalPeriods.Add(new AccountingFiscalPeriod
        {
            CompanyId = 1,
            FiscalYear = 2026,
            FiscalMonth = 9,
            PeriodStatus = "CERRADO_PREVIO"
        });
        await context.SaveChangesAsync();

        var voucherReq = new CreateAccountingVoucherRequest(
            VoucherType: "DIARIO",
            AccountingDateUtc: new DateTime(2026, 9, 15, 0, 0, 0, DateTimeKind.Utc),
            Concept: "Póliza fuera de tiempo en mes cerrado",
            ReferenceOrigin: null,
            ReferenceId: null,
            Entries: new List<CreateAccountingVoucherEntryRequest>
            {
                new(1, "102.01", "Bancos", "Cargo", 500m, 0m, 1, null),
                new(2, "201.01", "Proveedores", "Abono", 0m, 500m, 2, null)
            }
        );

        var result = await service.CreateVoucherAsync(voucherReq);

        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Contain("se encuentra 'CERRADO_PREVIO'");
    }

    [Fact]
    public async Task CreateVoucherAsync_AndAuditVoucher_ShouldSucceed()
    {

        var (context, service, _) = CreateTestEnvironment(companyId: 1);
        var voucherReq = new CreateAccountingVoucherRequest(
            VoucherType: "DIARIO",
            AccountingDateUtc: new DateTime(2026, 10, 5, 0, 0, 0, DateTimeKind.Utc),
            Concept: "Registro de provisión contable",
            ReferenceOrigin: "NOMINA",
            ReferenceId: 10,
            Entries: new List<CreateAccountingVoucherEntryRequest>
            {
                new(1, "502.01", "Sueldos Operadores", "Cargo nómina", 15000m, 0m, 1, null),
                new(2, "205.01", "Sueldos por Pagar", "Abono provisión", 0m, 15000m, 2, null)
            }
        );

        var createResult = await service.CreateVoucherAsync(voucherReq);
        createResult.IsSuccess.Should().BeTrue();

        var auditResult = await service.AuditVoucherAsync(createResult.Value.Id);

        auditResult.IsSuccess.Should().BeTrue();
        auditResult.Value.IsValid.Should().BeTrue();

        var reloaded = await service.GetVoucherByIdAsync(createResult.Value.Id);
        reloaded.Value.Status.Should().Be("AUDITADA");
    }

    [Fact]
    public async Task CloseAndReopenFiscalPeriod_ShouldEnforceGovernanceRules()
    {

        var (context, service, _) = CreateTestEnvironment(companyId: 1);

        var closeResult = await service.CloseFiscalPeriodAsync(new ClosePeriodRequest(2026, 10, false));
        closeResult.IsSuccess.Should().BeTrue();

        var badReopen = await service.ReopenFiscalPeriodAsync(new ReopenPeriodRequest(2026, 10, "Revisión urgente"), "AUXILIAR_CONTABLE");
        badReopen.IsSuccess.Should().BeFalse();

        var goodReopen = await service.ReopenFiscalPeriodAsync(new ReopenPeriodRequest(2026, 10, "Ajuste anual autorizado"), "CONTRALOR");
        goodReopen.IsSuccess.Should().BeTrue();
        goodReopen.Value.PeriodStatus.Should().Be("ABIERTO");
    }

    [Fact]
    public void DynamicLookupService_ShouldHaveAccountingLookupsRegistered()
    {

        var mockSql = new Mock<ISqlProcedureExecutor>();
        var lookupService = new DynamicLookupService(mockSql.Object);

        var keys = lookupService.GetAvailableLookupKeys();

        keys.Should().Contain("cuentas-contables-sat");
        keys.Should().Contain("periodos-contables-fiscales");
        keys.Should().Contain("codigos-agrupadores-sat");
    }

    [Fact]
    public void DynamicBrowserService_ShouldHaveAccountingBrowsersRegistered()
    {

        var mockSql = new Mock<ISqlProcedureExecutor>();
        var browserService = new DynamicBrowserService(mockSql.Object);

        var keys = browserService.GetAvailableBrowserKeys();

        keys.Should().Contain("catalogo-cuentas-sat");
        keys.Should().Contain("balanza-comprobacion-sat");
        keys.Should().Contain("polizas-contables-periodo");
        keys.Should().Contain("periodos-fiscales-contables");
    }
}
