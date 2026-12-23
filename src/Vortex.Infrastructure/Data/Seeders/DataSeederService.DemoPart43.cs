using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Data;

public partial class DataSeederService
{
    private async Task SeedDemoPart43Async(CancellationToken cancellationToken)
    {

        var f46Cycle1 = new SavingsFundCycle
        {
            CompanyId = 1,
            CycleCode = "CYC-2026-NTE",
            CycleName = "Fondo y Caja de Ahorro Anual 2026 - Vortex Transportes",
            StartDateUtc = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
            EndDateUtc = new DateTime(2026, 12, 15, 0, 0, 0, DateTimeKind.Utc),
            SettlementDateUtc = new DateTime(2026, 12, 20, 0, 0, 0, DateTimeKind.Utc),
            MaxMonthlySavingsAmount = 10000.00m,
            AnnualLoanInterestRatePercentage = 12.00m,
            Status = "ACTIVO",
            PresidentUserId = "PRESIDENTE_DIR",
            TreasurerUserId = "TESORERO_FIN",
            CommissionerUserId = "COMISARIO_VIG",
            Notes = "Ciclo 2026 activo para personal operativo y administrativo."
        };

        var f46Cycle2 = new SavingsFundCycle
        {
            CompanyId = 2,
            CycleCode = "CYC-2026-SPEC",
            CycleName = "Fondo de Ahorro Operativo 2026 - Vortex Logistics Seguridad",
            StartDateUtc = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
            EndDateUtc = new DateTime(2026, 12, 15, 0, 0, 0, DateTimeKind.Utc),
            SettlementDateUtc = new DateTime(2026, 12, 20, 0, 0, 0, DateTimeKind.Utc),
            MaxMonthlySavingsAmount = 15000.00m,
            AnnualLoanInterestRatePercentage = 6.00m,
            Status = "ACTIVO",
            PresidentUserId = "PRESIDENTE_DIR2",
            TreasurerUserId = "TESORERO_FIN2",
            CommissionerUserId = "COMISARIO_VIG2",
            Notes = "Ciclo 2026 bajo política de tasa subsidiada 6% y dispersión SPEI."
        };

        var f46Account1 = new EmployeeSavingsAccount
        {
            CompanyId = 1,
            SavingsCycleId = 1,
            EmployeeId = 1,
            EmployeeFullName = "Juan Carlos Pérez Morales",
            EmployeeRfc = "PEMJ800101XYZ",
            EmployeePosition = "OPERADOR",
            AccountNumber = "CTA-AHORRO-2026-0001",
            EnrollmentDateUtc = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
            SavingsDeductionType = "MONTO_FIJO",
            ScheduledDeductionAmount = 1000.00m,
            TotalAccumulatedSavings = 15000.00m,
            TotalAccumulatedInterest = 750.00m,
            TotalLoansBorrowed = 12000.00m,
            CurrentOutstandingLoanBalance = 5000.00m,
            Status = "ACTIVO",
            Notes = "Cuenta operativa"
        };

        var f46Account2 = new EmployeeSavingsAccount
        {
            CompanyId = 2,
            SavingsCycleId = 2,
            EmployeeId = 3,
            EmployeeFullName = "Roberto Garza Sánchez",
            EmployeeRfc = "GASR870912TC3",
            EmployeePosition = "OPERADOR_TRANSFER",
            AccountNumber = "CTA-AHORRO-2026-0002",
            EnrollmentDateUtc = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
            SavingsDeductionType = "PORCENTAJE_SUELDO",
            ScheduledDeductionAmount = 10.00m,
            TotalAccumulatedSavings = 10000.00m,
            TotalAccumulatedInterest = 450.00m,
            TotalLoansBorrowed = 25000.00m,
            CurrentOutstandingLoanBalance = 25000.00m,
            Status = "ACTIVO",
            Notes = "Cuenta Vortex Logistics"
        };

        var f46Beneficiary1 = new SavingsBeneficiary
        {
            CompanyId = 1,
            SavingsAccountId = 1,
            FullName = "María Carmen Morales Hernández",
            Relationship = "CONYUGE",
            Age = 42,
            AllocationPercentage = 70.00m,
            ContactPhone = "8181234567",
            Status = "ACTIVO"
        };

        var f46Beneficiary2 = new SavingsBeneficiary
        {
            CompanyId = 1,
            SavingsAccountId = 1,
            FullName = "Pedro Pérez Morales",
            Relationship = "HIJO",
            Age = 19,
            AllocationPercentage = 30.00m,
            ContactPhone = "8187654321",
            Status = "ACTIVO"
        };

        var f46Contrib1 = new SavingsContribution
        {
            CompanyId = 1,
            SavingsAccountId = 1,
            EmployeeId = 1,
            ContributionFolio = "APOR-2026-0001",
            ContributionType = "ORDINARIA_NOMINA",
            ContributionAmount = 2000.00m,
            ContributionDateUtc = DateTime.UtcNow.AddDays(-15),
            PaymentModule = "NOMINA",
            PayrollReceiptFolio = "NOM-2026-18",
            Status = "APLICADA",
            Notes = "Descuento vía nómina quincenal"
        };

        var f46Contrib2 = new SavingsContribution
        {
            CompanyId = 2,
            SavingsAccountId = 2,
            EmployeeId = 3,
            ContributionFolio = "APOR-2026-0002",
            ContributionType = "VOLUNTARIA_EXTRAORDINARIA",
            ContributionAmount = 5000.00m,
            ContributionDateUtc = DateTime.UtcNow.AddDays(-10),
            PaymentModule = "SPEI_BANCARIO",
            SettlementFolio = null,
            Status = "APLICADA",
            Notes = "Aportación extraordinaria vía SPEI BBVA"
        };

        var f46Loan1 = new SavingsLoan
        {
            CompanyId = 1,
            SavingsAccountId = 1,
            EmployeeId = 1,
            EmployeeFullName = "Juan Carlos Pérez Morales",
            LoanFolio = "PREST-2026-0001",
            PrincipalAmount = 12000.00m,
            InterestRatePercentage = 12.00m,
            TotalInterestAmount = 720.00m,
            TotalAmountPayable = 12720.00m,
            TermInstallmentsCount = 24,
            InstallmentAmount = 530.00m,
            DeductionPeriodicity = "QUINCENAL",
            LoanType = "ORDINARIO",
            LoanDateUtc = DateTime.UtcNow.AddMonths(-5),
            MaturityDateUtc = DateTime.UtcNow.AddMonths(7),
            PresidentApprovalUserId = "PRESIDENTE_DIR",
            PresidentApprovalDateUtc = DateTime.UtcNow.AddMonths(-5),
            TreasurerApprovalUserId = "TESORERO_FIN",
            TreasurerApprovalDateUtc = DateTime.UtcNow.AddMonths(-5),
            CommissionerApprovalUserId = "COMISARIO_VIG",
            CommissionerApprovalDateUtc = DateTime.UtcNow.AddMonths(-5),
            TotalAmountPaid = 7420.00m,
            Status = "EN_AMORTIZACION"
        };

        var f46Loan2 = new SavingsLoan
        {
            CompanyId = 2,
            SavingsAccountId = 2,
            EmployeeId = 3,
            EmployeeFullName = "Roberto Garza Sánchez",
            LoanFolio = "PREST-2026-0002",
            PrincipalAmount = 25000.00m,
            InterestRatePercentage = 6.00m,
            TotalInterestAmount = 750.00m,
            TotalAmountPayable = 25750.00m,
            TermInstallmentsCount = 24,
            InstallmentAmount = 1072.92m,
            DeductionPeriodicity = "QUINCENAL",
            LoanType = "ORDINARIO",
            LoanDateUtc = DateTime.UtcNow.AddDays(-3),
            MaturityDateUtc = DateTime.UtcNow.AddMonths(12),
            PresidentApprovalUserId = "PRESIDENTE_DIR2",
            PresidentApprovalDateUtc = DateTime.UtcNow.AddDays(-2),
            TreasurerApprovalUserId = null,
            CommissionerApprovalUserId = null,
            TotalAmountPaid = 0m,
            Status = "SOLICITADO"
        };

        var f46Payment1 = new SavingsLoanPayment
        {
            CompanyId = 1,
            SavingsLoanId = 1,
            PaymentFolio = "ABON-2026-0001",
            PrincipalAmount = 500.00m,
            InterestAmount = 30.00m,
            TotalPaymentAmount = 530.00m,
            PaymentDateUtc = DateTime.UtcNow.AddDays(-7),
            PaymentSource = "DESCUENTO_NOMINA",
            PayrollFolio = "NOM-2026-19",
            BalanceAfterPayment = 5000.00m,
            Status = "APLICADO"
        };

        _context.SavingsFundCycles.AddRange(f46Cycle1, f46Cycle2);
        _context.EmployeeSavingsAccounts.AddRange(f46Account1, f46Account2);
        _context.SavingsBeneficiaries.AddRange(f46Beneficiary1, f46Beneficiary2);
        _context.SavingsContributions.AddRange(f46Contrib1, f46Contrib2);
        _context.SavingsLoans.AddRange(f46Loan1, f46Loan2);
        _context.SavingsLoanPayments.Add(f46Payment1);
    }
}
