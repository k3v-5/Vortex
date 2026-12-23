using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Application.Validators;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class BillingAndCfdiService
{
    public async Task<Result<MasterInvoicesReportResultLegacyDto>> QueryMasterInvoicesReportLegacyAsync(
        int companyId,
        long? documentId = null,
        string? customerNameOrRfc = null,
        string? folio = null,
        string? serie = null,
        string? fiscalUuid = null,
        string? tipoComprobante = null,
        string? createdByUser = null,
        DateTime? startDateUtc = null,
        DateTime? endDateUtc = null,
        string? dateFilterType = "EMISION",
        int statusMode = 2,
        bool onlyPendingSatCancel = false,
        string? additionalRefFilter = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<MasterInvoicesReportResultLegacyDto>.Failure("CompanyId debe ser mayor a 0.", "VALIDATION_ERROR");

        var query = _dbContext.CfdiBillingDocuments
            .AsNoTracking()
            .Include(x => x.CancellationRequests)
            .Where(x => !x.IsDeleted && x.CompanyId == companyId);

        if (documentId is > 0)
            query = query.Where(x => x.Id == documentId.Value);

        if (!string.IsNullOrWhiteSpace(customerNameOrRfc))
        {
            var term = customerNameOrRfc.Trim();
            query = query.Where(x => x.RazonSocialReceptor.Contains(term) || x.RfcReceptor.Contains(term));
        }

        if (!string.IsNullOrWhiteSpace(folio))
        {
            var term = folio.Trim();
            query = query.Where(x => x.Folio.Contains(term));
        }

        if (!string.IsNullOrWhiteSpace(serie))
        {
            var term = serie.Trim();
            query = query.Where(x => x.Serie.Contains(term));
        }

        if (!string.IsNullOrWhiteSpace(fiscalUuid))
        {
            var term = fiscalUuid.Trim();
            query = query.Where(x => x.UuidSat != null && x.UuidSat.Contains(term));
        }

        if (!string.IsNullOrWhiteSpace(tipoComprobante))
        {
            var term = tipoComprobante.Trim();
            query = query.Where(x => x.TipoComprobante == term);
        }

        if (!string.IsNullOrWhiteSpace(createdByUser))
        {
            var term = createdByUser.Trim();
            query = query.Where(x => x.CreatedBy.Contains(term));
        }

        if (!string.IsNullOrWhiteSpace(additionalRefFilter))
        {
            var term = additionalRefFilter.Trim();
            query = query.Where(x => x.MensajePac != null && x.MensajePac.Contains(term));
        }

        // statusMode (brwReportefacturaMaster.aspx.cs L57-62): 1=Activas, 0=Canceladas, 2=Todas
        if (statusMode == 1)
            query = query.Where(x => x.EstadoTimbrado != "Cancelado");
        else if (statusMode == 0)
            query = query.Where(x => x.EstadoTimbrado == "Cancelado");

        if (startDateUtc.HasValue)
        {
            var start = DateTime.SpecifyKind(startDateUtc.Value.Date, DateTimeKind.Utc);
            query = string.Equals(dateFilterType, "TIMBRADO", StringComparison.OrdinalIgnoreCase)
                ? query.Where(x => x.FechaTimbrado >= start)
                : query.Where(x => x.FechaEmision >= start);
        }

        if (endDateUtc.HasValue)
        {
            var end = DateTime.SpecifyKind(
                endDateUtc.Value.TimeOfDay == TimeSpan.Zero ? endDateUtc.Value.Date.AddDays(1).AddTicks(-1) : endDateUtc.Value,
                DateTimeKind.Utc);
            query = string.Equals(dateFilterType, "TIMBRADO", StringComparison.OrdinalIgnoreCase)
                ? query.Where(x => x.FechaTimbrado <= end)
                : query.Where(x => x.FechaEmision <= end);
        }

        if (onlyPendingSatCancel)
            query = query.Where(x => x.CancellationRequests.Any(c => !c.IsDeleted && c.EstatusCancelacion == "EnProceso"));

        var docs = await query
            .OrderByDescending(x => x.FechaEmision)
            .ThenByDescending(x => x.Id)
            .ToListAsync(ct);

        var items = docs.Select(x => new MasterInvoiceReportItemLegacyDto(
            x.Id,
            x.Serie,
            x.Folio,
            x.TipoComprobante,
            x.RfcReceptor,
            x.RazonSocialReceptor,
            x.FechaEmision,
            x.FechaTimbrado,
            x.Moneda,
            x.TipoCambio,
            x.Subtotal,
            x.ImpuestosTrasladados,
            x.ImpuestosRetenidos,
            x.Total,
            x.EstadoTimbrado,
            x.UuidSat ?? string.Empty,
            x.CancellationRequests.Any(c => !c.IsDeleted && c.EstatusCancelacion == "EnProceso"),
            x.MensajePac ?? string.Empty)).ToList();

        var totalMxn = items.Where(i => string.Equals(i.Currency, "MXN", StringComparison.OrdinalIgnoreCase)).Sum(i => i.Total);
        var totalUsd = items.Where(i => string.Equals(i.Currency, "USD", StringComparison.OrdinalIgnoreCase)).Sum(i => i.Total);

        return Result<MasterInvoicesReportResultLegacyDto>.Success(
            new MasterInvoicesReportResultLegacyDto(
                companyId,
                items.Count,
                items.Sum(i => i.Subtotal),
                items.Sum(i => i.VatAmount),
                items.Sum(i => i.RetainedTaxAmount),
                totalMxn,
                totalUsd,
                items));
    }

    public async Task<Result<MasterInvoiceActionResultLegacyDto>> UpdateMasterInvoiceAdditionalDataLegacyAsync(
        UpdateMasterInvoiceAdditionalDataLegacyRequest request,
        CancellationToken ct = default)
    {
        var validation = await new UpdateMasterInvoiceAdditionalDataLegacyRequestValidator().ValidateAsync(request, ct);
        if (!validation.IsValid)
            return Result<MasterInvoiceActionResultLegacyDto>.Failure(validation.Errors[0].ErrorMessage, "VALIDATION_ERROR");

        var docIds = request.DocumentIds.Where(id => id > 0).Distinct().ToList();
        var docs = await _dbContext.CfdiBillingDocuments
            .Where(x => !x.IsDeleted && x.CompanyId == request.CompanyId && docIds.Contains(x.Id))
            .ToListAsync(ct);

        if (docs.Count == 0)
            return Result<MasterInvoiceActionResultLegacyDto>.Failure("No se encontraron comprobantes.", "NOT_FOUND");

        var tags = new List<string>();
        if (!string.IsNullOrWhiteSpace(request.RequisitionNumber))
            tags.Add($"REQ:{request.RequisitionNumber.Trim()}");
        if (!string.IsNullOrWhiteSpace(request.PurchaseOrderNumber))
            tags.Add($"PO:{request.PurchaseOrderNumber.Trim()}");
        if (!string.IsNullOrWhiteSpace(request.ConfirmationFolio))
            tags.Add($"REC:{request.ConfirmationFolio.Trim()}");

        var payload = string.Join(" | ", tags);
        var nowUtc = DateTime.UtcNow;
        var actor = string.IsNullOrWhiteSpace(request.PerformedBy) ? "SYSTEM" : request.PerformedBy.Trim();

        foreach (var doc in docs)
        {
            if (!string.IsNullOrEmpty(payload))
                doc.MensajePac = payload;
            doc.UpdatedAtUtc = nowUtc;
            doc.UpdatedBy = actor;
        }

        await _dbContext.SaveChangesAsync(ct);

        return Result<MasterInvoiceActionResultLegacyDto>.Success(
            new MasterInvoiceActionResultLegacyDto(docs.Count, "success"));
    }

    public async Task<Result<MasterInvoiceActionResultLegacyDto>> CancelMasterInvoicePolicyLegacyAsync(
        int companyId,
        long documentId,
        string? performedBy = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0 || documentId <= 0)
            return Result<MasterInvoiceActionResultLegacyDto>.Failure("CompanyId y DocumentId son obligatorios.", "VALIDATION_ERROR");

        var doc = await _dbContext.CfdiBillingDocuments
            .FirstOrDefaultAsync(x => !x.IsDeleted && x.CompanyId == companyId && x.Id == documentId, ct);
        if (doc == null)
            return Result<MasterInvoiceActionResultLegacyDto>.Failure("Comprobante no encontrado.", "NOT_FOUND");

        var periodClosed = await _dbContext.GeneralLedgerPeriods
            .AsNoTracking()
            .AnyAsync(p => !p.IsDeleted
                && p.CompanyId == companyId
                && p.FiscalYear == doc.FechaEmision.Year
                && p.FiscalMonth == doc.FechaEmision.Month
                && p.Status == GeneralLedgerPeriodStatus.Closed, ct);

        if (periodClosed)
        {
            return Result<MasterInvoiceActionResultLegacyDto>.Failure(
                "No se puede cancelar la póliza porque el periodo contable está cerrado.",
                "PERIOD_CLOSED");
        }

        var nowUtc = DateTime.UtcNow;
        var actor = string.IsNullOrWhiteSpace(performedBy) ? "SYSTEM" : performedBy.Trim();
        doc.EstadoTimbrado = "Cancelado";
        doc.MensajePac = "Póliza de factura cancelada";
        doc.UpdatedAtUtc = nowUtc;
        doc.UpdatedBy = actor;

        await _dbContext.SaveChangesAsync(ct);

        return Result<MasterInvoiceActionResultLegacyDto>.Success(
            new MasterInvoiceActionResultLegacyDto(1, "Factura cancelada en reporte master."));
    }
}
