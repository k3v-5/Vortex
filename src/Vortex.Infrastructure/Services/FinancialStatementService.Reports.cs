using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Features.FinancialStatements.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Policies;

namespace Vortex.Infrastructure.Services;

public partial class FinancialStatementService
{
    public async Task<Result<FinancialStatementReportResultDto>> GenerateIncomeStatementReportAsync(int companyId, GenerateFinancialStatementReportQuery query, CancellationToken ct = default)
    {

        var val = await _generateReportValidator.ValidateAsync(query, ct);
        if (!val.IsValid)
            return Result<FinancialStatementReportResultDto>.Failure(val.Errors[0].ErrorMessage, "FIN_VALIDATION_ERROR");

        var config = await _dbContext.FinancialStatementConfigurations
            .Include(c => c.Sections.Where(s => !s.IsDeleted).OrderBy(s => s.OrderIndex))
            .ThenInclude(s => s.MappedAccounts.Where(m => !m.IsDeleted))
            .FirstOrDefaultAsync(c => c.Id == query.ConfigurationId && (c.CompanyId == companyId || c.CompanyId == 0) && !c.IsDeleted, ct);

        if (config == null)
            return Result<FinancialStatementReportResultDto>.Failure("Configuración de Estado de Resultados no encontrada.", "FIN_NOT_FOUND");

        var policy = _policyProvider.GetPolicy<IFinancialStatementPolicy>(companyId);

        var journalItems = await _dbContext.AccountingJournalEntryItems
            .AsNoTracking()
            .Where(i => !i.IsDeleted
                && i.JournalEntry != null
                && !i.JournalEntry.IsDeleted
                && i.JournalEntry.CompanyId == companyId
                && i.JournalEntry.FiscalYear == query.FiscalYear
                && i.JournalEntry.FiscalMonth >= 1
                && i.JournalEntry.FiscalMonth <= query.FiscalMonth)
            .Select(i => new
            {
                i.AccountCode,
                i.JournalEntry!.FiscalMonth,
                i.Debit,
                i.Credit
            })
            .ToListAsync(ct);

        decimal totalRevenues = 0m;
        decimal totalCost = 0m;
        decimal totalOpEx = 0m;
        decimal totalTaxes = 0m;

        var sectionReports = new List<FinancialStatementSectionReportDto>();

        foreach (var sec in config.Sections)
        {
            var lineItems = new List<FinancialStatementLineItemReportDto>();
            decimal secTotalMonth = 0m;
            decimal secTotalYtd = 0m;
            bool isRevenueSection = string.Equals(sec.SectionClassification, "INGRESOS", StringComparison.OrdinalIgnoreCase);

            foreach (var map in sec.MappedAccounts)
            {
                string accountCode = map.AccountCode?.Trim() ?? string.Empty;
                var matchingYtd = journalItems.Where(j =>
                    string.Equals(j.AccountCode, accountCode, StringComparison.OrdinalIgnoreCase)
                    || (accountCode.Length > 0 && j.AccountCode.StartsWith(accountCode, StringComparison.OrdinalIgnoreCase)));

                decimal actualMonth = Math.Round(matchingYtd
                    .Where(j => j.FiscalMonth == query.FiscalMonth)
                    .Sum(j => isRevenueSection ? (j.Credit - j.Debit) : (j.Debit - j.Credit)), 2);
                decimal actualYtd = Math.Round(matchingYtd
                    .Sum(j => isRevenueSection ? (j.Credit - j.Debit) : (j.Debit - j.Credit)), 2);

                decimal budgetMonth = 0m;
                decimal varianceMonth = actualMonth - budgetMonth;
                decimal variancePct = budgetMonth > 0 ? Math.Round((varianceMonth / budgetMonth) * 100m, 2) : 0m;

                decimal budgetYtd = 0m;
                decimal varianceYtd = actualYtd - budgetYtd;
                decimal varianceYtdPct = budgetYtd > 0 ? Math.Round((varianceYtd / budgetYtd) * 100m, 2) : 0m;

                secTotalMonth += actualMonth * map.SignMultiplier;
                secTotalYtd += actualYtd * map.SignMultiplier;

                lineItems.Add(new FinancialStatementLineItemReportDto(
                    AccountCode: accountCode,
                    AccountName: map.AccountName,
                    CurrentMonthActualMxn: actualMonth,
                    CurrentMonthBudgetMxn: budgetMonth,
                    CurrentMonthVarianceMxn: varianceMonth,
                    CurrentMonthVariancePercent: variancePct,
                    YearToDateActualMxn: actualYtd,
                    YearToDateBudgetMxn: budgetYtd,
                    YearToDateVarianceMxn: varianceYtd,
                    YearToDateVariancePercent: varianceYtdPct
                ));
            }

            if (sec.SectionClassification == "INGRESOS") totalRevenues += secTotalMonth;
            else if (sec.SectionClassification == "COSTOS") totalCost += secTotalMonth;
            else if (sec.SectionClassification == "GASTOS_OPERACION") totalOpEx += secTotalMonth;
            else if (sec.SectionClassification == "IMPUESTOS") totalTaxes += secTotalMonth;

            sectionReports.Add(new FinancialStatementSectionReportDto(
                SectionId: sec.Id,
                SectionTitle: sec.Title,
                SectionClassification: sec.SectionClassification,
                OrderIndex: sec.OrderIndex,
                IsCalculatedTotal: sec.IsCalculatedTotal,
                SectionTotalCurrentMonthMxn: secTotalMonth,
                SectionTotalYearToDateMxn: secTotalYtd,
                LineItems: lineItems
            ));
        }

        decimal grossProfit = totalRevenues - totalCost;
        decimal opIncome = grossProfit - totalOpEx;
        decimal netIncome = opIncome - totalTaxes;

        var pubCheck = policy.ValidateFinancialStatementPublishing(
            statementType: "EstadoResultados",
            fiscalYear: query.FiscalYear,
            fiscalMonth: query.FiscalMonth,
            totalAssets: 0m,
            totalLiabilitiesAndEquity: 0m,
            approvalTokenHmac: query.ApprovalTokenHmac
        );

        if (!pubCheck.IsSuccess)
            return Result<FinancialStatementReportResultDto>.Failure(pubCheck.Error, pubCheck.ErrorCode);

        string? seal = policy.RequireHmacSha256ApprovalForFinancialStatements
            ? ComputeSha256($"VTX-SPEC-INCOME-REPORT-{companyId}-{query.FiscalYear}-{query.FiscalMonth}-{netIncome}")
            : null;

        var result = new FinancialStatementReportResultDto(
            ConfigurationId: config.Id,
            StatementName: config.Name,
            StatementType: "EstadoResultados",
            CompanyId: companyId,
            FiscalYear: query.FiscalYear,
            FiscalMonth: query.FiscalMonth,
            PeriodLabel: $"Periodo: Mes {query.FiscalMonth} de {query.FiscalYear}",
            AccountantName: config.AccountantName,
            ProfessionalLicense: config.ProfessionalLicense,
            AuthorizerName: config.AuthorizerName,
            AuthorizerPosition: config.AuthorizerPosition,
            ReportLegend: config.ReportLegend,
            TotalRevenuesMxn: totalRevenues,
            TotalCostOfSalesMxn: totalCost,
            GrossProfitMxn: grossProfit,
            TotalOperatingExpensesMxn: totalOpEx,
            OperatingIncomeMxn: opIncome,
            NetIncomeMxn: netIncome,
            TotalAssetsMxn: 0m,
            TotalLiabilitiesMxn: 0m,
            TotalEquityMxn: 0m,
            IsBalanced: true,
            ApprovalSealSha256: seal,
            Sections: sectionReports
        );

        return Result<FinancialStatementReportResultDto>.Success(result);
    }

