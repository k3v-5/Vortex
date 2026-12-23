using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Application.Validators;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class CorporateGovernanceService
{
    public async Task<Result<List<VendorInvoiceStatusMonitorLegacyDto>>> QueryVendorInvoiceStatusMonitorLegacyAsync(
        int companyId,
        DateTime? startDateUtc = null,
        DateTime? endDateUtc = null,
        string? approvalStatus = null,
        int? vendorId = null,
        bool isExternalVendorUser = false,
        int? externalVendorId = null,
        CancellationToken ct = default)
    {
        var queryResult = await FilterVendorInvoicesAsync(
            companyId, startDateUtc, endDateUtc, approvalStatus, vendorId, isExternalVendorUser, externalVendorId, false, ct);
        if (!queryResult.IsSuccess)
            return Result<List<VendorInvoiceStatusMonitorLegacyDto>>.Failure(queryResult.Error!, queryResult.ErrorCode);

        var items = queryResult.Value!.Rows.Select(MapVendorStandardDto).ToList();
        return Result<List<VendorInvoiceStatusMonitorLegacyDto>>.Success(items);
    }

    public async Task<Result<VendorInvoiceFullMonitorSummaryLegacyDto>> QueryVendorInvoiceFullMonitorLegacyAsync(
        int companyId,
        DateTime? startDateUtc = null,
        DateTime? endDateUtc = null,
        string? approvalStatus = null,
        int? vendorId = null,
        bool isExternalVendorUser = false,
        int? externalVendorId = null,
        CancellationToken ct = default)
    {
        var queryResult = await FilterVendorInvoicesAsync(
            companyId, startDateUtc, endDateUtc, approvalStatus, vendorId, isExternalVendorUser, externalVendorId, true, ct);
        if (!queryResult.IsSuccess)
            return Result<VendorInvoiceFullMonitorSummaryLegacyDto>.Failure(queryResult.Error!, queryResult.ErrorCode);

        var items = queryResult.Value!.Rows.Select(MapVendorFullDto).ToList();
        var pdfCount = items.Sum(x => x.InvoicePdfLinks.Count(p => p.HasDownloadablePdf));
        var totalBilled = items.Sum(x => x.TotalAmount);
        var totalOutstanding = items.Sum(x => x.OutstandingBalance);

        return Result<VendorInvoiceFullMonitorSummaryLegacyDto>.Success(
            new VendorInvoiceFullMonitorSummaryLegacyDto(
                queryResult.Value.WinStart,
                queryResult.Value.WinEnd,
                items.Count,
                pdfCount,
                totalBilled,
                totalOutstanding,
                items));
    }

    public async Task<Result<VendorInvoiceFullAuditMonitorLegacyDto>> SaveVendorInvoiceStatusMonitorLegacyAsync(
        SaveVendorInvoiceStatusMonitorLegacyRequest request,
        CancellationToken ct = default)
    {
        var val = await new SaveVendorInvoiceStatusMonitorLegacyRequestValidator().ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<VendorInvoiceFullAuditMonitorLegacyDto>.Failure(string.Join("; ", val.Errors.Select(e => e.ErrorMessage)), "VALIDATION_ERROR");

        var internalFolio = request.InternalFolio.Trim().ToUpperInvariant();
        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        var invDate = (request.InvoiceDateUtc ?? DateTime.UtcNow).Date;

        var entity = await _dbContext.VendorInvoiceStatusMonitorRecords
            .FirstOrDefaultAsync(x => !x.IsDeleted && x.CompanyId == request.CompanyId && x.InternalFolio == internalFolio, ct);

        if (entity == null)
        {
            entity = new VendorInvoiceStatusMonitorRecord
            {
                CompanyId = request.CompanyId,
                InternalFolio = internalFolio,
                InvoiceFolio = request.InvoiceFolio.Trim().ToUpperInvariant(),
                FiscalUuid = request.FiscalUuid.Trim().ToUpperInvariant(),
                VendorId = request.VendorId,
                VendorRfc = request.VendorRfc.Trim().ToUpperInvariant(),
                VendorLegalName = request.VendorLegalName.Trim(),
                InvoiceDateUtc = invDate,
                ExpenseCategory = string.IsNullOrWhiteSpace(request.ExpenseCategory) ? "FLETE" : request.ExpenseCategory.Trim().ToUpperInvariant(),
                TotalAmount = request.TotalAmount,
                OutstandingBalance = request.OutstandingBalance,
                ApprovalStatus = string.IsNullOrWhiteSpace(request.ApprovalStatus) ? "PENDIENTE" : request.ApprovalStatus.Trim().ToUpperInvariant(),
                SatStatus = string.IsNullOrWhiteSpace(request.SatStatus) ? "VIGENTE" : request.SatStatus.Trim().ToUpperInvariant(),
                Blacklist69BStatus = string.IsNullOrWhiteSpace(request.Blacklist69BStatus) ? "LIMPIO" : request.Blacklist69BStatus.Trim().ToUpperInvariant(),
                RawOrdersCsv = request.RawOrdersCsv.Trim(),
                RawCartasMatrix = request.RawCartasMatrix.Trim(),
                RawFacturasMatrix = request.RawFacturasMatrix.Trim(),
                IsFullAuditEligible = request.IsFullAuditEligible,
                PaymentDateUtc = request.PaymentDateUtc,
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = actor
            };
            _dbContext.VendorInvoiceStatusMonitorRecords.Add(entity);
        }
        else
        {
            entity.InvoiceFolio = request.InvoiceFolio.Trim().ToUpperInvariant();
            entity.FiscalUuid = request.FiscalUuid.Trim().ToUpperInvariant();
            entity.VendorId = request.VendorId;
            entity.VendorRfc = request.VendorRfc.Trim().ToUpperInvariant();
            entity.VendorLegalName = request.VendorLegalName.Trim();
            entity.InvoiceDateUtc = invDate;
            entity.ExpenseCategory = string.IsNullOrWhiteSpace(request.ExpenseCategory) ? entity.ExpenseCategory : request.ExpenseCategory.Trim().ToUpperInvariant();
            entity.TotalAmount = request.TotalAmount;
            entity.OutstandingBalance = request.OutstandingBalance;
            entity.ApprovalStatus = string.IsNullOrWhiteSpace(request.ApprovalStatus) ? entity.ApprovalStatus : request.ApprovalStatus.Trim().ToUpperInvariant();
            entity.SatStatus = string.IsNullOrWhiteSpace(request.SatStatus) ? entity.SatStatus : request.SatStatus.Trim().ToUpperInvariant();
            entity.Blacklist69BStatus = string.IsNullOrWhiteSpace(request.Blacklist69BStatus) ? entity.Blacklist69BStatus : request.Blacklist69BStatus.Trim().ToUpperInvariant();
            entity.RawOrdersCsv = request.RawOrdersCsv.Trim();
            entity.RawCartasMatrix = request.RawCartasMatrix.Trim();
            entity.RawFacturasMatrix = request.RawFacturasMatrix.Trim();
            entity.IsFullAuditEligible = request.IsFullAuditEligible;
            entity.PaymentDateUtc = request.PaymentDateUtc;
            entity.UpdatedAtUtc = DateTime.UtcNow;
            entity.UpdatedBy = actor;
        }

        await _dbContext.SaveChangesAsync(ct);
        return Result<VendorInvoiceFullAuditMonitorLegacyDto>.Success(MapVendorFullDto(entity));
    }

    private async Task<Result<(DateTime WinStart, DateTime WinEnd, List<VendorInvoiceStatusMonitorRecord> Rows)>> FilterVendorInvoicesAsync(
        int companyId,
        DateTime? startDateUtc,
        DateTime? endDateUtc,
        string? approvalStatus,
        int? vendorId,
        bool isExternalVendorUser,
        int? externalVendorId,
        bool fullAuditOnly,
        CancellationToken ct)
    {
        if (companyId <= 0)
            return Result<(DateTime, DateTime, List<VendorInvoiceStatusMonitorRecord>)>.Failure("CompanyId es obligatorio.", "VALIDATION_ERROR");

        // Legacy brwMonitorEstatusFacturaProveedor[Completo].aspx.cs defaults window to [Today.AddDays(-7), Today].
        var winStart = (startDateUtc ?? DateTime.UtcNow.Date.AddDays(-7)).Date;
        var winEnd = (endDateUtc ?? DateTime.UtcNow.Date).Date;
        if (winStart > winEnd)
            return Result<(DateTime, DateTime, List<VendorInvoiceStatusMonitorRecord>)>.Failure("La fecha inicial no puede superar a la fecha final.", "INVALID_DATE_RANGE");

        var scopedVendorId = vendorId;
        if (isExternalVendorUser)
        {
            if (!externalVendorId.HasValue || externalVendorId.Value <= 0)
                return Result<(DateTime, DateTime, List<VendorInvoiceStatusMonitorRecord>)>.Failure("El usuario externo requiere proveedor vinculado.", "CROSS_VENDOR_ACCESS_FORBIDDEN");
            if (vendorId.HasValue && vendorId.Value > 0 && vendorId.Value != externalVendorId.Value)
                return Result<(DateTime, DateTime, List<VendorInvoiceStatusMonitorRecord>)>.Failure("Un usuario externo no puede consultar facturas de otro proveedor.", "CROSS_VENDOR_ACCESS_FORBIDDEN");
            scopedVendorId = externalVendorId.Value;
        }

        var query = _dbContext.VendorInvoiceStatusMonitorRecords
            .AsNoTracking()
            .Where(x => !x.IsDeleted && x.CompanyId == companyId && x.InvoiceDateUtc.Date >= winStart && x.InvoiceDateUtc.Date <= winEnd);

        if (fullAuditOnly)
            query = query.Where(x => x.IsFullAuditEligible);

        if (scopedVendorId.HasValue && scopedVendorId.Value > 0)
            query = query.Where(x => x.VendorId == scopedVendorId.Value);

        if (!string.IsNullOrWhiteSpace(approvalStatus) && !string.Equals(approvalStatus.Trim(), "TODOS", StringComparison.OrdinalIgnoreCase))
        {
            var st = approvalStatus.Trim().ToUpperInvariant();
            query = query.Where(x => x.ApprovalStatus == st);
        }

        var rows = await query.OrderByDescending(x => x.InvoiceDateUtc).ThenByDescending(x => x.Id).ToListAsync(ct);
        return Result<(DateTime, DateTime, List<VendorInvoiceStatusMonitorRecord>)>.Success((winStart, winEnd, rows));
    }

    private static string NormalizeDistinctOrdersCsv(string rawCsv) =>
        string.IsNullOrWhiteSpace(rawCsv)
            ? string.Empty
            : string.Join(", ", rawCsv.Split(',', StringSplitOptions.RemoveEmptyEntries)
                .Select(x => x.Trim())
                .Where(x => !string.IsNullOrWhiteSpace(x))
                .Distinct(StringComparer.OrdinalIgnoreCase));

    private static List<List<string>> ParseLegacyBracketMatrix(string input)
    {
        var result = new List<List<string>>();
        if (string.IsNullOrWhiteSpace(input))
            return result;

        var trimmed = input.Trim().Trim('[', ']');
        if (string.IsNullOrWhiteSpace(trimmed))
            return result;

        foreach (var group in trimmed.Split("],[", StringSplitOptions.None))
        {
            var clean = group.Replace("[", string.Empty).Replace("]", string.Empty);
            result.Add(clean.Split(',').Select(x => x.Trim()).ToList());
        }

        return result;
    }

    private static List<VendorInstructionLetterLinkDto> ParseInstructionLetters(string raw) =>
        ParseLegacyBracketMatrix(raw)
            .Select(g => new VendorInstructionLetterLinkDto(
                g.Count > 0 ? g[0] : string.Empty,
                g.Count > 1 ? g[1] : string.Empty,
                g.Count > 2 ? g[2] : string.Empty))
            .ToList();

    private static List<VendorInvoicePdfLinkDto> ParseInvoicePdfLinks(string raw) =>
        ParseLegacyBracketMatrix(raw)
            .Select(g =>
            {
                var pdfId = g.Count > 1 ? g[1] : "0";
                return new VendorInvoicePdfLinkDto(
                    g.Count > 0 ? g[0] : string.Empty,
                    pdfId,
                    g.Count > 2 ? g[2] : string.Empty,
                    !string.IsNullOrWhiteSpace(pdfId) && pdfId != "0");
            })
            .ToList();

    private static VendorInvoiceStatusMonitorLegacyDto MapVendorStandardDto(VendorInvoiceStatusMonitorRecord e) =>
        new(
            e.Id, e.CompanyId, e.InternalFolio, e.InvoiceFolio, e.FiscalUuid,
            e.VendorId, e.VendorRfc, e.VendorLegalName, e.InvoiceDateUtc, e.ExpenseCategory,
            e.TotalAmount, e.OutstandingBalance, e.ApprovalStatus,
            NormalizeDistinctOrdersCsv(e.RawOrdersCsv),
            ParseInstructionLetters(e.RawCartasMatrix),
            ParseInvoicePdfLinks(e.RawFacturasMatrix));

    private static VendorInvoiceFullAuditMonitorLegacyDto MapVendorFullDto(VendorInvoiceStatusMonitorRecord e) =>
        new(
            e.Id, e.CompanyId, e.InternalFolio, e.InvoiceFolio, e.FiscalUuid,
            e.VendorId, e.VendorRfc, e.VendorLegalName, e.InvoiceDateUtc, e.ExpenseCategory,
            e.TotalAmount, e.OutstandingBalance, e.ApprovalStatus, e.SatStatus, e.Blacklist69BStatus,
            e.IsFullAuditEligible, e.PaymentDateUtc,
            NormalizeDistinctOrdersCsv(e.RawOrdersCsv),
            ParseInstructionLetters(e.RawCartasMatrix),
            ParseInvoicePdfLinks(e.RawFacturasMatrix));
}
