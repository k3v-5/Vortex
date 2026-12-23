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

public partial class SavingsAndLoansService
{
    public async Task<Result<IReadOnlyList<SavingsPeriodLegacyDto>>> GetSavingsPeriodsLegacyAsync(
        int companyId,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<IReadOnlyList<SavingsPeriodLegacyDto>>.Failure("Empresa requerida.", "VALIDATION_ERROR");

        var periods = await _dbContext.SavingsFundCycles
            .AsNoTracking()
            .Where(p => p.CompanyId == companyId && !p.IsDeleted)
            .OrderByDescending(p => p.StartDateUtc)
            .ThenByDescending(p => p.Id)
            .ToListAsync(ct);

        var periodIds = periods.Select(p => p.Id).ToList();
        var enrolledPeriodIds = await _dbContext.EmployeeSavingsAccounts
            .AsNoTracking()
            .Where(a => a.CompanyId == companyId && periodIds.Contains(a.SavingsCycleId) && !a.IsDeleted)
            .Select(a => a.SavingsCycleId)
            .Distinct()
            .ToListAsync(ct);

        var lockedSet = enrolledPeriodIds.ToHashSet();
        var result = periods.Select(p => MapLegacySavingsPeriodDto(p, !lockedSet.Contains(p.Id), null)).ToList();
        return Result<IReadOnlyList<SavingsPeriodLegacyDto>>.Success(result);
    }

    public async Task<Result<SavingsPeriodLegacyDto>> GetSavingsPeriodLegacyByIdAsync(
        int companyId,
        int id,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<SavingsPeriodLegacyDto>.Failure("Empresa requerida.", "VALIDATION_ERROR");

        var period = await _dbContext.SavingsFundCycles
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.Id == id && p.CompanyId == companyId && !p.IsDeleted, ct);

        if (period is null)
            return Result<SavingsPeriodLegacyDto>.Failure("El periodo de caja de ahorro no existe.", "NOT_FOUND");

        var hasEnrollments = await _dbContext.EmployeeSavingsAccounts
            .AnyAsync(a => a.CompanyId == companyId && a.SavingsCycleId == id && !a.IsDeleted, ct);