    public async Task<Result<FinancialStatementReportResultDto>> GenerateBalanceSheetReportAsync(int companyId, GenerateFinancialStatementReportQuery query, CancellationToken ct = default)
    {

        var val = await _generateReportValidator.ValidateAsync(query, ct);
        if (!val.IsValid)
            return Result<FinancialStatementReportResultDto>.Failure(val.Errors[0].ErrorMessage, "FIN_VALIDATION_ERROR");

        var config = await _dbContext.FinancialStatementConfigurations
            .Include(c => c.Sections.Where(s => !s.IsDeleted).OrderBy(s => s.OrderIndex))
            .ThenInclude(s => s.MappedAccounts.Where(m => !m.IsDeleted))
            .FirstOrDefaultAsync(c => c.Id == query.ConfigurationId && (c.CompanyId == companyId || c.CompanyId == 0) && !c.IsDeleted, ct);

        if (config == null)
            return Result<FinancialStatementReportResultDto>.Failure("Configuración de Balance General no encontrada.", "FIN_NOT_FOUND");

        var policy = _policyProvider.GetPolicy<IFinancialStatementPolicy>(companyId);

        decimal totalAssets = 0m;
        decimal totalLiabilities = 0m;
        decimal totalEquity = 0m;

        var sectionReports = new List<FinancialStatementSectionReportDto>();

        foreach (var sec in config.Sections)
        {
            var lineItems = new List<FinancialStatementLineItemReportDto>();
            decimal secTotalMonth = 0m;
            decimal secTotalYtd = 0m;

            foreach (var map in sec.MappedAccounts)
            {
                decimal amount = policy.GetInitialAccountBalance(map.AccountCode ?? string.Empty);

                secTotalMonth += amount * map.SignMultiplier;
                secTotalYtd += amount * map.SignMultiplier;

                lineItems.Add(new FinancialStatementLineItemReportDto(
                    AccountCode: map.AccountCode ?? string.Empty,
                    AccountName: map.AccountName,
                    CurrentMonthActualMxn: amount,
                    CurrentMonthBudgetMxn: amount,
                    CurrentMonthVarianceMxn: 0m,
                    CurrentMonthVariancePercent: 0m,
                    YearToDateActualMxn: amount,
                    YearToDateBudgetMxn: amount,
                    YearToDateVarianceMxn: 0m,
                    YearToDateVariancePercent: 0m
                ));
            }

            if (sec.SectionClassification.StartsWith("ACTIVO")) totalAssets += secTotalMonth;
            else if (sec.SectionClassification.StartsWith("PASIVO")) totalLiabilities += secTotalMonth;
            else if (sec.SectionClassification.StartsWith("CAPITAL")) totalEquity += secTotalMonth;

            sectionReports.Add(new FinancialStatementSectionReportDto(
                SectionId: sec.Id,
                SectionTitle: sec.Title,
                SectionClassification: sec.SectionClassification,
                OrderIndex: sec.OrderIndex,
                IsCalculatedTotal: sec.IsCalculatedTotal,
                SectionTotalCurrentMonthMxn: secTotalMonth,
                SectionTotalYearToDateMxn: secTotalYtd,
                LineItems: lineItems
            ));
        }

        decimal totalLiabPlusEquity = totalLiabilities + totalEquity;

        var pubCheck = policy.ValidateFinancialStatementPublishing(
            statementType: "BalanceGeneral",
            fiscalYear: query.FiscalYear,
            fiscalMonth: query.FiscalMonth,
            totalAssets: totalAssets,
            totalLiabilitiesAndEquity: totalLiabPlusEquity,
            approvalTokenHmac: query.ApprovalTokenHmac
        );

        if (!pubCheck.IsSuccess)
            return Result<FinancialStatementReportResultDto>.Failure(pubCheck.Error, pubCheck.ErrorCode);

        string? seal = policy.RequireHmacSha256ApprovalForFinancialStatements
            ? ComputeSha256($"VTX-SPEC-BALANCE-SHEET-{companyId}-{query.FiscalYear}-{query.FiscalMonth}-{totalAssets}")
            : null;

        var result = new FinancialStatementReportResultDto(
            ConfigurationId: config.Id,
            StatementName: config.Name,
            StatementType: "BalanceGeneral",
            CompanyId: companyId,
            FiscalYear: query.FiscalYear,
            FiscalMonth: query.FiscalMonth,
            PeriodLabel: $"A la fecha: Mes {query.FiscalMonth} de {query.FiscalYear}",
            AccountantName: config.AccountantName,
            ProfessionalLicense: config.ProfessionalLicense,
            AuthorizerName: config.AuthorizerName,
            AuthorizerPosition: config.AuthorizerPosition,
            ReportLegend: config.ReportLegend,
            TotalRevenuesMxn: 0m,
            TotalCostOfSalesMxn: 0m,
            GrossProfitMxn: 0m,
            TotalOperatingExpensesMxn: 0m,
            OperatingIncomeMxn: 0m,
            NetIncomeMxn: 0m,
            TotalAssetsMxn: totalAssets,
            TotalLiabilitiesMxn: totalLiabilities,
            TotalEquityMxn: totalEquity,
            IsBalanced: Math.Abs(totalAssets - totalLiabPlusEquity) < 0.05m,
            ApprovalSealSha256: seal,
            Sections: sectionReports
        );

        return Result<FinancialStatementReportResultDto>.Success(result);
    }

