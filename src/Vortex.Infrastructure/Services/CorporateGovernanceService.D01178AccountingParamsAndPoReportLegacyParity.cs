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
    public async Task<Result<List<AccountingParameterConfigLegacyDto>>> QueryAccountingParametersLegacyAsync(
        int companyId,
        string? filter = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<List<AccountingParameterConfigLegacyDto>>.Failure("CompanyId es obligatorio.", "VALIDATION_ERROR");

        var query = _dbContext.AccountingParameterConfigLegacyRecords
            .AsNoTracking()
            .Where(r => r.CompanyId == companyId);

        if (!string.IsNullOrWhiteSpace(filter))
        {
            var term = filter.Trim().ToUpperInvariant();
            query = query.Where(r =>
                (r.GroupName != null && r.GroupName.ToUpper().Contains(term))
                || (r.ParameterKey != null && r.ParameterKey.ToUpper().Contains(term))
                || (r.Description != null && r.Description.ToUpper().Contains(term))
                || (r.AccountCode != null && r.AccountCode.ToUpper().Contains(term))
                || (r.AccountName != null && r.AccountName.ToUpper().Contains(term)));
        }

        var rows = await query
            .OrderBy(r => r.GroupName)
            .ThenBy(r => r.ParameterKey)
            .ToListAsync(ct);

        return Result<List<AccountingParameterConfigLegacyDto>>.Success(
            rows.Select(MapAccountingParamToDto).ToList());
    }

    public async Task<Result<AccountingParameterConfigLegacyDto>> GetAccountingParameterDetailLegacyAsync(
        int companyId,
        int recordId,
        CancellationToken ct = default)
    {
        if (companyId <= 0 || recordId <= 0)
            return Result<AccountingParameterConfigLegacyDto>.Failure("CompanyId y RecordId son obligatorios.", "VALIDATION_ERROR");

        var row = await _dbContext.AccountingParameterConfigLegacyRecords
            .AsNoTracking()
            .FirstOrDefaultAsync(r => r.CompanyId == companyId && r.Id == recordId, ct);

        return row is null
            ? Result<AccountingParameterConfigLegacyDto>.Failure("Parametro contable no encontrado.", "NOT_FOUND")
            : Result<AccountingParameterConfigLegacyDto>.Success(MapAccountingParamToDto(row));
    }

    public async Task<Result<AccountingParameterConfigLegacyDto>> SaveAccountingParameterConfigLegacyAsync(
        SaveAccountingParameterConfigLegacyRequest request,
        CancellationToken ct = default)
    {
        var validation = await new SaveAccountingParameterConfigLegacyRequestValidator().ValidateAsync(request, ct);
        if (!validation.IsValid)
            return Result<AccountingParameterConfigLegacyDto>.Failure(validation.Errors[0].ErrorMessage, "VALIDATION_ERROR");

        var group = request.GroupName.Trim();
        var key = request.ParameterKey.Trim();
        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();

        AccountingParameterConfigLegacyRecord? existing = null;
        if (request.Id.HasValue && request.Id.Value > 0)
        {
            existing = await _dbContext.AccountingParameterConfigLegacyRecords
                .FirstOrDefaultAsync(r => r.CompanyId == request.CompanyId && r.Id == request.Id.Value, ct);
            if (existing is null)
                return Result<AccountingParameterConfigLegacyDto>.Failure("Parametro contable no encontrado.", "NOT_FOUND");
        }
        else
        {
            existing = await _dbContext.AccountingParameterConfigLegacyRecords
                .FirstOrDefaultAsync(r => r.CompanyId == request.CompanyId && r.GroupName == group && r.ParameterKey == key, ct);
        }

        if (existing is null)
        {
            existing = new AccountingParameterConfigLegacyRecord
            {
                CompanyId = request.CompanyId,
                GroupName = group,
                ParameterKey = key,
                Description = (request.Description ?? string.Empty).Trim(),
                CaptureParameterValue = request.CaptureParameterValue ?? false,
                PossibleValuesCsv = (request.PossibleValuesCsv ?? string.Empty).Trim(),
                AccountRequired = request.AccountRequired ?? false,
                AccountStatus = string.IsNullOrWhiteSpace(request.AccountStatus) ? "ACTIVA" : request.AccountStatus.Trim(),
                CreatedBy = actor,
                CreatedAtUtc = DateTime.UtcNow
            };
            _dbContext.AccountingParameterConfigLegacyRecords.Add(existing);
        }
        else
        {
            existing.GroupName = group;
            existing.ParameterKey = key;
            if (request.Description != null) existing.Description = request.Description.Trim();
            if (request.CaptureParameterValue.HasValue) existing.CaptureParameterValue = request.CaptureParameterValue.Value;
            if (request.PossibleValuesCsv != null) existing.PossibleValuesCsv = request.PossibleValuesCsv.Trim();
            if (request.AccountRequired.HasValue) existing.AccountRequired = request.AccountRequired.Value;
            if (!string.IsNullOrWhiteSpace(request.AccountStatus)) existing.AccountStatus = request.AccountStatus.Trim();
        }

        if (existing.CaptureParameterValue && request.SelectedValue != null)
        {
            var val = request.SelectedValue.Trim();
            var allowed = SplitCsvOptions(existing.PossibleValuesCsv);
            if (allowed.Count > 0 && !string.IsNullOrWhiteSpace(val)
                && !allowed.Any(opt => string.Equals(opt, val, StringComparison.OrdinalIgnoreCase)))
            {
                return Result<AccountingParameterConfigLegacyDto>.Failure(
                    "Valor de parametro no permitido segun posiblesValores.",
                    "INVALID_PARAMETER_VALUE");
            }
            existing.SelectedValue = val;
        }

        if (existing.AccountRequired)
        {
            var targetAccountId = request.AccountId ?? existing.AccountId;
            if (!targetAccountId.HasValue || targetAccountId.Value <= 0)
            {
                return Result<AccountingParameterConfigLegacyDto>.Failure(
                    "Cuenta Contable es obligatoria para este parametro.",
                    "ACCOUNT_REQUIRED");
            }

            existing.AccountId = targetAccountId;
            if (request.AccountCode != null) existing.AccountCode = request.AccountCode.Trim();
            if (request.AccountName != null) existing.AccountName = request.AccountName.Trim();
        }
        else if (request.AccountId.HasValue && request.AccountId.Value > 0)
        {
            existing.AccountId = request.AccountId;
            if (request.AccountCode != null) existing.AccountCode = request.AccountCode.Trim();
            if (request.AccountName != null) existing.AccountName = request.AccountName.Trim();
        }

        existing.UpdatedBy = actor;
        existing.UpdatedAtUtc = DateTime.UtcNow;
        await _dbContext.SaveChangesAsync(ct);

        return Result<AccountingParameterConfigLegacyDto>.Success(MapAccountingParamToDto(existing));
    }

    public async Task<Result<PurchaseOrderLineReportSummaryLegacyDto>> QueryPurchaseOrderLineReportLegacyAsync(
        int companyId,
        int? orderNumber = null,
        DateTime? startDateUtc = null,
        DateTime? endDateUtc = null,
        string? supplierName = null,
        string? productName = null,
        string? productCode = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<PurchaseOrderLineReportSummaryLegacyDto>.Failure("CompanyId es obligatorio.", "VALIDATION_ERROR");

        var today = DateTime.UtcNow.Date;
        var winStart = (startDateUtc ?? today.AddDays(-30)).Date;
        var winEnd = (endDateUtc ?? today).Date;
        var endExclusive = winEnd.AddDays(1);

        var query = _dbContext.PurchaseOrderLineReportLegacyRecords
            .AsNoTracking()
            .Where(r => r.CompanyId == companyId && r.OrderDateUtc >= winStart && r.OrderDateUtc < endExclusive);

        if (orderNumber.HasValue && orderNumber.Value > 0)
            query = query.Where(r => r.OrderNumber == orderNumber.Value);

        if (!string.IsNullOrWhiteSpace(supplierName))
        {
            var s = supplierName.Trim().ToUpperInvariant();
            query = query.Where(r => r.SupplierName != null && r.SupplierName.ToUpper().Contains(s));
        }

        if (!string.IsNullOrWhiteSpace(productName))
        {
            var p = productName.Trim().ToUpperInvariant();
            query = query.Where(r => r.ProductName != null && r.ProductName.ToUpper().Contains(p));
        }

        if (!string.IsNullOrWhiteSpace(productCode))
        {
            var c = productCode.Trim().ToUpperInvariant();
            query = query.Where(r => r.ProductCode != null && r.ProductCode.ToUpper().Contains(c));
        }

        var rows = await query
            .OrderByDescending(r => r.OrderDateUtc)
            .ThenByDescending(r => r.OrderNumber)
            .ToListAsync(ct);

        var items = rows.Select(MapPoLineToDto).ToList();
        return Result<PurchaseOrderLineReportSummaryLegacyDto>.Success(
            new PurchaseOrderLineReportSummaryLegacyDto(
                winStart,
                winEnd,
                items.Count,
                items.Sum(x => x.Quantity),
                items.Sum(x => x.UnitPrice),
                items.Sum(x => x.LineAmount),
                items));
    }

    public async Task<Result<List<PurchaseOrderLineReportRowLegacyDto>>> ExportPurchaseOrderLineReportLegacyAsync(
        int companyId,
        int? orderNumber = null,
        DateTime? startDateUtc = null,
        DateTime? endDateUtc = null,
        string? supplierName = null,
        string? productName = null,
        string? productCode = null,
        CancellationToken ct = default)
    {
        var report = await QueryPurchaseOrderLineReportLegacyAsync(
            companyId, orderNumber, startDateUtc, endDateUtc, supplierName, productName, productCode, ct);
        if (!report.IsSuccess)
            return Result<List<PurchaseOrderLineReportRowLegacyDto>>.Failure(report.Error!, report.ErrorCode!);

        if (report.Value!.Items.Count == 0)
            return Result<List<PurchaseOrderLineReportRowLegacyDto>>.Failure(
                "No hay registros ha Exportar",
                "NO_ROWS_TO_EXPORT");

        return Result<List<PurchaseOrderLineReportRowLegacyDto>>.Success(report.Value.Items);
    }

    public async Task<Result<PurchaseOrderLineReportRowLegacyDto>> SavePurchaseOrderLineReportLegacyAsync(
        SavePurchaseOrderLineReportLegacyRequest request,
        CancellationToken ct = default)
    {
        var validation = await new SavePurchaseOrderLineReportLegacyRequestValidator().ValidateAsync(request, ct);
        if (!validation.IsValid)
            return Result<PurchaseOrderLineReportRowLegacyDto>.Failure(validation.Errors[0].ErrorMessage, "VALIDATION_ERROR");

        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        var entity = new PurchaseOrderLineReportLegacyRecord
        {
            CompanyId = request.CompanyId,
            OrderNumber = request.OrderNumber,
            OrderDateUtc = request.OrderDateUtc.Date,
            SupplierName = request.SupplierName.Trim(),
            ProductName = request.ProductName.Trim(),
            ProductCode = request.ProductCode.Trim().ToUpperInvariant(),
            UnitOfMeasure = string.IsNullOrWhiteSpace(request.UnitOfMeasure) ? "PZA" : request.UnitOfMeasure.Trim().ToUpperInvariant(),
            Quantity = request.Quantity,
            UnitPrice = request.UnitPrice,
            LineAmount = request.LineAmount ?? (request.Quantity * request.UnitPrice),
            OrderInvoiceFolio = (request.OrderInvoiceFolio ?? string.Empty).Trim(),
            EntryInvoiceFolio = (request.EntryInvoiceFolio ?? string.Empty).Trim(),
            CreatedBy = actor,
            CreatedAtUtc = DateTime.UtcNow,
            UpdatedBy = actor,
            UpdatedAtUtc = DateTime.UtcNow
        };

        _dbContext.PurchaseOrderLineReportLegacyRecords.Add(entity);
        await _dbContext.SaveChangesAsync(ct);

        return Result<PurchaseOrderLineReportRowLegacyDto>.Success(MapPoLineToDto(entity));
    }

    private static List<string> SplitCsvOptions(string csv) => string.IsNullOrWhiteSpace(csv)
        ? new List<string>()
        : csv.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries).ToList();

    private static AccountingParameterConfigLegacyDto MapAccountingParamToDto(AccountingParameterConfigLegacyRecord r) => new(
        r.Id, r.CompanyId, r.GroupName, r.ParameterKey, r.Description,
        r.CaptureParameterValue, SplitCsvOptions(r.PossibleValuesCsv), r.SelectedValue,
        r.AccountRequired, r.AccountId, r.AccountCode, r.AccountName, r.AccountStatus);

    private static PurchaseOrderLineReportRowLegacyDto MapPoLineToDto(PurchaseOrderLineReportLegacyRecord r) => new(
        r.Id, r.CompanyId, r.OrderNumber, r.OrderDateUtc, r.SupplierName, r.ProductName, r.ProductCode,
        r.UnitOfMeasure, r.Quantity, r.UnitPrice, r.LineAmount, r.OrderInvoiceFolio, r.EntryInvoiceFolio);
}
