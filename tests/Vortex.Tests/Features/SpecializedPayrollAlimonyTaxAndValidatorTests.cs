using System;
using System.Linq;
using System.Threading.Tasks;
using Xunit;
using FluentAssertions;
using Vortex.Application.Dtos;
using Vortex.Application.Validators;
using Vortex.Infrastructure.Services;

namespace Vortex.Tests.Features;

public class SpecializedPayrollAlimonyTaxAndValidatorTests : SpecializedPayrollTestBase
{
    [Fact]
    public async Task RegisterCourtOrderedAlimonyAsync_ShouldAddActiveOrder()
    {
        using var db = CreateInMemoryDbContext(Guid.NewGuid().ToString());
        var service = new SpecializedPayrollService(db, GetPolicies());

        var req = new RegisterCourtOrderedAlimonyRequest(
            EmployeeId: 105,
            CourtOrderNumber: "OF-FAM-9988-2026",
            FamilyCourtName: "Juzgado 1ro de lo Familiar Monterrey",
            BeneficiaryName: "Lucía Fernández Martínez",
            DiscountType: "PORCENTAJE",
            DiscountPercentage: 35.00m,
            FixedDiscountAmount: 0.00m,
            ApplyToOrdinaries: true,
            ApplyToBonusAndPtu: true,
            PayInCash: false,
            BeneficiaryBankName: "Santander México",
            BeneficiaryAccountNumber: "1234567890",
            BeneficiaryClabe: "014580001234567890",
            Observations: "Pensión del 35% por sentencia definitiva.",
            ApprovalToken: null
        );

        var result = await service.CreateCourtOrderedAlimonyAsync(1, req, "LEGAL_OFFICER");

        result.IsSuccess.Should().BeTrue();
        result.Value.BeneficiaryName.Should().Be("Lucía Fernández Martínez");
        result.Value.DiscountPercentage.Should().Be(35.00m);
        result.Value.Status.Should().Be("ACTIVO");
    }

    [Fact]
    public async Task UpdateCourtOrderedAlimonyStatusAsync_ShouldUpdateStatus()
    {
        using var db = CreateInMemoryDbContext(Guid.NewGuid().ToString());
        var service = new SpecializedPayrollService(db, GetPolicies());
        var list = await service.GetCourtOrderedAlimoniesAsync(1);
        var first = list.Value.First();

        var updateResult = await service.UpdateCourtOrderedAlimonyStatusAsync(1, new UpdateCourtOrderedAlimonyStatusRequest(
            AlimonyId: first.Id,
            Status: "SUSPENDIDO",
            Reason: "Acuerdo de suspensión temporal emitido por juzgado",
            ApprovalToken: null
        ), "LEGAL_OFFICER");

        updateResult.IsSuccess.Should().BeTrue();
        updateResult.Value.Status.Should().Be("SUSPENDIDO");
    }

    [Fact]
    public async Task RegisterFonacotCreditAsync_ShouldCreateActiveCreditRecord()
    {
        using var db = CreateInMemoryDbContext(Guid.NewGuid().ToString());
        var service = new SpecializedPayrollService(db, GetPolicies());

        var req = new RegisterFonacotCreditRequest(
            EmployeeId: 110,
            CreditNumber: "FON-665544",
            MonthlyRetentionAmount: 1800.00m,
            TotalCreditAmount: 40000.00m,
            TotalTermsMonths: 24,
            Remarks: "Crédito automotriz FONACOT"
        );

        var result = await service.CreateFonacotCreditAsync(1, req, "PAYROLL_ADMIN");

        result.IsSuccess.Should().BeTrue();
        result.Value.CreditNumber.Should().Be("FON-665544");
        result.Value.PeriodRetentionAmount.Should().Be(450.00m);
        result.Value.OutstandingBalance.Should().Be(40000.00m);
    }

