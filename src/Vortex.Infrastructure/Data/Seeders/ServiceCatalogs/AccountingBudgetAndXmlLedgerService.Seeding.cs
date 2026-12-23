using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;

namespace Vortex.Infrastructure.Services;

public partial class AccountingBudgetAndXmlLedgerService
{
    private async Task EnsureSeedDataAsync(int companyId, CancellationToken ct)
    {
        var hasBudgets = await _db.AccountingAnnualBudgets.IgnoreQueryFilters()
            .AnyAsync(x => x.CompanyId == companyId && !x.IsDeleted, ct);

        if (hasBudgets)
            return;

        var policy = _policyProvider.GetPolicy<IAccountingBudgetAndXmlLedgerPolicy>(companyId);
        var company = await _db.Companies.IgnoreQueryFilters()
            .FirstOrDefaultAsync(c => c.Id == companyId, ct);
        var rfc = !string.IsNullOrWhiteSpace(company?.Rfc)
            ? company.Rfc.Trim().ToUpperInvariant()
            : "VTX850321B71";

        var budgets = new List<AccountingAnnualBudget>
        {
            new()
            {
                CompanyId = companyId,
                FiscalYear = 2026,
                AccountId = 50101,
                AccountCode = "501-01-001",
                AccountName = "Combustibles y Lubricantes Flota Tractocamiones",
                CostCenterCode = "CC-OPER-NORTE",
                JanuaryBudget = 450000m, FebruaryBudget = 450000m, MarchBudget = 450000m,
                AprilBudget = 450000m, MayBudget = 450000m, JuneBudget = 450000m,
                JulyBudget = 450000m, AugustBudget = 450000m, SeptemberBudget = 450000m,
                OctoberBudget = 450000m, NovemberBudget = 450000m, DecemberBudget = 450000m,
                TotalAnnualBudget = 5400000m,
                ExecutedAmountYtd = 3850000m,
                RemainingBudgetAmount = 1550000m,
                ExecutionPercentage = 71.30m,
                Status = "ACTIVO",
                Notes = "Presupuesto maestro diésel ULSD y urea AdBlue"
            },
            new()
            {
                CompanyId = companyId,
                FiscalYear = 2026,
                AccountId = 50102,
                AccountCode = "501-02-004",
                AccountName = "Mantenimiento Preventivo y Refacciones de Taller",
                CostCenterCode = "CC-MTTO-CENTRAL",
                JanuaryBudget = 180000m, FebruaryBudget = 180000m, MarchBudget = 180000m,
                AprilBudget = 180000m, MayBudget = 180000m, JuneBudget = 180000m,
                JulyBudget = 180000m, AugustBudget = 180000m, SeptemberBudget = 180000m,
                OctoberBudget = 180000m, NovemberBudget = 180000m, DecemberBudget = 180000m,
                TotalAnnualBudget = 2160000m,
                ExecutedAmountYtd = 1490000m,
                RemainingBudgetAmount = 670000m,
                ExecutionPercentage = 68.98m,
                Status = "ACTIVO",
                Notes = "Partida para motores Cummins X15 y frenos ABS"
            }
        };
        await _db.AccountingAnnualBudgets.AddRangeAsync(budgets, ct);

        var periods = new List<AccountingPeriodBalanceRecord>
        {
            new()
            {
                CompanyId = companyId,
                FiscalYear = 2026,
                FiscalMonth = 9,
                AccountId = 10201,
                AccountCode = "102-01-001",
                AccountName = "Bancos Nacionales Banorte M.N.",
                SatGroupCode = "102.01",
                OpeningBalance = 8450000m,
                TotalDebits = 4120000m,
                TotalCredits = 3690000m,
                ClosingBalance = 8880000m,
                IsFiscalReconciled = true,
                PeriodLockStatus = "CERRADO_DEFINITIVO",
                LockedModulesList = "BANCOS,CXP,CXC,NOMINA,FACTURACION,ALMACEN"
            },
            new()
            {
                CompanyId = companyId,
                FiscalYear = 2026,
                FiscalMonth = 10,
                AccountId = 10201,
                AccountCode = "102-01-001",
                AccountName = "Bancos Nacionales Banorte M.N.",
                SatGroupCode = "102.01",
                OpeningBalance = 8880000m,
                TotalDebits = 2150000m,
                TotalCredits = 1780000m,
                ClosingBalance = 9250000m,
                IsFiscalReconciled = true,
                PeriodLockStatus = "ABIERTO",
                LockedModulesList = ""
            }
        };
        await _db.AccountingPeriodBalanceRecords.AddRangeAsync(periods, ct);

        var parameters = new List<CompanyAccountingParameterRecord>
        {
            new()
            {
                CompanyId = companyId,
                ParameterGroup = "CIERRE_EJERCICIO",
                ParameterKey = "CTA_RESULTADO_EJERCICIO",
                ParameterValue = "304-01-001",
                PossibleValues = "304-01-001,304-02-001",
                RequiresAccountingAccount = true,
                LinkedAccountId = 30401,
                LinkedAccountCode = "304-01-001",
                Description = "Cuenta contable concentradora para póliza de cierre anual de resultados",
                AllowManualOverride = false,
                IsActive = true
            },
            new()
            {
                CompanyId = companyId,
                ParameterGroup = "IMPUESTOS_FEDERALES",
                ParameterKey = "CTA_IVA_RETENIDO_4_FLETE",
                ParameterValue = "213-02-004",
                PossibleValues = "213-02-004",
                RequiresAccountingAccount = true,
                LinkedAccountId = 21302,
                LinkedAccountCode = "213-02-004",
                Description = "Cuenta puente de IVA Retenido 4% Autotransporte Federal (LIVA Art. 1-A)",
                AllowManualOverride = false,
                IsActive = true
            }
        };
        await _db.CompanyAccountingParameterRecords.AddRangeAsync(parameters, ct);

        var mappings = new List<EmployerContributionAccountMapping>
        {
            new()
            {
                CompanyId = companyId,
                PayrollConceptCode = "APORT-IMSS-PAT",
                ContributionName = "Cuota Patronal IMSS Enfermedades y Maternidad / Riesgo de Trabajo",
                DebitAccountCode = "502-01-010",
                CreditAccountCode = "211-03-001",
                DebitAccountId = 50201,
                CreditAccountId = 21103,
                ContributionRatePercentage = 14.85m,
                IsActive = true,
                Notes = "Provisión automática desde timbrado de nómina"
            },
            new()
            {
                CompanyId = companyId,
                PayrollConceptCode = "APORT-INFONAVIT-5",
                ContributionName = "Aportación Patronal INFONAVIT Vivienda 5%",
                DebitAccountCode = "502-01-012",
                CreditAccountCode = "211-03-005",
                DebitAccountId = 50202,
                CreditAccountId = 21105,
                ContributionRatePercentage = 5.00m,
                IsActive = true,
                Notes = "Bimestral SUA / INFONAVIT"
            },
            new()
            {
                CompanyId = companyId,
                PayrollConceptCode = "APORT-ISN-ESTATAL",
                ContributionName = "Impuesto Sobre Nóminas Estatal (ISN)",
                DebitAccountCode = "502-01-015",
                CreditAccountCode = "213-04-001",
                DebitAccountId = 50203,
                CreditAccountId = 21304,
                ContributionRatePercentage = policy.GetDefaultEmployerIsnPercentage(),
                IsActive = true,
                Notes = "Tasa estatal vigente según política fiscal de empresa"
            }
        };
        await _db.EmployerContributionAccountMappings.AddRangeAsync(mappings, ct);

        var seal1 = policy.ComputeAuditFolio(rfc, 2026, 9, "BALANZA_COMPROBACION", "N");
        var submissions = new List<SatElectronicAccountingXmlSubmission>
        {
            new()
            {
                CompanyId = companyId,
                SubmissionFolio = $"SAT-XML-{companyId}-202609-BN",
                Rfc = rfc,
                FiscalYear = 2026,
                FiscalMonth = 9,
                DocumentType = "BALANZA_COMPROBACION",
                SendType = "N",
                RequestType = "NA",
                SchemaVersion = "1.3",
                TotalAccountsOrPolicies = 248,
                XmlPayloadHashSha256 = seal1,
                XmlContentPreview = $"<?xml version=\"1.0\" encoding=\"UTF-8\"?><BCE:Balanza Version=\"1.3\" RFC=\"{rfc}\" Mes=\"09\" Anio=\"2026\" TipoEnvio=\"N\" />",
                SatDigitalSeal = seal1,
                Status = "ACEPTADO_SAT"
            },
            new()
            {
                CompanyId = companyId,
                SubmissionFolio = $"SAT-XML-{companyId}-202609-CT",
                Rfc = rfc,
                FiscalYear = 2026,
                FiscalMonth = 9,
                DocumentType = "CATALOGO_CUENTAS",
                SendType = "N",
                RequestType = "NA",
                SchemaVersion = "1.3",
                TotalAccountsOrPolicies = 412,
                XmlPayloadHashSha256 = policy.ComputeAuditFolio(rfc, 2026, 9, "CATALOGO_CUENTAS", "N"),
                XmlContentPreview = $"<?xml version=\"1.0\" encoding=\"UTF-8\"?><catalogocuentas:Catalogo Version=\"1.3\" RFC=\"{rfc}\" Mes=\"09\" Anio=\"2026\" />",
                SatDigitalSeal = policy.ComputeAuditFolio(rfc, 2026, 9, "CATALOGO_CUENTAS", "N"),
                Status = "ACEPTADO_SAT"
            }
        };
        await _db.SatElectronicAccountingXmlSubmissions.AddRangeAsync(submissions, ct);

        var batches = new List<JournalPolicyRegenerationBatch>
        {
            new()
            {
                CompanyId = companyId,
                BatchFolio = $"REG-PLZ-{companyId}-202610-001",
                OperationType = "REGENERACION_AUTOMATICA",
                SourceModule = "FACTURACION",
                FiscalYear = 2026,
                FiscalMonth = 10,
                TotalPoliciesProcessed = 85,
                TotalDebitsAmount = 3450200.50m,
                TotalCreditsAmount = 3450200.50m,
                ValidationErrorsCount = 0,
                ExecutionLog = "85 pólizas de ingresos CFDI 4.0 regeneradas y conciliadas al 100% con partida doble.",
                IntegritySignatureSha256 = ComputeSha256($"REG-{companyId}-202610-001"),
                Status = "COMPLETADO"
            }
        };
        await _db.JournalPolicyRegenerationBatches.AddRangeAsync(batches, ct);

        await _db.SaveChangesAsync(ct);
    }
}
