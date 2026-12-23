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

public partial class PayrollService
{
    public async Task<Result<IReadOnlyList<PayrollPeriodTypeOptionDto>>> ListPayrollPeriodTypesLegacyAsync(
        int companyId,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<IReadOnlyList<PayrollPeriodTypeOptionDto>>.Failure("Empresa requerida.", "VALIDATION_ERROR");

        var items = await _dbContext.PayrollPeriodTypeCatalogLegacyRecords
            .AsNoTracking()
            .Where(x => x.CompanyId == companyId && x.IsActive && !x.IsDeleted)
            .OrderBy(x => x.Nombre)
            .Select(x => new PayrollPeriodTypeOptionDto(x.Id, x.Nombre))
            .ToListAsync(ct);

        return Result<IReadOnlyList<PayrollPeriodTypeOptionDto>>.Success(items);
    }

    public async Task<Result<PayrollAccumulatedReportResponseDto>> GetPayrollAccumulatedReportLegacyAsync(
        int companyId,
        DateTime? startDate = null,
        DateTime? endDate = null,
        int? fiscal = null,
        int? periodFromId = null,
        int? periodToId = null,
        int? periodTypeId = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<PayrollAccumulatedReportResponseDto>.Failure("Empresa requerida.", "VALIDATION_ERROR");

        var query = _dbContext.PayrollAccumulatedReportRecords
            .AsNoTracking()
            .Where(x => x.CompanyId == companyId && !x.IsDeleted);

        if (startDate.HasValue)
            query = query.Where(x => x.PeriodStartUtc >= startDate.Value);

        if (endDate.HasValue)
            query = query.Where(x => x.PeriodEndUtc <= endDate.Value);

        if (fiscal.HasValue && fiscal.Value > 0)
            query = query.Where(x => x.IsFiscal == fiscal.Value);

        if (periodFromId.HasValue && periodFromId.Value > 0)
            query = query.Where(x => x.PeriodId >= periodFromId.Value);

        if (periodToId.HasValue && periodToId.Value > 0)
            query = query.Where(x => x.PeriodId <= periodToId.Value);

        if (periodTypeId.HasValue && periodTypeId.Value > 0)
            query = query.Where(x => x.PeriodTypeId == periodTypeId.Value);

        var rows = await query
            .OrderBy(x => x.PeriodStartUtc)
            .ThenBy(x => x.EmployeeNumber)
            .Select(x => new PayrollAccumulatedReportRowDto(
                x.Id,
                x.CompanyId,
                x.EmployeeId,
                x.EmployeeNumber,
                x.EmployeeName,
                x.PeriodId,
                x.PeriodTypeId,
                x.PeriodTypeName,
                x.IsFiscal,
                x.PeriodStartUtc,
                x.PeriodEndUtc,
                x.TotalPayrollAmount,
                x.ExemptPayrollAmount,
                x.IsrWithheldAmount,
                x.Status))
            .ToListAsync(ct);

        decimal totalPayrollSum = rows.Sum(r => r.TotalPayrollAmount);
        decimal exemptPayrollSum = rows.Sum(r => r.ExemptPayrollAmount);
        decimal isrWithheldSum = rows.Sum(r => r.IsrWithheldAmount);

        var esMx = CultureInfo.GetCultureInfo("es-MX");
        return Result<PayrollAccumulatedReportResponseDto>.Success(new PayrollAccumulatedReportResponseDto(
            Rows: rows,
            TotalPayrollSum: totalPayrollSum,
            ExemptPayrollSum: exemptPayrollSum,
            IsrWithheldSum: isrWithheldSum,
            FormattedTotalPayroll: totalPayrollSum.ToString("C", esMx),
            FormattedExemptPayroll: exemptPayrollSum.ToString("C", esMx),
            FormattedIsrWithheld: isrWithheldSum.ToString("C", esMx)));
    }
}
