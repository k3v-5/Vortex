using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Features.PayrollCompensation.DTOs;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class PayrollCompensationService
{
    public async Task<PagedResult<DeductionGroupDto>> GetDeductionGroupsPagedAsync(
        int companyId,
        int page,
        int pageSize,
        string? filter,
        CancellationToken ct = default)
    {
        var query = _context.PayrollDeductionGroupCatalogs
            .AsNoTracking()
            .Where(g => g.CompanyId == companyId && !g.IsDeleted);

        if (!string.IsNullOrWhiteSpace(filter))
        {
            var term = filter.Trim().ToUpperInvariant();
            query = query.Where(g => g.GroupName.Contains(term));
        }

        int total = await query.CountAsync(ct);
        var p = page > 0 ? page : 1;
        var ps = pageSize > 0 ? pageSize : 20;

        var items = await query
            .OrderBy(g => g.SortOrder)
            .ThenBy(g => g.GroupName)
            .Skip((p - 1) * ps)
            .Take(ps)
            .Select(g => new DeductionGroupDto(
                g.Id,
                g.CompanyId,
                g.GroupName,
                g.SortOrder,
                g.Status,
                g.CreatedAtUtc,
                g.CreatedBy))
            .ToListAsync(ct);

        return new PagedResult<DeductionGroupDto>(items, total, p, ps);
    }

    public async Task<Result<DeductionGroupDto>> SaveDeductionGroupAsync(
        SaveDeductionGroupRequest request,
        CancellationToken ct = default)
    {
        if (request.CompanyId <= 0)
        {
            return Result<DeductionGroupDto>.Failure("La empresa es requerida.");
        }

        if (string.IsNullOrWhiteSpace(request.GroupName))
        {
            return Result<DeductionGroupDto>.Failure("Concepto del Grupo Requerido");
        }

        if (request.SortOrder < 0)
        {
            return Result<DeductionGroupDto>.Failure("Orden del Grupo Requerido");
        }

        string currentUser = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        string normalizedName = request.GroupName.Trim().ToUpperInvariant();

        PayrollDeductionGroupCatalog entity;
        if (request.Id.HasValue && request.Id.Value > 0)
        {
            var existing = await _context.PayrollDeductionGroupCatalogs
                .FirstOrDefaultAsync(g => g.Id == request.Id.Value && g.CompanyId == request.CompanyId && !g.IsDeleted, ct);

            if (existing == null)
            {
                return Result<DeductionGroupDto>.Failure(
                    "No se pudo guardar el grupo, vuelva a intentar mas tarde o contacte con soporte por favor.");
            }

            existing.GroupName = normalizedName;
            existing.SortOrder = request.SortOrder;
            existing.UpdatedAtUtc = DateTime.UtcNow;
            existing.UpdatedBy = currentUser;
            entity = existing;
        }
        else
        {
            entity = new PayrollDeductionGroupCatalog
            {
                CompanyId = request.CompanyId,
                GroupName = normalizedName,
                SortOrder = request.SortOrder,
                Status = "ACTIVO",
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = currentUser
            };
            _context.PayrollDeductionGroupCatalogs.Add(entity);
        }

        await _context.SaveChangesAsync(ct);
        return Result<DeductionGroupDto>.Success(new DeductionGroupDto(
            entity.Id,
            entity.CompanyId,
            entity.GroupName,
            entity.SortOrder,
            entity.Status,
            entity.CreatedAtUtc,
            entity.CreatedBy));
    }

    public async Task<Result<string>> DeleteDeductionGroupAsync(
        int id,
        int companyId,
        string user,
        CancellationToken ct = default)
    {
        var entity = await _context.PayrollDeductionGroupCatalogs
            .FirstOrDefaultAsync(g => g.Id == id && g.CompanyId == companyId && !g.IsDeleted, ct);

        if (entity == null)
        {
            return Result<string>.Failure("No se pudo encontrar el grupo a eliminar.");
        }

        entity.IsDeleted = true;
        entity.DeletedAtUtc = DateTime.UtcNow;
        entity.DeletedBy = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        entity.Status = "ELIMINADO";

        await _context.SaveChangesAsync(ct);
        return Result<string>.Success($"Grupo de Deducciones Eliminado {id}");
    }

    public async Task<PagedResult<DeductionGroupDto>> PickDeductionGroupsAsync(
        string? filter,
        int companyId,
        int page = 1,
        int pageSize = 20,
        CancellationToken ct = default)
    {
        return await GetDeductionGroupsPagedAsync(companyId, page, pageSize, filter, ct);
    }

    public async Task<List<DeductionGroupDto>> GetDeductionGroupsCatalogAsync(
        int companyId,
        CancellationToken ct = default)
    {
        return await _context.PayrollDeductionGroupCatalogs
            .AsNoTracking()
            .Where(g => g.CompanyId == companyId && !g.IsDeleted)
            .OrderBy(g => g.SortOrder)
            .ThenBy(g => g.GroupName)
            .Select(g => new DeductionGroupDto(
                g.Id,
                g.CompanyId,
                g.GroupName,
                g.SortOrder,
                g.Status,
                g.CreatedAtUtc,
                g.CreatedBy))
            .ToListAsync(ct);
    }

    public async Task<List<GroupPercentageDto>> GetGroupPercentagesAsync(
        int companyId,
        int? groupId,
        CancellationToken ct = default)
    {
        var query = _context.PayrollDeductionGroupPercentages
            .AsNoTracking()
            .Include(p => p.DeductionGroup)
            .Where(p => p.CompanyId == companyId && !p.IsDeleted);

        if (groupId.HasValue && groupId.Value > 0)
        {
            query = query.Where(p => p.DeductionGroupId == groupId.Value);
        }

        return await query
            .OrderBy(p => p.SortOrder)
            .ThenBy(p => p.Id)
            .Select(p => new GroupPercentageDto(
                p.Id,
                p.CompanyId,
                p.DeductionGroupId,
                p.DeductionGroup != null ? p.DeductionGroup.GroupName : string.Empty,
                p.Percentage,
                p.CapAmount,
                p.SortOrder,
                p.Status,
                p.CreatedAtUtc,
                p.CreatedBy))
            .ToListAsync(ct);
    }

    public async Task<Result<GroupPercentageDto>> SaveGroupPercentageAsync(
        SaveGroupPercentageRequest request,
        CancellationToken ct = default)
    {
        if (request.CompanyId <= 0)
        {
            return Result<GroupPercentageDto>.Failure("La empresa es requerida.");
        }

        if (request.DeductionGroupId <= 0)
        {
            return Result<GroupPercentageDto>.Failure("El grupo de deducción es requerido.");
        }

        bool groupExists = await _context.PayrollDeductionGroupCatalogs
            .AnyAsync(g => g.Id == request.DeductionGroupId && g.CompanyId == request.CompanyId && !g.IsDeleted, ct);

        if (!groupExists)
        {
            return Result<GroupPercentageDto>.Failure("El grupo de deducción especificado no existe o está inactivo.");
        }

        if (request.Percentage < 0)
        {
            return Result<GroupPercentageDto>.Failure("El porcentaje no puede ser negativo.");
        }

        var currentActiveTotal = await _context.PayrollDeductionGroupPercentages
            .Where(p => p.CompanyId == request.CompanyId
                     && (!request.Id.HasValue || p.Id != request.Id.Value)
                     && !p.IsDeleted)
            .SumAsync(p => p.Percentage, ct);

        if (currentActiveTotal + request.Percentage > 100.00m)
        {
            string capError = request.Id.HasValue && request.Id.Value > 0
                ? "Favor de Revisar el Porcentaje Excede el 100% "
                : "Favor de revisar el Porcentaje No Puede ser Mayor a 100% ";
            return Result<GroupPercentageDto>.Failure(capError);
        }

        string currentUser = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();

        PayrollDeductionGroupPercentage entity;
        if (request.Id.HasValue && request.Id.Value > 0)
        {
            var existing = await _context.PayrollDeductionGroupPercentages
                .FirstOrDefaultAsync(p => p.Id == request.Id.Value && p.CompanyId == request.CompanyId && !p.IsDeleted, ct);

            if (existing == null)
            {
                return Result<GroupPercentageDto>.Failure("No se encontró la regla de porcentaje de grupo solicitada.");
            }

            existing.DeductionGroupId = request.DeductionGroupId;
            existing.Percentage = request.Percentage;
            existing.CapAmount = request.CapAmount;
            existing.SortOrder = request.SortOrder;
            existing.UpdatedAtUtc = DateTime.UtcNow;
            existing.UpdatedBy = currentUser;
            entity = existing;
        }
        else
        {
            entity = new PayrollDeductionGroupPercentage
            {
                CompanyId = request.CompanyId,
                DeductionGroupId = request.DeductionGroupId,
                Percentage = request.Percentage,
                CapAmount = request.CapAmount,
                SortOrder = request.SortOrder,
                Status = "ACTIVO",
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = currentUser
            };
            _context.PayrollDeductionGroupPercentages.Add(entity);
        }

        await _context.SaveChangesAsync(ct);

        var group = await _context.PayrollDeductionGroupCatalogs
            .AsNoTracking()
            .FirstOrDefaultAsync(g => g.Id == entity.DeductionGroupId, ct);

        return Result<GroupPercentageDto>.Success(new GroupPercentageDto(
            entity.Id,
            entity.CompanyId,
            entity.DeductionGroupId,
            group?.GroupName ?? string.Empty,
            entity.Percentage,
            entity.CapAmount,
            entity.SortOrder,
            entity.Status,
            entity.CreatedAtUtc,
            entity.CreatedBy));
    }

    public async Task<Result<string>> DeleteGroupPercentageAsync(
        int id,
        int companyId,
        string user,
        CancellationToken ct = default)
    {
        var entity = await _context.PayrollDeductionGroupPercentages
            .FirstOrDefaultAsync(p => p.Id == id && p.CompanyId == companyId && !p.IsDeleted, ct);

        if (entity == null)
        {
            return Result<string>.Failure("No se encontró la regla de porcentaje de grupo a eliminar.");
        }

        entity.IsDeleted = true;
        entity.DeletedAtUtc = DateTime.UtcNow;
        entity.DeletedBy = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        entity.Status = "ELIMINADO";

        await _context.SaveChangesAsync(ct);
        return Result<string>.Success($" Porcentaje de Grupo {id} Eliminado.");
    }
}
