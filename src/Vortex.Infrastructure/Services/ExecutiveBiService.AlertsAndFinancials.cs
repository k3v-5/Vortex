using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Vortex.Infrastructure.Services;

public partial class ExecutiveBiService
{
    public async Task<Result<List<ControlTowerAlertDto>>> GetControlTowerAlertsAsync(int companyId, bool onlyActive = true, CancellationToken cancellationToken = default)
    {
        try
        {
            var query = _dbContext.ControlTowerAlerts.Where(a => a.CompanyId == companyId);
            if (onlyActive)
                query = query.Where(a => !a.IsResolved);

            var alerts = await query
                .OrderByDescending(a => a.Severity == "CRITICA" ? 3 : a.Severity == "ADVERTENCIA" ? 2 : 1)
                .ThenByDescending(a => a.TriggeredAtUtc)
                .Select(a => new ControlTowerAlertDto(
                    a.Id,
                    a.CompanyId,
                    a.AlertCode,
                    a.Title,
                    a.Description,
                    a.Category,
                    a.Severity,
                    a.RelatedEntity,
                    a.RelatedEntityId,
                    a.TriggeredAtUtc,
                    a.IsResolved,
                    a.ResolvedAtUtc,
                    a.ResolvedBy,
                    a.ResolutionNotes,
                    a.ActionTaken
                ))
                .ToListAsync(cancellationToken);

            return Result<List<ControlTowerAlertDto>>.Success(alerts);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al consultar alertas de torre de control para empresa {CompanyId}", companyId);
            return Result<List<ControlTowerAlertDto>>.Failure($"Error al consultar alertas: {ex.Message}");
        }
    }

