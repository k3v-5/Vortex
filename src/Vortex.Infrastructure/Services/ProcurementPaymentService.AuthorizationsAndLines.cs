using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using FluentValidation;
using Vortex.Application.Features.Procurement.Dtos;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;

namespace Vortex.Infrastructure.Services;

public partial class ProcurementPaymentService
{
    public async Task<IReadOnlyList<PurchaseOrderAuthorizationDto>> GetAuthorizationsAsync(int companyId, string? status = null, CancellationToken ct = default)
    {

        var query = _dbContext.PurchaseOrderAuthorizations
            .Where(a => a.CompanyId == companyId && !a.IsDeleted);

        if (!string.IsNullOrWhiteSpace(status))
            query = query.Where(a => a.AuthorizationStatus == status);

        var list = await query
            .OrderByDescending(a => a.Id)
            .ToListAsync(ct);

        return list.Select(MapToDto).ToList();
    }

    public async Task<PurchaseOrderAuthorizationDto> CreateAuthorizationAsync(CreatePurchaseOrderAuthorizationRequest request, int companyId, CancellationToken ct = default)
    {
        await _authValidator.ValidateAndThrowAsync(request, ct);

        var policy = _policyProvider.GetPolicy<IProcurementPaymentPolicy>(companyId);
        var requiresTiered = policy.RequiresTieredAuthorization(request.TotalAmountMxn);

        var entity = new PurchaseOrderAuthorization
        {
            CompanyId = companyId,
            PurchaseOrderId = request.PurchaseOrderId,
            PurchaseOrderFolio = request.PurchaseOrderFolio,
            SupplierId = request.SupplierId,
            SupplierName = request.SupplierName,
            TotalAmountMxn = request.TotalAmountMxn,
            AuthorizationStatus = "PENDIENTE",
            RequiresTieredAuthorization = requiresTiered,
            OperationalBaseCode = string.IsNullOrWhiteSpace(request.OperationalBaseCode) ? "BASE-CENTRAL" : request.OperationalBaseCode,
            CreatedBy = "USUARIO_COMPRAS"
        };

        _dbContext.PurchaseOrderAuthorizations.Add(entity);
        await _dbContext.SaveChangesAsync(ct);

        return MapToDto(entity);
    }

    public async Task<PurchaseOrderAuthorizationDto> DecideAuthorizationAsync(DecidePurchaseOrderAuthorizationRequest request, int companyId, CancellationToken ct = default)
    {
        await _decideValidator.ValidateAndThrowAsync(request, ct);

        var entity = await _dbContext.PurchaseOrderAuthorizations
            .FirstOrDefaultAsync(a => a.Id == request.AuthorizationId && a.CompanyId == companyId && !a.IsDeleted, ct)
            ?? throw new KeyNotFoundException($"No se encontró la autorización de compra con ID {request.AuthorizationId}.");

        entity.AuthorizationStatus = request.IsApproved ? "AUTORIZADA" : "RECHAZADA";
        entity.AuthorizedBy = request.AuthorizedBy;
        entity.AuthorizationDateUtc = DateTime.UtcNow;
        entity.RejectionReason = request.IsApproved ? string.Empty : request.RejectionReason;
        entity.UpdatedBy = request.AuthorizedBy;

        await _dbContext.SaveChangesAsync(ct);
        return MapToDto(entity);
    }

    public async Task<IReadOnlyList<PurchaseOrderLineItemDto>> GetLineItemsAsync(int purchaseOrderId, int companyId, CancellationToken ct = default)
    {

        var list = await _dbContext.PurchaseOrderLineItems
            .Where(l => l.CompanyId == companyId && l.PurchaseOrderId == purchaseOrderId && !l.IsDeleted)
            .OrderBy(l => l.LineItemNumber)
            .ToListAsync(ct);

        return list.Select(MapToDto).ToList();
    }

    public async Task<PurchaseOrderLineItemDto> CreateLineItemAsync(CreatePurchaseOrderLineItemRequest request, int companyId, CancellationToken ct = default)
    {
        await _lineItemValidator.ValidateAndThrowAsync(request, ct);

        var subtotal = request.Quantity * request.UnitPriceMxn;
        var vatAmount = subtotal * (request.VatRatePercentage / 100m);
        var total = subtotal + vatAmount;

        var entity = new PurchaseOrderLineItem
        {
            CompanyId = companyId,
            PurchaseOrderId = request.PurchaseOrderId,
            PurchaseOrderFolio = request.PurchaseOrderFolio,
            LineItemNumber = request.LineItemNumber,
            ProductCode = request.ProductCode,
            Description = request.Description,
            Quantity = request.Quantity,
            UnitPriceMxn = request.UnitPriceMxn,
            SubtotalMxn = subtotal,
            VatRatePercentage = request.VatRatePercentage,
            VatAmountMxn = vatAmount,
            TotalMxn = total,
            UnitOfMeasure = request.UnitOfMeasure,
            PartCategory = request.PartCategory,
            CreatedBy = "USUARIO_COMPRAS"
        };

        _dbContext.PurchaseOrderLineItems.Add(entity);
        await _dbContext.SaveChangesAsync(ct);

        return MapToDto(entity);
    }
}
