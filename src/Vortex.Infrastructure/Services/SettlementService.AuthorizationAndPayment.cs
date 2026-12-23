using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Features.Settlement.DTOs;
using Vortex.Common.Results;
using Vortex.Domain.Policies;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Vortex.Infrastructure.Services;

public partial class SettlementService
{
    public async Task<Result<TripSettlementDetailDto>> AuthorizeSettlementAsync(
        int settlementId,
        AuthorizeSettlementRequest request,
        CancellationToken cancellationToken = default)
    {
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
                return Result<TripSettlementDetailDto>.Failure($"La liquidación no se encuentra en estado autorizable (Estatus actual: {settlement.Status}).");
            }

            var policy = _policyProvider.GetPolicy<ITripSettlementPolicy>(settlement.CompanyId);
            var expenseCompliance = policy.ValidateExpensesCompliance(settlement.Expenses);
            if (!expenseCompliance.IsFullyCompliant)
            {
                var blockFlag = await _context.TenantBusinessRules
                    .AsNoTracking()
                    .Where(r => r.CompanyId == settlement.CompanyId && !r.IsDeleted && r.IsActive && r.RuleKey == "Settlement.BlockAuthOnNonCompliantExpenses")
                    .Select(r => r.RuleValue)
                    .FirstOrDefaultAsync(cancellationToken);

                if (string.Equals(blockFlag, "true", StringComparison.OrdinalIgnoreCase))
                {
                    return Result<TripSettlementDetailDto>.Failure(
                        $"Liquidación bloqueada por política de comprobación de gastos/casetas/diésel: {string.Join("; ", expenseCompliance.Issues)}",
                        "SETTLEMENT_COMPLIANCE_BLOCKED");
                }

                settlement.Comments = string.IsNullOrWhiteSpace(settlement.Comments)
                    ? $"[Alerta Auditoría Gastos] {string.Join("; ", expenseCompliance.Issues)}"
                    : $"{settlement.Comments} | [Alerta Auditoría Gastos] {string.Join("; ", expenseCompliance.Issues)}";
            }

            settlement.Status = "AUTORIZADA";
            if (!string.IsNullOrWhiteSpace(request.BankDepositReference))
            {
                settlement.BankDepositReference = request.BankDepositReference;
            }
            if (!string.IsNullOrWhiteSpace(request.Comments))
            {
                settlement.Comments = string.IsNullOrWhiteSpace(settlement.Comments)
                    ? request.Comments
                    : $"{settlement.Comments} | {request.Comments}";
            }

            settlement.UpdatedAtUtc = DateTime.UtcNow;
            settlement.UpdatedBy = _tenantContext.CurrentUser ?? "SUPERVISOR";

            await _context.SaveChangesAsync(cancellationToken);
            _logger.LogInformation("Liquidación {Folio} autorizada con éxito por {User}.", settlement.Folio, settlement.UpdatedBy);
            return Result<TripSettlementDetailDto>.Success(MapToDetailDto(settlement));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al autorizar la liquidación {Id}.", settlementId);
            return Result<TripSettlementDetailDto>.Failure("No fue posible autorizar la liquidación.");
        }
    }

    public async Task<Result<TripSettlementDetailDto>> PaySettlementAsync(
        int settlementId,
        string bankDepositReference,
        CancellationToken cancellationToken = default)
    {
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

            if (settlement.Status != "AUTORIZADA")
            {
                return Result<TripSettlementDetailDto>.Failure($"Solo es posible dispersar el pago en liquidaciones autorizadas (Estatus actual: {settlement.Status}).");
            }

            settlement.Status = "PAGADA";
            settlement.BankDepositReference = bankDepositReference;
            settlement.PaidAtUtc = DateTime.UtcNow;
            settlement.PaidBy = _tenantContext.CurrentUser ?? "TESORERIA";
            settlement.UpdatedAtUtc = DateTime.UtcNow;
            settlement.UpdatedBy = _tenantContext.CurrentUser ?? "TESORERIA";

            await _context.SaveChangesAsync(cancellationToken);
            _logger.LogInformation("Liquidación {Folio} pagada con éxito. Ref: {Ref}.", settlement.Folio, bankDepositReference);
            return Result<TripSettlementDetailDto>.Success(MapToDetailDto(settlement));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al pagar liquidación {Id}.", settlementId);
            return Result<TripSettlementDetailDto>.Failure("No fue posible registrar el pago de la liquidación.");
        }
    }
}
