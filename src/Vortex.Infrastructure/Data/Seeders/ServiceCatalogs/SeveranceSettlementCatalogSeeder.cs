using Vortex.Infrastructure.Data;
using Vortex.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Vortex.Infrastructure.Data.Seeders.ServiceCatalogs;

public static partial class SeveranceSettlementCatalogSeeder
{
    public static async Task SeedAsync(VortexDbContext dbContext, int companyId, CancellationToken ct = default)
    {
        if (await dbContext.EmployeeTerminationCauses.AnyAsync(c => c.CompanyId == companyId))
        {
            return;
        }

        var causes = new List<EmployeeTerminationCause>
        {
            new()
            {
                CompanyId = companyId,
                Code = "REN_VOL",
                Description = "Renuncia Voluntaria del Trabajador",
                LegalBasisLft = "Art. 53 Fracc. I LFT",
                IsVoluntaryResignation = true,
                RequiresSeveranceIndemnity = false,
                RequiresSeniorityPremium = false,
                Status = "Active"
            },
            new()
            {
                CompanyId = companyId,
                Code = "DESP_INJ",
                Description = "Despido Injustificado / Separación Patronal Forzosa",
                LegalBasisLft = "Art. 48 y 50 LFT",
                IsVoluntaryResignation = false,
                RequiresSeveranceIndemnity = true,
                RequiresSeniorityPremium = true,
                Status = "Active"
            },
            new()
            {
                CompanyId = companyId,
                Code = "RESC_47",
                Description = "Rescisión de Contrato Sin Responsabilidad Patronal",
                LegalBasisLft = "Art. 47 LFT (Faltas graves / Insubordinación)",
                IsVoluntaryResignation = false,
                RequiresSeveranceIndemnity = false,
                RequiresSeniorityPremium = false,
                Status = "Active"
            },
            new()
            {
                CompanyId = companyId,
                Code = "MUTUO_ACU",
                Description = "Terminación Laboral por Mutuo Consentimiento y Convenio",
                LegalBasisLft = "Art. 53 Fracc. I LFT",
                IsVoluntaryResignation = false,
                RequiresSeveranceIndemnity = true,
                RequiresSeniorityPremium = true,
                Status = "Active"
            },
            new()
            {
                CompanyId = companyId,
                Code = "JUBILACION",
                Description = "Retiro por Jubilación o Cesantía en Edad Avanzada",
                LegalBasisLft = "Art. 53 Fracc. V LFT",
                IsVoluntaryResignation = true,
                RequiresSeveranceIndemnity = false,
                RequiresSeniorityPremium = true,
                Status = "Active"
            }
        };
        dbContext.EmployeeTerminationCauses.AddRange(causes);
        await dbContext.SaveChangesAsync();

        var causeRen = causes.First(c => c.Code == "REN_VOL");
        var causeDesp = causes.First(c => c.Code == "DESP_INJ");

        var req1 = new EmployeeTerminationRequest
        {
            CompanyId = companyId,
            Folio = $"BAJA-{DateTime.UtcNow.Year}-0101",
            EmployeeId = 101,
            EmployeeCode = "EMP-0101",
            EmployeeFullName = "Marco Antonio Solís",
            DepartmentName = "Operaciones Foráneas",
            PositionTitle = "Operador de Tractocamión Full",
            HireDate = new DateTime(2021, 3, 15, 0, 0, 0, DateTimeKind.Utc),
            TerminationDate = DateTime.UtcNow.Date.AddDays(-5),
            TerminationCauseId = causeRen.Id,
            TerminationCauseName = causeRen.Description,
            ResignationLetterProof = "DOC-REN-0101-SHA256-OK",
            AssetsReturned = true,
            AssetsChecklistNotes = "Entregó tracto T-104 en patio matriz, celular de flota y tarjeta de diésel sin adeudo.",
            SupervisorApprovalStatus = "Approved",
            SupervisorApprovedBy = "Jefe de Patio Mty",
            SupervisorApprovedAtUtc = DateTime.UtcNow.AddDays(-4),
            HrApprovalStatus = "Approved",
            HrApprovedBy = "Lic. Claudia Morales (RRHH)",
            HrApprovedAtUtc = DateTime.UtcNow.AddDays(-3),
            Status = "Settled"
        };

        var req2 = new EmployeeTerminationRequest
        {
            CompanyId = companyId,
            Folio = $"BAJA-{DateTime.UtcNow.Year}-0102",
            EmployeeId = 102,
            EmployeeCode = "EMP-0102",
            EmployeeFullName = "Gerardo Ortiz Valenzuela",
            DepartmentName = "Mantenimiento Diésel",
            PositionTitle = "Mecánico Especialista B",
            HireDate = new DateTime(2019, 6, 1, 0, 0, 0, DateTimeKind.Utc),
            TerminationDate = DateTime.UtcNow.Date.AddDays(-2),
            TerminationCauseId = causeDesp.Id,
            TerminationCauseName = causeDesp.Description,
            ResignationLetterProof = "ACTA-ADM-0102-SEP",
            AssetsReturned = true,
            AssetsChecklistNotes = "Caja de herramientas y multímetro devueltos a almacén central.",
            SupervisorApprovalStatus = "Approved",
            SupervisorApprovedBy = "Ing. Roberto Garza (Taller)",
            SupervisorApprovedAtUtc = DateTime.UtcNow.AddDays(-2),
            HrApprovalStatus = "Approved",
            HrApprovedBy = "Lic. Claudia Morales (RRHH)",
            HrApprovedAtUtc = DateTime.UtcNow.AddDays(-1),
            Status = "PendingSettlement"
        };
        dbContext.EmployeeTerminationRequests.AddRange(req1, req2);
        await dbContext.SaveChangesAsync();

        var fin1 = new PayrollEmployeeSeveranceSettlement
        {
            CompanyId = companyId,
            Folio = $"FIN-{DateTime.UtcNow.Year}-0001",
            EmployeeId = 101,
            EmployeeCode = "EMP-0101",
            EmployeeFullName = "Marco Antonio Solís",
            DepartmentName = "Operaciones Foráneas",
            PositionTitle = "Operador de Tractocamión Full",
            HireDate = new DateTime(2021, 3, 15, 0, 0, 0, DateTimeKind.Utc),
            TerminationDate = DateTime.UtcNow.Date.AddDays(-5),
            YearsOfService = 5.6m,
            DailySalary = 650.00m,
            IntegratedDailySalary = 735.40m,
            MonthlySalary = 19500.00m,
            TerminationCauseId = causeRen.Id,
            TerminationCauseName = causeRen.Description,
            IsFullSeveranceIndemnity = false,
            WorkedDaysInPeriod = 6,
            PendingSalaryAmount = 3900.00m,
            ProportionalAguinaldoDays = 11.8m,
            ProportionalAguinaldoAmount = 7670.00m,
            ProportionalVacationDays = 12.5m,
            ProportionalVacationAmount = 8125.00m,
            ProportionalVacationPremiumAmount = 2031.25m,
            ConstitutionalIndemnityAmount = 0m,
            TwentyDaysPerYearAmount = 0m,
            SeniorityPremiumAmount = 0m,
            OtherCompensationsAmount = 0m,
            TotalGrossPerceptions = 21726.25m,
            ExemptPerceptions = 4885.65m, 
            TaxablePerceptions = 16840.60m,
            IsrOrdinaryRetained = 2150.00m,
            IsrSeveranceRetained = 0m,
            ImssEmployeeDeduction = 450.00m,
            InfonavitPendingDeduction = 0m,
            ScheduledLoansDeduction = 1500.00m,
            OtherDeductionsAmount = 0m,
            TotalDeductions = 4100.00m,
            NetFiscalPayable = 17626.25m,
            NetNonFiscalPayable = 0m,
            TotalNetPayable = 17626.25m,
            IsStampedCfdi = true,
            FiscalUuid = Guid.NewGuid().ToString("D").ToUpperInvariant(),
            StampedAtUtc = DateTime.UtcNow.AddDays(-3),
            PacProvider = "Diverza",
            CfdiXmlUrl = "/storage/cfdi/severance/FIN-2026-0001.xml",
            HmacAuthorizationToken = "AUTH-VTX-STD-REN01",
            AuthorizedBy = "Gerente General",
            AuthorizedAtUtc = DateTime.UtcNow.AddDays(-4),
            SettlementStatus = "Disbursed"
        };

        var fin2 = new PayrollEmployeeSeveranceSettlement
        {
            CompanyId = companyId,
            Folio = $"LIQ-{DateTime.UtcNow.Year}-0002",
            EmployeeId = 102,
            EmployeeCode = "EMP-0102",
            EmployeeFullName = "Gerardo Ortiz Valenzuela",
            DepartmentName = "Mantenimiento Diésel",
            PositionTitle = "Mecánico Especialista B",
            HireDate = new DateTime(2019, 6, 1, 0, 0, 0, DateTimeKind.Utc),
            TerminationDate = DateTime.UtcNow.Date.AddDays(-2),
            YearsOfService = 7.4m,
            DailySalary = 580.00m,
            IntegratedDailySalary = 668.50m,
            MonthlySalary = 17400.00m,
            TerminationCauseId = causeDesp.Id,
            TerminationCauseName = causeDesp.Description,
            IsFullSeveranceIndemnity = true,
            WorkedDaysInPeriod = 4,
            PendingSalaryAmount = 2320.00m,
            ProportionalAguinaldoDays = 12.1m,
            ProportionalAguinaldoAmount = 7018.00m,
            ProportionalVacationDays = 15.0m,
            ProportionalVacationAmount = 8700.00m,
            ProportionalVacationPremiumAmount = 2175.00m,
            ConstitutionalIndemnityAmount = 60165.00m, 
            TwentyDaysPerYearAmount = 98938.00m, 
            SeniorityPremiumAmount = 49514.88m, 
            OtherCompensationsAmount = 3000.00m,
            TotalGrossPerceptions = 231830.88m,
            ExemptPerceptions = 72307.62m, 
            TaxablePerceptions = 159523.26m,
            IsrOrdinaryRetained = 2450.00m,
            IsrSeveranceRetained = 28714.19m, 
            ImssEmployeeDeduction = 420.00m,
            InfonavitPendingDeduction = 0m,
            ScheduledLoansDeduction = 0m,
            OtherDeductionsAmount = 0m,
            TotalDeductions = 31584.19m,
            NetFiscalPayable = 197246.69m,
            NetNonFiscalPayable = 3000.00m,
            TotalNetPayable = 200246.69m,
            IsStampedCfdi = false,
            HmacAuthorizationToken = "AUTH-VTX-RATIFIED-991",
            AuthorizedBy = "Dirección General & Legal",
            AuthorizedAtUtc = DateTime.UtcNow.AddDays(-1),
            LaborConciliationRatificationFolio = "CFCRL-NL-2026-CONV-88219",
            SettlementStatus = "Authorized"
        };
        dbContext.PayrollSeveranceSettlements.AddRange(fin1, fin2);
        await dbContext.SaveChangesAsync();

        var concepts1 = new List<SeveranceSettlementConceptItem>
        {
            new() { CompanyId = companyId, SeveranceSettlementId = fin1.Id, ConceptCode = "SUELDO_DEV", ConceptName = "Sueldo Ordinario Devengado", SatConceptCode = "001", ConceptType = "Perception", UnitsOrDays = 6, Amount = 3900m, TaxableAmount = 3900m, ExemptAmount = 0m },
            new() { CompanyId = companyId, SeveranceSettlementId = fin1.Id, ConceptCode = "AGUINALDO_PROP", ConceptName = "Aguinaldo Proporcional LFT", SatConceptCode = "002", ConceptType = "Perception", UnitsOrDays = 11.8m, Amount = 7670m, TaxableAmount = 4412.90m, ExemptAmount = 3257.10m },
            new() { CompanyId = companyId, SeveranceSettlementId = fin1.Id, ConceptCode = "VACACIONES_PROP", ConceptName = "Vacaciones Proporcionales Dignas", SatConceptCode = "001", ConceptType = "Perception", UnitsOrDays = 12.5m, Amount = 8125m, TaxableAmount = 8125m, ExemptAmount = 0m },
            new() { CompanyId = companyId, SeveranceSettlementId = fin1.Id, ConceptCode = "PRIMA_VAC_PROP", ConceptName = "Prima Vacacional Proporcional", SatConceptCode = "021", ConceptType = "Perception", UnitsOrDays = 0, Amount = 2031.25m, TaxableAmount = 402.70m, ExemptAmount = 1628.55m },
            new() { CompanyId = companyId, SeveranceSettlementId = fin1.Id, ConceptCode = "ISR_RET", ConceptName = "Retención ISR Ordinario Art. 96", SatConceptCode = "002", ConceptType = "Deduction", UnitsOrDays = 0, Amount = 2150m, TaxableAmount = 0m, ExemptAmount = 0m },
            new() { CompanyId = companyId, SeveranceSettlementId = fin1.Id, ConceptCode = "IMSS_RET", ConceptName = "Cuota Obrera IMSS", SatConceptCode = "001", ConceptType = "Deduction", UnitsOrDays = 0, Amount = 450m, TaxableAmount = 0m, ExemptAmount = 0m },
            new() { CompanyId = companyId, SeveranceSettlementId = fin1.Id, ConceptCode = "PRESTAMO_DESC", ConceptName = "Saldo Insoluto Préstamo Personal", SatConceptCode = "004", ConceptType = "Deduction", UnitsOrDays = 0, Amount = 1500m, TaxableAmount = 0m, ExemptAmount = 0m }
        };
        dbContext.SeveranceSettlementConceptItems.AddRange(concepts1);

        var disp1 = new SeveranceTreasuryDisbursement
        {
            CompanyId = companyId,
            DisbursementFolio = $"DISP-FIN-{DateTime.UtcNow.Year}-001",
            SeveranceSettlementId = fin1.Id,
            SettlementFolio = fin1.Folio,
            EmployeeId = fin1.EmployeeId,
            EmployeeFullName = fin1.EmployeeFullName,
            AmountDisbursed = fin1.TotalNetPayable,
            DisbursementType = "Fiscal",
            PaymentMethod = "SPEI",
            BankAccountSource = "BBVA-OPERATIVO-01928374",
            EmployeeDestinationClabe = "012580015948372615",
            SpeiTrackingKey = "SPEI20261014BBVA009827",
            DisbursementDate = DateTime.UtcNow.AddDays(-2),
            DisbursedBy = "Lic. Fernando Vega (Tesorería)",
            Status = "Disbursed"
        };
        dbContext.SeveranceTreasuryDisbursements.Add(disp1);

        var ob1 = new SeveranceEmployerObligationItem
        {
            CompanyId = companyId,
            SeveranceSettlementId = fin1.Id,
            SettlementFolio = fin1.Folio,
            EmployeeId = fin1.EmployeeId,
            EmployeeFullName = fin1.EmployeeFullName,
            ObligationCode = "IMSS_PAT",
            ObligationName = "Cuota Patronal IMSS & RCV Devengada",
            BaseAmount = 735.40m * 6,
            ContributionPercentage = 0.2045m,
            TotalAmount = 902.32m,
            Status = "Provisioned"
        };
        var ob2 = new SeveranceEmployerObligationItem
        {
            CompanyId = companyId,
            SeveranceSettlementId = fin1.Id,
            SettlementFolio = fin1.Folio,
            EmployeeId = fin1.EmployeeId,
            EmployeeFullName = fin1.EmployeeFullName,
            ObligationCode = "INFONAVIT_PAT",
            ObligationName = "Aportación Patronal 5% Infonavit",
            BaseAmount = 735.40m * 6,
            ContributionPercentage = 0.0500m,
            TotalAmount = 220.62m,
            Status = "Provisioned"
        };
        dbContext.SeveranceEmployerObligationItems.AddRange(ob1, ob2);

        await dbContext.SaveChangesAsync();
    }
}
