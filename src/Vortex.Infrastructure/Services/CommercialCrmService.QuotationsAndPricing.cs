using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Common.Results;
using Vortex.Application.Features.CommercialCrm.Dtos;
using Vortex.Application.Tenancy;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Microsoft.EntityFrameworkCore;

namespace Vortex.Infrastructure.Services;

public partial class CommercialCrmService
{
    public async Task<Result<SimulatedPricingResult>> CalculateFreightPricingAsync(int companyId, SimulateFreightPricingRequest request, CancellationToken ct = default)
    {
        var policy = _tenantPolicyProvider.GetPolicy<ICommercialCrmPolicy>(companyId);

        decimal minMargin = policy.CalculateMinimumAcceptableMargin(request.DistanceKm, request.IsHazMat, request.IsRefrigerated, request.RequiresCofepris);
        decimal chosenMargin = Math.Max(minMargin, request.TargetMarginPercentage);

        decimal dieselCost = request.DistanceKm * 18.50m;
        decimal tollsCost = request.DistanceKm * 5.80m;
        decimal baseCost = dieselCost + tollsCost + 2500m;

        if (request.VehicleConfiguration.Contains("Full")) baseCost *= 1.35m;
        if (request.IsHazMat) baseCost *= 1.20m;
        if (request.IsRefrigerated) baseCost *= 1.15m;

        decimal recommendedFreight = Math.Round(baseCost / (1m - (chosenMargin / 100m)), 2);
        decimal minFreight = request.DistanceKm * policy.MinimumFreightRatePerKm;
        recommendedFreight = Math.Max(recommendedFreight, minFreight);

        decimal projectedMarginAmount = recommendedFreight - baseCost;
        decimal subtotal = recommendedFreight;
        decimal vat = Math.Round(subtotal * 0.16m, 2);
        decimal vatRet = Math.Round(subtotal * 0.04m, 2);
        decimal total = subtotal + vat - vatRet;

        bool requiresApproval = policy.RequiresExecutivePricingApproval(total, chosenMargin);

        return Result<SimulatedPricingResult>.Success(new SimulatedPricingResult(
            RecommendedFreightCharge: recommendedFreight,
            EstimatedDieselCost: Math.Round(dieselCost, 2),
            EstimatedTollsCost: Math.Round(tollsCost, 2),
            MinimumAcceptableMarginPercentage: minMargin,
            ProjectedMarginAmount: Math.Round(projectedMarginAmount, 2),
            Subtotal: subtotal,
            VatTax: vat,
            VatRetention: vatRet,
            TotalMxn: total,
            RequiresExecutiveApproval: requiresApproval
        ));
    }

    public async Task<PagedResult<CommercialFreightQuotationDto>> GetQuotationsPagedAsync(int companyId, int page, int pageSize, string? status, string? searchTerm, CancellationToken ct = default)
    {

        var query = _dbContext.CommercialFreightQuotations.AsNoTracking().Where(q => q.CompanyId == companyId);

        if (!string.IsNullOrWhiteSpace(status))
        {
            query = query.Where(q => q.QuotationStatus == status);
        }

        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            var term = searchTerm.Trim().ToLower();
            query = query.Where(q => q.FolioNumber.ToLower().Contains(term) ||
                                     q.OriginCity.ToLower().Contains(term) ||
                                     q.DestinationCity.ToLower().Contains(term));
        }

        int total = await query.CountAsync(ct);

        var items = await query.OrderByDescending(q => q.QuotationDate)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(q => new CommercialFreightQuotationDto(
                q.Id,
                q.CompanyId,
                q.FolioNumber,
                q.CrmCompanyAccountId,
                "Cliente",
                q.ExecutiveId,
                null,
                q.QuotationDate,
                q.ExpirationDate,
                q.OriginCity,
                q.DestinationCity,
                q.DistanceKm,
                q.VehicleConfiguration,
                q.IsHazMat,
                q.IsRefrigerated,
                q.RequiresCofepris,
                q.BaseFreightCharge,
                q.EstimatedDieselCost,
                q.EstimatedTollsCost,
                q.SpecialChargesAmount,
                q.MarginPercentage,
                q.SubtotalAmount,
                q.VatTaxAmount,
                q.VatRetentionAmount,
                q.TotalAmount,
                q.CurrencyCode,
                q.QuotationStatus,
                q.AuthorizedBy,
                q.AuthorizedAtUtc,
                q.LegalTermsConditions,
                q.AuditTokenHash,
                new List<CommercialQuotationItemDto>()
            )).ToListAsync(ct);

