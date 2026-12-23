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

public partial class FleetMasterService
{
    public async Task<Result<List<TripCancellationAuditItemDto>>> GetTripCancellationAuditLogsAsync(
        TripCancellationAuditFilterRequest request,
        CancellationToken ct = default)
    {
        if (request.CompanyId <= 0)
            return Result<List<TripCancellationAuditItemDto>>.Failure("Empresa inválida.");

        var query = _context.TripCancellationAuditLogRecords
            .AsNoTracking()
            .Where(x => x.CompanyId == request.CompanyId);

        if (request.UnitId.HasValue)
            query = query.Where(x => x.UnitId == request.UnitId.Value);

        if (request.OperatorId.HasValue)
            query = query.Where(x => x.OperatorId == request.OperatorId.Value);

        if (request.StartDate.HasValue)
            query = query.Where(x => x.CancellationDate >= request.StartDate.Value);

        if (request.EndDate.HasValue)
            query = query.Where(x => x.CancellationDate <= request.EndDate.Value);

        if (!string.IsNullOrWhiteSpace(request.CancellationReasonCode))
            query = query.Where(x => x.CancellationReasonCode == request.CancellationReasonCode.Trim());

        var list = await query.OrderByDescending(x => x.CancellationDate).Select(x => new TripCancellationAuditItemDto(
            x.Id,
            x.CompanyId,
            x.TripId,
            x.TripFolio,
            x.UnitId,
            x.UnitNumber,
            x.OperatorId,
            x.OperatorName,
            x.CancellationReasonCode,
            x.CancellationReasonDescription,
            x.CancelledBy,
            x.CancellationDate,
            x.OriginLocation,
            x.DestinationLocation,
            x.RecoveredFuelLiters,
            x.CancellationCost,
            x.IsFuelVoucherCancelled,
            x.Status
        )).ToListAsync(ct);

        return Result<List<TripCancellationAuditItemDto>>.Success(list);
    }

    public async Task<Result<TripCancellationAuditItemDto>> CancelTripWithAuditAsync(
        CancelTripWithAuditRequest request,
        CancellationToken ct = default)
    {
        if (request.CompanyId <= 0 || request.TripId <= 0)
            return Result<TripCancellationAuditItemDto>.Failure("Datos de cancelación inválidos.");

        var entity = new TripCancellationAuditLogRecord
        {
            CompanyId = request.CompanyId,
            TripId = request.TripId,
            TripFolio = request.TripFolio.Trim(),
            UnitId = request.UnitId,
            UnitNumber = request.UnitNumber.Trim(),
            OperatorId = request.OperatorId,
            OperatorName = request.OperatorName.Trim(),
            CancellationReasonCode = request.CancellationReasonCode.Trim(),
            CancellationReasonDescription = request.CancellationReasonDescription.Trim(),
            CancelledBy = request.CancelledBy.Trim(),
            CancellationDate = DateTime.UtcNow,
            OriginLocation = request.OriginLocation?.Trim() ?? string.Empty,
            DestinationLocation = request.DestinationLocation?.Trim() ?? string.Empty,
            RecoveredFuelLiters = request.RecoveredFuelLiters,
            CancellationCost = request.CancellationCost,
            IsFuelVoucherCancelled = request.CancelFuelVouchers,
            Status = "CANCELADO"
        };

        _context.TripCancellationAuditLogRecords.Add(entity);
        await _context.SaveChangesAsync(ct);

        return Result<TripCancellationAuditItemDto>.Success(new TripCancellationAuditItemDto(
            entity.Id, entity.CompanyId, entity.TripId, entity.TripFolio, entity.UnitId, entity.UnitNumber,
            entity.OperatorId, entity.OperatorName, entity.CancellationReasonCode, entity.CancellationReasonDescription,
            entity.CancelledBy, entity.CancellationDate, entity.OriginLocation, entity.DestinationLocation,
            entity.RecoveredFuelLiters, entity.CancellationCost, entity.IsFuelVoucherCancelled, entity.Status
        ));
    }

