using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class TripProfitabilityService
{
    public async Task<Result<TripCostParametersLegacyDto>> GetTripCostParametersLegacyAsync(
        int companyId,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
        {
            return Result<TripCostParametersLegacyDto>.Failure("Empresa requerida.");
        }

        var entity = await _dbContext.TripCostParameters
            .AsNoTracking()
            .Where(p => p.CompanyId == companyId && p.Status == "ACTIVO" && !p.IsDeleted)
            .OrderByDescending(p => p.Id)
            .FirstOrDefaultAsync(ct);

        if (entity == null)
        {
            return Result<TripCostParametersLegacyDto>.Success(new TripCostParametersLegacyDto(
                0,
                companyId,
                0m,
                0m,
                0m,
                0m,
                "ACTIVO",
                DateTime.UtcNow,
                null));
        }

        return Result<TripCostParametersLegacyDto>.Success(MapToCostParamsLegacyDto(entity));
    }

    public async Task<Result<(string Message, TripCostParametersLegacyDto Data)>> SaveTripCostParametersLegacyAsync(
        int companyId,
        SaveTripCostParametersLegacyRequest request,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
        {
            return Result<(string, TripCostParametersLegacyDto)>.Failure("Empresa requerida.");
        }

        if (request.GastosAdminPorcentaje > 100m)
        {
            return Result<(string, TripCostParametersLegacyDto)>.Failure("El porcentaje de gastos no puede ser mayor al 100%");
        }

        if (request.GastosAdminPorcentaje < 0m)
        {
            return Result<(string, TripCostParametersLegacyDto)>.Failure("El porcentaje de gastos no puede ser menor al 0%");
        }

        if (request.CostoSeguroPorKm < 0m || request.CostoDieselBase < 0m || request.CostoMantenimientoPorKm < 0m)
        {
            return Result<(string, TripCostParametersLegacyDto)>.Failure("Los costos operativos de viaje no pueden ser negativos.");
        }

        var actor = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        var entity = await _dbContext.TripCostParameters
            .Where(p => p.CompanyId == companyId && p.Status == "ACTIVO" && !p.IsDeleted)
            .OrderByDescending(p => p.Id)
            .FirstOrDefaultAsync(ct);

        if (entity == null)
        {
            entity = new TripCostParameters
            {
                CompanyId = companyId,
                Status = "ACTIVO",
                CreatedBy = actor,
                CreatedAtUtc = DateTime.UtcNow
            };
            _dbContext.TripCostParameters.Add(entity);
        }
        else
        {
            entity.UpdatedBy = actor;
            entity.UpdatedAtUtc = DateTime.UtcNow;
        }

        entity.AdministrativeExpensesPercentage = request.GastosAdminPorcentaje;
        entity.CostInsurancePerKm = request.CostoSeguroPorKm;
        entity.CostDieselBase = request.CostoDieselBase;
        entity.CostMaintenancePerKm = request.CostoMantenimientoPorKm;
        entity.SystemComments = request.SystemComments?.Trim() ?? entity.SystemComments;

        await _dbContext.SaveChangesAsync(ct);

        return Result<(string, TripCostParametersLegacyDto)>.Success(
            ("Valores actualizados correctamente", MapToCostParamsLegacyDto(entity)));
    }

    private static TripCostParametersLegacyDto MapToCostParamsLegacyDto(TripCostParameters e) => new(
        e.Id,
        e.CompanyId,
        e.AdministrativeExpensesPercentage,
        e.CostInsurancePerKm,
        e.CostDieselBase,
        e.CostMaintenancePerKm,
        e.Status,
        e.CreatedAtUtc,
        e.UpdatedAtUtc);
}
