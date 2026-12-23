using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Features.VendorAccountsPayableMatching.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;

namespace Vortex.Infrastructure.Services
{
    public partial class VendorAccountsPayableMatchingService
    {
        public async Task<Result<VendorPayableTripAssociationDto>> LinkTripAsync(
            int companyId,
            LinkTripToInvoiceRequest request,
            string username,
            CancellationToken ct = default)
        {
            var invoice = await _dbContext.VendorPayableInvoices
                .FirstOrDefaultAsync(i => i.Id == request.InvoiceId && (companyId == 0 || i.CompanyId == companyId), ct);

            if (invoice == null)
            {
                return Result<VendorPayableTripAssociationDto>.Failure($"Factura con ID {request.InvoiceId} no encontrada.");
            }

            var association = new VendorPayableTripAssociation
            {
                CompanyId = companyId,
                VendorPayableInvoiceId = request.InvoiceId,
                TripId = request.TripId,
                TripFolio = request.TripFolio.Trim(),
                OperatorName = request.OperatorName,
                TractorUnitCode = request.TractorUnitCode,
                AllocatedAmount = request.AllocatedAmount,
                Currency = request.Currency ?? "MXN",
                AssociationType = request.AssociationType ?? "FREIGHT",
                Status = "LINKED",
                ValidatedBy = username,
                ValidatedAtUtc = DateTime.UtcNow,
                CreatedBy = username,
                CreatedAtUtc = DateTime.UtcNow
            };

            _dbContext.VendorPayableTripAssociations.Add(association);
            await _dbContext.SaveChangesAsync(ct);

            var dto = new VendorPayableTripAssociationDto(
                association.Id,
                association.CompanyId,
                association.VendorPayableInvoiceId,
                association.TripId,
                association.TripFolio,
                association.OperatorName,
                association.TractorUnitCode,
                association.AllocatedAmount,
                association.Currency,
                association.AssociationType,
                association.Status,
                association.ValidatedBy,
                association.ValidatedAtUtc,
                association.ValidationNotes
            );

            return Result<VendorPayableTripAssociationDto>.Success(dto);
        }

        public async Task<Result<VendorPayablePurchaseOrderMatchDto>> MatchPurchaseOrderAsync(
            int companyId,
            MatchPurchaseOrderRequest request,
            string username,
            CancellationToken ct = default)
        {
            var invoice = await _dbContext.VendorPayableInvoices
                .FirstOrDefaultAsync(i => i.Id == request.InvoiceId && (companyId == 0 || i.CompanyId == companyId), ct);

            if (invoice == null)
            {
                return Result<VendorPayablePurchaseOrderMatchDto>.Failure($"Factura con ID {request.InvoiceId} no encontrada.");
            }

            var policy = _policyProvider.GetPolicy<IVendorPayableMatchingPolicy>(companyId);
            var maxTolerance = policy.GetMaxPriceTolerancePercentage(companyId);

            var variance = Math.Abs(invoice.TotalAmount - request.MatchedAmount);
            var tolerancePct = invoice.TotalAmount > 0 ? (variance / invoice.TotalAmount) * 100m : 0m;

            string matchStatus;
            if (variance == 0)
            {
                matchStatus = "EXACT_MATCH";
            }
            else if (tolerancePct <= maxTolerance)
            {
                matchStatus = "WITHIN_TOLERANCE";
            }
            else
            {
                matchStatus = "DISCREPANCY_FLAGGED";
            }

            var match = new VendorPayablePurchaseOrderMatch
            {
                CompanyId = companyId,
                VendorPayableInvoiceId = request.InvoiceId,
                PurchaseOrderId = request.PurchaseOrderId,
                PurchaseOrderFolio = request.PurchaseOrderFolio.Trim(),
                WarehouseReceptionId = request.WarehouseReceptionId,
                WarehouseReceptionFolio = request.WarehouseReceptionFolio?.Trim(),
                MatchedAmount = request.MatchedAmount,
                VarianceAmount = variance,
                TolerancePercentage = tolerancePct,
                MatchStatus = matchStatus,
                DiscrepancyReason = matchStatus == "DISCREPANCY_FLAGGED" ? $"Varianza de {tolerancePct:N2}% supera tolerancia máxima de {maxTolerance}%" : null,
                AuthorizedBy = username,
                AuthorizedAtUtc = DateTime.UtcNow,
                CreatedBy = username,
                CreatedAtUtc = DateTime.UtcNow
            };

            _dbContext.VendorPayablePurchaseOrderMatches.Add(match);
            await _dbContext.SaveChangesAsync(ct);

            var dto = new VendorPayablePurchaseOrderMatchDto(
                match.Id,
                match.CompanyId,
                match.VendorPayableInvoiceId,
                match.PurchaseOrderId,
                match.PurchaseOrderFolio,
                match.WarehouseReceptionId,
                match.WarehouseReceptionFolio,
                match.MatchedAmount,
                match.VarianceAmount,
                match.TolerancePercentage,
                match.MatchStatus,
                match.DiscrepancyReason,
                match.AuthorizedBy,
                match.AuthorizedAtUtc
            );

            return Result<VendorPayablePurchaseOrderMatchDto>.Success(dto);
        }

