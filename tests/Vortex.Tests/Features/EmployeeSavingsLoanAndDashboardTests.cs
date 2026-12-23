using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using FluentValidation;
using FluentAssertions;
using Xunit;
using Vortex.Application.Dtos;
using Vortex.Domain.Entities;

namespace Vortex.Tests.Features;

public class EmployeeSavingsLoanAndDashboardTests : EmployeeSavingsTestBase
{
    [Fact]
    public async Task RegisterContribution_ShouldUpdateAccumulatedSavings()
    {
        var (context, service) = CreateTestContext(1);

        var cycle = new SavingsFundCycle
        {
            CompanyId = 1,
            CycleCode = "CYC-2026",
            CycleName = "Ciclo 2026",
            StartDateUtc = DateTime.UtcNow,
            EndDateUtc = DateTime.UtcNow.AddMonths(11),
            SettlementDateUtc = DateTime.UtcNow.AddMonths(12),
            MaxMonthlySavingsAmount = 10000m,
            Status = "ACTIVO"
        };
        context.SavingsFundCycles.Add(cycle);
        await context.SaveChangesAsync();

        var account = new EmployeeSavingsAccount
        {
            CompanyId = 1,
            SavingsCycleId = cycle.Id,
            EmployeeId = 5,
            EmployeeFullName = "Guillermo Rivas",
            EmployeeRfc = "RIVG820510ABC",
            AccountNumber = "CTA-AHORRO-2026-0005",
            EnrollmentDateUtc = DateTime.UtcNow,
            SavingsDeductionType = "MONTO_FIJO",
            ScheduledDeductionAmount = 1000m,
            TotalAccumulatedSavings = 5000.00m,
            Status = "ACTIVO"
        };
        context.EmployeeSavingsAccounts.Add(account);
        await context.SaveChangesAsync();

        var dto = new CreateSavingsContributionDto(
            SavingsAccountId: account.Id,
            EmployeeId: 5,
            ContributionType: "ORDINARIA_NOMINA",
            ContributionAmount: 2000.00m,
            PaymentModule: "NOMINA",
            PayrollReceiptFolio: "NOM-2026-19",
            SettlementFolio: null,
            Notes: "Retención quincenal nómina"
        );

        var result = await service.CreateContributionAsync(dto, 1);

        result.ContributionAmount.Should().Be(2000.00m);
        result.ContributionFolio.Should().StartWith("APOR-");

        var updatedAccount = await context.EmployeeSavingsAccounts.FindAsync(account.Id);
        updatedAccount!.TotalAccumulatedSavings.Should().Be(7000.00m);
    }

    [Fact]
    public async Task RequestLoan_ExceedingRatio_ShouldThrowInvalidOperationException()
    {
        var (context, service) = CreateTestContext(1); 

        var account = new EmployeeSavingsAccount
        {
            CompanyId = 1,
            SavingsCycleId = 1,
            EmployeeId = 7,
            EmployeeFullName = "Rodrigo Salinas",
            EmployeeRfc = "SALR850101XYZ",
            AccountNumber = "CTA-AHORRO-2026-0007",
            EnrollmentDateUtc = DateTime.UtcNow,
            SavingsDeductionType = "MONTO_FIJO",
            ScheduledDeductionAmount = 1000m,
            TotalAccumulatedSavings = 4000.00m, 
            CurrentOutstandingLoanBalance = 0m,
            Status = "ACTIVO"
        };
        context.EmployeeSavingsAccounts.Add(account);
        await context.SaveChangesAsync();

        var dto = new RequestSavingsLoanDto(
            SavingsAccountId: account.Id,
            EmployeeId: 7,
            EmployeeFullName: "Rodrigo Salinas",
            PrincipalAmount: 15000.00m, 
            TermInstallmentsCount: 24,
            DeductionPeriodicity: "QUINCENAL",
            LoanType: "ORDINARIO",
            Notes: "Solicitud préstamo personal"
        );

        var act = () => service.RequestLoanAsync(dto, 1);
        await act.Should().ThrowAsync<InvalidOperationException>()
            .WithMessage("*supera el máximo permitido*");
    }

