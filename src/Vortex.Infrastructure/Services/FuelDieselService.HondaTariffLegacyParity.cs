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

public partial class FuelDieselService
{
    public async Task<Result<IReadOnlyList<HondaFuelTariffCostingDto>>> ListHondaFuelTariffCostingsLegacyAsync(
        int companyId,
        CancellationToken cancellationToken = default)
    {
        if (companyId <= 0)
            return Result<IReadOnlyList<HondaFuelTariffCostingDto>>.Failure("Empresa requerida.", "INVALID_COMPANY");

        var items = await _context.HondaFuelTariffCostings
            .AsNoTracking()
            .Where(t => t.CompanyId == companyId && !t.IsDeleted && t.Status != "ELIMINADO")
            .OrderByDescending(t => t.AuthorizedDateUtc)
            .ThenByDescending(t => t.Id)
            .Select(t => new HondaFuelTariffCostingDto(
                t.Id,
                t.CompanyId,
                t.AuthorizedDateUtc,
                t.NationalAverageDiesel,
                t.YieldKmPerLiter,
                t.DieselFactor,
                t.Status,
                t.CreatedAtUtc,
                t.CreatedBy))
            .ToListAsync(cancellationToken);

        return Result<IReadOnlyList<HondaFuelTariffCostingDto>>.Success(items);
    }

    public async Task<Result<HondaFuelTariffCostingDto>> GetHondaFuelTariffCostingByIdLegacyAsync(
        int companyId,
        int id,
        CancellationToken cancellationToken = default)
    {
        if (companyId <= 0)
            return Result<HondaFuelTariffCostingDto>.Failure("Empresa requerida.", "INVALID_COMPANY");

        var item = await _context.HondaFuelTariffCostings
            .AsNoTracking()
            .Where(t => t.CompanyId == companyId && t.Id == id && !t.IsDeleted)
            .Select(t => new HondaFuelTariffCostingDto(
                t.Id,
                t.CompanyId,
                t.AuthorizedDateUtc,
                t.NationalAverageDiesel,
                t.YieldKmPerLiter,
                t.DieselFactor,
                t.Status,
                t.CreatedAtUtc,
                t.CreatedBy))
            .FirstOrDefaultAsync(cancellationToken);

        if (item == null)
            return Result<HondaFuelTariffCostingDto>.Failure("Tarifa de combustible Honda no encontrada.", "NOT_FOUND");

        return Result<HondaFuelTariffCostingDto>.Success(item);
    }

    public async Task<Result<HondaFuelTariffCostingDto>> SaveHondaFuelTariffCostingLegacyAsync(
        int companyId,
        SaveHondaFuelTariffCostingLegacyRequest request,
        string user,
        CancellationToken cancellationToken = default)
    {
        if (companyId <= 0)
            return Result<HondaFuelTariffCostingDto>.Failure("Empresa requerida.", "INVALID_COMPANY");

        if (request.AuthorizedDateUtc == default)
            return Result<HondaFuelTariffCostingDto>.Failure("Fecha de autorización requerida.", "VALIDATION_ERROR");

        if (request.NationalAverageDiesel <= 0m)
            return Result<HondaFuelTariffCostingDto>.Failure("El promedio nacional de diésel debe ser mayor a cero.", "VALIDATION_ERROR");

        if (request.YieldKmPerLiter <= 0m)
            return Result<HondaFuelTariffCostingDto>.Failure("El rendimiento debe ser mayor a cero.", "VALIDATION_ERROR");

        if (request.DieselFactor < 0m)
            return Result<HondaFuelTariffCostingDto>.Failure("El factor diésel no puede ser negativo.", "VALIDATION_ERROR");

        var authorizedDate = DateTime.SpecifyKind(request.AuthorizedDateUtc.Date, DateTimeKind.Utc);
        var nextDay = authorizedDate.AddDays(1);

        var duplicate = await _context.HondaFuelTariffCostings
            .AsNoTracking()
            .AnyAsync(t => t.CompanyId == companyId
                && !t.IsDeleted
                && t.Status != "ELIMINADO"
                && (!request.Id.HasValue || t.Id != request.Id.Value)
                && t.AuthorizedDateUtc >= authorizedDate
                && t.AuthorizedDateUtc < nextDay, cancellationToken);

        if (duplicate)
            return Result<HondaFuelTariffCostingDto>.Failure("Ya existe una tarifa autorizada para esa fecha.", "CONFLICT");

        var actor = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        var avgDiesel = Math.Round(request.NationalAverageDiesel, 4, MidpointRounding.AwayFromZero);
        var yieldVal = Math.Round(request.YieldKmPerLiter, 4, MidpointRounding.AwayFromZero);
        var factor = Math.Round(request.DieselFactor, 4, MidpointRounding.AwayFromZero);

        HondaFuelTariffCosting entity;
        if (request.Id is > 0)
        {
            var existing = await _context.HondaFuelTariffCostings
                .FirstOrDefaultAsync(t => t.Id == request.Id.Value && t.CompanyId == companyId && !t.IsDeleted, cancellationToken);

            if (existing == null)
                return Result<HondaFuelTariffCostingDto>.Failure("Tarifa de combustible Honda no encontrada.", "NOT_FOUND");

            existing.AuthorizedDateUtc = authorizedDate;
            existing.NationalAverageDiesel = avgDiesel;
            existing.YieldKmPerLiter = yieldVal;
            existing.DieselFactor = factor;
            existing.Status = "ACTIVO";
            existing.UpdatedAtUtc = DateTime.UtcNow;
            existing.UpdatedBy = actor;
            entity = existing;
        }
        else
        {
            entity = new HondaFuelTariffCosting
            {
                CompanyId = companyId,
                AuthorizedDateUtc = authorizedDate,
                NationalAverageDiesel = avgDiesel,
                YieldKmPerLiter = yieldVal,
                DieselFactor = factor,
                Status = "ACTIVO",
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = actor
            };
            await _context.HondaFuelTariffCostings.AddAsync(entity, cancellationToken);
        }

        await _context.SaveChangesAsync(cancellationToken);

        return Result<HondaFuelTariffCostingDto>.Success(new HondaFuelTariffCostingDto(
            entity.Id,
            entity.CompanyId,
            entity.AuthorizedDateUtc,
            entity.NationalAverageDiesel,
            entity.YieldKmPerLiter,
            entity.DieselFactor,
            entity.Status,
            entity.CreatedAtUtc,
            entity.CreatedBy));
    }

    public async Task<Result<string>> DeleteHondaFuelTariffCostingLegacyAsync(
        int companyId,
        int id,
        string user,
        CancellationToken cancellationToken = default)
    {
        if (companyId <= 0)
            return Result<string>.Failure("Empresa requerida.", "INVALID_COMPANY");

        var existing = await _context.HondaFuelTariffCostings
            .FirstOrDefaultAsync(t => t.Id == id && t.CompanyId == companyId && !t.IsDeleted, cancellationToken);

        if (existing == null)
            return Result<string>.Failure("Tarifa de combustible Honda no encontrada.", "NOT_FOUND");

        existing.IsDeleted = true;
        existing.Status = "ELIMINADO";
        existing.DeletedAtUtc = DateTime.UtcNow;
        existing.DeletedBy = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        await _context.SaveChangesAsync(cancellationToken);

        return Result<string>.Success("Se eliminó el registro.");
    }
}
