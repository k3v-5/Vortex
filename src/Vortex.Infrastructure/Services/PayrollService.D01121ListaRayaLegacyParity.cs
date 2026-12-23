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
    public async Task<Result<ListaRayaCatalogsResponseDto>> GetListaRayaCatalogsLegacyAsync(
        int companyId,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<ListaRayaCatalogsResponseDto>.Failure("Empresa requerida.");

        var companies = await _dbContext.Companies
            .AsNoTracking()
            .Where(c => !c.IsDeleted && c.IsActive)
            .OrderBy(c => c.Id)
            .Select(c => new ListaRayaSelectOptionDto(
                c.Id,
                c.CompanyCode,
                string.IsNullOrWhiteSpace(c.TradeName) ? c.BusinessName : c.TradeName))
            .ToListAsync(ct);

        var catalogs = await _dbContext.PayrollCatalogLegacyRecords
            .AsNoTracking()
            .Where(p => p.CompanyId == companyId && !p.IsDeleted && p.IsActive)
            .OrderBy(p => p.Name)
            .Select(p => new ListaRayaSelectOptionDto(p.Id, p.CatalogCode, p.Name))
            .ToListAsync(ct);

        var accounts = await _dbContext.PayrollPaymentAccountLegacyRecords
            .AsNoTracking()
            .Where(a => a.CompanyId == companyId && !a.IsDeleted && a.IsActive)
            .OrderBy(a => a.AccountName)
            .Select(a => new ListaRayaSelectOptionDto(a.Id, a.AccountCode, a.AccountName))
            .ToListAsync(ct);

        var periodTypesRes = await ListPayrollPeriodTypesLegacyAsync(companyId, ct);
        var periodTypes = periodTypesRes.IsSuccess && periodTypesRes.Value is not null
            ? periodTypesRes.Value.Select(pt => new ListaRayaSelectOptionDto(pt.Id, pt.Id.ToString(CultureInfo.InvariantCulture), pt.Name)).ToList()
            : new List<ListaRayaSelectOptionDto>();

        return Result<ListaRayaCatalogsResponseDto>.Success(new ListaRayaCatalogsResponseDto(
            companies,
            catalogs,
            accounts,
            periodTypes));
    }

    public async Task<Result<ListaRayaAccumulatedReportResponseDto>> GetListaRayaAccumulatedReportLegacyAsync(
        ListaRayaAccumulatedFilterRequest filter,
        bool stampedOnly = false,
        CancellationToken ct = default)
    {
        if (filter.CompanyId <= 0)
            return Result<ListaRayaAccumulatedReportResponseDto>.Failure("Empresa requerida.");

        var query = _dbContext.PayrollListaRayaAccumulatedRecords
            .AsNoTracking()
            .Where(r => r.CompanyId == filter.CompanyId && !r.IsDeleted);

        if (stampedOnly)
            query = query.Where(r => r.IsStamped && !string.IsNullOrWhiteSpace(r.StampUuid));

        if (filter.StartDate.HasValue)
        {
            var start = filter.StartDate.Value.Date;
            query = query.Where(r => r.PeriodDate >= start);
        }

        if (filter.EndDate.HasValue)
        {
            var end = filter.EndDate.Value.Date.AddDays(1).AddTicks(-1);
            query = query.Where(r => r.PeriodDate <= end);
        }

        if (!string.IsNullOrWhiteSpace(filter.PayrollNumber))
        {
            var num = filter.PayrollNumber.Trim();
            query = query.Where(r => r.PayrollNumber.Contains(num));
        }

        if (!string.IsNullOrWhiteSpace(filter.OperatorName))
        {
            var op = filter.OperatorName.Trim();
            query = query.Where(r => r.OperatorName.Contains(op));
        }

        if (!string.IsNullOrWhiteSpace(filter.Status))
        {
            var st = filter.Status.Trim();
            query = query.Where(r => r.Status == st);
        }

        if (!string.IsNullOrWhiteSpace(filter.Rfc))
        {
            var rfc = filter.Rfc.Trim();
            query = query.Where(r => r.Rfc.Contains(rfc));
        }

        if (filter.PayrollCatalogId.HasValue && filter.PayrollCatalogId.Value > 0)
            query = query.Where(r => r.PayrollCatalogId == filter.PayrollCatalogId.Value);

        if (filter.FiscalScheme.HasValue && filter.FiscalScheme.Value >= 0)
        {
            bool isFiscal = filter.FiscalScheme.Value == 1;
            query = query.Where(r => r.IsFiscal == isFiscal);
        }

        if (!string.IsNullOrWhiteSpace(filter.FiscalAccountCode))
        {
            var fAcct = filter.FiscalAccountCode.Trim();
            query = query.Where(r => r.FiscalAccountCode == fAcct);
        }

        if (!string.IsNullOrWhiteSpace(filter.NonFiscalAccountCode))
        {
            var nfAcct = filter.NonFiscalAccountCode.Trim();
            query = query.Where(r => r.NonFiscalAccountCode == nfAcct);
        }

        if (filter.PeriodFromId.HasValue && filter.PeriodFromId.Value > 0)
            query = query.Where(r => r.PeriodNumber >= filter.PeriodFromId.Value);

        if (filter.PeriodToId.HasValue && filter.PeriodToId.Value > 0)
            query = query.Where(r => r.PeriodNumber <= filter.PeriodToId.Value);

        if (filter.PeriodTypeId.HasValue && filter.PeriodTypeId.Value > 0)
            query = query.Where(r => r.PeriodTypeId == filter.PeriodTypeId.Value);

        var catalogNames = await _dbContext.PayrollCatalogLegacyRecords
            .AsNoTracking()
            .Where(c => c.CompanyId == filter.CompanyId && !c.IsDeleted)
            .ToDictionaryAsync(c => c.Id, c => c.Name, ct);

        var periodTypesRes = await ListPayrollPeriodTypesLegacyAsync(filter.CompanyId, ct);
        var periodTypeNames = periodTypesRes.IsSuccess && periodTypesRes.Value is not null
            ? periodTypesRes.Value.ToDictionary(pt => pt.Id, pt => pt.Name)
            : new Dictionary<int, string>();

        var entities = await query
            .OrderByDescending(r => r.PeriodDate)
            .ThenBy(r => r.PeriodNumber)
            .ThenBy(r => r.OperatorName)
            .ToListAsync(ct);

        var rows = entities.Select(r => new ListaRayaAccumulatedRowDto(
            r.Id,
            r.CompanyId,
            r.PayrollCatalogId,
            r.PayrollCatalogId.HasValue && catalogNames.TryGetValue(r.PayrollCatalogId.Value, out var catName) ? catName : string.Empty,
            r.PayrollNumber,
            r.PeriodNumber,
            r.PeriodTypeId,
            periodTypeNames.TryGetValue(r.PeriodTypeId, out var ptName) ? ptName : string.Empty,
            r.PeriodDate,
            r.OperatorName,
            r.Rfc,
            r.Status,
            r.IsFiscal,
            r.FiscalAccountCode,
            r.NonFiscalAccountCode,
            r.IsStamped,
            r.StampUuid,
            r.BaseSalaryAmount,
            r.OtherPerceptionsAmount,
            r.TotalPerceptions,
            r.TotalDeductions,
            r.NetPayAmount)).ToList();

        decimal totalBase = rows.Sum(r => r.BaseSalaryAmount);
        decimal totalOther = rows.Sum(r => r.OtherPerceptionsAmount);
        decimal totalPerceptions = rows.Sum(r => r.TotalPerceptions);
        decimal totalDeductions = rows.Sum(r => r.TotalDeductions);
        decimal totalNet = rows.Sum(r => r.NetPayAmount);

        var mxCulture = CultureInfo.GetCultureInfo("es-MX");
        return Result<ListaRayaAccumulatedReportResponseDto>.Success(new ListaRayaAccumulatedReportResponseDto(
            stampedOnly,
            rows.Count,
            totalBase,
            totalOther,
            totalPerceptions,
            totalDeductions,
            totalNet,
            totalPerceptions.ToString("C2", mxCulture),
            totalDeductions.ToString("C2", mxCulture),
            totalNet.ToString("C2", mxCulture),
            rows));
    }
}