    [Fact]
    public async Task RequestLoan_ValidAmount_ShouldCalculateInterestAndInstallments()
    {
        var (context, service) = CreateTestContext(1); 

        var cycle = new SavingsFundCycle
        {
            CompanyId = 1,
            CycleCode = "CYC-2026",
            CycleName = "Ciclo 2026",
            StartDateUtc = DateTime.UtcNow,
            EndDateUtc = DateTime.UtcNow.AddMonths(11),
            SettlementDateUtc = DateTime.UtcNow.AddMonths(12),
            AnnualLoanInterestRatePercentage = 12.00m,
            MaxMonthlySavingsAmount = 10000m,
            Status = "ACTIVO"
        };
        context.SavingsFundCycles.Add(cycle);
        await context.SaveChangesAsync();

        var account = new EmployeeSavingsAccount
        {
            CompanyId = 1,
            SavingsCycleId = cycle.Id,
            EmployeeId = 8,
            EmployeeFullName = "Diana Navarro",
            EmployeeRfc = "NAVD900101ABC",
            AccountNumber = "CTA-AHORRO-2026-0008",
            EnrollmentDateUtc = DateTime.UtcNow,
            SavingsDeductionType = "MONTO_FIJO",
            ScheduledDeductionAmount = 1000m,
            TotalAccumulatedSavings = 10000.00m, 
            CurrentOutstandingLoanBalance = 0m,
            Status = "ACTIVO"
        };
        context.EmployeeSavingsAccounts.Add(account);
        await context.SaveChangesAsync();

        var dto = new RequestSavingsLoanDto(
            SavingsAccountId: account.Id,
            EmployeeId: 8,
            EmployeeFullName: "Diana Navarro",
            PrincipalAmount: 10000.00m,
            TermInstallmentsCount: 24,
            DeductionPeriodicity: "QUINCENAL",
            LoanType: "ORDINARIO",
            Notes: "Préstamo escolar"
        );

        var result = await service.RequestLoanAsync(dto, 1);

        result.PrincipalAmount.Should().Be(10000.00m);
        result.InterestRatePercentage.Should().Be(12.00m);
        result.TotalInterestAmount.Should().Be(1200.00m);
        result.TotalAmountPayable.Should().Be(11200.00m);
        result.TermInstallmentsCount.Should().Be(24);
        result.InstallmentAmount.Should().BeApproximately(466.67m, 0.05m);
        result.Status.Should().Be("SOLICITADO");
    }

