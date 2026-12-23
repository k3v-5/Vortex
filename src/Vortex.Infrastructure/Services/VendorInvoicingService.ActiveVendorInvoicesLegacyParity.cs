using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class VendorInvoicingService
{
    public async Task<Result<ActiveVendorInvoiceLegacyResultDto>> GetActiveVendorInvoiceLegacyAsync(
        int companyId,
        int id,
        CancellationToken cancellationToken = default)
    {
        var invoice = await _dbContext.VendorTaxInvoices
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id && x.CompanyId == companyId && !x.IsDeleted, cancellationToken);
        if (invoice == null)
            return Result<ActiveVendorInvoiceLegacyResultDto>.Failure($"Factura de proveedor #{id} no encontrada.");

        return Result<ActiveVendorInvoiceLegacyResultDto>.Success(MapVendorLegacyResult(invoice, string.Empty));
    }

    public async Task<Result<ActiveVendorInvoiceLegacyResultDto>> SaveActiveVendorInvoiceLegacyAsync(
        SaveActiveVendorInvoiceLegacyRequest request,
        CancellationToken cancellationToken = default)
    {
        if (request.CompanyId <= 0)
            return Result<ActiveVendorInvoiceLegacyResultDto>.Failure("Debe especificar una empresa válida.");

        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();

        if (request.UpdateObservationsOnly && request.Id > 0)
        {
            var existingObs = await _dbContext.VendorTaxInvoices
                .FirstOrDefaultAsync(x => x.Id == request.Id && x.CompanyId == request.CompanyId && !x.IsDeleted, cancellationToken);
            if (existingObs == null)
                return Result<ActiveVendorInvoiceLegacyResultDto>.Failure($"Factura de proveedor #{request.Id} no encontrada.");

            existingObs.Notes = request.Observations?.Trim().ToUpperInvariant();
            existingObs.UpdatedAtUtc = DateTime.UtcNow;
            existingObs.UpdatedBy = actor;
            await _dbContext.SaveChangesAsync(cancellationToken);

            return Result<ActiveVendorInvoiceLegacyResultDto>.Success(
                MapVendorLegacyResult(existingObs, "El registro fue actualizado en las observaciones."));
        }

        if (string.IsNullOrWhiteSpace(request.PaymentMethod) || request.PaymentMethod.Trim() == "-1")
            return Result<ActiveVendorInvoiceLegacyResultDto>.Failure("Seleccione un Método de Pago del catálogo es Requerido");

        if (!Enum.TryParse<VendorPaymentMethod>(request.PaymentMethod.Trim().ToUpperInvariant(), out var paymentMethod))
            return Result<ActiveVendorInvoiceLegacyResultDto>.Failure("Seleccione un Método de Pago del catálogo es Requerido");

        VendorTaxInvoice? invoice = null;
        if (request.Id > 0)
        {
            invoice = await _dbContext.VendorTaxInvoices
                .FirstOrDefaultAsync(x => x.Id == request.Id && x.CompanyId == request.CompanyId && !x.IsDeleted, cancellationToken);
            if (invoice == null)
                return Result<ActiveVendorInvoiceLegacyResultDto>.Failure($"Factura de proveedor #{request.Id} no encontrada.");

            if (invoice.StampedAtUtc.HasValue && !string.IsNullOrWhiteSpace(invoice.FiscalUuid))
                return Result<ActiveVendorInvoiceLegacyResultDto>.Failure("No puede modificar, La factura esta timbrada");
        }
        else
        {
            var count = await _dbContext.VendorTaxInvoices.CountAsync(x => x.CompanyId == request.CompanyId, cancellationToken);
            var series = string.IsNullOrWhiteSpace(request.Series) ? "FP" : request.Series.Trim().ToUpperInvariant();
            invoice = new VendorTaxInvoice
            {
                CompanyId = request.CompanyId,
                InternalFolio = $"CXP-{DateTime.UtcNow:yyyyMM}-{(count + 1):D5}",
                Series = series,
                InvoiceFolio = string.IsNullOrWhiteSpace(request.InvoiceFolio) ? $"{count + 1}" : request.InvoiceFolio.Trim().ToUpperInvariant(),
                FiscalUuid = string.Empty,
                IssuedAtUtc = DateTime.UtcNow,
                SatStatus = VendorInvoiceSatStatus.PendienteValidacion,
                Blacklist69BStatus = VendorTaxBlacklistStatus.Limpio,
                ApprovalStatus = VendorInvoiceApprovalStatus.PendienteRevision,
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = actor
            };
            _dbContext.VendorTaxInvoices.Add(invoice);
        }

        invoice.VendorId = request.VendorId;
        invoice.VendorRfc = request.VendorRfc.Trim().ToUpperInvariant();
        invoice.VendorLegalName = request.VendorLegalName.Trim().ToUpperInvariant();
        invoice.PaymentMethod = paymentMethod;
        invoice.PaymentFormCode = string.IsNullOrWhiteSpace(request.PaymentFormCode) ? "99" : request.PaymentFormCode.Trim();
        invoice.CurrencyCode = string.IsNullOrWhiteSpace(request.CurrencyCode) ? "MXN" : request.CurrencyCode.Trim().ToUpperInvariant();
        invoice.ExchangeRate = request.ExchangeRate;
        invoice.SubtotalAmount = request.SubtotalAmount;
        invoice.IvaAmount = request.IvaAmount;
        invoice.IvaWithholdingAmount = request.IvaWithholdingAmount;
        invoice.TotalAmount = request.TotalAmount;
        invoice.OutstandingBalance = request.TotalAmount;
        invoice.Notes = request.Observations?.Trim().ToUpperInvariant();
        invoice.UpdatedAtUtc = DateTime.UtcNow;
        invoice.UpdatedBy = actor;

        await _dbContext.SaveChangesAsync(cancellationToken);
        return Result<ActiveVendorInvoiceLegacyResultDto>.Success(MapVendorLegacyResult(invoice, "Registro Guardado."));
    }

    public async Task<Result<ActiveVendorInvoiceLegacyResultDto>> AddVendorInvoiceLocalTaxLegacyAsync(
        int invoiceId,
        AddVendorInvoiceLocalTaxRequest request,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(request.TaxName))
            return Result<ActiveVendorInvoiceLegacyResultDto>.Failure("Impuesto es obligatorio");

        var invoice = await _dbContext.VendorTaxInvoices
            .FirstOrDefaultAsync(x => x.Id == invoiceId && x.CompanyId == request.CompanyId && !x.IsDeleted, cancellationToken);
        if (invoice == null)
            return Result<ActiveVendorInvoiceLegacyResultDto>.Failure($"Factura de proveedor #{invoiceId} no encontrada.");

        if (invoice.StampedAtUtc.HasValue && !string.IsNullOrWhiteSpace(invoice.FiscalUuid))
            return Result<ActiveVendorInvoiceLegacyResultDto>.Failure("No puede modificar este registro porque ya esta timbrado");

        var taxType = string.Equals(request.TaxType?.Trim(), "RETENCION", StringComparison.OrdinalIgnoreCase)
            ? "RETENCION"
            : "TRASLADO";
        var taxAmount = Math.Round(request.BaseAmount * (request.RatePercentage / 100m), 2);
        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();

        _dbContext.VendorInvoiceLocalTaxes.Add(new VendorInvoiceLocalTax
        {
            CompanyId = request.CompanyId,
            VendorTaxInvoiceId = invoice.Id,
            TaxName = request.TaxName.Trim().ToUpperInvariant(),
            TaxType = taxType,
            RatePercentage = request.RatePercentage,
            BaseAmount = request.BaseAmount,
            TaxAmount = taxAmount,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = actor
        });

        await _dbContext.SaveChangesAsync(cancellationToken);

        var taxes = await _dbContext.VendorInvoiceLocalTaxes
            .AsNoTracking()
            .Where(t => t.CompanyId == invoice.CompanyId && t.VendorTaxInvoiceId == invoice.Id && !t.IsDeleted)
            .ToListAsync(cancellationToken);

        var netOther = taxes.Sum(t => t.TaxType == "RETENCION" ? -t.TaxAmount : t.TaxAmount);
        invoice.OtherTaxesAmount = netOther;
        invoice.TotalAmount = invoice.SubtotalAmount + invoice.IvaAmount - invoice.IvaWithholdingAmount + netOther;
        invoice.OutstandingBalance = Math.Max(0m, invoice.TotalAmount - invoice.PaidAmount);
        invoice.UpdatedAtUtc = DateTime.UtcNow;
        invoice.UpdatedBy = actor;
        await _dbContext.SaveChangesAsync(cancellationToken);

        return Result<ActiveVendorInvoiceLegacyResultDto>.Success(MapVendorLegacyResult(invoice, "Registro Guardado."));
    }

    public async Task<Result<ActiveVendorInvoiceLegacyResultDto>> StampActiveVendorInvoiceLegacyAsync(
        int invoiceId,
        StampActiveVendorInvoiceLegacyRequest request,
        CancellationToken cancellationToken = default)
    {
        var invoice = await _dbContext.VendorTaxInvoices
            .Include(x => x.Items)
            .FirstOrDefaultAsync(x => x.Id == invoiceId && x.CompanyId == request.CompanyId && !x.IsDeleted, cancellationToken);
        if (invoice == null)
            return Result<ActiveVendorInvoiceLegacyResultDto>.Failure("Debe seleccionar una factura para poder timbrar");

        if (invoice.StampedAtUtc.HasValue && !string.IsNullOrWhiteSpace(invoice.FiscalUuid))
            return Result<ActiveVendorInvoiceLegacyResultDto>.Failure("No puede modificar, La factura esta timbrada");

        if ((invoice.CurrencyCode != "MXN" && invoice.ExchangeRate <= 1.0m) || invoice.ExchangeRate <= 0m)
            return Result<ActiveVendorInvoiceLegacyResultDto>.Failure("Indique el tipo de cambio correcto, según la moneda especificada.");

        if (invoice.Items.Count == 0)
            return Result<ActiveVendorInvoiceLegacyResultDto>.Failure("No se puede facturar sin conceptos.");

        if (request.ExpectedLinkedOrdersTotal.HasValue)
        {
            var itemsSubtotal = invoice.Items.Sum(i => i.Subtotal);
            if (Math.Abs(request.ExpectedLinkedOrdersTotal.Value - itemsSubtotal) > 0.01m)
                return Result<ActiveVendorInvoiceLegacyResultDto>.Failure("¡La suma de los importes de los Pedidos debe ser igual al detalle de la Factura, favor de verificar!");
        }

        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        invoice.FiscalUuid = Guid.NewGuid().ToString().ToUpperInvariant();
        invoice.StampedAtUtc = DateTime.UtcNow;
        invoice.SatStatus = VendorInvoiceSatStatus.Vigente;
        invoice.SatValidationDateUtc = DateTime.UtcNow;
        invoice.ApprovalStatus = VendorInvoiceApprovalStatus.Aprobada;
        invoice.ApprovedByUsername = actor;
        invoice.ApprovedAtUtc = DateTime.UtcNow;
        invoice.UpdatedAtUtc = DateTime.UtcNow;
        invoice.UpdatedBy = actor;

        await _dbContext.SaveChangesAsync(cancellationToken);
        return Result<ActiveVendorInvoiceLegacyResultDto>.Success(MapVendorLegacyResult(invoice, "Se timbró la factura"));
    }

    private static ActiveVendorInvoiceLegacyResultDto MapVendorLegacyResult(VendorTaxInvoice invoice, string message)
    {
        return new ActiveVendorInvoiceLegacyResultDto(
            invoice.Id,
            invoice.InternalFolio,
            invoice.InvoiceFolio,
            invoice.FiscalUuid,
            invoice.ApprovalStatus.ToString(),
            invoice.SubtotalAmount,
            invoice.IvaAmount,
            invoice.OtherTaxesAmount,
            invoice.TotalAmount,
            message);
    }
}
