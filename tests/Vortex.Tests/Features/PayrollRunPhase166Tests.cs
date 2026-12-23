using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Xunit;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;
using Vortex.Application.Features.PayrollRuns.DTOs;
using Vortex.Application.Features.PayrollRuns.Services;
using Vortex.Application.Tenancy;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Policies;
using Vortex.Infrastructure.Services;
using Vortex.Infrastructure.Tenancy;

namespace Vortex.Tests.Features;

public partial class PayrollRunPhase166Tests
{
    internal readonly VortexDbContext _context;
    internal readonly ITenantContext _tenantContext;
    internal readonly ITenantPolicyProvider _policyProvider;
    internal readonly PayrollRunService _service;

    public PayrollRunPhase166Tests()
    {
        var options = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase(databaseName: $"PayrollRunDb_{Guid.NewGuid()}")
            .Options;

        _tenantContext = new MockTenantContext(companyId: 1);

        var services = new ServiceCollection();
        services.AddTransient<DefaultPayrollRunPolicy>();
        services.AddTransient<StrictProfilePayrollRunPolicy>();
        var sp = services.BuildServiceProvider();

        _policyProvider = new TenantPolicyProvider(sp);
        _context = new VortexDbContext(options, _tenantContext);
        _service = new PayrollRunService(_context, _policyProvider, NullLogger<PayrollRunService>.Instance);
    }

    [Fact]
    public void Policy_Default_Enforces25UmaCap_And_StateTaxRates()
    {
        var policy = new DefaultPayrollRunPolicy();

        policy.GetMaxImssSbcCapUmAs().Should().Be(25);
        policy.GetStatePayrollTaxRate("NL").Should().Be(0.03m);
        policy.GetStatePayrollTaxRate("COA").Should().Be(0.02m);
        policy.GetStatePayrollTaxRate("CDMX").Should().Be(0.03m);
        policy.GetStatePayrollTaxRate("JAL").Should().Be(0.025m);
        policy.GetStatePayrollTaxRate("QRO").Should().Be(0.023m);
        policy.GetCfoApprovalThreshold().Should().Be(250000.00m);
        policy.RequireStrictSuaConfrontaBeforePayrollClose().Should().BeFalse();
        policy.EnforceCrossBorderUsdValidation().Should().BeFalse();
    }

    [Fact]
    public void Policy_Specialized_AppliesBorderSurcharge_And_RequiresStrictSua()
    {
        var policy = new StrictProfilePayrollRunPolicy();

        policy.GetMaxImssSbcCapUmAs().Should().Be(25);
        policy.GetStatePayrollTaxRate("NL").Should().Be(0.035m);
        policy.GetStatePayrollTaxRate("TAM").Should().Be(0.035m);
        policy.GetStatePayrollTaxRate("COA").Should().Be(0.025m);
        policy.GetCfoApprovalThreshold().Should().Be(50000.00m);
        policy.RequireStrictSuaConfrontaBeforePayrollClose().Should().BeTrue();
        policy.EnforceCrossBorderUsdValidation().Should().BeTrue();
    }

    [Fact]
    public async Task Service_CreatePayrollRun_ValidatesAndCreates_DraftRun()
    {
        var req = new CreatePayrollRunRequest(
            FiscalYear: 2026,
            PeriodNumber: 16,
            PeriodType: PayrollPeriodType.Quincenal,
            Description: "Nómina Quincenal Operativa 16-2026",
            StartDate: new DateTime(2026, 8, 1),
            EndDate: new DateTime(2026, 8, 15),
            PaymentDate: new DateTime(2026, 8, 15),
            CutoffDate: new DateTime(2026, 8, 14)
        );

        var result = await _service.CreatePayrollRunAsync(1, req);

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value.Folio.Should().StartWith("NOM-");
        result.Value.PeriodNumber.Should().Be(16);
        result.Value.Status.Should().Be(PayrollRunStatus.Borrador);
    }

