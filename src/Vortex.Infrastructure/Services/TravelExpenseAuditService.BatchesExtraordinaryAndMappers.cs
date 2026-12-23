using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Common.Results;
using Vortex.Application.Features.TravelExpenseAudit.DTOs;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;

namespace Vortex.Infrastructure.Services;

public partial class TravelExpenseAuditService
{
    public async Task<Result<ExpenseDigitalAttachmentDto>> UploadAttachmentAsync(
        UploadDigitalAttachmentRequest request,
        CancellationToken cancellationToken = default)
    {
        var header = await _context.ExpenseVoucherAuditHeaders
            .FirstOrDefaultAsync(h => h.Id == request.ExpenseHeaderId && h.CompanyId == CurrentCompanyId && !h.IsDeleted, cancellationToken);

        if (header == null)
            return Result<ExpenseDigitalAttachmentDto>.Failure($"No se encontró la solicitud de viáticos {request.ExpenseHeaderId}.");

        var bytes = string.IsNullOrWhiteSpace(request.Base64Content)
            ? Encoding.UTF8.GetBytes(request.FileName)
            : Convert.FromBase64String(request.Base64Content);

        var hash = Vortex.Common.Security.AuditDigestHelper.ComputeHexUpper(bytes);
        var storagePath = $"/vault/expenses/{header.CompanyId}/{DateTime.UtcNow.Year}/{header.Folio}/{request.FileName}";

        var attachment = new ExpenseDigitalAttachment
        {
            CompanyId = CurrentCompanyId,
            ExpenseHeaderId = header.Id,
            VoucherDetailId = request.VoucherDetailId,
            FileName = request.FileName,
            FileExtension = request.FileExtension,
            ContentType = request.ContentType,
            FileSizeBytes = request.FileSizeBytes > 0 ? request.FileSizeBytes : bytes.Length,
            StoragePath = storagePath,
            HashSha256 = hash,
            AttachmentCategory = request.AttachmentCategory,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "Vortex Document Vault"
        };

        _context.ExpenseDigitalAttachments.Add(attachment);
        await _context.SaveChangesAsync(cancellationToken);

        return Result<ExpenseDigitalAttachmentDto>.Success(MapAttachmentToDto(attachment));
    }

    public async Task<List<ExpenseDigitalAttachmentDto>> GetAttachmentsByHeaderIdAsync(
        int headerId,
        CancellationToken cancellationToken = default)
    {
        var list = await _context.ExpenseDigitalAttachments
            .Where(a => a.ExpenseHeaderId == headerId && a.CompanyId == CurrentCompanyId && !a.IsDeleted)
            .OrderByDescending(a => a.Id)
            .ToListAsync(cancellationToken);

        return list.Select(MapAttachmentToDto).ToList();
    }

    public async Task<Result<ExpenseConsolidatedBatchDto>> ConsolidateExpenseRequestsAsync(
        ConsolidateExpenseRequestsPayload payload,
        CancellationToken cancellationToken = default)
    {
        if (payload.ExpenseHeaderIds == null || payload.ExpenseHeaderIds.Count < 2)
            return Result<ExpenseConsolidatedBatchDto>.Failure("Se requieren al menos 2 solicitudes de viáticos para consolidar.");

        var headers = await _context.ExpenseVoucherAuditHeaders
            .Where(h => payload.ExpenseHeaderIds.Contains(h.Id) && h.CompanyId == CurrentCompanyId && !h.IsDeleted)
            .ToListAsync(cancellationToken);

        if (headers.Count < payload.ExpenseHeaderIds.Count)
            return Result<ExpenseConsolidatedBatchDto>.Failure("Una o más solicitudes de viáticos no fueron encontradas o no pertenecen a la empresa activa.");

        var count = await _context.ExpenseConsolidatedBatches.CountAsync(cancellationToken);
        var batchFolio = $"LOT-VIAT-{DateTime.UtcNow.Year}-{(count + 1):D4}";

        var totalReq = headers.Sum(h => h.RequestedAmount);
        var totalVer = headers.Sum(h => h.VerifiedAmount);
        var balance = headers.Sum(h => h.DisbursedAmount) - totalVer;

        var employeeName = headers.FirstOrDefault()?.EmployeeFullName ?? "Operador Consolidado";

        var batch = new ExpenseConsolidatedBatch
        {
            CompanyId = CurrentCompanyId,
            BatchFolio = batchFolio,
            EmployeeId = payload.EmployeeId,
            EmployeeFullName = employeeName,
            ConsolidatedRequestsCount = headers.Count,
            TotalRequestedAmount = totalReq,
            TotalVerifiedAmount = totalVer,
            ConsolidatedNetBalance = balance,
            Status = "CONSOLIDADO",
            ConsolidationReason = payload.ConsolidationReason,
            ProcessedBy = payload.ProcessedBy,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = payload.ProcessedBy
        };

        _context.ExpenseConsolidatedBatches.Add(batch);
        await _context.SaveChangesAsync(cancellationToken);

        foreach (var h in headers)
        {
            h.IsConsolidated = true;
            h.ConsolidatedBatchId = batch.Id;
            h.Comments = $"{h.Comments} | Fusionado en lote {batchFolio}";
            h.UpdatedAtUtc = DateTime.UtcNow;
        }

        await _context.SaveChangesAsync(cancellationToken);
        return Result<ExpenseConsolidatedBatchDto>.Success(MapBatchToDto(batch));
    }

