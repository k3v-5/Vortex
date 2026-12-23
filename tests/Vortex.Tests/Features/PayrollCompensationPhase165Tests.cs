using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Xunit;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;
using Vortex.Application.Features.PayrollCompensation.DTOs;
using Vortex.Application.Features.PayrollCompensation.Services;
using Vortex.Application.Tenancy;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Policies;
using Vortex.Infrastructure.Services;
using Vortex.Infrastructure.Tenancy;

namespace Vortex.Tests.Features;

public class PayrollCompensationPhase165Tests
{
    private readonly VortexDbContext _context;
    private readonly ITenantContext _tenantContext;
    private readonly ITenantPolicyProvider _policyProvider;
    private readonly PayrollCompensationService _service;

    public PayrollCompensationPhase165Tests()
    {
        var options = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase(databaseName: $"PayrollCompensationDb_{Guid.NewGuid()}")
            .Options;

        _tenantContext = new MockTenantContext(companyId: 1);

        var services = new ServiceCollection();
        services.AddTransient<DefaultPayrollCompensationPolicy>();
        services.AddTransient<StrictProfilePayrollCompensationPolicy>();
        var sp = services.BuildServiceProvider();

        _policyProvider = new TenantPolicyProvider(sp);
        _context = new VortexDbContext(options, _tenantContext);
        _service = new PayrollCompensationService(_context, _policyProvider, NullLogger<PayrollCompensationService>.Instance);
    }

    [Fact]
    public void Policy_Default_CalculatesExemptBonus_CappedAt30Umas()
    {
        var policy = new DefaultPayrollCompensationPolicy();
        decimal uma = 108.57m;
        decimal maxExpected = uma * 30m; 

        var exemptLarge = policy.CalculateExemptBonus(10_000m, uma);
        exemptLarge.Should().Be(maxExpected);

        var exemptSmall = policy.CalculateExemptBonus(2_000m, uma);
        exemptSmall.Should().Be(2_000m);
    }

    [Fact]
    public void Policy_Specialized_RequiresCfoApproval_WhenExceeds25000()
    {
        var policy = new StrictProfilePayrollCompensationPolicy();

        policy.RequiresCfoApproval(20_000m).Should().BeFalse();
        policy.RequiresCfoApproval(25_001m).Should().BeTrue();
    }

    [Fact]
    public void Policy_Severance_UnjustifiedDismissal_Calculates90DaysAnd20DaysPerYear()
    {
        var policy = new DefaultPayrollCompensationPolicy();
        decimal sdi = 500m;
        decimal seniority = 3.0m;

        var (ninety, twenty) = policy.CalculateSeveranceIndemnities(sdi, seniority, TerminationReason.UnjustifiedDismissal);

        ninety.Should().Be(500m * 90m); 
        twenty.Should().Be(500m * 20m * 3.0m); 

        var (ninetyVol, twentyVol) = policy.CalculateSeveranceIndemnities(sdi, seniority, TerminationReason.VoluntaryResignation);
        ninetyVol.Should().Be(0m);
        twentyVol.Should().Be(0m);
    }

    [Fact]
    public void Policy_Severance_VoluntaryResignation_SeniorityPremium_OnlyWhenSeniorityAtLeast15Years()
    {
        var policy = new DefaultPayrollCompensationPolicy();
        decimal baseSalary = 300m;
        decimal minWage = 278.80m;

        var premiumUnder15 = policy.CalculateSeniorityPremium(baseSalary, 10m, minWage, TerminationReason.VoluntaryResignation);
        premiumUnder15.Should().Be(0m);

        var premiumOver15 = policy.CalculateSeniorityPremium(baseSalary, 16m, minWage, TerminationReason.VoluntaryResignation);
        premiumOver15.Should().Be(300m * 12m * 16m); 
    }

    [Fact]
    public void Policy_Specialized_EnforcesRatificationAct_WhenOver5000()
    {
        var specialized = new StrictProfilePayrollCompensationPolicy();
        specialized.AllowDispersalWithoutRatificationAct(4_500m).Should().BeTrue();
        specialized.AllowDispersalWithoutRatificationAct(5_001m).Should().BeFalse();

        var standard = new DefaultPayrollCompensationPolicy();
        standard.AllowDispersalWithoutRatificationAct(25_000m).Should().BeTrue();
        standard.AllowDispersalWithoutRatificationAct(35_000m).Should().BeFalse();
    }

