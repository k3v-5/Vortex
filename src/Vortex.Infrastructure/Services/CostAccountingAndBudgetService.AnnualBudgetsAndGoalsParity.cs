using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Application.Features.CostAccountingAndBudget.DTOs;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class CostAccountingAndBudgetService
{
    public async Task<Result<IReadOnlyList<AnnualBudgetDto>>> GetAnnualBudgetLegacyByYearAsync(
        int companyId,
        int fiscalYear,
        CancellationToken cancellationToken = default)
    {
        if (companyId <= 0)
            return Result<IReadOnlyList<AnnualBudgetDto>>.Failure("Empresa requerida.");
        if (fiscalYear <= 0)
            return Result<IReadOnlyList<AnnualBudgetDto>>.Failure("Ocurrio un error al procesar los datos, por favor contacte a soporte");

        var items = await _dbContext.AnnualBudgets
            .AsNoTracking()
            .Where(b => b.CompanyId == companyId && b.FiscalYear == fiscalYear && !b.IsDeleted)
            .OrderBy(b => b.AccountCode)
            .Select(b => MapAnnualBudgetDto(b))
            .ToListAsync(cancellationToken);

        return Result<IReadOnlyList<AnnualBudgetDto>>.Success(items);
    }

    public async Task<Result<SaveAnnualBudgetBatchLegacyResultDto>> SaveAnnualBudgetBatchLegacyAsync(
        SaveAnnualBudgetBatchLegacyRequest request,
        CancellationToken cancellationToken = default)
    {
        if (request == null || request.CompanyId <= 0)
            return Result<SaveAnnualBudgetBatchLegacyResultDto>.Failure("Empresa requerida.");
        if (request.FiscalYear <= 0)
            return Result<SaveAnnualBudgetBatchLegacyResultDto>.Failure("Año fiscal inválido.");
        if (request.Rows == null || request.Rows.Count == 0)
            return Result<SaveAnnualBudgetBatchLegacyResultDto>.Failure("Ocurrio un error al procesar los datos, por favor contacte a soporte");

        var eaAccounts = await _dbContext.AccountingAccounts
            .AsNoTracking()
            .Where(a => a.CompanyId == request.CompanyId && a.Status != "INACTIVA")
            .Select(a => new { a.Id, a.AccountNumber, a.AccountName })
            .ToListAsync(cancellationToken);

        var chartAccounts = await _dbContext.ChartOfAccounts
            .AsNoTracking()
            .Where(a => a.CompanyId == request.CompanyId && a.IsActive && !a.IsDeleted)
            .Select(a => new { a.Id, a.AccountNumber, a.AccountName })
            .ToListAsync(cancellationToken);

        var catalog = new Dictionary<string, (int Id, string Name)>(StringComparer.OrdinalIgnoreCase);
        foreach (var c in chartAccounts)
            catalog[c.AccountNumber.Trim()] = (c.Id, c.AccountName);
        foreach (var a in eaAccounts)
            catalog[a.AccountNumber.Trim()] = (a.Id, a.AccountName);

        var errors = new List<LegacyBudgetImportErrorDto>();
        for (var i = 0; i < request.Rows.Count; i++)
        {
            var code = (request.Rows[i].AccountCode ?? string.Empty).Trim();
            if (string.IsNullOrWhiteSpace(code))
            {
                errors.Add(new LegacyBudgetImportErrorDto(i + 1, code, "La clave de cuenta es obligatoria."));
                continue;
            }
            if (!catalog.ContainsKey(code))
            {
                errors.Add(new LegacyBudgetImportErrorDto(i + 1, code, $"La cuenta '{code}' no existe en el catálogo contable de la empresa."));
            }
        }

        if (errors.Count > 0)
        {
            return Result<SaveAnnualBudgetBatchLegacyResultDto>.Success(
                new SaveAnnualBudgetBatchLegacyResultDto(
                    false,
                    "Informacion no actualizada. Consulte el detalle en la pantalla.",
                    0,
                    errors));
        }

        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        var now = DateTime.UtcNow;
        var existing = await _dbContext.AnnualBudgets
            .Where(b => b.CompanyId == request.CompanyId && b.FiscalYear == request.FiscalYear && !b.IsDeleted)
            .ToListAsync(cancellationToken);

        var existingByCode = existing.ToDictionary(b => b.AccountCode.Trim(), StringComparer.OrdinalIgnoreCase);

        foreach (var row in request.Rows)
        {
            var code = row.AccountCode.Trim();
            var match = catalog[code];
            var total = row.January + row.February + row.March + row.April + row.May + row.June +
                        row.July + row.August + row.September + row.October + row.November + row.December;

            if (existingByCode.TryGetValue(code, out var budget))
            {
                budget.AccountId = match.Id;
                budget.AccountDescription = string.IsNullOrWhiteSpace(row.AccountDescription) ? match.Name : row.AccountDescription.Trim();
                ApplyAnnualBudgetMonths(budget, row, total, actor, now);
            }
            else
            {
                var created = new AnnualBudget
                {
                    CompanyId = request.CompanyId,
                    FiscalYear = request.FiscalYear,
                    AccountId = match.Id,
                    AccountCode = code,
                    AccountDescription = string.IsNullOrWhiteSpace(row.AccountDescription) ? match.Name : row.AccountDescription.Trim(),
                    Status = "Autorizado",
                    CreatedAtUtc = now,
                    CreatedBy = actor
                };
                ApplyAnnualBudgetMonths(created, row, total, actor, now);
                existingByCode[code] = created;
                _dbContext.AnnualBudgets.Add(created);
            }
        }

        await _dbContext.SaveChangesAsync(cancellationToken);

        return Result<SaveAnnualBudgetBatchLegacyResultDto>.Success(
            new SaveAnnualBudgetBatchLegacyResultDto(
                true,
                "Informacion actualizada correctamente.",
                request.Rows.Count,
                Array.Empty<LegacyBudgetImportErrorDto>()));
    }

    public async Task<Result<IReadOnlyList<BudgetOperationalGoalDto>>> GetBudgetGoalsLegacyByYearAsync(
        int companyId,
        int fiscalYear,
        CancellationToken cancellationToken = default)
    {
        if (companyId <= 0)
            return Result<IReadOnlyList<BudgetOperationalGoalDto>>.Failure("Empresa requerida.");
        if (fiscalYear <= 0)
            return Result<IReadOnlyList<BudgetOperationalGoalDto>>.Failure("Año fiscal inválido.");

        var items = await _dbContext.BudgetOperationalGoals
            .AsNoTracking()
            .Where(g => g.CompanyId == companyId && g.FiscalYear == fiscalYear && !g.IsDeleted)
            .OrderBy(g => g.ConceptCode)
            .Select(g => new BudgetOperationalGoalDto(
                g.Id, g.CompanyId, g.FiscalYear, g.ConceptId, g.ConceptCode, g.ConceptName,
                g.UnitOfMeasure, g.TargetCategory, g.JanuaryTarget, g.FebruaryTarget, g.MarchTarget,
                g.AprilTarget, g.MayTarget, g.JuneTarget, g.JulyTarget, g.AugustTarget,
                g.SeptemberTarget, g.OctoberTarget, g.NovemberTarget, g.DecemberTarget,
                g.AnnualTargetTotal, g.AchievedActualTotal,
                g.AnnualTargetTotal > 0 ? Math.Round((g.AchievedActualTotal / g.AnnualTargetTotal) * 100m, 2) : 0m,
                g.Status, g.CreatedAtUtc))
            .ToListAsync(cancellationToken);

        return Result<IReadOnlyList<BudgetOperationalGoalDto>>.Success(items);
    }

    public async Task<Result<SaveBudgetGoalsBatchLegacyResultDto>> SaveBudgetGoalsBatchLegacyAsync(
        SaveBudgetGoalsBatchLegacyRequest request,
        CancellationToken cancellationToken = default)
    {
        if (request == null || request.CompanyId <= 0)
            return Result<SaveBudgetGoalsBatchLegacyResultDto>.Failure("Empresa requerida.");
        if (request.FiscalYear <= 0)
            return Result<SaveBudgetGoalsBatchLegacyResultDto>.Failure("Año fiscal inválido.");
        if (request.Rows == null || request.Rows.Count == 0)
            return Result<SaveBudgetGoalsBatchLegacyResultDto>.Failure("Informacion no actualizada. Contacte a soporte por favor.");

        var errors = new List<LegacyBudgetImportErrorDto>();
        var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        for (var i = 0; i < request.Rows.Count; i++)
        {
            var code = (request.Rows[i].ConceptCode ?? string.Empty).Trim().ToUpperInvariant();
            if (string.IsNullOrWhiteSpace(code))
            {
                errors.Add(new LegacyBudgetImportErrorDto(i + 1, code, "El concepto es obligatorio."));
                continue;
            }
            if (!seen.Add(code))
            {
                errors.Add(new LegacyBudgetImportErrorDto(i + 1, code, $"El concepto '{code}' está duplicado en la carga."));
            }
        }

        if (errors.Count > 0)
        {
            return Result<SaveBudgetGoalsBatchLegacyResultDto>.Success(
                new SaveBudgetGoalsBatchLegacyResultDto(
                    false,
                    "Informacion no actualizada. Consulte el detalle en la pantalla.",
                    0,
                    errors));
        }

        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        var now = DateTime.UtcNow;
        var existing = await _dbContext.BudgetOperationalGoals
            .Where(g => g.CompanyId == request.CompanyId && g.FiscalYear == request.FiscalYear && !g.IsDeleted)
            .ToListAsync(cancellationToken);

        var byCode = existing.ToDictionary(g => g.ConceptCode.Trim(), StringComparer.OrdinalIgnoreCase);

        foreach (var row in request.Rows)
        {
            var code = row.ConceptCode.Trim().ToUpperInvariant();
            var total = row.January + row.February + row.March + row.April + row.May + row.June +
                        row.July + row.August + row.September + row.October + row.November + row.December;

            if (byCode.TryGetValue(code, out var goal))
            {
                goal.ConceptName = string.IsNullOrWhiteSpace(row.ConceptName) ? code : row.ConceptName.Trim();
                ApplyBudgetGoalMonths(goal, row, total, actor, now);
            }
            else
            {
                var created = new BudgetOperationalGoal
                {
                    CompanyId = request.CompanyId,
                    FiscalYear = request.FiscalYear,
                    ConceptCode = code,
                    ConceptName = string.IsNullOrWhiteSpace(row.ConceptName) ? code : row.ConceptName.Trim(),
                    UnitOfMeasure = string.IsNullOrWhiteSpace(row.UnitOfMeasure) ? "MXN" : row.UnitOfMeasure.Trim(),
                    TargetCategory = string.IsNullOrWhiteSpace(row.TargetCategory) ? "Operativo" : row.TargetCategory.Trim(),
                    Status = "Activa",
                    CreatedAtUtc = now,
                    CreatedBy = actor
                };
                ApplyBudgetGoalMonths(created, row, total, actor, now);
                byCode[code] = created;
                _dbContext.BudgetOperationalGoals.Add(created);
            }
        }

        await _dbContext.SaveChangesAsync(cancellationToken);

        return Result<SaveBudgetGoalsBatchLegacyResultDto>.Success(
            new SaveBudgetGoalsBatchLegacyResultDto(
                true,
                "Informacion actualizada correctamente.",
                request.Rows.Count,
                Array.Empty<LegacyBudgetImportErrorDto>()));
    }

    private static void ApplyAnnualBudgetMonths(AnnualBudget entity, LegacyAnnualBudgetRowInput row, decimal total, string actor, DateTime now)
    {
        entity.January = row.January;
        entity.February = row.February;
        entity.March = row.March;
        entity.April = row.April;
        entity.May = row.May;
        entity.June = row.June;
        entity.July = row.July;
        entity.August = row.August;
        entity.September = row.September;
        entity.October = row.October;
        entity.November = row.November;
        entity.December = row.December;
        entity.TotalAnnualBudget = total;
        entity.UpdatedAtUtc = now;
        entity.UpdatedBy = actor;
    }

    private static void ApplyBudgetGoalMonths(BudgetOperationalGoal entity, LegacyBudgetGoalRowInput row, decimal total, string actor, DateTime now)
    {
        entity.JanuaryTarget = row.January;
        entity.FebruaryTarget = row.February;
        entity.MarchTarget = row.March;
        entity.AprilTarget = row.April;
        entity.MayTarget = row.May;
        entity.JuneTarget = row.June;
        entity.JulyTarget = row.July;
        entity.AugustTarget = row.August;
        entity.SeptemberTarget = row.September;
        entity.OctoberTarget = row.October;
        entity.NovemberTarget = row.November;
        entity.DecemberTarget = row.December;
        entity.AnnualTargetTotal = total;
        entity.UpdatedAtUtc = now;
        entity.UpdatedBy = actor;
    }

    private static AnnualBudgetDto MapAnnualBudgetDto(AnnualBudget b) => new(
        b.Id, b.CompanyId, b.FiscalYear, b.AccountId, b.AccountCode, b.AccountDescription,
        b.CostCenterId, b.CostCenterCode,
        b.January, b.February, b.March, b.April, b.May, b.June,
        b.July, b.August, b.September, b.October, b.November, b.December,
        b.TotalAnnualBudget, b.TotalExecutedAmount,
        b.TotalAnnualBudget > 0 ? Math.Round(((b.TotalExecutedAmount - b.TotalAnnualBudget) / b.TotalAnnualBudget) * 100m, 2) : 0m,
        b.Status, b.Observations, b.CreatedAtUtc);
}
