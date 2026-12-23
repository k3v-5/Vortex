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

public partial class FleetEquipmentTaxonomyService
{
    public async Task<Result<IReadOnlyList<ModelYearFuelYieldTariffDto>>> ListModelYearFuelYieldTariffsLegacyAsync(
        int companyId,
        int? modelYear = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<IReadOnlyList<ModelYearFuelYieldTariffDto>>.Failure("Empresa requerida.", "INVALID_COMPANY");

        var query = _dbContext.ModelYearFuelYieldTariffs
            .AsNoTracking()
            .Where(t => t.CompanyId == companyId && !t.IsDeleted && t.Status != "ELIMINADO");

        if (modelYear.HasValue && modelYear.Value > 0)
            query = query.Where(t => t.ModelYear == modelYear.Value);

        var items = await query
            .OrderByDescending(t => t.ModelYear)
            .ThenBy(t => t.InitialYieldKmPerLiter)
            .Select(t => new ModelYearFuelYieldTariffDto(
                t.Id,
                t.CompanyId,
                t.ModelYear,
                t.InitialYieldKmPerLiter,
                t.FinalYieldKmPerLiter,
                t.TariffAmount,
                t.Status))
            .ToListAsync(ct);

        return Result<IReadOnlyList<ModelYearFuelYieldTariffDto>>.Success(items);
    }

    public async Task<Result<ModelYearFuelYieldTariffDto>> GetModelYearFuelYieldTariffByIdLegacyAsync(
        int companyId,
        int id,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<ModelYearFuelYieldTariffDto>.Failure("Empresa requerida.", "INVALID_COMPANY");

        var item = await _dbContext.ModelYearFuelYieldTariffs
            .AsNoTracking()
            .Where(t => t.CompanyId == companyId && t.Id == id && !t.IsDeleted)
            .Select(t => new ModelYearFuelYieldTariffDto(
                t.Id,
                t.CompanyId,
                t.ModelYear,
                t.InitialYieldKmPerLiter,
                t.FinalYieldKmPerLiter,
                t.TariffAmount,
                t.Status))
            .FirstOrDefaultAsync(ct);

        if (item == null)
            return Result<ModelYearFuelYieldTariffDto>.Failure("Tarifa de rendimiento por año modelo no encontrada.", "NOT_FOUND");

        return Result<ModelYearFuelYieldTariffDto>.Success(item);
    }

