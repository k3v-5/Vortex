using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Vortex.Application.Features.TerminalYardControl.DTOs;
using Vortex.Application.Features.TerminalYardControl.Services;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;

namespace Vortex.Infrastructure.Services;

public partial class TerminalYardControlService
{
    public async Task<Result<List<TerminalYardSpottingMovementDto>>> GetSpottingMovementsAsync(int? facilityId, int companyId, TerminalMovementStatus? status, CancellationToken ct = default)
    {
        try
        {
            var query = _context.TerminalYardSpottingMovements
                .AsNoTracking()
                .Include(m => m.YardFacility)
                .Include(m => m.SourceSpot)
                .Include(m => m.TargetSpot)
                .Include(m => m.OperationExpenses)
                .Where(m => m.CompanyId == companyId);

            if (facilityId.HasValue && facilityId.Value > 0)
                query = query.Where(m => m.YardFacilityId == facilityId.Value);

            if (status.HasValue)
                query = query.Where(m => m.Status == status.Value);

            var movements = await query.OrderByDescending(m => m.RequestedAtUtc).Take(100).ToListAsync(ct);

            var dtos = movements.Select(m => new TerminalYardSpottingMovementDto(
                m.Id,
                m.CompanyId,
                m.YardFacilityId,
                m.YardFacility?.Name ?? string.Empty,
                m.Folio,
                m.MovementType,
                m.Status,
                m.UnitOrTrailerIdentifier,
                m.SourceSpotId,
                m.SourceSpot?.SpotName,
                m.TargetSpotId,
                m.TargetSpot?.SpotName,
                m.HostlerOperatorId,
                m.HostlerOperatorName,
                m.SpotterTruckUnitNumber,
                m.RequestedAtUtc,
                m.StartedAtUtc,
                m.CompletedAtUtc,
                m.InitialOdometer,
                m.FinalOdometer,
                m.SpottingFeeAmount,
                m.IsBilled,
                m.BillingInvoiceFolio,
                m.DispatchOrderFolio,
                m.Observations,
                m.OperationExpenses.Select(e => new TerminalYardOperationExpenseDto(
                    e.Id,
                    e.YardSpottingMovementId,
                    e.ExpenseType,
                    e.Amount,
                    e.Currency,
                    e.AuthorizedBy,
                    e.ReceiptOrTicketNumber,
                    e.ExpenseDescription,
                    e.IsReimbursed,
                    e.CreatedAtUtc
                )).ToList()
            )).ToList();

            return Result<List<TerminalYardSpottingMovementDto>>.Success(dtos);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al listar maniobras de patio");
            return Result<List<TerminalYardSpottingMovementDto>>.Failure($"Error al listar maniobras: {ex.Message}");
        }
    }

