using System;
using System.Threading.Tasks;
using FluentAssertions;
using Vortex.Application.Features.Payroll;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Xunit;

namespace Vortex.Tests.Features;

public class PayrollEngineCalculationTests : PayrollEngineTestBase
{
    [Fact]
    public void DefaultPolicy_CalculateIntegrationFactor_ShouldMatchLFTStandard()
    {
        var factor = DefaultPolicy.CalculateIntegrationFactor(1);
        factor.Should().Be(1.0493m);

        var factor3 = DefaultPolicy.CalculateIntegrationFactor(3);
        factor3.Should().Be(1.0521m);
    }

    [Fact]
    public void StrictProfilePolicy_CalculateIntegrationFactor_ShouldIncludeSuperiorBenefits()
    {
        var factor = SpecializedPolicy.CalculateIntegrationFactor(1);
        factor.Should().Be(1.1014m);
        factor.Should().BeGreaterThan(DefaultPolicy.CalculateIntegrationFactor(1));
    }

    [Fact]
    public void CalculateSbc_CapAt25Umas_ShouldNeverExceedMaxLegalLimit()
    {
        decimal highDailySalary = 5000m;
        decimal maxLegalSbc = DefaultPolicy.DailyUmaValue * 25.0m;

        decimal sbc = DefaultPolicy.CalculateSbc(highDailySalary, 5);

        sbc.Should().Be(maxLegalSbc);
    }

    [Fact]
    public void CalculateProgressiveIsr_And_Subsidy_ShouldCalculateAccurateTax()
    {
        decimal isr = DefaultPolicy.CalculateProgressiveIsr(15000m, PayrollPeriodType.Quincenal);
        isr.Should().BeGreaterThan(0m);

        decimal subsidy = DefaultPolicy.CalculateEmploymentSubsidy(15000m, PayrollPeriodType.Quincenal);
        subsidy.Should().Be(0m);

        decimal lowEarnerSubsidy = DefaultPolicy.CalculateEmploymentSubsidy(3500m, PayrollPeriodType.Quincenal);
        lowEarnerSubsidy.Should().BeGreaterThan(0m);
    }

    [Fact]
    public void CalculateImss_EmployeeAndEmployer_ShouldReflectStandardRates()
    {
        decimal sbc = 600m;
        int days = 15;

        decimal employeeImss = DefaultPolicy.CalculateEmployeeImss(sbc, days);
        decimal employerImss = DefaultPolicy.CalculateEmployerImss(sbc, days);

        employeeImss.Should().BeGreaterThan(0m);
        employerImss.Should().BeGreaterThan(employeeImss);
    }

    [Fact]
    public async Task SimulateGrossNet_BinarySearch_ShouldConvergeAccurately()
    {
        var (_, service, _) = CreateTestEnvironment(1);

        var request = new PayrollEngineGrossNetSimulationRequest(
            TargetAmount: 12000m,
            IsNetTarget: true,
            PeriodType: PayrollPeriodType.Quincenal,
            YearsSeniority: 2
        );

        var simResult = await service.CalculateGrossNetAsync(request);

        simResult.IsSuccess.Should().BeTrue();
        simResult.Value.Should().NotBeNull();
        simResult.Value.GrossSalary.Should().BeGreaterThan(request.TargetAmount);
        simResult.Value.NetSalary.Should().BeApproximately(request.TargetAmount, 5.0m);
        simResult.Value.IsrWithheld.Should().BeGreaterThan(0m);
        simResult.Value.EmployeeImss.Should().BeGreaterThan(0m);
    }

    [Fact]
    public async Task FluentValidators_ShouldValidateInputsDefensively()
    {
        var validatorPeriod = new CreatePayrollEnginePeriodRequestValidator();
        var invalidPeriod = new CreatePayrollEnginePeriodRequest(
            PeriodCode: "",
            FiscalYear: 2020,
            PeriodNumber: 0,
            PeriodType: PayrollPeriodType.Quincenal,
            StartDateUtc: new DateTime(2026, 2, 15),
            EndDateUtc: new DateTime(2026, 2, 1),
            PaymentDateUtc: new DateTime(2026, 2, 1),
            Notes: ""
        );
        var resultPeriod = await validatorPeriod.ValidateAsync(invalidPeriod);
        resultPeriod.IsValid.Should().BeFalse();
        resultPeriod.Errors.Should().Contain(e => e.PropertyName == "PeriodCode");
        resultPeriod.Errors.Should().Contain(e => e.PropertyName == "EndDateUtc");

        var validatorReceipt = new CalculatePayrollEngineReceiptRequestValidator();
        var invalidReceipt = new CalculatePayrollEngineReceiptRequest(
            PayrollPeriodId: 0,
            EmployeeId: 0,
            EmployeeNumber: "",
            EmployeeName: "",
            EmployeeRfc: "INVALID-RFC",
            EmployeeCurp: "INVALID-CURP",
            EmployeeNss: "",
            JobPosition: "",
            Department: "",
            DailySalary: -100m,
            YearsSeniority: -1,
            DaysWorked: 0,
            BankName: "",
            BankClabe: "123",
            AdditionalBonuses: -10m,
            OvertimePay: -5m,
            AdditionalDeductions: -20m
        );
        var resultReceipt = await validatorReceipt.ValidateAsync(invalidReceipt);
        resultReceipt.IsValid.Should().BeFalse();
        resultReceipt.Errors.Should().Contain(e => e.PropertyName == "EmployeeRfc");
        resultReceipt.Errors.Should().Contain(e => e.PropertyName == "DailySalary");
    }
}
