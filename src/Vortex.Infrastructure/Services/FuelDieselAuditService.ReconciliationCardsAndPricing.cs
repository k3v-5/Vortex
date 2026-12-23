using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;

namespace Vortex.Infrastructure.Services;

public partial class FuelDieselAuditService
{
    public async Task<Result<FuelReconciliationResultDto>> ReconcileFuelWithVendorInvoiceAsync(ReconcileFuelWithVendorInvoiceRequest request, CancellationToken ct = default)
    {
        var val = await _reconcileValidator.ValidateAsync(request, ct);
        if (!val.IsValid)
        {
            return Result<FuelReconciliationResultDto>.Failure(string.Join(" ", val.Errors.Select(e => e.ErrorMessage)));
        }

        var dispensations = await _dbContext.FuelDispensations
            .Where(d => request.FuelDispensationIds.Contains(d.Id) && d.CompanyId == request.CompanyId && !d.IsDeleted)
            .ToListAsync(ct);

        if (dispensations.Count == 0)
        {
            return Result<FuelReconciliationResultDto>.Failure("No se encontraron despachos válidos para conciliar con la factura.");
        }

        var totalDispensed = dispensations.Sum(d => d.TotalAmountMxn);
        var variance = Math.Abs(totalDispensed - request.InvoiceTotalAmount);

        var policy = _tenantPolicyProvider.GetPolicy<IFuelDieselAuditPolicy>(request.CompanyId);
        var validation = policy.ValidateInvoiceReconciliation(totalDispensed, request.InvoiceTotalAmount);

        if (!validation.IsSuccess)
        {
            return Result<FuelReconciliationResultDto>.Failure(validation.Error);
        }

        foreach (var d in dispensations)
        {
            d.IsReconciledWithVendorInvoice = true;
            d.ReconciledVendorInvoiceId = request.VendorInvoiceId;
            d.ReconciledInvoiceFolio = request.VendorInvoiceFolio;
            d.Status = "CONCILIADO_CXP";
            d.UpdatedAtUtc = DateTime.UtcNow;
            d.UpdatedBy = request.ReconciledByUsername;
        }

        var voucherIds = dispensations.Select(d => d.FuelVoucherId).Distinct().ToList();
        var vouchers = await _dbContext.FuelVouchers
            .Where(v => voucherIds.Contains(v.Id) && v.CompanyId == request.CompanyId)
            .ToListAsync(ct);

        foreach (var v in vouchers)
        {
            v.Status = "CONCILIADO";
            v.UpdatedAtUtc = DateTime.UtcNow;
            v.UpdatedBy = request.ReconciledByUsername;
        }

        await _dbContext.SaveChangesAsync(ct);

        var resultDto = new FuelReconciliationResultDto(
            VendorInvoiceId: request.VendorInvoiceId,
            VendorInvoiceFolio: request.VendorInvoiceFolio,
            ReconciledDispensationsCount: dispensations.Count,
            TotalDispensedAmount: totalDispensed,
            InvoicedAmount: request.InvoiceTotalAmount,
            VarianceAmount: variance,
            IsReconciledSuccessfully: true,
            StatusSummary: $"Conciliación exitosa de {dispensations.Count} cargas con factura {request.VendorInvoiceFolio} (Diferencia: ${variance:N2} MXN)."
        );

        return Result<FuelReconciliationResultDto>.Success(resultDto);
    }

    public async Task<Result<List<ExternalFuelCardTransactionDto>>> GetExternalCardTransactionsAsync(int companyId, CancellationToken ct = default)
    {
        var entities = await _dbContext.ExternalFuelCardTransactions
            .AsNoTracking()
            .Where(t => t.CompanyId == companyId && !t.IsDeleted)
            .OrderByDescending(t => t.TransactionDateUtc)
            .ToListAsync(ct);

        var dtos = entities.Select(MapExternalCardToDto).ToList();
        return Result<List<ExternalFuelCardTransactionDto>>.Success(dtos);
    }