    public async Task<Result<TerminalYardSpottingMovementDto>> CreateSpottingMovementAsync(CreateTerminalSpottingMovementRequest request, int companyId, string user, CancellationToken ct = default)
    {
        try
        {
            var policy = _policyProvider.GetPolicy<ITerminalYardControlPolicy>(companyId);

            var facility = await _context.TerminalYardFacilities
                .FirstOrDefaultAsync(f => f.Id == request.YardFacilityId && f.CompanyId == companyId, ct);

            if (facility == null)
                return Result<TerminalYardSpottingMovementDto>.Failure("Instalación de patio no encontrada.");

            if (request.TargetSpotId.HasValue)
            {
                var targetSpot = await _context.TerminalYardParkingSpots
                    .FirstOrDefaultAsync(s => s.Id == request.TargetSpotId.Value && s.CompanyId == companyId, ct);

                if (targetSpot != null)
                {
                    var validation = policy.ValidateSpotReallocation(targetSpot.SpotType, targetSpot.OccupancyStatus);
                    if (!validation.IsAllowed)
                    {
                        return Result<TerminalYardSpottingMovementDto>.Failure(validation.ErrorMessage ?? "El cajón destino no está disponible para reubicación.");
                    }
                }
            }

            var count = await _context.TerminalYardSpottingMovements.CountAsync(m => m.CompanyId == companyId, ct);
            var folio = $"SPOT-{DateTime.UtcNow:yyyyMM}-{count + 1:D5}";

            var fee = (request.SpottingFeeAmount.HasValue && request.SpottingFeeAmount.Value > 0)
                ? request.SpottingFeeAmount.Value
                : policy.GetDefaultSpottingFee();

            var movement = new TerminalYardSpottingMovement
            {
                CompanyId = companyId,
                YardFacilityId = request.YardFacilityId,
                Folio = folio,
                MovementType = request.MovementType,
                Status = TerminalMovementStatus.Requested,
                UnitOrTrailerIdentifier = request.UnitOrTrailerIdentifier.Trim(),
                SourceSpotId = request.SourceSpotId,
                TargetSpotId = request.TargetSpotId,
                HostlerOperatorId = request.HostlerOperatorId,
                HostlerOperatorName = request.HostlerOperatorName.Trim(),
                SpotterTruckUnitNumber = request.SpotterTruckUnitNumber?.Trim(),
                RequestedAtUtc = DateTime.UtcNow,
                SpottingFeeAmount = fee,
                DispatchOrderFolio = request.DispatchOrderFolio?.Trim(),
                Observations = request.Observations?.Trim(),
                CreatedBy = user,
                CreatedAtUtc = DateTime.UtcNow
            };

            _context.TerminalYardSpottingMovements.Add(movement);
            await _context.SaveChangesAsync(ct);

            return (await GetSpottingMovementsAsync(request.YardFacilityId, companyId, null, ct)).Value?
                .FirstOrDefault(m => m.Folio == folio) is { } dto
                ? Result<TerminalYardSpottingMovementDto>.Success(dto)
                : Result<TerminalYardSpottingMovementDto>.Failure("No se pudo recuperar la maniobra creada.");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al crear maniobra de patio para {Unit}", request.UnitOrTrailerIdentifier);
            return Result<TerminalYardSpottingMovementDto>.Failure($"Error al crear maniobra: {ex.Message}");
        }
    }

    public async Task<Result<TerminalYardSpottingMovementDto>> StartSpottingMovementAsync(int movementId, int companyId, string user, decimal? startOdometer, CancellationToken ct = default)
    {
        try
        {
            var movement = await _context.TerminalYardSpottingMovements
                .FirstOrDefaultAsync(m => m.Id == movementId && m.CompanyId == companyId, ct);

            if (movement == null)
                return Result<TerminalYardSpottingMovementDto>.Failure("Maniobra de patio no encontrada.");

            movement.Status = TerminalMovementStatus.InProgress;
            movement.StartedAtUtc = DateTime.UtcNow;
            movement.InitialOdometer = startOdometer;
            movement.UpdatedAtUtc = DateTime.UtcNow;
            movement.UpdatedBy = user;

            await _context.SaveChangesAsync(ct);

            return (await GetSpottingMovementsAsync(movement.YardFacilityId, companyId, null, ct)).Value?
                .FirstOrDefault(m => m.Id == movementId) is { } dto
                ? Result<TerminalYardSpottingMovementDto>.Success(dto)
                : Result<TerminalYardSpottingMovementDto>.Failure("No se pudo recuperar la maniobra en curso.");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al iniciar maniobra de patio {MovementId}", movementId);
            return Result<TerminalYardSpottingMovementDto>.Failure($"Error al iniciar maniobra: {ex.Message}");
        }
    }

