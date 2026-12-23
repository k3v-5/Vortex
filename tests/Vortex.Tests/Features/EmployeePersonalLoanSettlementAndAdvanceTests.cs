using System;
using System.Threading.Tasks;
using FluentAssertions;
using Vortex.Application.Dtos;
using Vortex.Domain.Entities;
using Xunit;

namespace Vortex.Tests.Features;

public class EmployeePersonalLoanSettlementAndAdvanceTests : EmployeePersonalLoanTestBase
{
    [Fact]
    public async Task RecordInstallmentPaymentAsync_ShouldReduceBalance_AndLiquidateWhenZero()
    {
        var conv = await _service.CreateLoanAgreementTypeAsync(new CreateLoanAgreementTypeDto(
            CompanyId: 1,
            Code: "PREST-PAY",
            ConceptName: "Préstamo Para Pagos",
            Description: "Abonos",
            MaxAmount: 10000.00m,
            MaxInstallments: 2,
            DefaultAnnualInterestRatePercentage: 0.0m,
            DeductionFrequency: LoanDeductionFrequency.Quincenal,
            RequiresGuarantor: false,
            IsFiscalDeductible: true,
            AccountingExpenseAccountId: "1105-01-005"
        ));

        var loan = await _service.CreateLoanRequestAsync(new CreatePersonalLoanRequestDto(
            CompanyId: 1,
            EmployeeId: 104,
            EmployeeFullName: "Mario Mendoza Ruiz",
            EmployeeRfc: "MERM910214K11",
            EmployeePosition: "Operador",
            EmployeeDailySalary: 620.00m,
            LoanAgreementTypeId: conv.Value.Id,
            PrincipalAmount: 2000.00m,
            TotalInstallments: 2,
            DeductionFrequency: LoanDeductionFrequency.Quincenal,
            StartDateUtc: DateTime.UtcNow.AddDays(2),
            PurposeNotes: "Abonos prueba",
            CreatedBy: "TEST_USER"
        ));

        var installments = await _service.GetLoanInstallmentsAsync(loan.Value.Id);
        installments.Value.Should().HaveCount(2);

        var pay1 = await _service.CreateInstallmentPaymentAsync(new RecordInstallmentPaymentDto(
            InstallmentId: installments.Value[0].Id,
            PaymentAmount: 1000.00m,
            PayrollFolio: "NOM-2026-Q01",
            Notes: "Primer abono",
            RecordedBy: "PAYROLL_SYS"
        ));

        pay1.IsSuccess.Should().BeTrue();
        pay1.Value.Status.Should().Be(InstallmentStatus.Pagado);
        pay1.Value.RemainingBalance.Should().Be(0.0m);

        var loanAfterPay1 = await _service.GetLoanByIdAsync(loan.Value.Id);
        loanAfterPay1.Value.TotalAmountRepaid.Should().Be(1000.00m);
        loanAfterPay1.Value.OutstandingBalance.Should().Be(1000.00m);
        loanAfterPay1.Value.Status.Should().Be(PersonalLoanStatus.Solicitado);

        var pay2 = await _service.CreateInstallmentPaymentAsync(new RecordInstallmentPaymentDto(
            InstallmentId: installments.Value[1].Id,
            PaymentAmount: 1000.00m,
            PayrollFolio: "NOM-2026-Q02",
            Notes: "Segundo abono y liquidación",
            RecordedBy: "PAYROLL_SYS"
        ));

        pay2.IsSuccess.Should().BeTrue();
        pay2.Value.Status.Should().Be(InstallmentStatus.Pagado);

        var loanAfterPay2 = await _service.GetLoanByIdAsync(loan.Value.Id);
        loanAfterPay2.Value.TotalAmountRepaid.Should().Be(2000.00m);
        loanAfterPay2.Value.OutstandingBalance.Should().Be(0.0m);
        loanAfterPay2.Value.Status.Should().Be(PersonalLoanStatus.Liquidado);
    }

