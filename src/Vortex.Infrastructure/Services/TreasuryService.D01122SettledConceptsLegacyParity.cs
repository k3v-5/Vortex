using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Infrastructure.Services;

public partial class TreasuryService
{
    public async Task<Result<IReadOnlyList<SettledConceptOptionDto>>> ListSettledConceptsCatalogLegacyAsync(
        int companyId,
        string? movementType,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<IReadOnlyList<SettledConceptOptionDto>>.Failure("Empresa requerida.");

        var query = _context.SettledConceptSupportRecords
            .AsNoTracking()
            .Where(x => x.CompanyId == companyId && !x.IsDeleted && x.IsActive);

        if (!string.IsNullOrWhiteSpace(movementType))
        {
            string mt = movementType.Trim().ToUpperInvariant();
            query = query.Where(x => x.MovementType.ToUpper() == mt);
        }

        var items = await query
            .GroupBy(x => new { x.ConceptCode, x.ConceptName, x.MovementType })
            .Select(g => new SettledConceptOptionDto(g.Key.ConceptCode, g.Key.ConceptName, g.Key.MovementType))
            .OrderBy(x => x.ConceptName)
            .ToListAsync(ct);

        return Result<IReadOnlyList<SettledConceptOptionDto>>.Success(items);
    }

    public async Task<Result<SettledConceptsReportResponseDto>> QuerySettledConceptsSummaryLegacyAsync(
        int companyId,
        string? movementType,
        string? conceptCode,
        string? operatorName,
        DateTime? startDate,
        DateTime? endDate,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<SettledConceptsReportResponseDto>.Failure("Empresa requerida.");

        var query = _context.SettledConceptSupportRecords
            .AsNoTracking()
            .Where(x => x.CompanyId == companyId && !x.IsDeleted && x.IsActive);

        if (!string.IsNullOrWhiteSpace(movementType))
        {
            string mt = movementType.Trim().ToUpperInvariant();
            query = query.Where(x => x.MovementType.ToUpper() == mt);
        }

        if (!string.IsNullOrWhiteSpace(conceptCode))
        {
            string cleanConcept = conceptCode.Trim();
            query = query.Where(x => x.ConceptCode == cleanConcept || x.ConceptName.Contains(cleanConcept));
        }

        if (!string.IsNullOrWhiteSpace(operatorName))
        {
            string op = operatorName.Trim();
            query = query.Where(x => x.OperatorName.Contains(op));
        }

        if (startDate.HasValue)
        {
            var start = startDate.Value.Date;
            query = query.Where(x => x.SettlementDateUtc >= start);
        }

        if (endDate.HasValue)
        {
            var end = endDate.Value.Date.AddDays(1).AddTicks(-1);
            query = query.Where(x => x.SettlementDateUtc <= end);
        }

        var rows = await query
            .OrderByDescending(x => x.SettlementDateUtc)
            .ThenBy(x => x.OperatorName)
            .Select(x => new SettledConceptSupportRowDto(
                x.Id,
                x.CompanyId,
                x.ConceptCode,
                x.ConceptName,
                x.MovementType,
                x.SettlementDateUtc,
                x.OperatorName,
                x.UnionSupportName,
                x.SupportBeneficiary,
                x.AgreementName,
                x.DeductionAmount,
                x.SupportAmount,
                x.PerceptionAmount,
                x.TotalAmount))
            .ToListAsync(ct);

        decimal totalDeduction = rows.Sum(r => r.DeductionAmount);
        decimal totalSupport = rows.Sum(r => r.SupportAmount);
        decimal totalPerception = rows.Sum(r => r.PerceptionAmount);
        decimal totalAmount = rows.Sum(r => r.TotalAmount);
        var mxCulture = CultureInfo.GetCultureInfo("es-MX");

        return Result<SettledConceptsReportResponseDto>.Success(new SettledConceptsReportResponseDto(
            rows.Count,
            totalDeduction,
            totalSupport,
            totalPerception,
            totalAmount,
            totalDeduction.ToString("C2", mxCulture),
            totalSupport.ToString("C2", mxCulture),
            totalAmount.ToString("C2", mxCulture),
            rows));
    }

    public async Task<Result<SettledConceptsExportDto>> ExportSettledConceptsSummaryLegacyAsync(
        int companyId,
        string? movementType,
        string? conceptCode,
        string? operatorName,
        DateTime? startDate,
        DateTime? endDate,
        CancellationToken ct = default)
    {
        var summaryRes = await QuerySettledConceptsSummaryLegacyAsync(
            companyId, movementType, conceptCode, operatorName, startDate, endDate, ct);

        if (!summaryRes.IsSuccess || summaryRes.Value is null)
            return Result<SettledConceptsExportDto>.Failure(summaryRes.Error ?? "Error al generar exportación.");

        var report = summaryRes.Value;
        return Result<SettledConceptsExportDto>.Success(new SettledConceptsExportDto(
            $"ReporteConceptosLiquidados{DateTime.UtcNow:ddMMyyHHmmss}.xls",
            report.TotalRecords,
            report.TotalAmountFormatted,
            report.Rows));
    }
}
