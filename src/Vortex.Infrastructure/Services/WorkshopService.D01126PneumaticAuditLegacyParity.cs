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

public partial class WorkshopService
{
    public async Task<Result<PagedResult<PneumaticSystemAuditDto>>> ListPneumaticSystemAuditsLegacyAsync(
        int companyId,
        PneumaticSystemAuditFilterDto filter,
        CancellationToken ct = default)
    {
        try
        {
            var targetCompanyId = ResolveCompanyId(companyId);
            var query = _dbContext.PneumaticSystemAuditRecords
                .AsNoTracking()
                .Where(r => r.CompanyId == targetCompanyId && !r.IsDeleted);

            if (filter.UnitId.HasValue && filter.UnitId.Value > 0)
            {
                query = query.Where(r => r.UnitId == filter.UnitId.Value);
            }

            if (filter.AuditorTechnicianId.HasValue && filter.AuditorTechnicianId.Value > 0)
            {
                query = query.Where(r => r.AuditorTechnicianId == filter.AuditorTechnicianId.Value);
            }

            if (filter.PassedAudit.HasValue)
            {
                query = query.Where(r => r.PassedAudit == filter.PassedAudit.Value);
            }

            if (!string.IsNullOrWhiteSpace(filter.SemaphoreStatus))
            {
                query = query.Where(r => r.SemaphoreStatus == filter.SemaphoreStatus.Trim());
            }

            if (filter.StartDate.HasValue)
            {
                query = query.Where(r => r.AuditDate >= filter.StartDate.Value);
            }

            if (filter.EndDate.HasValue)
            {
                query = query.Where(r => r.AuditDate <= filter.EndDate.Value);
            }

            var totalCount = await query.CountAsync(ct);
            var page = filter.Page > 0 ? filter.Page : 1;
            var pageSize = filter.PageSize > 0 ? filter.PageSize : 25;

            var items = await query
                .OrderByDescending(r => r.AuditDate)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(r => new PneumaticSystemAuditDto(
                    r.Id,
                    r.CompanyId,
                    r.UnitId,
                    r.TrailerId,
                    r.AuditDate,
                    r.AuditorTechnicianId,
                    r.SystemPressurePsi,
                    r.GovernorCutOutPressurePsi,
                    r.GovernorCutInPressurePsi,
                    r.PressureLeakRatePsiPerMin,
                    r.AirCompressorStatus,
                    r.DesiccantDryerStatus,
                    r.TireInflationSystemStatus,
                    r.DefectsFoundCount,
                    r.PassedAudit,
                    r.SemaphoreStatus,
                    r.CorrectiveWorkOrderId,
                    r.Observations
                ))
                .ToListAsync(ct);

            return Result<PagedResult<PneumaticSystemAuditDto>>.Success(
                new PagedResult<PneumaticSystemAuditDto>(items, totalCount, page, pageSize));
        }
        catch (Exception)
        {
            return Result<PagedResult<PneumaticSystemAuditDto>>.Failure("Error al listar auditorías de sistemas neumáticos.");
        }
    }

