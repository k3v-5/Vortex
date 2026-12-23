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
    private async Task SeedDemoPart48Async(CancellationToken cancellationToken)
    {

        var f51Cause1 = new SeveranceSeparationCauseCatalog
        {
            CompanyId = 1,
            CauseCode = "RENUNCIA",
            CauseName = "Renuncia Voluntaria",
            LegalArticleReference = "LFT Art. 46 / 53 Fracc. I",
            RequiresConstitutionalIndemnity = false,
            Requires20DaysPerYear = false,
            RequiresSeniorityPremium = false,
            IsActive = true,
            Description = "Terminación voluntaria por decisión unilateral del colaborador. Aplica prima de antigüedad sólo con 15+ años."
        };

        var f51Cause2 = new SeveranceSeparationCauseCatalog
        {
            CompanyId = 1,
            CauseCode = "DESPIDO_INJUSTIFICADO",
            CauseName = "Despido Injustificado / Rescisión Patronal",
            LegalArticleReference = "LFT Art. 48-50",
            RequiresConstitutionalIndemnity = true,
            Requires20DaysPerYear = true,
            RequiresSeniorityPremium = true,
            IsActive = true,
            Description = "Rescisión sin causa imputable al trabajador. Comprende 90 días constitucionales, 20 días por año y prima de antigüedad."
        };

        var f51Cause3 = new SeveranceSeparationCauseCatalog
        {
            CompanyId = 1,
            CauseCode = "MUTUO_ACUERDO",
            CauseName = "Terminación por Mutuo Consentimiento",
            LegalArticleReference = "LFT Art. 53 Fracc. I",
            RequiresConstitutionalIndemnity = false,
            Requires20DaysPerYear = false,
            RequiresSeniorityPremium = true,
            IsActive = true,
            Description = "Convenio voluntario de finiquito ratificado ante la autoridad laboral."
        };

        var f51Settlement1 = new EmployeeSeveranceSettlement
        {
            CompanyId = 1,
            EmployeeId = 2,
            EmployeeNumber = "EMP-00102",
            EmployeeFullName = "Pedro Ramírez Silva",
            Department = "Tráfico y Logística",
            JobPosition = "Operador de Tractocamión Quinta Rueda",
            SettlementFolio = "FIN-2026-01-0001",
            HireDateUtc = DateTime.UtcNow.AddYears(-4).AddDays(-45),
            TerminationDateUtc = DateTime.UtcNow.AddDays(-10),
            SeniorityYears = 4,
            SeniorityDaysInLastYear = 45,
            TerminationType = TerminationType.RenunciaVoluntaria,
            Status = SeveranceSettlementStatus.DispersadoTesoreria,
            DailyBaseSalary = 480.00m,
            IntegratedDailySalarySdi = 515.20m,
            ProportionalVacationDays = 2.22m,
            ProportionalVacationAmount = 1065.60m,
            ProportionalVacationBonusAmount = 266.40m,
            ProportionalAnnualBonusDays = 11.51m,
            ProportionalAnnualBonusAmount = 5524.80m,
            WorkedDaysPendingAmount = 3360.00m, 
            ConstitutionalIndemnityDays = 0,
            ConstitutionalIndemnityAmount = 0m,
            SeniorityIndemnityDaysPerYear = 0m,
            SeniorityIndemnityAmount = 0m,
            SeniorityPremiumDays = 0m,
            SeniorityPremiumAmount = 0m,
            AdditionalGratificationAmount = 0m,
            GrossSeveranceAmount = 10216.80m,
            ExemptSeveranceAmount = 3523.50m,
            TaxableSeveranceAmount = 6693.30m,
            IsrWithholdingAmount = 535.46m,
            TotalDeductionsAmount = 1500.00m, 
            NetSeveranceAmountToPay = 8181.34m,
            ApprovedByHR = "Lic. Claudia Morales (RRHH)",
            ApprovedByHRAtUtc = DateTime.UtcNow.AddDays(-8),
            AuthorizedByLegal = "Lic. Fernando Garza (Jurídico)",
            AuthorizedByLegalAtUtc = DateTime.UtcNow.AddDays(-7),
            DisbursedByTreasury = "CP. Roberto Elizondo (Tesorería)",
            DisbursedAtUtc = DateTime.UtcNow.AddDays(-5),
            BankDisbursementReference = "SPEI-BBVA-20260410-098812",
            Notes = "Finiquito ordinario por renuncia voluntaria tramitado conforme a LFT."
        };

        var f51Perception1 = new EmployeeSeverancePerceptionItem
        {
            CompanyId = 1,
            SeveranceSettlement = f51Settlement1,
            PerceptionConceptCode = "P-002",
            ConceptDescription = "Aguinaldo proporcional LFT (Art. 87)",
            SatPerceptionCode = "002",
            FactorDays = 11.51m,
            GrossAmount = 5524.80m,
            ExemptAmount = 3257.10m,
            TaxableAmount = 2267.70m,
            Notes = "Parte proporcional de aguinaldo ejercicio 2026"
        };

        var f51Deduction1 = new EmployeeSeveranceDeductionItem
        {
            CompanyId = 1,
            SeveranceSettlement = f51Settlement1,
            DeductionConceptCode = "D-004",
            ConceptDescription = "Saldo insoluto préstamo Caja de Ahorro",
            SatDeductionCode = "004",
            Amount = 1500.00m,
            ReferenceDocumentNumber = "PREST-2026-004",
            IsInfonavitOrLoan = true,
            Notes = "Descuento final finiquito préstamo de caja"
        };

        var f51Settlement2 = new EmployeeSeveranceSettlement
        {
            CompanyId = 2,
            EmployeeId = 3,
            EmployeeNumber = "EMP-00203",
            EmployeeFullName = "Roberto Morales Treviño",
            Department = "Operaciones Foráneas",
            JobPosition = "Operador Especializado Cruce Fronterizo Seguridad",
            SettlementFolio = "FIN-2026-02-0001",
            HireDateUtc = DateTime.UtcNow.AddYears(-6).AddDays(-120),
            TerminationDateUtc = DateTime.UtcNow.AddDays(-15),
            SeniorityYears = 6,
            SeniorityDaysInLastYear = 120,
            TerminationType = TerminationType.MutuoConsentimiento,
            Status = SeveranceSettlementStatus.RatificadoCFCRL,
            DailyBaseSalary = 750.00m,
            IntegratedDailySalarySdi = 820.50m,
            ProportionalVacationDays = 7.23m,
            ProportionalVacationAmount = 5422.50m,
            ProportionalVacationBonusAmount = 1355.63m,
            ProportionalAnnualBonusDays = 11.26m,
            ProportionalAnnualBonusAmount = 8445.00m,
            WorkedDaysPendingAmount = 5250.00m,
            ConstitutionalIndemnityDays = 0,
            ConstitutionalIndemnityAmount = 0m,
            SeniorityIndemnityDaysPerYear = 0m,
            SeniorityIndemnityAmount = 0m,
            SeniorityPremiumDays = 75.95m, 
            SeniorityPremiumAmount = 56962.50m, 
            AdditionalGratificationAmount = 11250.00m, 
            GrossSeveranceAmount = 88685.63m,
            ExemptSeveranceAmount = 63238.25m, 
            TaxableSeveranceAmount = 25447.38m,
            IsrWithholdingAmount = 3117.11m,
            TotalDeductionsAmount = 0m,
            NetSeveranceAmountToPay = 85568.52m,
            ApprovedByHR = "Lic. Daniela Vega (RRHH)",
            ApprovedByHRAtUtc = DateTime.UtcNow.AddDays(-14),
            AuthorizedByLegal = "Lic. Mauricio Cantú (Director Jurídico)",
            AuthorizedByLegalAtUtc = DateTime.UtcNow.AddDays(-12),
            DisbursedByTreasury = "CP. Diana Hinojosa (Tesorería)",
            DisbursedAtUtc = DateTime.UtcNow.AddDays(-10),
            BankDisbursementReference = "SPEI-SANTANDER-20260405-992144",
            CfcrlRatificationFolio = "CFCRL-2026-02-0001",
            CfcrlRatificationDateUtc = DateTime.UtcNow.AddDays(-10),
            Notes = "Convenio conciliatorio ratificado en sede CFCRL Escobedo NL con finiquito al 100%."
        };

        var f51Agreement2 = new SeveranceConciliationAgreement
        {
            CompanyId = 2,
            SeveranceSettlement = f51Settlement2,
            AgreementFolio = "CFCRL-2026-02-0001",
            CfcrlBranchOffice = "Delegación Estatal CFCRL Nuevo León (Sede Escobedo)",
            ConciliatorOfficialName = "Lic. Rodrigo Salinas Quintanilla",
            ScheduledAudienciaUtc = DateTime.UtcNow.AddDays(-10),
            RatificationStatus = RatificationStatus.Ratificado,
            DigitalSignatureToken = "TOKEN-CFCRL-SAT-SHA256-88a914c99b22e11",
            SignedSettlementLetterPdfToken = "DOCS/SETTLEMENTS/2026/FIN-2026-02-0001.pdf",
            Notes = "Convenio ratificado de común acuerdo con fe pública laboral."
        };

        _context.SeveranceSeparationCauseCatalogs.AddRange(f51Cause1, f51Cause2, f51Cause3);
        _context.EmployeeSeveranceSettlements.AddRange(f51Settlement1, f51Settlement2);
        _context.EmployeeSeverancePerceptionItems.Add(f51Perception1);
        _context.EmployeeSeveranceDeductionItems.Add(f51Deduction1);
        _context.SeveranceConciliationAgreements.Add(f51Agreement2);
    }
}
