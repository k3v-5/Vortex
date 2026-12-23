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

public partial class VendorContraReceiptService
{
    public async Task<Result<IReadOnlyList<PendingPayableInvoiceLegacyDto>>> SearchPendingInvoicesForVendorLegacyAsync(
        int companyId,
        int vendorId,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<IReadOnlyList<PendingPayableInvoiceLegacyDto>>.Failure("Debe especificar una empresa válida.");
        if (vendorId <= 0)
            return Result<IReadOnlyList<PendingPayableInvoiceLegacyDto>>.Failure("Selecciona un proveedor.");

        var linkedPayableIds = await _dbContext.VendorContraReceiptInvoiceItems
            .AsNoTracking()
            .Where(i => !i.IsDeleted &&
                        i.VendorPayableInvoiceId.HasValue &&
                        i.VendorContraReceipt != null &&
                        i.VendorContraReceipt.CompanyId == companyId &&
                        i.VendorContraReceipt.Status != ContraReceiptStatus.Cancelled &&
                        !i.VendorContraReceipt.IsDeleted)
            .Select(i => i.VendorPayableInvoiceId!.Value)
            .ToListAsync(ct);

        var items = await _dbContext.VendorPayableInvoices
            .AsNoTracking()
            .Where(v => v.CompanyId == companyId &&
                        v.BeneficiaryId == vendorId &&
                        v.Status != "CANCELLED" &&
                        !v.IsDeleted &&
                        !linkedPayableIds.Contains(v.Id))
            .OrderByDescending(v => v.IssueDate)
            .Select(v => new PendingPayableInvoiceLegacyDto(
                v.Id,
                v.InvoiceSeries,
                v.InvoiceFolio,
                v.UuidFiscal ?? string.Empty,
                v.IssueDate,
                v.Currency,
                v.Subtotal,
                v.TaxIva,
                v.TaxRetIva,
                v.TaxRetIsr,
                v.TotalAmount,
                v.CurrentBalance))
            .ToListAsync(ct);

        return Result<IReadOnlyList<PendingPayableInvoiceLegacyDto>>.Success(items);
    }

    public async Task<Result<VendorContraReceiptLegacyOperationDto>> SaveVendorContraReceiptHeaderLegacyAsync(
        SaveVendorContraReceiptHeaderLegacyRequest request,
        CancellationToken ct = default)
    {
        if (request.CompanyId <= 0)
            return Result<VendorContraReceiptLegacyOperationDto>.Failure("Debe especificar una empresa válida.");
        if (request.VendorId <= 0)
            return Result<VendorContraReceiptLegacyOperationDto>.Failure("Selecciona un proveedor.");

        var vendor = await _dbContext.BeneficiaryMasters
            .AsNoTracking()
            .FirstOrDefaultAsync(b => b.CompanyId == request.CompanyId && b.Id == request.VendorId && !b.IsDeleted, ct);
        if (vendor == null)
            return Result<VendorContraReceiptLegacyOperationDto>.Failure($"Proveedor #{request.VendorId} no encontrado.");

        var actor = string.IsNullOrWhiteSpace(request.ReceivedByEmployeeName) ? "SYSTEM" : request.ReceivedByEmployeeName.Trim();
        VendorContraReceipt entity;

        if (request.ContraReceiptId is > 0)
        {
            var found = await _dbContext.VendorContraReceipts
                .Include(r => r.Invoices.Where(i => !i.IsDeleted))
                .FirstOrDefaultAsync(r => r.Id == request.ContraReceiptId.Value && r.CompanyId == request.CompanyId && !r.IsDeleted, ct);
            if (found == null)
                return Result<VendorContraReceiptLegacyOperationDto>.Failure($"Contra-recibo #{request.ContraReceiptId.Value} no encontrado.");
            entity = found;
            entity.UpdatedAtUtc = DateTime.UtcNow;
            entity.UpdatedBy = actor;
        }
        else
        {
            int seq = await _dbContext.VendorContraReceipts.CountAsync(r => r.CompanyId == request.CompanyId, ct) + 1;
            string prefix = request.CommitFinal ? "CR" : "TMP-CR";
            entity = new VendorContraReceipt
            {
                CompanyId = request.CompanyId,
                ContraReceiptFolio = $"{prefix}-{DateTime.UtcNow:yyyyMM}-{seq:D5}",
                VendorId = vendor.Id,
                VendorRfc = vendor.TaxId,
                VendorBusinessName = vendor.LegalName,
                Currency = "MXN",
                ExchangeRate = 1.0m,
                PaymentMethodPreferred = "PPD",
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = actor
            };
            _dbContext.VendorContraReceipts.Add(entity);
        }

        entity.VendorId = vendor.Id;
        entity.VendorRfc = vendor.TaxId;
        entity.VendorBusinessName = vendor.LegalName;
        entity.DraftToken = string.IsNullOrWhiteSpace(request.DraftToken) ? entity.DraftToken : request.DraftToken.Trim();
        entity.ReceptionDateUtc = request.ReceptionDateUtc == default ? DateTime.UtcNow : request.ReceptionDateUtc.ToUniversalTime();
        entity.ScheduledPaymentDateUtc = request.ScheduledPaymentDateUtc == default ? entity.ReceptionDateUtc.AddDays(30) : request.ScheduledPaymentDateUtc.ToUniversalTime();
        entity.ReceptionNotes = request.ReceptionNotes?.Trim() ?? string.Empty;
        entity.ReceivedByEmployeeName = actor;

        if (request.CommitFinal)
        {
            entity.IsTemporalDraft = false;
            entity.Status = ContraReceiptStatus.PendingReview;
            if (entity.ContraReceiptFolio.StartsWith("TMP-", StringComparison.OrdinalIgnoreCase))
                entity.ContraReceiptFolio = entity.ContraReceiptFolio[4..];
        }
        else
        {
            entity.IsTemporalDraft = true;
            entity.Status = ContraReceiptStatus.Draft;
        }

        await _dbContext.SaveChangesAsync(ct);

        string message = request.CommitFinal
            ? $"El contra recibo  <b>{entity.Id}</b> fue guardado!."
            : "Borrador temporal guardado.";

        return Result<VendorContraReceiptLegacyOperationDto>.Success(
            new VendorContraReceiptLegacyOperationDto(MapToContraReceiptDto(entity), message));
    }

