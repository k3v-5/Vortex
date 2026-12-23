using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Xunit;
using FluentAssertions;
using Vortex.Application.Dtos;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Services;

namespace Vortex.Tests.Features;

public class SpecializedPayrollBonusAndPtuTests : SpecializedPayrollTestBase
{
    [Fact]
    public async Task GetDashboardKpiSummaryAsync_ShouldSeedAndReturnValidMetrics()
    {
        using var db = CreateInMemoryDbContext(Guid.NewGuid().ToString());
        var service = new SpecializedPayrollService(db, GetPolicies());

        var result = await service.GetDashboardKpiSummaryAsync(1);

        result.IsSuccess.Should().BeTrue();
        var kpis = result.Value;
        kpis.TotalEmployeesEligibleForBonus.Should().BeGreaterThan(0);
        kpis.TotalGrossBonusFiscalAmount.Should().BeGreaterThan(0);
        kpis.TotalEmployeesEligibleForPtu.Should().BeGreaterThan(0);
        kpis.TotalDistributedPtuAmount.Should().BeGreaterThan(0);
        kpis.ActiveAlimonyOrdersCount.Should().Be(2);
        kpis.ActiveFonacotCreditsCount.Should().Be(3);
        kpis.MonthlyStateTaxTotalPayable.Should().BeGreaterThan(0);
    }

    [Fact]
    public async Task GetYearEndBonusRecordsAsync_ShouldReturnCalculatedBonuses()
    {
        using var db = CreateInMemoryDbContext(Guid.NewGuid().ToString());
        var service = new SpecializedPayrollService(db, GetPolicies());

        var result = await service.GetYearEndBonusRecordsAsync(1, 2026);

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeEmpty();
        result.Value.Should().Contain(b => b.EmployeeNumber == "OP-101");
        var op101 = result.Value.First(b => b.EmployeeNumber == "OP-101");
        op101.StatutoryBonusDays.Should().Be(15);
        op101.GrossBonusAmountFiscal.Should().Be(15 * 850.00m);
    }

    [Fact]
    public async Task CalculateYearEndBonusBatchAsync_UnderCompany2_ShouldApplyContractual30Days()
    {
        using var db = CreateInMemoryDbContext(Guid.NewGuid().ToString(), 2);
        var service = new SpecializedPayrollService(db, GetPolicies());

        var result = await service.CalculateYearEndBonusBatchAsync(2, new CalculateYearEndBonusRequest(2026, null, null, "Cálculo Especializado 30 días"), "TEST_USER");

        result.IsSuccess.Should().BeTrue();
        var op101 = result.Value.First(b => b.EmployeeNumber == "OP-101");
        op101.StatutoryBonusDays.Should().Be(30);
        op101.GrossBonusAmountFiscal.Should().Be(30 * 850.00m);
    }

    [Fact]
    public async Task AdjustYearEndBonusRecordAsync_ShouldRecalculateProportionalDaysAndTotals()
    {
        using var db = CreateInMemoryDbContext(Guid.NewGuid().ToString());
        var service = new SpecializedPayrollService(db, GetPolicies());
        var initial = await service.GetYearEndBonusRecordsAsync(1, 2026);
        var firstRecord = initial.Value.First();

        var adjustResult = await service.AdjustYearEndBonusRecordAsync(1, new AdjustYearEndBonusRecordRequest(
            RecordId: firstRecord.Id,
            DaysWorkedInYear: 182,
            DailySalary: firstRecord.DailySalary,
            NonFiscalBonusAmount: 2000.00m,
            Reason: "Ingreso a mitad de ejercicio"
        ), "HR_SUPERVISOR");

        adjustResult.IsSuccess.Should().BeTrue();
        adjustResult.Value.DaysWorkedInYear.Should().Be(182);
        adjustResult.Value.ProportionalBonusDays.Should().BeLessThan(firstRecord.StatutoryBonusDays);
        adjustResult.Value.NonFiscalBonusAmount.Should().Be(2000.00m);
    }

