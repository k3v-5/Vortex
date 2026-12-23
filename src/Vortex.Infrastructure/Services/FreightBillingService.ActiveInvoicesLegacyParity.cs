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

public partial class FreightBillingService
{
    public async Task<Result<ActiveFreightInvoiceLegacyResultDto>> GetActiveFreightInvoiceLegacyAsync(
        int companyId,
        int id,
        CancellationToken ct = default)
    {
        var invoice = await _context.FreightInvoices
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.CompanyId == companyId && x.Id == id && !x.IsDeleted, ct);
        if (invoice == null)
            return Result<ActiveFreightInvoiceLegacyResultDto>.Failure($"Factura #{id} no encontrada.");

        return Result<ActiveFreightInvoiceLegacyResultDto>.Success(await BuildActiveInvoiceLegacyResultAsync(invoice, string.Empty, ct));
    }

    public async Task<Result<ActiveFreightInvoiceLegacyResultDto>> SaveActiveFreightInvoiceLegacyAsync(
        SaveActiveFreightInvoiceLegacyRequest request,
        CancellationToken ct = default)
    {
        if (request.CompanyId <= 0)
            return Result<ActiveFreightInvoiceLegacyResultDto>.Failure("Debe especificar una empresa válida.");

        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        var variant = string.IsNullOrWhiteSpace(request.VariantCode) ? "V1" : request.VariantCode.Trim().ToUpperInvariant();

        if (request.UpdateObservationsOnly && request.Id > 0)
        {
            var existing = await _context.FreightInvoices
                .FirstOrDefaultAsync(x => x.Id == request.Id && x.CompanyId == request.CompanyId && !x.IsDeleted, ct);
            if (existing == null)
                return Result<ActiveFreightInvoiceLegacyResultDto>.Failure($"Factura #{request.Id} no encontrada.");

            var extObs = await GetOrCreateExtensionAsync(existing, variant, actor, ct);
            extObs.Observations = request.Observations?.Trim().ToUpperInvariant();
            extObs.UpdatedAtUtc = DateTime.UtcNow;
            extObs.UpdatedBy = actor;
            await _context.SaveChangesAsync(ct);

            return Result<ActiveFreightInvoiceLegacyResultDto>.Success(
                await BuildActiveInvoiceLegacyResultAsync(existing, "El registro fue actualizado en las observaciones.", ct));
        }

        if (string.IsNullOrWhiteSpace(request.PaymentMethod) || request.PaymentMethod.Trim() == "-1")
            return Result<ActiveFreightInvoiceLegacyResultDto>.Failure("Seleccione un Método de Pago del catálogo es Requerido");

        var exportacion = string.IsNullOrWhiteSpace(request.Exportacion) || request.Exportacion.Trim() == "0"
            ? "01"
            : request.Exportacion.Trim();

        if (request.IsComercioExterior && exportacion != "03")
        {
            if (string.IsNullOrWhiteSpace(request.CertificadoOrigenCce)
                || !request.TipoCambioCce.HasValue || request.TipoCambioCce.Value <= 0
                || string.IsNullOrWhiteSpace(request.ClavePedimentoCce)
                || string.IsNullOrWhiteSpace(request.IncotermCce) || request.IncotermCce.Trim() == "0"
                || !request.TotalCce.HasValue || request.TotalCce.Value <= 0
                || !request.DestinatarioCceId.HasValue || request.DestinatarioCceId.Value <= 0)
            {
                return Result<ActiveFreightInvoiceLegacyResultDto>.Failure("Favor de llenar todos los campos de comercio exterior.");
            }
        }

        FreightInvoice? invoice = null;
        if (request.Id > 0)
        {
            invoice = await _context.FreightInvoices
                .FirstOrDefaultAsync(x => x.Id == request.Id && x.CompanyId == request.CompanyId && !x.IsDeleted, ct);
            if (invoice == null)
                return Result<ActiveFreightInvoiceLegacyResultDto>.Failure($"Factura #{request.Id} no encontrada.");
            if (invoice.Status == FreightInvoiceStatus.Stamped)
                return Result<ActiveFreightInvoiceLegacyResultDto>.Failure("No puede modificar, La factura esta timbrada");
        }
        else
        {
            var count = await _context.FreightInvoices.CountAsync(x => x.CompanyId == request.CompanyId, ct);
            var serie = string.IsNullOrWhiteSpace(request.Serie) ? "F" : request.Serie.Trim().ToUpperInvariant();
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
        invoice.CustomerName = request.CustomerName.Trim().ToUpperInvariant();
        invoice.CustomerRfc = request.CustomerRfc.Trim().ToUpperInvariant();
        invoice.PaymentMethod = request.PaymentMethod.Trim().ToUpperInvariant();
        invoice.PaymentForm = string.IsNullOrWhiteSpace(request.PaymentForm) ? "99" : request.PaymentForm.Trim();
        invoice.CfdiUse = string.IsNullOrWhiteSpace(request.CfdiUse) ? "G03" : request.CfdiUse.Trim().ToUpperInvariant();
        invoice.Currency = string.IsNullOrWhiteSpace(request.Currency) ? "MXN" : request.Currency.Trim().ToUpperInvariant();
        invoice.ExchangeRate = request.ExchangeRate > 0 ? request.ExchangeRate : 1.0m;
        invoice.HasCartaPorteComplement = request.HasCartaPorteComplement;
        invoice.UpdatedAtUtc = DateTime.UtcNow;
        invoice.UpdatedBy = actor;
        await _context.SaveChangesAsync(ct);

        var ext = await GetOrCreateExtensionAsync(invoice, variant, actor, ct);
        ext.VariantCode = variant;
        ext.Exportacion = exportacion;
        ext.IsComercioExterior = request.IsComercioExterior;
        ext.ClavePedimentoCce = request.ClavePedimentoCce?.Trim().ToUpperInvariant();
        ext.CertificadoOrigenCce = request.CertificadoOrigenCce?.Trim().ToUpperInvariant();
        ext.IncotermCce = request.IncotermCce?.Trim().ToUpperInvariant();
        ext.TipoCambioCce = request.TipoCambioCce;
        ext.TotalCce = request.TotalCce;
        ext.DestinatarioCceId = request.DestinatarioCceId;
        ext.Observations = request.Observations?.Trim().ToUpperInvariant();
        ext.UpdatedAtUtc = DateTime.UtcNow;
        ext.UpdatedBy = actor;
        await _context.SaveChangesAsync(ct);

        return Result<ActiveFreightInvoiceLegacyResultDto>.Success(
            await BuildActiveInvoiceLegacyResultAsync(invoice, "Registro Guardado.", ct));
    }

    public async Task<Result<ActiveFreightInvoiceLegacyResultDto>> SaveFreightInvoiceAnnexLegacyAsync(
        int invoiceId,
        SaveFreightInvoiceAnnexRequest request,
        CancellationToken ct = default)
    {
        var invoice = await _context.FreightInvoices
            .FirstOrDefaultAsync(x => x.Id == invoiceId && x.CompanyId == request.CompanyId && !x.IsDeleted, ct);
        if (invoice == null)
            return Result<ActiveFreightInvoiceLegacyResultDto>.Failure($"Factura #{invoiceId} no encontrada.");

        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        var ext = await GetOrCreateExtensionAsync(invoice, "V2", actor, ct);
        ext.VariantCode = "V2";
        ext.AnnexOperator = request.AnnexOperator?.Trim().ToUpperInvariant();
        ext.AnnexPlates = request.AnnexPlates?.Trim().ToUpperInvariant();
        ext.AnnexOrigin = request.AnnexOrigin?.Trim().ToUpperInvariant();
        ext.AnnexDestination = request.AnnexDestination?.Trim().ToUpperInvariant();
        ext.AnnexProduct = request.AnnexProduct?.Trim().ToUpperInvariant();
        ext.AnnexHolderPass = request.AnnexHolderPass?.Trim().ToUpperInvariant();
        ext.AnnexNotes = request.AnnexNotes?.Trim().ToUpperInvariant();
        ext.AnnexStopover = request.AnnexStopover?.Trim().ToUpperInvariant();
        ext.AnnexVehicle = request.AnnexVehicle?.Trim().ToUpperInvariant();
        ext.UpdatedAtUtc = DateTime.UtcNow;
        ext.UpdatedBy = actor;
        await _context.SaveChangesAsync(ct);

        return Result<ActiveFreightInvoiceLegacyResultDto>.Success(
            await BuildActiveInvoiceLegacyResultAsync(invoice, "El registro fue actualizado en la Descripcion Anexa.", ct));
    }

    public async Task<Result<ActiveFreightInvoiceLegacyResultDto>> StampActiveFreightInvoiceLegacyAsync(
        int invoiceId,
        StampActiveFreightInvoiceLegacyRequest request,
        CancellationToken ct = default)
    {
        var invoice = await _context.FreightInvoices
            .Include(x => x.Items)
            .FirstOrDefaultAsync(x => x.Id == invoiceId && x.CompanyId == request.CompanyId && !x.IsDeleted, ct);
        if (invoice == null)
            return Result<ActiveFreightInvoiceLegacyResultDto>.Failure("Debe seleccionar una factura para poder timbrar");

        if (invoice.Status == FreightInvoiceStatus.Stamped)
            return Result<ActiveFreightInvoiceLegacyResultDto>.Failure("No puede modificar, La factura esta timbrada");

        var delinquentRule = await _context.WorkflowActiveValidationRules
            .AsNoTracking()
            .FirstOrDefaultAsync(r =>
                r.CompanyId == request.CompanyId &&
                r.ValidationRuleCode == "VALIDA_BLOQUEO_EN_TIMBRADO_A_CLIENTES_MOROSOS" &&
                !r.IsDeleted, ct);

        if (delinquentRule == null || delinquentRule.IsActiveForCompany)
        {
            var isMoroso = await _context.CustomerCreditProfiles
                .AsNoTracking()
                .AnyAsync(p => p.CustomerId == invoice.CustomerId && p.IsCreditBlocked && !p.IsDeleted, ct);
            if (isMoroso)
                return Result<ActiveFreightInvoiceLegacyResultDto>.Failure("No se puede Timbrar la factura porque es un cliente Moroso.");
        }

        if (invoice.Currency != "MXN" && invoice.ExchangeRate <= 1.0m)
            return Result<ActiveFreightInvoiceLegacyResultDto>.Failure("Indique el tipo de cambio correcto, según la moneda especificada.");

        if (invoice.ExchangeRate <= 0m)
            return Result<ActiveFreightInvoiceLegacyResultDto>.Failure("Indique el tipo de cambio correcto, según la moneda especificada.");

        var activeItems = invoice.Items.Where(i => !i.IsDeleted).ToList();
        if (activeItems.Count == 0)
            return Result<ActiveFreightInvoiceLegacyResultDto>.Failure("No se puede facturar sin conceptos.");

        if (request.ExpectedLinkedOrdersTotal.HasValue)
        {
            var itemsSubtotal = activeItems.Sum(i => i.Subtotal);
            if (Math.Abs(request.ExpectedLinkedOrdersTotal.Value - itemsSubtotal) > 0.01m)
                return Result<ActiveFreightInvoiceLegacyResultDto>.Failure("¡La suma de los importes de los Pedidos debe ser igual al detalle de la Factura, favor de verificar!");
        }

        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        invoice.HasCartaPorteComplement = !request.WithoutCartaPorte;
        invoice.FiscalUuid = Guid.NewGuid().ToString().ToUpperInvariant();
        invoice.TimbradoAtUtc = DateTime.UtcNow;
        invoice.Status = FreightInvoiceStatus.Stamped;
        invoice.UpdatedAtUtc = DateTime.UtcNow;
        invoice.UpdatedBy = actor;
        await _context.SaveChangesAsync(ct);

        return Result<ActiveFreightInvoiceLegacyResultDto>.Success(
            await BuildActiveInvoiceLegacyResultAsync(invoice, "Se timbró la factura", ct));
    }

    private async Task<FreightInvoiceLegacyExtension> GetOrCreateExtensionAsync(
        FreightInvoice invoice,
        string variantCode,
        string actor,
        CancellationToken ct)
    {
        var ext = await _context.FreightInvoiceLegacyExtensions
            .FirstOrDefaultAsync(e => e.CompanyId == invoice.CompanyId && e.FreightInvoiceId == invoice.Id && !e.IsDeleted, ct);
        if (ext != null)
            return ext;

        ext = new FreightInvoiceLegacyExtension
        {
            CompanyId = invoice.CompanyId,
            FreightInvoiceId = invoice.Id,
            VariantCode = variantCode,
            Exportacion = "01",
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = actor
        };
        _context.FreightInvoiceLegacyExtensions.Add(ext);
        return ext;
    }

    private async Task<ActiveFreightInvoiceLegacyResultDto> BuildActiveInvoiceLegacyResultAsync(
        FreightInvoice invoice,
        string message,
        CancellationToken ct)
    {
        var ext = await _context.FreightInvoiceLegacyExtensions
            .AsNoTracking()
            .FirstOrDefaultAsync(e => e.CompanyId == invoice.CompanyId && e.FreightInvoiceId == invoice.Id && !e.IsDeleted, ct);

        var localTaxes = await _context.FreightInvoiceLocalTaxes
            .AsNoTracking()
            .Where(t => t.CompanyId == invoice.CompanyId && t.FreightInvoiceId == invoice.Id && !t.IsDeleted)
            .ToListAsync(ct);

        var netLocalTaxes = localTaxes.Sum(t => t.TaxType == "RETENCION" ? -t.TaxAmount : t.TaxAmount);
        string? annexSummary = ext == null || string.IsNullOrWhiteSpace(ext.AnnexOperator)
            ? null
            : $"{ext.AnnexOperator}|{ext.AnnexPlates}|{ext.AnnexOrigin}-{ext.AnnexDestination}";

        return new ActiveFreightInvoiceLegacyResultDto(
            invoice.Id,
            invoice.Folio,
            ext?.VariantCode ?? "V1",
            invoice.Status.ToString(),
            invoice.FiscalUuid,
            invoice.Subtotal,
            invoice.VatAmount,
            invoice.RetentionVatAmount,
            netLocalTaxes,
            invoice.TotalAmount,
            ext?.IsComercioExterior ?? false,
            annexSummary,
            message);
    }
}
