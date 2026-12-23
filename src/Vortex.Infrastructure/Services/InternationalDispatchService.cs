using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Application.Interfaces;
using Vortex.Application.Tenancy;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;

namespace Vortex.Infrastructure.Services;

public partial class InternationalDispatchService : IInternationalDispatchService
{
    private readonly VortexDbContext _context;
    private readonly ITenantPolicyProvider _policyProvider;

    public InternationalDispatchService(VortexDbContext context, ITenantPolicyProvider policyProvider)
    {
        _context = context;
        _policyProvider = policyProvider;
    }

    public async Task<Result<InternationalDispatchSummaryDto>> GetSummaryAsync(int companyId, CancellationToken ct = default)
    {
        var crossings = await _context.TransferCustomsCrossings
            .Where(c => c.CompanyId == companyId)
            .ToListAsync(ct);

        var totalActive = crossings.Count(c => c.Status == TransferCrossingStatus.Programado ||
                                              c.Status == TransferCrossingStatus.EnTransitoPuente ||
                                              c.Status == TransferCrossingStatus.EnInspeccionAduanal);

        var pendingInspection = crossings.Count(c => c.Status == TransferCrossingStatus.EnInspeccionAduanal ||
                                                     c.SatInspectionResult == SatCustomsInspectionResult.PendienteModulacion ||
                                                     c.CbpInspectionStatus == CbpInspectionStatus.PendienteInspeccion);

        var today = DateTime.UtcNow.Date;
        var completedToday = crossings.Count(c => c.Status == TransferCrossingStatus.CruzoCompletado &&
                                                 c.ActualDeliveryUtc.HasValue &&
                                                 c.ActualDeliveryUtc.Value.Date == today);

        var dryRuns = crossings.Count(c => c.IsDryRunMovement || c.Status == TransferCrossingStatus.CruceEnFalso);

        var vouchers = await _context.CustomsManeuverVouchers
            .Where(v => v.CompanyId == companyId)
            .ToListAsync(ct);

        var pendingVouchers = vouchers.Count(v => v.Status == ManeuverVoucherStatus.EmitidoPendiente);
        var totalVouchersMonth = vouchers
            .Where(v => v.IssueDateUtc.Month == today.Month && v.IssueDateUtc.Year == today.Year && v.Status != ManeuverVoucherStatus.Cancelado)
            .Sum(v => v.TotalAmount);

        var reconciliations = await _context.ManeuverVoucherReconciliations
            .Where(r => r.CompanyId == companyId)
            .ToListAsync(ct);

        var pendingReconciliations = reconciliations.Count(r => r.Status != VoucherReconciliationStatus.EnviadoCxPParaPago);

        var summary = new InternationalDispatchSummaryDto(
            TotalActiveCrossings: totalActive,
            PendingCustomsInspectionCount: pendingInspection,
            CompletedTodayCount: completedToday,
            DryRunsCount: dryRuns,
            PendingVouchersCount: pendingVouchers,
            TotalVouchersAmountMonth: totalVouchersMonth,
            PendingReconciliationsCount: pendingReconciliations
        );

        return Result<InternationalDispatchSummaryDto>.Success(summary);
    }

