using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Common.Security;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class FreightBillingService
{
    public async Task<Result<UsaFreightInvoiceLegacyDto>> GetUsaFreightInvoiceLegacyAsync(
        int companyId,
        int id,
        CancellationToken ct = default)
    {
        var invoice = await _context.FreightInvoices
            .AsNoTracking()
            .Include(x => x.Items)
            .FirstOrDefaultAsync(x => x.CompanyId == companyId && x.Id == id && !x.IsDeleted, ct);
        if (invoice == null)
            return Result<UsaFreightInvoiceLegacyDto>.Failure($"Factura USA #{id} no encontrada.");

        return Result<UsaFreightInvoiceLegacyDto>.Success(await BuildUsaResultAsync(invoice, string.Empty, ct));
    }

    public async Task<Result<UsaFreightInvoiceLegacyDto>> SaveUsaFreightInvoiceLegacyAsync(
        SaveUsaFreightInvoiceLegacyRequest request,
        CancellationToken ct = default)
    {
        if (request.CompanyId <= 0)
            return Result<UsaFreightInvoiceLegacyDto>.Failure("Debe especificar una empresa válida.");

        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();

        if (request.UpdateObservationsOnly && request.Id > 0)
        {
            var obsTarget = await _context.FreightInvoices
                .Include(x => x.Items)
                .FirstOrDefaultAsync(x => x.Id == request.Id && x.CompanyId == request.CompanyId && !x.IsDeleted, ct);
            if (obsTarget == null)
                return Result<UsaFreightInvoiceLegacyDto>.Failure($"Factura USA #{request.Id} no encontrada.");

            var usaObsExt = await GetOrCreateUsaExtensionAsync(obsTarget, actor, ct);
            usaObsExt.Observations = request.Observations?.Trim().ToUpperInvariant();
            usaObsExt.UpdatedAtUtc = DateTime.UtcNow;
            usaObsExt.UpdatedBy = actor;
            await _context.SaveChangesAsync(ct);

            return Result<UsaFreightInvoiceLegacyDto>.Success(
                await BuildUsaResultAsync(obsTarget, "El registro fue actualizado en las observaciones.", ct));
        }

        if (request.BusinessUnitId <= 0)
            return Result<UsaFreightInvoiceLegacyDto>.Failure("Favor de seleccionar la Unidad de negocio");

        if (string.IsNullOrWhiteSpace(request.PaymentMethod) || request.PaymentMethod.Trim() == "-1")
            return Result<UsaFreightInvoiceLegacyDto>.Failure("Seleccione un Método de Pago del catálogo es Requerido");

        FreightInvoice? invoice;
        if (request.Id > 0)
        {
            invoice = await _context.FreightInvoices
                .Include(x => x.Items)
                .FirstOrDefaultAsync(x => x.Id == request.Id && x.CompanyId == request.CompanyId && !x.IsDeleted, ct);
            if (invoice == null)
                return Result<UsaFreightInvoiceLegacyDto>.Failure($"Factura USA #{request.Id} no encontrada.");
            if (invoice.Status == FreightInvoiceStatus.Stamped)
                return Result<UsaFreightInvoiceLegacyDto>.Failure("No puede modificar, La factura esta timbrada");
        }
        else
        {
            var count = await _context.FreightInvoices.CountAsync(x => x.CompanyId == request.CompanyId, ct);
            var serie = string.IsNullOrWhiteSpace(request.Serie) ? "USA" : request.Serie.Trim().ToUpperInvariant();
            invoice = new FreightInvoice
            {
                CompanyId = request.CompanyId,
                Serie = serie,
                Folio = $"{serie}-{(count + 1):D6}",
                Status = FreightInvoiceStatus.Draft,
                CreatedBy = actor,
                CreatedAtUtc = DateTime.UtcNow
            };
            _context.FreightInvoices.Add(invoice);
        }

        invoice.CustomerId = request.CustomerId;
        invoice.CustomerName = (request.CustomerName ?? string.Empty).Trim().ToUpperInvariant();
        invoice.CustomerRfc = (request.CustomerRfc ?? string.Empty).Trim().ToUpperInvariant();
        invoice.PaymentMethod = request.PaymentMethod.Trim().ToUpperInvariant();
        invoice.PaymentForm = string.IsNullOrWhiteSpace(request.PaymentForm) ? "99" : request.PaymentForm.Trim();
        invoice.CfdiUse = string.IsNullOrWhiteSpace(request.CfdiUse) ? "S01" : request.CfdiUse.Trim().ToUpperInvariant();
        invoice.Currency = string.IsNullOrWhiteSpace(request.Currency) ? "USD" : request.Currency.Trim().ToUpperInvariant();
        invoice.ExchangeRate = request.ExchangeRate > 0 ? request.ExchangeRate : 1.0m;
        invoice.HasCartaPorteComplement = false;
        invoice.UpdatedAtUtc = DateTime.UtcNow;
        invoice.UpdatedBy = actor;
        await _context.SaveChangesAsync(ct);

        var ext = await GetOrCreateUsaExtensionAsync(invoice, actor, ct);
        ext.BusinessUnitId = request.BusinessUnitId;
        ext.SinTimbreFiscal = request.SinTimbreFiscal;
        ext.CustomerAddress = request.CustomerAddress?.Trim().ToUpperInvariant();
        ext.PlaceOfIssue = request.PlaceOfIssue?.Trim().ToUpperInvariant();
        ext.PaymentConditions = request.PaymentConditions?.Trim().ToUpperInvariant();
        ext.PurchaseOrderFolio = request.PurchaseOrderFolio?.Trim().ToUpperInvariant();
        ext.RelationTypeCode = request.RelationTypeCode?.Trim().ToUpperInvariant();
        ext.Observations = request.Observations?.Trim().ToUpperInvariant();
        ext.UpdatedAtUtc = DateTime.UtcNow;
        ext.UpdatedBy = actor;
        await _context.SaveChangesAsync(ct);

        return Result<UsaFreightInvoiceLegacyDto>.Success(
            await BuildUsaResultAsync(invoice, "Factura USA guardada correctamente.", ct));
    }

    public async Task<Result<UsaFreightInvoiceLegacyDto>> AddUsaFreightInvoiceItemLegacyAsync(
        int invoiceId,
        AddUsaFreightInvoiceItemLegacyRequest request,
        CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(request.SatProductCode))
            return Result<UsaFreightInvoiceLegacyDto>.Failure("El concepto es requerido (ClaveProdServ).");
        if (string.IsNullOrWhiteSpace(request.SatUnitCode))
            return Result<UsaFreightInvoiceLegacyDto>.Failure("La Unidad de Medida es requerida (ClaveUnidad).");

        var invoice = await _context.FreightInvoices
            .Include(x => x.Items)
            .FirstOrDefaultAsync(x => x.Id == invoiceId && x.CompanyId == request.CompanyId && !x.IsDeleted, ct);
        if (invoice == null)
            return Result<UsaFreightInvoiceLegacyDto>.Failure($"Factura USA #{invoiceId} no encontrada.");
        if (invoice.Status == FreightInvoiceStatus.Stamped)
            return Result<UsaFreightInvoiceLegacyDto>.Failure("No puede modificar este registro porque ya esta timbrado");

        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        var qty = request.Quantity > 0 ? request.Quantity : 1m;
        var subtotal = Math.Round(qty * request.UnitPrice, 2);
        var vat = Math.Round(subtotal * request.VatRate, 2);
        var retVat = Math.Round(subtotal * request.RetentionVatRate, 2);
        var total = subtotal + vat - retVat;

        invoice.Items.Add(new FreightInvoiceItem
        {
            FreightInvoiceId = invoice.Id,
            SatProductCode = request.SatProductCode.Trim().ToUpperInvariant(),
            SatUnitCode = request.SatUnitCode.Trim().ToUpperInvariant(),
            Description = request.Description.Trim().ToUpperInvariant(),
            Quantity = qty,
            UnitPrice = request.UnitPrice,
            Subtotal = subtotal,
            VatAmount = vat,
            RetentionVatAmount = retVat,
            TotalAmount = total,
            CreatedBy = actor,
            CreatedAtUtc = DateTime.UtcNow
        });

        invoice.Subtotal = invoice.Items.Where(i => !i.IsDeleted).Sum(i => i.Subtotal);
        invoice.VatAmount = invoice.Items.Where(i => !i.IsDeleted).Sum(i => i.VatAmount);
        invoice.RetentionVatAmount = invoice.Items.Where(i => !i.IsDeleted).Sum(i => i.RetentionVatAmount);
        invoice.TotalAmount = invoice.Subtotal + invoice.VatAmount - invoice.RetentionVatAmount;
        invoice.UpdatedAtUtc = DateTime.UtcNow;
        invoice.UpdatedBy = actor;
        await _context.SaveChangesAsync(ct);

        return Result<UsaFreightInvoiceLegacyDto>.Success(
            await BuildUsaResultAsync(invoice, "Concepto agregado correctamente.", ct));
    }

    public async Task<Result<UsaFreightInvoiceLegacyDto>> IssueUsaFreightInvoiceLegacyAsync(
        int invoiceId,
        IssueUsaFreightInvoiceLegacyRequest request,
        CancellationToken ct = default)
    {
        if (invoiceId <= 0)
            return Result<UsaFreightInvoiceLegacyDto>.Failure("Debe seleccionar una factura para poder timbrar");

        var invoice = await _context.FreightInvoices
            .Include(x => x.Items)
            .FirstOrDefaultAsync(x => x.Id == invoiceId && x.CompanyId == request.CompanyId && !x.IsDeleted, ct);
        if (invoice == null)
            return Result<UsaFreightInvoiceLegacyDto>.Failure($"Factura USA #{invoiceId} no encontrada.");
        if (invoice.Status == FreightInvoiceStatus.Stamped)
            return Result<UsaFreightInvoiceLegacyDto>.Failure("No puede modificar, La factura esta timbrada");
        if (!invoice.Items.Any(i => !i.IsDeleted))
            return Result<UsaFreightInvoiceLegacyDto>.Failure("No se puede facturar sin conceptos.");

        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        var internalUuid = Guid.NewGuid().ToString("D").ToUpperInvariant();
        var pdfSha = SecurityHelper.ComputeSha256Hash($"USA-PDF|{invoice.CompanyId}|{invoice.Id}|{invoice.Folio}|{internalUuid}");

        invoice.FiscalUuid = internalUuid;
        invoice.Status = FreightInvoiceStatus.Stamped;
        invoice.TimbradoAtUtc = DateTime.UtcNow;
        invoice.SecurityHashSha256 = pdfSha;
        invoice.UpdatedAtUtc = DateTime.UtcNow;
        invoice.UpdatedBy = actor;

        var ext = await GetOrCreateUsaExtensionAsync(invoice, actor, ct);
        ext.InternalControlUuid = internalUuid;
        ext.PdfDocumentTokenSha256 = pdfSha;
        ext.PdfGeneratedAtUtc = DateTime.UtcNow;
        ext.UpdatedAtUtc = DateTime.UtcNow;
        ext.UpdatedBy = actor;
        await _context.SaveChangesAsync(ct);

        return Result<UsaFreightInvoiceLegacyDto>.Success(
            await BuildUsaResultAsync(invoice, "Facturado con éxito", ct));
    }

    public async Task<Result<UsaFreightInvoiceLegacyDto>> CancelUsaFreightInvoiceLegacyAsync(
        int invoiceId,
        CancelUsaFreightInvoiceLegacyRequest request,
        CancellationToken ct = default)
    {
        var invoice = await _context.FreightInvoices
            .Include(x => x.Items)
            .FirstOrDefaultAsync(x => x.Id == invoiceId && x.CompanyId == request.CompanyId && !x.IsDeleted, ct);
        if (invoice == null)
            return Result<UsaFreightInvoiceLegacyDto>.Failure("Error al cancelar, contacte a soporte");
        if (string.IsNullOrWhiteSpace(invoice.FiscalUuid) || invoice.Status != FreightInvoiceStatus.Stamped)
            return Result<UsaFreightInvoiceLegacyDto>.Failure("Error al cancelar, contacte a soporte");

        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        invoice.Status = FreightInvoiceStatus.Cancelled;
        invoice.CancelledAtUtc = DateTime.UtcNow;
        invoice.CancelledByUser = actor;
        invoice.UpdatedAtUtc = DateTime.UtcNow;
        invoice.UpdatedBy = actor;

        var ext = await GetOrCreateUsaExtensionAsync(invoice, actor, ct);
        ext.UsaCancelledAtUtc = DateTime.UtcNow;
        ext.UsaCancellationUser = actor;
        ext.UpdatedAtUtc = DateTime.UtcNow;
        ext.UpdatedBy = actor;
        await _context.SaveChangesAsync(ct);

        return Result<UsaFreightInvoiceLegacyDto>.Success(
            await BuildUsaResultAsync(invoice, "Se canceló la factura", ct));
    }

    private async Task<FreightInvoiceUsaExtension> GetOrCreateUsaExtensionAsync(
        FreightInvoice invoice,
        string actor,
        CancellationToken ct)
    {
        var ext = await _context.FreightInvoiceUsaExtensions
            .FirstOrDefaultAsync(e => e.CompanyId == invoice.CompanyId && e.FreightInvoiceId == invoice.Id && !e.IsDeleted, ct);
        if (ext != null) return ext;

        ext = new FreightInvoiceUsaExtension
        {
            CompanyId = invoice.CompanyId,
            FreightInvoiceId = invoice.Id,
            CreatedBy = actor,
            CreatedAtUtc = DateTime.UtcNow
        };
        _context.FreightInvoiceUsaExtensions.Add(ext);
        return ext;
    }

    private async Task<UsaFreightInvoiceLegacyDto> BuildUsaResultAsync(
        FreightInvoice invoice,
        string message,
        CancellationToken ct)
    {
        var ext = await _context.FreightInvoiceUsaExtensions
            .AsNoTracking()
            .FirstOrDefaultAsync(e => e.CompanyId == invoice.CompanyId && e.FreightInvoiceId == invoice.Id && !e.IsDeleted, ct);

        return new UsaFreightInvoiceLegacyDto(
            invoice.Id,
            invoice.CompanyId,
            ext?.BusinessUnitId ?? 0,
            invoice.Serie,
            invoice.Folio,
            invoice.CustomerId,
            invoice.CustomerName,
            invoice.CustomerRfc,
            invoice.Currency,
            invoice.ExchangeRate,
            invoice.Subtotal,
            invoice.VatAmount,
            invoice.RetentionVatAmount,
            invoice.TotalAmount,
            invoice.Status.ToString(),
            ext?.SinTimbreFiscal ?? true,
            ext?.InternalControlUuid ?? invoice.FiscalUuid,
            ext?.PdfDocumentTokenSha256,
            invoice.Items.Count(i => !i.IsDeleted),
            ext?.Observations,
            message);
    }
}