    public async Task<Result<TerminalYardSpottingMovementDto>> CompleteSpottingMovementAsync(CompleteTerminalSpottingMovementRequest request, int companyId, string user, CancellationToken ct = default)
    {
        try
        {
            var movement = await _context.TerminalYardSpottingMovements
                .Include(m => m.SourceSpot)
                .Include(m => m.TargetSpot)
                .FirstOrDefaultAsync(m => m.Id == request.MovementId && m.CompanyId == companyId, ct);

            if (movement == null)
                return Result<TerminalYardSpottingMovementDto>.Failure("Maniobra de patio no encontrada.");

            movement.Status = TerminalMovementStatus.Completed;
            movement.CompletedAtUtc = DateTime.UtcNow;
            movement.FinalOdometer = request.FinalOdometer;
            if (!string.IsNullOrWhiteSpace(request.Observations))
                movement.Observations = (movement.Observations + " | " + request.Observations.Trim()).TrimStart('|', ' ');
            movement.UpdatedAtUtc = DateTime.UtcNow;
            movement.UpdatedBy = user;

            if (movement.SourceSpotId.HasValue && movement.SourceSpot != null)
            {
                movement.SourceSpot.OccupancyStatus = TerminalSpotOccupancyStatus.Available;
                movement.SourceSpot.OccupyingUnitNumber = null;
                movement.SourceSpot.OccupyingTrailerNumber = null;
                movement.SourceSpot.OccupyingVinOrSerial = null;
                movement.SourceSpot.OccupiedSinceUtc = null;
                movement.SourceSpot.LastMovementFolio = movement.Folio;
            }

            if (movement.TargetSpotId.HasValue && movement.TargetSpot != null)
            {
                movement.TargetSpot.OccupancyStatus = TerminalSpotOccupancyStatus.Occupied;
                movement.TargetSpot.OccupyingUnitNumber = movement.UnitOrTrailerIdentifier;
                movement.TargetSpot.OccupiedSinceUtc = DateTime.UtcNow;
                movement.TargetSpot.LastMovementFolio = movement.Folio;
            }

            await _context.SaveChangesAsync(ct);

            return (await GetSpottingMovementsAsync(movement.YardFacilityId, companyId, null, ct)).Value?
                .FirstOrDefault(m => m.Id == request.MovementId) is { } dto
                ? Result<TerminalYardSpottingMovementDto>.Success(dto)
                : Result<TerminalYardSpottingMovementDto>.Failure("No se pudo recuperar la maniobra finalizada.");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al completar maniobra de patio {MovementId}", request.MovementId);
            return Result<TerminalYardSpottingMovementDto>.Failure($"Error al completar maniobra: {ex.Message}");
        }
    }

    public async Task<Result<TerminalYardOperationExpenseDto>> CreateOperationExpenseAsync(RegisterTerminalOperationExpenseRequest request, int companyId, string user, CancellationToken ct = default)
    {
        try
        {
            var movement = await _context.TerminalYardSpottingMovements
                .FirstOrDefaultAsync(m => m.Id == request.YardSpottingMovementId && m.CompanyId == companyId, ct);

            if (movement == null)
                return Result<TerminalYardOperationExpenseDto>.Failure("Maniobra de patio asociada no encontrada.");

            var expense = new TerminalYardOperationExpense
            {
                CompanyId = companyId,
                YardSpottingMovementId = request.YardSpottingMovementId,
                ExpenseType = request.ExpenseType.Trim(),
                Amount = request.Amount,
                Currency = string.IsNullOrWhiteSpace(request.Currency) ? "MXN" : request.Currency.Trim().ToUpperInvariant(),
                AuthorizedBy = request.AuthorizedBy?.Trim(),
                ReceiptOrTicketNumber = request.ReceiptOrTicketNumber?.Trim(),
                ExpenseDescription = request.ExpenseDescription?.Trim(),
                IsReimbursed = false,
                CreatedBy = user,
                CreatedAtUtc = DateTime.UtcNow
            };

            _context.TerminalYardOperationExpenses.Add(expense);
            await _context.SaveChangesAsync(ct);

            var dto = new TerminalYardOperationExpenseDto(
                expense.Id,
                expense.YardSpottingMovementId,
                expense.ExpenseType,
                expense.Amount,
                expense.Currency,
                expense.AuthorizedBy,
                expense.ReceiptOrTicketNumber,
                expense.ExpenseDescription,
                expense.IsReimbursed,
                expense.CreatedAtUtc
            );

            return Result<TerminalYardOperationExpenseDto>.Success(dto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al registrar gasto operativo para maniobra {MovementId}", request.YardSpottingMovementId);
            return Result<TerminalYardOperationExpenseDto>.Failure($"Error al registrar gasto: {ex.Message}");
        }
    }

    public async Task<Result<List<TerminalYardOperationExpenseDto>>> GetOperationExpensesByMovementAsync(int movementId, int companyId, CancellationToken ct = default)
    {
        var items = await _context.TerminalYardOperationExpenses
            .AsNoTracking()
            .Where(e => e.CompanyId == companyId && e.YardSpottingMovementId == movementId)
            .OrderByDescending(e => e.CreatedAtUtc)
            .Select(e => new TerminalYardOperationExpenseDto(
                e.Id,
                e.YardSpottingMovementId,
                e.ExpenseType,
                e.Amount,
                e.Currency,
                e.AuthorizedBy,
                e.ReceiptOrTicketNumber,
                e.ExpenseDescription,
                e.IsReimbursed,
                e.CreatedAtUtc))
            .ToListAsync(ct);

        return Result<List<TerminalYardOperationExpenseDto>>.Success(items);
    }
}
