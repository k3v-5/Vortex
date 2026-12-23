using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Features.Settlement.DTOs;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Vortex.Infrastructure.Services;

public partial class SettlementService
{
    public async Task<Result<TripSettlementDetailDto>> CreateExpenseAsync(
        int settlementId,
        AddSettlementExpenseRequest request,
        CancellationToken cancellationToken = default)
    {
        var validation = await _addExpenseValidator.ValidateAsync(request, cancellationToken);
        if (!validation.IsValid)
        {
            return Result<TripSettlementDetailDto>.Failure(string.Join("; ", validation.Errors.Select(e => e.ErrorMessage)));
        }

        try
        {
            var settlement = await _context.TripSettlements
                .Include(s => s.FuelSummary)
                .Include(s => s.Expenses)
                .Include(s => s.Advances)
                .FirstOrDefaultAsync(s => s.Id == settlementId, cancellationToken);

            if (settlement == null)
            {
                return Result<TripSettlementDetailDto>.Failure($"Liquidación con ID {settlementId} no encontrada.");
            }

            if (settlement.Status is "AUTORIZADA" or "PAGADA" or "CANCELADA")
            {
                return Result<TripSettlementDetailDto>.Failure($"No se pueden registrar gastos en una liquidación con estatus '{settlement.Status}'.");
            }

            var expense = new TripSettlementExpense
            {
                TripSettlementId = settlementId,
                ExpenseType = request.ExpenseType.ToUpperInvariant(),
                Amount = request.Amount,
                VoucherOrTicketNumber = request.VoucherOrTicketNumber,
                ElectronicTagOrUuid = request.ElectronicTagOrUuid,
                HasElectronicInvoice = !string.IsNullOrWhiteSpace(request.ElectronicTagOrUuid),
                IsAuthorized = true,
                AuthorizedBy = _tenantContext.CurrentUser ?? "SUPERVISOR",
                Notes = request.Notes
            };

            settlement.Expenses.Add(expense);
            settlement.RecalculateTotals();
            settlement.UpdatedAtUtc = DateTime.UtcNow;
            settlement.UpdatedBy = _tenantContext.CurrentUser ?? "SYSTEM";

            await _context.SaveChangesAsync(cancellationToken);
            return Result<TripSettlementDetailDto>.Success(MapToDetailDto(settlement));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al registrar gasto en liquidación {Id}.", settlementId);
            return Result<TripSettlementDetailDto>.Failure("No fue posible agregar el gasto comprobado.");
        }
    }

    public async Task<Result<TripSettlementDetailDto>> CreateAdvanceAsync(
        int settlementId,
        AddSettlementAdvanceRequest request,
        CancellationToken cancellationToken = default)
    {
        var validation = await _addAdvanceValidator.ValidateAsync(request, cancellationToken);
        if (!validation.IsValid)
        {
            return Result<TripSettlementDetailDto>.Failure(string.Join("; ", validation.Errors.Select(e => e.ErrorMessage)));
        }

        try
        {
            var settlement = await _context.TripSettlements
                .Include(s => s.FuelSummary)
                .Include(s => s.Expenses)
                .Include(s => s.Advances)
                .FirstOrDefaultAsync(s => s.Id == settlementId, cancellationToken);

            if (settlement == null)
            {
                return Result<TripSettlementDetailDto>.Failure($"Liquidación con ID {settlementId} no encontrada.");
            }

            if (settlement.Status is "PAGADA" or "CANCELADA")
            {
                return Result<TripSettlementDetailDto>.Failure($"No se pueden registrar anticipos en una liquidación con estatus '{settlement.Status}'.");
            }

            var policy = _policyProvider.GetPolicy<ITripSettlementPolicy>(settlement.CompanyId);
            var currentAdvances = settlement.Advances.Sum(a => a.Amount);
            var advanceValidation = policy.ValidateAdvanceRequest(request.Amount, currentAdvances);

            if (!advanceValidation.IsAllowed)
            {
                return Result<TripSettlementDetailDto>.Failure(advanceValidation.Message);
            }

            var advance = new TripSettlementAdvance
            {
                TripSettlementId = settlementId,
                AdvanceDateUtc = DateTime.UtcNow,
                Amount = request.Amount,
                PaymentMethod = request.PaymentMethod.ToUpperInvariant(),
                ReferenceNumber = request.ReferenceNumber,
                AuthorizedBy = _tenantContext.CurrentUser ?? "TESORERIA",
                Comments = request.Comments
            };

            settlement.Advances.Add(advance);
            settlement.RecalculateTotals();
            settlement.UpdatedAtUtc = DateTime.UtcNow;
            settlement.UpdatedBy = _tenantContext.CurrentUser ?? "SYSTEM";

            await _context.SaveChangesAsync(cancellationToken);
            return Result<TripSettlementDetailDto>.Success(MapToDetailDto(settlement));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al registrar anticipo en liquidación {Id}.", settlementId);
            return Result<TripSettlementDetailDto>.Failure("No fue posible registrar el anticipo de viaje.");
        }
    }
}
