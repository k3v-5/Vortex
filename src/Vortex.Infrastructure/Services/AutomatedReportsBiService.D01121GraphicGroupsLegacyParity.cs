using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class AutomatedReportsBiService
{
    public async Task<Result<IReadOnlyList<GraphicGroupAdminDto>>> ListGraphicGroupsAdminLegacyAsync(
        int companyId,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<IReadOnlyList<GraphicGroupAdminDto>>.Failure("Empresa requerida.");

        var groups = await _dbContext.GraphicDashboardGroups
            .AsNoTracking()
            .Where(g => g.CompanyId == companyId && !g.IsDeleted)
            .OrderBy(g => g.DisplayOrder)
            .ThenBy(g => g.Name)
            .Select(g => MapGraphicGroupAdminDto(g))
            .ToListAsync(ct);

        return Result<IReadOnlyList<GraphicGroupAdminDto>>.Success(groups);
    }

    public async Task<Result<GraphicGroupAdminDto>> GetGraphicGroupAdminByIdLegacyAsync(
        int companyId,
        int id,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<GraphicGroupAdminDto>.Failure("Empresa requerida.");

        var group = await _dbContext.GraphicDashboardGroups
            .AsNoTracking()
            .FirstOrDefaultAsync(g => g.CompanyId == companyId && g.Id == id && !g.IsDeleted, ct);

        return group is null
            ? Result<GraphicGroupAdminDto>.Failure("No pudo obtener los datos del grupo de gráficas.", "NOT_FOUND")
            : Result<GraphicGroupAdminDto>.Success(MapGraphicGroupAdminDto(group));
    }

    public async Task<Result<GraphicGroupAdminDto>> SaveGraphicGroupAdminLegacyAsync(
        int companyId,
        SaveGraphicGroupAdminRequest request,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<GraphicGroupAdminDto>.Failure("Empresa requerida.");
        if (string.IsNullOrWhiteSpace(request.Name))
            return Result<GraphicGroupAdminDto>.Failure("El nombre del grupo es obligatorio.");

        string actor = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        string cleanName = request.Name.Trim();

        bool duplicate = await _dbContext.GraphicDashboardGroups
            .AnyAsync(g => g.CompanyId == companyId && !g.IsDeleted && g.Id != (request.Id ?? 0)
                && g.Name.ToUpper() == cleanName.ToUpperInvariant(), ct);
        if (duplicate)
            return Result<GraphicGroupAdminDto>.Failure($"Ya existe un grupo de gráficas con el nombre '{cleanName}'.");

        GraphicDashboardGroup entity;
        if (request.Id.HasValue && request.Id.Value > 0)
        {
            entity = await _dbContext.GraphicDashboardGroups
                .FirstOrDefaultAsync(g => g.CompanyId == companyId && g.Id == request.Id.Value && !g.IsDeleted, ct)
                ?? null!;

            if (entity is null)
                return Result<GraphicGroupAdminDto>.Failure("Grupo de gráficas no encontrado.", "NOT_FOUND");

            entity.Name = cleanName;
            entity.Description = request.Description?.Trim() ?? string.Empty;
            entity.OperationalArea = string.IsNullOrWhiteSpace(request.OperationalArea) ? entity.OperationalArea : request.OperationalArea.Trim();
            entity.IsActive = request.IsActive;
            entity.UpdatedBy = actor;
            entity.UpdatedAtUtc = DateTime.UtcNow;
        }
        else
        {
            int nextOrder = await _dbContext.GraphicDashboardGroups
                .CountAsync(g => g.CompanyId == companyId && !g.IsDeleted, ct) + 1;

            entity = new GraphicDashboardGroup
            {
                CompanyId = companyId,
                GroupCode = $"GRP-{companyId}-{DateTime.UtcNow:yyyyMMddHHmmssfff}",
                Name = cleanName,
                Description = request.Description?.Trim() ?? string.Empty,
                OperationalArea = string.IsNullOrWhiteSpace(request.OperationalArea) ? "EJECUTIVO" : request.OperationalArea.Trim(),
                DisplayOrder = nextOrder,
                IsActive = request.IsActive,
                CreatedBy = actor
            };
            _dbContext.GraphicDashboardGroups.Add(entity);
        }

        await _dbContext.SaveChangesAsync(ct);
        return Result<GraphicGroupAdminDto>.Success(MapGraphicGroupAdminDto(entity));
    }

    public async Task<Result<string>> DeleteGraphicGroupAdminLegacyAsync(
        int companyId,
        int id,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<string>.Failure("Empresa requerida.");

        var entity = await _dbContext.GraphicDashboardGroups
            .FirstOrDefaultAsync(g => g.CompanyId == companyId && g.Id == id && !g.IsDeleted, ct);
        if (entity is null)
            return Result<string>.Failure("Grupo de gráficas no encontrado.", "NOT_FOUND");

        string actor = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        var relations = await _dbContext.GraphicGroupChartAssignments
            .Where(a => a.CompanyId == companyId && a.GroupId == id && !a.IsDeleted)
            .ToListAsync(ct);

        foreach (var rel in relations)
        {
            rel.IsDeleted = true;
            rel.DeletedBy = actor;
            rel.DeletedAtUtc = DateTime.UtcNow;
        }

        entity.IsDeleted = true;
        entity.DeletedBy = actor;
        entity.DeletedAtUtc = DateTime.UtcNow;
        await _dbContext.SaveChangesAsync(ct);

        return Result<string>.Success("Grupo eliminado correctamente.");
    }

    public async Task<Result<GraphicGroupDualListDto>> GetGraphicGroupChartsDualListLegacyAsync(
        int companyId,
        int groupId,
        string? universeFilter = null,
        string? assignedFilter = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<GraphicGroupDualListDto>.Failure("Empresa requerida.");

        var catalog = await _dbContext.KpiChartCatalogRecords
            .AsNoTracking()
            .Where(c => c.CompanyId == companyId && !c.IsDeleted && c.IsActive)
            .OrderBy(c => c.ChartCode)
            .ToListAsync(ct);

        var assignedIds = groupId > 0
            ? await _dbContext.GraphicGroupChartAssignments
                .AsNoTracking()
                .Where(a => a.CompanyId == companyId && a.GroupId == groupId && !a.IsDeleted)
                .Select(a => a.ChartId)
                .ToListAsync(ct)
            : new List<int>();

        var assignedSet = assignedIds.ToHashSet();

        var universeQuery = catalog.Where(c => !assignedSet.Contains(c.Id));
        if (!string.IsNullOrWhiteSpace(universeFilter))
        {
            string uf = universeFilter.Trim();
            universeQuery = universeQuery.Where(c =>
                c.ChartCode.Contains(uf, StringComparison.OrdinalIgnoreCase) ||
                c.ChartName.Contains(uf, StringComparison.OrdinalIgnoreCase));
        }

        var assignedQuery = catalog.Where(c => assignedSet.Contains(c.Id));
        if (!string.IsNullOrWhiteSpace(assignedFilter))
        {
            string af = assignedFilter.Trim();
            assignedQuery = assignedQuery.Where(c =>
                c.ChartCode.Contains(af, StringComparison.OrdinalIgnoreCase) ||
                c.ChartName.Contains(af, StringComparison.OrdinalIgnoreCase));
        }

        var universeDtos = universeQuery.Select(MapChartCatalogDto).ToList();
        var assignedDtos = assignedQuery.Select(MapChartCatalogDto).ToList();

        return Result<GraphicGroupDualListDto>.Success(new GraphicGroupDualListDto(groupId, universeDtos, assignedDtos));
    }

    public async Task<Result<BatchGraphicGroupAssignmentResponseDto>> AssignChartsToGraphicGroupLegacyAsync(
        int companyId,
        BatchGraphicGroupAssignmentRequest request,
        bool assignAll,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<BatchGraphicGroupAssignmentResponseDto>.Failure("Empresa requerida.");
        if (request.GroupId <= 0)
            return Result<BatchGraphicGroupAssignmentResponseDto>.Failure("Debe seleccionar un grupo primero");

        var groupExists = await _dbContext.GraphicDashboardGroups
            .AnyAsync(g => g.CompanyId == companyId && g.Id == request.GroupId && !g.IsDeleted, ct);
        if (!groupExists)
            return Result<BatchGraphicGroupAssignmentResponseDto>.Failure("Grupo de gráficas no encontrado.", "NOT_FOUND");

        var activeCatalog = await _dbContext.KpiChartCatalogRecords
            .AsNoTracking()
            .Where(c => c.CompanyId == companyId && !c.IsDeleted && c.IsActive)
            .OrderBy(c => c.Id)
            .ToDictionaryAsync(c => c.Id, ct);

        var existingAssignedIds = (await _dbContext.GraphicGroupChartAssignments
            .Where(a => a.CompanyId == companyId && a.GroupId == request.GroupId && !a.IsDeleted)
            .Select(a => a.ChartId)
            .ToListAsync(ct))
            .ToHashSet();

        IReadOnlyList<int> targetIds = assignAll
            ? activeCatalog.Keys.Where(id => !existingAssignedIds.Contains(id)).ToList()
            : (request.ChartIds ?? Array.Empty<int>());

        if (!assignAll && targetIds.Count == 0)
            return Result<BatchGraphicGroupAssignmentResponseDto>.Failure("No se seleccionó ninguna gráfica para asignar.");

        string actor = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        var results = new List<GraphicAssignmentItemResultDto>();
        int successCount = 0;
        int sortBase = existingAssignedIds.Count;

        foreach (var chartId in targetIds)
        {
            if (!activeCatalog.TryGetValue(chartId, out var chart))
            {
                results.Add(new GraphicAssignmentItemResultDto(chartId, string.Empty, string.Empty, 404, "Error", "Error al realizar la acción, contacte al soporte."));
                continue;
            }

            if (existingAssignedIds.Contains(chartId))
            {
                results.Add(new GraphicAssignmentItemResultDto(chart.Id, chart.ChartCode, chart.ChartName, 409, "Advertencia", "La gráfica ya estaba asignada al grupo."));
                if (assignAll) successCount++;
                continue;
            }

            sortBase++;
            _dbContext.GraphicGroupChartAssignments.Add(new GraphicGroupChartAssignment
            {
                CompanyId = companyId,
                GroupId = request.GroupId,
                ChartId = chart.Id,
                SortOrder = sortBase,
                CreatedBy = actor
            });
            existingAssignedIds.Add(chartId);
            successCount++;
            results.Add(new GraphicAssignmentItemResultDto(chart.Id, chart.ChartCode, chart.ChartName, 200, "Procesado", "Gráfica asignada correctamente."));
        }

        await _dbContext.SaveChangesAsync(ct);

        string summary = assignAll
            ? $"Todas las gráficas procesadas. {successCount} de {targetIds.Count} asignadas exitosamente."
            : $"Procesamiento finalizado. {successCount} de {results.Count} gráfica(s) asignada(s) con éxito.";

        return Result<BatchGraphicGroupAssignmentResponseDto>.Success(new BatchGraphicGroupAssignmentResponseDto(
            request.GroupId,
            successCount,
            results.Count,
            summary,
            results));
    }

    public async Task<Result<BatchGraphicGroupAssignmentResponseDto>> RemoveChartsFromGraphicGroupLegacyAsync(
        int companyId,
        BatchGraphicGroupAssignmentRequest request,
        bool removeAll,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<BatchGraphicGroupAssignmentResponseDto>.Failure("Empresa requerida.");
        if (request.GroupId <= 0)
            return Result<BatchGraphicGroupAssignmentResponseDto>.Failure("Debe seleccionar un grupo primero");

        var activeAssignments = await _dbContext.GraphicGroupChartAssignments
            .Include(a => a.Chart)
            .Where(a => a.CompanyId == companyId && a.GroupId == request.GroupId && !a.IsDeleted)
            .ToListAsync(ct);

        string actor = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        var results = new List<GraphicAssignmentItemResultDto>();

        if (removeAll)
        {
            foreach (var rel in activeAssignments)
            {
                rel.IsDeleted = true;
                rel.DeletedBy = actor;
                rel.DeletedAtUtc = DateTime.UtcNow;
                results.Add(new GraphicAssignmentItemResultDto(
                    rel.ChartId,
                    rel.Chart?.ChartCode ?? string.Empty,
                    rel.Chart?.ChartName ?? string.Empty,
                    200,
                    "Procesado",
                    "Gráfica removida correctamente."));
            }

            await _dbContext.SaveChangesAsync(ct);
            return Result<BatchGraphicGroupAssignmentResponseDto>.Success(new BatchGraphicGroupAssignmentResponseDto(
                request.GroupId,
                results.Count,
                results.Count,
                "Se removieron todas las gráficas del grupo.",
                results));
        }

        if (request.ChartIds is null || request.ChartIds.Count == 0)
            return Result<BatchGraphicGroupAssignmentResponseDto>.Failure("No se seleccionó ninguna gráfica para remover.");

        int successCount = 0;
        foreach (var chartId in request.ChartIds)
        {
            var rel = activeAssignments.FirstOrDefault(a => a.ChartId == chartId);
            if (rel is null)
            {
                results.Add(new GraphicAssignmentItemResultDto(chartId, string.Empty, string.Empty, 404, "Error", "La gráfica no está asignada al grupo."));
                continue;
            }

            rel.IsDeleted = true;
            rel.DeletedBy = actor;
            rel.DeletedAtUtc = DateTime.UtcNow;
            successCount++;
            results.Add(new GraphicAssignmentItemResultDto(
                rel.ChartId,
                rel.Chart?.ChartCode ?? string.Empty,
                rel.Chart?.ChartName ?? string.Empty,
                200,
                "Procesado",
                "Gráfica removida correctamente."));
        }

        await _dbContext.SaveChangesAsync(ct);
        return Result<BatchGraphicGroupAssignmentResponseDto>.Success(new BatchGraphicGroupAssignmentResponseDto(
            request.GroupId,
            successCount,
            results.Count,
            $"Procesamiento finalizado. {successCount} de {results.Count} gráfica(s) removida(s) con éxito.",
            results));
    }

    private static GraphicGroupAdminDto MapGraphicGroupAdminDto(GraphicDashboardGroup g) => new(
        g.Id, g.CompanyId, g.GroupCode, g.Name, g.OperationalArea, g.Description, g.DisplayOrder, g.IsActive);

    private static KpiChartCatalogItemDto MapChartCatalogDto(KpiChartCatalogRecord c) => new(
        c.Id, c.CompanyId, c.ChartCode, c.ChartName, c.ChartType, c.Description, c.IsActive);
}
