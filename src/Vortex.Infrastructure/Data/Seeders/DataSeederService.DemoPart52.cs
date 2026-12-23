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
    private async Task SeedDemoPart52Async(CancellationToken cancellationToken)
    {

        if (!_context.EmployeeSocialSecurityProfiles.Any())
        {
            var f55Profile1 = new EmployeeSocialSecurityProfile
            {
                CompanyId = 1,
                EmployeeId = 101,
                EmployeeNumber = "EMP-0101",
                EmployeeName = "Juan Carlos Rodríguez Soto",
                Curp = "ROCS850101HMCNLN01",
                Rfc = "ROCS850101AB1",
                Nss = "19851234567",
                EmployerRegistrationNumber = "Y6712345101",
                Department = "Operaciones",
                JobPosition = "Operador de Tractocamión T3-S2",
                WorkerType = SocialSecurityWorkerType.Permanente,
                WorkingDayType = SocialSecurityWorkingDayType.Completa8h,
                DailySalary = 650.00m,
                IntegrationFactor = 1.0493m,
                BaseContributionSalarySbc = 682.05m,
                AffiliationDateUtc = DateTime.UtcNow.AddYears(-2),
                Status = SocialSecurityEmployeeStatus.Activo,
                MedicalClinicUmf = "UMF 28 Monterrey",
                StateCodeImss = "19",
                HasInfonavitCredit = true,
                HasFonacotCredit = false,
                Remarks = "Expediente patronal verificado y vigente ante subdelegación IMSS Monterrey."
            };

            var f55Profile2 = new EmployeeSocialSecurityProfile
            {
                CompanyId = 2,
                EmployeeId = 202,
                EmployeeNumber = "EMP-0202",
                EmployeeName = "Guillermo Lozano Benavides",
                Curp = "LOBG900505HMCNLR02",
                Rfc = "LOBG900505XY2",
                Nss = "24909876543",
                EmployerRegistrationNumber = "Z9812345202",
                Department = "Operaciones",
                JobPosition = "Operador Master Internacional Seguridad",
                WorkerType = SocialSecurityWorkerType.Permanente,
                WorkingDayType = SocialSecurityWorkingDayType.Completa8h,
                DailySalary = 950.00m,
                IntegrationFactor = 1.0950m,
                BaseContributionSalarySbc = 1040.25m,
                AffiliationDateUtc = DateTime.UtcNow.AddYears(-3),
                Status = SocialSecurityEmployeeStatus.Activo,
                MedicalClinicUmf = "UMF 64 Nuevo Laredo",
                StateCodeImss = "28",
                HasInfonavitCredit = false,
                HasFonacotCredit = true,
                Remarks = "Expediente acreditado con esquema de prestaciones superiores Seguridad."
            };

            _context.EmployeeSocialSecurityProfiles.AddRange(f55Profile1, f55Profile2);

            var f55Mov1 = new SocialSecurityMovement
            {
                CompanyId = 1,
                MovementFolio = "MOV-2026-0001",
                EmployeeId = 101,
                EmployeeNumber = "EMP-0101",
                EmployeeName = "Juan Carlos Rodríguez Soto",
                Curp = "ROCS850101HMCNLN01",
                Nss = "19851234567",
                EmployerRegistrationNumber = "Y6712345101",
                MovementType = SocialSecurityMovementType.ModificacionSalarioSbc,
                MovementDateUtc = DateTime.UtcNow.AddDays(-15),
                PreviousBaseContributionSalarySbc = 650.00m,
                NewBaseContributionSalarySbc = 682.05m,
                IdseBatchLotFolio = "IDSE-2026-00341",
                IdseAcknowledgmentReceiptHash = "e3b0c44298fc1c149afbf4c8996fb92427ae41e4649b934ca495991b7852b855",
                TransmissionStatus = SocialSecurityMovementTransmissionStatus.AceptadoImss,
                TransmissionDateUtc = DateTime.UtcNow.AddDays(-14),
                ImssApprovalDateUtc = DateTime.UtcNow.AddDays(-14),
                TransmittedByUserId = "USR-NOMINA-01"
            };

            var f55Mov2 = new SocialSecurityMovement
            {
                CompanyId = 2,
                MovementFolio = "MOV-2026-0002",
                EmployeeId = 202,
                EmployeeNumber = "EMP-0202",
                EmployeeName = "Guillermo Lozano Benavides",
                Curp = "LOBG900505HMCNLR02",
                Nss = "24909876543",
                EmployerRegistrationNumber = "Z9812345202",
                MovementType = SocialSecurityMovementType.AltaReingreso,
                MovementDateUtc = DateTime.UtcNow.AddMonths(-6),
                PreviousBaseContributionSalarySbc = 0m,
                NewBaseContributionSalarySbc = 1040.25m,
                IdseBatchLotFolio = "IDSE-2026-00112",
                IdseAcknowledgmentReceiptHash = "a591a6d40bf420404a011733cfb7b190d62c65bf0bcda32b57b277d9ad9f146e",
                TransmissionStatus = SocialSecurityMovementTransmissionStatus.AceptadoImss,
                TransmissionDateUtc = DateTime.UtcNow.AddMonths(-6),
                ImssApprovalDateUtc = DateTime.UtcNow.AddMonths(-6),
                TransmittedByUserId = "USR-VTXSEC-02"
            };

            _context.SocialSecurityMovements.AddRange(f55Mov1, f55Mov2);

            var f55Disability1 = new ImssMedicalDisability
            {
                CompanyId = 1,
                CertificateFolio = "AU982311",
                EmployeeId = 101,
                EmployeeNumber = "EMP-0101",
                EmployeeName = "Juan Carlos Rodríguez Soto",
                Nss = "19851234567",
                DisabilityBranch = ImssDisabilityBranchType.EnfermedadGeneralEG,
                AuthorizedDaysCount = 4,
                StartDateUtc = DateTime.UtcNow.AddDays(-10),
                EndDateUtc = DateTime.UtcNow.AddDays(-6),
                SubsidizedPercentageByImss = 60.0m,
                IsInitialDisability = true,
                CompanySubsidizesFirstThreeDays = false,
                CompanyAbsorbedAmount = 0.0m,
                HasPermanentSequelaeDischarge = true,
                AttendingDoctorName = "Dr. Roberto Villalobos García (Céd. 491023)",
                MedicalClinicUmf = "UMF 28 Monterrey",
                Status = "Concluida",
                DiagnosisSummary = "Infección respiratoria aguda con reposo domiciliario de 4 días."
            };

            _context.ImssMedicalDisabilities.Add(f55Disability1);

            var f55Infonavit1 = new InfonavitLoanRetention
            {
                CompanyId = 1,
                LoanCreditNumber = "0412345678",
                EmployeeId = 101,
                EmployeeNumber = "EMP-0101",
                EmployeeName = "Juan Carlos Rodríguez Soto",
                Nss = "19851234567",
                NoticeRetentionFolio = "INF-RET-2025-8812",
                NoticeDateUtc = DateTime.UtcNow.AddYears(-1),
                DiscountType = InfonavitDiscountType.FactorDescuentoVsmUma,
                DiscountValue = 28.5000m,
                MonthlyHousingInsuranceDeduction = 15.00m,
                AccumulatedBimonthlyRetainedAmount = 7245.50m,
                Status = LoanRetentionStatus.Activo,
                Remarks = "Crédito hipotecario tradicional INFONAVIT en pesos factor UMA."
            };

            _context.InfonavitLoanRetentions.Add(f55Infonavit1);

            var f55Fonacot1 = new FonacotRetentionCredit
            {
                CompanyId = 2,
                CreditNumber = "FONA-891230",
                EmployeeId = 202,
                EmployeeNumber = "EMP-0202",
                EmployeeName = "Guillermo Lozano Benavides",
                Rfc = "LOBG900505XY2",
                TotalInstallmentsCount = 18,
                CurrentInstallmentNumber = 6,
                MonthlyRetentionAmount = 1450.00m,
                TotalCreditAmount = 26100.00m,
                TotalRetainedSoFar = 8700.00m,
                OutstandingBalance = 17400.00m,
                Status = LoanRetentionStatus.Activo,
                ConfrontaDiscrepancyNotes = "Retención mensual amortizada puntualmente sin discrepancias contra emisión FONACOT."
            };

            _context.FonacotRetentionCredits.Add(f55Fonacot1);

            var f55Report1 = new SocialSecurityTaxReport
            {
                CompanyId = 1,
                ReportFolio = "EMA-202603-001",
                FiscalYear = 2026,
                FiscalMonth = 3,
                FiscalBimonth = 2,
                EmployerRegistrationNumber = "Y6712345101",
                WorkRiskPremiumRate = 7.58875m,
                ActiveWorkersCount = 28,
                TotalBaseContributionSalarySbc = 582450.00m,
                TotalEmployerImssQuota = 82450.00m,
                TotalWorkerImssQuota = 14210.00m,
                TotalRcvQuota = 36800.00m,
                TotalInfonavitHousingContribution = 29122.50m,
                TotalInfonavitLoanAmortization = 18450.00m,
                TotalFonacotRetention = 8200.00m,
                TotalIsrWithholdingAmount = 45200.00m,
                GrandTotalSettlementAmount = 234432.50m,
                SettlementStatus = "ConciliadaSua",
                BankPaymentReferenceSipare = "SIPARE-198234-202603",
                PaymentDateUtc = DateTime.UtcNow.AddDays(-12)
            };

            _context.SocialSecurityTaxReports.Add(f55Report1);
        }
    }
}
