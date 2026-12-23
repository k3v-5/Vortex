using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class VendorAccountsPayableMatchingService
{
    public async Task<Result<VendorPurchaseInvoiceLegacyDto>> GetPurchaseInvoiceLegacyByIdAsync(
        int companyId,
        int id,
        CancellationToken ct = default)
    {
        var invoice = await _dbContext.VendorPayableInvoices
            .AsNoTracking()
            .FirstOrDefaultAsync(i => i.CompanyId == companyId && i.Id == id && !i.IsDeleted, ct);
        if (invoice == null)
            return Result<VendorPurchaseInvoiceLegacyDto>.Failure($"Factura de compra #{id} no encontrada.");

        return Result<VendorPurchaseInvoiceLegacyDto>.Success(
            await BuildPurchaseInvoiceLegacyDtoAsync(invoice, null, string.Empty, ct));
    }

    public async Task<Result<VendorPurchaseInvoiceLegacyDto>> SavePurchaseInvoiceLegacyAsync(
        SaveVendorPurchaseInvoiceLegacyRequest request,
        CancellationToken ct = default)
    {
        if (request.CompanyId <= 0)
            return Result<VendorPurchaseInvoiceLegacyDto>.Failure("Debe especificar una empresa válida.");

        if (await IsRuleActiveAsync(request.CompanyId, "OBLIGA_FECHA_TENTATIVA_PAGO_CXP", ct)
            && !request.TentativePaymentDateUtc.HasValue)
        {
            return Result<VendorPurchaseInvoiceLegacyDto>.Failure("Favor de capturar la <b>Fecha tentativa de Pago</b>.");
        }

        if (!request.DocumentDateUtc.HasValue)
            return Result<VendorPurchaseInvoiceLegacyDto>.Failure("Debe capturar la <b>Fecha</b>, por favor capture la Fecha e intentelo de nuevo");

        if (string.IsNullOrWhiteSpace(request.ConceptNotes))
            return Result<VendorPurchaseInvoiceLegacyDto>.Failure("Concepto de la CXP es requerido!");

        var policyClosed = await _dbContext.ErpAccountingPeriods.AnyAsync(
            p => p.CompanyId == request.CompanyId
                 && p.FiscalYear == request.PolicyDateUtc.Year
                 && p.PeriodMonth == request.PolicyDateUtc.Month
                 && p.IsClosed
                 && !p.IsDeleted,
            ct);
        if (policyClosed)
        {
            return Result<VendorPurchaseInvoiceLegacyDto>.Failure(request.Id > 0
                ? "La fecha de la poliza está en un periodo cerrado"
                : "No existe periodo abierto para la fecha de la poliza.");
        }

        var series = (request.Series ?? string.Empty).Trim().ToUpperInvariant();
        var folio = (request.Folio ?? string.Empty).Trim();
        var rfc = (request.VendorRfc ?? string.Empty).Trim().ToUpperInvariant();

        var dupExists = await _dbContext.VendorPayableInvoices.AnyAsync(
            i => i.CompanyId == request.CompanyId
                 && i.BeneficiaryId == request.BeneficiaryId
                 && i.InvoiceSeries == series
                 && i.InvoiceFolio == folio
                 && i.Id != request.Id
                 && !i.IsDeleted,
            ct);
        if (dupExists)
            return Result<VendorPurchaseInvoiceLegacyDto>.Failure("Serie y Factura del Proveedor ya Existe.");

        if (!request.IsWithoutXml && !request.HasXml && !request.IsVendorExemptFromXml)
            return Result<VendorPurchaseInvoiceLegacyDto>.Failure("La CxP requiere de un CFDI .");

        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        VendorPayableInvoice? invoice;
        if (request.Id > 0)
        {
            invoice = await _dbContext.VendorPayableInvoices
                .FirstOrDefaultAsync(i => i.CompanyId == request.CompanyId && i.Id == request.Id && !i.IsDeleted, ct);
            if (invoice == null)
                return Result<VendorPurchaseInvoiceLegacyDto>.Failure($"Factura de compra #{request.Id} no encontrada.");
        }
        else
        {
            invoice = new VendorPayableInvoice
            {
                CompanyId = request.CompanyId,
                BeneficiaryId = request.BeneficiaryId,
                VendorRfc = rfc,
                VendorName = request.VendorName.Trim().ToUpperInvariant(),
                InvoiceSeries = series,
                InvoiceFolio = folio,
                UuidFiscal = request.UuidFiscal?.Trim().ToUpperInvariant(),
                IssueDate = request.DocumentDateUtc.Value,
                DueDate = request.TentativePaymentDateUtc ?? request.DocumentDateUtc.Value.AddDays(30),
                ReceptionDate = DateTime.UtcNow,
                Currency = string.IsNullOrWhiteSpace(request.Currency) ? "MXN" : request.Currency.Trim().ToUpperInvariant(),
                ExchangeRate = request.ExchangeRate > 0 ? request.ExchangeRate : 1.0m,
                Status = "REGISTERED",
                CreatedBy = actor,
                CreatedAtUtc = DateTime.UtcNow
            };
            _dbContext.VendorPayableInvoices.Add(invoice);
        }

        invoice.Subtotal = request.Subtotal;
        invoice.TaxIva = request.TaxIva;
        invoice.TaxRetIva = request.TaxRetIva;
        invoice.TaxRetIsr = request.TaxRetIsr;
        invoice.TotalAmount = request.TotalAmount;
        invoice.CurrentBalance = Math.Max(0m, request.TotalAmount - invoice.PaidAmount);
        invoice.ExpenseConceptId = request.ExpenseConceptId;
        invoice.HasXml = request.HasXml;
        invoice.IsWithoutXml = request.IsWithoutXml;
        invoice.PaymentMethodSat = request.PaymentMethodSat;
        invoice.PaymentFormSat = request.PaymentFormSat;
        invoice.Notes = request.ConceptNotes.Trim().ToUpperInvariant();
        invoice.UpdatedAtUtc = DateTime.UtcNow;
        invoice.UpdatedBy = actor;
        await _dbContext.SaveChangesAsync(ct);

        var ext = await GetOrCreateLegacyExtensionAsync(invoice, actor, ct);
        ext.PurchaseOrderId = request.PurchaseOrderId;
        ext.MaintenanceWorkOrderId = request.MaintenanceWorkOrderId;
        ext.PolicyDateUtc = request.PolicyDateUtc;
        ext.DocumentDateUtc = request.DocumentDateUtc.Value;
        ext.TentativePaymentDateUtc = request.TentativePaymentDateUtc;
        ext.VendorAccountType = request.VendorAccountType?.Trim().ToUpperInvariant();
        ext.BeneficiaryBankAccountId = request.BeneficiaryBankAccountId;
        ext.SubtotalModified = request.SubtotalModified;
        ext.CfdiAdjustmentAmount = request.CfdiAdjustmentAmount;
        ext.IsPaidWithPettyCash = request.IsPaidWithPettyCash;
        ext.XmlReadMode = (request.XmlReadMode ?? string.Empty).Trim().ToUpperInvariant();
        ext.ConceptNotes = request.ConceptNotes.Trim().ToUpperInvariant();
        ext.UpdatedAtUtc = DateTime.UtcNow;
        ext.UpdatedBy = actor;
        await _dbContext.SaveChangesAsync(ct);

        var xmlWarning = EvaluateXmlMismatchWarning(request);
        return Result<VendorPurchaseInvoiceLegacyDto>.Success(
            await BuildPurchaseInvoiceLegacyDtoAsync(invoice, xmlWarning, "Datos de Factura Guardado", ct));
    }

    private async Task<bool> IsRuleActiveAsync(int companyId, string ruleCode, CancellationToken ct) =>
        await _dbContext.WorkflowActiveValidationRules.AnyAsync(
            r => r.CompanyId == companyId && r.ValidationRuleCode == ruleCode && r.IsActiveForCompany && !r.IsDeleted, ct);

    private async Task<VendorPayableLegacyExtension> GetOrCreateLegacyExtensionAsync(
        VendorPayableInvoice invoice,
        string actor,
        CancellationToken ct)
    {
        var ext = await _dbContext.VendorPayableLegacyExtensions
            .FirstOrDefaultAsync(e => e.CompanyId == invoice.CompanyId && e.VendorPayableInvoiceId == invoice.Id && !e.IsDeleted, ct);
        if (ext != null) return ext;

        ext = new VendorPayableLegacyExtension
        {
            CompanyId = invoice.CompanyId,
            VendorPayableInvoiceId = invoice.Id,
            PolicyDateUtc = invoice.IssueDate,
            DocumentDateUtc = invoice.IssueDate,
            CreatedBy = actor,
            CreatedAtUtc = DateTime.UtcNow
        };
        _dbContext.VendorPayableLegacyExtensions.Add(ext);
        return ext;
    }

    private static string? EvaluateXmlMismatchWarning(SaveVendorPurchaseInvoiceLegacyRequest req)
    {
        if (!req.HasXml || !req.XmlTotal.HasValue || !req.XmlSubtotal.HasValue) return null;

        var mode = (req.XmlReadMode ?? string.Empty).Trim().ToUpperInvariant();
        var fcTotal = Math.Round(req.TotalAmount, 2);
        var fcSub = Math.Round(req.Subtotal, 2);
        var baseXmlTotal = mode == "SOLOCOMBUSTIBLE" ? 0m : req.XmlTotal.Value;
        var baseXmlSub = mode == "SOLOCOMBUSTIBLE" ? 0m : req.XmlSubtotal.Value;

        if (!req.FuelSupplementTotal.HasValue)
        {
            if (req.XmlTotal.Value != fcTotal)
                return "El total de la Factura no corresponde con el XML";
        }
        else if (mode == "SOLOENCABEZADO" && baseXmlTotal != fcTotal)
        {
            return "El total de la Factura no corresponde con el XML";
        }
        else if ((baseXmlTotal + req.FuelSupplementTotal.Value) != fcTotal)
        {
            return "El total de la Factura no corresponde con el XML";
        }

        if (!req.FuelSupplementSubtotal.HasValue)
        {
            if (req.XmlSubtotal.Value != fcSub)
                return "El SubTotal de la Factura no corresponde con el XML";
        }
        else if (mode != "SOLOENCABEZADO" && (baseXmlSub + req.FuelSupplementSubtotal.Value) != fcSub)
        {
            return "El SubTotal de la Factura no corresponde con el XML";
        }

        return null;
    }

    private async Task<VendorPurchaseInvoiceLegacyDto> BuildPurchaseInvoiceLegacyDtoAsync(
        VendorPayableInvoice invoice,
        string? xmlWarning,
        string message,
        CancellationToken ct)
    {
        var ext = await _dbContext.VendorPayableLegacyExtensions
            .AsNoTracking()
            .FirstOrDefaultAsync(e => e.CompanyId == invoice.CompanyId && e.VendorPayableInvoiceId == invoice.Id && !e.IsDeleted, ct);
        var costCenters = await _dbContext.VendorPayableCostCenterAllocations
            .AsNoTracking()
            .Where(c => c.CompanyId == invoice.CompanyId && c.VendorPayableInvoiceId == invoice.Id && !c.IsDeleted)
            .OrderBy(c => c.Id)
            .Select(c => new VendorPayableCostCenterDto(c.Id, c.VendorPayableInvoiceId, c.CostCenterCode, c.CostCenterName, c.Percentage, c.Amount, c.Notes))
            .ToListAsync(ct);

        return new VendorPurchaseInvoiceLegacyDto(
            invoice.Id,
            invoice.CompanyId,
            invoice.InvoiceSeries,
            invoice.InvoiceFolio,
            invoice.BeneficiaryId,
            invoice.VendorRfc,
            invoice.VendorName,
            ext?.DocumentDateUtc ?? invoice.IssueDate,
            ext?.PolicyDateUtc ?? invoice.IssueDate,
            ext?.TentativePaymentDateUtc,
            ext?.MaintenanceWorkOrderId,
            ext?.VendorAccountType,
            invoice.Subtotal,
            ext?.SubtotalModified ?? invoice.Subtotal,
            ext?.CfdiAdjustmentAmount ?? 0m,
            invoice.TotalAmount,
            ext?.IsDeferred ?? false,
            ext?.IsNonCreditable ?? false,
            invoice.Status,
            ext?.AccountingStatus ?? "CAPTURADA",
            ext?.VendorPortalValidationStatus ?? "PENDIENTE",
            ext?.PolicyFolio,
            xmlWarning,
            costCenters,
            message);
    }
}
