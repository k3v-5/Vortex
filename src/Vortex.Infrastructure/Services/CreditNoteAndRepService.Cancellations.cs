using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class CreditNoteAndRepService
{
    public async Task<Result<bool>> CancelPaymentReceiptApplicationAsync(
        int receiptDocRelatedId,
        string? user,
        CancellationToken ct = default)
    {
        try
        {
            var doc = await _dbContext.PaymentReceiptDocRelateds
                .Include(d => d.PaymentReceiptComplement)
                .FirstOrDefaultAsync(d => d.Id == receiptDocRelatedId && !d.IsDeleted, ct);

            if (doc == null)
            {
                return Result<bool>.Failure($"Documento relacionado de pago {receiptDocRelatedId} no encontrado.");
            }

            var receipt = doc.PaymentReceiptComplement;
            if (receipt != null)
            {
                if (receipt.Status == PaymentReceiptStatus.Stamped)
                {
                    return Result<bool>.Failure("El complemento de pago ya se encuentra timbrado ante el SAT y no puede ser modificado.");
                }

                if (receipt.IsReconciled)
                {
                    return Result<bool>.Failure("El registro no fue Cancelado! cuenta con conciliación bancaria.");
                }

                receipt.TotalAmountPaid = Math.Max(0m, receipt.TotalAmountPaid - doc.PaidAmount);
                receipt.TotalTaxBaseIva16 = Math.Max(0m, receipt.TotalTaxBaseIva16 - doc.BaseAmountIva);
                receipt.TotalTaxAmountIva16 = Math.Max(0m, receipt.TotalTaxAmountIva16 - doc.TaxAmountIva);
                receipt.TotalTaxRetentionIva = Math.Max(0m, receipt.TotalTaxRetentionIva - doc.RetentionTaxAmount);
                receipt.UpdatedAtUtc = DateTime.UtcNow;
                receipt.UpdatedBy = user ?? "TESORERIA_COBRANZA";
            }

            doc.IsDeleted = true;
            doc.DeletedAtUtc = DateTime.UtcNow;
            doc.DeletedBy = user ?? "TESORERIA_COBRANZA";
            doc.UpdatedAtUtc = DateTime.UtcNow;
            doc.UpdatedBy = user ?? "TESORERIA_COBRANZA";

            await _dbContext.SaveChangesAsync(ct);

            _logger.LogInformation("Documento relacionado {DocId} de pago cancelado exitosamente", receiptDocRelatedId);
            return Result<bool>.Success(true);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al cancelar documento de pago {DocId}", receiptDocRelatedId);
            return Result<bool>.Failure($"Error al cancelar documento de pago: {ex.Message}");
        }
    }

    public async Task<Result<bool>> CancelPaymentReceiptAsync(
        int paymentReceiptId,
        string? user,
        CancellationToken ct = default)
    {
        try
        {
            var receipt = await _dbContext.PaymentReceiptComplements
                .Include(x => x.RelatedDocuments)
                .FirstOrDefaultAsync(x => x.Id == paymentReceiptId && !x.IsDeleted, ct);

            if (receipt == null)
            {
                return Result<bool>.Failure($"Complemento de pago {paymentReceiptId} no encontrado.");
            }

            if (receipt.Status == PaymentReceiptStatus.Stamped)
            {
                return Result<bool>.Failure("El complemento de pago ya se encuentra timbrado ante el SAT.");
            }

            if (receipt.IsReconciled)
            {
                return Result<bool>.Failure("El registro no fue Cancelado! cuenta con conciliación bancaria.");
            }

            var now = DateTime.UtcNow;
            var auditUser = user ?? "TESORERIA_COBRANZA";

            receipt.IsDeleted = true;
            receipt.Status = PaymentReceiptStatus.Cancelled;
            receipt.DeletedAtUtc = now;
            receipt.DeletedBy = auditUser;
            receipt.UpdatedAtUtc = now;
            receipt.UpdatedBy = auditUser;

            foreach (var doc in receipt.RelatedDocuments.Where(d => !d.IsDeleted))
            {
                doc.IsDeleted = true;
                doc.DeletedAtUtc = now;
                doc.DeletedBy = auditUser;
                doc.UpdatedAtUtc = now;
                doc.UpdatedBy = auditUser;
            }

            await _dbContext.SaveChangesAsync(ct);

            _logger.LogInformation("Complemento de pago {ReceiptId} cancelado exitosamente", paymentReceiptId);
            return Result<bool>.Success(true);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al cancelar complemento de pago {ReceiptId}", paymentReceiptId);
            return Result<bool>.Failure($"Error al cancelar complemento de pago: {ex.Message}");
        }
    }
}
