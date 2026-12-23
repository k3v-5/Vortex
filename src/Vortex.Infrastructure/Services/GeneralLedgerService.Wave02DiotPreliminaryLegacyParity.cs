using System;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Features.GeneralLedger.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class GeneralLedgerService
{
    public async Task<Result<DiotPreliminaryReportWave02Dto>> QueryDiotPreliminaryWave02Async(
        int companyId,
        int? fiscalYear = null,
        int? fiscalMonth = null,
        string? vendorRfc = null,
        string? vendorName = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<DiotPreliminaryReportWave02Dto>.Failure("CompanyId debe ser mayor a 0.", "VALIDATION_ERROR");

        if (fiscalYear is null or <= 0)
            return Result<DiotPreliminaryReportWave02Dto>.Failure("Debe seleccionar un año para la consulta", "VALIDATION_ERROR");

        if (fiscalMonth is null or < 1 or > 12)
            return Result<DiotPreliminaryReportWave02Dto>.Failure("Debe seleccionar un mes para la consulta", "VALIDATION_ERROR");

        var year = fiscalYear.Value;
        var month = fiscalMonth.Value;
        var periodStart = new DateTime(year, month, 1, 0, 0, 0, DateTimeKind.Utc);
        var periodEnd = periodStart.AddMonths(1).AddDays(-1);

        var query = _dbContext.DiotVendorOperationRecords
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(r => !r.IsDeleted && r.CompanyId == companyId && r.FiscalYear == year && r.FiscalMonth == month);

        if (!string.IsNullOrWhiteSpace(vendorRfc))
        {
            var term = vendorRfc.Trim().ToUpperInvariant();
            query = query.Where(r => r.VendorRfc.ToUpper().Contains(term));
        }

        if (!string.IsNullOrWhiteSpace(vendorName))
        {
            var term = vendorName.Trim();
            query = query.Where(r => r.VendorName.Contains(term));
        }

        var rows = await query.OrderBy(r => r.VendorName).ThenBy(r => r.VendorRfc).ToListAsync(ct);

        var items = rows.Select(r =>
        {
            var rfcClean = r.VendorRfc?.Trim() ?? string.Empty;
            var hasInconsistency = string.IsNullOrWhiteSpace(rfcClean) || rfcClean.Length < 12 || r.BasePaidAt16Vat < 0m;
            return new DiotPreliminaryItemWave02Dto(
                r.Id,
                r.VendorId,
                r.VendorName,
                rfcClean,
                r.ThirdPartyType.ToString(),
                r.OperationType.ToString(),
                r.BasePaidAt16Vat,
                r.BasePaidAt8VatBorder,
                r.BasePaidAt0Vat,
                r.ExemptAmount,
                r.RetainedVatAmount,
                r.TotalPaidAmount,
                hasInconsistency);
        }).ToList();

        return Result<DiotPreliminaryReportWave02Dto>.Success(
            new DiotPreliminaryReportWave02Dto(
                companyId,
                year,
                month,
                periodStart,
                periodEnd,
                items.Count,
                items.Count(i => i.HasInconsistency),
                items.Sum(i => i.BasePaidAt16Vat),
                items.Sum(i => i.TotalPaidAmount),
                items));
    }

    public async Task<Result<ExportDiotBatchLayoutWave02Response>> ExportDiotBatchLayoutWave02Async(
        int companyId,
        ExportDiotBatchLayoutWave02Request request,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<ExportDiotBatchLayoutWave02Response>.Failure("CompanyId debe ser mayor a 0.", "VALIDATION_ERROR");

        if (request.FiscalYear <= 0)
            return Result<ExportDiotBatchLayoutWave02Response>.Failure("Debe seleccionar un año para la consulta", "VALIDATION_ERROR");

        if (request.FiscalMonth is < 1 or > 12)
            return Result<ExportDiotBatchLayoutWave02Response>.Failure("Debe seleccionar un mes para la consulta", "VALIDATION_ERROR");

        var rows = await _dbContext.DiotVendorOperationRecords
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(r => !r.IsDeleted
                && r.CompanyId == companyId
                && r.FiscalYear == request.FiscalYear
                && r.FiscalMonth == request.FiscalMonth)
            .OrderBy(r => r.VendorName)
            .ToListAsync(ct);

        if (rows.Any(r => string.IsNullOrWhiteSpace(r.VendorRfc) || r.VendorRfc.Trim().Length < 12 || r.BasePaidAt16Vat < 0m))
        {
            return Result<ExportDiotBatchLayoutWave02Response>.Failure(
                "Existe una inconsistencia en la información. Favor de Revisar los datos y completar los campos faltantes",
                "VALIDATION_ERROR");
        }

        var lines = rows.Select(r => string.Join("|",
            "04",
            "85",
            r.VendorRfc.Trim(),
            string.Empty,
            r.VendorName,
            r.BasePaidAt16Vat.ToString("0", CultureInfo.InvariantCulture),
            r.BasePaidAt8VatBorder.ToString("0", CultureInfo.InvariantCulture),
            r.BasePaidAt0Vat.ToString("0", CultureInfo.InvariantCulture),
            r.ExemptAmount.ToString("0", CultureInfo.InvariantCulture),
            r.RetainedVatAmount.ToString("0", CultureInfo.InvariantCulture)) + "|");

        var content = string.Join(Environment.NewLine, lines);
        var bytes = Encoding.UTF8.GetBytes(content);
        var sha256 = Vortex.Common.Security.AuditDigestHelper.ComputeHexUpper(bytes);
        var now = DateTime.UtcNow;
        var user = string.IsNullOrWhiteSpace(request.PerformedBy) ? "system" : request.PerformedBy.Trim();

        var log = new GenericReportExecutionLog
        {
            CompanyId = companyId,
            ReportKey = "DIOT_LAYOUT",
            ReportName = "BATCH_DIOT.txt",
            ExecutedBy = user,
            ExecutedAtUtc = now,
            ExecutionParametersJson = $"{{\"year\":{request.FiscalYear},\"month\":{request.FiscalMonth}}}",
            OutputFormat = "TXT",
            DocumentSha256Hash = sha256,
            FileSizeBytes = bytes.LongLength,
            ExecutionDurationMs = 1,
            Status = "COMPLETADO",
            CreatedBy = user,
            CreatedAtUtc = now
        };
        _dbContext.GenericReportExecutionLogs.Add(log);
        await _dbContext.SaveChangesAsync(ct);

        return Result<ExportDiotBatchLayoutWave02Response>.Success(
            new ExportDiotBatchLayoutWave02Response("BATCH_DIOT.txt", rows.Count, content, sha256, log.Id));
    }
}