    [Fact]
    public async Task AuthorizeLoan_ShouldAccumulateSignaturesAndAdvanceStatus()
    {
        var (context, service) = CreateTestContext(2); 

        var cycle = new SavingsFundCycle
        {
            CompanyId = 2,
            CycleCode = "CYC-2026-SPEC",
            CycleName = "Ciclo 2026 Especializado",
            StartDateUtc = DateTime.UtcNow,
            EndDateUtc = DateTime.UtcNow.AddMonths(11),
            SettlementDateUtc = DateTime.UtcNow.AddMonths(12),
            AnnualLoanInterestRatePercentage = 6.00m,
            MaxMonthlySavingsAmount = 15000m,
            Status = "ACTIVO"
        };
        context.SavingsFundCycles.Add(cycle);
        await context.SaveChangesAsync();

        var account = new EmployeeSavingsAccount
        {
            CompanyId = 2,
            SavingsCycleId = cycle.Id,
            EmployeeId = 9,
            EmployeeFullName = "Víctor Cruz",
            EmployeeRfc = "CRUV850101XYZ",
            AccountNumber = "CTA-AHORRO-2026-0009",
            EnrollmentDateUtc = DateTime.UtcNow,
            SavingsDeductionType = "MONTO_FIJO",
            ScheduledDeductionAmount = 1000m,
            TotalAccumulatedSavings = 15000.00m,
            CurrentOutstandingLoanBalance = 0m,
            Status = "ACTIVO"
        };
        context.EmployeeSavingsAccounts.Add(account);
        await context.SaveChangesAsync();

        var applyDto = new RequestSavingsLoanDto(
            SavingsAccountId: account.Id,
            EmployeeId: 9,
            EmployeeFullName: "Víctor Cruz",
            PrincipalAmount: 20000.00m,
            TermInstallmentsCount: 24,
            DeductionPeriodicity: "QUINCENAL",
            LoanType: "ORDINARIO",
            Notes: "Préstamo vivienda"
        );
        var loan = await service.RequestLoanAsync(applyDto, 2);
        loan.Status.Should().Be("SOLICITADO");

        var sig1 = await service.AuthorizeLoanAsync(
            loan.Id,
            new AuthorizeSavingsLoanDto("PRESIDENTE", "USER_PRES", "APROBADO", null),
            2);
        sig1.PresidentApprovalUserId.Should().Be("USER_PRES");
        sig1.Status.Should().Be("SOLICITADO"); 

        var sig2 = await service.AuthorizeLoanAsync(
            loan.Id,
            new AuthorizeSavingsLoanDto("TESORERO", "USER_TESO", "APROBADO", null),
            2);
        sig2.TreasurerApprovalUserId.Should().Be("USER_TESO");
        sig2.Status.Should().Be("SOLICITADO");

        var sig3 = await service.AuthorizeLoanAsync(
            loan.Id,
            new AuthorizeSavingsLoanDto("COMISARIO", "USER_COMI", "APROBADO", null),
            2);
        sig3.CommissionerApprovalUserId.Should().Be("USER_COMI");
        sig3.Status.Should().Be("AUTORIZADO_COMITE");
    }

    [Fact]
    public async Task DisburseAndRecordPayment_ShouldUpdateOutstandingBalance()
    {
        var (context, service) = CreateTestContext(1);

        var cycle = new SavingsFundCycle
        {
            CompanyId = 1,
            CycleCode = "CYC-2026",
            CycleName = "Ciclo 2026",
            StartDateUtc = DateTime.UtcNow,
            EndDateUtc = DateTime.UtcNow.AddMonths(11),
            SettlementDateUtc = DateTime.UtcNow.AddMonths(12),
            AnnualLoanInterestRatePercentage = 12.00m,
            MaxMonthlySavingsAmount = 10000m,
            Status = "ACTIVO"
        };
        context.SavingsFundCycles.Add(cycle);
        await context.SaveChangesAsync();

        var account = new EmployeeSavingsAccount
        {
            CompanyId = 1,
            SavingsCycleId = cycle.Id,
            EmployeeId = 12,
            EmployeeFullName = "Marcos Soto",
            EmployeeRfc = "SOTM880101ABC",
            AccountNumber = "CTA-AHORRO-2026-0012",
            EnrollmentDateUtc = DateTime.UtcNow,
            SavingsDeductionType = "MONTO_FIJO",
            ScheduledDeductionAmount = 1000m,
            TotalAccumulatedSavings = 10000.00m,
            CurrentOutstandingLoanBalance = 0m,
            Status = "ACTIVO"
        };
        context.EmployeeSavingsAccounts.Add(account);
        await context.SaveChangesAsync();

        var loan = await service.RequestLoanAsync(
            new RequestSavingsLoanDto(account.Id, 12, "Marcos Soto", 6000.00m, 12, "QUINCENAL", "ORDINARIO", "Préstamo corto"),
            1);

        var authLoan = await service.AuthorizeLoanAsync(
            loan.Id,
            new AuthorizeSavingsLoanDto("PRESIDENTE", "PRES_01", "APROBADO", null),
            1);
        authLoan.Status.Should().Be("AUTORIZADO_COMITE");

        var disburseDto = new DisburseSavingsLoanDto("SPEI_BANCARIO", "SPEI-BANCO-445566");
        var disbursedLoan = await service.DisburseLoanAsync(loan.Id, disburseDto, 1);
        disbursedLoan.Status.Should().Be("DISPERSADO");

        var accountAfterDisburse = await context.EmployeeSavingsAccounts.FindAsync(account.Id);
        accountAfterDisburse!.CurrentOutstandingLoanBalance.Should().Be(disbursedLoan.TotalAmountPayable);

        var payment = await service.RecordLoanPaymentAsync(
            new RecordSavingsLoanPaymentDto(
                SavingsLoanId: loan.Id,
                PrincipalAmount: 500.00m,
                InterestAmount: 30.00m,
                PaymentSource: "DESCUENTO_NOMINA",
                BankDepositReference: null,
                PayrollFolio: "NOM-2026-20",
                SettlementFolio: null,
                Notes: "Abono 1 por nómina"
            ),
            1);

        payment.PaymentFolio.Should().StartWith("ABON-");
        payment.TotalPaymentAmount.Should().Be(530.00m);
        payment.BalanceAfterPayment.Should().Be(disbursedLoan.TotalAmountPayable - 530.00m);

        var loanAfterPayment = await context.SavingsLoans.FindAsync(loan.Id);
        loanAfterPayment!.TotalAmountPaid.Should().Be(530.00m);
        loanAfterPayment.Status.Should().Be("EN_AMORTIZACION");
    }