    [Fact]
    public async Task SalaryAdvance_And_Settlement_ShouldGenerateFolios_AndDigitalHashes()
    {
        var advResult = await _service.CreateSalaryAdvanceAsync(new CreateSalaryAdvanceDto(
            CompanyId: 1,
            EmployeeId: 105,
            EmployeeFullName: "Alejandro Valenzuela Paz",
            EmployeePosition: "Operador de Patio",
            EmployeeDailySalary: 550.00m,
            AdvanceAmount: 2500.00m,
            AdvanceType: "EmergenciaPersonal",
            Reason: "Reparación de electrodoméstico urgente",
            ScheduledDeductionPayrollDateUtc: DateTime.UtcNow.AddDays(7),
            CreatedBy: "TEST_USER"
        ));

        advResult.IsSuccess.Should().BeTrue();
        advResult.Value.Folio.Should().StartWith("ANT-");
        advResult.Value.Status.Should().Be(SalaryAdvanceStatus.Solicitado);

        var approvedAdv = await _service.ApproveSalaryAdvanceAsync(new ApproveSalaryAdvanceDto(
            AdvanceId: advResult.Value.Id,
            ApproverUserId: "SUPERVISOR_E1",
            ApproverRole: "Jefe de Patio"
        ));

        approvedAdv.IsSuccess.Should().BeTrue();
        approvedAdv.Value.Status.Should().Be(SalaryAdvanceStatus.Autorizado);
        approvedAdv.Value.DigitalSignatureHash.Should().NotBeNullOrEmpty();

        var conv = await _service.CreateLoanAgreementTypeAsync(new CreateLoanAgreementTypeDto(
            CompanyId: 1,
            Code: "PREST-LIQ",
            ConceptName: "Convenio Liquidable",
            Description: "Finiquito",
            MaxAmount: 15000.00m,
            MaxInstallments: 5,
            DefaultAnnualInterestRatePercentage: 0.0m,
            DeductionFrequency: LoanDeductionFrequency.Quincenal,
            RequiresGuarantor: false,
            IsFiscalDeductible: true,
            AccountingExpenseAccountId: "1105-01-006"
        ));

        var loan = await _service.CreateLoanRequestAsync(new CreatePersonalLoanRequestDto(
            CompanyId: 1,
            EmployeeId: 105,
            EmployeeFullName: "Alejandro Valenzuela Paz",
            EmployeeRfc: "VTXA920311TY6",
            EmployeePosition: "Operador de Patio",
            EmployeeDailySalary: 550.00m,
            LoanAgreementTypeId: conv.Value.Id,
            PrincipalAmount: 5000.00m,
            TotalInstallments: 5,
            DeductionFrequency: LoanDeductionFrequency.Quincenal,
            StartDateUtc: DateTime.UtcNow.AddDays(2),
            PurposeNotes: "Préstamo antes de finiquito",
            CreatedBy: "TEST_USER"
        ));

        var settlement = await _service.ProcessSettlementAsync(new ExecuteLoanSettlementDto(
            LoanId: loan.Value.Id,
            DiscountOrForgivenAmount: 500.00m,
            PaymentMethod: "DescuentoFiniquito",
            BankReference: "FIN-2026-009",
            SettlementNotes: "Condonación $500 por pronta liquidación en baja acordada",
            ExecutedBy: "FINIQUITOS_RRHH"
        ));

        settlement.IsSuccess.Should().BeTrue();
        settlement.Value.Folio.Should().StartWith("LIQ-PREST-");
        settlement.Value.RemainingBalanceAtSettlement.Should().Be(5000.00m);
        settlement.Value.DiscountOrForgivenAmount.Should().Be(500.00m);
        settlement.Value.FinalAmountPaid.Should().Be(4500.00m);
        settlement.Value.ReceiptSignedHash.Should().NotBeNullOrEmpty();

        var loanSettled = await _service.GetLoanByIdAsync(loan.Value.Id);
        loanSettled.Value.Status.Should().Be(PersonalLoanStatus.Liquidado);
        loanSettled.Value.OutstandingBalance.Should().Be(0.0m);
    }
}
