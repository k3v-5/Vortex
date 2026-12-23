using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Features.SystemAdministration.Dtos;
using Vortex.Common;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class SystemAdministrationService
{
    public async Task<PagedResult<TrainingModuleUniverseItemDto>> SearchTrainingModuleUniverseAsync(
        ModuleHierarchySearchFilterRequest request,
        CancellationToken cancellationToken = default)
    {
        var pageIndex = Math.Max(1, request.PageIndex);
        var pageSize = Math.Clamp(request.PageSize, 1, 200);

        var modules = await _dbContext.SystemModuleHierarchyItems
            .AsNoTracking()
            .Where(m => m.CompanyId == request.CompanyId && m.ImplementationStatus == "ACTIVO")
            .OrderBy(m => m.DisplayOrder)
            .ThenBy(m => m.DisplayName)
            .ToListAsync(cancellationToken);

        var byId = modules.ToDictionary(m => m.Id);

        var assignedIds = await _dbContext.TrainingCourseModuleRelations
            .AsNoTracking()
            .Where(r => r.CompanyId == request.CompanyId && r.Status == "ACTIVO" &&
                        (!request.TrainingCourseId.HasValue || r.TrainingCourseId == request.TrainingCourseId.Value))
            .Select(r => r.SystemModuleId)
            .Distinct()
            .ToListAsync(cancellationToken);

        var assignedSet = assignedIds.ToHashSet();

        IEnumerable<TrainingModuleUniverseItemDto> projected = modules.Select(m =>
        {
            var parentName = m.ParentModuleId.HasValue && byId.TryGetValue(m.ParentModuleId.Value, out var parent)
                ? parent.DisplayName
                : string.Empty;

            var grandparentId = m.GrandparentModuleId ?? (m.ParentModuleId.HasValue && byId.TryGetValue(m.ParentModuleId.Value, out var p) ? p.ParentModuleId : null);
            var grandparentName = grandparentId.HasValue && byId.TryGetValue(grandparentId.Value, out var gp)
                ? gp.DisplayName
                : string.Empty;

            return new TrainingModuleUniverseItemDto(
                m.Id,
                m.ModuleCode,
                m.DisplayName,
                m.NavigationPath,
                m.ParentModuleId,
                parentName,
                grandparentName,
                !m.ParentModuleId.HasValue,
                assignedSet.Contains(m.Id)
            );
        });

        if (!string.IsNullOrWhiteSpace(request.GrandparentFilter))
        {
            var gf = request.GrandparentFilter.Trim();
            projected = projected.Where(x => x.GrandparentName.Contains(gf, StringComparison.OrdinalIgnoreCase));
        }

        if (!string.IsNullOrWhiteSpace(request.ParentFilter))
        {
            var pf = request.ParentFilter.Trim();
            projected = projected.Where(x => x.ParentName.Contains(pf, StringComparison.OrdinalIgnoreCase));
        }

        if (!string.IsNullOrWhiteSpace(request.OptionNameFilter))
        {
            var of = request.OptionNameFilter.Trim();
            projected = projected.Where(x =>
                x.OptionName.Contains(of, StringComparison.OrdinalIgnoreCase) ||
                x.ModuleCode.Contains(of, StringComparison.OrdinalIgnoreCase) ||
                (!string.IsNullOrWhiteSpace(x.ScreenReference) && x.ScreenReference.Contains(of, StringComparison.OrdinalIgnoreCase)));
        }

        var filtered = projected.ToList();
        var paged = filtered.Skip((pageIndex - 1) * pageSize).Take(pageSize).ToList();
        return new PagedResult<TrainingModuleUniverseItemDto>(paged, filtered.Count, pageIndex, pageSize);
    }

    public async Task<Result<AttachTrainingModulesResultDto>> AttachModulesToTrainingAsync(
        AttachTrainingModulesRequest request,
        CancellationToken cancellationToken = default)
    {
        if (request.SelectedModuleIds == null || request.SelectedModuleIds.Count == 0)
            return Result<AttachTrainingModulesResultDto>.Failure("Debe seleccionar al menos un módulo para relacionar.");

        var courseExists = await _dbContext.TrainingCourses
            .AnyAsync(c => c.Id == request.TrainingCourseId && c.CompanyId == request.CompanyId && !c.IsDeleted, cancellationToken);
        if (!courseExists)
            return Result<AttachTrainingModulesResultDto>.Failure("El curso o capacitación especificado no existe.");

        var activeModules = await _dbContext.SystemModuleHierarchyItems
            .AsNoTracking()
            .Where(m => m.CompanyId == request.CompanyId && m.ImplementationStatus == "ACTIVO")
            .ToListAsync(cancellationToken);

        var byId = activeModules.ToDictionary(m => m.Id);
        var existingLinks = await _dbContext.TrainingCourseModuleRelations
            .Where(r => r.CompanyId == request.CompanyId && r.TrainingCourseId == request.TrainingCourseId && r.Status == "ACTIVO")
            .Select(r => r.SystemModuleId)
            .ToListAsync(cancellationToken);

        var assignedSet = existingLinks.ToHashSet();
        var performer = string.IsNullOrWhiteSpace(request.RequestedBy) ? "SYSTEM" : request.RequestedBy.Trim();
        var toAttach = new List<SystemModuleHierarchyItem>();
        var skippedDuplicates = 0;

        foreach (var selectedId in request.SelectedModuleIds.Distinct())
        {
            if (!byId.TryGetValue(selectedId, out var selected))
                continue;

            var candidates = !selected.ParentModuleId.HasValue
                ? activeModules.Where(m => m.ParentModuleId == selected.Id).ToList()
                : new List<SystemModuleHierarchyItem> { selected };

            foreach (var candidate in candidates)
            {
                if (assignedSet.Contains(candidate.Id))
                {
                    skippedDuplicates++;
                    continue;
                }

                assignedSet.Add(candidate.Id);
                toAttach.Add(candidate);
            }
        }

        var createdEntities = toAttach.Select(m => new TrainingCourseModuleRelation
        {
            CompanyId = request.CompanyId,
            TrainingCourseId = request.TrainingCourseId,
            SystemModuleId = m.Id,
            Status = "ACTIVO",
            CorrelationToken = $"{Guid.NewGuid():N}:{performer}:{m.Id}",
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = performer
        }).ToList();

        if (createdEntities.Count > 0)
        {
            _dbContext.TrainingCourseModuleRelations.AddRange(createdEntities);
            await _dbContext.SaveChangesAsync(cancellationToken);
        }

        var resultItems = createdEntities.Select(e =>
        {
            var mod = byId[e.SystemModuleId];
            return new TrainingCourseModuleRelationDto(
                e.Id, e.CompanyId, e.TrainingCourseId, e.SystemModuleId,
                mod.ModuleCode, mod.DisplayName, mod.NavigationPath,
                e.Status, e.CreatedBy, e.CreatedAtUtc);
        }).ToList();

        return Result<AttachTrainingModulesResultDto>.Success(
            new AttachTrainingModulesResultDto(request.TrainingCourseId, resultItems.Count, skippedDuplicates, resultItems));
    }

    public async Task<Result<IReadOnlyList<TrainingCourseModuleRelationDto>>> GetTrainingCourseModulesAsync(
        int companyId,
        int trainingCourseId,
        CancellationToken cancellationToken = default)
    {
        var list = await (
            from rel in _dbContext.TrainingCourseModuleRelations.AsNoTracking()
            join mod in _dbContext.SystemModuleHierarchyItems.AsNoTracking() on rel.SystemModuleId equals mod.Id
            where rel.CompanyId == companyId && rel.TrainingCourseId == trainingCourseId && rel.Status == "ACTIVO"
            orderby mod.DisplayOrder, mod.DisplayName
            select new TrainingCourseModuleRelationDto(
                rel.Id,
                rel.CompanyId,
                rel.TrainingCourseId,
                rel.SystemModuleId,
                mod.ModuleCode,
                mod.DisplayName,
                mod.NavigationPath,
                rel.Status,
                rel.CreatedBy,
                rel.CreatedAtUtc)
        ).ToListAsync(cancellationToken);

        return Result<IReadOnlyList<TrainingCourseModuleRelationDto>>.Success(list);
    }
}