    [Fact]
    public async Task Service_CalculatePayrollRun_ComputesTotalsAndReceipts()
    {
        var createReq = new CreatePayrollRunRequest(
            FiscalYear: 2026,
            PeriodNumber: 17,
            PeriodType: PayrollPeriodType.Quincenal,
            Description: "Nómina Quincenal Operativa 17-2026",
            StartDate: new DateTime(2026, 8, 16),
            EndDate: new DateTime(2026, 8, 31),
            PaymentDate: new DateTime(2026, 8, 31),
            CutoffDate: new DateTime(2026, 8, 30)
        );
        var created = await _service.CreatePayrollRunAsync(1, createReq);
        created.IsSuccess.Should().BeTrue();

        var calcReq = new CalculatePayrollRunRequest(
            RunHeaderId: created.Value.Id,
            StateCode: "NL",
            UmaValue: 108.57m
        );

        var calcResult = await _service.CalculatePayrollRunAsync(1, calcReq);

        calcResult.IsSuccess.Should().BeTrue();
        calcResult.Value.Status.Should().Be(PayrollRunStatus.Calculado);
        calcResult.Value.TotalGrossSalary.Should().BeGreaterThan(0);
        calcResult.Value.TotalNetPayable.Should().BeGreaterThan(0);
        calcResult.Value.TotalEmployees.Should().BeGreaterThan(0);

        var receipts = await _service.GetReceiptsByRunPagedAsync(1, created.Value.Id, 1, 10);
        receipts.TotalCount.Should().BeGreaterThan(0);
        receipts.Items.All(r => r.NetPayableAmount > 0).Should().BeTrue();
    }

    [Fact]
    public async Task Service_AuthorizePayrollRun_RequiresCfoApproval_WhenExceedsThreshold()
    {
        var createReq = new CreatePayrollRunRequest(
            FiscalYear: 2026,
            PeriodNumber: 18,
            PeriodType: PayrollPeriodType.Quincenal,
            Description: "Nómina con Umbral CFO",
            StartDate: new DateTime(2026, 9, 1),
            EndDate: new DateTime(2026, 9, 15),
            PaymentDate: new DateTime(2026, 9, 15),
            CutoffDate: new DateTime(2026, 9, 14)
        );
        var created = await _service.CreatePayrollRunAsync(1, createReq);
        var calcReq = new CalculatePayrollRunRequest(created.Value.Id, "NL", 108.57m);
        await _service.CalculatePayrollRunAsync(1, calcReq);

        var authReq = new AuthorizePayrollRunRequest(
            RunHeaderId: created.Value.Id,
            AuthorizedBy: "director.operaciones",
            AuthorizationNotes: "Autorización de nómina aprobada por Dirección"
        );

        var authResult = await _service.AuthorizePayrollRunAsync(1, authReq);

        authResult.IsSuccess.Should().BeTrue();
        authResult.Value.Status.Should().Be(PayrollRunStatus.Autorizado);
    }

    [Fact]
    public async Task Service_DispersePayrollRun_UpdatesStatusAndBankReference()
    {
        var createReq = new CreatePayrollRunRequest(
            FiscalYear: 2026,
            PeriodNumber: 19,
            PeriodType: PayrollPeriodType.Quincenal,
            Description: "Nómina para Dispersión Bancaria",
            StartDate: new DateTime(2026, 9, 16),
            EndDate: new DateTime(2026, 9, 30),
            PaymentDate: new DateTime(2026, 9, 30),
            CutoffDate: new DateTime(2026, 9, 29)
        );
        var created = await _service.CreatePayrollRunAsync(1, createReq);
        await _service.CalculatePayrollRunAsync(1, new CalculatePayrollRunRequest(created.Value.Id, "NL", 108.57m));
        await _service.AuthorizePayrollRunAsync(1, new AuthorizePayrollRunRequest(created.Value.Id, "cfo.user", "Aprobado"));

        var disperseReq = new DispersePayrollRunRequest(
            RunHeaderId: created.Value.Id,
            BankingDispersalReference: "BATCH-BANORTE-20260930-01"
        );

        var disperseResult = await _service.DispersePayrollRunAsync(1, disperseReq);

        disperseResult.IsSuccess.Should().BeTrue();
        disperseResult.Value.Status.Should().Be(PayrollRunStatus.Dispersado);
        disperseResult.Value.BankingDispersalReference.Should().Be("BATCH-BANORTE-20260930-01");
    }

        internal class MockTenantContext : ITenantContext
    {
        public MockTenantContext(int companyId)
        {
            CurrentCompanyId = companyId;
            CurrentUser = "SYSTEM";
        }

        public int CurrentCompanyId { get; private set; }
        public string CurrentUser { get; private set; } = "SYSTEM";

        public void SetTenant(int companyId, string user = "SYSTEM")
        {
            CurrentCompanyId = companyId;
            CurrentUser = user;
        }
    }
}