    public async Task<Result<int>> ImportExternalCardBatchAsync(ImportExternalCardBatchRequest request, CancellationToken ct = default)
    {
        var val = await _externalCardValidator.ValidateAsync(request, ct);
        if (!val.IsValid)
        {
            return Result<int>.Failure(string.Join(" ", val.Errors.Select(e => e.ErrorMessage)));
        }

        var count = 0;
        foreach (var item in request.Transactions)
        {
            var tx = new ExternalFuelCardTransaction
            {
                CompanyId = request.CompanyId,
                ProviderCardType = request.ProviderCardType,
                CardNumberMasked = item.CardNumberMasked,
                AuthorizationNumber = item.AuthorizationNumber,
                TransactionExternalId = item.TransactionExternalId,
                TransactionDateUtc = item.TransactionDateUtc,
                MerchantEstablishmentName = item.MerchantEstablishmentName,
                MerchantRfc = item.MerchantRfc,
                MerchantLocationCity = item.MerchantLocationCity,
                LitersPurchased = item.LitersPurchased,
                UnitPrice = item.UnitPrice,
                TotalAmountChargedMxn = item.TotalAmountChargedMxn,
                Currency = "MXN",
                AssociatedUnitTractorId = item.AssociatedUnitTractorId,
                TractorEconomicNumber = item.TractorEconomicNumber,
                IsMatchedWithLocalVoucher = false,
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = _tenantContext.CurrentUser ?? "INTEGRACION_MONEDERO"
            };

            _dbContext.ExternalFuelCardTransactions.Add(tx);
            count++;
        }

        await _dbContext.SaveChangesAsync(ct);
        return Result<int>.Success(count);
    }

    public async Task<Result<List<FuelTerminalPricingDto>>> GetTerminalPricingsAsync(int companyId, CancellationToken ct = default)
    {
        var entities = await _dbContext.FuelTerminalPricings
            .AsNoTracking()
            .Where(p => p.CompanyId == companyId && !p.IsDeleted)
            .OrderBy(p => p.TerminalZoneCode)
            .ToListAsync(ct);

        var dtos = entities.Select(MapPricingToDto).ToList();
        return Result<List<FuelTerminalPricingDto>>.Success(dtos);
    }

    public async Task<Result<FuelTerminalPricingDto>> UpdateTerminalPricingAsync(UpsertFuelPricingRequest request, CancellationToken ct = default)
    {
        var val = await _upsertPricingValidator.ValidateAsync(request, ct);
        if (!val.IsValid)
        {
            return Result<FuelTerminalPricingDto>.Failure(string.Join(" ", val.Errors.Select(e => e.ErrorMessage)));
        }

        var existingPricings = await _dbContext.FuelTerminalPricings
            .Where(p => p.CompanyId == request.CompanyId && p.TerminalZoneCode == request.TerminalZoneCode && p.IsCurrentActivePrice && !p.IsDeleted)
            .ToListAsync(ct);

        foreach (var old in existingPricings)
        {
            old.IsCurrentActivePrice = false;
            old.UpdatedAtUtc = DateTime.UtcNow;
            old.UpdatedBy = _tenantContext.CurrentUser ?? "SYSTEM";
        }

        var basePrice = request.BasePricePerLiterExTax;
        var subtotal = basePrice + (basePrice * request.IepsFiscalRate);
        var finalPrice = Math.Round(subtotal * (1m + request.IvaTaxRate), 4);

        var newPricing = new FuelTerminalPricing
        {
            CompanyId = request.CompanyId,
            TerminalZoneCode = request.TerminalZoneCode,
            TerminalZoneName = request.TerminalZoneName,
            FuelBrand = request.FuelBrand,
            BasePricePerLiterExTax = request.BasePricePerLiterExTax,
            IepsFiscalRate = request.IepsFiscalRate,
            IvaTaxRate = request.IvaTaxRate,
            FinalPumpPriceWithTax = finalPrice,
            EffectiveDateUtc = request.EffectiveDateUtc,
            IsCurrentActivePrice = true,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = _tenantContext.CurrentUser ?? "SYSTEM"
        };

        _dbContext.FuelTerminalPricings.Add(newPricing);
        await _dbContext.SaveChangesAsync(ct);

        return Result<FuelTerminalPricingDto>.Success(MapPricingToDto(newPricing));
    }
}