    public async Task<List<ExpenseConsolidatedBatchDto>> GetConsolidatedBatchesAsync(CancellationToken cancellationToken = default)
    {
        var list = await _context.ExpenseConsolidatedBatches
            .Where(b => b.CompanyId == CurrentCompanyId && !b.IsDeleted)
            .OrderByDescending(b => b.Id)
            .ToListAsync(cancellationToken);

        return list.Select(MapBatchToDto).ToList();
    }

    public async Task<Result<ExtraordinaryExpenseAuthorizationDto>> CreateExtraordinaryExpenseAsync(
        CreateExtraordinaryExpenseRequest request,
        CancellationToken cancellationToken = default)
    {
        var policy = _policyProvider.GetPolicy<IExpenseVoucherAuditPolicy>(CurrentCompanyId);

        if (!policy.ValidateExtraordinaryExpenseThreshold(
            request.AmountRequested,
            request.ExpenseConcept,
            out var requiresExecutiveApproval,
            out var error))
        {
            return Result<ExtraordinaryExpenseAuthorizationDto>.Failure(error);
        }

        var count = await _context.ExtraordinaryExpenseAuthorizations.CountAsync(cancellationToken);
        var incidentFolio = $"INC-GTO-{(count + 1):D5}";

        var auth = new ExtraordinaryExpenseAuthorization
        {
            CompanyId = CurrentCompanyId,
            IncidentFolio = string.IsNullOrWhiteSpace(request.IncidentFolio) ? incidentFolio : request.IncidentFolio,
            TripFolio = request.TripFolio,
            EmployeeId = request.EmployeeId,
            EmployeeFullName = request.EmployeeFullName,
            ExpenseConcept = request.ExpenseConcept,
            AmountRequested = request.AmountRequested,
            AmountApproved = 0,
            Justification = request.Justification,
            LocationHighway = request.LocationHighway,
            ApprovalStatus = "PENDIENTE",
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "Operador / Cabina Tráfico"
        };

        _context.ExtraordinaryExpenseAuthorizations.Add(auth);
        await _context.SaveChangesAsync(cancellationToken);

        return Result<ExtraordinaryExpenseAuthorizationDto>.Success(MapExtraordinaryToDto(auth));
    }

    public async Task<Result<ExtraordinaryExpenseAuthorizationDto>> AuthorizeExtraordinaryExpenseAsync(
        int id,
        AuthorizeExtraordinaryExpenseRequest request,
        CancellationToken cancellationToken = default)
    {
        var auth = await _context.ExtraordinaryExpenseAuthorizations
            .FirstOrDefaultAsync(a => a.Id == id && a.CompanyId == CurrentCompanyId && !a.IsDeleted, cancellationToken);

        if (auth == null)
            return Result<ExtraordinaryExpenseAuthorizationDto>.Failure($"No se encontró la solicitud extraordinaria con ID {id}.");

        auth.ApprovalStatus = request.IsApproved ? "APROBADO_GERENCIA" : "RECHAZADO";
        auth.AmountApproved = request.IsApproved ? (request.ApprovedAmount > 0 ? request.ApprovedAmount : auth.AmountRequested) : 0;
        auth.AuthorizedBy = request.AuthorizedBy;
        auth.ApprovalDate = DateTime.UtcNow;
        auth.Justification = $"{auth.Justification} | Resolución: {request.Notes}";
        auth.UpdatedAtUtc = DateTime.UtcNow;
        auth.UpdatedBy = request.AuthorizedBy;

        await _context.SaveChangesAsync(cancellationToken);
        return Result<ExtraordinaryExpenseAuthorizationDto>.Success(MapExtraordinaryToDto(auth));
    }

