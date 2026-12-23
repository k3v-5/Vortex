using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class CorporateGovernanceService
{
    public async Task<Result<PagedResult<ProcurementPurchaseOrderAuthorizationDto>>> SearchProcurementPurchaseOrdersLegacyAsync(
        ProcurementPurchaseOrderAuthorizationSearchRequest request,
        CancellationToken ct = default)
    {
        var effectiveCompanyId = request.CompanyId > 0 ? request.CompanyId : CurrentCompanyId;
        var query = _dbContext.ProcurementPurchaseOrderAuthorizationRecords
            .AsNoTracking()
            .Where(x => x.CompanyId == effectiveCompanyId && !x.IsDeleted);

        if (!string.IsNullOrWhiteSpace(request.Status))
        {
            query = query.Where(x => x.AuthorizationStatus == request.Status);
        }

        if (!string.IsNullOrWhiteSpace(request.VendorTerm))
        {
            var term = request.VendorTerm.Trim();
            query = query.Where(x =>
                x.VendorName.Contains(term) ||
                x.PurchaseOrderFolio.Contains(term) ||
                x.DestinationWarehouse.Contains(term));
        }

        var totalCount = await query.CountAsync(ct);
        var page = request.Page > 0 ? request.Page : 1;
        var pageSize = request.PageSize > 0 ? request.PageSize : 25;

        var items = await query
            .OrderByDescending(x => x.RequestedAtUtc)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(x => new ProcurementPurchaseOrderAuthorizationDto(
                x.Id,
                x.CompanyId,
                x.PurchaseOrderFolio,
                x.VendorId,
                x.VendorName,
                x.DestinationWarehouse,
                x.PaymentTerms,
                x.InvoiceSeries,
                x.InvoiceNumber,
                x.TotalAmount,
                x.CurrencyCode,
                x.PromiseDeliveryDate,
                x.AuthorizationStatus,
                x.AuthorizedBy,
                x.AuthorizedAtUtc,
                x.RequestedBy,
                x.RequestedAtUtc,
                x.Remarks))
            .ToListAsync(ct);

        return Result<PagedResult<ProcurementPurchaseOrderAuthorizationDto>>.Success(
            new PagedResult<ProcurementPurchaseOrderAuthorizationDto>(items, totalCount, page, pageSize));
    }

    public async Task<Result<ProcurementPurchaseOrderActionResult>> AuthorizeProcurementPurchaseOrderLegacyAsync(
        AuthorizeProcurementPurchaseOrderRequest request,
        string username,
        CancellationToken ct = default)
    {
        var effectiveCompanyId = request.CompanyId > 0 ? request.CompanyId : CurrentCompanyId;
        var record = await _dbContext.ProcurementPurchaseOrderAuthorizationRecords
            .FirstOrDefaultAsync(x => x.Id == request.Id && x.CompanyId == effectiveCompanyId && !x.IsDeleted, ct);

        if (record == null)
        {
            return Result<ProcurementPurchaseOrderActionResult>.Failure("Orden de compra no encontrada.");
        }

        var isApprove = request.Decision.Equals("AUTORIZAR", StringComparison.OrdinalIgnoreCase);

        if (isApprove)
        {
            if (record.AuthorizedAtUtc.HasValue || record.AuthorizationStatus == "AUTORIZADA")
            {
                return Result<ProcurementPurchaseOrderActionResult>.Failure("La orden de compra ya fue autorizada.");
            }

            record.AuthorizationStatus = "AUTORIZADA";
            record.AuthorizedBy = username;
            record.AuthorizedAtUtc = DateTime.UtcNow;
        }
        else
        {
            if (record.AuthorizationStatus == "CANCELADA")
            {
                return Result<ProcurementPurchaseOrderActionResult>.Failure("La orden de compra ya fue cancelada.");
            }

            record.AuthorizationStatus = "CANCELADA";
            record.AuthorizedBy = username;
            record.AuthorizedAtUtc = DateTime.UtcNow;
        }

        if (!string.IsNullOrWhiteSpace(request.Remarks))
        {
            record.Remarks = request.Remarks;
        }

        await _dbContext.SaveChangesAsync(ct);

        var msg = isApprove
            ? $"Orden de compra '{record.PurchaseOrderFolio}' autorizada exitosamente."
            : $"Orden de compra '{record.PurchaseOrderFolio}' cancelada exitosamente.";

        return Result<ProcurementPurchaseOrderActionResult>.Success(
            new ProcurementPurchaseOrderActionResult(true, msg, record.AuthorizationStatus));
    }
}
