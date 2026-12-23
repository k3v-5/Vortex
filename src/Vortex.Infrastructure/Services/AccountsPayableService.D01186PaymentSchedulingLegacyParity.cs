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

public partial class AccountsPayableService
{
    public async Task<Result<PaymentScheduleQueryResultLegacyDto>> QueryPaymentSchedulingLegacyAsync(
        int companyId,
        string? purchaseOrderFolio = null,
        int? vendorId = null,
        string? series = null,
        string? folio = null,
        string? uuid = null,
        bool onlyPending = true,
        string? vigency = null,
        string? user = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<PaymentScheduleQueryResultLegacyDto>.Failure("CompanyId es obligatorio.", "VALIDATION_ERROR");

        var query = _dbContext.VendorInvoices.AsNoTracking().Where(i => i.CompanyId == companyId && !i.IsDeleted);
        if (!string.IsNullOrWhiteSpace(purchaseOrderFolio))
            query = query.Where(i => i.PurchaseOrderFolio.ToUpper().Contains(purchaseOrderFolio.Trim().ToUpperInvariant()));
        if (vendorId.HasValue && vendorId.Value > 0)
            query = query.Where(i => i.VendorId == vendorId.Value);
        if (!string.IsNullOrWhiteSpace(series))
            query = query.Where(i => i.Series.ToUpper().Contains(series.Trim().ToUpperInvariant()));
        if (!string.IsNullOrWhiteSpace(folio))
            query = query.Where(i => i.Folio.ToUpper().Contains(folio.Trim().ToUpperInvariant()));
        if (!string.IsNullOrWhiteSpace(uuid))
            query = query.Where(i => i.Uuid.ToUpper().Contains(uuid.Trim().ToUpperInvariant()));
        if (onlyPending)
            query = query.Where(i => i.CurrentBalance > 0m);

        var invoices = await query.OrderBy(i => i.DueDateUtc).ThenBy(i => i.Id).ToListAsync(ct);
        var today = DateTime.UtcNow.Date;
        var mapped = invoices.Select(i => MapCandidate(i, today)).ToList();

        if (!string.IsNullOrWhiteSpace(vigency) && !string.Equals(vigency.Trim(), "TODOS", StringComparison.OrdinalIgnoreCase))
            mapped = mapped.Where(m => string.Equals(m.VigencyStatus, vigency.Trim(), StringComparison.OrdinalIgnoreCase)).ToList();

        bool requiresApproval = await IsPayRuleActiveAsync(companyId, "AUTORIZA_PROGRAMACION_DE_PAGOS_A_PROVEEDOR", ct);
        bool canAuthorize = await IsPayRuleActiveAsync(companyId, "PUEDE_AUTORIZAR_PROGRAMACION_DE_PAGOS", ct);

        return Result<PaymentScheduleQueryResultLegacyDto>.Success(new PaymentScheduleQueryResultLegacyDto(
            mapped,
            mapped.Count(x => x.VigencyStatus == "VIGENTE"),
            mapped.Count(x => x.VigencyStatus == "VENCIDO"),
            mapped.Sum(x => x.TotalAmount),
            mapped.Sum(x => x.PaidAmount),
            mapped.Sum(x => x.CurrentBalance),
            requiresApproval,
            canAuthorize));
    }

    public async Task<Result<PaymentScheduleQueryResultLegacyDto>> QueryVendorAgingDetailLegacyAsync(
        int companyId,
        int vendorId,
        string? agingBucket = null,
        bool withContraRecibo = false,
        CancellationToken ct = default)
    {
        if (companyId <= 0 || vendorId <= 0)
            return Result<PaymentScheduleQueryResultLegacyDto>.Failure("CompanyId y VendorId son obligatorios.", "VALIDATION_ERROR");

        var query = _dbContext.VendorInvoices.AsNoTracking()
            .Where(i => i.CompanyId == companyId && i.VendorId == vendorId && !i.IsDeleted && i.CurrentBalance > 0m);
        if (withContraRecibo)
            query = query.Where(i => i.ContraReciboId.HasValue || (i.ContraReciboFolio != null && i.ContraReciboFolio != string.Empty));

        var invoices = await query.OrderBy(i => i.DueDateUtc).ThenBy(i => i.Id).ToListAsync(ct);
        var today = DateTime.UtcNow.Date;
        var mapped = invoices.Select(i => MapCandidate(i, today)).ToList();

        if (!string.IsNullOrWhiteSpace(agingBucket) && !string.Equals(agingBucket.Trim(), "TODOS", StringComparison.OrdinalIgnoreCase))
        {
            var bucket = agingBucket.Trim().ToUpperInvariant();
            mapped = mapped.Where(m => bucket switch
            {
                "POR_VENCER" => m.AgingDays <= 0,
                "RANGO_1" => m.AgingDays >= 1 && m.AgingDays <= 30,
                "RANGO_2" => m.AgingDays >= 31 && m.AgingDays <= 60,
                "RANGO_3" => m.AgingDays >= 61 && m.AgingDays <= 90,
                "RANGO_4" => m.AgingDays > 90,
                _ => true
            }).ToList();
        }

        return Result<PaymentScheduleQueryResultLegacyDto>.Success(new PaymentScheduleQueryResultLegacyDto(
            mapped,
            mapped.Count(x => x.VigencyStatus == "VIGENTE"),
            mapped.Count(x => x.VigencyStatus == "VENCIDO"),
            mapped.Sum(x => x.TotalAmount),
            mapped.Sum(x => x.PaidAmount),
            mapped.Sum(x => x.CurrentBalance),
            false,
            false));
    }

