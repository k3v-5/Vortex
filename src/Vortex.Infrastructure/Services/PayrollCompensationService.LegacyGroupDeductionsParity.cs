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
    public async Task<List<DeductionByGroupDto>> GetDeductionsByGroupAsync(
        int companyId,
        int? groupId,
        CancellationToken ct = default)
    {
        var query = _context.DeductionByGroupCatalogItems
            .AsNoTracking()
            .Include(d => d.DeductionGroup)
            .Where(d => d.CompanyId == companyId && !d.IsDeleted);

        if (groupId.HasValue && groupId.Value > 0)
        {
            query = query.Where(d => d.DeductionGroupId == groupId.Value);
        }

        var list = await query
            .OrderBy(d => d.SortOrder)
            .ThenBy(d => d.Id)
            .Select(d => new DeductionByGroupDto(
                d.Id,
                d.CompanyId,
                d.DeductionGroupId,
                d.DeductionGroup != null ? d.DeductionGroup.GroupName : string.Empty,
                d.DeductionConceptId,
                string.Empty,
                d.SortOrder,
                d.CapAmount,
                d.DeductionType,
                d.Percentage,
                d.Status,
                d.CreatedAtUtc,
                d.CreatedBy))
            .ToListAsync(ct);

        return list;
    }

    public async Task<Result<DeductionByGroupDto>> SaveDeductionByGroupAsync(
        SaveDeductionByGroupRequest request,
        CancellationToken ct = default)
    {
        if (request.CompanyId <= 0)
        {
            return Result<DeductionByGroupDto>.Failure("La empresa es requerida.");
        }

        if (request.DeductionGroupId <= 0)
        {
            return Result<DeductionByGroupDto>.Failure("El grupo de deducción es requerido.");
        }

        if (request.DeductionConceptId <= 0)
        {
            return Result<DeductionByGroupDto>.Failure("El concepto de deducción es requerido.");
        }

        bool groupExists = await _context.PayrollDeductionGroupCatalogs
            .AnyAsync(g => g.Id == request.DeductionGroupId && g.CompanyId == request.CompanyId && !g.IsDeleted, ct);

        if (!groupExists)
        {
            return Result<DeductionByGroupDto>.Failure("El grupo de deducción especificado no existe o está inactivo.");
        }

        // Duplicate check
        bool duplicate = await _context.DeductionByGroupCatalogItems
            .AnyAsync(d => d.CompanyId == request.CompanyId
                        && d.DeductionGroupId == request.DeductionGroupId
                        && d.DeductionConceptId == request.DeductionConceptId
                        && (!request.Id.HasValue || d.Id != request.Id.Value)
                        && !d.IsDeleted, ct);

        if (duplicate)
        {
            return Result<DeductionByGroupDto>.Failure("La Deduccion ya Existe.");
        }

        // 100% cumulative cap check for this group
        var currentTotal = await _context.DeductionByGroupCatalogItems
            .Where(d => d.CompanyId == request.CompanyId
                     && d.DeductionGroupId == request.DeductionGroupId
                     && (!request.Id.HasValue || d.Id != request.Id.Value)
                     && !d.IsDeleted)
            .SumAsync(d => d.Percentage, ct);

        if (currentTotal + request.Percentage > 100.00m)
        {
            return Result<DeductionByGroupDto>.Failure("Favor de Revisar el Porcentaje Excede el 100% ");
        }

        string currentUser = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();

        DeductionByGroupCatalogItem entity;
        if (request.Id.HasValue && request.Id.Value > 0)
        {
            var existing = await _context.DeductionByGroupCatalogItems
                .FirstOrDefaultAsync(d => d.Id == request.Id.Value && d.CompanyId == request.CompanyId && !d.IsDeleted, ct);

            if (existing == null)
            {
                return Result<DeductionByGroupDto>.Failure("No se encontró la regla de deducción por grupo.");
            }

            existing.DeductionGroupId = request.DeductionGroupId;
            existing.DeductionConceptId = request.DeductionConceptId;
            existing.SortOrder = request.SortOrder;
            existing.CapAmount = request.CapAmount;
            existing.DeductionType = request.DeductionType ?? string.Empty;
            existing.Percentage = request.Percentage;
            existing.UpdatedAtUtc = DateTime.UtcNow;
            existing.UpdatedBy = currentUser;
            entity = existing;
        }
        else
        {
            entity = new DeductionByGroupCatalogItem
            {
                CompanyId = request.CompanyId,
                DeductionGroupId = request.DeductionGroupId,
                DeductionConceptId = request.DeductionConceptId,
                SortOrder = request.SortOrder,
                CapAmount = request.CapAmount,
                DeductionType = request.DeductionType ?? string.Empty,
                Percentage = request.Percentage,
                Status = "ACTIVO",
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = currentUser
            };
            _context.DeductionByGroupCatalogItems.Add(entity);
        }

        await _context.SaveChangesAsync(ct);

        var group = await _context.PayrollDeductionGroupCatalogs
            .AsNoTracking()
            .FirstOrDefaultAsync(g => g.Id == entity.DeductionGroupId, ct);

        return Result<DeductionByGroupDto>.Success(new DeductionByGroupDto(
            entity.Id,
            entity.CompanyId,
            entity.DeductionGroupId,
            group?.GroupName ?? string.Empty,
            entity.DeductionConceptId,
            string.Empty,
            entity.SortOrder,
            entity.CapAmount,
            entity.DeductionType,
            entity.Percentage,
            entity.Status,
            entity.CreatedAtUtc,
            entity.CreatedBy));
    }

    public async Task<Result<string>> DeleteDeductionByGroupAsync(
        int id,
        int companyId,
        string user,
        CancellationToken ct = default)
    {
        var entity = await _context.DeductionByGroupCatalogItems
            .FirstOrDefaultAsync(d => d.Id == id && d.CompanyId == companyId && !d.IsDeleted, ct);

        if (entity == null)
        {
            return Result<string>.Failure("No se encontró la regla de deducción por grupo a eliminar.");
        }

        entity.IsDeleted = true;
        entity.DeletedAtUtc = DateTime.UtcNow;
        entity.DeletedBy = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        entity.Status = "ELIMINADO";

        await _context.SaveChangesAsync(ct);
        return Result<string>.Success($" Porcentaje de Deduccion {id} Eliminado.");
    }

    public async Task<List<OperatorDeductionByGroupDto>> GetOperatorDeductionsByGroupAsync(
        int companyId,
        int operatorEmployeeId,
        int? groupId,
        CancellationToken ct = default)
    {
        var query = _context.OperatorDeductionByGroupItems
            .AsNoTracking()
            .Include(d => d.DeductionGroup)
            .Where(d => d.CompanyId == companyId && d.OperatorEmployeeId == operatorEmployeeId && !d.IsDeleted);

        if (groupId.HasValue && groupId.Value > 0)
        {
            query = query.Where(d => d.DeductionGroupId == groupId.Value);
        }

        return await query
            .OrderBy(d => d.SortOrder)
            .ThenBy(d => d.Id)
            .Select(d => new OperatorDeductionByGroupDto(
                d.Id,
                d.CompanyId,
                d.OperatorEmployeeId,
                string.Empty,
                d.DeductionGroupId,
                d.DeductionGroup != null ? d.DeductionGroup.GroupName : string.Empty,
                d.DeductionConceptId,
                string.Empty,
                d.SortOrder,
                d.CapAmount,
                d.DeductionType,
                d.Percentage,
                d.Status,
                d.CreatedAtUtc,
                d.CreatedBy))
            .ToListAsync(ct);
    }

    public async Task<Result<OperatorDeductionByGroupDto>> SaveOperatorDeductionByGroupAsync(
        SaveOperatorDeductionByGroupRequest request,
        CancellationToken ct = default)
    {
        if (request.CompanyId <= 0)
        {
            return Result<OperatorDeductionByGroupDto>.Failure("La empresa es requerida.");
        }

        if (request.OperatorEmployeeId <= 0)
        {
            return Result<OperatorDeductionByGroupDto>.Failure("El operador es requerido.");
        }

        if (request.DeductionGroupId <= 0)
        {
            return Result<OperatorDeductionByGroupDto>.Failure("El grupo de deducción es requerido.");
        }

        if (request.DeductionConceptId <= 0)
        {
            return Result<OperatorDeductionByGroupDto>.Failure("El concepto de deducción es requerido.");
        }

        bool operatorExists = await _context.Employees
            .AnyAsync(e => e.Id == request.OperatorEmployeeId && e.CompanyId == request.CompanyId && !e.IsDeleted, ct);

        if (!operatorExists)
        {
            return Result<OperatorDeductionByGroupDto>.Failure(
                "El operador no existe o no pertenece a la empresa especificada.");
        }

        bool groupExists = await _context.PayrollDeductionGroupCatalogs
            .AnyAsync(g => g.Id == request.DeductionGroupId && g.CompanyId == request.CompanyId && !g.IsDeleted, ct);

        if (!groupExists)
        {
            return Result<OperatorDeductionByGroupDto>.Failure(
                "El grupo de deducción especificado no existe o está inactivo.");
        }

        // Duplicate check
        bool duplicate = await _context.OperatorDeductionByGroupItems
            .AnyAsync(d => d.CompanyId == request.CompanyId
                        && d.OperatorEmployeeId == request.OperatorEmployeeId
                        && d.DeductionGroupId == request.DeductionGroupId
                        && d.DeductionConceptId == request.DeductionConceptId
                        && (!request.Id.HasValue || d.Id != request.Id.Value)
                        && !d.IsDeleted, ct);

        if (duplicate)
        {
            return Result<OperatorDeductionByGroupDto>.Failure("La Deduccion ya Existe.");
        }

        // 100% cumulative cap check for this operator and group
        var currentTotal = await _context.OperatorDeductionByGroupItems
            .Where(d => d.CompanyId == request.CompanyId
                     && d.OperatorEmployeeId == request.OperatorEmployeeId
                     && d.DeductionGroupId == request.DeductionGroupId
                     && (!request.Id.HasValue || d.Id != request.Id.Value)
                     && !d.IsDeleted)
            .SumAsync(d => d.Percentage, ct);

        if (currentTotal + request.Percentage > 100.00m)
        {
            return Result<OperatorDeductionByGroupDto>.Failure("Favor de Revisar el Porcentaje Excede el 100% ");
        }

        string currentUser = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();

        OperatorDeductionByGroupItem entity;
        if (request.Id.HasValue && request.Id.Value > 0)
        {
            var existing = await _context.OperatorDeductionByGroupItems
                .FirstOrDefaultAsync(d => d.Id == request.Id.Value && d.CompanyId == request.CompanyId && !d.IsDeleted, ct);

            if (existing == null)
            {
                return Result<OperatorDeductionByGroupDto>.Failure(
                    "No se encontró la regla de deducción por grupo del operador.");
            }

            existing.OperatorEmployeeId = request.OperatorEmployeeId;
            existing.DeductionGroupId = request.DeductionGroupId;
            existing.DeductionConceptId = request.DeductionConceptId;
            existing.SortOrder = request.SortOrder;
            existing.CapAmount = request.CapAmount;
            existing.DeductionType = request.DeductionType ?? string.Empty;
            existing.Percentage = request.Percentage;
            existing.UpdatedAtUtc = DateTime.UtcNow;
            existing.UpdatedBy = currentUser;
            entity = existing;
        }
        else
        {
            entity = new OperatorDeductionByGroupItem
            {
                CompanyId = request.CompanyId,
                OperatorEmployeeId = request.OperatorEmployeeId,
                DeductionGroupId = request.DeductionGroupId,
                DeductionConceptId = request.DeductionConceptId,
                SortOrder = request.SortOrder,
                CapAmount = request.CapAmount,
                DeductionType = request.DeductionType ?? string.Empty,
                Percentage = request.Percentage,
                Status = "ACTIVO",
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = currentUser
            };
            _context.OperatorDeductionByGroupItems.Add(entity);
        }

        await _context.SaveChangesAsync(ct);

        var operatorEmployee = await _context.Employees
            .AsNoTracking()
            .FirstOrDefaultAsync(e => e.Id == entity.OperatorEmployeeId, ct);

        var group = await _context.PayrollDeductionGroupCatalogs
            .AsNoTracking()
            .FirstOrDefaultAsync(g => g.Id == entity.DeductionGroupId, ct);

        string operatorFullName = operatorEmployee != null
            ? $"{operatorEmployee.FirstName} {operatorEmployee.LastName}".Trim()
            : string.Empty;

        return Result<OperatorDeductionByGroupDto>.Success(new OperatorDeductionByGroupDto(
            entity.Id,
            entity.CompanyId,
            entity.OperatorEmployeeId,
            operatorFullName,
            entity.DeductionGroupId,
            group?.GroupName ?? string.Empty,
            entity.DeductionConceptId,
            string.Empty,
            entity.SortOrder,
            entity.CapAmount,
            entity.DeductionType,
            entity.Percentage,
            entity.Status,
            entity.CreatedAtUtc,
            entity.CreatedBy));
    }

    public async Task<Result<string>> DeleteOperatorDeductionByGroupAsync(
        int id,
        int companyId,
        string user,
        CancellationToken ct = default)
    {
        var entity = await _context.OperatorDeductionByGroupItems
            .FirstOrDefaultAsync(d => d.Id == id && d.CompanyId == companyId && !d.IsDeleted, ct);

        if (entity == null)
        {
            return Result<string>.Failure("No se encontró la regla de deducción por grupo del operador a eliminar.");
        }

        entity.IsDeleted = true;
        entity.DeletedAtUtc = DateTime.UtcNow;
        entity.DeletedBy = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        entity.Status = "ELIMINADO";

        await _context.SaveChangesAsync(ct);
        return Result<string>.Success($" Porcentaje de Deduccion {id} Eliminado.");
    }
}
