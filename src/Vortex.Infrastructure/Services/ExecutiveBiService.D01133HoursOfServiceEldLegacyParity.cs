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

public partial class ExecutiveBiService
{
    public async Task<Result<List<EldHoursOfServiceItemDto>>> GetEldHoursOfServiceLogsAsync(
        EldHoursOfServiceFilterRequest request,
        CancellationToken ct = default)
    {
        if (request.CompanyId <= 0)
            return Result<List<EldHoursOfServiceItemDto>>.Failure("Empresa inválida.");

        var query = _dbContext.ElectronicLoggingDeviceHoursOfServiceLogRecords
            .AsNoTracking()
            .Where(x => x.CompanyId == request.CompanyId);

        if (request.OperatorId.HasValue)
            query = query.Where(x => x.OperatorId == request.OperatorId.Value);

        if (request.UnitId.HasValue)
            query = query.Where(x => x.UnitId == request.UnitId.Value);

        if (request.StartDate.HasValue)
            query = query.Where(x => x.LogDate >= request.StartDate.Value);

        if (request.EndDate.HasValue)
            query = query.Where(x => x.LogDate <= request.EndDate.Value);

        if (!string.IsNullOrWhiteSpace(request.DutyStatus))
            query = query.Where(x => x.DutyStatus == request.DutyStatus.Trim());

        if (request.HasViolation.HasValue)
            query = query.Where(x => x.HasViolation == request.HasViolation.Value);

        var list = await query.OrderByDescending(x => x.EventStartUtc).Select(x => new EldHoursOfServiceItemDto(
            x.Id,
            x.CompanyId,
            x.OperatorId,
            x.OperatorName,
            x.UnitId,
            x.UnitNumber,
            x.LogDate,
            x.DutyStatus,
            x.EventStartUtc,
            x.EventEndUtc,
            x.DurationMinutes,
            x.CumulativeDrivingMinutes,
            x.CumulativeShiftMinutes,
            x.IsMandatoryBreakTaken,
            x.HasViolation,
            x.ViolationType,
            x.LocationGps,
            x.Status
        )).ToListAsync(ct);

        return Result<List<EldHoursOfServiceItemDto>>.Success(list);
    }

    public async Task<Result<EldHoursOfServiceItemDto>> RegisterEldDutyEventAsync(
        RegisterEldDutyEventRequest request,
        CancellationToken ct = default)
    {
        if (request.CompanyId <= 0 || request.OperatorId <= 0)
            return Result<EldHoursOfServiceItemDto>.Failure("Datos de registro ELD inválidos.");

        var hasViolation = false;
        string? violationType = null;

        // Regla NOM-087: Máximo 5 horas (300 min) de conducción continua sin pausa obligatoria de 30 min
        if (request.DutyStatus.Equals("DRIVING", StringComparison.OrdinalIgnoreCase) && request.DurationMinutes > 300 && !request.IsMandatoryBreakTaken)
        {
            hasViolation = true;
            violationType = "EXCESO_CONDUCCION_SIN_PAUSA_NOM087";
        }
        else if (request.CumulativeDrivingMinutes > 840) // 14 horas de jornada máxima
        {
            hasViolation = true;
            violationType = "EXCESO_JORNADA_DIARIA_NOM087";
        }

        var entity = new ElectronicLoggingDeviceHoursOfServiceLogRecord
        {
            CompanyId = request.CompanyId,
            OperatorId = request.OperatorId,
            OperatorName = request.OperatorName.Trim(),
            UnitId = request.UnitId,
            UnitNumber = request.UnitNumber.Trim(),
            LogDate = request.LogDate,
            DutyStatus = request.DutyStatus.Trim().ToUpperInvariant(),
            EventStartUtc = request.EventStartUtc,
            EventEndUtc = request.EventEndUtc,
            DurationMinutes = request.DurationMinutes,
            CumulativeDrivingMinutes = request.CumulativeDrivingMinutes,
            CumulativeShiftMinutes = request.CumulativeShiftMinutes,
            IsMandatoryBreakTaken = request.IsMandatoryBreakTaken,
            HasViolation = hasViolation,
            ViolationType = violationType,
            LocationGps = request.LocationGps?.Trim() ?? string.Empty,
            Status = hasViolation ? "CON_INFRACCION" : "VALIDO"
        };

        _dbContext.ElectronicLoggingDeviceHoursOfServiceLogRecords.Add(entity);
        await _dbContext.SaveChangesAsync(ct);

        return Result<EldHoursOfServiceItemDto>.Success(new EldHoursOfServiceItemDto(
            entity.Id, entity.CompanyId, entity.OperatorId, entity.OperatorName, entity.UnitId,
            entity.UnitNumber, entity.LogDate, entity.DutyStatus, entity.EventStartUtc, entity.EventEndUtc,
            entity.DurationMinutes, entity.CumulativeDrivingMinutes, entity.CumulativeShiftMinutes,
            entity.IsMandatoryBreakTaken, entity.HasViolation, entity.ViolationType, entity.LocationGps,
            entity.Status
        ));
    }
}
