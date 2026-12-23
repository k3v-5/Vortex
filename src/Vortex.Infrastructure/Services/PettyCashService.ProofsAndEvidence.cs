using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;

namespace Vortex.Infrastructure.Services;

public partial class PettyCashService
{
    public async Task<Result<PettyCashTransactionResponseDto>> VerifyExpenseProofAsync(VerifyExpenseProofDto dto, CancellationToken ct = default)
    {
        var transaction = await _context.PettyCashTransactions
            .Include(t => t.PettyCashFund)
            .Include(t => t.ExpenseCategory)
            .Include(t => t.Items)
            .FirstOrDefaultAsync(t => t.Id == dto.TransactionId && t.CompanyId == dto.CompanyId && !t.IsDeleted, ct);

        if (transaction == null)
            return Result<PettyCashTransactionResponseDto>.Failure("El movimiento de caja chica no existe o fue eliminado.");

        var policy = _policyProvider.GetPolicy<IPettyCashPolicy>(dto.CompanyId);
        var (isAllowed, errorMsg) = policy.ValidateExpense(dto.TotalAmount, hasCfdi: true, transaction.ExpenseCategory?.CategoryName);
        if (!isAllowed)
            return Result<PettyCashTransactionResponseDto>.Failure(errorMsg ?? "El comprobante no cumple con la política de gastos menores de la empresa.");

        transaction.CfdiUuid = dto.CfdiUuid.Trim();
        transaction.SupplierRfc = dto.SupplierRfc.Trim().ToUpperInvariant();
        transaction.SupplierName = dto.SupplierName.Trim();
        transaction.Subtotal = dto.Subtotal;
        transaction.TaxAmount = dto.VatAmount;
        transaction.RetainedTaxAmount = dto.RetainedVatAmount + dto.RetainedIsrAmount;
        transaction.TotalAmount = dto.TotalAmount;
        transaction.Status = "COMPROBADO";
        transaction.UpdatedAtUtc = DateTime.UtcNow;
        transaction.UpdatedBy = dto.VerifiedBy;

        if (transaction.PettyCashFund != null)
        {
            if (dto.ReturnedCashAmount > 0)
                transaction.PettyCashFund.CurrentBalance += dto.ReturnedCashAmount;
            if (dto.AdditionalCashGivenAmount > 0)
                transaction.PettyCashFund.CurrentBalance -= dto.AdditionalCashGivenAmount;
        }

        if (dto.Items != null && dto.Items.Count > 0)
        {
            var itemIdx = 1;
            foreach (var item in dto.Items)
            {
                var transItem = new PettyCashTransactionItem
                {
                    CompanyId = dto.CompanyId,
                    PettyCashTransactionId = transaction.Id,
                    ItemNumber = itemIdx++,
                    ConceptDescription = item.ConceptDescription.Trim(),
                    Quantity = item.Quantity > 0 ? item.Quantity : 1,
                    UnitPrice = item.UnitPrice,
                    Subtotal = item.Subtotal,
                    VatRate = item.VatRate,
                    VatAmount = item.VatAmount,
                    RetainedVatAmount = item.RetainedVatAmount,
                    RetainedIsrAmount = item.RetainedIsrAmount,
                    TotalAmount = item.TotalAmount,
                    CfdiUuid = dto.CfdiUuid.Trim(),
                    FiscalExpenseAccount = !string.IsNullOrWhiteSpace(item.FiscalExpenseAccount) ? item.FiscalExpenseAccount.Trim() : "6100-001-001"
                };
                _context.PettyCashTransactionItems.Add(transItem);
            }
        }

        var auditLog = new PettyCashAuditLog
        {
            CompanyId = dto.CompanyId,
            EntityName = "PettyCashTransaction",
            EntityId = transaction.Id,
            Action = "VERIFY_EXPENSE_PROOF",
            PerformedBy = dto.VerifiedBy,
            TimestampUtc = DateTime.UtcNow,
            DetailsJson = $"{{\"CfdiUuid\":\"{dto.CfdiUuid}\",\"TotalAmount\":{dto.TotalAmount},\"ReturnedCash\":{dto.ReturnedCashAmount}}}",
            SecurityHashHmacSha256 = ComputeAuditHash($"VERIFY|{transaction.Id}|{dto.CfdiUuid}|{dto.TotalAmount}|{dto.VerifiedBy}")
        };
        _context.PettyCashAuditLogs.Add(auditLog);

        await _context.SaveChangesAsync(ct);

        var fundCode = transaction.PettyCashFund?.FundCode ?? "";
        var fundName = transaction.PettyCashFund?.FundName ?? "";
        var categoryName = transaction.ExpenseCategory?.CategoryName;

        var itemsList = transaction.Items.Select(i => new PettyCashTransactionItemDto(
            i.ItemNumber,
            i.ConceptDescription,
            i.Quantity,
            i.UnitPrice,
            i.Subtotal,
            i.VatRate,
            i.VatAmount,
            i.RetainedVatAmount,
            i.RetainedIsrAmount,
            i.TotalAmount,
            i.CfdiUuid,
            i.FiscalExpenseAccount
        )).ToList();

        var res = new PettyCashTransactionResponseDto(
            transaction.Id,
            transaction.CompanyId,
            transaction.PettyCashFundId,
            fundCode,
            fundName,
            transaction.TransactionFolio,
            transaction.TransactionDateUtc,
            transaction.TransactionType,
            transaction.ExpenseCategoryId,
            categoryName,
            transaction.BeneficiaryEmployeeId,
            transaction.BeneficiaryName,
            transaction.SupplierRfc,
            transaction.SupplierName,
            transaction.ConceptDescription,
            transaction.Subtotal,
            transaction.TaxAmount,
            transaction.RetainedTaxAmount,
            transaction.TotalAmount,
            transaction.Status,
            transaction.AuthorizedBy,
            transaction.AuthorizedAtUtc,
            transaction.ProofTicketFolio,
            transaction.CfdiUuid,
            transaction.ReplenishmentId,
            transaction.RequiresWorkOrder,
            transaction.WorkOrderId,
            transaction.UnitEconomicNumber,
            transaction.Notes,
            itemsList
        );

        return Result<PettyCashTransactionResponseDto>.Success(res);
    }