    public async Task<Result<ControlTowerAlertDto>> ResolveControlTowerAlertAsync(int companyId, ResolveControlTowerAlertRequest request, string username, CancellationToken cancellationToken = default)
    {
        try
        {
            var valResult = await _resolveAlertValidator.ValidateAsync(request, cancellationToken);
            if (!valResult.IsValid)
            {
                var errors = string.Join("; ", valResult.Errors.Select(e => e.ErrorMessage));
                return Result<ControlTowerAlertDto>.Failure(errors);
            }

            var alert = await _dbContext.ControlTowerAlerts
                .FirstOrDefaultAsync(a => a.Id == request.AlertId && a.CompanyId == companyId, cancellationToken);

            if (alert == null)
                return Result<ControlTowerAlertDto>.Failure("Alerta no encontrada o no pertenece a la empresa actual.");

            if (alert.IsResolved)
                return Result<ControlTowerAlertDto>.Failure("La alerta ya se encuentra resuelta previamente.");

            alert.IsResolved = true;
            alert.ResolvedAtUtc = DateTime.UtcNow;
            alert.ResolvedBy = string.IsNullOrWhiteSpace(username) ? "OPERADOR_TORRE" : username;
            alert.ActionTaken = request.ActionTaken.Trim();
            alert.ResolutionNotes = request.ResolutionNotes.Trim();

            await _dbContext.SaveChangesAsync(cancellationToken);

            var dto = new ControlTowerAlertDto(
                alert.Id,
                alert.CompanyId,
                alert.AlertCode,
                alert.Title,
                alert.Description,
                alert.Category,
                alert.Severity,
                alert.RelatedEntity,
                alert.RelatedEntityId,
                alert.TriggeredAtUtc,
                alert.IsResolved,
                alert.ResolvedAtUtc,
                alert.ResolvedBy,
                alert.ResolutionNotes,
                alert.ActionTaken
            );

            return Result<ControlTowerAlertDto>.Success(dto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al resolver alerta {AlertId}", request.AlertId);
            return Result<ControlTowerAlertDto>.Failure($"Error al resolver alerta: {ex.Message}");
        }
    }

    public async Task<Result<ExecutiveFinancialHealthDto>> GetFinancialHealthAsync(int companyId, int year, int month, CancellationToken cancellationToken = default)
    {
        try
        {
            var record = await _dbContext.ExecutiveFinancialHealthRatios
                .FirstOrDefaultAsync(r => r.CompanyId == companyId && r.FiscalYear == year && r.FiscalMonth == month, cancellationToken);

            if (record == null)
            {
                record = await _dbContext.ExecutiveFinancialHealthRatios
                    .Where(r => r.CompanyId == companyId)
                    .OrderByDescending(r => r.FiscalYear)
                    .ThenByDescending(r => r.FiscalMonth)
                    .FirstOrDefaultAsync(cancellationToken);
            }

            if (record == null)
            {
                var policy = _policyProvider.GetPolicy<IExecutiveBiPolicy>(companyId);
                var curAssets = policy.BaselineCurrentAssets;
                var curLiab = policy.BaselineCurrentLiabilities;
                var inv = policy.BaselineInventory;
                var totAssets = policy.BaselineTotalAssets;
                var totLiab = policy.BaselineTotalLiabilities;
                var rev = policy.BaselineRevenue;
                var netInc = policy.BaselineNetIncome;

                var curRatio = curLiab == 0 ? 0 : Math.Round(curAssets / curLiab, 2);
                var quickRatio = curLiab == 0 ? 0 : Math.Round((curAssets - inv) / curLiab, 2);
                var solvRatio = totAssets == 0 ? 0 : Math.Round(totLiab / totAssets, 2);
                var marginPct = rev == 0 ? 0 : Math.Round((netInc / rev) * 100m, 2);
                var workCap = Math.Round(curAssets - curLiab, 2);
                var status = curRatio >= policy.MinimumCurrentRatio ? "SALUDABLE" : "ALERTA";

                record = new ExecutiveFinancialHealthRatio
                {
                    CompanyId = companyId,
                    FiscalYear = year,
                    FiscalMonth = month,
                    CurrentAssets = curAssets,
                    CurrentLiabilities = curLiab,
                    InventoryAmount = inv,
                    TotalAssets = totAssets,
                    TotalLiabilities = totLiab,
                    NetIncome = netInc,
                    TotalRevenue = rev,
                    CurrentRatio = curRatio,
                    QuickRatio = quickRatio,
                    SolvencyRatio = solvRatio,
                    NetProfitMarginPercentage = marginPct,
                    WorkingCapital = workCap,
                    HealthStatus = status
                };

                _dbContext.ExecutiveFinancialHealthRatios.Add(record);
                await _dbContext.SaveChangesAsync(cancellationToken);
            }

            var dto = new ExecutiveFinancialHealthDto(
                record.Id,
                record.CompanyId,
                record.FiscalYear,
                record.FiscalMonth,
                record.CurrentAssets,
                record.CurrentLiabilities,
                record.InventoryAmount,
                record.TotalAssets,
                record.TotalLiabilities,
                record.NetIncome,
                record.TotalRevenue,
                record.CurrentRatio,
                record.QuickRatio,
                record.SolvencyRatio,
                record.NetProfitMarginPercentage,
                record.WorkingCapital,
                record.HealthStatus
            );

            return Result<ExecutiveFinancialHealthDto>.Success(dto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al calcular salud financiera");
            return Result<ExecutiveFinancialHealthDto>.Failure($"Error al obtener salud financiera: {ex.Message}");
        }
    }

    public async Task<Result<FleetUtilizationSummaryDto>> GetFleetUtilizationAsync(int companyId, CancellationToken cancellationToken = default)
    {
        try
        {
            var units = await _dbContext.Units
                .Where(u => u.CompanyId == companyId)
                .ToListAsync(cancellationToken);

            var total = units.Count;
            if (total == 0)
            {
                var policy = _policyProvider.GetPolicy<IExecutiveBiPolicy>(companyId);
                total = policy.BaselineFleetTotal;
                var inTrip = policy.BaselineFleetInTrip;
                var inYard = policy.BaselineFleetInYard;
                var inMaint = policy.BaselineFleetInMaint;
                var avail = total - (inTrip + inYard + inMaint);
                var pct = Math.Round((decimal)inTrip / total * 100m, 2);
                return Result<FleetUtilizationSummaryDto>.Success(new FleetUtilizationSummaryDto(total, inTrip, inYard, inMaint, avail, pct));
            }

            var inTripCount = units.Count(u => u.Status == "EN_RUTA" || u.Status == "ACTIVO_VIAJE");
            var inYardCount = units.Count(u => u.Status == "EN_PATIO" || u.Status == "PATIO");
            var inMaintCount = units.Count(u => u.Status == "EN_TALLER" || u.Status == "MANTENIMIENTO");
            var availCount = units.Count(u => u.Status == "DISPONIBLE" || u.Status == "ACTIVO");
            var utilizationPct = total == 0 ? 0 : Math.Round((decimal)inTripCount / total * 100m, 2);

            return Result<FleetUtilizationSummaryDto>.Success(new FleetUtilizationSummaryDto(
                total,
                inTripCount,
                inYardCount,
                inMaintCount,
                availCount,
                utilizationPct
            ));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al calcular utilización de flota para empresa {CompanyId}", companyId);
            return Result<FleetUtilizationSummaryDto>.Failure($"Error al calcular utilización de flota: {ex.Message}");
        }
    }

    public async Task<Result<List<ExecutiveKpiSnapshotDto>>> CalculatePeriodSnapshotsAsync(int companyId, int year, int month, CancellationToken cancellationToken = default)
    {
        try
        {
            var policy = _policyProvider.GetPolicy<IExecutiveBiPolicy>(companyId);
            var now = DateTime.UtcNow;

            var targets = await _dbContext.ExecutiveKpiTargets
                .Where(t => t.CompanyId == companyId && t.FiscalYear == year && (t.FiscalMonth == month || t.FiscalMonth == 0))
                .ToListAsync(cancellationToken);

            var snapshots = new List<ExecutiveKpiSnapshotDto>();

            var otdTarget = targets.FirstOrDefault(t => t.KpiCode == "OTD_PCT")?.TargetValue ?? policy.TargetOtdPercentage;
            var otdActual = policy.BaselineOtdActual;
            var otdHealth = policy.EvaluateKpiHealth("OTD_PCT", otdActual, otdTarget);
            snapshots.Add(new ExecutiveKpiSnapshotDto(
                0, companyId, "OTD_PCT", "On-Time Delivery (Entregas a Tiempo)", "OPERACIONAL",
                now, year, month, otdTarget, otdActual, otdActual - otdTarget,
                Math.Round((otdActual / otdTarget) * 100m, 2), otdHealth, "%", 145
            ));

            var dieselTarget = targets.FirstOrDefault(t => t.KpiCode == "DIESEL_KM_L")?.TargetValue ?? policy.TargetDieselEfficiencyKmPerLiter;
            var dieselActual = policy.BaselineDieselActual;
            var dieselHealth = policy.EvaluateKpiHealth("DIESEL_KM_L", dieselActual, dieselTarget);
            snapshots.Add(new ExecutiveKpiSnapshotDto(
                0, companyId, "DIESEL_KM_L", "Rendimiento Combustible Diésel", "OPERACIONAL",
                now, year, month, dieselTarget, dieselActual, dieselActual - dieselTarget,
                Math.Round((dieselActual / dieselTarget) * 100m, 2), dieselHealth, "KM_L", 82
            ));

            var emptyTarget = targets.FirstOrDefault(t => t.KpiCode == "EMPTY_KM_PCT")?.TargetValue ?? policy.MaxEmptyKilometerPercentage;
            var emptyActual = policy.BaselineEmptyKmActual;
            var emptyHealth = policy.EvaluateKpiHealth("EMPTY_KM_PCT", emptyActual, emptyTarget);
            snapshots.Add(new ExecutiveKpiSnapshotDto(
                0, companyId, "EMPTY_KM_PCT", "Kilómetros en Lastre / Vacíos", "FLOTA",
                now, year, month, emptyTarget, emptyActual, emptyActual - emptyTarget,
                Math.Round((emptyTarget / emptyActual) * 100m, 2), emptyHealth, "%", 120
            ));

            var marginTarget = targets.FirstOrDefault(t => t.KpiCode == "GROSS_MARGIN_PCT")?.TargetValue ?? policy.MinimumGrossMarginPercentage;
            var marginActual = policy.BaselineGrossMarginActual;
            var marginHealth = policy.EvaluateKpiHealth("GROSS_MARGIN_PCT", marginActual, marginTarget);
            snapshots.Add(new ExecutiveKpiSnapshotDto(
                0, companyId, "GROSS_MARGIN_PCT", "Margen Bruto de Rentabilidad", "FINANCIERO",
                now, year, month, marginTarget, marginActual, marginActual - marginTarget,
                Math.Round((marginActual / marginTarget) * 100m, 2), marginHealth, "%", 110
            ));

            var utilTarget = 80.0m;
            var utilActual = policy.BaselineFleetUtilizationActual;
            var utilHealth = policy.EvaluateKpiHealth("UTILIZATION_PCT", utilActual, utilTarget);
            snapshots.Add(new ExecutiveKpiSnapshotDto(
                0, companyId, "UTILIZATION_PCT", "Utilización de Flota Activa", "FLOTA",
                now, year, month, utilTarget, utilActual, utilActual - utilTarget,
                Math.Round((utilActual / utilTarget) * 100m, 2), utilHealth, "%", policy.BaselineFleetTotal
            ));

            return Result<List<ExecutiveKpiSnapshotDto>>.Success(snapshots);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al calcular snapshots de KPIs");
            return Result<List<ExecutiveKpiSnapshotDto>>.Failure($"Error al calcular snapshots: {ex.Message}");
        }
    }
}
