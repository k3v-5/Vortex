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

public partial class SpecializedOperationsPayrollService
{
    public async Task<Result<IReadOnlyList<SpecializedPayrollPeriodLegacyDto>>> GetCargoLashingPeriodsLegacyAsync(
        int companyId,
        int? fiscalYear = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<IReadOnlyList<SpecializedPayrollPeriodLegacyDto>>.Failure("Empresa requerida.", "VALIDATION_ERROR");

        var query = _context.CargoLashingPayrollPeriods
            .AsNoTracking()
            .Where(p => p.CompanyId == companyId && !p.IsDeleted);

        if (fiscalYear.HasValue && fiscalYear.Value > 0)
            query = query.Where(p => p.FiscalYear == fiscalYear.Value);

        var list = await query
            .OrderByDescending(p => p.FiscalYear)
            .ThenByDescending(p => p.PeriodNumber)
            .Select(p => MapLegacyPeriodDto(p.Id, p.CompanyId, p.PeriodFolio, p.PeriodName, p.PeriodNumber, p.FiscalYear, p.StartDate, p.EndDate, p.Status, null))
            .ToListAsync(ct);

        return Result<IReadOnlyList<SpecializedPayrollPeriodLegacyDto>>.Success(list);
    }

    public async Task<Result<SpecializedPayrollPeriodLegacyDto>> GetCargoLashingPeriodLegacyByIdAsync(
        int companyId,
        int id,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<SpecializedPayrollPeriodLegacyDto>.Failure("Empresa requerida.", "VALIDATION_ERROR");

        var entity = await _context.CargoLashingPayrollPeriods
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.Id == id && p.CompanyId == companyId && !p.IsDeleted, ct);

        if (entity is null)
            return Result<SpecializedPayrollPeriodLegacyDto>.Failure("Periodo de nómina de amarradores no encontrado.", "NOT_FOUND");