    public async Task<Result<List<EcmDownloadLogItemDto>>> GetEcmDownloadLogsAsync(
        EcmDownloadLogFilterRequest request,
        CancellationToken ct = default)
    {
        if (request.CompanyId <= 0)
            return Result<List<EcmDownloadLogItemDto>>.Failure("Empresa inválida.");

        var query = _context.EngineControlModuleDownloadLogRecords
            .AsNoTracking()
            .Where(x => x.CompanyId == request.CompanyId);

        if (request.UnitId.HasValue)
            query = query.Where(x => x.UnitId == request.UnitId.Value);

        if (request.StartDate.HasValue)
            query = query.Where(x => x.DownloadDate >= request.StartDate.Value);

        if (request.EndDate.HasValue)
            query = query.Where(x => x.DownloadDate <= request.EndDate.Value);

        if (!string.IsNullOrWhiteSpace(request.Status))
            query = query.Where(x => x.Status == request.Status.Trim());

        var list = await query.OrderByDescending(x => x.DownloadDate).Select(x => new EcmDownloadLogItemDto(
            x.Id,
            x.CompanyId,
            x.UnitId,
            x.UnitNumber,
            x.DownloadDate,
            x.EngineSerialNumber,
            x.OdometerKm,
            x.TotalOperatingHours,
            x.IdleHours,
            x.TotalFuelConsumedLiters,
            x.IdleFuelConsumedLiters,
            x.AverageFuelYieldKmPerLiter,
            x.MaxSpeedKmH,
            x.PanicBrakingCount,
            x.ActiveFaultCodesCount,
            x.Status,
            x.DownloadTechnician,
            x.FileName
        )).ToListAsync(ct);

        return Result<List<EcmDownloadLogItemDto>>.Success(list);
    }

    public async Task<Result<EcmDownloadLogItemDto>> RegisterEcmDownloadAsync(
        RegisterEcmEngineDownloadRecordRequest request,
        CancellationToken ct = default)
    {
        if (request.CompanyId <= 0 || request.UnitId <= 0)
            return Result<EcmDownloadLogItemDto>.Failure("Datos de registro ECM inválidos.");

        var entity = new EngineControlModuleDownloadLogRecord
        {
            CompanyId = request.CompanyId,
            UnitId = request.UnitId,
            UnitNumber = request.UnitNumber.Trim(),
            DownloadDate = request.DownloadDate,
            EngineSerialNumber = request.EngineSerialNumber?.Trim() ?? string.Empty,
            OdometerKm = request.OdometerKm,
            TotalOperatingHours = request.TotalOperatingHours,
            IdleHours = request.IdleHours,
            TotalFuelConsumedLiters = request.TotalFuelConsumedLiters,
            IdleFuelConsumedLiters = request.IdleFuelConsumedLiters,
            AverageFuelYieldKmPerLiter = request.AverageFuelYieldKmPerLiter,
            MaxSpeedKmH = request.MaxSpeedKmH,
            PanicBrakingCount = request.PanicBrakingCount,
            ActiveFaultCodesCount = request.ActiveFaultCodesCount,
            DownloadTechnician = request.DownloadTechnician?.Trim() ?? string.Empty,
            FileName = request.FileName?.Trim() ?? string.Empty,
            Status = "PROCESADO"
        };

        _context.EngineControlModuleDownloadLogRecords.Add(entity);
        await _context.SaveChangesAsync(ct);

        return Result<EcmDownloadLogItemDto>.Success(new EcmDownloadLogItemDto(
            entity.Id, entity.CompanyId, entity.UnitId, entity.UnitNumber, entity.DownloadDate,
            entity.EngineSerialNumber, entity.OdometerKm, entity.TotalOperatingHours, entity.IdleHours,
            entity.TotalFuelConsumedLiters, entity.IdleFuelConsumedLiters, entity.AverageFuelYieldKmPerLiter,
            entity.MaxSpeedKmH, entity.PanicBrakingCount, entity.ActiveFaultCodesCount, entity.Status,
            entity.DownloadTechnician, entity.FileName
        ));
    }
}
