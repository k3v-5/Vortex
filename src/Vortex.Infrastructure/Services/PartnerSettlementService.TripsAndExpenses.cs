using System;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;

namespace Vortex.Infrastructure.Services;

public partial class PartnerSettlementService
{
    public async Task<Result<SpecializedPartnerTripItemDto>> ExcludeTripFromSettlementAsync(ExcludeTripFromSettlementRequest request, CancellationToken cancellationToken = default)
    {
        try
        {
            var item = await _dbContext.SpecializedPartnerTripItems
                .FirstOrDefaultAsync(t => t.Id == request.TripItemId && !t.IsDeleted, cancellationToken);

            if (item == null)
                return Result<SpecializedPartnerTripItemDto>.Failure($"Partida de viaje #{request.TripItemId} no encontrada.");

            item.IsExcludedFromSettlement = true;
            item.ExcludedBy = request.ExcludedBy;
            item.ExclusionReason = request.ExclusionReason;
            item.ExcludedAtUtc = DateTime.UtcNow;
            item.UpdatedBy = request.ExcludedBy;
            item.UpdatedAtUtc = DateTime.UtcNow;

            var settlement = await _dbContext.SpecializedPartnerSettlements
                .Include(s => s.TripDetails.Where(t => !t.IsDeleted))
                .Include(s => s.DeductibleExpenses.Where(d => !d.IsDeleted))
                .FirstOrDefaultAsync(s => s.Id == item.SpecializedPartnerSettlementId, cancellationToken);

            if (settlement != null)
            {
                var activeTrips = settlement.TripDetails.Where(t => !t.IsExcludedFromSettlement).ToList();
                settlement.TotalFreightRevenue = activeTrips.Sum(t => t.FreightAmount);
                var policy = _policyProvider.GetPolicy<IPartnerSettlementPolicy>(settlement.CompanyId);
                settlement.ManagementFeeAmount = policy.CalculateManagementFee(settlement.TotalFreightRevenue);

                var totalDeductions = settlement.FuelDeductionsAmount +
                                      settlement.TollDeductionsAmount +
                                      settlement.MaintenanceDeductionsAmount +
                                      settlement.OtherExpensesAmount +
                                      settlement.ManagementFeeAmount;

                settlement.NetPayableAmount = settlement.TotalFreightRevenue - totalDeductions;
                settlement.UpdatedBy = request.ExcludedBy;
                settlement.UpdatedAtUtc = DateTime.UtcNow;
            }

            await _dbContext.SaveChangesAsync(cancellationToken);

            var dto = new SpecializedPartnerTripItemDto(
                item.Id,
                item.CompanyId,
                item.SpecializedPartnerSettlementId,
                item.TripAssignmentId,
                item.WaybillNumber,
                item.RouteName,
                item.TripCompletedDateUtc,
                item.TotalDistanceKm,
                item.FreightAmount,
                item.FuelExpenseAmount,
                item.TollExpenseAmount,
                item.OperatorWageAmount,
                item.NetContributionAmount,
                item.IsExcludedFromSettlement,
                item.ExclusionReason,
                item.ExcludedBy,
                item.ExcludedAtUtc
            );

            return Result<SpecializedPartnerTripItemDto>.Success(dto);
        }
        catch (Exception ex)
        {
            return Result<SpecializedPartnerTripItemDto>.Failure($"Error al excluir viaje de liquidación: {ex.Message}");
        }
    }