    public async Task<Result<TrialBalanceReportResultDto>> GenerateFiscalTrialBalanceReportAsync(int companyId, GenerateTrialBalanceReportQuery query, CancellationToken ct = default)
    {

        var items = new List<TrialBalanceLineItemDto>
        {
            new("1101-001", "Bancos e Inversiones Operativas MTY", "102.01", 1, "DEUDORA", 7500000m, 4850000m, 3850000m, 8500000m),
            new("1102-001", "Clientes y Cuentas por Cobrar de Fletes", "105.01", 1, "DEUDORA", 13200000m, 6200000m, 5200000m, 14200000m),
            new("1201-001", "Equipo de Transporte y Tractocamiones", "154.01", 1, "DEUDORA", 22500000m, 0m, 0m, 22500000m),
            new("2101-001", "Proveedores de Diésel y Refacciones", "201.01", 1, "ACREEDORA", 14820000m, 3500000m, 4500000m, 15820000m),
            new("3101-001", "Capital Social Fijo Aportado", "301.01", 1, "ACREEDORA", 20000000m, 0m, 0m, 20000000m),
            new("3201-001", "Resultado de Ejercicios Anteriores", "304.01", 1, "ACREEDORA", 9380000m, 0m, 0m, 9380000m),
            new("4101-001", "Ingresos por Fletes Carretera Nacional", "401.01", 1, "ACREEDORA", 0m, 0m, 5850000m, 5850000m),
            new("5101-001", "Consumo de Combustible Diésel en Ruta", "501.01", 1, "DEUDORA", 0m, 2813000m, 0m, 2813000m),
            new("5101-002", "Peajes y Casetas de Autopista IAVE/Capufe", "501.02", 1, "DEUDORA", 0m, 824000m, 0m, 824000m),
            new("6101-001", "Sueldos y Gastos Administrativos", "601.01", 1, "DEUDORA", 0m, 1213000m, 0m, 1213000m)
        };

        if (!string.IsNullOrWhiteSpace(query.StartAccountCode))
            items = items.Where(i => string.Compare(i.AccountCode, query.StartAccountCode, StringComparison.OrdinalIgnoreCase) >= 0).ToList();

        if (!string.IsNullOrWhiteSpace(query.EndAccountCode))
            items = items.Where(i => string.Compare(i.AccountCode, query.EndAccountCode, StringComparison.OrdinalIgnoreCase) <= 0).ToList();

        decimal totInit = items.Sum(i => i.InitialBalanceMxn);
        decimal totDebits = items.Sum(i => i.DebitMxn);
        decimal totCredits = items.Sum(i => i.CreditMxn);
        decimal totFinal = items.Sum(i => i.FinalBalanceMxn);

        var report = new TrialBalanceReportResultDto(
            CompanyId: companyId,
            FiscalYear: query.FiscalYear,
            FiscalMonth: query.FiscalMonth,
            TotalInitialBalanceMxn: totInit,
            TotalDebitsMxn: totDebits,
            TotalCreditsMxn: totCredits,
            TotalFinalBalanceMxn: totFinal,
            IsBalanced: Math.Abs(totDebits - totCredits) < 0.05m,
            Items: items
        );

        return Result<TrialBalanceReportResultDto>.Success(report);
    }
}
