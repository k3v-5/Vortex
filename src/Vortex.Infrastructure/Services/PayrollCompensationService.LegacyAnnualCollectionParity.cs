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
    public async Task<List<AnnualCollectionGlobalDto>> GetAnnualCollectionsGlobalAsync(
        int companyId,
        CancellationToken ct = default)
    {
        var list = await _context.AnnualCollectionGlobalDeductions
            .AsNoTracking()
            .Where(d => d.CompanyId == companyId && !d.IsDeleted)
            .OrderBy(d => d.StartDate)
            .ThenBy(d => d.Id)
            .Select(d => new AnnualCollectionGlobalDto(
                d.Id,
                d.CompanyId,
                d.DeductionConceptId,
                string.Empty,
                d.WorkerSubTypeId,
                d.WorkerSubTypeDescription,
                d.StartDate,
                d.EndDate,
                (d.EndDate.Date - d.StartDate.Date).Days + 1,
                d.TotalAmount,
                d.DailyDiscount,
                d.Status,
                d.CreatedAtUtc,
                d.CreatedBy))
            .ToListAsync(ct);

        return list;
    }

    public async Task<Result<AnnualCollectionGlobalDto>> SaveAnnualCollectionGlobalAsync(
        SaveAnnualCollectionGlobalRequest request,
        CancellationToken ct = default)
    {
        if (request.CompanyId <= 0)
        {
            return Result<AnnualCollectionGlobalDto>.Failure("La empresa es requerida.");
        }

        if (request.DeductionConceptId <= 0)
        {
            return Result<AnnualCollectionGlobalDto>.Failure("El concepto de deducción es requerido.");
        }

        if (request.EndDate < request.StartDate)
        {
            return Result<AnnualCollectionGlobalDto>.Failure("La fecha final no puede ser anterior a la inicial.");
        }

        if (request.TotalAmount <= 0)
        {
            return Result<AnnualCollectionGlobalDto>.Failure("El importe debe ser mayor a cero.");
        }

        // Date overlap check
        bool overlap = await _context.AnnualCollectionGlobalDeductions
            .AnyAsync(d => d.CompanyId == request.CompanyId
                        && d.DeductionConceptId == request.DeductionConceptId
                        && d.WorkerSubTypeId == request.WorkerSubTypeId
                        && (!request.Id.HasValue || d.Id != request.Id.Value)
                        && !d.IsDeleted
                        && d.StartDate <= request.EndDate
                        && d.EndDate >= request.StartDate, ct);

        if (overlap)
        {
            return Result<AnnualCollectionGlobalDto>.Failure(
                "Ya existe un rango un periodo que contiene alguno de los días seleccionados.");
        }

        int days = (request.EndDate.Date - request.StartDate.Date).Days + 1;
        decimal dailyDiscount = days > 0 ? Math.Round(request.TotalAmount / days, 2, MidpointRounding.ToEven) : 0m;
        string currentUser = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();

        AnnualCollectionGlobalDeduction entity;
        if (request.Id.HasValue && request.Id.Value > 0)
        {
            var existing = await _context.AnnualCollectionGlobalDeductions
                .FirstOrDefaultAsync(d => d.Id == request.Id.Value && d.CompanyId == request.CompanyId && !d.IsDeleted, ct);

            if (existing == null)
            {
                return Result<AnnualCollectionGlobalDto>.Failure("No se encontró el registro de recaudación anual.");
            }

            existing.DeductionConceptId = request.DeductionConceptId;
            existing.WorkerSubTypeId = request.WorkerSubTypeId;
            existing.WorkerSubTypeDescription = request.WorkerSubTypeDescription ?? string.Empty;
            existing.StartDate = request.StartDate;
            existing.EndDate = request.EndDate;
            existing.TotalAmount = request.TotalAmount;
            existing.DailyDiscount = dailyDiscount;
            existing.UpdatedAtUtc = DateTime.UtcNow;
            existing.UpdatedBy = currentUser;
            entity = existing;
        }
        else
        {
            entity = new AnnualCollectionGlobalDeduction
            {
                CompanyId = request.CompanyId,
                DeductionConceptId = request.DeductionConceptId,
                WorkerSubTypeId = request.WorkerSubTypeId,
                WorkerSubTypeDescription = request.WorkerSubTypeDescription ?? string.Empty,
                StartDate = request.StartDate,
                EndDate = request.EndDate,
                TotalAmount = request.TotalAmount,
                DailyDiscount = dailyDiscount,
                Status = "ACTIVO",
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = currentUser
            };
            _context.AnnualCollectionGlobalDeductions.Add(entity);
        }

        await _context.SaveChangesAsync(ct);

        return Result<AnnualCollectionGlobalDto>.Success(new AnnualCollectionGlobalDto(
            entity.Id,
            entity.CompanyId,
            entity.DeductionConceptId,
            string.Empty,
            entity.WorkerSubTypeId,
            entity.WorkerSubTypeDescription,
            entity.StartDate,
            entity.EndDate,
            days,
            entity.TotalAmount,
            entity.DailyDiscount,
            entity.Status,
            entity.CreatedAtUtc,
            entity.CreatedBy));
    }

    public async Task<Result<string>> DeleteAnnualCollectionGlobalAsync(
        int id,
        int companyId,
        string user,
        CancellationToken ct = default)
    {
        var entity = await _context.AnnualCollectionGlobalDeductions
            .FirstOrDefaultAsync(d => d.Id == id && d.CompanyId == companyId && !d.IsDeleted, ct);

        if (entity == null)
        {
            return Result<string>.Failure("No se encontró el registro de recaudación anual a eliminar.");
        }

        entity.IsDeleted = true;
        entity.DeletedAtUtc = DateTime.UtcNow;
        entity.DeletedBy = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        entity.Status = "ELIMINADO";

        await _context.SaveChangesAsync(ct);
        return Result<string>.Success($" Recaudacion Anual {id} Eliminado.");
    }

    public async Task<List<AnnualCollectionOperatorDto>> GetAnnualCollectionsOperatorAsync(
        int companyId,
        int operatorEmployeeId,
        CancellationToken ct = default)
    {
        var list = await _context.AnnualCollectionOperatorDeductions
            .AsNoTracking()
            .Where(d => d.CompanyId == companyId && d.OperatorEmployeeId == operatorEmployeeId && !d.IsDeleted)
            .OrderBy(d => d.StartDate)
            .ThenBy(d => d.Id)
            .Select(d => new AnnualCollectionOperatorDto(
                d.Id,
                d.CompanyId,
                d.OperatorEmployeeId,
                string.Empty,
                d.DeductionConceptId,
                string.Empty,
                d.StartDate,
                d.EndDate,
                (d.EndDate.Date - d.StartDate.Date).Days + 1,
                d.TotalAmount,
                d.DailyDiscount,
                d.Status,
                d.CreatedAtUtc,
                d.CreatedBy))
            .ToListAsync(ct);

        return list;
    }

    public async Task<Result<AnnualCollectionOperatorDto>> SaveAnnualCollectionOperatorAsync(
        SaveAnnualCollectionOperatorRequest request,
        CancellationToken ct = default)
    {
        if (request.CompanyId <= 0)
        {
            return Result<AnnualCollectionOperatorDto>.Failure("La empresa es requerida.");
        }

        if (request.OperatorEmployeeId <= 0)
        {
            return Result<AnnualCollectionOperatorDto>.Failure("El operador es requerido.");
        }

        if (request.DeductionConceptId <= 0)
        {
            return Result<AnnualCollectionOperatorDto>.Failure("El concepto de deducción es requerido.");
        }

        if (request.EndDate < request.StartDate)
        {
            return Result<AnnualCollectionOperatorDto>.Failure("La fecha final no puede ser anterior a la inicial.");
        }

        if (request.TotalAmount <= 0)
        {
            return Result<AnnualCollectionOperatorDto>.Failure("El importe debe ser mayor a cero.");
        }

        bool operatorExists = await _context.Employees
            .AnyAsync(e => e.Id == request.OperatorEmployeeId && e.CompanyId == request.CompanyId && !e.IsDeleted, ct);

        if (!operatorExists)
        {
            return Result<AnnualCollectionOperatorDto>.Failure(
                "El operador no existe o no pertenece a la empresa especificada.");
        }

        // Date overlap check for this operator and deduction
        bool overlap = await _context.AnnualCollectionOperatorDeductions
            .AnyAsync(d => d.CompanyId == request.CompanyId
                        && d.OperatorEmployeeId == request.OperatorEmployeeId
                        && d.DeductionConceptId == request.DeductionConceptId
                        && (!request.Id.HasValue || d.Id != request.Id.Value)
                        && !d.IsDeleted
                        && d.StartDate <= request.EndDate
                        && d.EndDate >= request.StartDate, ct);

        if (overlap)
        {
            return Result<AnnualCollectionOperatorDto>.Failure(
                "Ya existe un rango un periodo que contiene alguno de los días seleccionados.");
        }

        int days = (request.EndDate.Date - request.StartDate.Date).Days + 1;
        decimal dailyDiscount = days > 0 ? Math.Round(request.TotalAmount / days, 2, MidpointRounding.ToEven) : 0m;
        string currentUser = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();

        AnnualCollectionOperatorDeduction entity;
        if (request.Id.HasValue && request.Id.Value > 0)
        {
            var existing = await _context.AnnualCollectionOperatorDeductions
                .FirstOrDefaultAsync(d => d.Id == request.Id.Value && d.CompanyId == request.CompanyId && !d.IsDeleted, ct);

            if (existing == null)
            {
                return Result<AnnualCollectionOperatorDto>.Failure(
                    "No se encontró el registro de recaudación anual del operador.");
            }

            existing.OperatorEmployeeId = request.OperatorEmployeeId;
            existing.DeductionConceptId = request.DeductionConceptId;
            existing.StartDate = request.StartDate;
            existing.EndDate = request.EndDate;
            existing.TotalAmount = request.TotalAmount;
            existing.DailyDiscount = dailyDiscount;
            existing.UpdatedAtUtc = DateTime.UtcNow;
            existing.UpdatedBy = currentUser;
            entity = existing;
        }
        else
        {
            entity = new AnnualCollectionOperatorDeduction
            {
                CompanyId = request.CompanyId,
                OperatorEmployeeId = request.OperatorEmployeeId,
                DeductionConceptId = request.DeductionConceptId,
                StartDate = request.StartDate,
                EndDate = request.EndDate,
                TotalAmount = request.TotalAmount,
                DailyDiscount = dailyDiscount,
                Status = "ACTIVO",
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = currentUser
            };
            _context.AnnualCollectionOperatorDeductions.Add(entity);
        }

        await _context.SaveChangesAsync(ct);

        var operatorEmployee = await _context.Employees
            .AsNoTracking()
            .FirstOrDefaultAsync(e => e.Id == entity.OperatorEmployeeId, ct);

        string operatorFullName = operatorEmployee != null
            ? $"{operatorEmployee.FirstName} {operatorEmployee.LastName}".Trim()
            : string.Empty;

        return Result<AnnualCollectionOperatorDto>.Success(new AnnualCollectionOperatorDto(
            entity.Id,
            entity.CompanyId,
            entity.OperatorEmployeeId,
            operatorFullName,
            entity.DeductionConceptId,
            string.Empty,
            entity.StartDate,
            entity.EndDate,
            days,
            entity.TotalAmount,
            entity.DailyDiscount,
            entity.Status,
            entity.CreatedAtUtc,
            entity.CreatedBy));
    }

    public async Task<Result<string>> DeleteAnnualCollectionOperatorAsync(
        int id,
        int companyId,
        string user,
        CancellationToken ct = default)
    {
        var entity = await _context.AnnualCollectionOperatorDeductions
            .FirstOrDefaultAsync(d => d.Id == id && d.CompanyId == companyId && !d.IsDeleted, ct);

        if (entity == null)
        {
            return Result<string>.Failure("No se encontró el registro de recaudación anual del operador a eliminar.");
        }

        entity.IsDeleted = true;
        entity.DeletedAtUtc = DateTime.UtcNow;
        entity.DeletedBy = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        entity.Status = "ELIMINADO";

        await _context.SaveChangesAsync(ct);
        return Result<string>.Success($" Recaudacion Anual Operador {id} Eliminado.");
    }
}
