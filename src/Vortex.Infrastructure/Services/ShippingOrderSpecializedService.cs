using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Vortex.Application.Features.ShippingOrdersSpecialized;
using Vortex.Application.Features.ShippingOrdersSpecialized.Dtos;
using Vortex.Application.Tenancy;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;

namespace Vortex.Infrastructure.Services;

public partial class ShippingOrderSpecializedService : IShippingOrderSpecializedService
{
    private readonly VortexDbContext _dbContext;
    private readonly ITenantPolicyProvider _policyProvider;
    private readonly ILogger<ShippingOrderSpecializedService> _logger;

    public ShippingOrderSpecializedService(
        VortexDbContext dbContext,
        ITenantPolicyProvider policyProvider,
        ILogger<ShippingOrderSpecializedService> logger)
    {
        _dbContext = dbContext;
        _policyProvider = policyProvider;
        _logger = logger;
    }

    public async Task<List<ShippingOrderPricingItemDto>> GetOrderPricingItemsAsync(int companyId, int shippingOrderId, CancellationToken ct = default)
    {

        var query = _dbContext.ShippingOrderPricingItems
            .AsNoTracking()
            .Where(p => p.CompanyId == companyId);

        if (shippingOrderId > 0)
        {
            query = query.Where(p => p.ShippingOrderId == shippingOrderId);
        }

        var items = await query.OrderBy(p => p.Id).ToListAsync(ct);

        return items.Select(p => new ShippingOrderPricingItemDto(
            p.Id,
            p.CompanyId,
            p.ShippingOrderId,
            p.OrderFolio,
            p.ChargeConceptId,
            p.ChargeConceptCode,
            p.ChargeConceptDescription,
            p.Subtotal,
            p.TaxIva,
            p.TaxIvaPercentage,
            p.TaxRetIva,
            p.TaxRetIvaPercentage,
            p.TotalAmount,
            p.Currency,
            p.ExchangeRate,
            p.PricingStatus,
            p.ModificationReason,
            p.IsSpecialB1Tariff,
            p.CreatedAtUtc
        )).ToList();
    }

    public async Task<List<ShippingOrderPricingHistoryDto>> GetPricingHistoryAsync(int companyId, int shippingOrderId, CancellationToken ct = default)
    {

        var query = _dbContext.ShippingOrderPricingHistories
            .AsNoTracking()
            .Where(h => h.CompanyId == companyId);

        if (shippingOrderId > 0)
        {
            query = query.Where(h => h.ShippingOrderId == shippingOrderId);
        }

        var list = await query.OrderByDescending(h => h.AuthorizationDateUtc).ToListAsync(ct);

        return list.Select(h => new ShippingOrderPricingHistoryDto(
            h.Id,
            h.CompanyId,
            h.ShippingOrderId,
            h.PricingItemId,
            h.PreviousSubtotal,
            h.NewSubtotal,
            h.PreviousTotal,
            h.NewTotal,
            h.DeltaAmount,
            h.ChangeReason,
            h.AuthorizedBy,
            h.AuthorizationDateUtc,
            h.AuthorizationStatus
        )).ToList();
    }

    public async Task<ShippingOrderPricingItemDto> UpdateOrderPricingAsync(int companyId, UpdateOrderPricingRequest request, CancellationToken ct = default)
    {
        var policy = _policyProvider.GetPolicy<IShippingOrderPricingPolicy>(companyId);

        var existingItem = await _dbContext.ShippingOrderPricingItems
            .FirstOrDefaultAsync(p => p.CompanyId == companyId && p.ShippingOrderId == request.ShippingOrderId && p.ChargeConceptCode == request.ChargeConceptCode, ct);

        decimal ivaAmount = Math.Round(request.NewSubtotal * (request.TaxIvaPercentage / 100.0m), 2);
        decimal retIvaAmount = Math.Round(request.NewSubtotal * (request.TaxRetIvaPercentage / 100.0m), 2);
        decimal newTotal = request.NewSubtotal + ivaAmount - retIvaAmount;

        decimal previousSubtotal = 0m;
        decimal previousTotal = 0m;

        if (existingItem != null)
        {
            previousSubtotal = existingItem.Subtotal;
            previousTotal = existingItem.TotalAmount;

            if (previousTotal > 0)
            {
                var variance = Math.Abs(newTotal - previousTotal) / previousTotal * 100.0m;
                if (variance > policy.MaximumAllowedPriceVariancePercentage)
                {
                    _logger.LogWarning("Variación de tarifa de {Variance:F2}% supera el umbral de política {Max:F2}% para empresa {CompanyId}",
                        variance, policy.MaximumAllowedPriceVariancePercentage, companyId);
                }
            }

            existingItem.Subtotal = request.NewSubtotal;
            existingItem.TaxIva = ivaAmount;
            existingItem.TaxIvaPercentage = request.TaxIvaPercentage;
            existingItem.TaxRetIva = retIvaAmount;
            existingItem.TaxRetIvaPercentage = request.TaxRetIvaPercentage;
            existingItem.TotalAmount = newTotal;
            existingItem.Currency = request.Currency;
            existingItem.ModificationReason = request.ModificationReason;
            existingItem.IsSpecialB1Tariff = request.IsSpecialB1Tariff;
            existingItem.PricingStatus = "MODIFIED";
            existingItem.UpdatedAtUtc = DateTime.UtcNow;
            existingItem.UpdatedBy = request.AuthorizedBy;
        }
        else
        {
            existingItem = new ShippingOrderPricingItem
            {
                CompanyId = companyId,
                ShippingOrderId = request.ShippingOrderId,
                OrderFolio = request.OrderFolio,
                ChargeConceptId = request.ChargeConceptId,
                ChargeConceptCode = request.ChargeConceptCode,
                ChargeConceptDescription = request.ChargeConceptDescription,
                Subtotal = request.NewSubtotal,
                TaxIva = ivaAmount,
                TaxIvaPercentage = request.TaxIvaPercentage,
                TaxRetIva = retIvaAmount,
                TaxRetIvaPercentage = request.TaxRetIvaPercentage,
                TotalAmount = newTotal,
                Currency = request.Currency,
                ExchangeRate = 1.0m,
                PricingStatus = "ACTIVE",
                ModificationReason = request.ModificationReason,
                IsSpecialB1Tariff = request.IsSpecialB1Tariff,
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = request.AuthorizedBy
            };
            _dbContext.ShippingOrderPricingItems.Add(existingItem);
        }

        var history = new ShippingOrderPricingHistory
        {
            CompanyId = companyId,
            ShippingOrderId = request.ShippingOrderId,
            PricingItemId = existingItem.Id,
            PreviousSubtotal = previousSubtotal,
            NewSubtotal = request.NewSubtotal,
            PreviousTotal = previousTotal,
            NewTotal = newTotal,
            DeltaAmount = newTotal - previousTotal,
            ChangeReason = request.ModificationReason,
            AuthorizedBy = request.AuthorizedBy,
            AuthorizationDateUtc = DateTime.UtcNow,
            AuthorizationStatus = "APPROVED",
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = request.AuthorizedBy
        };
        _dbContext.ShippingOrderPricingHistories.Add(history);

        await _dbContext.SaveChangesAsync(ct);

        return new ShippingOrderPricingItemDto(
            existingItem.Id,
            existingItem.CompanyId,
            existingItem.ShippingOrderId,
            existingItem.OrderFolio,
            existingItem.ChargeConceptId,
            existingItem.ChargeConceptCode,
            existingItem.ChargeConceptDescription,
            existingItem.Subtotal,
            existingItem.TaxIva,
            existingItem.TaxIvaPercentage,
            existingItem.TaxRetIva,
            existingItem.TaxRetIvaPercentage,
            existingItem.TotalAmount,
            existingItem.Currency,
            existingItem.ExchangeRate,
            existingItem.PricingStatus,
            existingItem.ModificationReason,
            existingItem.IsSpecialB1Tariff,
            existingItem.CreatedAtUtc
        );
    }