        public async Task<Result<VendorPayablePaymentApplicationDto>> ApplyPaymentAsync(
            int companyId,
            ApplyPaymentToInvoiceRequest request,
            string username,
            CancellationToken ct = default)
        {
            var invoice = await _dbContext.VendorPayableInvoices
                .FirstOrDefaultAsync(i => i.Id == request.InvoiceId && (companyId == 0 || i.CompanyId == companyId), ct);

            if (invoice == null)
            {
                return Result<VendorPayablePaymentApplicationDto>.Failure($"Factura con ID {request.InvoiceId} no encontrada.");
            }

            var policy = _policyProvider.GetPolicy<IVendorPayableMatchingPolicy>(companyId);
            var validation = policy.ValidatePaymentApplication(companyId, invoice.CurrentBalance, request.AppliedAmount);
            if (!validation.IsAllowed)
            {
                return Result<VendorPayablePaymentApplicationDto>.Failure(validation.Message);
            }

            var exchangeRate = request.ExchangeRate > 0 ? request.ExchangeRate : 1.0m;
            var appliedMxn = request.AppliedAmount * exchangeRate;

            var payment = new VendorPayablePaymentApplication
            {
                CompanyId = companyId,
                VendorPayableInvoiceId = request.InvoiceId,
                DisbursementAccountId = request.DisbursementAccountId,
                PaymentReference = request.PaymentReference.Trim(),
                PaymentDate = request.PaymentDate,
                AppliedAmount = request.AppliedAmount,
                ExchangeRate = exchangeRate,
                AppliedAmountMxn = appliedMxn,
                PaymentType = request.PaymentType ?? "TRANSFER",
                TreasuryTransactionFolio = request.TreasuryTransactionFolio,
                Status = "APPLIED",
                AppliedBy = username,
                Notes = request.Notes,
                CreatedBy = username,
                CreatedAtUtc = DateTime.UtcNow
            };

            invoice.PaidAmount += request.AppliedAmount;
            invoice.CurrentBalance = Math.Max(0m, invoice.CurrentBalance - request.AppliedAmount);
            invoice.Status = invoice.CurrentBalance == 0 ? "PAID" : "PARTIALLY_PAID";
            invoice.PaymentDate = request.PaymentDate;
            invoice.UpdatedAtUtc = DateTime.UtcNow;
            invoice.UpdatedBy = username;

            _dbContext.VendorPayablePaymentApplications.Add(payment);
            await _dbContext.SaveChangesAsync(ct);

            var dto = new VendorPayablePaymentApplicationDto(
                payment.Id,
                payment.CompanyId,
                payment.VendorPayableInvoiceId,
                payment.DisbursementAccountId,
                payment.PaymentReference,
                payment.PaymentDate,
                payment.AppliedAmount,
                payment.ExchangeRate,
                payment.AppliedAmountMxn,
                payment.PaymentType,
                payment.BankLayoutId,
                payment.TreasuryTransactionFolio,
                payment.PaymentComplementUuid,
                payment.Status,
                payment.AppliedBy,
                payment.Notes
            );

            return Result<VendorPayablePaymentApplicationDto>.Success(dto);
        }
    }
}
