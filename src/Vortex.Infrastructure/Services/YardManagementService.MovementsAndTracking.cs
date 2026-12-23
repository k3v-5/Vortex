using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Vortex.Application.Features.YardManagement;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class YardManagementService
{
    #region Maniobras Internas de Patio / Mulas (YardShuntMovement)

    public async Task<Result<List<YardShuntMovementDto>>> GetShuntMovementsAsync(int? yardId = null, CancellationToken ct = default)
    {
        try
        {
            var query = _context.YardShuntMovements.AsNoTracking();
            if (yardId.HasValue && yardId.Value > 0)
            {
                query = query.Where(m => m.YardFacilityId == yardId.Value);
            }

            var movements = await query.OrderByDescending(m => m.RequestedTimeUtc).ToListAsync(ct);
            var yardIds = movements.Select(m => m.YardFacilityId).Distinct().ToList();
            var yards = await _context.YardFacilities
                .AsNoTracking()
                .Where(y => yardIds.Contains(y.Id))
                .ToDictionaryAsync(y => y.Id, ct);

            var dtos = movements.Select(m => new YardShuntMovementDto(
                m.Id,
                m.CompanyId,
                m.YardFacilityId,
                yards.TryGetValue(m.YardFacilityId, out var y) ? y.YardName : string.Empty,
                m.MovementFolio,
                m.MovementType,
                m.Status,
                m.TargetEquipmentNumber,
                m.OriginNode,
                m.DestinationNode,
                m.HostlerDriverId,
                m.HostlerDriverName,
                m.HostlerEconomicNumber,
                m.RequestedTimeUtc,
                m.StartTimeUtc,
                m.CompletedTimeUtc,
                m.AssociatedTripId,
                m.AssociatedCustomerId,
                m.CustomerName,
                m.IsFalseMove,
                m.FalseMoveReason,
                m.Remarks,
                m.MovementSignatureSha256
            )).ToList();

            return Result<List<YardShuntMovementDto>>.Success(dtos);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al consultar maniobras de patio.");
            return Result<List<YardShuntMovementDto>>.Failure("Error al consultar maniobras: " + ex.Message);
        }
    }

    public async Task<Result<YardShuntMovementDto>> CreateShuntMovementAsync(CreateShuntMovementCommand command, CancellationToken ct = default)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(command.MovementFolio) || string.IsNullOrWhiteSpace(command.TargetEquipmentNumber))
            {
                return Result<YardShuntMovementDto>.Failure("El folio de maniobra y el equipo son obligatorios.");
            }

            var yard = await _context.YardFacilities
                .AsNoTracking()
                .FirstOrDefaultAsync(y => y.Id == command.YardFacilityId, ct);

            if (yard == null)
            {
                return Result<YardShuntMovementDto>.Failure($"No se encontró el patio con ID {command.YardFacilityId}.");
            }

            var entity = new YardShuntMovement
            {
                CompanyId = CurrentCompanyId,
                YardFacilityId = command.YardFacilityId,
                MovementFolio = command.MovementFolio.Trim(),
                MovementType = command.MovementType.Trim(),
                Status = YardMovementStatus.Assigned,
                TargetEquipmentNumber = command.TargetEquipmentNumber.Trim(),
                OriginNode = command.OriginNode.Trim(),
                DestinationNode = command.DestinationNode.Trim(),
                HostlerDriverId = command.HostlerDriverId,
                HostlerDriverName = command.HostlerDriverName?.Trim() ?? string.Empty,
                HostlerEconomicNumber = command.HostlerEconomicNumber?.Trim() ?? string.Empty,
                RequestedTimeUtc = DateTime.UtcNow,
                StartTimeUtc = DateTime.UtcNow,
                AssociatedTripId = command.AssociatedTripId,
                AssociatedCustomerId = command.AssociatedCustomerId,
                CustomerName = command.CustomerName?.Trim() ?? string.Empty,
                Remarks = command.Remarks ?? string.Empty,
                CreatedBy = "Dispatcher",
                CreatedAtUtc = DateTime.UtcNow
            };

            entity.MovementSignatureSha256 = ComputeMovementSignature(entity);

            _context.YardShuntMovements.Add(entity);
            await _context.SaveChangesAsync(ct);

            _logger.LogInformation("Maniobra {Folio} creada para equipo {Equip}.", entity.MovementFolio, entity.TargetEquipmentNumber);

            return Result<YardShuntMovementDto>.Success(new YardShuntMovementDto(
                entity.Id,
                entity.CompanyId,
                entity.YardFacilityId,
                yard.YardName,
                entity.MovementFolio,
                entity.MovementType,
                entity.Status,
                entity.TargetEquipmentNumber,
                entity.OriginNode,
                entity.DestinationNode,
                entity.HostlerDriverId,
                entity.HostlerDriverName,
                entity.HostlerEconomicNumber,
                entity.RequestedTimeUtc,
                entity.StartTimeUtc,
                entity.CompletedTimeUtc,
                entity.AssociatedTripId,
                entity.AssociatedCustomerId,
                entity.CustomerName,
                entity.IsFalseMove,
                entity.FalseMoveReason,
                entity.Remarks,
                entity.MovementSignatureSha256
            ));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al crear maniobra de patio.");
            return Result<YardShuntMovementDto>.Failure("Error al crear maniobra: " + ex.Message);
        }
    }

    public async Task<Result<YardShuntMovementDto>> CompleteShuntMovementAsync(CompleteShuntMovementCommand command, CancellationToken ct = default)
    {
        try
        {
            var entity = await _context.YardShuntMovements
                .FirstOrDefaultAsync(m => m.Id == command.Id, ct);

            if (entity == null)
            {
                return Result<YardShuntMovementDto>.Failure($"No se encontró la maniobra con ID {command.Id}.");
            }

            entity.CompletedTimeUtc = command.CompletedTimeUtc;
            entity.IsFalseMove = command.IsFalseMove;
            entity.FalseMoveReason = command.FalseMoveReason ?? string.Empty;
            entity.Remarks = string.IsNullOrWhiteSpace(command.Remarks) ? entity.Remarks : $"{entity.Remarks} | {command.Remarks}";
            entity.Status = command.IsFalseMove ? YardMovementStatus.CancelledInFalse : YardMovementStatus.Completed;
            entity.UpdatedAtUtc = DateTime.UtcNow;
            entity.UpdatedBy = "Hostler";

            entity.MovementSignatureSha256 = ComputeMovementSignature(entity);

            await _context.SaveChangesAsync(ct);

            var yard = await _context.YardFacilities.AsNoTracking().FirstOrDefaultAsync(y => y.Id == entity.YardFacilityId, ct);

            return Result<YardShuntMovementDto>.Success(new YardShuntMovementDto(
                entity.Id,
                entity.CompanyId,
                entity.YardFacilityId,
                yard?.YardName ?? string.Empty,
                entity.MovementFolio,
                entity.MovementType,
                entity.Status,
                entity.TargetEquipmentNumber,
                entity.OriginNode,
                entity.DestinationNode,
                entity.HostlerDriverId,
                entity.HostlerDriverName,
                entity.HostlerEconomicNumber,
                entity.RequestedTimeUtc,
                entity.StartTimeUtc,
                entity.CompletedTimeUtc,
                entity.AssociatedTripId,
                entity.AssociatedCustomerId,
                entity.CustomerName,
                entity.IsFalseMove,
                entity.FalseMoveReason,
                entity.Remarks,
                entity.MovementSignatureSha256
            ));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al completar maniobra {Id}.", command.Id);
            return Result<YardShuntMovementDto>.Failure("Error al completar maniobra: " + ex.Message);
        }
    }

    #endregion

    #region Seguimiento y Liquidación de Maniobras (YardMovementTracking)

    public async Task<Result<List<YardMovementTrackingDto>>> GetMovementTrackingsAsync(int? shuntMovementId = null, CancellationToken ct = default)
    {
        try
        {
            var query = _context.YardMovementTrackings.AsNoTracking();
            if (shuntMovementId.HasValue && shuntMovementId.Value > 0)
            {
                query = query.Where(t => t.YardShuntMovementId == shuntMovementId.Value);
            }

            var trackings = await query.OrderByDescending(t => t.TrackingDateUtc).ToListAsync(ct);
            var movementIds = trackings.Select(t => t.YardShuntMovementId).Distinct().ToList();
            var movements = await _context.YardShuntMovements
                .AsNoTracking()
                .Where(m => movementIds.Contains(m.Id))
                .ToDictionaryAsync(m => m.Id, ct);

            var dtos = trackings.Select(t => new YardMovementTrackingDto(
                t.Id,
                t.CompanyId,
                t.YardShuntMovementId,
                movements.TryGetValue(t.YardShuntMovementId, out var m) ? m.MovementFolio : string.Empty,
                t.SettlementBatchId,
                t.TrackingDateUtc,
                t.HandoverType,
                t.UnitNumber,
                t.OperatorName,
                t.StartKm,
                t.EndKm,
                t.DistanceCoveredKm,
                t.DurationMinutes,
                t.IsPayableToOperator,
                t.IsSettled,
                t.SettlementRateAmount,
                t.InternalComments
            )).ToList();

            return Result<List<YardMovementTrackingDto>>.Success(dtos);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al consultar seguimiento de maniobras.");
            return Result<List<YardMovementTrackingDto>>.Failure("Error al consultar seguimiento: " + ex.Message);
        }
    }

    public async Task<Result<YardMovementTrackingDto>> CreateMovementTrackingAsync(RecordMovementTrackingCommand command, CancellationToken ct = default)
    {
        try
        {
            var movement = await _context.YardShuntMovements
                .AsNoTracking()
                .FirstOrDefaultAsync(m => m.Id == command.YardShuntMovementId, ct);

            if (movement == null)
            {
                return Result<YardMovementTrackingDto>.Failure($"No se encontró la maniobra con ID {command.YardShuntMovementId}.");
            }

            var distance = Math.Max(0m, command.EndKm - command.StartKm);

            var entity = new YardMovementTracking
            {
                CompanyId = CurrentCompanyId,
                YardShuntMovementId = command.YardShuntMovementId,
                SettlementBatchId = 0,
                TrackingDateUtc = command.TrackingDateUtc,
                HandoverType = command.HandoverType.Trim(),
                UnitNumber = command.UnitNumber.Trim(),
                OperatorName = command.OperatorName.Trim(),
                StartKm = command.StartKm,
                EndKm = command.EndKm,
                DistanceCoveredKm = distance,
                DurationMinutes = command.DurationMinutes,
                IsPayableToOperator = command.IsPayableToOperator,
                IsSettled = false,
                SettlementRateAmount = command.SettlementRateAmount,
                InternalComments = command.InternalComments ?? string.Empty,
                CreatedBy = "System",
                CreatedAtUtc = DateTime.UtcNow
            };

            _context.YardMovementTrackings.Add(entity);
            await _context.SaveChangesAsync(ct);

            return Result<YardMovementTrackingDto>.Success(new YardMovementTrackingDto(
                entity.Id,
                entity.CompanyId,
                entity.YardShuntMovementId,
                movement.MovementFolio,
                entity.SettlementBatchId,
                entity.TrackingDateUtc,
                entity.HandoverType,
                entity.UnitNumber,
                entity.OperatorName,
                entity.StartKm,
                entity.EndKm,
                entity.DistanceCoveredKm,
                entity.DurationMinutes,
                entity.IsPayableToOperator,
                entity.IsSettled,
                entity.SettlementRateAmount,
                entity.InternalComments
            ));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al registrar seguimiento de maniobra.");
            return Result<YardMovementTrackingDto>.Failure("Error al registrar seguimiento: " + ex.Message);
        }
    }

    private static string ComputeMovementSignature(YardShuntMovement m)
    {
        var raw = $"{m.CompanyId}|{m.YardFacilityId}|{m.MovementFolio}|{m.TargetEquipmentNumber}|{m.OriginNode}|{m.DestinationNode}|{m.RequestedTimeUtc:s}";
                return Vortex.Common.Security.AuditDigestHelper.ComputeHexLower(raw);
    }

    #endregion
}