    public async Task<Result<VendorContraReceiptLegacyOperationDto>> LinkInvoicesToContraReceiptLegacyAsync(
        BatchInvoicesToContraReceiptLegacyRequest request,
        CancellationToken ct = default)
    {
        if (request.VendorPayableInvoiceIds == null || request.VendorPayableInvoiceIds.Count == 0)
            return Result<VendorContraReceiptLegacyOperationDto>.Failure("No se ha seleccionado ninguna factura.");

        var entity = await ResolveContraReceiptAsync(request.CompanyId, request.ContraReceiptId, request.DraftToken, ct);
        if (entity == null)
            return Result<VendorContraReceiptLegacyOperationDto>.Failure($"Contra-recibo #{request.ContraReceiptId} no encontrado.");

        var distinctIds = request.VendorPayableInvoiceIds.Distinct().ToList();
        var conflict = await _dbContext.VendorContraReceiptInvoiceItems
            .AnyAsync(i => !i.IsDeleted &&
                           i.VendorContraReceiptId != entity.Id &&
                           i.VendorPayableInvoiceId.HasValue &&
                           distinctIds.Contains(i.VendorPayableInvoiceId.Value) &&
                           i.VendorContraReceipt != null &&
                           i.VendorContraReceipt.Status != ContraReceiptStatus.Cancelled &&
                           !i.VendorContraReceipt.IsDeleted, ct);
        if (conflict)
            return Result<VendorContraReceiptLegacyOperationDto>.Failure("Una o más facturas ya están relacionadas a otro contra-recibo activo.");

        var invoices = await _dbContext.VendorPayableInvoices
            .Where(v => v.CompanyId == request.CompanyId &&
                        v.BeneficiaryId == entity.VendorId &&
                        !v.IsDeleted &&
                        distinctIds.Contains(v.Id))
            .ToListAsync(ct);

        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        var existingIds = entity.Invoices.Where(i => i.VendorPayableInvoiceId.HasValue).Select(i => i.VendorPayableInvoiceId!.Value).ToHashSet();

        foreach (var inv in invoices.Where(v => !existingIds.Contains(v.Id)))
        {
            entity.Invoices.Add(new VendorContraReceiptInvoiceItem
            {
                VendorContraReceiptId = entity.Id,
                VendorPayableInvoiceId = inv.Id,
                InvoiceSeries = inv.InvoiceSeries,
                InvoiceFolio = inv.InvoiceFolio,
                SatUuid = inv.UuidFiscal ?? inv.InvoiceFolio,
                InvoiceDateUtc = inv.IssueDate,
                DueDateUtc = inv.DueDate,
                Subtotal = inv.Subtotal,
                VatAmount = inv.TaxIva,
                VatRetainedAmount = inv.TaxRetIva,
                IsrRetainedAmount = inv.TaxRetIsr,
                TotalAmount = inv.TotalAmount,
                PendingBalance = inv.CurrentBalance,
                ExpenseConceptDescription = inv.ExpenseConceptName ?? string.Empty,
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = actor
            });
        }

        RecalculateHeaderSums(entity, actor);
        await _dbContext.SaveChangesAsync(ct);

        return Result<VendorContraReceiptLegacyOperationDto>.Success(
            new VendorContraReceiptLegacyOperationDto(MapToContraReceiptDto(entity), "Todas las Facturas fueron relacionadas."));
    }