    [Fact]
    public async Task Service_CalculateAnnualBonusBatch_GeneratesReceiptsAndSums()
    {
        var request = new CalculateBonusBatchRequest(
            FiscalYear: 2026,
            CalculationType: BonusCalculationType.Fiscal,
            CutoffDate: new DateTime(2026, 12, 15),
            Notes: "Cálculo preliminar anual"
        );

        var result = await _service.CalculateAnnualBonusBatchAsync(1, request);

        result.IsSuccess.Should().BeTrue();
        result.Value.TotalEmployees.Should().Be(5);
        result.Value.TotalGrossAmount.Should().BeGreaterThan(0);
        result.Value.TotalNetAmount.Should().BeLessThan(result.Value.TotalGrossAmount);
        result.Value.Status.Should().Be("Calculated");

        var receipts = await _service.GetBonusReceiptsAsync(1, result.Value.Id, 1, 10);
        receipts.TotalCount.Should().Be(5);
        receipts.Items.All(r => r.GrossBonusAmount > 0).Should().BeTrue();
    }

    [Fact]
    public async Task Service_AuthorizeAndStampAnnualBonusBatch_TransitionsStatusAndAssignsUuid()
    {
        var calcRequest = new CalculateBonusBatchRequest(
            FiscalYear: 2026,
            CalculationType: BonusCalculationType.Fiscal,
            CutoffDate: new DateTime(2026, 12, 15),
            Notes: "Lote para timbrado"
        );
        var batchResult = await _service.CalculateAnnualBonusBatchAsync(1, calcRequest);

        var prematureStamp = await _service.StampAnnualBonusBatchAsync(1, batchResult.Value.Id);
        prematureStamp.IsSuccess.Should().BeFalse();

        var authResult = await _service.AuthorizeAnnualBonusBatchAsync(1, batchResult.Value.Id, "CFO_DIRECTOR");
        authResult.IsSuccess.Should().BeTrue();
        authResult.Value.Status.Should().Be("Authorized");

        var stampResult = await _service.StampAnnualBonusBatchAsync(1, batchResult.Value.Id);
        stampResult.IsSuccess.Should().BeTrue();
        stampResult.Value.Status.Should().Be("StampedCfdi");
        stampResult.Value.CfdiTimbreUuid.Should().NotBeNullOrWhiteSpace();
        stampResult.Value.ProvisionAccountingVoucher.Should().Contain("POL-PROV");
    }

    [Fact]
    public async Task Service_AdjustBonusReceipt_RecalculatesNetAndBatchTotals()
    {
        var calcRequest = new CalculateBonusBatchRequest(
            FiscalYear: 2026,
            CalculationType: BonusCalculationType.Fiscal,
            CutoffDate: new DateTime(2026, 12, 15),
            Notes: "Lote con ajuste"
        );
        var batchResult = await _service.CalculateAnnualBonusBatchAsync(1, calcRequest);
        var receipts = await _service.GetBonusReceiptsAsync(1, batchResult.Value.Id, 1, 10);
        var firstReceipt = receipts.Items.First();

        var adjustRequest = new AdjustBonusReceiptRequest(
            ReceiptId: firstReceipt.Id,
            AdjustmentAmount: 500m,
            AdjustmentReason: "Bono extraordinario por cero faltas"
        );

        var adjustResult = await _service.AdjustBonusReceiptAsync(1, adjustRequest);

        adjustResult.IsSuccess.Should().BeTrue();
        adjustResult.Value.AdjustmentAmount.Should().Be(500m);
        adjustResult.Value.NetBonusAmount.Should().Be(firstReceipt.NetBonusAmount + 500m);
        adjustResult.Value.Status.Should().Be("Adjusted");
    }

    [Fact]
    public async Task Service_CalculateSeveranceSettlement_CorrectlyCalculatesProportionsAndIndemnities()
    {
        var request = new CalculateSeveranceRequest(
            EmployeeId: 1042,
            EmployeeNumber: "OP-1042",
            EmployeeName: "JUAN MANUEL HERNANDEZ GOMEZ",
            Department: "Operaciones",
            JobTitle: "Operador Quinta Rueda",
            HireDate: new DateTime(2022, 1, 1),
            TerminationDate: new DateTime(2026, 6, 30),
            Reason: TerminationReason.UnjustifiedDismissal,
            BaseDailySalary: 600m,
            IntegratedDailySalary: 650m,
            LoansOrDamagesDeduction: 1200m,
            Notes: "Terminación de relación laboral por reestructura"
        );

        var result = await _service.CalculateSeveranceSettlementAsync(1, request);

        result.IsSuccess.Should().BeTrue();
        result.Value.SeniorityYears.Should().BeGreaterThan(4.0m);
        result.Value.ConstitutionalIndemnityAmount.Should().Be(650m * 90m); 
        result.Value.TwentyDaysPerYearAmount.Should().BeGreaterThan(0);
        result.Value.SeniorityPremiumAmount.Should().BeGreaterThan(0);
        result.Value.TotalGrossAmount.Should().BeGreaterThan(60_000m);
        result.Value.NetPayableAmount.Should().BeGreaterThan(0);
        result.Value.Status.Should().Be("Calculated");
    }

