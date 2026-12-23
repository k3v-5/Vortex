using System;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Application.Validators;
using Vortex.Common.Results;

namespace Vortex.Infrastructure.Services;

public partial class ExtraordinaryExpenseService
{
    public async Task<Result<ExtraordinaryReceiptsStampingReportResultLegacyDto>> QueryExtraordinaryReceiptsStampingReportLegacyAsync(
        int companyId,
        int? receiptId = null,
        string? employeeName = null,
        DateTime? startDateUtc = null,
        DateTime? endDateUtc = null,
        string? folio = null,
        string? stampingStatus = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<ExtraordinaryReceiptsStampingReportResultLegacyDto>.Failure("CompanyId debe ser mayor a 0.", "VALIDATION_ERROR");

        var query = _dbContext.ExtraordinaryPayrollReceiptRecords
            .AsNoTracking()
            .Where(x => !x.IsDeleted && x.CompanyId == companyId);

        if (receiptId is > 0)
            query = query.Where(x => x.Id == receiptId.Value);

        if (!string.IsNullOrWhiteSpace(employeeName))
        {
            var term = employeeName.Trim();
            query = query.Where(x => x.EmployeeName.Contains(term) || x.EmployeeNumber.Contains(term));
        }

        if (!string.IsNullOrWhiteSpace(folio))
        {
            var term = folio.Trim();
            query = query.Where(x => x.ReceiptFolio.Contains(term));
        }

        if (!string.IsNullOrWhiteSpace(stampingStatus) && !string.Equals(stampingStatus, "ALL", StringComparison.OrdinalIgnoreCase))
        {
            var st = stampingStatus.Trim().ToUpperInvariant();
            query = query.Where(x => x.Status.ToUpper() == st);
        }

        if (startDateUtc.HasValue)
        {
            var start = DateTime.SpecifyKind(startDateUtc.Value.Date, DateTimeKind.Utc);
            query = query.Where(x => x.IssueDate >= start);
        }

        if (endDateUtc.HasValue)
        {
            var end = DateTime.SpecifyKind(
                endDateUtc.Value.TimeOfDay == TimeSpan.Zero ? endDateUtc.Value.Date.AddDays(1).AddTicks(-1) : endDateUtc.Value,
                DateTimeKind.Utc);
            query = query.Where(x => x.IssueDate <= end);
        }

        var items = await query
            .OrderByDescending(x => x.IssueDate)
            .ThenByDescending(x => x.Id)
            .Select(x => new ExtraordinaryReceiptStampingItemLegacyDto(
                x.Id,
                x.ReceiptFolio,
                x.EmployeeId,
                x.EmployeeName,
                x.EmployeeNumber,
                x.IssueDate,
                x.TotalPerceptions,
                x.TotalDeductions,
                x.NetAmount,
                x.ReasonDescription,
                x.Status,
                x.CfdiUuid ?? string.Empty,
                x.AuthorizationToken ?? string.Empty))
            .ToListAsync(ct);

        return Result<ExtraordinaryReceiptsStampingReportResultLegacyDto>.Success(
            new ExtraordinaryReceiptsStampingReportResultLegacyDto(
                companyId,
                items.Count,
                items.Sum(i => i.NetAmount),
                items.Count(i => string.Equals(i.Status, "STAMPED", StringComparison.OrdinalIgnoreCase)),
                items.Count(i => string.Equals(i.Status, "PENDING_AUTHORIZATION", StringComparison.OrdinalIgnoreCase)),
                items));
    }

    public async Task<Result<ExtraordinaryReceiptStampingActionResultLegacyDto>> StampOrCancelExtraordinaryPayrollReceiptLegacyAsync(
        StampOrCancelExtraordinaryReceiptLegacyRequest request,
        CancellationToken ct = default)
    {
        var validation = await new StampOrCancelExtraordinaryReceiptLegacyRequestValidator().ValidateAsync(request, ct);
        if (!validation.IsValid)
            return Result<ExtraordinaryReceiptStampingActionResultLegacyDto>.Failure(validation.Errors[0].ErrorMessage, "VALIDATION_ERROR");

        var rec = await _dbContext.ExtraordinaryPayrollReceiptRecords
            .FirstOrDefaultAsync(x => !x.IsDeleted && x.CompanyId == request.CompanyId && x.Id == request.ReceiptId, ct);
        if (rec == null)
            return Result<ExtraordinaryReceiptStampingActionResultLegacyDto>.Failure("Recibo de gasto extraordinario no encontrado.", "NOT_FOUND");

        var nowUtc = DateTime.UtcNow;
        var actor = string.IsNullOrWhiteSpace(request.PerformedBy) ? "SYSTEM" : request.PerformedBy.Trim();

        if (request.CancelInsteadOfStamp)
        {
            rec.Status = "CANCELLED";
            rec.AuthorizationToken = $"CAN-{nowUtc:yyyyMMddHHmmss}";
        }
        else
        {
            if (string.IsNullOrWhiteSpace(rec.CfdiUuid))
                rec.CfdiUuid = Guid.NewGuid().ToString().ToUpperInvariant();
            rec.Status = "STAMPED";
            rec.AuthorizedAtUtc = nowUtc;
            rec.AuthorizedBy = actor;
        }

        rec.UpdatedAtUtc = nowUtc;
        rec.UpdatedBy = actor;
        await _dbContext.SaveChangesAsync(ct);

        var msg = request.CancelInsteadOfStamp ? "Timbrado cancelado correctamente." : "Timbrado de gasto extraordinario realizado.";
        return Result<ExtraordinaryReceiptStampingActionResultLegacyDto>.Success(
            new ExtraordinaryReceiptStampingActionResultLegacyDto(rec.Id, rec.Status, rec.CfdiUuid ?? string.Empty, msg));
    }

