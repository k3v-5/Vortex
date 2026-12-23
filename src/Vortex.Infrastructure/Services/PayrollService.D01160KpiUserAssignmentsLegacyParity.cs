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

public partial class PayrollService
{
    private static readonly UserKpiChartCatalogItemLegacyDto[] CanonicalKpiCatalog =
    [
        new(1, "stp_GraficasKPI_rentabilidadHistorico_v1", "Rentabilidad Histórica"),
        new(2, "stp_GraficasKPI_rentabilidadViaje_v1", "Rentabilidad por Viaje"),
        new(3, "stp_GraficasKPI_antiguedadSaldos_v1", "Antigüedad de Saldos"),
        new(4, "stp_GraficasKPI_antiguedadAnticipos_v1", "Antigüedad de Anticipos"),
        new(5, "stp_GraficasKPI_antiguedadPedidos_v1", "Antigüedad de Pedidos"),
        new(6, "stp_GraficasKPI_pesos_v1", "Movimientos en Pesos")
    ];

    public async Task<Result<UserKpiChartAssignmentsResponseLegacyDto>> GetUserKpiChartAssignmentsLegacyAsync(
        int companyId,
        int targetUserId,
        string? nameFilter = null,
        CancellationToken ct = default)
    {
        var resolvedCompanyId = ResolveCompanyId(companyId > 0 ? companyId : null);
        if (targetUserId <= 0)
            return Result<UserKpiChartAssignmentsResponseLegacyDto>.Failure("TargetUserId es obligatorio.", "VALIDATION_ERROR");

        var assignedRecords = await _dbContext.UserKpiChartAssignmentRecords
            .AsNoTracking()
            .Where(x => !x.IsDeleted && x.CompanyId == resolvedCompanyId && x.TargetUserId == targetUserId)
            .OrderBy(x => x.KpiChartId)
            .ToListAsync(ct);

        var assignedIds = assignedRecords.Select(a => a.KpiChartId).ToHashSet();

        IEnumerable<UserKpiChartCatalogItemLegacyDto> universeQuery = CanonicalKpiCatalog
            .Where(c => !assignedIds.Contains(c.KpiChartId));

        IEnumerable<UserKpiChartCatalogItemLegacyDto> assignedQuery = assignedRecords
            .Select(r => new UserKpiChartCatalogItemLegacyDto(r.KpiChartId, r.KpiChartCode, r.KpiChartName));

        if (!string.IsNullOrWhiteSpace(nameFilter))
        {
            var term = nameFilter.Trim();
            universeQuery = universeQuery.Where(c => c.KpiChartName.Contains(term, StringComparison.OrdinalIgnoreCase)
                || c.KpiChartCode.Contains(term, StringComparison.OrdinalIgnoreCase));
            assignedQuery = assignedQuery.Where(c => c.KpiChartName.Contains(term, StringComparison.OrdinalIgnoreCase)
                || c.KpiChartCode.Contains(term, StringComparison.OrdinalIgnoreCase));
        }

        var first = assignedRecords.FirstOrDefault();
        return Result<UserKpiChartAssignmentsResponseLegacyDto>.Success(new UserKpiChartAssignmentsResponseLegacyDto(
            targetUserId,
            first?.TargetUserName ?? $"USER_{targetUserId}",
            first?.ProfileName ?? "GENERAL",
            universeQuery.ToList(),
            assignedQuery.ToList()));
    }

    public async Task<Result<int>> AssignKpiChartsToUserLegacyAsync(
        AssignKpiChartsToUserLegacyRequest request,
        CancellationToken ct = default)
    {
        var val = await new AssignKpiChartsToUserLegacyRequestValidator().ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<int>.Failure(string.Join("; ", val.Errors.Select(e => e.ErrorMessage)), "VALIDATION_ERROR");

        var existingIds = await _dbContext.UserKpiChartAssignmentRecords
            .AsNoTracking()
            .Where(x => !x.IsDeleted && x.CompanyId == request.CompanyId && x.TargetUserId == request.TargetUserId)
            .Select(x => x.KpiChartId)
            .ToListAsync(ct);

        var existingSet = existingIds.ToHashSet();
        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        int inserted = 0;

        foreach (var chart in request.Charts.DistinctBy(c => c.KpiChartId))
        {
            if (existingSet.Contains(chart.KpiChartId))
                continue;

            _dbContext.UserKpiChartAssignmentRecords.Add(new UserKpiChartAssignmentRecord
            {
                CompanyId = request.CompanyId,
                TargetUserId = request.TargetUserId,
                TargetUserName = request.TargetUserName.Trim(),
                ProfileName = string.IsNullOrWhiteSpace(request.ProfileName) ? "GENERAL" : request.ProfileName.Trim(),
                KpiChartId = chart.KpiChartId,
                KpiChartCode = chart.KpiChartCode.Trim(),
                KpiChartName = chart.KpiChartName.Trim(),
                AssignedBy = actor,
                CreatedBy = actor,
                UpdatedBy = actor
            });
            inserted++;
        }

        if (inserted > 0)
            await _dbContext.SaveChangesAsync(ct);

        return Result<int>.Success(inserted);
    }

    public async Task<Result<int>> UnassignKpiChartsFromUserLegacyAsync(
        UnassignKpiChartsFromUserLegacyRequest request,
        CancellationToken ct = default)
    {
        var val = await new UnassignKpiChartsFromUserLegacyRequestValidator().ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<int>.Failure(string.Join("; ", val.Errors.Select(e => e.ErrorMessage)), "VALIDATION_ERROR");

        var idsToRemove = request.KpiChartIds.Distinct().ToList();
        var records = await _dbContext.UserKpiChartAssignmentRecords
            .Where(x => !x.IsDeleted
                && x.CompanyId == request.CompanyId
                && x.TargetUserId == request.TargetUserId
                && idsToRemove.Contains(x.KpiChartId))
            .ToListAsync(ct);

        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        var now = DateTime.UtcNow;

        foreach (var r in records)
        {
            r.IsDeleted = true;
            r.DeletedAtUtc = now;
            r.DeletedBy = actor;
        }

        if (records.Count > 0)
            await _dbContext.SaveChangesAsync(ct);

        return Result<int>.Success(records.Count);
    }
}