    public async Task<Result<List<TransferCustomsCrossingDto>>> GetCrossingsAsync(
        int companyId,
        string? filter = null,
        TransferCrossingStatus? status = null,
        DateTime? startDate = null,
        DateTime? endDate = null,
        CancellationToken ct = default)
    {
        var query = _context.TransferCustomsCrossings
            .Include(c => c.Checkpoints)
            .Where(c => c.CompanyId == companyId);

        if (status.HasValue)
        {
            query = query.Where(c => c.Status == status.Value);
        }

        if (startDate.HasValue)
        {
            query = query.Where(c => c.ScheduledCrossingDateUtc >= startDate.Value);
        }

        if (endDate.HasValue)
        {
            query = query.Where(c => c.ScheduledCrossingDateUtc <= endDate.Value);
        }

        if (!string.IsNullOrWhiteSpace(filter))
        {
            var f = filter.Trim().ToLower();
            query = query.Where(c => c.Folio.ToLower().Contains(f) ||
                                     c.TractorUnitCode.ToLower().Contains(f) ||
                                     c.Trailer1Code.ToLower().Contains(f) ||
                                     c.TransferDriverFullName.ToLower().Contains(f) ||
                                     c.CustomsBridgeName.ToLower().Contains(f) ||
                                     c.MexicanCustomsPedimentoNumber.ToLower().Contains(f));
        }

        var entities = await query.OrderByDescending(c => c.ScheduledCrossingDateUtc).ToListAsync(ct);
        var dtos = entities.Select(MapCrossingToDto).ToList();

        return Result<List<TransferCustomsCrossingDto>>.Success(dtos);
    }

    public async Task<Result<TransferCustomsCrossingDto>> GetCrossingByIdAsync(int id, CancellationToken ct = default)
    {
        var entity = await _context.TransferCustomsCrossings
            .Include(c => c.Checkpoints)
            .FirstOrDefaultAsync(c => c.Id == id, ct);

        if (entity == null)
            return Result<TransferCustomsCrossingDto>.Failure("Cruce aduanal transfer no encontrado.");

        return Result<TransferCustomsCrossingDto>.Success(MapCrossingToDto(entity));
    }

    public async Task<Result<TransferCustomsCrossingDto>> CreateCrossingAsync(CreateTransferCrossingDto dto, CancellationToken ct = default)
    {
        var policy = _policyProvider.GetPolicy<IInternationalDispatchPolicy>(dto.CompanyId);

        var year = DateTime.UtcNow.Year;
        var count = await _context.TransferCustomsCrossings.CountAsync(c => c.CompanyId == dto.CompanyId, ct) + 1;
        var folio = $"TRANS-{year}-{count:D5}";

        var crossing = new TransferCustomsCrossing
        {
            CompanyId = dto.CompanyId,
            Folio = folio,
            AssignmentOrderId = dto.AssignmentOrderId,
            CustomerId = dto.CustomerId,
            CustomerName = dto.CustomerName ?? string.Empty,
            IsCompanyOwnedVehicle = dto.IsCompanyOwnedVehicle,
            TractorUnitId = dto.TractorUnitId,
            TractorUnitCode = dto.TractorUnitCode ?? string.Empty,
            Trailer1Id = dto.Trailer1Id,
            Trailer1Code = dto.Trailer1Code ?? string.Empty,
            Trailer2Id = dto.Trailer2Id,
            Trailer2Code = dto.Trailer2Code ?? string.Empty,
            TransferDriverId = dto.TransferDriverId,
            TransferDriverFullName = dto.TransferDriverFullName ?? string.Empty,
            DriverGafeteUnico = dto.DriverGafeteUnico ?? string.Empty,
            DriverFastCardId = dto.DriverFastCardId ?? string.Empty,
            ThirdPartyCarrierId = dto.ThirdPartyCarrierId,
            ThirdPartyCarrierName = dto.ThirdPartyCarrierName ?? string.Empty,
            CrossingType = dto.CrossingType,
            CustomsBridgeName = dto.CustomsBridgeName,
            CustomsPortCode = dto.CustomsPortCode ?? string.Empty,
            OriginLocation = dto.OriginLocation ?? string.Empty,
            DestinationLocation = dto.DestinationLocation ?? string.Empty,
            DodaQrBarcode = dto.DodaQrBarcode ?? string.Empty,
            MexicanCustomsPedimentoNumber = dto.MexicanCustomsPedimentoNumber ?? string.Empty,
            UsCustomsEntryNumber = dto.UsCustomsEntryNumber ?? string.Empty,
            SecuritySealNumber = dto.SecuritySealNumber ?? string.Empty,
            CrossingCost = dto.CrossingCost,
            Currency = dto.Currency,
            ScheduledCrossingDateUtc = dto.ScheduledCrossingDateUtc,
            Status = TransferCrossingStatus.Programado,
            SatInspectionResult = SatCustomsInspectionResult.PendienteModulacion,
            CbpInspectionStatus = CbpInspectionStatus.PendienteInspeccion,
            Notes = dto.Notes,
            DigitalSignatureHash = ComputeHash($"{dto.CompanyId}:{folio}:{dto.CustomsBridgeName}:{DateTime.UtcNow:O}")
        };

        var val = policy.ValidateCrossingDispatch(crossing);
        if (!val.IsSuccess)
            return Result<TransferCustomsCrossingDto>.Failure(val.Error);

        _context.TransferCustomsCrossings.Add(crossing);
        await _context.SaveChangesAsync(ct);

        var cp = new TransferCustomsCrossingCheckpoint
        {
            CompanyId = dto.CompanyId,
            TransferCrossingId = crossing.Id,
            CheckpointStage = "ProgramacionCruce",
            TimestampUtc = DateTime.UtcNow,
            LocationName = dto.OriginLocation ?? dto.CustomsBridgeName,
            SatResult = SatCustomsInspectionResult.PendienteModulacion,
            CbpResult = CbpInspectionStatus.PendienteInspeccion,
            BridgeWaitTimeMinutes = 0,
            Observations = "Movimiento transfer programado en sistema.",
            ReportedByUser = "SYSTEM"
        };
        _context.TransferCustomsCrossingCheckpoints.Add(cp);
        await _context.SaveChangesAsync(ct);

        return Result<TransferCustomsCrossingDto>.Success(MapCrossingToDto(crossing));
    }