    [Fact]
    public async Task ImportFonacotLayoutBatchAsync_ShouldDetectDiscrepanciesCorrectly()
    {
        using var db = CreateInMemoryDbContext(Guid.NewGuid().ToString());
        var service = new SpecializedPayrollService(db, GetPolicies());

        var req = new ImportFonacotLayoutBatchRequest(
            Year: 2026,
            Month: 11,
            FileName: "Emision_Fonacot_Nov2026.txt",
            TotalBilledByFonacot: 5000.00m,
            TotalCreditsCount: 5
        );

        var result = await service.ImportFonacotLayoutBatchAsync(1, req, "PAYROLL_ADMIN");

        result.IsSuccess.Should().BeTrue();
        result.Value.DiscrepancyStatus.Should().Be("CON_DIFERENCIAS");
        result.Value.DiscrepancyAmount.Should().BeGreaterThan(0);
    }

    [Fact]
    public async Task UpsertStateTaxRateAsync_ShouldCalculateMonthlyTaxPayable()
    {
        using var db = CreateInMemoryDbContext(Guid.NewGuid().ToString());
        var service = new SpecializedPayrollService(db, GetPolicies());

        var req = new UpsertStatePayrollTaxRateRequest(
            StateCode: "PUE",
            StateName: "Puebla",
            TaxRatePercentage: 3.00m,
            AppliesToBonuses: true,
            AppliesToOvertime: true,
            AppliesToFoodVouchersExempt: false,
            MonthlyEstimatedBase: 2000000.00m
        );

        var result = await service.UpdateStateTaxRateAsync(1, req, "TAX_ADMIN");

        result.IsSuccess.Should().BeTrue();
        result.Value.StateCode.Should().Be("PUE");
        result.Value.MonthlyTaxPayable.Should().Be(60000.00m);
    }

    [Fact]
    public async Task CreatePayrollProvisionRuleAsync_ShouldRegisterRule()
    {
        using var db = CreateInMemoryDbContext(Guid.NewGuid().ToString());
        var service = new SpecializedPayrollService(db, GetPolicies());

        var req = new CreatePayrollProvisionRuleRequest(
            ProvisionCode: "PROV_FONDO_AHORRO",
            Name: "Provisión Fondo de Ahorro Empresa",
            Description: "Aportación patronal mensual del 8% de fondo de ahorro",
            MonthlyAccrualPercentage: 8.00m,
            AccountingAccountCode: "501-02-005",
            LiabilityAccountCode: "205-01-005",
            DepartmentScope: "TODOS",
            AutoGenerateMonthlyLedgerPolicy: true
        );

        var result = await service.CreatePayrollProvisionRuleAsync(1, req, "ACCOUNTANT");

        result.IsSuccess.Should().BeTrue();
        result.Value.ProvisionCode.Should().Be("PROV_FONDO_AHORRO");
        result.Value.MonthlyAccrualPercentage.Should().Be(8.00m);
    }

    [Fact]
    public void CalculateYearEndBonusRequestValidator_WithInvalidYear_ShouldHaveError()
    {
        var validator = new CalculateYearEndBonusRequestValidator();
        var result = validator.Validate(new CalculateYearEndBonusRequest(1990, null, null, null));
        result.IsValid.Should().BeFalse();
    }

    [Fact]
    public void RegisterCourtOrderedAlimonyRequestValidator_WithInvalidPercentage_ShouldHaveError()
    {
        var validator = new RegisterCourtOrderedAlimonyRequestValidator();
        var req = new RegisterCourtOrderedAlimonyRequest(
            EmployeeId: 1,
            CourtOrderNumber: "OF-1",
            FamilyCourtName: "Juzgado",
            BeneficiaryName: "Beneficiaria",
            DiscountType: "PORCENTAJE",
            DiscountPercentage: 85.00m,
            FixedDiscountAmount: 0,
            ApplyToOrdinaries: true,
            ApplyToBonusAndPtu: true,
            PayInCash: false,
            BeneficiaryBankName: "Banco",
            BeneficiaryAccountNumber: "123",
            BeneficiaryClabe: "123",
            Observations: null,
            ApprovalToken: null
        );

        var result = validator.Validate(req);
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == "DiscountPercentage");
    }

    [Fact]
    public void UpsertStatePayrollTaxRateRequestValidator_WithInvalidTaxRate_ShouldHaveError()
    {
        var validator = new UpsertStatePayrollTaxRateRequestValidator();
        var req = new UpsertStatePayrollTaxRateRequest("NL", "Nuevo León", 15.00m, true, true, false, 1000000);
        var result = validator.Validate(req);
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == "TaxRatePercentage");
    }
}
