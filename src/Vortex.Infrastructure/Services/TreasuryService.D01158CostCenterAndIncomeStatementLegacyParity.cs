using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Application.Validators;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class TreasuryService
{
    public async Task<Result<CostCenterSpecificationsGroupedLegacyDto>> QueryCostCenterSpecificationsLegacyAsync(
        int companyId,
        string? costCenterCode = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<CostCenterSpecificationsGroupedLegacyDto>.Failure("CompanyId es obligatorio.", "VALIDATION_ERROR");

        var query = _context.CostCenterSpecificationDetailRecords
            .AsNoTracking()
            .Where(x => !x.IsDeleted && x.CompanyId == companyId);

        if (!string.IsNullOrWhiteSpace(costCenterCode))
            query = query.Where(x => x.CostCenterCode == costCenterCode.Trim().ToUpperInvariant());

        var rows = await query.OrderBy(x => x.ItemNumber).ThenBy(x => x.EntityName).ToListAsync(ct);
        var dtos = rows.Select(MapCostCenterSpecDto).ToList();

        var bases = dtos.Where(d => d.SpecCategory == "BASE").ToList();
        var madrinas = dtos.Where(d => d.SpecCategory == "MADRINA").ToList();
        var workers = dtos.Where(d => d.SpecCategory == "TRABAJADOR").ToList();

        return Result<CostCenterSpecificationsGroupedLegacyDto>.Success(new CostCenterSpecificationsGroupedLegacyDto(
            bases.Sum(b => b.Amount),
            madrinas.Sum(m => m.Amount),
            workers.Sum(w => w.Amount),
            bases,
            madrinas,
            workers));
    }

    public async Task<Result<CostCenterSpecificationLineLegacyDto>> UpsertCostCenterSpecificationLegacyAsync(
        UpsertCostCenterSpecificationLegacyRequest request,
        CancellationToken ct = default)
    {
        var val = await new UpsertCostCenterSpecificationLegacyRequestValidator().ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<CostCenterSpecificationLineLegacyDto>.Failure(val.Errors[0].ErrorMessage, "VALIDATION_ERROR");

        var nowUtc = DateTime.UtcNow;
        var category = request.SpecCategory.Trim().ToUpperInvariant();
        var ccCode = request.CostCenterCode.Trim().ToUpperInvariant();
        var entityName = request.EntityName.Trim();

        var entity = await _context.CostCenterSpecificationDetailRecords
            .FirstOrDefaultAsync(x => !x.IsDeleted && x.CompanyId == request.CompanyId
                && x.SpecCategory == category && x.CostCenterCode == ccCode && x.EntityName == entityName, ct);

        if (entity == null)
        {
            entity = new CostCenterSpecificationDetailRecord
            {
                CompanyId = request.CompanyId,
                SpecCategory = category,
                CostCenterCode = ccCode,
                EntityName = entityName,
                CreatedBy = request.User.Trim(),
                CreatedAtUtc = nowUtc
            };
            _context.CostCenterSpecificationDetailRecords.Add(entity);
        }

        entity.ItemNumber = request.ItemNumber;
        entity.Amount = request.Amount;
        entity.IsActive = request.IsActive;
        entity.UpdatedBy = request.User.Trim();
        entity.UpdatedAtUtc = nowUtc;

        await _context.SaveChangesAsync(ct);
        return Result<CostCenterSpecificationLineLegacyDto>.Success(MapCostCenterSpecDto(entity));
    }

    public async Task<Result<IncomeStatementReportSummaryLegacyDto>> QueryIncomeStatementReportLegacyAsync(
        int companyId,
        int reportConfigId,
        int periodYear,
        int periodMonth,
        int? costCenterId = null,
        bool compareAgainstBudget = false,
        CancellationToken ct = default)
    {
        if (companyId <= 0 || reportConfigId <= 0)
            return Result<IncomeStatementReportSummaryLegacyDto>.Failure("CompanyId y ReportConfigId son obligatorios.", "VALIDATION_ERROR");

        var query = _context.IncomeStatementReportLineRecords
            .AsNoTracking()
            .Where(x => !x.IsDeleted && x.CompanyId == companyId && x.ReportConfigId == reportConfigId
                && x.PeriodYear == periodYear && x.PeriodMonth == periodMonth);

        if (costCenterId.HasValue && costCenterId.Value > 0)
            query = query.Where(x => x.CostCenterId == costCenterId.Value);

        var rows = await query.OrderBy(x => x.SubtitleGroup).ThenBy(x => x.ConceptCode).ToListAsync(ct);
        string stmtType = rows.Count > 0 ? rows[0].StatementType : "ESTADO DE RESULTADOS";
        bool showSwitch = stmtType.Equals("BALANCE GENERAL", StringComparison.OrdinalIgnoreCase);

        var lines = rows.Select(r =>
        {
            decimal variance = compareAgainstBudget ? r.ActualAmount - r.BudgetAmount : 0m;
            decimal costPerKm = r.KilometersTotal > 0m ? Math.Round(r.ActualAmount / r.KilometersTotal, 4) : 0m;
            decimal budgetPerKm = compareAgainstBudget && r.KilometersTotal > 0m ? Math.Round(r.BudgetAmount / r.KilometersTotal, 4) : 0m;

            return new IncomeStatementReportRowLegacyDto(
                r.Id, r.ConceptId, r.ConceptCode, r.ConceptName, r.SubtitleGroup,
                r.ActualAmount, compareAgainstBudget ? r.BudgetAmount : 0m, variance,
                r.KilometersTotal, costPerKm, budgetPerKm, r.DrilldownToken);
        }).ToList();

        return Result<IncomeStatementReportSummaryLegacyDto>.Success(new IncomeStatementReportSummaryLegacyDto(
            stmtType,
            showSwitch,
            compareAgainstBudget,
            lines.Sum(l => l.ActualAmount),
            lines.Sum(l => l.BudgetAmount),
            lines.Sum(l => l.VarianceAmount),
            lines));
    }

    public async Task<Result<IncomeStatementReportRowLegacyDto>> UpsertIncomeStatementLineLegacyAsync(
        UpsertIncomeStatementLineLegacyRequest request,
        CancellationToken ct = default)
    {
        var val = await new UpsertIncomeStatementLineLegacyRequestValidator().ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<IncomeStatementReportRowLegacyDto>.Failure(val.Errors[0].ErrorMessage, "VALIDATION_ERROR");

        var nowUtc = DateTime.UtcNow;
        var code = request.ConceptCode.Trim().ToUpperInvariant();
        var entity = await _context.IncomeStatementReportLineRecords
            .FirstOrDefaultAsync(x => !x.IsDeleted && x.CompanyId == request.CompanyId
                && x.ReportConfigId == request.ReportConfigId && x.CostCenterId == request.CostCenterId
                && x.PeriodYear == request.PeriodYear && x.PeriodMonth == request.PeriodMonth && x.ConceptCode == code, ct);

        if (entity == null)
        {
            entity = new IncomeStatementReportLineRecord
            {
                CompanyId = request.CompanyId,
                ReportConfigId = request.ReportConfigId,
                CostCenterId = request.CostCenterId,
                PeriodYear = request.PeriodYear,
                PeriodMonth = request.PeriodMonth,
                ConceptCode = code,
                CreatedBy = request.User.Trim(),
                CreatedAtUtc = nowUtc
            };
            _context.IncomeStatementReportLineRecords.Add(entity);
        }

        entity.ConceptId = request.ConceptId;
        entity.ConceptName = request.ConceptName.Trim();
        entity.SubtitleGroup = request.SubtitleGroup.Trim();
        entity.StatementType = string.IsNullOrWhiteSpace(request.StatementType) ? "ESTADO DE RESULTADOS" : request.StatementType.Trim().ToUpperInvariant();
        entity.ActualAmount = request.ActualAmount;
        entity.BudgetAmount = request.BudgetAmount;
        entity.KilometersTotal = request.KilometersTotal;
        entity.DrilldownToken = request.DrilldownToken?.Trim();
        entity.UpdatedBy = request.User.Trim();
        entity.UpdatedAtUtc = nowUtc;

        await _context.SaveChangesAsync(ct);

        decimal costPerKm = entity.KilometersTotal > 0m ? Math.Round(entity.ActualAmount / entity.KilometersTotal, 4) : 0m;
        decimal budgetPerKm = entity.KilometersTotal > 0m ? Math.Round(entity.BudgetAmount / entity.KilometersTotal, 4) : 0m;
        return Result<IncomeStatementReportRowLegacyDto>.Success(new IncomeStatementReportRowLegacyDto(
            entity.Id, entity.ConceptId, entity.ConceptCode, entity.ConceptName, entity.SubtitleGroup,
            entity.ActualAmount, entity.BudgetAmount, entity.ActualAmount - entity.BudgetAmount,
            entity.KilometersTotal, costPerKm, budgetPerKm, entity.DrilldownToken));
    }

    private static CostCenterSpecificationLineLegacyDto MapCostCenterSpecDto(CostCenterSpecificationDetailRecord x)
    {
        return new CostCenterSpecificationLineLegacyDto(
            x.Id, x.SpecCategory, x.ItemNumber, x.EntityName, x.CostCenterCode, x.Amount, x.IsActive);
    }
}