    public async Task<Result<PettyCashTransactionResponseDto>> ReviewComprobacionAsync(ReviewComprobacionDto dto, CancellationToken ct = default)
    {
        var transaction = await _context.PettyCashTransactions
            .Include(t => t.PettyCashFund)
            .Include(t => t.ExpenseCategory)
            .Include(t => t.Items)
            .FirstOrDefaultAsync(t => t.Id == dto.TransactionId && t.CompanyId == dto.CompanyId && !t.IsDeleted, ct);

        if (transaction == null)
            return Result<PettyCashTransactionResponseDto>.Failure("El movimiento de caja chica no existe.");

        if (dto.Decision == "ACEPTAR")
        {
            transaction.Status = "AUTORIZADO";
            transaction.AuthorizedBy = dto.Reviewer.Trim();
            transaction.AuthorizedAtUtc = DateTime.UtcNow;
            if (!string.IsNullOrWhiteSpace(dto.Notes))
                transaction.Notes = (transaction.Notes != null ? transaction.Notes + " | " : "") + dto.Notes.Trim();
        }
        else
        {
            transaction.Status = "RECHAZADO";
            transaction.Notes = (transaction.Notes != null ? transaction.Notes + " | " : "") +
                               $"Rechazado por {dto.Reviewer}: {dto.RejectionReason}";
        }

        transaction.UpdatedAtUtc = DateTime.UtcNow;
        transaction.UpdatedBy = dto.Reviewer;

        var auditLog = new PettyCashAuditLog
        {
            CompanyId = dto.CompanyId,
            EntityName = "PettyCashTransaction",
            EntityId = transaction.Id,
            Action = $"CONTRALORIA_REVIEW_{dto.Decision}",
            PerformedBy = dto.Reviewer,
            TimestampUtc = DateTime.UtcNow,
            DetailsJson = $"{{\"Decision\":\"{dto.Decision}\",\"RejectionReason\":\"{dto.RejectionReason}\"}}",
            SecurityHashHmacSha256 = ComputeAuditHash($"REVIEW|{transaction.Id}|{dto.Decision}|{dto.Reviewer}")
        };
        _context.PettyCashAuditLogs.Add(auditLog);

        await _context.SaveChangesAsync(ct);

        var fundCode = transaction.PettyCashFund?.FundCode ?? "";
        var fundName = transaction.PettyCashFund?.FundName ?? "";
        var categoryName = transaction.ExpenseCategory?.CategoryName;

        var itemsList = transaction.Items.Select(i => new PettyCashTransactionItemDto(
            i.ItemNumber,
            i.ConceptDescription,
            i.Quantity,
            i.UnitPrice,
            i.Subtotal,
            i.VatRate,
            i.VatAmount,
            i.RetainedVatAmount,
            i.RetainedIsrAmount,
            i.TotalAmount,
            i.CfdiUuid,
            i.FiscalExpenseAccount
        )).ToList();

        var res = new PettyCashTransactionResponseDto(
            transaction.Id,
            transaction.CompanyId,
            transaction.PettyCashFundId,
            fundCode,
            fundName,
            transaction.TransactionFolio,
            transaction.TransactionDateUtc,
            transaction.TransactionType,
            transaction.ExpenseCategoryId,
            categoryName,
            transaction.BeneficiaryEmployeeId,
            transaction.BeneficiaryName,
            transaction.SupplierRfc,
            transaction.SupplierName,
            transaction.ConceptDescription,
            transaction.Subtotal,
            transaction.TaxAmount,
            transaction.RetainedTaxAmount,
            transaction.TotalAmount,
            transaction.Status,
            transaction.AuthorizedBy,
            transaction.AuthorizedAtUtc,
            transaction.ProofTicketFolio,
            transaction.CfdiUuid,
            transaction.ReplenishmentId,
            transaction.RequiresWorkOrder,
            transaction.WorkOrderId,
            transaction.UnitEconomicNumber,
            transaction.Notes,
            itemsList
        );

        return Result<PettyCashTransactionResponseDto>.Success(res);
    }