    public async Task<Result<ExecutePaymentScheduleBatchResultLegacyDto>> ExecutePaymentScheduleBatchLegacyAsync(
        ExecutePaymentScheduleBatchLegacyRequest request,
        CancellationToken ct = default)
    {
        if (request.CompanyId <= 0)
            return Result<ExecutePaymentScheduleBatchResultLegacyDto>.Failure("CompanyId es obligatorio.", "VALIDATION_ERROR");
        if (request.Items is null || request.Items.Count == 0)
            return Result<ExecutePaymentScheduleBatchResultLegacyDto>.Failure("Debe seleccionar al menos un registro.", "EMPTY_SELECTION");

        var action = request.Action?.Trim().ToUpperInvariant() ?? string.Empty;
        if (action is not ("APLICAR_PAGO" or "SOLICITAR" or "AUTORIZAR_SOLICITUD" or "RECHAZAR_SOLICITUD"))
            return Result<ExecutePaymentScheduleBatchResultLegacyDto>.Failure("Acción inválida. Use APLICAR_PAGO, SOLICITAR, AUTORIZAR_SOLICITUD o RECHAZAR_SOLICITUD.", "VALIDATION_ERROR");

        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        var now = DateTime.UtcNow;
        var invoiceIds = request.Items.Select(i => i.VendorInvoiceId).Distinct().ToList();
        var invoices = await _dbContext.VendorInvoices
            .Where(i => i.CompanyId == request.CompanyId && !i.IsDeleted && invoiceIds.Contains(i.Id))
            .ToDictionaryAsync(i => i.Id, ct);

        if (invoices.Count != invoiceIds.Count)
            return Result<ExecutePaymentScheduleBatchResultLegacyDto>.Failure("Una o más facturas no existen en la empresa.", "NOT_FOUND");

        if (action != "RECHAZAR_SOLICITUD")
        {
            var bankVendors = (await _dbContext.BeneficiaryBankAccounts.AsNoTracking()
                .Where(b => b.CompanyId == request.CompanyId && b.Status == "ACTIVA" && !b.IsDeleted)
                .Select(b => b.BeneficiaryId)
                .ToListAsync(ct))
                .Concat(await _dbContext.BeneficiaryDisbursementAccounts.AsNoTracking()
                    .Where(b => b.CompanyId == request.CompanyId && b.VerificationStatus != "RECHAZADA" && !b.IsDeleted)
                    .Select(b => b.BeneficiaryId)
                    .ToListAsync(ct))
                .ToHashSet();

            foreach (var item in request.Items)
            {
                var inv = invoices[item.VendorInvoiceId];
                if (item.PaymentAmount <= 0m || item.PaymentAmount > inv.CurrentBalance)
                    return Result<ExecutePaymentScheduleBatchResultLegacyDto>.Failure("El pago es mayor al total de la factura. Verifique!", "PAYMENT_EXCEEDS_BALANCE");
                if (!bankVendors.Contains(inv.VendorId))
                    return Result<ExecutePaymentScheduleBatchResultLegacyDto>.Failure("El Beneficiario no tiene una cuenta de banco activa, favor de registrar en Beneficiarios.", "MISSING_BENEFICIARY_BANK_ACCOUNT");
            }
        }

        var count = await _dbContext.PaymentSchedulingBatches.CountAsync(b => b.CompanyId == request.CompanyId, ct) + 1;
        var itemStatus = action switch
        {
            "SOLICITAR" => "SOLICITADO",
            "RECHAZAR_SOLICITUD" => "RECHAZADO",
            _ => "APLICADO"
        };
        var batch = new PaymentSchedulingBatch
        {
            CompanyId = request.CompanyId,
            BatchFolio = $"CONF-PAG-{now:yyyyMMdd}-{count:D4}",
            ScheduledPaymentDateUtc = now,
            BankAccountId = 1,
            BankAccountNumber = "CUENTA-BENEFICIARIO",
            CurrencyCode = "MXN",
            TotalBatchAmountMxn = request.Items.Sum(x => x.PaymentAmount),
            TotalItemsCount = request.Items.Count,
            BatchStatus = action == "RECHAZAR_SOLICITUD" ? "RECHAZADO" : (action == "SOLICITAR" ? "SOLICITUD" : "CONFIRMADO"),
            ApprovedBy = action is "APLICAR_PAGO" or "AUTORIZAR_SOLICITUD" ? actor : string.Empty,
            Remarks = $"brwProgramacionPagos ({action})",
            CreatedAtUtc = now,
            CreatedBy = actor
        };
        _dbContext.PaymentSchedulingBatches.Add(batch);
        await _dbContext.SaveChangesAsync(ct);

        foreach (var reqItem in request.Items)
        {
            var inv = invoices[reqItem.VendorInvoiceId];
            var nextBalance = action is "APLICAR_PAGO" or "AUTORIZAR_SOLICITUD"
                ? Math.Max(0m, inv.CurrentBalance - reqItem.PaymentAmount)
                : inv.CurrentBalance;

            _dbContext.PaymentSchedulingItems.Add(new PaymentSchedulingItem
            {
                CompanyId = request.CompanyId,
                BatchId = batch.Id,
                SupplierInvoiceId = inv.Id,
                SupplierInvoiceFolio = inv.InvoiceNumber,
                SupplierId = inv.VendorId,
                SupplierName = inv.VendorLegalName,
                ScheduledAmountMxn = reqItem.PaymentAmount,
                RemainingBalanceMxn = nextBalance,
                PaymentMethodCode = inv.PaymentForm,
                PaymentStatus = itemStatus,
                CreatedAtUtc = now,
                CreatedBy = actor
            });

            if (action is "APLICAR_PAGO" or "AUTORIZAR_SOLICITUD")
            {
                inv.CurrentBalance = nextBalance;
                inv.Status = nextBalance == 0m ? "PAGADO" : "PAGO_PARCIAL";
                inv.UpdatedAtUtc = now;
                inv.UpdatedBy = actor;
            }
        }

        await _dbContext.SaveChangesAsync(ct);
        var msg = action switch
        {
            "SOLICITAR" => "Solicitud enviada exitosamente. En espera de autorización.",
            "AUTORIZAR_SOLICITUD" => "Pagos autorizados correctamente.",
            "RECHAZAR_SOLICITUD" => "Solicitud rechazada correctamente.",
            _ => "Pagos programados y aplicados correctamente."
        };
        return Result<ExecutePaymentScheduleBatchResultLegacyDto>.Success(new ExecutePaymentScheduleBatchResultLegacyDto(
            batch.Id, batch.BatchFolio, action, request.Items.Count, batch.TotalBatchAmountMxn, msg));
    }

    private async Task<bool> IsPayRuleActiveAsync(int companyId, string ruleCode, CancellationToken ct) =>
        await _policyProvider.IsRuleActiveAsync(companyId, ruleCode, ct)
        || await _dbContext.WorkflowActiveValidationRules.AsNoTracking()
            .AnyAsync(r => r.CompanyId == companyId && r.ValidationRuleCode == ruleCode && r.IsActiveForCompany && !r.IsDeleted, ct);

    private static PaymentScheduleCandidateInvoiceLegacyDto MapCandidate(VendorInvoice i, DateTime today)
    {
        var daysPastDue = (today - i.DueDateUtc.Date).Days;
        var paid = Math.Max(0m, i.TotalAmount - i.CurrentBalance);
        return new(
            i.Id, i.CompanyId, i.VendorId, i.VendorRfc, i.VendorLegalName,
            i.PurchaseOrderFolio, i.Series, i.Folio, i.Uuid, i.DueDateUtc,
            daysPastDue > 0 ? "VENCIDO" : "VIGENTE", daysPastDue,
            i.TotalAmount, paid, i.CurrentBalance,
            i.ContraReciboId.HasValue || !string.IsNullOrWhiteSpace(i.ContraReciboFolio),
            i.Status);
    }
}