    public async Task<Result<PneumaticSystemAuditDto>> CreatePneumaticSystemAuditLegacyAsync(
        int companyId,
        CreatePneumaticSystemAuditRequest request,
        string username,
        CancellationToken ct = default)
    {
        try
        {
            var targetCompanyId = ResolveCompanyId(companyId);

            string semaphoreStatus = "VERDE";
            bool passedAudit = true;

            if (request.PressureLeakRatePsiPerMin > 3.0m ||
                string.Equals(request.AirCompressorStatus, "FALLA", StringComparison.OrdinalIgnoreCase) ||
                request.DefectsFoundCount >= 3)
            {
                semaphoreStatus = "ROJO";
                passedAudit = false;
            }
            else if (request.PressureLeakRatePsiPerMin > 1.5m ||
                     string.Equals(request.AirCompressorStatus, "DEFICIENTE", StringComparison.OrdinalIgnoreCase) ||
                     request.DefectsFoundCount > 0)
            {
                semaphoreStatus = "AMARILLO";
                passedAudit = true;
            }

            var record = new PneumaticSystemAuditRecord
            {
                CompanyId = targetCompanyId,
                UnitId = request.UnitId,
                TrailerId = request.TrailerId,
                AuditDate = request.AuditDate,
                AuditorTechnicianId = request.AuditorTechnicianId,
                SystemPressurePsi = request.SystemPressurePsi,
                GovernorCutOutPressurePsi = request.GovernorCutOutPressurePsi,
                GovernorCutInPressurePsi = request.GovernorCutInPressurePsi,
                PressureLeakRatePsiPerMin = request.PressureLeakRatePsiPerMin,
                AirCompressorStatus = request.AirCompressorStatus.Trim().ToUpperInvariant(),
                DesiccantDryerStatus = request.DesiccantDryerStatus.Trim().ToUpperInvariant(),
                TireInflationSystemStatus = request.TireInflationSystemStatus.Trim().ToUpperInvariant(),
                DefectsFoundCount = request.DefectsFoundCount,
                PassedAudit = passedAudit,
                SemaphoreStatus = semaphoreStatus,
                Observations = request.Observations?.Trim() ?? string.Empty,
                CreatedBy = username,
                CreatedAtUtc = DateTime.UtcNow
            };

            _dbContext.PneumaticSystemAuditRecords.Add(record);
            await _dbContext.SaveChangesAsync(ct);

            var dto = new PneumaticSystemAuditDto(
                record.Id,
                record.CompanyId,
                record.UnitId,
                record.TrailerId,
                record.AuditDate,
                record.AuditorTechnicianId,
                record.SystemPressurePsi,
                record.GovernorCutOutPressurePsi,
                record.GovernorCutInPressurePsi,
                record.PressureLeakRatePsiPerMin,
                record.AirCompressorStatus,
                record.DesiccantDryerStatus,
                record.TireInflationSystemStatus,
                record.DefectsFoundCount,
                record.PassedAudit,
                record.SemaphoreStatus,
                record.CorrectiveWorkOrderId,
                record.Observations
            );

            return Result<PneumaticSystemAuditDto>.Success(dto);
        }
        catch (Exception)
        {
            return Result<PneumaticSystemAuditDto>.Failure("Error al registrar auditoría de sistema neumático.");
        }
    }

    public async Task<Result<PneumaticSystemSummaryMetricsDto>> GetPneumaticSystemSummaryMetricsLegacyAsync(
        int companyId,
        CancellationToken ct = default)
    {
        try
        {
            var targetCompanyId = ResolveCompanyId(companyId);
            var query = _dbContext.PneumaticSystemAuditRecords
                .AsNoTracking()
                .Where(r => r.CompanyId == targetCompanyId && !r.IsDeleted);

            var totalAudits = await query.CountAsync(ct);
            var totalPassed = await query.CountAsync(r => r.PassedAudit, ct);
            var totalFailed = totalAudits - totalPassed;

            var greenCount = await query.CountAsync(r => r.SemaphoreStatus == "VERDE", ct);
            var yellowCount = await query.CountAsync(r => r.SemaphoreStatus == "AMARILLO", ct);
            var redCount = await query.CountAsync(r => r.SemaphoreStatus == "ROJO", ct);

            decimal avgLeakRate = 0m;
            if (totalAudits > 0)
            {
                avgLeakRate = await query.AverageAsync(r => r.PressureLeakRatePsiPerMin, ct);
            }

            var metrics = new PneumaticSystemSummaryMetricsDto(
                totalAudits,
                totalPassed,
                totalFailed,
                greenCount,
                yellowCount,
                redCount,
                Math.Round(avgLeakRate, 2)
            );

            return Result<PneumaticSystemSummaryMetricsDto>.Success(metrics);
        }
        catch (Exception)
        {
            return Result<PneumaticSystemSummaryMetricsDto>.Failure("Error al calcular métricas de auditoría neumática.");
        }
    }
}