    [Fact]
    public async Task DisburseYearEndBonusBatchAsync_Company2_WithoutToken_ShouldFailSoxPolicy()
    {
        using var db = CreateInMemoryDbContext(Guid.NewGuid().ToString(), 2);
        var service = new SpecializedPayrollService(db, GetPolicies());
        await service.GetYearEndBonusRecordsAsync(2, 2026);

        var result = await service.DisburseYearEndBonusBatchAsync(2, new DisburseYearEndBonusBatchRequest(
            FiscalYear: 2026,
            RecordIds: new List<int>(),
            PaymentMethod: "SPEI",
            ApprovalToken: null
        ), "TREASURER");

        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Contain("token de autorización");
    }

    [Fact]
    public async Task DisburseYearEndBonusBatchAsync_Company2_WithToken_ShouldSucceedAndRecordAuditLog()
    {
        using var db = CreateInMemoryDbContext(Guid.NewGuid().ToString(), 2);
        var service = new SpecializedPayrollService(db, GetPolicies());
        await service.GetYearEndBonusRecordsAsync(2, 2026);

        var result = await service.DisburseYearEndBonusBatchAsync(2, new DisburseYearEndBonusBatchRequest(
            FiscalYear: 2026,
            RecordIds: new List<int>(),
            PaymentMethod: "SPEI",
            ApprovalToken: "TOKEN_AUTH_HMAC_VTX"
        ), "TREASURER");

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().BeGreaterThan(0);

        var audit = await db.SpecializedPayrollAuditLogs.FirstOrDefaultAsync(a => a.EventCategory == "AGUINALDO_DISPERSION");
        audit.Should().NotBeNull();
        audit!.CryptographicProof.Should().NotBeNullOrEmpty();
    }

    [Fact]
    public void PtuCalculation_ShouldApplyConstitutionalCapCorrectly()
    {
        var policy = new SpecializedPayrollDefaultPolicy();
        decimal rawPtu = 150000.00m;
        decimal monthlySalary = 25000.00m;
        decimal priorThreeYearsAvg = 60000.00m;

        var cappedPtu = policy.CalculateCappedPtu(rawPtu, monthlySalary, priorThreeYearsAvg);

        cappedPtu.Should().Be(75000.00m);
    }

    [Fact]
    public void PtuCalculation_WhenThreeYearAverageIsHigher_ShouldApplyAverageCap()
    {
        var policy = new SpecializedPayrollDefaultPolicy();
        decimal rawPtu = 150000.00m;
        decimal monthlySalary = 20000.00m;
        decimal priorThreeYearsAvg = 85000.00m;

        var cappedPtu = policy.CalculateCappedPtu(rawPtu, monthlySalary, priorThreeYearsAvg);

        cappedPtu.Should().Be(85000.00m);
    }

    [Fact]
    public async Task DisbursePtuBatchAsync_Company2_WithoutToken_ShouldFail()
    {
        using var db = CreateInMemoryDbContext(Guid.NewGuid().ToString(), 2);
        var service = new SpecializedPayrollService(db, GetPolicies());
        await service.GetPtuRecordsAsync(2, 2025);

        var result = await service.DisbursePtuBatchAsync(2, new DisbursePtuBatchRequest(
            FiscalYear: 2025,
            RecordIds: new List<int>(),
            ApprovalToken: null
        ), "TREASURER");

        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Contain("token de autorización");
    }

    [Fact]
    public async Task DisbursePtuBatchAsync_Company2_WithToken_ShouldSucceed()
    {
        using var db = CreateInMemoryDbContext(Guid.NewGuid().ToString(), 2);
        var service = new SpecializedPayrollService(db, GetPolicies());
        await service.GetPtuRecordsAsync(2, 2025);

        var result = await service.DisbursePtuBatchAsync(2, new DisbursePtuBatchRequest(
            FiscalYear: 2025,
            RecordIds: new List<int>(),
            ApprovalToken: "TOKEN_AUTH_HMAC_VTX"
        ), "TREASURER");

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().BeGreaterThan(0);
    }
}