        return Result<SpecializedPayrollPeriodLegacyDto>.Success(
            MapLegacyPeriodDto(entity.Id, entity.CompanyId, entity.PeriodFolio, entity.PeriodName, entity.PeriodNumber, entity.FiscalYear, entity.StartDate, entity.EndDate, entity.Status, null));
    }

    public async Task<Result<SpecializedPayrollPeriodLegacyDto>> SaveCargoLashingPeriodLegacyAsync(
        SaveSpecializedPayrollPeriodLegacyRequest request,
        CancellationToken ct = default)
    {
        if (request.CompanyId <= 0)
            return Result<SpecializedPayrollPeriodLegacyDto>.Failure("Empresa requerida.", "VALIDATION_ERROR");

        var err = ValidateSpecializedPayrollPeriod(request);
        if (err is not null)
            return Result<SpecializedPayrollPeriodLegacyDto>.Failure(err, "VALIDATION_ERROR");

        var fiscalYear = request.FiscalYear > 0 ? request.FiscalYear : request.StartDate.Year;
        var status = NormalizePeriodStatus(request.Status);
        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();

        var duplicate = await _context.CargoLashingPayrollPeriods
            .AnyAsync(p => p.CompanyId == request.CompanyId && !p.IsDeleted &&
                           p.Id != request.Id && p.FiscalYear == fiscalYear && p.PeriodNumber == request.PeriodNumber, ct);

        if (duplicate)
            return Result<SpecializedPayrollPeriodLegacyDto>.Failure(
                $"Ya existe un periodo {request.PeriodNumber} para el ejercicio {fiscalYear}.", "DUPLICATE_PERIOD");

        CargoLashingPayrollPeriod? entity;
        if (request.Id <= 0)
        {
            entity = new CargoLashingPayrollPeriod
            {
                CompanyId = request.CompanyId,
                FiscalYear = fiscalYear,
                PeriodNumber = request.PeriodNumber,
                PeriodFolio = $"AMR-{fiscalYear}-P{request.PeriodNumber:D2}",
                PeriodName = request.PeriodName.Trim(),
                StartDate = request.StartDate,
                EndDate = request.EndDate,
                Status = status,
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = actor
            };
            _context.CargoLashingPayrollPeriods.Add(entity);
        }
        else
        {
            entity = await _context.CargoLashingPayrollPeriods
                .FirstOrDefaultAsync(p => p.Id == request.Id && p.CompanyId == request.CompanyId && !p.IsDeleted, ct);

            if (entity is null)
                return Result<SpecializedPayrollPeriodLegacyDto>.Failure("Periodo de nómina de amarradores no encontrado.", "NOT_FOUND");

            entity.FiscalYear = fiscalYear;
            entity.PeriodNumber = request.PeriodNumber;
            entity.PeriodFolio = $"AMR-{fiscalYear}-P{request.PeriodNumber:D2}";
            entity.PeriodName = request.PeriodName.Trim();
            entity.StartDate = request.StartDate;
            entity.EndDate = request.EndDate;
            entity.Status = status;
            entity.UpdatedAtUtc = DateTime.UtcNow;
            entity.UpdatedBy = actor;
        }

        await _context.SaveChangesAsync(ct);
        return Result<SpecializedPayrollPeriodLegacyDto>.Success(
            MapLegacyPeriodDto(entity.Id, entity.CompanyId, entity.PeriodFolio, entity.PeriodName, entity.PeriodNumber, entity.FiscalYear, entity.StartDate, entity.EndDate, entity.Status, $"El registro {entity.Id} fue actualizado!."));
    }

    public async Task<Result<string>> DeleteCargoLashingPeriodLegacyAsync(
        int companyId,
        int id,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<string>.Failure("Empresa requerida.", "VALIDATION_ERROR");

        var entity = await _context.CargoLashingPayrollPeriods
            .FirstOrDefaultAsync(p => p.Id == id && p.CompanyId == companyId && !p.IsDeleted, ct);

        if (entity is null)
            return Result<string>.Failure("Periodo de nómina de amarradores no encontrado.", "NOT_FOUND");

        var hasReceipts = await _context.CargoLashingPayrollReceipts
            .AnyAsync(r => r.CompanyId == companyId && r.PeriodId == id && !r.IsDeleted, ct);

        if (hasReceipts)
            return Result<string>.Failure("No es posible eliminar un periodo que ya cuenta con recibos registrados.", "PERIOD_IN_USE");

        entity.IsDeleted = true;
        entity.DeletedAtUtc = DateTime.UtcNow;
        entity.DeletedBy = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        await _context.SaveChangesAsync(ct);
        return Result<string>.Success("Registro Eliminado.");
    }

    public async Task<Result<IReadOnlyList<SpecializedPayrollPeriodLegacyDto>>> GetOperatorSchoolPeriodsLegacyAsync(
        int companyId,
        int? fiscalYear = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<IReadOnlyList<SpecializedPayrollPeriodLegacyDto>>.Failure("Empresa requerida.", "VALIDATION_ERROR");

        var query = _context.OperatorSchoolPayrollPeriods
            .AsNoTracking()
            .Where(p => p.CompanyId == companyId && !p.IsDeleted);

        if (fiscalYear.HasValue && fiscalYear.Value > 0)
            query = query.Where(p => p.FiscalYear == fiscalYear.Value);

        var list = await query
            .OrderByDescending(p => p.FiscalYear)
            .ThenByDescending(p => p.PeriodNumber)
            .Select(p => MapLegacyPeriodDto(p.Id, p.CompanyId, p.PeriodFolio, p.PeriodName, p.PeriodNumber, p.FiscalYear, p.StartDate, p.EndDate, p.Status, null))
            .ToListAsync(ct);

        return Result<IReadOnlyList<SpecializedPayrollPeriodLegacyDto>>.Success(list);
    }

    public async Task<Result<SpecializedPayrollPeriodLegacyDto>> GetOperatorSchoolPeriodLegacyByIdAsync(
        int companyId,
        int id,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<SpecializedPayrollPeriodLegacyDto>.Failure("Empresa requerida.", "VALIDATION_ERROR");

        var entity = await _context.OperatorSchoolPayrollPeriods
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.Id == id && p.CompanyId == companyId && !p.IsDeleted, ct);

        if (entity is null)
            return Result<SpecializedPayrollPeriodLegacyDto>.Failure("Periodo de nómina de escuelita no encontrado.", "NOT_FOUND");

        return Result<SpecializedPayrollPeriodLegacyDto>.Success(
            MapLegacyPeriodDto(entity.Id, entity.CompanyId, entity.PeriodFolio, entity.PeriodName, entity.PeriodNumber, entity.FiscalYear, entity.StartDate, entity.EndDate, entity.Status, null));
    }

    public async Task<Result<SpecializedPayrollPeriodLegacyDto>> SaveOperatorSchoolPeriodLegacyAsync(
        SaveSpecializedPayrollPeriodLegacyRequest request,
        CancellationToken ct = default)
    {
        if (request.CompanyId <= 0)
            return Result<SpecializedPayrollPeriodLegacyDto>.Failure("Empresa requerida.", "VALIDATION_ERROR");

        var err = ValidateSpecializedPayrollPeriod(request);
        if (err is not null)
            return Result<SpecializedPayrollPeriodLegacyDto>.Failure(err, "VALIDATION_ERROR");

        var fiscalYear = request.FiscalYear > 0 ? request.FiscalYear : request.StartDate.Year;
        var status = NormalizePeriodStatus(request.Status);
        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();

        var duplicate = await _context.OperatorSchoolPayrollPeriods
            .AnyAsync(p => p.CompanyId == request.CompanyId && !p.IsDeleted &&
                           p.Id != request.Id && p.FiscalYear == fiscalYear && p.PeriodNumber == request.PeriodNumber, ct);

        if (duplicate)
            return Result<SpecializedPayrollPeriodLegacyDto>.Failure(
                $"Ya existe un periodo {request.PeriodNumber} para el ejercicio {fiscalYear}.", "DUPLICATE_PERIOD");

        OperatorSchoolPayrollPeriod? entity;
        if (request.Id <= 0)
        {
            entity = new OperatorSchoolPayrollPeriod
            {
                CompanyId = request.CompanyId,
                FiscalYear = fiscalYear,
                PeriodNumber = request.PeriodNumber,
                PeriodFolio = $"ESC-{fiscalYear}-P{request.PeriodNumber:D2}",
                PeriodName = request.PeriodName.Trim(),
                StartDate = request.StartDate,
                EndDate = request.EndDate,
                Status = status,
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = actor
            };
            _context.OperatorSchoolPayrollPeriods.Add(entity);
        }
        else
        {
            entity = await _context.OperatorSchoolPayrollPeriods
                .FirstOrDefaultAsync(p => p.Id == request.Id && p.CompanyId == request.CompanyId && !p.IsDeleted, ct);

            if (entity is null)
                return Result<SpecializedPayrollPeriodLegacyDto>.Failure("Periodo de nómina de escuelita no encontrado.", "NOT_FOUND");

            entity.FiscalYear = fiscalYear;
            entity.PeriodNumber = request.PeriodNumber;
            entity.PeriodFolio = $"ESC-{fiscalYear}-P{request.PeriodNumber:D2}";
            entity.PeriodName = request.PeriodName.Trim();
            entity.StartDate = request.StartDate;
            entity.EndDate = request.EndDate;
            entity.Status = status;
            entity.UpdatedAtUtc = DateTime.UtcNow;
            entity.UpdatedBy = actor;
        }

        await _context.SaveChangesAsync(ct);
        return Result<SpecializedPayrollPeriodLegacyDto>.Success(
            MapLegacyPeriodDto(entity.Id, entity.CompanyId, entity.PeriodFolio, entity.PeriodName, entity.PeriodNumber, entity.FiscalYear, entity.StartDate, entity.EndDate, entity.Status, $"El registro {entity.Id} fue actualizado!."));
    }

    public async Task<Result<string>> DeleteOperatorSchoolPeriodLegacyAsync(
        int companyId,
        int id,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<string>.Failure("Empresa requerida.", "VALIDATION_ERROR");

        var entity = await _context.OperatorSchoolPayrollPeriods
            .FirstOrDefaultAsync(p => p.Id == id && p.CompanyId == companyId && !p.IsDeleted, ct);

        if (entity is null)
            return Result<string>.Failure("Periodo de nómina de escuelita no encontrado.", "NOT_FOUND");

        var hasReceipts = await _context.OperatorSchoolPayrollReceipts
            .AnyAsync(r => r.CompanyId == companyId && r.PeriodId == id && !r.IsDeleted, ct);

        if (hasReceipts)
            return Result<string>.Failure("No es posible eliminar un periodo que ya cuenta con recibos registrados.", "PERIOD_IN_USE");

        entity.IsDeleted = true;
        entity.DeletedAtUtc = DateTime.UtcNow;
        entity.DeletedBy = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        await _context.SaveChangesAsync(ct);
        return Result<string>.Success("Registro Eliminado.");
    }

    private static string? ValidateSpecializedPayrollPeriod(SaveSpecializedPayrollPeriodLegacyRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.PeriodName))
            return "El nombre del periodo es obligatorio.";
        if (request.PeriodNumber <= 0)
            return "El número de periodo debe ser mayor a cero.";
        if (request.StartDate > request.EndDate)
            return "La fecha inicial no puede ser mayor a la fecha final.";
        return null;
    }

    private static string NormalizePeriodStatus(string? status)
    {
        var value = (status ?? string.Empty).Trim().ToUpperInvariant();
        return value is "CERRADO" or "CLOSED" ? "CERRADO" : "ABIERTO";
    }

    private static SpecializedPayrollPeriodLegacyDto MapLegacyPeriodDto(
        int id, int companyId, string folio, string name, int number, int fiscalYear,
        DateTime startDate, DateTime endDate, string status, string? legacyMessage) =>
        new(id, companyId, folio, name, number, fiscalYear, startDate, endDate, status, legacyMessage);
}
