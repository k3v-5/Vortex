using System;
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
    public async Task<Result<ActiveFreightInvoiceLegacyResultDto>> AddFreightInvoiceLocalTaxLegacyAsync(
        int invoiceId,
        AddFreightInvoiceLocalTaxRequest request,
        CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(request.TaxName))
            return Result<ActiveFreightInvoiceLegacyResultDto>.Failure("Impuesto es obligatorio");

        var invoice = await _context.FreightInvoices
            .FirstOrDefaultAsync(x => x.Id == invoiceId && x.CompanyId == request.CompanyId && !x.IsDeleted, ct);
        if (invoice == null)
            return Result<ActiveFreightInvoiceLegacyResultDto>.Failure($"Factura #{invoiceId} no encontrada.");

        if (invoice.Status == FreightInvoiceStatus.Stamped)
            return Result<ActiveFreightInvoiceLegacyResultDto>.Failure("No puede modificar este registro porque ya esta timbrado");

        var taxType = string.Equals(request.TaxType?.Trim(), "RETENCION", StringComparison.OrdinalIgnoreCase)
            ? "RETENCION"
            : "TRASLADO";
        var amount = Math.Round(request.BaseAmount * (request.RatePercentage / 100m), 2);
        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();

        _context.FreightInvoiceLocalTaxes.Add(new FreightInvoiceLocalTax
        {
            CompanyId = request.CompanyId,
            FreightInvoiceId = invoice.Id,
            TaxName = request.TaxName.Trim().ToUpperInvariant(),
            TaxType = taxType,
            RatePercentage = request.RatePercentage,
            BaseAmount = request.BaseAmount,
            TaxAmount = amount,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = actor
        });

        await _context.SaveChangesAsync(ct);

        var localTaxes = await _context.FreightInvoiceLocalTaxes
            .AsNoTracking()
            .Where(t => t.CompanyId == invoice.CompanyId && t.FreightInvoiceId == invoice.Id && !t.IsDeleted)
            .ToListAsync(ct);
        var netLocal = localTaxes.Sum(t => t.TaxType == "RETENCION" ? -t.TaxAmount : t.TaxAmount);
        invoice.TotalAmount = invoice.Subtotal + invoice.VatAmount - invoice.RetentionVatAmount + netLocal;
        invoice.UpdatedAtUtc = DateTime.UtcNow;
        invoice.UpdatedBy = actor;
        await _context.SaveChangesAsync(ct);

        return Result<ActiveFreightInvoiceLegacyResultDto>.Success(
            await BuildActiveInvoiceLegacyResultAsync(invoice, "Registro Guardado.", ct));
    }

    public async Task<Result<ActiveFreightInvoiceLegacyResultDto>> AddFreightInvoiceCceMerchandiseLegacyAsync(
        int invoiceId,
        AddFreightInvoiceCceMerchandiseRequest request,
        CancellationToken ct = default)
    {
        var invoice = await _context.FreightInvoices
            .FirstOrDefaultAsync(x => x.Id == invoiceId && x.CompanyId == request.CompanyId && !x.IsDeleted, ct);
        if (invoice == null)
            return Result<ActiveFreightInvoiceLegacyResultDto>.Failure("Se debe crear la factura antes de agregar mercancías.");

        if (invoice.Status == FreightInvoiceStatus.Stamped)
            return Result<ActiveFreightInvoiceLegacyResultDto>.Failure("No puede modificar este registro porque ya esta timbrado");

        if (string.IsNullOrWhiteSpace(request.TariffFraction)
            || string.IsNullOrWhiteSpace(request.ProductDescription)
            || string.IsNullOrWhiteSpace(request.CustomsUnit)
            || request.CustomsQuantity <= 0
            || request.CustomsUnitPrice <= 0)
        {
            return Result<ActiveFreightInvoiceLegacyResultDto>.Failure("Favor de llenar los campos obligatorios de mercancías.");
        }

        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        _context.FreightInvoiceCceMerchandises.Add(new FreightInvoiceCceMerchandise
        {
            CompanyId = request.CompanyId,
            FreightInvoiceId = invoice.Id,
            TariffFraction = request.TariffFraction.Trim().ToUpperInvariant(),
            IdentificationNumber = request.IdentificationNumber?.Trim().ToUpperInvariant(),
            ProductDescription = request.ProductDescription.Trim().ToUpperInvariant(),
            CustomsQuantity = request.CustomsQuantity,
            CustomsUnit = request.CustomsUnit.Trim().ToUpperInvariant(),
            CustomsUnitPrice = request.CustomsUnitPrice,
            UsdTotalValue = Math.Round(request.CustomsQuantity * request.CustomsUnitPrice, 2),
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = actor
        });

        await _context.SaveChangesAsync(ct);
        return Result<ActiveFreightInvoiceLegacyResultDto>.Success(
            await BuildActiveInvoiceLegacyResultAsync(invoice, "Se guardó la mercancía correctamente.", ct));
    }

    public async Task<Result<string>> ValidateFreightInvoiceDownloadEvidencesLegacyAsync(
        int companyId,
        int invoiceId,
        CancellationToken ct = default)
    {
        var invoice = await _context.FreightInvoices
            .Include(x => x.Items)
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == invoiceId && x.CompanyId == companyId && !x.IsDeleted, ct);
        if (invoice == null)
            return Result<string>.Failure($"Factura #{invoiceId} no encontrada.");

        if (!string.IsNullOrWhiteSpace(invoice.FiscalUuid))
        {
            var evidenceRule = await _context.WorkflowActiveValidationRules
                .AsNoTracking()
                .FirstOrDefaultAsync(r =>
                    r.CompanyId == companyId &&
                    r.ValidationRuleCode == "VALIDA_EVIDENCIAS_AL_DESCARGAR_XML_PDF" &&
                    !r.IsDeleted, ct);

            if (evidenceRule == null || evidenceRule.IsActiveForCompany)
            {
                var tripIds = invoice.Items
                    .Where(i => !i.IsDeleted && i.TripAssignmentId.HasValue)
                    .Select(i => i.TripAssignmentId!.Value)
                    .Distinct()
                    .ToList();

                if (tripIds.Count > 0)
                {
                    var orders = await _context.AssignmentOrders
                        .Include(o => o.Tracking)
                        .AsNoTracking()
                        .Where(o => o.CompanyId == companyId && tripIds.Contains(o.Id) && !o.IsDeleted)
                        .ToListAsync(ct);

                    var missingEvidence = orders.Count < tripIds.Count
                                          || orders.Any(o => o.Tracking == null || string.Equals(o.Tracking.EvidencesStatus, "SIN_EVIDENCIAS", StringComparison.OrdinalIgnoreCase));
                    if (missingEvidence)
                        return Result<string>.Failure("No se puede descargar porque falta adjuntar evidencias al viaje.");
                }
            }
        }

        return Result<string>.Success("Evidencias validadas para descarga XML/PDF.");
    }
}
