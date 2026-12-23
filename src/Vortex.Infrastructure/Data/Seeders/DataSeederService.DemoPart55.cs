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
    private async Task SeedDemoPart55Async(CancellationToken cancellationToken)
    {

        if (!_context.LoanAgreementTypes.Any())
        {
            var convE1_1 = new LoanAgreementType
            {
                CompanyId = 1,
                Code = "PREST-ORD",
                ConceptName = "Préstamo Personal Ordinario",
                Description = "Préstamo institucional sin intereses para apoyo al colaborador",
                MaxAmount = 30000.00m,
                MaxInstallments = 24,
                DefaultAnnualInterestRatePercentage = 0.0m,
                DeductionFrequency = LoanDeductionFrequency.Quincenal,
                RequiresGuarantor = false,
                IsFiscalDeductible = true,
                AccountingExpenseAccountId = "1105-01-001",
                IsActive = true,
                CreatedBy = "DATA_SEEDER"
            };

            var convE1_2 = new LoanAgreementType
            {
                CompanyId = 1,
                Code = "PREST-MED",
                ConceptName = "Auxilio Médico de Emergencia",
                Description = "Apoyo financiero ante urgencias médicas y gastos clínicos",
                MaxAmount = 25000.00m,
                MaxInstallments = 16,
                DefaultAnnualInterestRatePercentage = 0.0m,
                DeductionFrequency = LoanDeductionFrequency.Quincenal,
                RequiresGuarantor = false,
                IsFiscalDeductible = true,
                AccountingExpenseAccountId = "1105-01-002",
                IsActive = true,
                CreatedBy = "DATA_SEEDER"
            };

            var convE1_3 = new LoanAgreementType
            {
                CompanyId = 1,
                Code = "CONV-SIND",
                ConceptName = "Convenio Institucional Sindical",
                Description = "Crédito especial pactado con sindicato de autotransporte",
                MaxAmount = 40000.00m,
                MaxInstallments = 24,
                DefaultAnnualInterestRatePercentage = 18.0m,
                DeductionFrequency = LoanDeductionFrequency.Quincenal,
                RequiresGuarantor = true,
                IsFiscalDeductible = true,
                AccountingExpenseAccountId = "1105-01-003",
                IsActive = true,
                CreatedBy = "DATA_SEEDER"
            };

            var convE2_1 = new LoanAgreementType
            {
                CompanyId = 2,
                Code = "PREST-MED",
                ConceptName = "Emergencia Médica y Hospitalaria",
                Description = "Cobertura solidaria 0% de interés para operadores certificados",
                MaxAmount = 35000.00m,
                MaxInstallments = 16,
                DefaultAnnualInterestRatePercentage = 0.0m,
                DeductionFrequency = LoanDeductionFrequency.Quincenal,
                RequiresGuarantor = false,
                IsFiscalDeductible = true,
                AccountingExpenseAccountId = "1105-02-001",
                IsActive = true,
                CreatedBy = "DATA_SEEDER"
            };

            var convE2_2 = new LoanAgreementType
            {
                CompanyId = 2,
                Code = "PREST-ESC",
                ConceptName = "Apoyo Útiles y Colegiaturas",
                Description = "Préstamo educativo para hijos de operadores",
                MaxAmount = 20000.00m,
                MaxInstallments = 12,
                DefaultAnnualInterestRatePercentage = 0.0m,
                DeductionFrequency = LoanDeductionFrequency.Quincenal,
                RequiresGuarantor = false,
                IsFiscalDeductible = true,
                AccountingExpenseAccountId = "1105-02-002",
                IsActive = true,
                CreatedBy = "DATA_SEEDER"
            };

            var convE2_3 = new LoanAgreementType
            {
                CompanyId = 2,
                Code = "PREST-CORP",
                ConceptName = "Crédito Personal Preferencial Seguridad",
                Description = "Préstamo corporativo con tasa preferencial 12% anual",
                MaxAmount = 50000.00m,
                MaxInstallments = 16,
                DefaultAnnualInterestRatePercentage = 12.0m,
                DeductionFrequency = LoanDeductionFrequency.Quincenal,
                RequiresGuarantor = true,
                IsFiscalDeductible = true,
                AccountingExpenseAccountId = "1105-02-003",
                IsActive = true,
                CreatedBy = "DATA_SEEDER"
            };

            _context.LoanAgreementTypes.AddRange(convE1_1, convE1_2, convE1_3, convE2_1, convE2_2, convE2_3);
            await _context.SaveChangesAsync(cancellationToken);

            var prestamo1 = new EmployeePersonalLoan
            {
                CompanyId = 1,
                Folio = "PREST-2026-00001",
                EmployeeId = 101,
                EmployeeFullName = "Juan Pérez García",
                EmployeeRfc = "PEGJ850412H89",
                EmployeePosition = "Operador de Tractocamión Full",
                EmployeeDailySalary = 650.00m,
                LoanAgreementTypeId = convE1_1.Id,
                LoanAgreementTypeName = convE1_1.ConceptName,
                RequestDateUtc = DateTime.UtcNow.AddMonths(-2),
                StartDateUtc = DateTime.UtcNow.AddMonths(-2),
                PrincipalAmount = 12000.00m,
                AnnualInterestRatePercentage = 0.0m,
                TotalInterestAmount = 0.0m,
                TotalAmountPayable = 12000.00m,
                TotalInstallments = 12,
                InstallmentAmount = 1000.00m,
                DeductionFrequency = LoanDeductionFrequency.Quincenal,
                TotalAmountRepaid = 4000.00m,
                OutstandingBalance = 8000.00m,
                Status = PersonalLoanStatus.ActivoEnCobro,
                PurposeNotes = "Mejora y mantenimiento de vivienda familiar",
                PromissoryNoteNumber = "PAG-2026-00001",
                PromissoryNoteSignedHash = "e3b0c44298fc1c149afbf4c8996fb92427ae41e4649b934ca495991b7852b855",
                SupervisorApprovalUserId = "SUPERVISOR_E1",
                SupervisorApprovalDateUtc = DateTime.UtcNow.AddMonths(-2),
                CreatedBy = "DATA_SEEDER"
            };

            var prestamo2 = new EmployeePersonalLoan
            {
                CompanyId = 1,
                Folio = "PREST-2026-00002",
                EmployeeId = 102,
                EmployeeFullName = "Carlos Rodríguez López",
                EmployeeRfc = "ROLC900822TR4",
                EmployeePosition = "Mecánico Diésel Master",
                EmployeeDailySalary = 720.00m,
                LoanAgreementTypeId = convE1_2.Id,
                LoanAgreementTypeName = convE1_2.ConceptName,
                RequestDateUtc = DateTime.UtcNow.AddDays(-2),
                StartDateUtc = DateTime.UtcNow.AddDays(5),
                PrincipalAmount = 15000.00m,
                AnnualInterestRatePercentage = 0.0m,
                TotalInterestAmount = 0.0m,
                TotalAmountPayable = 15000.00m,
                TotalInstallments = 10,
                InstallmentAmount = 1500.00m,
                DeductionFrequency = LoanDeductionFrequency.Quincenal,
                TotalAmountRepaid = 0.0m,
                OutstandingBalance = 15000.00m,
                Status = PersonalLoanStatus.Solicitado,
                PurposeNotes = "Atención médica odontológica",
                PromissoryNoteNumber = "PAG-2026-00002",
                CreatedBy = "DATA_SEEDER"
            };

            var prestamo3 = new EmployeePersonalLoan
            {
                CompanyId = 2,
                Folio = "PREST-2026-00003",
                EmployeeId = 201,
                EmployeeFullName = "Roberto Sánchez Mendoza",
                EmployeeRfc = "SAMR8305101A2",
                EmployeePosition = "Operador Especializado Reefer B1",
                EmployeeDailySalary = 980.00m,
                LoanAgreementTypeId = convE2_3.Id,
                LoanAgreementTypeName = convE2_3.ConceptName,
                RequestDateUtc = DateTime.UtcNow.AddMonths(-1),
                StartDateUtc = DateTime.UtcNow.AddMonths(-1),
                PrincipalAmount = 30000.00m,
                AnnualInterestRatePercentage = 12.0m,
                TotalInterestAmount = 1800.00m,
                TotalAmountPayable = 31800.00m,
                TotalInstallments = 12,
                InstallmentAmount = 2650.00m,
                DeductionFrequency = LoanDeductionFrequency.Quincenal,
                TotalAmountRepaid = 5300.00m,
                OutstandingBalance = 26500.00m,
                Status = PersonalLoanStatus.ActivoEnCobro,
                PurposeNotes = "Adquisición de equipo de cómputo para estudios universitarios de hijos",
                PromissoryNoteNumber = "PAG-2026-00003",
                PromissoryNoteSignedHash = "9f86d081884c7d659a2feaa0c55ad015a3bf4f1b2b0b822cd15d6c15b0f00a08",
                SupervisorApprovalUserId = "TRAFICO_SUP_E2",
                SupervisorApprovalDateUtc = DateTime.UtcNow.AddMonths(-1),
                FinanceApprovalUserId = "DIR_FINANZAS_E2",
                FinanceApprovalDateUtc = DateTime.UtcNow.AddMonths(-1),
                CreatedBy = "DATA_SEEDER"
            };

            _context.EmployeePersonalLoans.AddRange(prestamo1, prestamo2, prestamo3);
            await _context.SaveChangesAsync(cancellationToken);

            for (int i = 1; i <= 12; i++)
            {
                bool isPaid = i <= 4;
                _context.PersonalLoanInstallments.Add(new PersonalLoanInstallment
                {
                    CompanyId = 1,
                    EmployeePersonalLoanId = prestamo1.Id,
                    InstallmentNumber = i,
                    DueDateUtc = prestamo1.StartDateUtc.AddDays(15 * i),
                    PrincipalAmount = 1000.00m,
                    InterestAmount = 0.0m,
                    TotalInstallmentAmount = 1000.00m,
                    AmountPaid = isPaid ? 1000.00m : 0.0m,
                    RemainingBalance = isPaid ? 0.0m : 1000.00m,
                    PaymentDateUtc = isPaid ? prestamo1.StartDateUtc.AddDays(15 * i) : null,
                    PayrollFolio = isPaid ? $"NOM-2026-Q{i:D2}" : null,
                    Status = isPaid ? InstallmentStatus.Pagado : InstallmentStatus.Pendiente,
                    CreatedBy = "DATA_SEEDER"
                });
            }

            var ant1 = new EmployeeSalaryAdvance
            {
                CompanyId = 1,
                Folio = "ANT-2026-00001",
                EmployeeId = 101,
                EmployeeFullName = "Juan Pérez García",
                EmployeePosition = "Operador de Tractocamión Full",
                AdvanceDateUtc = DateTime.UtcNow.AddDays(-10),
                AdvanceAmount = 3000.00m,
                AdvanceType = "EmergenciaPersonal",
                Reason = "Anticipo para compostura urgente de bomba de agua doméstica",
                ScheduledDeductionPayrollDateUtc = DateTime.UtcNow.AddDays(5),
                Status = SalaryAdvanceStatus.Autorizado,
                AuthorizedBy = "SUPERVISOR_E1",
                AuthorizedAtUtc = DateTime.UtcNow.AddDays(-10),
                DigitalSignatureHash = "a1b2c3d4e5f60718293a4b5c6d7e8f90123456789abcdef0123456789abcdef0",
                CreatedBy = "DATA_SEEDER"
            };

            var ant2 = new EmployeeSalaryAdvance
            {
                CompanyId = 2,
                Folio = "ANT-2026-00002",
                EmployeeId = 201,
                EmployeeFullName = "Roberto Sánchez Mendoza",
                EmployeePosition = "Operador Especializado Reefer B1",
                AdvanceDateUtc = DateTime.UtcNow.AddDays(-3),
                AdvanceAmount = 4500.00m,
                AdvanceType = "GastosOperativosSinViaje",
                Reason = "Anticipo para curso de certificación de manejo defensivo y maniobras",
                ScheduledDeductionPayrollDateUtc = DateTime.UtcNow.AddDays(12),
                Status = SalaryAdvanceStatus.Solicitado,
                CreatedBy = "DATA_SEEDER"
            };

            _context.EmployeeSalaryAdvances.AddRange(ant1, ant2);

            var f58Liq1 = new PersonalLoanSettlement
            {
                CompanyId = 1,
                Folio = "LIQ-PREST-2026-00001",
                EmployeePersonalLoanId = prestamo1.Id,
                EmployeeId = 103,
                EmployeeFullName = "Fernando Garza Santos",
                SettlementDateUtc = DateTime.UtcNow.AddDays(-20),
                OriginalPrincipal = 10000.00m,
                TotalInterests = 0.0m,
                TotalRepaidPrior = 8000.00m,
                RemainingBalanceAtSettlement = 2000.00m,
                DiscountOrForgivenAmount = 200.00m,
                FinalAmountPaid = 1800.00m,
                PaymentMethod = "DescuentoFiniquito",
                SettlementNotes = "Liquidación anticipada de saldo restante de pagaré",
                ReceiptSignedHash = "5e884898da28047151d0e56f8dc6292773603d0d6aabbdd62a11ef721d1542d8",
                CreatedBy = "DATA_SEEDER"
            };

            _context.PersonalLoanSettlements.Add(f58Liq1);
        }
    }
}