    public async Task<Result<ExtraordinaryExpensesReportResultLegacyDto>> QueryExtraordinaryExpensesReportLegacyAsync(
        int companyId,
        string? driverName = null,
        string? createdByUser = null,
        DateTime? startDateUtc = null,
        DateTime? endDateUtc = null,
        string? status = null,
        int? receiptMasterId = null,
        string? tripOrUnitFilter = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<ExtraordinaryExpensesReportResultLegacyDto>.Failure("CompanyId debe ser mayor a 0.", "VALIDATION_ERROR");

        // Legacy default range (brwReporteGastosExtraordinarios.aspx.cs L37-38): Today-30d .. Today
        var nowUtc = DateTime.UtcNow;
        var start = DateTime.SpecifyKind((startDateUtc ?? nowUtc.AddDays(-30)).Date, DateTimeKind.Utc);
        var rawEnd = endDateUtc ?? nowUtc.Date;
        var end = DateTime.SpecifyKind(
            rawEnd.TimeOfDay == TimeSpan.Zero ? rawEnd.Date.AddDays(1).AddTicks(-1) : rawEnd,
            DateTimeKind.Utc);

        var query = _dbContext.ExtraordinaryExpenseReceiptMasters
            .AsNoTracking()
            .Include(r => r.Details.Where(d => !d.IsDeleted))
            .Where(r => !r.IsDeleted
                && r.CompanyId == companyId
                && r.ReceiptDateUtc >= start
                && r.ReceiptDateUtc <= end);

        if (receiptMasterId is > 0)
            query = query.Where(r => r.Id == receiptMasterId.Value);

        if (!string.IsNullOrWhiteSpace(driverName))
        {
            var term = driverName.Trim();
            query = query.Where(r => r.DriverFullName.Contains(term));
        }

        if (!string.IsNullOrWhiteSpace(createdByUser))
        {
            var term = createdByUser.Trim();
            query = query.Where(r => r.CreatedBy.Contains(term));
        }

        if (!string.IsNullOrWhiteSpace(status) && !string.Equals(status, "ALL", StringComparison.OrdinalIgnoreCase))
        {
            var st = status.Trim().ToUpperInvariant();
            query = query.Where(r => r.Status.ToUpper() == st);
        }

        if (!string.IsNullOrWhiteSpace(tripOrUnitFilter))
        {
            var term = tripOrUnitFilter.Trim();
            query = query.Where(r => r.TractorUnitCode.Contains(term) || (r.TripFolio != null && r.TripFolio.Contains(term)));
        }

        var rows = await query
            .OrderByDescending(r => r.ReceiptDateUtc)
            .ThenByDescending(r => r.Id)
            .ToListAsync(ct);

        var items = rows.Select(r => new ExtraordinaryExpenseReportItemLegacyDto(
            r.Id,
            r.ReceiptFolio,
            r.ReceiptDateUtc,
            r.DriverEmployeeId,
            r.DriverFullName,
            r.TractorUnitCode,
            r.TripFolio ?? string.Empty,
            r.SubtotalAmountMxn,
            r.TaxesAmountMxn,
            r.TotalAmountMxn,
            r.Status,
            r.DigitalSignatureSha256 ?? string.Empty,
            r.Details.Count)).ToList();

        return Result<ExtraordinaryExpensesReportResultLegacyDto>.Success(
            new ExtraordinaryExpensesReportResultLegacyDto(
                companyId,
                start,
                end,
                items.Count,
                items.Sum(i => i.TotalAmountMxn),
                items));
    }

    public async Task<Result<ExtraordinaryExpenseReportItemLegacyDto>> SignExtraordinaryExpenseReceiptLegacyAsync(
        int companyId,
        int receiptMasterId,
        string? performedBy = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0 || receiptMasterId <= 0)
            return Result<ExtraordinaryExpenseReportItemLegacyDto>.Failure("CompanyId y ReceiptMasterId son obligatorios.", "VALIDATION_ERROR");

        var master = await _dbContext.ExtraordinaryExpenseReceiptMasters
            .Include(r => r.Details.Where(d => !d.IsDeleted))
            .FirstOrDefaultAsync(r => !r.IsDeleted && r.CompanyId == companyId && r.Id == receiptMasterId, ct);

        if (master == null)
            return Result<ExtraordinaryExpenseReportItemLegacyDto>.Failure("Recibo extraordinario no encontrado.", "NOT_FOUND");

        var nowUtc = DateTime.UtcNow;
        var actor = string.IsNullOrWhiteSpace(performedBy) ? "SYSTEM" : performedBy.Trim();
        var raw = $"{companyId}|{master.Id}|{master.ReceiptFolio}|{master.TotalAmountMxn}|{actor}|{nowUtc:O}";
        var hash = Vortex.Common.Security.AuditDigestHelper.ComputeHexUpper(raw);

        master.Status = "FIRMADO";
        master.DigitalSignatureSha256 = hash;
        master.AuthorizedBy = actor;
        master.AuthorizedAtUtc = nowUtc;
        master.UpdatedAtUtc = nowUtc;
        master.UpdatedBy = actor;
        await _dbContext.SaveChangesAsync(ct);

        return Result<ExtraordinaryExpenseReportItemLegacyDto>.Success(
            new ExtraordinaryExpenseReportItemLegacyDto(
                master.Id,
                master.ReceiptFolio,
                master.ReceiptDateUtc,
                master.DriverEmployeeId,
                master.DriverFullName,
                master.TractorUnitCode,
                master.TripFolio ?? string.Empty,
                master.SubtotalAmountMxn,
                master.TaxesAmountMxn,
                master.TotalAmountMxn,
                master.Status,
                master.DigitalSignatureSha256,
                master.Details.Count));
    }
}