    public async Task<Result<SpecializedPartnerExpenseItemDto>> CreateDeductibleExpenseAsync(AddPartnerExpenseItemRequest request, string createdBy, CancellationToken cancellationToken = default)
    {
        try
        {
            var settlement = await _dbContext.SpecializedPartnerSettlements
                .Include(s => s.DeductibleExpenses.Where(d => !d.IsDeleted))
                .FirstOrDefaultAsync(s => s.Id == request.SettlementId && !s.IsDeleted, cancellationToken);

            if (settlement == null)
                return Result<SpecializedPartnerExpenseItemDto>.Failure($"Liquidación #{request.SettlementId} no encontrada.");

            var expense = new SpecializedPartnerExpenseItem
            {
                CompanyId = settlement.CompanyId,
                SpecializedPartnerSettlementId = settlement.Id,
                ExpenseConceptCode = request.ExpenseConceptCode,
                ConceptDescription = request.ConceptDescription,
                ExpenseAmount = request.ExpenseAmount,
                DeductionType = request.DeductionType.ToUpperInvariant(),
                ReceiptFolio = request.ReceiptFolio,
                InvoiceUuid = request.InvoiceUuid,
                IsAuthorized = true,
                Notes = request.Notes,
                CreatedBy = createdBy,
                CreatedAtUtc = DateTime.UtcNow
            };

            _dbContext.SpecializedPartnerExpenseItems.Add(expense);

            if (request.DeductionType.ToUpperInvariant() == "CARGO")
            {
                settlement.OtherExpensesAmount += request.ExpenseAmount;
                settlement.NetPayableAmount -= request.ExpenseAmount;
            }
            else
            {
                settlement.OtherExpensesAmount -= request.ExpenseAmount;
                settlement.NetPayableAmount += request.ExpenseAmount;
            }

            settlement.UpdatedBy = createdBy;
            settlement.UpdatedAtUtc = DateTime.UtcNow;

            await _dbContext.SaveChangesAsync(cancellationToken);

            var dto = new SpecializedPartnerExpenseItemDto(
                expense.Id,
                expense.CompanyId,
                expense.SpecializedPartnerSettlementId,
                expense.ExpenseConceptCode,
                expense.ConceptDescription,
                expense.ExpenseAmount,
                expense.DeductionType,
                expense.ReceiptFolio,
                expense.InvoiceUuid,
                expense.IsAuthorized,
                expense.Notes
            );

            return Result<SpecializedPartnerExpenseItemDto>.Success(dto);
        }
        catch (Exception ex)
        {
            return Result<SpecializedPartnerExpenseItemDto>.Failure($"Error al agregar deducción a liquidación: {ex.Message}");
        }
    }

    private static SpecializedPartnerSettlementDto MapToSettlementDto(SpecializedPartnerSettlement s)
    {
        return new SpecializedPartnerSettlementDto(
            s.Id,
            s.CompanyId,
            s.Folio,
            s.PartnerId,
            s.PartnerName,
            s.PartnerRfc,
            s.TractorId,
            s.TractorEconomicNumber,
            s.PeriodStartUtc,
            s.PeriodEndUtc,
            s.TotalFreightRevenue,
            s.FuelDeductionsAmount,
            s.TollDeductionsAmount,
            s.MaintenanceDeductionsAmount,
            s.OtherExpensesAmount,
            s.ManagementFeePercentage,
            s.ManagementFeeAmount,
            s.NetPayableAmount,
            s.SettlementStatus,
            s.IsAuthorized,
            s.AuthorizedBy,
            s.AuthorizedAtUtc,
            s.RejectionReason,
            s.DeauthorizedBy,
            s.DeauthorizedAtUtc,
            s.DeauthorizationReason,
            s.AuditDigestSha256,
            s.VoucherToken,
            s.TreasuryLayoutBatchId,
            s.BankDisbursementFolio,
            s.CreatedAtUtc,
            s.CreatedBy,
            s.TripDetails?.Select(t => new SpecializedPartnerTripItemDto(
                t.Id,
                t.CompanyId,
                t.SpecializedPartnerSettlementId,
                t.TripAssignmentId,
                t.WaybillNumber,
                t.RouteName,
                t.TripCompletedDateUtc,
                t.TotalDistanceKm,
                t.FreightAmount,
                t.FuelExpenseAmount,
                t.TollExpenseAmount,
                t.OperatorWageAmount,
                t.NetContributionAmount,
                t.IsExcludedFromSettlement,
                t.ExclusionReason,
                t.ExcludedBy,
                t.ExcludedAtUtc
            )).ToList(),
            s.DeductibleExpenses?.Select(d => new SpecializedPartnerExpenseItemDto(
                d.Id,
                d.CompanyId,
                d.SpecializedPartnerSettlementId,
                d.ExpenseConceptCode,
                d.ConceptDescription,
                d.ExpenseAmount,
                d.DeductionType,
                d.ReceiptFolio,
                d.InvoiceUuid,
                d.IsAuthorized,
                d.Notes
            )).ToList()
        );
    }

    private static string ComputeAuditDigest(string folio, string partnerName, decimal netAmount)
    {
        var raw = $"PARTNER-SETTLEMENT|{folio}|{partnerName}|{netAmount:F2}|{DateTime.UtcNow:yyyyMMddHHmmss}";
        return Vortex.Common.Security.AuditDigestHelper.ComputeHexUpper(raw);
    }
}
