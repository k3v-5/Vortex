using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Vortex.Common.Results;
using Vortex.Application.Dtos;
using Vortex.Application.Services;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class EcmTelematicsAndGpsService
{
    public async Task<Result<EcmCriticalEngineEventDto>> LogCriticalEngineEventAsync(LogCriticalEngineEventRequest request, CancellationToken ct = default)
    {
        var validation = await _logEventValidator.ValidateAsync(request, ct);
        if (!validation.IsValid)
            return Result<EcmCriticalEngineEventDto>.Failure(string.Join(", ", validation.Errors.Select(e => e.ErrorMessage)));

        var companyId = _tenantContext.CurrentCompanyId;
        var policy = GetCurrentPolicy();

        var unit = await _dbContext.Units.FirstOrDefaultAsync(u => u.Id == request.UnitId && u.CompanyId == companyId, ct);
        if (unit == null)
            return Result<EcmCriticalEngineEventDto>.Failure($"La unidad {request.UnitId} no existe.");

        var employee = await _dbContext.Employees.FirstOrDefaultAsync(e => e.Id == request.DriverId && e.CompanyId == companyId, ct);
        if (employee == null)
            return Result<EcmCriticalEngineEventDto>.Failure($"El operador {request.DriverId} no existe.");

        var severity = policy.EvaluateEngineEventSeverity(request.EventType, request.MetricValue, request.DurationSeconds);

        var evt = new EcmCriticalEngineEvent
        {
            CompanyId = companyId,
            UnitId = unit.Id,
            UnitEconomicNumber = unit.EconomicNumber,
            DriverId = employee.Id,
            DriverFullName = employee.FullName,
            DownloadRecordId = request.DownloadRecordId,
            EventTimestampUtc = DateTime.UtcNow,
            EventType = request.EventType,
            MetricValue = request.MetricValue,
            MetricUnit = request.MetricUnit,
            ThresholdLimit = request.ThresholdLimit,
            DurationSeconds = request.DurationSeconds,
            Latitude = request.Latitude,
            Longitude = request.Longitude,
            GeographicReference = request.GeographicReference,
            Severity = severity,
            IsResolved = false,
            ResolutionComments = request.ResolutionComments,
            CreatedBy = _tenantContext.CurrentUser
        };

        _dbContext.EcmCriticalEngineEvents.Add(evt);
        await _dbContext.SaveChangesAsync(ct);

        await LogAuditAsync("EcmCriticalEngineEvent", evt.Id, "LOG_EVENT", $"{evt.EventType} ({severity}) en {evt.UnitEconomicNumber}", ct);

        return Result<EcmCriticalEngineEventDto>.Success(MapToDto(evt));
    }

    public async Task<Result<EcmCriticalEngineEventDto>> ResolveCriticalEventAsync(ResolveCriticalEventRequest request, CancellationToken ct = default)
    {
        var evt = await _dbContext.EcmCriticalEngineEvents.FirstOrDefaultAsync(e => e.Id == request.EventId, ct);
        if (evt == null)
            return Result<EcmCriticalEngineEventDto>.Failure($"Evento crítico con ID {request.EventId} no encontrado.");

        evt.IsResolved = true;
        evt.ResolutionComments = request.ResolutionComments;
        evt.UpdatedBy = _tenantContext.CurrentUser;
        evt.UpdatedAtUtc = DateTime.UtcNow;

        await _dbContext.SaveChangesAsync(ct);

        await LogAuditAsync("EcmCriticalEngineEvent", evt.Id, "RESOLVE_EVENT", request.ResolutionComments, ct);

        return Result<EcmCriticalEngineEventDto>.Success(MapToDto(evt));
    }

    public async Task<PagedResult<EcmCriticalEngineEventDto>> GetCriticalEventsAsync(int? unitId, string? severity, int page, int pageSize, CancellationToken ct = default)
    {
        var query = _dbContext.EcmCriticalEngineEvents.AsNoTracking();

        if (unitId.HasValue)
            query = query.Where(e => e.UnitId == unitId.Value);

        if (!string.IsNullOrWhiteSpace(severity))
            query = query.Where(e => e.Severity == severity);

        var total = await query.CountAsync(ct);
        var items = await query.OrderByDescending(e => e.EventTimestampUtc)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(ct);

        return PagedResult<EcmCriticalEngineEventDto>.Create(items.Select(MapToDto).ToList(), total, page, pageSize);
    }

    public async Task<Result<GpsExternalDeviceHardwareDto>> CreateExternalGpsHardwareAsync(RegisterExternalGpsHardwareRequest request, CancellationToken ct = default)
    {
        var validation = await _registerHardwareValidator.ValidateAsync(request, ct);
        if (!validation.IsValid)
            return Result<GpsExternalDeviceHardwareDto>.Failure(string.Join(", ", validation.Errors.Select(e => e.ErrorMessage)));

        var companyId = _tenantContext.CurrentCompanyId;
        var unit = await _dbContext.Units.FirstOrDefaultAsync(u => u.Id == request.UnitId && u.CompanyId == companyId, ct);
        if (unit == null)
            return Result<GpsExternalDeviceHardwareDto>.Failure($"La unidad {request.UnitId} no existe.");

        var existingSerial = await _dbContext.GpsExternalDeviceHardwares
            .AnyAsync(h => h.SerialNumber == request.SerialNumber && h.CompanyId == companyId, ct);

        if (existingSerial)
            return Result<GpsExternalDeviceHardwareDto>.Failure($"Ya existe un hardware registrado con el número de serie {request.SerialNumber}.");

        var hardware = new GpsExternalDeviceHardware
        {
            CompanyId = companyId,
            UnitId = unit.Id,
            UnitEconomicNumber = unit.EconomicNumber,
            ProviderName = request.ProviderName,
            DeviceType = request.DeviceType,
            SerialNumber = request.SerialNumber,
            Imei = request.Imei,
            SimCardIccid = request.SimCardIccid,
            Carrier = request.Carrier,
            PhoneNumber = request.PhoneNumber,
            InstallationDateUtc = DateTime.UtcNow,
            MonthlyServiceCost = request.MonthlyServiceCost,
            HardwareStatus = "Active",
            Notes = request.Notes,
            CreatedBy = _tenantContext.CurrentUser
        };

        _dbContext.GpsExternalDeviceHardwares.Add(hardware);
        await _dbContext.SaveChangesAsync(ct);

        await LogAuditAsync("GpsExternalDeviceHardware", hardware.Id, "REGISTER_HARDWARE", $"{hardware.DeviceType} {hardware.SerialNumber} en {hardware.UnitEconomicNumber}", ct);

        return Result<GpsExternalDeviceHardwareDto>.Success(MapToDto(hardware));
    }

    public async Task<Result<GpsExternalDeviceHardwareDto>> UpdateHardwareStatusAsync(UpdateHardwareStatusRequest request, CancellationToken ct = default)
    {
        var hardware = await _dbContext.GpsExternalDeviceHardwares.FirstOrDefaultAsync(h => h.Id == request.HardwareId, ct);
        if (hardware == null)
            return Result<GpsExternalDeviceHardwareDto>.Failure($"Hardware GPS con ID {request.HardwareId} no encontrado.");

        hardware.HardwareStatus = request.NewStatus;
        if (!string.IsNullOrWhiteSpace(request.Notes))
            hardware.Notes = $"{hardware.Notes} | {request.Notes}".Trim(' ', '|');

        hardware.UpdatedBy = _tenantContext.CurrentUser;
        hardware.UpdatedAtUtc = DateTime.UtcNow;

        await _dbContext.SaveChangesAsync(ct);

        await LogAuditAsync("GpsExternalDeviceHardware", hardware.Id, "UPDATE_STATUS", $"Nuevo estatus: {request.NewStatus}", ct);

        return Result<GpsExternalDeviceHardwareDto>.Success(MapToDto(hardware));
    }

    public async Task<IReadOnlyList<GpsExternalDeviceHardwareDto>> GetExternalGpsHardwareListAsync(int? unitId, string? status, CancellationToken ct = default)
    {
        var query = _dbContext.GpsExternalDeviceHardwares.AsNoTracking();

        if (unitId.HasValue)
            query = query.Where(h => h.UnitId == unitId.Value);

        if (!string.IsNullOrWhiteSpace(status))
            query = query.Where(h => h.HardwareStatus == status);

        var list = await query.OrderBy(h => h.UnitEconomicNumber).ToListAsync(ct);
        return list.Select(MapToDto).ToList();
    }
}