    public async Task<List<ExtraordinaryExpenseAuthorizationDto>> GetExtraordinaryExpensesAsync(
        string? approvalStatus = null,
        CancellationToken cancellationToken = default)
    {
        var query = _context.ExtraordinaryExpenseAuthorizations
            .Where(e => e.CompanyId == CurrentCompanyId && !e.IsDeleted);

        if (!string.IsNullOrWhiteSpace(approvalStatus))
            query = query.Where(e => e.ApprovalStatus == approvalStatus);

        var list = await query
            .OrderByDescending(e => e.Id)
            .ToListAsync(cancellationToken);

        return list.Select(MapExtraordinaryToDto).ToList();
    }

    private static ExpenseVoucherAuditHeaderDto MapHeaderToDto(ExpenseVoucherAuditHeader h) =>
        new(
            h.Id,
            h.CompanyId,
            h.Folio,
            h.EmployeeId,
            h.EmployeeCode,
            h.EmployeeFullName,
            h.AuthorizedById,
            h.AuthorizedByName,
            h.RequestDate,
            h.AuthorizationDate,
            h.ReturnDate,
            h.VerificationDate,
            h.Purpose,
            h.Destination,
            h.VehicleCode,
            h.TripFolio,
            h.RequestedAmount,
            h.DisbursedAmount,
            h.VerifiedAmount,
            h.BalanceRefundAmount,
            h.Status,
            h.Comments,
            h.CancellationReason,
            h.IsConsolidated,
            h.ConsolidatedBatchId,
            h.VoucherDetails?.Count ?? 0,
            h.Attachments?.Count ?? 0,
            h.CreatedAtUtc
        );

    private static ExpenseVoucherAuditDetailDto MapDetailToDto(ExpenseVoucherAuditDetail d) =>
        new(
            d.Id,
            d.CompanyId,
            d.ExpenseHeaderId,
            d.DocumentType,
            d.DocumentFolio,
            d.DocumentSeries,
            d.FiscalUuid,
            d.SupplierRfc,
            d.SupplierName,
            d.DocumentDate,
            d.ExpenseCategory,
            d.IsTaxDeductible,
            d.SubtotalAmount,
            d.VatPercentage,
            d.VatAmount,
            d.VatRetainedAmount,
            d.OtherTaxesAmount,
            d.NetTotalAmount,
            d.AuthorizedAmount,
            d.ImmediateBossAuditor,
            d.ImmediateBossAuditDate,
            d.AccountingAuditor,
            d.AccountingAuditDate,
            d.Status,
            d.Notes,
            d.XmlFileId,
            d.PdfFileId
        );

    private static ExpenseDigitalAttachmentDto MapAttachmentToDto(ExpenseDigitalAttachment a) =>
        new(
            a.Id,
            a.CompanyId,
            a.ExpenseHeaderId,
            a.VoucherDetailId,
            a.FileName,
            a.FileExtension,
            a.ContentType,
            a.FileSizeBytes,
            a.StoragePath,
            a.HashSha256,
            a.AttachmentCategory,
            a.CreatedAtUtc
        );

    private static ExpenseConsolidatedBatchDto MapBatchToDto(ExpenseConsolidatedBatch b) =>
        new(
            b.Id,
            b.CompanyId,
            b.BatchFolio,
            b.EmployeeId,
            b.EmployeeFullName,
            b.ConsolidatedRequestsCount,
            b.TotalRequestedAmount,
            b.TotalVerifiedAmount,
            b.ConsolidatedNetBalance,
            b.Status,
            b.ConsolidationReason,
            b.ProcessedBy,
            b.CreatedAtUtc
        );

    private static ExtraordinaryExpenseAuthorizationDto MapExtraordinaryToDto(ExtraordinaryExpenseAuthorization e) =>
        new(
            e.Id,
            e.CompanyId,
            e.IncidentFolio,
            e.TripFolio,
            e.EmployeeId,
            e.EmployeeFullName,
            e.ExpenseConcept,
            e.AmountRequested,
            e.AmountApproved,
            e.Justification,
            e.LocationHighway,
            e.ApprovalStatus,
            e.AuthorizedBy,
            e.ApprovalDate,
            e.CreatedAtUtc
        );
}
