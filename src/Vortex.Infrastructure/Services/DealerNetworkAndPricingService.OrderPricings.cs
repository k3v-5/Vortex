using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using FluentValidation;
using Vortex.Application.Features.Distribution.Dtos;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;

namespace Vortex.Infrastructure.Services;

public partial class DealerNetworkAndPricingService
{
    public async Task<List<FreightOrderPricingDto>> GetOrderPricingsAsync(int companyId, int? orderId = null, CancellationToken ct = default)
    {
        var query = _dbContext.FreightOrderPricings
            .Where(p => (companyId == 0 || p.CompanyId == companyId) && !p.IsDeleted);

        if (orderId.HasValue && orderId.Value > 0)
        {
            query = query.Where(p => p.OrderId == orderId.Value);
        }

        var list = await query.OrderByDescending(p => p.Id).ToListAsync(ct);

        return list.Select(p => new FreightOrderPricingDto(
            p.Id,
            p.CompanyId,
            p.OrderId,
            p.OrderFolio,
            p.BillingConceptId,
            p.BillingConceptCode,
            p.BillingConceptName,
            p.SubtotalMxn,
            p.VatPercentage,
            p.VatAmountMxn,
            p.RetentionVatPercentage,
            p.RetentionVatAmountMxn,
            p.TotalAmountMxn,
            p.CurrencyCode,
            p.ExchangeRate,
            p.PricingStatus,
            p.AuthorizedBy,
            p.ModificationJustification
        )).ToList();
    }

    public async Task<FreightOrderPricingDto> CreateOrderPricingAsync(int companyId, CreateFreightOrderPricingRequest request, CancellationToken ct = default)
    {
        await _pricingValidator.ValidateAndThrowAsync(request, ct);

        var policy = _policyProvider.GetPolicy<IDealerNetworkAndPricingPolicy>(companyId);

        var vatAmount = Math.Round(request.SubtotalMxn * (request.VatPercentage / 100.0m), 2);
        var retVatAmount = Math.Round(request.SubtotalMxn * (request.RetentionVatPercentage / 100.0m), 2);
        var totalAmount = Math.Round(request.SubtotalMxn + vatAmount - retVatAmount, 2);

        if (!policy.ValidatePricingCalculations(request.SubtotalMxn, request.VatPercentage, vatAmount, request.RetentionVatPercentage, retVatAmount, totalAmount))
        {
            throw new InvalidOperationException("El cálculo financiero de IVA y Retención de Flete 4% no es conforme a la política impositiva activa.");
        }

        var pricing = new FreightOrderPricing
        {
            CompanyId = companyId,
            OrderId = request.OrderId,
            OrderFolio = request.OrderFolio.Trim().ToUpperInvariant(),
            BillingConceptId = request.BillingConceptId,
            BillingConceptCode = request.BillingConceptCode.Trim(),
            BillingConceptName = request.BillingConceptName.Trim(),
            SubtotalMxn = request.SubtotalMxn,
            VatPercentage = request.VatPercentage,
            VatAmountMxn = vatAmount,
            RetentionVatPercentage = request.RetentionVatPercentage,
            RetentionVatAmountMxn = retVatAmount,
            TotalAmountMxn = totalAmount,
            CurrencyCode = string.IsNullOrWhiteSpace(request.CurrencyCode) ? "MXN" : request.CurrencyCode.ToUpperInvariant(),
            ExchangeRate = request.ExchangeRate > 0 ? request.ExchangeRate : 1.00m,
            PricingStatus = "ACTIVO",
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "BILLING_SPECIALIST"
        };

        _dbContext.FreightOrderPricings.Add(pricing);
        await _dbContext.SaveChangesAsync(ct);

        return new FreightOrderPricingDto(
            pricing.Id,
            pricing.CompanyId,
            pricing.OrderId,
            pricing.OrderFolio,
            pricing.BillingConceptId,
            pricing.BillingConceptCode,
            pricing.BillingConceptName,
            pricing.SubtotalMxn,
            pricing.VatPercentage,
            pricing.VatAmountMxn,
            pricing.RetentionVatPercentage,
            pricing.RetentionVatAmountMxn,
            pricing.TotalAmountMxn,
            pricing.CurrencyCode,
            pricing.ExchangeRate,
            pricing.PricingStatus,
            pricing.AuthorizedBy,
            pricing.ModificationJustification
        );
    }