    public async Task<Result<TransferCustomsCrossingDto>> UpdateCrossingStatusAsync(UpdateTransferCrossingStatusDto dto, CancellationToken ct = default)
    {
        var crossing = await _context.TransferCustomsCrossings
            .Include(c => c.Checkpoints)
            .FirstOrDefaultAsync(c => c.Id == dto.Id, ct);

        if (crossing == null)
            return Result<TransferCustomsCrossingDto>.Failure("Cruce transfer no encontrado.");

        crossing.Status = dto.NewStatus;
        crossing.SatInspectionResult = dto.SatResult;
        crossing.CbpInspectionStatus = dto.CbpStatus;

        if (dto.IsDryRun)
        {
            crossing.IsDryRunMovement = true;
            crossing.DryRunReason = dto.DryRunReason;
            crossing.Status = TransferCrossingStatus.CruceEnFalso;
        }

        var now = DateTime.UtcNow;
        if (dto.NewStatus == TransferCrossingStatus.EnTransitoPuente && !crossing.ActualDepartureUtc.HasValue)
        {
            crossing.ActualDepartureUtc = now;
        }
        else if (dto.NewStatus == TransferCrossingStatus.EnInspeccionAduanal && !crossing.ActualBridgeCrossingUtc.HasValue)
        {
            crossing.ActualBridgeCrossingUtc = now;
        }
        else if (dto.NewStatus == TransferCrossingStatus.CruzoCompletado && !crossing.ActualDeliveryUtc.HasValue)
        {
            crossing.ActualDeliveryUtc = now;
        }

        var cp = new TransferCustomsCrossingCheckpoint
        {
            CompanyId = crossing.CompanyId,
            TransferCrossingId = crossing.Id,
            CheckpointStage = dto.CheckpointStage ?? dto.NewStatus.ToString(),
            TimestampUtc = now,
            LocationName = dto.LocationName ?? crossing.CustomsBridgeName,
            BridgeWaitTimeMinutes = dto.BridgeWaitTimeMinutes,
            SatResult = dto.SatResult,
            CbpResult = dto.CbpStatus,
            Observations = dto.Observations ?? $"Cambio de estatus a {dto.NewStatus}",
            ReportedByUser = dto.ReportedByUser
        };

        _context.TransferCustomsCrossingCheckpoints.Add(cp);
        await _context.SaveChangesAsync(ct);

        return Result<TransferCustomsCrossingDto>.Success(MapCrossingToDto(crossing));
    }