    public async Task<Result<PettyCashEvidenceAttachmentDto>> UploadEvidenceAttachmentAsync(UploadPettyCashEvidenceDto dto, CancellationToken ct = default)
    {
        var transaction = await _context.PettyCashTransactions
            .FirstOrDefaultAsync(t => t.Id == dto.PettyCashTransactionId && t.CompanyId == dto.CompanyId && !t.IsDeleted, ct);

        if (transaction == null)
            return Result<PettyCashEvidenceAttachmentDto>.Failure("El movimiento de caja chica no existe.");

        var attachment = new PettyCashEvidenceAttachment
        {
            CompanyId = dto.CompanyId,
            PettyCashTransactionId = dto.PettyCashTransactionId,
            FileName = dto.FileName.Trim(),
            FileType = dto.FileType.Trim().ToUpperInvariant(),
            FilePath = dto.FilePath.Trim(),
            FileSizeBytes = dto.FileSizeBytes,
            DocumentFolio = dto.DocumentFolio?.Trim(),
            UserComments = dto.UserComments?.Trim(),
            Status = "ACTIVO",
            CreatedAtUtc = DateTime.UtcNow
        };

        _context.PettyCashEvidenceAttachments.Add(attachment);

        var auditLog = new PettyCashAuditLog
        {
            CompanyId = dto.CompanyId,
            EntityName = "PettyCashEvidenceAttachment",
            EntityId = attachment.Id,
            Action = "UPLOAD_EVIDENCE",
            PerformedBy = "System",
            TimestampUtc = DateTime.UtcNow,
            DetailsJson = $"{{\"FileName\":\"{dto.FileName}\",\"FileType\":\"{dto.FileType}\"}}",
            SecurityHashHmacSha256 = ComputeAuditHash($"EVIDENCE|{dto.PettyCashTransactionId}|{dto.FileName}|{dto.FileSizeBytes}")
        };
        _context.PettyCashAuditLogs.Add(auditLog);

        await _context.SaveChangesAsync(ct);

        var result = new PettyCashEvidenceAttachmentDto(
            attachment.Id,
            attachment.PettyCashTransactionId,
            attachment.FileName,
            attachment.FileType,
            attachment.FilePath,
            attachment.FileSizeBytes,
            attachment.DocumentFolio,
            attachment.SystemComments,
            attachment.UserComments,
            attachment.Status,
            attachment.CreatedAtUtc
        );

        return Result<PettyCashEvidenceAttachmentDto>.Success(result);
    }

    public async Task<IReadOnlyList<PettyCashEvidenceAttachmentDto>> GetEvidenceAttachmentsAsync(int transactionId, int companyId, CancellationToken ct = default)
    {
        return await _context.PettyCashEvidenceAttachments
            .Where(e => e.PettyCashTransactionId == transactionId && e.CompanyId == companyId && !e.IsDeleted)
            .OrderByDescending(e => e.CreatedAtUtc)
            .Select(e => new PettyCashEvidenceAttachmentDto(
                e.Id,
                e.PettyCashTransactionId,
                e.FileName,
                e.FileType,
                e.FilePath,
                e.FileSizeBytes,
                e.DocumentFolio,
                e.SystemComments,
                e.UserComments,
                e.Status,
                e.CreatedAtUtc
            ))
            .ToListAsync(ct);
    }
}
