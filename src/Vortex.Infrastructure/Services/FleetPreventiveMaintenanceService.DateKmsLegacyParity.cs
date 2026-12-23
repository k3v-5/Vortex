using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class FleetPreventiveMaintenanceService
{
    public async Task<Result<PreventiveMonitoringDateKmLegacyDto>> GetPreventiveMonitoringDateKmsLegacyAsync(
        int companyId,
        int id,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<PreventiveMonitoringDateKmLegacyDto>.Failure("Empresa requerida.", "INVALID_COMPANY");

        if (id <= 0)
            return Result<PreventiveMonitoringDateKmLegacyDto>.Failure("Identificador de monitoreo preventivo inválido.", "INVALID_ID");

        var entity = await _dbContext.PreventiveMonitoringDateKmRecords
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id && x.CompanyId == companyId && !x.IsDeleted, ct);

        if (entity == null)
            return Result<PreventiveMonitoringDateKmLegacyDto>.Failure("Registro de monitoreo preventivo no encontrado.", "NOT_FOUND");

        return Result<PreventiveMonitoringDateKmLegacyDto>.Success(MapMonitoringDto(entity));
    }

    public async Task<Result<PreventiveMonitoringDateKmLegacyDto>> SavePreventiveMonitoringDateKmsLegacyAsync(
        int companyId,
        SavePreventiveMonitoringDateKmLegacyRequest request,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0 || request == null)
            return Result<PreventiveMonitoringDateKmLegacyDto>.Failure("Empresa requerida.", "INVALID_COMPANY");

        if (request.LastMaintenanceKms < 0)
            return Result<PreventiveMonitoringDateKmLegacyDto>.Failure("El kilometraje del último mantenimiento debe ser mayor o igual a cero.");

        if (request.LastMaintenanceDateUtc == default)
            return Result<PreventiveMonitoringDateKmLegacyDto>.Failure("La fecha del último mantenimiento es obligatoria.");

        var actor = string.IsNullOrWhiteSpace(user) ? (string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim()) : user.Trim();
        var now = DateTime.UtcNow;

        PreventiveMonitoringDateKmRecord? entity;
        if (request.Id > 0)
        {
            entity = await _dbContext.PreventiveMonitoringDateKmRecords
                .FirstOrDefaultAsync(x => x.Id == request.Id && x.CompanyId == companyId && !x.IsDeleted, ct);

            if (entity == null)
                return Result<PreventiveMonitoringDateKmLegacyDto>.Failure("Registro de monitoreo preventivo no encontrado.", "NOT_FOUND");

            entity.LastMaintenanceKms = request.LastMaintenanceKms;
            entity.LastMaintenanceDateUtc = request.LastMaintenanceDateUtc;
            if (request.VehicleId.HasValue)
                entity.VehicleId = request.VehicleId;
            if (request.PlanId.HasValue)
                entity.PlanId = request.PlanId;
            if (!string.IsNullOrWhiteSpace(request.EconomicNumber))
                entity.EconomicNumber = request.EconomicNumber.Trim();
            entity.UpdatedAtUtc = now;
            entity.UpdatedBy = actor;
        }
        else
        {
            entity = new PreventiveMonitoringDateKmRecord
            {
                CompanyId = companyId,
                VehicleId = request.VehicleId,
                PlanId = request.PlanId,
                EconomicNumber = string.IsNullOrWhiteSpace(request.EconomicNumber) ? "N/A" : request.EconomicNumber.Trim(),
                LastMaintenanceKms = request.LastMaintenanceKms,
                LastMaintenanceDateUtc = request.LastMaintenanceDateUtc,
                CreatedAtUtc = now,
                CreatedBy = actor
            };
            _dbContext.PreventiveMonitoringDateKmRecords.Add(entity);
        }

        if (entity.VehicleId.HasValue && entity.PlanId.HasValue)
        {
            var forecast = await _dbContext.PreventiveServiceForecasts
                .FirstOrDefaultAsync(f =>
                    f.CompanyId == companyId &&
                    f.VehicleId == entity.VehicleId.Value &&
                    f.PlanId == entity.PlanId.Value &&
                    !f.IsDeleted, ct);

            if (forecast != null)
            {
                forecast.LastServiceOdometerKms = request.LastMaintenanceKms;
                forecast.LastServiceDateUtc = request.LastMaintenanceDateUtc;
                forecast.UpdatedAtUtc = now;
                forecast.UpdatedBy = actor;
            }
        }

        await _dbContext.SaveChangesAsync(ct);
        return Result<PreventiveMonitoringDateKmLegacyDto>.Success(MapMonitoringDto(entity));
    }

    private static PreventiveMonitoringDateKmLegacyDto MapMonitoringDto(PreventiveMonitoringDateKmRecord e) =>
        new(e.Id, e.CompanyId, e.VehicleId, e.PlanId, e.EconomicNumber, e.LastMaintenanceKms, e.LastMaintenanceDateUtc);
}