    public async Task<Result<VendorContraReceiptLegacyOperationDto>> UnlinkInvoicesFromContraReceiptLegacyAsync(
        BatchInvoicesToContraReceiptLegacyRequest request,
        CancellationToken ct = default)
    {
        if (request.VendorPayableInvoiceIds == null || request.VendorPayableInvoiceIds.Count == 0)
            return Result<VendorContraReceiptLegacyOperationDto>.Failure("No se ha seleccionado ninguna factura.");

        var entity = await ResolveContraReceiptAsync(request.CompanyId, request.ContraReceiptId, request.DraftToken, ct);
        if (entity == null)
            return Result<VendorContraReceiptLegacyOperationDto>.Failure($"Contra-recibo #{request.ContraReceiptId} no encontrado.");

        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        var targets = request.VendorPayableInvoiceIds.ToHashSet();

        foreach (var item in entity.Invoices.Where(i => !i.IsDeleted &&
                     (targets.Contains(i.Id) || (i.VendorPayableInvoiceId.HasValue && targets.Contains(i.VendorPayableInvoiceId.Value)))))
        {
            item.IsDeleted = true;
            item.DeletedAtUtc = DateTime.UtcNow;
            item.DeletedBy = actor;
        }

        RecalculateHeaderSums(entity, actor);
        await _dbContext.SaveChangesAsync(ct);

        return Result<VendorContraReceiptLegacyOperationDto>.Success(
            new VendorContraReceiptLegacyOperationDto(MapToContraReceiptDto(entity), "Todas las Facturas fueron desligadas correctamente."));
    }

    public async Task<Result<VendorContraReceiptDualCurrencyTotalsLegacyDto>> GetDualCurrencyTotalsLegacyAsync(
        int companyId,
        int contraReceiptId,
        CancellationToken ct = default)
    {
        var entity = await _dbContext.VendorContraReceipts
            .AsNoTracking()
            .Include(r => r.Invoices.Where(i => !i.IsDeleted))
            .FirstOrDefaultAsync(r => r.Id == contraReceiptId && r.CompanyId == companyId && !r.IsDeleted, ct);
        if (entity == null)
            return Result<VendorContraReceiptDualCurrencyTotalsLegacyDto>.Failure($"Contra-recibo #{contraReceiptId} no encontrado.");

        var payableIds = entity.Invoices.Where(i => i.VendorPayableInvoiceId.HasValue).Select(i => i.VendorPayableInvoiceId!.Value).ToList();
        var currenciesByInvoice = await _dbContext.VendorPayableInvoices
            .AsNoTracking()
            .Where(v => payableIds.Contains(v.Id))
            .ToDictionaryAsync(v => v.Id, v => v.Currency, ct);

        ContraReceiptCurrencyTotalsDto SumByCurrency(bool isUsd)
        {
            var filtered = entity.Invoices.Where(i => !i.IsDeleted).Where(i =>
            {
                var curr = i.VendorPayableInvoiceId.HasValue && currenciesByInvoice.TryGetValue(i.VendorPayableInvoiceId.Value, out var c)
                    ? c
                    : entity.Currency;
                bool usd = string.Equals(curr, "USD", StringComparison.OrdinalIgnoreCase)
                    || string.Equals(curr, "DOLARES", StringComparison.OrdinalIgnoreCase);
                return usd == isUsd;
            }).ToList();

            return new ContraReceiptCurrencyTotalsDto(
                isUsd ? "USD" : "MXN",
                filtered.Sum(x => x.Subtotal),
                filtered.Sum(x => x.VatAmount),
                filtered.Sum(x => x.VatRetainedAmount),
                filtered.Sum(x => x.IsrRetainedAmount),
                filtered.Sum(x => x.TotalAmount));
        }

        return Result<VendorContraReceiptDualCurrencyTotalsLegacyDto>.Success(
            new VendorContraReceiptDualCurrencyTotalsLegacyDto(
                entity.Id,
                entity.ContraReceiptFolio,
                SumByCurrency(false),
                SumByCurrency(true),
                entity.Invoices.Count(i => !i.IsDeleted)));
    }

