using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Vortex.Application.Features.FleetMaster.DTOs;
using Vortex.Application.Tenancy;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;

namespace Vortex.Infrastructure.Services.FleetMaster;

public sealed class FleetOdometersService
{
    private readonly VortexDbContext _context;
    private readonly ITenantPolicyProvider _policyProvider;
    private readonly ITenantContext _tenantContext;
    private readonly ILogger _logger;

    public FleetOdometersService(
        VortexDbContext context, ITenantPolicyProvider policyProvider, ITenantContext tenantContext, ILogger logger)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
        _policyProvider = policyProvider ?? throw new ArgumentNullException(nameof(policyProvider));
        _tenantContext = tenantContext ?? throw new ArgumentNullException(nameof(tenantContext));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public async Task<Result<VehicleOdometerInfoDto>> GetUnitOdometerInfoAsync(int unitId, CancellationToken cancellationToken = default)
    {
        try
        {
            var tenantCompanyId = _tenantContext.CurrentCompanyId;
            var unit = await _context.Units.Include(u => u.Telemetry).AsNoTracking()
                .FirstOrDefaultAsync(u => u.Id == unitId && (tenantCompanyId <= 0 || u.CompanyId == tenantCompanyId), cancellationToken);
            if (unit == null) return Result<VehicleOdometerInfoDto>.Failure($"No se encontró la unidad con ID {unitId}.");

            var currentMttoOdo = unit.Telemetry?.MaintenanceOdometerKm ?? unit.Telemetry?.CurrentOdometerKm ?? 0m;
            var currentOdo = unit.Telemetry?.CurrentOdometerKm ?? 0m;
            return Result<VehicleOdometerInfoDto>.Success(new VehicleOdometerInfoDto(
                unit.Id, unit.EconomicNumber, unit.UnitType, currentMttoOdo, currentOdo,
                unit.Telemetry?.LastPingAtUtc ?? unit.UpdatedAtUtc, 0m));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al consultar información de odómetro para la unidad {UnitId}", unitId);
            return Result<VehicleOdometerInfoDto>.Failure("Error al consultar la información de odómetro.");
        }
    }

    public async Task<Result<VehicleOdometerUpdateResultDto>> UpdateUnitOdometerAsync(
        UpdateVehicleOdometerRequest request, CancellationToken cancellationToken = default)
    {
        if (request == null) return Result<VehicleOdometerUpdateResultDto>.Failure("La solicitud de actualización de odómetro no puede ser nula.");
        if (request.NewOdometerKm < 0) return Result<VehicleOdometerUpdateResultDto>.Failure("El kilometraje actual no puede ser un valor negativo.");

        try
        {
            var tenantCompanyId = _tenantContext.CurrentCompanyId;
            var unit = await _context.Units.Include(u => u.Telemetry)
                .FirstOrDefaultAsync(u => u.Id == request.UnitId && (tenantCompanyId <= 0 || u.CompanyId == tenantCompanyId), cancellationToken);
            if (unit == null) return Result<VehicleOdometerUpdateResultDto>.Failure($"No se encontró la unidad operativa con ID {request.UnitId}.");

            var previousOdometer = unit.Telemetry?.MaintenanceOdometerKm ?? unit.Telemetry?.CurrentOdometerKm ?? 0m;
            if (request.NewOdometerKm < previousOdometer)
                return Result<VehicleOdometerUpdateResultDto>.Failure(
                    $"El kilometraje nuevo ({request.NewOdometerKm:N0} km) no puede ser menor al kilometraje anterior registrado ({previousOdometer:N0} km).");

            var difference = request.NewOdometerKm - previousOdometer;
            var captureDate = request.CaptureDateUtc ?? DateTime.UtcNow;
            if (unit.Telemetry == null)
            {
                unit.Telemetry = new UnitTelemetry
                {
                    UnitId = unit.Id,
                    MaintenanceOdometerKm = request.NewOdometerKm,
                    CurrentOdometerKm = request.NewOdometerKm,
                    LastPingAtUtc = captureDate
                };
            }
            else
            {
                unit.Telemetry.MaintenanceOdometerKm = request.NewOdometerKm;
                unit.Telemetry.CurrentOdometerKm = request.NewOdometerKm;
                unit.Telemetry.LastPingAtUtc = captureDate;
            }

            unit.UpdatedAtUtc = DateTime.UtcNow;
            unit.UpdatedBy = _tenantContext.CurrentUser;

            bool preventiveUpdated = false;
            if (request.ApplyToPreventiveMaintenance)
            {
                var forecast = await _context.PreventiveServiceForecasts
                    .FirstOrDefaultAsync(f => f.VehicleId == unit.Id && (f.CompanyId == unit.CompanyId || unit.CompanyId <= 0), cancellationToken);
                if (forecast != null)
                {
                    forecast.CurrentOdometerKms = (int)request.NewOdometerKm;
                    forecast.CurrentOdometerDateUtc = captureDate;
                    forecast.RemainingKilometers = forecast.NextServiceTargetKms - (int)request.NewOdometerKm;
                    forecast.UpdatedAtUtc = DateTime.UtcNow;
                    forecast.UpdatedBy = _tenantContext.CurrentUser;

                    var daysElapsed = (int)(DateTime.UtcNow - forecast.LastServiceDateUtc).TotalDays;
                    var plan = await _context.PreventiveMaintenancePlans.FirstOrDefaultAsync(p => p.Id == forecast.PlanId, cancellationToken);
                    forecast.RemainingDays = (plan?.IntervalDays ?? 90) - daysElapsed;

                    var policy = _policyProvider.GetPolicy<IFleetPreventiveMaintenancePolicy>(unit.CompanyId);
                    forecast.AlertStatus = policy.CalculateForecastAlert(forecast.RemainingKilometers, forecast.RemainingDays);
                    forecast.UrgencyLevel = forecast.AlertStatus switch
                    {
                        "URGENTE" or "VENCIDO" => "CRITICO",
                        "PROXIMO" => "ATENCION",
                        _ => "NORMAL"
                    };
                    preventiveUpdated = true;
                }
            }

            await _context.SaveChangesAsync(cancellationToken);
            return Result<VehicleOdometerUpdateResultDto>.Success(new VehicleOdometerUpdateResultDto(
                unit.Id, unit.EconomicNumber, previousOdometer, request.NewOdometerKm, difference,
                captureDate, preventiveUpdated, "¡Información de kilometraje actualizada correctamente!"));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al actualizar odómetro para la unidad {UnitId}", request.UnitId);
            return Result<VehicleOdometerUpdateResultDto>.Failure("Error al persistir la actualización de odómetro.");
        }
    }
}