    public async Task<Result<ModelYearFuelYieldTariffDto>> SaveModelYearFuelYieldTariffLegacyAsync(
        int companyId,
        SaveModelYearFuelYieldTariffLegacyRequest request,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<ModelYearFuelYieldTariffDto>.Failure("Empresa requerida.", "INVALID_COMPANY");

        if (request.ModelYear < 1950 || request.ModelYear > 2100)
            return Result<ModelYearFuelYieldTariffDto>.Failure("Año modelo inválido.", "VALIDATION_ERROR");

        if (request.InitialYieldKmPerLiter < 0m)
            return Result<ModelYearFuelYieldTariffDto>.Failure("El rendimiento inicial no puede ser negativo.", "VALIDATION_ERROR");

        if (request.FinalYieldKmPerLiter.HasValue && request.FinalYieldKmPerLiter.Value < request.InitialYieldKmPerLiter)
            return Result<ModelYearFuelYieldTariffDto>.Failure("El rendimiento final debe ser mayor o igual al rendimiento inicial.", "VALIDATION_ERROR");

        if (request.TariffAmount < 0m)
            return Result<ModelYearFuelYieldTariffDto>.Failure("La tarifa no puede ser negativa.", "VALIDATION_ERROR");

        var newStart = request.InitialYieldKmPerLiter;
        var newEnd = request.FinalYieldKmPerLiter ?? decimal.MaxValue;

        var siblings = await _dbContext.ModelYearFuelYieldTariffs
            .AsNoTracking()
            .Where(t => t.CompanyId == companyId
                && t.ModelYear == request.ModelYear
                && !t.IsDeleted
                && t.Status != "ELIMINADO"
                && (!request.Id.HasValue || t.Id != request.Id.Value))
            .ToListAsync(ct);

        var hasOverlap = siblings.Any(s =>
        {
            var sStart = s.InitialYieldKmPerLiter;
            var sEnd = s.FinalYieldKmPerLiter ?? decimal.MaxValue;
            return (newStart == sStart && newEnd == sEnd) || (newStart < sEnd && sStart < newEnd);
        });

        if (hasOverlap)
            return Result<ModelYearFuelYieldTariffDto>.Failure("El rango de rendimiento se traslapa con otra tarifa activa para el mismo año modelo.", "CONFLICT");

        var actor = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        ModelYearFuelYieldTariff entity;

        if (request.Id is > 0)
        {
            var existing = await _dbContext.ModelYearFuelYieldTariffs
                .FirstOrDefaultAsync(t => t.Id == request.Id.Value && t.CompanyId == companyId && !t.IsDeleted, ct);

            if (existing == null)
                return Result<ModelYearFuelYieldTariffDto>.Failure("Tarifa de rendimiento por año modelo no encontrada.", "NOT_FOUND");

            existing.ModelYear = request.ModelYear;
            existing.InitialYieldKmPerLiter = Math.Round(request.InitialYieldKmPerLiter, 4, MidpointRounding.AwayFromZero);
            existing.FinalYieldKmPerLiter = request.FinalYieldKmPerLiter.HasValue
                ? Math.Round(request.FinalYieldKmPerLiter.Value, 4, MidpointRounding.AwayFromZero)
                : null;
            existing.TariffAmount = Math.Round(request.TariffAmount, 4, MidpointRounding.AwayFromZero);
            existing.Status = "ACTIVO";
            existing.UpdatedAtUtc = DateTime.UtcNow;
            existing.UpdatedBy = actor;
            entity = existing;
        }
        else
        {
            entity = new ModelYearFuelYieldTariff
            {
                CompanyId = companyId,
                ModelYear = request.ModelYear,
                InitialYieldKmPerLiter = Math.Round(request.InitialYieldKmPerLiter, 4, MidpointRounding.AwayFromZero),
                FinalYieldKmPerLiter = request.FinalYieldKmPerLiter.HasValue
                    ? Math.Round(request.FinalYieldKmPerLiter.Value, 4, MidpointRounding.AwayFromZero)
                    : null,
                TariffAmount = Math.Round(request.TariffAmount, 4, MidpointRounding.AwayFromZero),
                Status = "ACTIVO",
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = actor
            };
            await _dbContext.ModelYearFuelYieldTariffs.AddAsync(entity, ct);
        }

        await _dbContext.SaveChangesAsync(ct);

        return Result<ModelYearFuelYieldTariffDto>.Success(new ModelYearFuelYieldTariffDto(
            entity.Id,
            entity.CompanyId,
            entity.ModelYear,
            entity.InitialYieldKmPerLiter,
            entity.FinalYieldKmPerLiter,
            entity.TariffAmount,
            entity.Status));
    }

    public async Task<Result<string>> DeleteModelYearFuelYieldTariffLegacyAsync(
        int companyId,
        int id,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<string>.Failure("Empresa requerida.", "INVALID_COMPANY");

        var existing = await _dbContext.ModelYearFuelYieldTariffs
            .FirstOrDefaultAsync(t => t.Id == id && t.CompanyId == companyId && !t.IsDeleted, ct);

        if (existing == null)
            return Result<string>.Failure("Tarifa de rendimiento por año modelo no encontrada.", "NOT_FOUND");

        existing.IsDeleted = true;
        existing.Status = "ELIMINADO";
        existing.DeletedAtUtc = DateTime.UtcNow;
        existing.DeletedBy = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        await _dbContext.SaveChangesAsync(ct);

        return Result<string>.Success("Se ha eliminado el registro.");
    }
}