    public async Task<Result<TransferCustomsCrossingCheckpointDto>> CreateCheckpointAsync(AddTransferCheckpointDto dto, CancellationToken ct = default)
    {
        var crossing = await _context.TransferCustomsCrossings.FirstOrDefaultAsync(c => c.Id == dto.TransferCrossingId, ct);
        if (crossing == null)
            return Result<TransferCustomsCrossingCheckpointDto>.Failure("Cruce transfer no encontrado.");

        var cp = new TransferCustomsCrossingCheckpoint
        {
            CompanyId = crossing.CompanyId,
            TransferCrossingId = dto.TransferCrossingId,
            CheckpointStage = dto.CheckpointStage,
            TimestampUtc = DateTime.UtcNow,
            LocationName = dto.LocationName,
            Latitude = dto.Latitude,
            Longitude = dto.Longitude,
            BridgeWaitTimeMinutes = dto.BridgeWaitTimeMinutes,
            SatResult = dto.SatResult,
            CbpResult = dto.CbpResult,
            Observations = dto.Observations,
            ReportedByUser = dto.ReportedByUser
        };

        _context.TransferCustomsCrossingCheckpoints.Add(cp);
        await _context.SaveChangesAsync(ct);

        var resultDto = new TransferCustomsCrossingCheckpointDto(
            Id: cp.Id,
            CompanyId: cp.CompanyId,
            TransferCrossingId: cp.TransferCrossingId,
            CheckpointStage: cp.CheckpointStage,
            TimestampUtc: cp.TimestampUtc,
            LocationName: cp.LocationName,
            Latitude: cp.Latitude,
            Longitude: cp.Longitude,
            BridgeWaitTimeMinutes: cp.BridgeWaitTimeMinutes,
            SatResult: cp.SatResult,
            SatResultName: cp.SatResult.ToString(),
            CbpResult: cp.CbpResult,
            CbpResultName: cp.CbpResult.ToString(),
            Observations: cp.Observations,
            ReportedByUser: cp.ReportedByUser,
            CreatedAtUtc: cp.CreatedAtUtc
        );

        return Result<TransferCustomsCrossingCheckpointDto>.Success(resultDto);
    }

    public async Task<Result<List<TransferCustomsCrossingCheckpointDto>>> GetCheckpointsByCrossingIdAsync(int crossingId, CancellationToken ct = default)
    {
        var checkpoints = await _context.TransferCustomsCrossingCheckpoints
            .Where(c => c.TransferCrossingId == crossingId)
            .OrderBy(c => c.TimestampUtc)
            .ToListAsync(ct);

        var dtos = checkpoints.Select(cp => new TransferCustomsCrossingCheckpointDto(
            Id: cp.Id,
            CompanyId: cp.CompanyId,
            TransferCrossingId: cp.TransferCrossingId,
            CheckpointStage: cp.CheckpointStage,
            TimestampUtc: cp.TimestampUtc,
            LocationName: cp.LocationName,
            Latitude: cp.Latitude,
            Longitude: cp.Longitude,
            BridgeWaitTimeMinutes: cp.BridgeWaitTimeMinutes,
            SatResult: cp.SatResult,
            SatResultName: cp.SatResult.ToString(),
            CbpResult: cp.CbpResult,
            CbpResultName: cp.CbpResult.ToString(),
            Observations: cp.Observations,
            ReportedByUser: cp.ReportedByUser,
            CreatedAtUtc: cp.CreatedAtUtc
        )).ToList();

        return Result<List<TransferCustomsCrossingCheckpointDto>>.Success(dtos);
    }
}
