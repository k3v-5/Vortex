using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Vortex.Application.Dtos;
using Vortex.Application.Interfaces;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class BillingAndCfdiService : IBillingAndCfdiService
{
    // =========================================================================
    // L664: brwAutorizarFacturasProveedor.aspx
    // =========================================================================

    public async Task<Result<List<VendorInvoiceApprovalItemDto>>> SearchVendorInvoicesForAuthorizationAsync(
        VendorInvoiceSearchFilterDto filter,
        CancellationToken ct = default)
    {
        try
        {
            // Legacy guard: Proporciona al Menos un Criterio de Busqueda
            bool hasCriterion = !string.IsNullOrWhiteSpace(filter.InvoiceFolio) ||
                                !string.IsNullOrWhiteSpace(filter.InvoiceSeries) ||
                                !string.IsNullOrWhiteSpace(filter.FiscalUuid) ||
                                !string.IsNullOrWhiteSpace(filter.IssuerRfc);

            if (!hasCriterion)
            {
                return Result<List<VendorInvoiceApprovalItemDto>>.Failure("Proporciona al menos un criterio de búsqueda (Folio, Serie, Folio Fiscal o RFC Emisor).");
            }

            var query = _dbContext.VendorInvoiceBatchApprovalRecords
                .AsNoTracking()
                .Where(x => !x.IsDeleted && x.CompanyId == filter.CompanyId);

            if (!string.IsNullOrWhiteSpace(filter.FiscalUuid))
            {
                query = query.Where(x => x.FiscalUuid.Contains(filter.FiscalUuid));
            }

            if (!string.IsNullOrWhiteSpace(filter.InvoiceFolio))
            {
                query = query.Where(x => x.InvoiceFolio.Contains(filter.InvoiceFolio));
            }

            if (!string.IsNullOrWhiteSpace(filter.InvoiceSeries))
            {
                query = query.Where(x => x.InvoiceSeries == filter.InvoiceSeries);
            }

            if (!string.IsNullOrWhiteSpace(filter.IssuerRfc))
            {
                query = query.Where(x => x.IssuerRfc.Contains(filter.IssuerRfc));
            }

            if (filter.StartDate.HasValue)
            {
                query = query.Where(x => x.InvoiceDate >= filter.StartDate.Value);
            }

            if (filter.EndDate.HasValue)
            {
                query = query.Where(x => x.InvoiceDate <= filter.EndDate.Value);
            }

            if (!string.IsNullOrWhiteSpace(filter.Status))
            {
                query = query.Where(x => x.Status == filter.Status);
            }

            var items = await query
                .OrderByDescending(x => x.InvoiceDate)
                .Select(x => new VendorInvoiceApprovalItemDto(
                    x.Id,
                    x.CompanyId,
                    x.InvoiceFolio,
                    x.InvoiceSeries,
                    x.FiscalUuid,
                    x.IssuerRfc,
                    x.IssuerName,
                    x.ReceiverRfc,
                    x.ReceiverName,
                    x.InvoiceDate,
                    x.SubtotalAmount,
                    x.TaxAmount,
                    x.TotalAmount,
                    x.Currency,
                    x.Status,
                    x.AuthorizedBy,
                    x.AuthorizedAtUtc
                ))
                .ToListAsync(ct);

            return Result<List<VendorInvoiceApprovalItemDto>>.Success(items);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error searching vendor invoices for authorization (CompanyId: {CompanyId})", filter.CompanyId);
            return Result<List<VendorInvoiceApprovalItemDto>>.Failure("Ocurrió un error al consultar las facturas de proveedores.");
        }
    }

    public async Task<Result<AuthorizeVendorInvoiceBatchResponse>> AuthorizeVendorInvoiceBatchAsync(
        AuthorizeVendorInvoiceBatchRequest request,
        CancellationToken ct = default)
    {
        try
        {
            var query = _dbContext.VendorInvoiceBatchApprovalRecords
                .Where(x => !x.IsDeleted && x.CompanyId == request.CompanyId);

            if (request.InvoiceIds != null && request.InvoiceIds.Count > 0)
            {
                query = query.Where(x => request.InvoiceIds.Contains(x.Id));
            }
            else if (request.FiscalUuids != null && request.FiscalUuids.Count > 0)
            {
                query = query.Where(x => request.FiscalUuids.Contains(x.FiscalUuid));
            }
            else
            {
                return Result<AuthorizeVendorInvoiceBatchResponse>.Failure("Debe proporcionar al menos un ID o Folio Fiscal de factura.");
            }

            var records = await query.ToListAsync(ct);

            if (records.Count == 0)
            {
                return Result<AuthorizeVendorInvoiceBatchResponse>.Failure("No se encontraron facturas coincidentes para autorizar.");
            }

            int count = 0;
            var processedUuids = new List<string>();

            foreach (var rec in records)
            {
                rec.Status = "AUTORIZADO";
                rec.AuthorizedBy = request.UserName;
                rec.AuthorizedAtUtc = DateTime.UtcNow;
                rec.UpdatedAtUtc = DateTime.UtcNow;
                rec.UpdatedBy = request.UserName;

                processedUuids.Add(rec.FiscalUuid);
                count++;
            }

            await _dbContext.SaveChangesAsync(ct);

            return Result<AuthorizeVendorInvoiceBatchResponse>.Success(new AuthorizeVendorInvoiceBatchResponse(
                count,
                processedUuids,
                $"Se autorizaron correctamente {count} facturas de proveedor."
            ));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error authorizing vendor invoice batch (CompanyId: {CompanyId})", request.CompanyId);
            return Result<AuthorizeVendorInvoiceBatchResponse>.Failure("Ocurrió un error al autorizar el lote de facturas de proveedor.");
        }
    }
}