    public async Task<List<PendingInvoicingOrderSummaryDto>> GetOrdersPendingInvoicingAsync(int companyId, string? search = null, CancellationToken ct = default)
    {

        var pricingQuery = _dbContext.ShippingOrderPricingItems
            .AsNoTracking()
            .Where(p => p.CompanyId == companyId && p.PricingStatus != "BILLED");

        var orders = await pricingQuery
            .GroupBy(p => new { p.ShippingOrderId, p.OrderFolio })
            .Select(g => new
            {
                ShippingOrderId = g.Key.ShippingOrderId,
                OrderFolio = g.Key.OrderFolio,
                TotalAmount = g.Sum(x => x.TotalAmount),
                Currency = g.First().Currency,
                ItemsCount = g.Count(),
                HasSpecialB1 = g.Any(x => x.IsSpecialB1Tariff)
            })
            .ToListAsync(ct);

        var result = new List<PendingInvoicingOrderSummaryDto>();

        foreach (var ord in orders)
        {
            int prodCount = await _dbContext.ShippingOrderSpecializedProducts
                .CountAsync(p => p.CompanyId == companyId && p.ShippingOrderId == ord.ShippingOrderId, ct);

            result.Add(new PendingInvoicingOrderSummaryDto(
                ord.ShippingOrderId,
                ord.OrderFolio,
                1000 + ord.ShippingOrderId,
                $"Cliente Industrial Norte {ord.ShippingOrderId}",
                $"CIN{ord.ShippingOrderId:000000}H99",
                "Monterrey - Nuevo Laredo Corredor Industrial",
                DateTime.UtcNow.AddDays(-2),
                ord.TotalAmount,
                ord.Currency,
                ord.ItemsCount,
                prodCount,
                "DELIVERED_PENDING_INVOICE",
                ord.HasSpecialB1
            ));
        }

        if (!string.IsNullOrWhiteSpace(search))
        {
            var s = search.ToLower();
            result = result.Where(r => r.OrderFolio.ToLower().Contains(s) || r.CustomerName.ToLower().Contains(s) || r.CustomerRfc.ToLower().Contains(s)).ToList();
        }

        return result;
    }

    public async Task<ShippingOrderPricingKpiSummaryDto> GetPricingKpiSummaryAsync(int companyId, CancellationToken ct = default)
    {

        var pricing = await _dbContext.ShippingOrderPricingItems
            .AsNoTracking()
            .Where(p => p.CompanyId == companyId)
            .ToListAsync(ct);

        var products = await _dbContext.ShippingOrderSpecializedProducts
            .AsNoTracking()
            .Where(p => p.CompanyId == companyId)
            .ToListAsync(ct);

        decimal totalPending = pricing.Where(p => p.PricingStatus != "BILLED").Sum(p => p.TotalAmount);
        int pendingOrders = pricing.Where(p => p.PricingStatus != "BILLED").Select(p => p.ShippingOrderId).Distinct().Count();
        int cofeprisCount = products.Count(p => p.CargoSector == "COFEPRIS");
        int interCount = products.Count(p => p.CargoSector == "INTERNATIONAL");
        int tankerCount = products.Count(p => p.CargoSector == "CHEMICAL_TANKER");
        int modifiedCount = pricing.Count(p => p.PricingStatus == "MODIFIED");

        return new ShippingOrderPricingKpiSummaryDto(
            totalPending,
            pendingOrders,
            cofeprisCount,
            interCount,
            tankerCount,
            modifiedCount
        );
    }
}