        return PagedResult<CommercialFreightQuotationDto>.Create(items, total, page, pageSize);
    }

    public async Task<Result<CommercialFreightQuotationDto>> GetQuotationByIdAsync(int companyId, int id, CancellationToken ct = default)
    {
        var q = await _dbContext.CommercialFreightQuotations.AsNoTracking().FirstOrDefaultAsync(x => x.CompanyId == companyId && x.Id == id, ct);
        if (q == null) return Result<CommercialFreightQuotationDto>.Failure("Cotización no encontrada.");

        var items = await _dbContext.CommercialQuotationItems.AsNoTracking()
            .Where(i => i.CompanyId == companyId && i.CommercialFreightQuotationId == id)
            .Select(i => new CommercialQuotationItemDto(
                i.Id,
                i.CommercialFreightQuotationId,
                i.ItemCode,
                i.Description,
                i.Quantity,
                i.UnitOfMeasure,
                i.UnitPrice,
                i.TotalLineAmount,
                i.IsTaxable
            )).ToListAsync(ct);

        return Result<CommercialFreightQuotationDto>.Success(new CommercialFreightQuotationDto(
            q.Id,
            q.CompanyId,
            q.FolioNumber,
            q.CrmCompanyAccountId,
            "Cuenta Comercial",
            q.ExecutiveId,
            null,
            q.QuotationDate,
            q.ExpirationDate,
            q.OriginCity,
            q.DestinationCity,
            q.DistanceKm,
            q.VehicleConfiguration,
            q.IsHazMat,
            q.IsRefrigerated,
            q.RequiresCofepris,
            q.BaseFreightCharge,
            q.EstimatedDieselCost,
            q.EstimatedTollsCost,
            q.SpecialChargesAmount,
            q.MarginPercentage,
            q.SubtotalAmount,
            q.VatTaxAmount,
            q.VatRetentionAmount,
            q.TotalAmount,
            q.CurrencyCode,
            q.QuotationStatus,
            q.AuthorizedBy,
            q.AuthorizedAtUtc,
            q.LegalTermsConditions,
            q.AuditTokenHash,
            items
        ));
    }

    public async Task<Result<CommercialFreightQuotationDto>> CreateQuotationAsync(int companyId, CreateFreightQuotationRequest request, string user, CancellationToken ct = default)
    {
        var policy = _tenantPolicyProvider.GetPolicy<ICommercialCrmPolicy>(companyId);

        decimal subtotal = request.BaseFreightCharge + request.SpecialChargesAmount;
        decimal vat = Math.Round(subtotal * 0.16m, 2);
        decimal vatRet = Math.Round(subtotal * 0.04m, 2);
        decimal total = subtotal + vat - vatRet;

        string folio = $"COT-{DateTime.UtcNow.Year}-{Random.Shared.Next(10000, 99999)}";
        string token = ComputeTokenHash($"{folio}:{request.CrmCompanyAccountId}:{total:F2}");

        bool needsApproval = policy.RequiresExecutivePricingApproval(total, request.MarginPercentage);

        var quote = new CommercialFreightQuotation
        {
            CompanyId = companyId,
            FolioNumber = folio,
            CrmCompanyAccountId = request.CrmCompanyAccountId,
            ExecutiveId = request.ExecutiveId,
            QuotationDate = DateTime.UtcNow,
            ExpirationDate = DateTime.UtcNow.AddDays(15),
            OriginCity = request.OriginCity.Trim(),
            DestinationCity = request.DestinationCity.Trim(),
            DistanceKm = request.DistanceKm,
            VehicleConfiguration = request.VehicleConfiguration,
            IsHazMat = request.IsHazMat,
            IsRefrigerated = request.IsRefrigerated,
            RequiresCofepris = request.RequiresCofepris,
            BaseFreightCharge = request.BaseFreightCharge,
            EstimatedDieselCost = request.EstimatedDieselCost,
            EstimatedTollsCost = request.EstimatedTollsCost,
            SpecialChargesAmount = request.SpecialChargesAmount,
            MarginPercentage = request.MarginPercentage,
            SubtotalAmount = subtotal,
            VatTaxRate = 0.16m,
            VatTaxAmount = vat,
            VatRetentionRate = 0.04m,
            VatRetentionAmount = vatRet,
            TotalAmount = total,
            CurrencyCode = "MXN",
            QuotationStatus = needsApproval ? "SUBMITTED" : "DRAFT",
            LegalTermsConditions = request.LegalTermsConditions ?? "Cotización sujeta a disponibilidad de equipo.",
            AuditTokenHash = token,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = user
        };

        _dbContext.CommercialFreightQuotations.Add(quote);
        await _dbContext.SaveChangesAsync(ct);

        if (request.Items != null && request.Items.Count > 0)
        {
            foreach (var item in request.Items)
            {
                _dbContext.CommercialQuotationItems.Add(new CommercialQuotationItem
                {
                    CompanyId = companyId,
                    CommercialFreightQuotationId = quote.Id,
                    ItemCode = item.ItemCode.Trim(),
                    Description = item.Description.Trim(),
                    Quantity = item.Quantity,
                    UnitOfMeasure = item.UnitOfMeasure.Trim(),
                    UnitPrice = item.UnitPrice,
                    TotalLineAmount = Math.Round(item.Quantity * item.UnitPrice, 2),
                    IsTaxable = item.IsTaxable,
                    CreatedAtUtc = DateTime.UtcNow,
                    CreatedBy = user
                });
            }
            await _dbContext.SaveChangesAsync(ct);
        }

        return await GetQuotationByIdAsync(companyId, quote.Id, ct);
    }

    public async Task<Result<CommercialFreightQuotationDto>> AuthorizeQuotationAsync(int companyId, AuthorizeQuotationRequest request, CancellationToken ct = default)
    {
        var q = await _dbContext.CommercialFreightQuotations.FirstOrDefaultAsync(x => x.CompanyId == companyId && x.Id == request.QuotationId, ct);
        if (q == null) return Result<CommercialFreightQuotationDto>.Failure("Cotización no encontrada.");

        q.QuotationStatus = "PRICING_APPROVED";
        q.AuthorizedBy = request.AuthorizedBy.Trim();
        q.AuthorizedAtUtc = DateTime.UtcNow;
        q.AuditTokenHash = ComputeTokenHash($"{q.FolioNumber}:{q.CrmCompanyAccountId}:AUTHORIZED:{q.AuthorizedBy}");
        q.UpdatedAtUtc = DateTime.UtcNow;
        q.UpdatedBy = request.AuthorizedBy;

        await _dbContext.SaveChangesAsync(ct);
        return await GetQuotationByIdAsync(companyId, q.Id, ct);
    }
}
