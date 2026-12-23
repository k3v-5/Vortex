using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Features.ServiceDesk.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class ServiceDeskService
{
    public async Task<Result<PagedResult<ServiceDeskModuleClassificationDto>>> GetModuleClassificationsPagedAsync(
        int companyId,
        int pageIndex,
        int pageSize,
        int? id = null,
        string? moduleCode = null,
        string? description = null,
        CancellationToken cancellationToken = default)
    {
        var query = _dbContext.ServiceDeskModuleClassifications
            .AsNoTracking()
            .Where(m => m.CompanyId == companyId && !m.IsDeleted);

        if (id.HasValue && id.Value > 0)
            query = query.Where(m => m.Id == id.Value);

        if (!string.IsNullOrWhiteSpace(moduleCode))
        {
            var codeTerm = moduleCode.Trim().ToLowerInvariant();
            query = query.Where(m => m.ModuleCode.ToLower().Contains(codeTerm));
        }

        if (!string.IsNullOrWhiteSpace(description))
        {
            var descTerm = description.Trim().ToLowerInvariant();
            query = query.Where(m => m.Description.ToLower().Contains(descTerm) || m.ModuleName.ToLower().Contains(descTerm));
        }

        var safeSize = pageSize <= 0 ? 10 : pageSize;
        var safePage = pageIndex < 0 ? 0 : pageIndex;

        var total = await query.CountAsync(cancellationToken);
        var items = await query
            .OrderBy(m => m.Id)
            .Skip(safePage * safeSize)
            .Take(safeSize)
            .Select(m => new ServiceDeskModuleClassificationDto
            {
                Id = m.Id,
                CompanyId = m.CompanyId,
                ModuleCode = m.ModuleCode,
                ModuleName = m.ModuleName,
                Description = m.Description,
                DefaultAssignedLeadEngineer = m.DefaultAssignedLeadEngineer,
                DefaultSlaHoursCritical = m.DefaultSlaHoursCritical,
                DefaultSlaHoursStandard = m.DefaultSlaHoursStandard,
                IsActive = m.IsActive
            })
            .ToListAsync(cancellationToken);

        return Result<PagedResult<ServiceDeskModuleClassificationDto>>.Success(
            PagedResult<ServiceDeskModuleClassificationDto>.Create(items, total, safePage + 1, safeSize));
    }

    public async Task<Result<LegacyModuleClassificationSaveResultDto>> SaveLegacyModuleClassificationAsync(
        int companyId,
        SaveLegacyModuleClassificationRequest request,
        string user,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(request.ModuleCode))
            return Result<LegacyModuleClassificationSaveResultDto>.Failure("La clave es requerida.");

        if (string.IsNullOrWhiteSpace(request.Description))
            return Result<LegacyModuleClassificationSaveResultDto>.Failure("La Descripción es requerida.");

        var code = request.ModuleCode.Trim();
        var description = request.Description.Trim();
        var performer = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();

        ServiceDeskModuleClassification entity;
        if (request.Id > 0)
        {
            var existing = await _dbContext.ServiceDeskModuleClassifications
                .FirstOrDefaultAsync(m => m.Id == request.Id && m.CompanyId == companyId && !m.IsDeleted, cancellationToken);

            if (existing == null)
                return Result<LegacyModuleClassificationSaveResultDto>.Failure(
                    "Ocurrió un error al intentar agregar el registro.");

            existing.ModuleCode = code;
            existing.ModuleName = description;
            existing.Description = description;
            existing.UpdatedAtUtc = DateTime.UtcNow;
            existing.UpdatedBy = performer;
            entity = existing;
        }
        else
        {
            entity = new ServiceDeskModuleClassification
            {
                CompanyId = companyId,
                ModuleCode = code,
                ModuleName = description,
                Description = description,
                IsActive = true,
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = performer
            };
            _dbContext.ServiceDeskModuleClassifications.Add(entity);
        }

        await _dbContext.SaveChangesAsync(cancellationToken);

        return Result<LegacyModuleClassificationSaveResultDto>.Success(
            new LegacyModuleClassificationSaveResultDto(
                entity.Id,
                entity.CompanyId,
                entity.ModuleCode,
                entity.Description,
                $"El registro <b>{entity.Id}</b> fue Agregado!."));
    }

    public async Task<Result<string>> DeleteLegacyModuleClassificationAsync(
        int companyId,
        int id,
        string user,
        CancellationToken cancellationToken = default)
    {
        var existing = await _dbContext.ServiceDeskModuleClassifications
            .FirstOrDefaultAsync(m => m.Id == id && m.CompanyId == companyId && !m.IsDeleted, cancellationToken);

        if (existing == null)
            return Result<string>.Failure(
                "El registro <b>0</b> no fue Eliminado por favor contacta a soporte o intenta mas tarde.");

        existing.IsDeleted = true;
        existing.IsActive = false;
        existing.DeletedAtUtc = DateTime.UtcNow;
        existing.DeletedBy = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();

        await _dbContext.SaveChangesAsync(cancellationToken);
        return Result<string>.Success($"El registro <b>{existing.Id}</b> fue Eliminado!.");
    }
}
