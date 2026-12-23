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
    public async Task<List<OperatorGroupPercentageDto>> GetOperatorGroupPercentagesAsync(
        int companyId,
        int operatorEmployeeId,
        CancellationToken ct = default)
    {
        return await _context.OperatorDeductionGroupPercentages
            .AsNoTracking()
            .Include(p => p.DeductionGroup)
            .Where(p => p.CompanyId == companyId && p.OperatorEmployeeId == operatorEmployeeId && !p.IsDeleted)
            .OrderBy(p => p.SortOrder)
            .ThenBy(p => p.Id)
            .Select(p => new OperatorGroupPercentageDto(
                p.Id,
                p.CompanyId,
                p.OperatorEmployeeId,
                string.Empty,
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

    public async Task<Result<OperatorGroupPercentageDto>> SaveOperatorGroupPercentageAsync(
        SaveOperatorGroupPercentageRequest request,
        CancellationToken ct = default)
    {
        if (request.CompanyId <= 0)
        {
            return Result<OperatorGroupPercentageDto>.Failure("La empresa es requerida.");
        }

        if (request.OperatorEmployeeId <= 0)
        {
            return Result<OperatorGroupPercentageDto>.Failure("El operador es requerido.");
        }

        if (request.DeductionGroupId <= 0)
        {
            return Result<OperatorGroupPercentageDto>.Failure("El grupo de deducción es requerido.");
        }

        bool operatorExists = await _context.Employees
            .AnyAsync(e => e.Id == request.OperatorEmployeeId && e.CompanyId == request.CompanyId && !e.IsDeleted, ct);

        if (!operatorExists)
        {
            return Result<OperatorGroupPercentageDto>.Failure(
                "El operador no existe o no pertenece a la empresa especificada.");
        }

        bool groupExists = await _context.PayrollDeductionGroupCatalogs
            .AnyAsync(g => g.Id == request.DeductionGroupId && g.CompanyId == request.CompanyId && !g.IsDeleted, ct);

        if (!groupExists)
        {
            return Result<OperatorGroupPercentageDto>.Failure(
                "El grupo de deducción especificado no existe o está inactivo.");
        }

        if (request.Percentage < 0)
        {
            return Result<OperatorGroupPercentageDto>.Failure("El porcentaje no puede ser negativo.");
        }

        var currentOperatorTotal = await _context.OperatorDeductionGroupPercentages
            .Where(p => p.CompanyId == request.CompanyId
                     && p.OperatorEmployeeId == request.OperatorEmployeeId
                     && (!request.Id.HasValue || p.Id != request.Id.Value)
                     && !p.IsDeleted)
            .SumAsync(p => p.Percentage, ct);

        if (currentOperatorTotal + request.Percentage > 100.00m)
        {
            return Result<OperatorGroupPercentageDto>.Failure("Favor de Revisar el Porcentaje Excede el 100% ");
        }

        string currentUser = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();

        OperatorDeductionGroupPercentage entity;
        if (request.Id.HasValue && request.Id.Value > 0)
        {
            var existing = await _context.OperatorDeductionGroupPercentages
                .FirstOrDefaultAsync(p => p.Id == request.Id.Value && p.CompanyId == request.CompanyId && !p.IsDeleted, ct);

            if (existing == null)
            {
                return Result<OperatorGroupPercentageDto>.Failure(
                    "No se encontró el porcentaje de deducción para el operador.");
            }

            existing.OperatorEmployeeId = request.OperatorEmployeeId;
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
            entity = new OperatorDeductionGroupPercentage
            {
                CompanyId = request.CompanyId,
                OperatorEmployeeId = request.OperatorEmployeeId,
                DeductionGroupId = request.DeductionGroupId,
                Percentage = request.Percentage,
                CapAmount = request.CapAmount,
                SortOrder = request.SortOrder,
                Status = "ACTIVO",
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = currentUser
            };
            _context.OperatorDeductionGroupPercentages.Add(entity);
        }

        await _context.SaveChangesAsync(ct);

        var operatorEmployee = await _context.Employees
            .AsNoTracking()
            .FirstOrDefaultAsync(e => e.Id == entity.OperatorEmployeeId, ct);

        var deductionGroup = await _context.PayrollDeductionGroupCatalogs
            .AsNoTracking()
            .FirstOrDefaultAsync(g => g.Id == entity.DeductionGroupId, ct);

        string operatorFullName = operatorEmployee != null
            ? $"{operatorEmployee.FirstName} {operatorEmployee.LastName}".Trim()
            : string.Empty;

        return Result<OperatorGroupPercentageDto>.Success(new OperatorGroupPercentageDto(
            entity.Id,
            entity.CompanyId,
            entity.OperatorEmployeeId,
            operatorFullName,
            entity.DeductionGroupId,
            deductionGroup?.GroupName ?? string.Empty,
            entity.Percentage,
            entity.CapAmount,
            entity.SortOrder,
            entity.Status,
            entity.CreatedAtUtc,
            entity.CreatedBy));
    }

    public async Task<Result<string>> DeleteOperatorGroupPercentageAsync(
        int id,
        int companyId,
        string user,
        CancellationToken ct = default)
    {
        var entity = await _context.OperatorDeductionGroupPercentages
            .FirstOrDefaultAsync(p => p.Id == id && p.CompanyId == companyId && !p.IsDeleted, ct);

        if (entity == null)
        {
            return Result<string>.Failure("No se encontró el porcentaje de deducción para el operador a eliminar.");
        }

        entity.IsDeleted = true;
        entity.DeletedAtUtc = DateTime.UtcNow;
        entity.DeletedBy = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        entity.Status = "ELIMINADO";

        await _context.SaveChangesAsync(ct);
        return Result<string>.Success($" Porcentaje de Deduccion Operador {id} Eliminado.");
    }
}
