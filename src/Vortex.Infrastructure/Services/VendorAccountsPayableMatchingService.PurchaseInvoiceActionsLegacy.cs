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
    public async Task<Result<VendorPurchaseInvoiceLegacyDto>> SavePurchaseInvoiceCostCenterLegacyAsync(
        SaveVendorPayableCostCenterRequest request,
        CancellationToken ct = default)
    {
        var invoice = await _dbContext.VendorPayableInvoices
            .FirstOrDefaultAsync(i => i.CompanyId == request.CompanyId && i.Id == request.VendorPayableInvoiceId && !i.IsDeleted, ct);
        if (invoice == null)
            return Result<VendorPurchaseInvoiceLegacyDto>.Failure("Ocurrió un error al intentar agregar el centro de costo, intente de nuevo mas tarde o contacte a soporte, por favor.");

        if (string.IsNullOrWhiteSpace(request.CostCenterCode) || string.IsNullOrWhiteSpace(request.CostCenterName))
            return Result<VendorPurchaseInvoiceLegacyDto>.Failure("Ocurrió un error al intentar agregar el centro de costo, intente de nuevo mas tarde o contacte a soporte, por favor.");

        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        VendorPayableCostCenterAllocation? allocation = null;
        if (request.Id > 0)
        {
            allocation = await _dbContext.VendorPayableCostCenterAllocations
                .FirstOrDefaultAsync(c => c.CompanyId == request.CompanyId && c.Id == request.Id && c.VendorPayableInvoiceId == invoice.Id && !c.IsDeleted, ct);
        }

        if (allocation == null)
        {
            allocation = new VendorPayableCostCenterAllocation
            {
                CompanyId = request.CompanyId,
                VendorPayableInvoiceId = invoice.Id,
                CreatedBy = actor,
                CreatedAtUtc = DateTime.UtcNow
            };
            _dbContext.VendorPayableCostCenterAllocations.Add(allocation);
        }

        allocation.CostCenterCode = request.CostCenterCode.Trim().ToUpperInvariant();
        allocation.CostCenterName = request.CostCenterName.Trim().ToUpperInvariant();
        allocation.Percentage = request.Percentage;
        allocation.Amount = request.Amount;
        allocation.Notes = request.Notes?.Trim().ToUpperInvariant();
        allocation.UpdatedAtUtc = DateTime.UtcNow;
        allocation.UpdatedBy = actor;
        await _dbContext.SaveChangesAsync(ct);

        return Result<VendorPurchaseInvoiceLegacyDto>.Success(
            await BuildPurchaseInvoiceLegacyDtoAsync(invoice, null, "Centro de costo guardado correctamente.", ct));
    }

    public Task<Result<VendorPurchaseInvoiceLegacyDto>> TogglePurchaseInvoiceDeferredLegacyAsync(
        int invoiceId,
        ToggleVendorPayableFlagRequest request,
        CancellationToken ct = default) =>
        UpdatePayableExtensionFlagAsync(invoiceId, request, isDeferred: true, ct);

    public Task<Result<VendorPurchaseInvoiceLegacyDto>> TogglePurchaseInvoiceNonCreditableLegacyAsync(
        int invoiceId,
        ToggleVendorPayableFlagRequest request,
        CancellationToken ct = default) =>
        UpdatePayableExtensionFlagAsync(invoiceId, request, isDeferred: false, ct);

    private async Task<Result<VendorPurchaseInvoiceLegacyDto>> UpdatePayableExtensionFlagAsync(
        int invoiceId,
        ToggleVendorPayableFlagRequest request,
        bool isDeferred,
        CancellationToken ct)
    {
        var invoice = await _dbContext.VendorPayableInvoices
            .FirstOrDefaultAsync(i => i.CompanyId == request.CompanyId && i.Id == invoiceId && !i.IsDeleted, ct);
        if (invoice == null)
            return Result<VendorPurchaseInvoiceLegacyDto>.Failure("Ocurrió un error al realizar la acción, por favor, contacte al soporte. [ERR_SET_GDCXP]");

        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        var ext = await GetOrCreateLegacyExtensionAsync(invoice, actor, ct);
        if (isDeferred)
            ext.IsDeferred = request.Value;
        else
            ext.IsNonCreditable = request.Value;
        ext.UpdatedAtUtc = DateTime.UtcNow;
        ext.UpdatedBy = actor;
        await _dbContext.SaveChangesAsync(ct);

        var msg = isDeferred
            ? (request.Value ? "CxP marcada como diferida." : "CxP desmarcada de diferida.")
            : (request.Value ? "CxP marcada como no acreditable." : "CxP marcada como acreditable.");
        return Result<VendorPurchaseInvoiceLegacyDto>.Success(
            await BuildPurchaseInvoiceLegacyDtoAsync(invoice, null, msg, ct));
    }

    public async Task<Result<VendorPurchaseInvoiceLegacyDto>> PostOrAuthorizePurchaseInvoiceLegacyAsync(
        int invoiceId,
        PostVendorPayablePolicyRequest request,
        CancellationToken ct = default)
    {
        var invoice = await _dbContext.VendorPayableInvoices
            .FirstOrDefaultAsync(i => i.CompanyId == request.CompanyId && i.Id == invoiceId && !i.IsDeleted, ct);
        if (invoice == null)
            return Result<VendorPurchaseInvoiceLegacyDto>.Failure($"Factura de compra #{invoiceId} no encontrada.");

        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        var ext = await GetOrCreateLegacyExtensionAsync(invoice, actor, ct);

        if (await IsRuleActiveAsync(request.CompanyId, "NO_PERMITIR_CONTABILIZAR_SIN_CUENTA_PROVEEDOR_O_ACREEDOR", ct)
            && string.IsNullOrWhiteSpace(ext.VendorAccountType))
        {
            return Result<VendorPurchaseInvoiceLegacyDto>.Failure(request.ApplyAccounting
                ? "Agregar el tipo de proveedor o acreedor para poder contabilizar."
                : "Agregar el tipo de proveedor o acreedor para poder contabilizar después de autorizar.");
        }

        if (await IsRuleActiveAsync(request.CompanyId, "OBLIGA_FECHA_TENTATIVA_PAGO_CXP", ct)
            && !ext.TentativePaymentDateUtc.HasValue)
        {
            return Result<VendorPurchaseInvoiceLegacyDto>.Failure("Favor de capturar la <b>Fecha tentativa de Pago</b>.");
        }

        if (request.ApplyAccounting && await IsRuleActiveAsync(request.CompanyId, "VALIDA_CENTRO_COSTO_REQUERIDO_CONTABILIZAR_CXP", ct))
        {
            var hasCostCenter = await _dbContext.VendorPayableCostCenterAllocations
                .AnyAsync(c => c.CompanyId == request.CompanyId && c.VendorPayableInvoiceId == invoice.Id && !c.IsDeleted, ct);
            if (!hasCostCenter)
                return Result<VendorPurchaseInvoiceLegacyDto>.Failure("Es necesario capturar el centro de costo para contabilizar");
        }

        var policyDate = ext.PolicyDateUtc;
        var hasClosedOrSubsequent = await _dbContext.ErpAccountingPeriods.AnyAsync(
            p => p.CompanyId == request.CompanyId
                 && p.IsClosed
                 && !p.IsDeleted
                 && (p.FiscalYear > policyDate.Year
                     || (p.FiscalYear == policyDate.Year && p.PeriodMonth >= policyDate.Month)),
            ct);
        if (hasClosedOrSubsequent)
        {
            return Result<VendorPurchaseInvoiceLegacyDto>.Failure(request.ApplyAccounting
                ? "El periodo esta cerrado o hay periodos cerrados posteriores, favor de verificar con contabilidad!"
                : "La fecha de la poliza está en un periodo cerrado");
        }

        if (string.IsNullOrWhiteSpace(ext.ConceptNotes) && string.IsNullOrWhiteSpace(invoice.Notes))
            return Result<VendorPurchaseInvoiceLegacyDto>.Failure("Concepto de la CXP es requerido!");

        if (request.ApplyAccounting)
        {
            ext.PolicyFolio = $"POL-CXP-{invoice.Id:D6}";
            ext.AccountingStatus = "POLIZA_APLICADA";
            invoice.Status = "AUTHORIZED";
        }
        else
        {
            ext.AccountingStatus = "ENVIADA_AUTORIZAR";
            invoice.Status = "PENDING_AUTHORIZATION";
        }

        ext.UpdatedAtUtc = DateTime.UtcNow;
        ext.UpdatedBy = actor;
        invoice.UpdatedAtUtc = DateTime.UtcNow;
        invoice.UpdatedBy = actor;
        await _dbContext.SaveChangesAsync(ct);

        return Result<VendorPurchaseInvoiceLegacyDto>.Success(
            await BuildPurchaseInvoiceLegacyDtoAsync(invoice, null,
                request.ApplyAccounting ? "Poliza Aplicada." : "La CXP fue enviada a autorizar.", ct));
    }

    public async Task<Result<string>> DeletePurchaseInvoiceLegacyAsync(
        int companyId,
        int invoiceId,
        string? user,
        CancellationToken ct = default)
    {
        var invoice = await _dbContext.VendorPayableInvoices
            .FirstOrDefaultAsync(i => i.CompanyId == companyId && i.Id == invoiceId && !i.IsDeleted, ct);
        if (invoice == null)
            return Result<string>.Failure($"Factura de compra #{invoiceId} no encontrada.");

        var contraReciboId = await _dbContext.VendorContraReceiptInvoiceItems
            .Where(item => item.VendorPayableInvoiceId == invoiceId && !item.IsDeleted)
            .Join(_dbContext.VendorContraReceipts.Where(cr => cr.CompanyId == companyId && cr.Status != ContraReceiptStatus.Cancelled && !cr.IsDeleted),
                item => item.VendorContraReceiptId,
                cr => cr.Id,
                (item, cr) => cr.Id)
            .FirstOrDefaultAsync(ct);

        if (contraReciboId <= 0)
        {
            contraReciboId = await _dbContext.VendorContraReciboItems
                .Where(item => item.VendorInvoiceId == invoiceId && !item.IsDeleted)
                .Join(_dbContext.VendorContraRecibos.Where(cr => cr.CompanyId == companyId && cr.Status != "CANCELADO" && !cr.IsDeleted),
                    item => item.VendorContraReciboId,
                    cr => cr.Id,
                    (item, cr) => cr.Id)
                .FirstOrDefaultAsync(ct);
        }

        if (contraReciboId > 0)
            return Result<string>.Failure($"La CXP {invoiceId} que intentas cancelar se encuentra relacionado al contrarrecibo = {contraReciboId}, Para cancelar primero cancele o desligue la factura del contrarrecibo");

        var scheduled = await _dbContext.PaymentSchedulingItems.AnyAsync(
            p => p.CompanyId == companyId && p.SupplierInvoiceId == invoiceId && p.PaymentStatus != "CANCELADO" && !p.IsDeleted, ct);
        if (scheduled)
            return Result<string>.Failure("No se puede eliminar una CxP ya programada a pago.");

        var ext = await _dbContext.VendorPayableLegacyExtensions
            .FirstOrDefaultAsync(e => e.CompanyId == companyId && e.VendorPayableInvoiceId == invoiceId && !e.IsDeleted, ct);
        var hasRelated = (ext?.RelatedCfdiCount ?? 0) > 0
            || await _dbContext.VendorPayableCustomerNettings.AnyAsync(n => n.VendorPayableInvoiceId == invoiceId && !n.IsDeleted, ct)
            || await _dbContext.VendorPayableTripAssociations.AnyAsync(t => t.VendorPayableInvoiceId == invoiceId && !t.IsDeleted, ct);
        if (hasRelated)
            return Result<string>.Failure("No se puede eliminar ya que cuenta con CFDI´S relacionados.");

        var actor = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        invoice.IsDeleted = true;
        invoice.DeletedAtUtc = DateTime.UtcNow;
        invoice.DeletedBy = actor;
        if (ext != null)
        {
            ext.IsDeleted = true;
            ext.DeletedAtUtc = DateTime.UtcNow;
            ext.DeletedBy = actor;
        }

        await _dbContext.SaveChangesAsync(ct);
        return Result<string>.Success($"La CXP {invoiceId} fue eliminada correctamente.");
    }
}
