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
    public async Task<IReadOnlyList<InvoicePurchaseOrderLinkDto>> GetInvoiceLinksAsync(int companyId, CancellationToken ct = default)
    {

        var list = await _dbContext.InvoicePurchaseOrderLinks
            .Where(l => l.CompanyId == companyId && !l.IsDeleted)
            .OrderByDescending(l => l.Id)
            .ToListAsync(ct);

        return list.Select(MapToDto).ToList();
    }

    public async Task<InvoicePurchaseOrderLinkDto> LinkInvoiceAsync(LinkInvoicePurchaseOrderRequest request, int companyId, CancellationToken ct = default)
    {
        await _linkValidator.ValidateAndThrowAsync(request, ct);

        var policy = _policyProvider.GetPolicy<IProcurementPaymentPolicy>(companyId);
        if (!policy.ValidateInvoicePoLink(request.LinkedAmountMxn, request.InvoiceTotalMxn, request.FiscalUuid))
        {
            throw new ValidationException("La vinculación de la factura con la orden de compra no satisface las políticas de tolerancia o UUID SAT de la empresa.");
        }

        var balance = Math.Max(0, request.InvoiceTotalMxn - request.LinkedAmountMxn);

        var entity = new InvoicePurchaseOrderLink
        {
            CompanyId = companyId,
            SupplierInvoiceId = request.SupplierInvoiceId,
            SupplierInvoiceFolio = request.SupplierInvoiceFolio,
            FiscalUuid = request.FiscalUuid,
            PurchaseOrderId = request.PurchaseOrderId,
            PurchaseOrderFolio = request.PurchaseOrderFolio,
            LinkedAmountMxn = request.LinkedAmountMxn,
            InvoiceTotalMxn = request.InvoiceTotalMxn,
            PendingBalanceMxn = balance,
            LinkStatus = "VINCULADO",
            Notes = request.Notes,
            CreatedBy = "ANALISTA_CXP"
        };

        _dbContext.InvoicePurchaseOrderLinks.Add(entity);
        await _dbContext.SaveChangesAsync(ct);

        return MapToDto(entity);
    }

    public async Task<IReadOnlyList<InvoicePartRelationshipDto>> GetInvoicePartsAsync(int companyId, int? invoiceId = null, CancellationToken ct = default)
    {

        var query = _dbContext.InvoicePartRelationships
            .Where(p => p.CompanyId == companyId && !p.IsDeleted);

        if (invoiceId.HasValue)
            query = query.Where(p => p.SupplierInvoiceId == invoiceId.Value);

        var list = await query
            .OrderByDescending(p => p.Id)
            .ToListAsync(ct);

        return list.Select(MapToDto).ToList();
    }

    public async Task<InvoicePartRelationshipDto> CreateInvoicePartAsync(CreateInvoicePartRelationshipRequest request, int companyId, CancellationToken ct = default)
    {
        var total = request.Quantity * request.UnitCostMxn;

        var entity = new InvoicePartRelationship
        {
            CompanyId = companyId,
            SupplierInvoiceId = request.SupplierInvoiceId,
            SupplierInvoiceFolio = request.SupplierInvoiceFolio,
            PartCode = request.PartCode,
            PartName = request.PartName,
            WorkOrderId = request.WorkOrderId,
            Quantity = request.Quantity,
            UnitCostMxn = request.UnitCostMxn,
            TotalCostMxn = total,
            IsInventoryItem = request.IsInventoryItem,
            WarehouseCode = string.IsNullOrWhiteSpace(request.WarehouseCode) ? "ALM-CENTRAL" : request.WarehouseCode,
            CreatedBy = "JEFE_TALLER"
        };

        _dbContext.InvoicePartRelationships.Add(entity);
        await _dbContext.SaveChangesAsync(ct);

        return MapToDto(entity);
    }
}
