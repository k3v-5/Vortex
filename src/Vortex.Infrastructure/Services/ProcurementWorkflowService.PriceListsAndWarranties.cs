using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Features.ProcurementWorkflow.Dtos;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class ProcurementWorkflowService
{
    public async Task<List<ProcurementVendorPriceListDto>> GetVendorPriceListsAsync(
        int? vendorId = null,
        int companyId = 1,
        CancellationToken cancellationToken = default)
    {
        var query = _dbContext.ProcurementVendorPriceLists
            .Include(l => l.Items)
            .Where(l => l.CompanyId == companyId);

        if (vendorId.HasValue && vendorId.Value > 0)
        {
            query = query.Where(l => l.VendorId == vendorId.Value);
        }

        var lists = await query
            .OrderByDescending(l => l.Id)
            .ToListAsync(cancellationToken);

        return lists.Select(l => new ProcurementVendorPriceListDto(
            l.Id,
            l.CompanyId,
            l.VendorId,
            l.VendorName,
            l.ListCode,
            l.EffectiveStartDateUtc,
            l.EffectiveEndDateUtc,
            l.Status,
            l.Notes,
            l.Items.Select(i => new ProcurementVendorPriceListItemDto(
                i.Id,
                i.PriceListId,
                i.PartNumber,
                i.Description,
                i.UnitPrice,
                i.Currency,
                i.MinimumOrderQuantity,
                i.LeadTimeDays
            )).ToList()
        )).ToList();
    }

    public async Task<ProcurementVendorPriceListDto> CreateVendorPriceListAsync(
        CreateVendorPriceListRequest request,
        int companyId = 1,
        CancellationToken cancellationToken = default)
    {
        var priceList = new ProcurementVendorPriceList
        {
            CompanyId = companyId,
            VendorId = request.VendorId,
            VendorName = request.VendorName.Trim(),
            ListCode = request.ListCode.Trim(),
            EffectiveStartDateUtc = request.EffectiveStartDateUtc,
            EffectiveEndDateUtc = request.EffectiveEndDateUtc,
            Status = "ACTIVE",
            Notes = request.Notes?.Trim() ?? string.Empty,
            Items = request.Items.Select(i => new ProcurementVendorPriceListItem
            {
                PartNumber = i.PartNumber.Trim(),
                Description = i.Description.Trim(),
                UnitPrice = i.UnitPrice,
                Currency = string.IsNullOrWhiteSpace(i.Currency) ? "MXN" : i.Currency.Trim(),
                MinimumOrderQuantity = i.MinimumOrderQuantity,
                LeadTimeDays = i.LeadTimeDays,
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = "PURCHASING"
            }).ToList(),
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "PURCHASING"
        };

        _dbContext.ProcurementVendorPriceLists.Add(priceList);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return new ProcurementVendorPriceListDto(
            priceList.Id,
            priceList.CompanyId,
            priceList.VendorId,
            priceList.VendorName,
            priceList.ListCode,
            priceList.EffectiveStartDateUtc,
            priceList.EffectiveEndDateUtc,
            priceList.Status,
            priceList.Notes,
            priceList.Items.Select(i => new ProcurementVendorPriceListItemDto(
                i.Id,
                i.PriceListId,
                i.PartNumber,
                i.Description,
                i.UnitPrice,
                i.Currency,
                i.MinimumOrderQuantity,
                i.LeadTimeDays
            )).ToList()
        );
    }

    public async Task<List<ProcurementWarrantyProviderDto>> GetWarrantyProvidersAsync(
        int companyId = 1,
        CancellationToken cancellationToken = default)
    {
        var providers = await _dbContext.ProcurementWarrantyProviders
            .Where(p => p.CompanyId == companyId)
            .OrderBy(p => p.VendorName)
            .ToListAsync(cancellationToken);

        return providers.Select(p => new ProcurementWarrantyProviderDto(
            p.Id,
            p.CompanyId,
            p.VendorId,
            p.VendorName,
            p.WarrantyPolicyFolio,
            p.CoverageType,
            p.EffectiveUntilUtc,
            p.MaxCoverageAmount,
            p.ContactPhone,
            p.ContactEmail,
            p.Status
        )).ToList();
    }

    public async Task<ProcurementWarrantyProviderDto> RegisterWarrantyProviderAsync(
        RegisterWarrantyProviderRequest request,
        int companyId = 1,
        CancellationToken cancellationToken = default)
    {
        var provider = new ProcurementWarrantyProvider
        {
            CompanyId = companyId,
            VendorId = request.VendorId,
            VendorName = request.VendorName.Trim(),
            WarrantyPolicyFolio = request.WarrantyPolicyFolio.Trim(),
            CoverageType = string.IsNullOrWhiteSpace(request.CoverageType) ? "REFACCIONES" : request.CoverageType.Trim(),
            EffectiveUntilUtc = request.EffectiveUntilUtc,
            MaxCoverageAmount = request.MaxCoverageAmount,
            ContactPhone = request.ContactPhone?.Trim() ?? string.Empty,
            ContactEmail = request.ContactEmail?.Trim() ?? string.Empty,
            Status = "ACTIVE",
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "PURCHASING"
        };

        _dbContext.ProcurementWarrantyProviders.Add(provider);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return new ProcurementWarrantyProviderDto(
            provider.Id,
            provider.CompanyId,
            provider.VendorId,
            provider.VendorName,
            provider.WarrantyPolicyFolio,
            provider.CoverageType,
            provider.EffectiveUntilUtc,
            provider.MaxCoverageAmount,
            provider.ContactPhone,
            provider.ContactEmail,
            provider.Status
        );
    }
}