        return Result<SavingsPeriodLegacyDto>.Success(MapLegacySavingsPeriodDto(period, !hasEnrollments, null));
    }

    public async Task<Result<SavingsPeriodLegacyDto>> SaveSavingsPeriodLegacyAsync(
        SaveSavingsPeriodLegacyRequest request,
        CancellationToken ct = default)
    {
        if (request.CompanyId <= 0)
            return Result<SavingsPeriodLegacyDto>.Failure("Empresa requerida.", "VALIDATION_ERROR");

        var validationError = ValidateSavingsPeriodRequest(request);
        if (validationError is not null)
            return Result<SavingsPeriodLegacyDto>.Failure(validationError, "VALIDATION_ERROR");

        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();

        if (request.Id <= 0)
        {
            var code = string.IsNullOrWhiteSpace(request.CycleCode)
                ? $"CA-{request.StartDateUtc:yyyyMM}-{Guid.NewGuid():N}"[..18].ToUpperInvariant()
                : request.CycleCode.Trim().ToUpperInvariant();

            var entity = new SavingsFundCycle
            {
                CompanyId = request.CompanyId,
                CycleCode = code,
                CycleName = string.IsNullOrWhiteSpace(request.CycleName)
                    ? $"Caja de Ahorro {request.StartDateUtc:yyyy-MM-dd} al {request.EndDateUtc:yyyy-MM-dd}"
                    : request.CycleName.Trim(),
                StartDateUtc = request.StartDateUtc,
                EndDateUtc = request.EndDateUtc,
                SettlementDateUtc = request.SettlementDateUtc,
                MaxMonthlySavingsAmount = request.MaxMonthlySavingsAmount,
                AnnualLoanInterestRatePercentage = request.AnnualLoanInterestRatePercentage,
                Status = "CERRADA",
                PresidentUserId = request.PresidentUserId.Trim(),
                TreasurerUserId = request.TreasurerUserId.Trim(),
                CommissionerUserId = request.CommissionerUserId.Trim(),
                Notes = request.Notes?.Trim(),
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = actor
            };

            _dbContext.SavingsFundCycles.Add(entity);
            await _dbContext.SaveChangesAsync(ct);
            return Result<SavingsPeriodLegacyDto>.Success(
                MapLegacySavingsPeriodDto(entity, true, $"El registro <b>{entity.Id}</b> fue Agregado!."));
        }

        var existing = await _dbContext.SavingsFundCycles
            .FirstOrDefaultAsync(p => p.Id == request.Id && p.CompanyId == request.CompanyId && !p.IsDeleted, ct);

        if (existing is null)
            return Result<SavingsPeriodLegacyDto>.Failure("El periodo de caja de ahorro no existe.", "NOT_FOUND");

        var hasEnrollments = await _dbContext.EmployeeSavingsAccounts
            .AnyAsync(a => a.CompanyId == request.CompanyId && a.SavingsCycleId == existing.Id && !a.IsDeleted, ct);

        if (hasEnrollments)
        {
            var lockedFieldsChanged =
                existing.StartDateUtc.Date != request.StartDateUtc.Date ||
                existing.EndDateUtc.Date != request.EndDateUtc.Date ||
                existing.SettlementDateUtc.Date != request.SettlementDateUtc.Date ||
                existing.MaxMonthlySavingsAmount != request.MaxMonthlySavingsAmount ||
                existing.AnnualLoanInterestRatePercentage != request.AnnualLoanInterestRatePercentage;

            if (lockedFieldsChanged)
                return Result<SavingsPeriodLegacyDto>.Failure(
                    "El periodo no permite modificar fechas, montos máximos o tasas porque ya cuenta con trabajadores inscritos.",
                    "PERIOD_LOCKED");
        }
        else
        {
            existing.StartDateUtc = request.StartDateUtc;
            existing.EndDateUtc = request.EndDateUtc;
            existing.SettlementDateUtc = request.SettlementDateUtc;
            existing.MaxMonthlySavingsAmount = request.MaxMonthlySavingsAmount;
            existing.AnnualLoanInterestRatePercentage = request.AnnualLoanInterestRatePercentage;
        }

        if (!string.IsNullOrWhiteSpace(request.CycleName))
            existing.CycleName = request.CycleName.Trim();
        existing.PresidentUserId = request.PresidentUserId.Trim();
        existing.TreasurerUserId = request.TreasurerUserId.Trim();
        existing.CommissionerUserId = request.CommissionerUserId.Trim();
        existing.Notes = request.Notes?.Trim();
        existing.UpdatedAtUtc = DateTime.UtcNow;
        existing.UpdatedBy = actor;

        await _dbContext.SaveChangesAsync(ct);
        return Result<SavingsPeriodLegacyDto>.Success(
            MapLegacySavingsPeriodDto(existing, !hasEnrollments, $"El registro <b>{existing.Id}</b> fue Actualizado!."));
    }

    public async Task<Result<SavingsPeriodLegacyDto>> UpdateSavingsPeriodStatusLegacyAsync(
        UpdateSavingsPeriodStatusLegacyRequest request,
        CancellationToken ct = default)
    {
        if (request.CompanyId <= 0)
            return Result<SavingsPeriodLegacyDto>.Failure("Empresa requerida.", "VALIDATION_ERROR");

        var entity = await _dbContext.SavingsFundCycles
            .FirstOrDefaultAsync(p => p.Id == request.PeriodId && p.CompanyId == request.CompanyId && !p.IsDeleted, ct);

        if (entity is null)
            return Result<SavingsPeriodLegacyDto>.Failure("El periodo de caja de ahorro no existe.", "NOT_FOUND");

        var normalized = string.IsNullOrWhiteSpace(request.TargetStatus)
            ? (string.Equals(entity.Status, "ABIERTA", StringComparison.OrdinalIgnoreCase) ? "CERRADA" : "ABIERTA")
            : request.TargetStatus.Trim().ToUpperInvariant();

        if (normalized != "ABIERTA" && normalized != "CERRADA")
            return Result<SavingsPeriodLegacyDto>.Failure("Estatus inválido. Valores permitidos: ABIERTA o CERRADA.", "VALIDATION_ERROR");

        if (normalized == "ABIERTA")
        {
            var anotherOpenExists = await _dbContext.SavingsFundCycles
                .AnyAsync(p => p.CompanyId == request.CompanyId && p.Id != entity.Id && !p.IsDeleted &&
                               (p.Status == "ABIERTA" || p.Status == "ACTIVO"), ct);

            if (anotherOpenExists)
                return Result<SavingsPeriodLegacyDto>.Failure("Para abrir la caja debe cerrar la anterior.", "ANOTHER_PERIOD_OPEN");
        }

        entity.Status = normalized;
        entity.UpdatedAtUtc = DateTime.UtcNow;
        entity.UpdatedBy = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();

        await _dbContext.SaveChangesAsync(ct);
        var hasEnrollments = await _dbContext.EmployeeSavingsAccounts
            .AnyAsync(a => a.CompanyId == request.CompanyId && a.SavingsCycleId == entity.Id && !a.IsDeleted, ct);

        return Result<SavingsPeriodLegacyDto>.Success(
            MapLegacySavingsPeriodDto(entity, !hasEnrollments, "Cambio de estatus exitoso."));
    }

    public async Task<Result<string>> DeleteSavingsPeriodLegacyAsync(
        int companyId,
        int id,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<string>.Failure("Empresa requerida.", "VALIDATION_ERROR");

        var entity = await _dbContext.SavingsFundCycles
            .FirstOrDefaultAsync(p => p.Id == id && p.CompanyId == companyId && !p.IsDeleted, ct);

        if (entity is null)
            return Result<string>.Failure("El periodo de caja de ahorro no existe.", "NOT_FOUND");

        var hasEnrollments = await _dbContext.EmployeeSavingsAccounts
            .AnyAsync(a => a.CompanyId == companyId && a.SavingsCycleId == id && !a.IsDeleted, ct);

        if (hasEnrollments)
            return Result<string>.Failure("No se puede eliminar el periodo porque ya tiene cuentas o trabajadores asociados.", "PERIOD_IN_USE");

        entity.IsDeleted = true;
        entity.DeletedAtUtc = DateTime.UtcNow;
        entity.DeletedBy = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        await _dbContext.SaveChangesAsync(ct);

        return Result<string>.Success("Registro Eliminado.");
    }

    private static string? ValidateSavingsPeriodRequest(SaveSavingsPeriodLegacyRequest request)
    {
        if (request.StartDateUtc >= request.EndDateUtc)
            return "La fecha fin debe ser mayor a la fecha inicio del periodo de caja de ahorro.";
        if (request.SettlementDateUtc < request.StartDateUtc)
            return "La fecha de finiquito de préstamo debe ser mayor o igual a la fecha de inicio.";
        if (request.MaxMonthlySavingsAmount < 0 || request.AnnualLoanInterestRatePercentage < 0)
            return "El monto máximo mensual y el interés anual deben ser mayores o iguales a cero.";
        if (string.IsNullOrWhiteSpace(request.PresidentUserId) ||
            string.IsNullOrWhiteSpace(request.TreasurerUserId) ||
            string.IsNullOrWhiteSpace(request.CommissionerUserId))
            return "Debe seleccionar Presidente, Tesorero y Comisario de la caja de ahorro.";
        return null;
    }

    private static SavingsPeriodLegacyDto MapLegacySavingsPeriodDto(SavingsFundCycle p, bool isEditable, string? legacyMessage) =>
        new(
            p.Id,
            p.CompanyId,
            p.CycleCode,
            p.CycleName,
            p.StartDateUtc,
            p.EndDateUtc,
            p.SettlementDateUtc,
            p.MaxMonthlySavingsAmount,
            p.AnnualLoanInterestRatePercentage,
            p.Status,
            p.PresidentUserId,
            p.TreasurerUserId,
            p.CommissionerUserId,
            p.Notes,
            isEditable,
            legacyMessage);
}