    [Fact]
    public async Task GetDashboardSummary_ShouldReturnConsistentTotals()
    {
        var (context, service) = CreateTestContext(1);

        var cycle = new SavingsFundCycle
        {
            CompanyId = 1,
            CycleCode = "CYC-2026-KPI",
            CycleName = "Ciclo KPI",
            StartDateUtc = DateTime.UtcNow,
            EndDateUtc = DateTime.UtcNow.AddMonths(11),
            SettlementDateUtc = DateTime.UtcNow.AddMonths(12),
            MaxMonthlySavingsAmount = 10000m,
            Status = "ACTIVO"
        };
        context.SavingsFundCycles.Add(cycle);
        await context.SaveChangesAsync();

        var account = new EmployeeSavingsAccount
        {
            CompanyId = 1,
            SavingsCycleId = cycle.Id,
            EmployeeId = 1,
            EmployeeFullName = "Trabajador KPI",
            EmployeeRfc = "KPIE800101XYZ",
            AccountNumber = "CTA-KPI-01",
            EnrollmentDateUtc = DateTime.UtcNow,
            SavingsDeductionType = "MONTO_FIJO",
            ScheduledDeductionAmount = 1000m,
            TotalAccumulatedSavings = 20000.00m,
            TotalAccumulatedInterest = 1500.00m,
            CurrentOutstandingLoanBalance = 5000.00m,
            Status = "ACTIVO"
        };
        context.EmployeeSavingsAccounts.Add(account);

        var loan = new SavingsLoan
        {
            CompanyId = 1,
            SavingsAccountId = 1,
            EmployeeId = 1,
            EmployeeFullName = "Trabajador KPI",
            LoanFolio = "PREST-KPI-01",
            PrincipalAmount = 5000.00m,
            InterestRatePercentage = 12.00m,
            TotalInterestAmount = 600.00m,
            TotalAmountPayable = 5600.00m,
            TermInstallmentsCount = 12,
            InstallmentAmount = 466.67m,
            DeductionPeriodicity = "QUINCENAL",
            LoanType = "ORDINARIO",
            LoanDateUtc = DateTime.UtcNow,
            MaturityDateUtc = DateTime.UtcNow.AddMonths(6),
            TotalAmountPaid = 600.00m,
            Status = "SOLICITADO"
        };
        context.SavingsLoans.Add(loan);
        await context.SaveChangesAsync();

        var summary = await service.GetDashboardSummaryAsync(1);

        summary.TotalActiveCycles.Should().Be(1);
        summary.TotalEnrolledEmployees.Should().Be(1);
        summary.TotalSavingsFundBalance.Should().Be(20000.00m);
        summary.TotalYieldInterestPaid.Should().Be(1500.00m);
        summary.PendingCommitteeAuthorizationsCount.Should().Be(1);
    }
}