    [Fact]
    public async Task Service_ApproveSeveranceSettlement_WithRatificationAct_Succeeds()
    {
        var calcReq = new CalculateSeveranceRequest(
            EmployeeId: 1050,
            EmployeeNumber: "OP-1050",
            EmployeeName: "ROBERTO SANCHEZ",
            Department: "Tráfico",
            JobTitle: "Operador Foráneo",
            HireDate: new DateTime(2024, 1, 1),
            TerminationDate: new DateTime(2026, 1, 1),
            Reason: TerminationReason.MutualAgreement,
            BaseDailySalary: 500m,
            IntegratedDailySalary: 540m,
            LoansOrDamagesDeduction: 0m,
            Notes: "Convenio mutuo acuerdo"
        );
        var settlement = await _service.CalculateSeveranceSettlementAsync(1, calcReq);

        var approveReq = new ApproveSeveranceRequest(
            SettlementId: settlement.Value.Id,
            ApprovedBy: "APODERADO_LEGAL",
            LegalAuthority: "Centro Federal de Conciliación y Registro Laboral",
            RatificationActNumber: "ACTA-CFCRL-2026-089"
        );

        var approveResult = await _service.ApproveSeveranceSettlementAsync(1, approveReq);

        approveResult.IsSuccess.Should().BeTrue();
        approveResult.Value.Status.Should().Be("LegalApproved");
        approveResult.Value.HasRatificationAct.Should().BeTrue();
        approveResult.Value.RatificationActNumber.Should().Be("ACTA-CFCRL-2026-089");

        var disperseReq = new DisperseSeveranceRequest(settlement.Value.Id, "SPEI-BBVA-99120485");
        var disperseResult = await _service.DisperseSeveranceSettlementAsync(1, disperseReq);
        disperseResult.IsSuccess.Should().BeTrue();
        disperseResult.Value.Status.Should().Be("Dispersed");
        disperseResult.Value.BankDispersalReference.Should().Be("SPEI-BBVA-99120485");
    }

    [Fact]
    public async Task Service_CreateAlimonyRetention_And_UpdateDeductionBalance_PersistsCorrectly()
    {

        var alimonyReq = new CreateAlimonyRetentionRequest(
            EmployeeId: 2040,
            EmployeeNumber: "OP-2040",
            EmployeeName: "CARLOS ALBERTO MARTINEZ",
            JudicialCourtNumber: "Juzgado 5to de lo Familiar",
            CourtCaseNumber: "EXP-FAM-2026-118",
            BeneficiaryName: "LAURA ELENA MENDEZ PEREZ",
            BeneficiaryRfc: "MEPL9001018J2",
            BeneficiaryBankName: "BBVA Bancomer",
            BeneficiaryClabe: "012180015487965412",
            RetentionType: AlimonyRetentionType.PercentageOfTotalNetIncome,
            PercentageOrAmount: 25.0m,
            DeductFromAnnualBonus: true,
            DeductFromSeverance: true
        );

        var alimonyResult = await _service.CreateAlimonyRetentionAsync(1, alimonyReq);
        alimonyResult.IsSuccess.Should().BeTrue();
        alimonyResult.Value.RetentionFolio.Should().Contain("PEN-");
        alimonyResult.Value.IsActive.Should().BeTrue();

        var deduction = new PayrollScheduledDeduction
        {
            CompanyId = 1,
            DeductionCode = "DED-PRESTAMO-01",
            EmployeeId = 2040,
            EmployeeNumber = "OP-2040",
            EmployeeName = "CARLOS ALBERTO MARTINEZ",
            DeductionType = ScheduledDeductionType.CompanyLoan,
            Description = "Préstamo personal de caja de ahorro",
            TotalDebtAmount = 10_000m,
            BalanceRemaining = 6_000m,
            ScheduledPeriodAmount = 1_000m,
            TotalPeriods = 10,
            PeriodsPaid = 4,
            IsActive = true,
            StartDate = DateTime.UtcNow.AddMonths(-2)
        };
        _context.PayrollScheduledDeductions.Add(deduction);
        await _context.SaveChangesAsync();

        var updateReq = new UpdateDeductionBalanceRequest(deduction.Id, 0m, 1_000m);
        var updateResult = await _service.UpdateDeductionBalanceAsync(1, updateReq);
        updateResult.IsSuccess.Should().BeTrue();
        updateResult.Value.BalanceRemaining.Should().Be(0m);
        updateResult.Value.IsActive.Should().BeFalse(); 
    }

    [Fact]
    public async Task Service_GetKpisAndSeniorityMatrix_ReturnsValidData()
    {
        var matrix = await _service.GetSeniorityMatrixAsync(1);
        matrix.TotalCount.Should().Be(10);
        matrix.Items.First().VacationDays.Should().Be(12); 

        var kpis = await _service.GetKpiSummaryAsync(1);
        kpis.IsSuccess.Should().BeTrue();
    }

    private class MockTenantContext : ITenantContext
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
