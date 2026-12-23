using Vortex.Infrastructure.Data;
using Vortex.Common.Security;
using Vortex.Infrastructure.Policies;
using System;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;

namespace Vortex.Infrastructure.Data.Seeders.ServiceCatalogs;

public static partial class FinancialStatementCatalogSeeder
{
    private static async Task EnsureSeededBalanceAndLedgersAsync(
        VortexDbContext dbContext,
        int companyId,
        DateTime now,
        IFinancialStatementPolicy policy,
        FinancialStatementConfiguration incomeConfig,
        CancellationToken ct)
    {
        var prefix = policy.DefaultPrefix;

        var balanceConfig = new FinancialStatementConfiguration
        {
            CompanyId = companyId,
            Name = $"Balance General Financiero {prefix} 2026",
            StatementType = FinancialStatementType.BalanceGeneral,
            AccountantName = incomeConfig.AccountantName,
            ProfessionalLicense = incomeConfig.ProfessionalLicense,
            AuthorizerName = incomeConfig.AuthorizerName,
            AuthorizerPosition = incomeConfig.AuthorizerPosition,
            ReportLegend = "Estado de Situación Financiera clasificado conforme a NIF B-6.",
            CompareAgainstBudget = false,
            Status = FinancialStatementConfigStatus.Activo,
            ApprovalSealSha256 = policy.RequireHmacSha256ApprovalForFinancialStatements ? AuditDigestHelper.ComputeHexLower($"VTX-SPEC-BALANCE-SHEET-{companyId}-2026") : null,
            CreatedAtUtc = now,
            CreatedBy = "SYSTEM"
        };
        dbContext.FinancialStatementConfigurations.Add(balanceConfig);
        await dbContext.SaveChangesAsync(ct);

        var secActivoCirculante = new FinancialStatementSection
        {
            ConfigurationId = balanceConfig.Id,
            CompanyId = companyId,
            Title = "ACTIVO CIRCULANTE",
            SectionClassification = "ACTIVO_CIRCULANTE",
            OrderIndex = 1m,
            IsCalculatedTotal = false,
            ShowInSummary = true,
            CreatedAtUtc = now,
            CreatedBy = "SYSTEM"
        };

        var secActivoFijo = new FinancialStatementSection
        {
            ConfigurationId = balanceConfig.Id,
            CompanyId = companyId,
            Title = "ACTIVO FIJO Y EQUIPO DE TRANSPORTE",
            SectionClassification = "ACTIVO_FIJO",
            OrderIndex = 2m,
            IsCalculatedTotal = false,
            ShowInSummary = true,
            CreatedAtUtc = now,
            CreatedBy = "SYSTEM"
        };

        var secPasivo = new FinancialStatementSection
        {
            ConfigurationId = balanceConfig.Id,
            CompanyId = companyId,
            Title = "PASIVO A CORTO PLAZO",
            SectionClassification = "PASIVO_CORTO",
            OrderIndex = 3m,
            IsCalculatedTotal = false,
            ShowInSummary = true,
            CreatedAtUtc = now,
            CreatedBy = "SYSTEM"
        };

        var secCapital = new FinancialStatementSection
        {
            ConfigurationId = balanceConfig.Id,
            CompanyId = companyId,
            Title = "CAPITAL CONTABLE",
            SectionClassification = "CAPITAL",
            OrderIndex = 4m,
            IsCalculatedTotal = false,
            ShowInSummary = true,
            CreatedAtUtc = now,
            CreatedBy = "SYSTEM"
        };

        dbContext.FinancialStatementSections.AddRange(secActivoCirculante, secActivoFijo, secPasivo, secCapital);
        await dbContext.SaveChangesAsync(ct);

        var bMap1 = new FinancialStatementAccountMapping
        {
            ConfigurationId = balanceConfig.Id,
            SectionId = secActivoCirculante.Id,
            CompanyId = companyId,
            AccountId = 1101,
            AccountCode = "1101-001",
            AccountName = "Bancos e Inversiones Operativas",
            SignMultiplier = 1,
            IsMajorAccount = true,
            SatGroupingCode = "102.01",
            CreatedAtUtc = now,
            CreatedBy = "SYSTEM"
        };

        var bMap2 = new FinancialStatementAccountMapping
        {
            ConfigurationId = balanceConfig.Id,
            SectionId = secActivoCirculante.Id,
            CompanyId = companyId,
            AccountId = 1102,
            AccountCode = "1102-001",
            AccountName = "Clientes y Cuentas por Cobrar",
            SignMultiplier = 1,
            IsMajorAccount = true,
            SatGroupingCode = "105.01",
            CreatedAtUtc = now,
            CreatedBy = "SYSTEM"
        };

        var bMap3 = new FinancialStatementAccountMapping
        {
            ConfigurationId = balanceConfig.Id,
            SectionId = secActivoFijo.Id,
            CompanyId = companyId,
            AccountId = 1201,
            AccountCode = "1201-001",
            AccountName = "Equipo de Transporte y Tractocamiones",
            SignMultiplier = 1,
            IsMajorAccount = true,
            SatGroupingCode = "154.01",
            CreatedAtUtc = now,
            CreatedBy = "SYSTEM"
        };

        var bMap4 = new FinancialStatementAccountMapping
        {
            ConfigurationId = balanceConfig.Id,
            SectionId = secPasivo.Id,
            CompanyId = companyId,
            AccountId = 2101,
            AccountCode = "2101-001",
            AccountName = "Proveedores de Diésel y Refacciones",
            SignMultiplier = 1,
            IsMajorAccount = true,
            SatGroupingCode = "201.01",
            CreatedAtUtc = now,
            CreatedBy = "SYSTEM"
        };

        var bMap5 = new FinancialStatementAccountMapping
        {
            ConfigurationId = balanceConfig.Id,
            SectionId = secCapital.Id,
            CompanyId = companyId,
            AccountId = 3101,
            AccountCode = "3101-001",
            AccountName = "Capital Social Aportado",
            SignMultiplier = 1,
            IsMajorAccount = true,
            SatGroupingCode = "301.01",
            CreatedAtUtc = now,
            CreatedBy = "SYSTEM"
        };

        var bMap6 = new FinancialStatementAccountMapping
        {
            ConfigurationId = balanceConfig.Id,
            SectionId = secCapital.Id,
            CompanyId = companyId,
            AccountId = 3201,
            AccountCode = "3201-001",
            AccountName = "Resultado de Ejercicios Anteriores",
            SignMultiplier = 1,
            IsMajorAccount = true,
            SatGroupingCode = "304.01",
            CreatedAtUtc = now,
            CreatedBy = "SYSTEM"
        };

        dbContext.FinancialStatementAccountMappings.AddRange(bMap1, bMap2, bMap3, bMap4, bMap5, bMap6);

        var param1 = new CompanyAccountingParameter
        {
            CompanyId = companyId,
            Grouping = "RESULTADOS",
            ParameterKey = "CTA_UTILIDAD_EJERCICIO",
            PossibleValues = "Cuentas de Capital (3201.*)",
            CaptureValueAllowed = true,
            ManualCaptureAllowed = false,
            ParameterValue = "3201-002",
            RequiresAccountCode = true,
            AccountId = 3202,
            AccountCode = "3201-002",
            AccountName = "Utilidad Neta del Ejercicio",
            Description = "Cuenta contable donde se acredita automáticamente el resultado neto al cierre.",
            Status = "ACTIVO",
            CreatedAtUtc = now,
            CreatedBy = "SYSTEM"
        };

        var param2 = new CompanyAccountingParameter
        {
            CompanyId = companyId,
            Grouping = "RESULTADOS",
            ParameterKey = "CTA_PERDIDA_EJERCICIO",
            PossibleValues = "Cuentas de Capital (3202.*)",
            CaptureValueAllowed = true,
            ManualCaptureAllowed = false,
            ParameterValue = "3202-001",
            RequiresAccountCode = true,
            AccountId = 3203,
            AccountCode = "3202-001",
            AccountName = "Pérdida Neta del Ejercicio",
            Description = "Cuenta contable donde se debitan los saldos deudores de resultados al cierre.",
            Status = "ACTIVO",
            CreatedAtUtc = now,
            CreatedBy = "SYSTEM"
        };

        var param3 = new CompanyAccountingParameter
        {
            CompanyId = companyId,
            Grouping = "BALANZA",
            ParameterKey = "VALIDA_CODIGO_SAT_ANEXO24",
            PossibleValues = "SI / NO",
            CaptureValueAllowed = true,
            ManualCaptureAllowed = true,
            ParameterValue = policy.DefaultStrictClosingControl,
            RequiresAccountCode = false,
            Description = "Obliga a que toda cuenta afectable en balanza cuente con código SAT asignado.",
            Status = "ACTIVO",
            CreatedAtUtc = now,
            CreatedBy = "SYSTEM"
        };

        var param4 = new CompanyAccountingParameter
        {
            CompanyId = companyId,
            Grouping = "POLIZAS",
            ParameterKey = "BLOQUEO_DIAS_CIERRE_MES",
            PossibleValues = "5, 10, 15",
            CaptureValueAllowed = true,
            ManualCaptureAllowed = true,
            ParameterValue = policy.DefaultMonthlyGraceDaysParam,
            RequiresAccountCode = false,
            Description = "Días hábiles máximos posteriores al fin de mes para captura o modificación de pólizas.",
            Status = "ACTIVO",
            CreatedAtUtc = now,
            CreatedBy = "SYSTEM"
        };

        dbContext.CompanyAccountingParameters.AddRange(param1, param2, param3, param4);

        string[] months = { "Enero", "Febrero", "Marzo", "Abril", "Mayo", "Junio", "Julio", "Agosto", "Septiembre", "Octubre", "Noviembre", "Diciembre" };
        for (int m = 1; m <= 12; m++)
        {
            bool isClosed = m <= 9;
            var period = new AccountingPeriodControl
            {
                CompanyId = companyId,
                FiscalYear = 2026,
                FiscalMonth = m,
                MonthName = months[m - 1],
                Status = isClosed ? "Cerrado" : "Abierto",
                ClosedAtUtc = isClosed ? now.AddDays(-30 * (10 - m)) : null,
                ClosedByUser = isClosed ? "AdminContabilidad" : null,
                TotalDebitsMxn = 1250000m + (m * 45000m),
                TotalCreditsMxn = 1250000m + (m * 45000m),
                NetIncomeMxn = 185000m + (m * 12000m),
                ClosingHashSha256 = isClosed ? AuditDigestHelper.ComputeHexLower($"CLOSING-{companyId}-2026-{m}") : null,
                CreatedAtUtc = now,
                CreatedBy = "SYSTEM"
            };
            dbContext.AccountingPeriodControls.Add(period);
        }

        var aux1 = new AccountingAuxiliaryLedgerEntry
        {
            CompanyId = companyId,
            JournalEntryId = 8801,
            JournalEntryFolio = $"POL-DIAR-2026-10-00{companyId}1",
            JournalEntryType = "DIARIO",
            EntryDateUtc = now.AddDays(-5),
            FiscalYear = 2026,
            FiscalMonth = 10,
            AccountCode = "4101-001",
            AccountName = "Ingresos por Fletes Carretera Nacional",
            CostCenterCode = "CC-MTY-01",
            BeneficiaryName = "Auto Express Internacional S.A. de C.V.",
            Reference = "FAC-CFDI-99412",
            Concept = "Flete viaje Monterrey - Nuevo Laredo orden #78412",
            DebitMxn = 0m,
            CreditMxn = 48500m,
            RunningBalanceMxn = 48500m,
            IsFiscal = true,
            CfdiUuid = Guid.NewGuid().ToString("D").ToUpper(),
            Status = "APLICADA",
            CreatedAtUtc = now,
            CreatedBy = "SYSTEM"
        };

        var aux2 = new AccountingAuxiliaryLedgerEntry
        {
            CompanyId = companyId,
            JournalEntryId = 8802,
            JournalEntryFolio = $"POL-EGRE-2026-10-00{companyId}2",
            JournalEntryType = "EGRESO",
            EntryDateUtc = now.AddDays(-4),
            FiscalYear = 2026,
            FiscalMonth = 10,
            AccountCode = "5101-001",
            AccountName = "Consumo de Combustible Diésel en Ruta",
            CostCenterCode = "CC-FLOTA-02",
            BeneficiaryName = "Estación de Servicio Pemex Matehuala",
            Reference = "TKT-DIESEL-4481",
            Concept = "Carga de 650 litros de diésel unidad #304",
            DebitMxn = 16250m,
            CreditMxn = 0m,
            RunningBalanceMxn = 16250m,
            IsFiscal = true,
            CfdiUuid = Guid.NewGuid().ToString("D").ToUpper(),
            Status = "APLICADA",
            CreatedAtUtc = now,
            CreatedBy = "SYSTEM"
        };

        var aux3 = new AccountingAuxiliaryLedgerEntry
        {
            CompanyId = companyId,
            JournalEntryId = 8803,
            JournalEntryFolio = $"POL-EGRE-2026-10-00{companyId}3",
            JournalEntryType = "EGRESO",
            EntryDateUtc = now.AddDays(-3),
            FiscalYear = 2026,
            FiscalMonth = 10,
            AccountCode = "5101-002",
            AccountName = "Peajes y Casetas de Autopista IAVE/Capufe",
            CostCenterCode = "CC-FLOTA-02",
            BeneficiaryName = "Capufe Carreteras y Puentes Federales",
            Reference = "TAG-IAVE-8841",
            Concept = "Recarga y cruce casetas autopista Saltillo-MTY",
            DebitMxn = 4320m,
            CreditMxn = 0m,
            RunningBalanceMxn = 20570m,
            IsFiscal = true,
            CfdiUuid = Guid.NewGuid().ToString("D").ToUpper(),
            Status = "APLICADA",
            CreatedAtUtc = now,
            CreatedBy = "SYSTEM"
        };

        dbContext.AccountingAuxiliaryLedgerEntries.AddRange(aux1, aux2, aux3);
        await dbContext.SaveChangesAsync(ct);
    }
}