    public async Task<FreightOrderPricingDto> ModifyOrderPricingAsync(int companyId, ModifyFreightOrderPricingRequest request, CancellationToken ct = default)
    {
        await _modifyPricingValidator.ValidateAndThrowAsync(request, ct);

        var pricing = await _dbContext.FreightOrderPricings
            .FirstOrDefaultAsync(p => p.Id == request.Id && (companyId == 0 || p.CompanyId == companyId) && !p.IsDeleted, ct)
            ?? throw new KeyNotFoundException($"No se encontró el registro de importe de pedido con ID {request.Id}.");

        var policy = _policyProvider.GetPolicy<IDealerNetworkAndPricingPolicy>(companyId);

        var requiresAuth = policy.RequiresFormalAuthorizationForModification(pricing.SubtotalMxn, request.NewSubtotalMxn);
        if (requiresAuth && string.IsNullOrWhiteSpace(request.AuthorizedBy))
        {
            throw new InvalidOperationException("La variación de importe excede el umbral permitido y requiere autorización formal mancomunada.");
        }

        var oldSubtotal = pricing.SubtotalMxn;
        var oldTotal = pricing.TotalAmountMxn;

        var vatAmount = Math.Round(request.NewSubtotalMxn * (request.NewVatPercentage / 100.0m), 2);
        var retVatAmount = Math.Round(request.NewSubtotalMxn * (request.NewRetentionVatPercentage / 100.0m), 2);
        var newTotal = Math.Round(request.NewSubtotalMxn + vatAmount - retVatAmount, 2);

        var versionCount = await _dbContext.FreightOrderPricingHistories
            .CountAsync(h => h.FreightOrderPricingId == pricing.Id, ct);

        var history = new FreightOrderPricingHistory
        {
            CompanyId = companyId,
            FreightOrderPricingId = pricing.Id,
            OrderId = pricing.OrderId,
            ModificationVersion = versionCount + 1,
            OldSubtotalMxn = oldSubtotal,
            NewSubtotalMxn = request.NewSubtotalMxn,
            OldTotalAmountMxn = oldTotal,
            NewTotalAmountMxn = newTotal,
            ChangedBy = request.AuthorizedBy.Trim(),
            ChangeDateUtc = DateTime.UtcNow,
            ReasonForChange = request.ModificationJustification.Trim(),
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = request.AuthorizedBy.Trim()
        };

        _dbContext.FreightOrderPricingHistories.Add(history);

        pricing.SubtotalMxn = request.NewSubtotalMxn;
        pricing.VatPercentage = request.NewVatPercentage;
        pricing.VatAmountMxn = vatAmount;
        pricing.RetentionVatPercentage = request.NewRetentionVatPercentage;
        pricing.RetentionVatAmountMxn = retVatAmount;
        pricing.TotalAmountMxn = newTotal;
        pricing.PricingStatus = "MODIFICADO";
        pricing.AuthorizedBy = request.AuthorizedBy.Trim();
        pricing.ModificationJustification = request.ModificationJustification.Trim();
        pricing.UpdatedAtUtc = DateTime.UtcNow;
        pricing.UpdatedBy = request.AuthorizedBy.Trim();

        await _dbContext.SaveChangesAsync(ct);

        return new FreightOrderPricingDto(
            pricing.Id,
            pricing.CompanyId,
            pricing.OrderId,
            pricing.OrderFolio,
            pricing.BillingConceptId,
            pricing.BillingConceptCode,
            pricing.BillingConceptName,
            pricing.SubtotalMxn,
            pricing.VatPercentage,
            pricing.VatAmountMxn,
            pricing.RetentionVatPercentage,
            pricing.RetentionVatAmountMxn,
            pricing.TotalAmountMxn,
            pricing.CurrencyCode,
            pricing.ExchangeRate,
            pricing.PricingStatus,
            pricing.AuthorizedBy,
            pricing.ModificationJustification
        );
    }

    public async Task<List<FreightOrderPricingHistoryDto>> GetPricingHistoriesAsync(int companyId, int orderId, CancellationToken ct = default)
    {
        var list = await _dbContext.FreightOrderPricingHistories
            .Where(h => (companyId == 0 || h.CompanyId == companyId) && h.OrderId == orderId && !h.IsDeleted)
            .OrderByDescending(h => h.ModificationVersion)
            .ToListAsync(ct);

        return list.Select(h => new FreightOrderPricingHistoryDto(
            h.Id,
            h.CompanyId,
            h.FreightOrderPricingId,
            h.OrderId,
            h.ModificationVersion,
            h.OldSubtotalMxn,
            h.NewSubtotalMxn,
            h.OldTotalAmountMxn,
            h.NewTotalAmountMxn,
            h.ChangedBy,
            h.ChangeDateUtc,
            h.ReasonForChange
        )).ToList();
    }
}