    public async Task<Result<VendorContraReceiptLegacyOperationDto>> UpdateContraReceiptDateIfEnabledLegacyAsync(
        UpdateContraReceiptDateLegacyRequest request,
        CancellationToken ct = default)
    {
        var entity = await _dbContext.VendorContraReceipts
            .Include(r => r.Invoices.Where(i => !i.IsDeleted))
            .FirstOrDefaultAsync(r => r.Id == request.ContraReceiptId && r.CompanyId == request.CompanyId && !r.IsDeleted, ct);
        if (entity == null)
            return Result<VendorContraReceiptLegacyOperationDto>.Failure($"Contra-recibo #{request.ContraReceiptId} no encontrado.");

        var param = await _dbContext.CompanySystemConfigurationParameters
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.CompanyId == request.CompanyId &&
                                      p.ParameterKey == "ActuFechaContrareciboAlCambio" &&
                                      !p.IsDeleted, ct);

        bool enabled = param != null &&
            (string.Equals(param.ParameterValue, "true", StringComparison.OrdinalIgnoreCase) || param.ParameterValue == "1");

        if (enabled)
        {
            entity.ReceptionDateUtc = request.NewReceptionDateUtc.ToUniversalTime();
            entity.UpdatedAtUtc = DateTime.UtcNow;
            entity.UpdatedBy = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
            await _dbContext.SaveChangesAsync(ct);
        }

        return Result<VendorContraReceiptLegacyOperationDto>.Success(
            new VendorContraReceiptLegacyOperationDto(
                MapToContraReceiptDto(entity),
                enabled ? "Fecha de contra-recibo actualizada." : "Fecha conservada conforme a configuración de empresa.",
                enabled));
    }

    public async Task<Result<string>> CancelContraReceiptLegacyAsync(
        int companyId,
        int id,
        string user,
        CancellationToken ct = default)
    {
        if (id <= 0)
            return Result<string>.Failure("Seleccione Contra Recibo para eliminar!! ");
        if (companyId <= 0)
            return Result<string>.Failure("Debe especificar una empresa válida.");

        var entity = await _dbContext.VendorContraReceipts
            .Include(r => r.Invoices.Where(i => !i.IsDeleted))
            .FirstOrDefaultAsync(r => r.Id == id && r.CompanyId == companyId && !r.IsDeleted, ct);
        if (entity == null)
            return Result<string>.Failure($"Contra-recibo #{id} no encontrado.");
        if (entity.TotalPaidAmount > 0)
            return Result<string>.Failure($"No se puede cancelar un contra-recibo con pagos aplicados ({entity.TotalPaidAmount:N2}).");

        var actor = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        foreach (var child in entity.Invoices.Where(i => !i.IsDeleted))
        {
            child.IsDeleted = true;
            child.DeletedAtUtc = DateTime.UtcNow;
            child.DeletedBy = actor;
        }

        entity.Status = ContraReceiptStatus.Cancelled;
        entity.IsDeleted = true;
        entity.DeletedAtUtc = DateTime.UtcNow;
        entity.DeletedBy = actor;
        await _dbContext.SaveChangesAsync(ct);

        return Result<string>.Success("Contra Recibo Cancelado !! ");
    }

    private async Task<VendorContraReceipt?> ResolveContraReceiptAsync(int companyId, int id, string? draftToken, CancellationToken ct)
    {
        if (id > 0)
        {
            return await _dbContext.VendorContraReceipts
                .Include(r => r.Invoices.Where(i => !i.IsDeleted))
                .FirstOrDefaultAsync(r => r.Id == id && r.CompanyId == companyId && !r.IsDeleted, ct);
        }

        if (!string.IsNullOrWhiteSpace(draftToken))
        {
            var token = draftToken.Trim();
            return await _dbContext.VendorContraReceipts
                .Include(r => r.Invoices.Where(i => !i.IsDeleted))
                .FirstOrDefaultAsync(r => r.DraftToken == token && r.CompanyId == companyId && !r.IsDeleted, ct);
        }

        return null;
    }

    private static void RecalculateHeaderSums(VendorContraReceipt entity, string actor)
    {
        var active = entity.Invoices.Where(i => !i.IsDeleted).ToList();
        entity.SubtotalAmount = active.Sum(i => i.Subtotal);
        entity.VatTransferred16Amount = active.Sum(i => i.VatAmount);
        entity.VatRetainedAmount = active.Sum(i => i.VatRetainedAmount);
        entity.IsrRetainedAmount = active.Sum(i => i.IsrRetainedAmount);
        entity.TotalAmount = active.Sum(i => i.TotalAmount);
        entity.BalanceRemainingAmount = entity.TotalAmount - entity.TotalPaidAmount;
        entity.UpdatedAtUtc = DateTime.UtcNow;
        entity.UpdatedBy = actor;
    }
}
