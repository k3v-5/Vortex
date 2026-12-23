using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Application.Validators;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class PayrollService
{
    public async Task<Result<PayrollSeveranceRayaSummaryLegacyDto>> QueryPayrollSeveranceRayaListLegacyAsync(
        int companyId,
        DateTime? startDateUtc = null,
        DateTime? endDateUtc = null,
        string? payrollNumber = null,
        string? employeeName = null,
        string? rfc = null,
        int? payrollCatalogId = null,
        int? fiscalScheme = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<PayrollSeveranceRayaSummaryLegacyDto>.Failure("CompanyId es obligatorio.", "VALIDATION_ERROR");

        if (startDateUtc.HasValue && endDateUtc.HasValue && startDateUtc.Value.Date > endDateUtc.Value.Date)
            return Result<PayrollSeveranceRayaSummaryLegacyDto>.Failure("La fecha inicial no puede superar a la final.", "INVALID_DATE_RANGE");

        var query = _dbContext.PayrollSeveranceRayaLineRecords
            .AsNoTracking()
            .Where(x => !x.IsDeleted && x.CompanyId == companyId);

        if (startDateUtc.HasValue)
        {
            var s = startDateUtc.Value.Date;
            query = query.Where(x => x.PeriodEndUtc >= s);
        }
        if (endDateUtc.HasValue)
        {
            var e = endDateUtc.Value.Date;
            query = query.Where(x => x.PeriodStartUtc <= e);
        }
        if (!string.IsNullOrWhiteSpace(payrollNumber))
        {
            var p = payrollNumber.Trim().ToUpperInvariant();
            query = query.Where(x => x.PayrollNumber.ToUpper().Contains(p));
        }
        if (!string.IsNullOrWhiteSpace(employeeName))
        {
            var emp = employeeName.Trim().ToUpperInvariant();
            query = query.Where(x => x.EmployeeName.ToUpper().Contains(emp));
        }
        if (!string.IsNullOrWhiteSpace(rfc))
        {
            var r = rfc.Trim().ToUpperInvariant();
            query = query.Where(x => x.Rfc.ToUpper().Contains(r));
        }
        if (payrollCatalogId.HasValue && payrollCatalogId.Value > 0)
            query = query.Where(x => x.PayrollCatalogId == payrollCatalogId.Value);

        // Legacy brwNominaFiniquitoListaRaya.aspx rblFiscal: 1=Fiscal, 2=No Fiscal, 3=Todo.
        if (fiscalScheme is 1 or 2)
            query = query.Where(x => x.FiscalScheme == fiscalScheme.Value);

        var rows = await query
            .OrderByDescending(x => x.PeriodEndUtc)
            .ThenBy(x => x.PayrollNumber)
            .ThenBy(x => x.EmployeeName)
            .ToListAsync(ct);

        var items = rows.Select(MapSeveranceRayaDto).ToList();

        // Legacy Util.setTotalColumn2Dec aggregates numeric columns dynamically from index >= 5.
        return Result<PayrollSeveranceRayaSummaryLegacyDto>.Success(new PayrollSeveranceRayaSummaryLegacyDto(
            items.Count,
            Math.Round(items.Sum(i => i.OrdinaryPerceptions), 2, MidpointRounding.AwayFromZero),
            Math.Round(items.Sum(i => i.IndemnityPerceptions), 2, MidpointRounding.AwayFromZero),
            Math.Round(items.Sum(i => i.TotalPerceptions), 2, MidpointRounding.AwayFromZero),
            Math.Round(items.Sum(i => i.OrdinaryIsrRetained), 2, MidpointRounding.AwayFromZero),
            Math.Round(items.Sum(i => i.IndemnityIsrRetained), 2, MidpointRounding.AwayFromZero),
            Math.Round(items.Sum(i => i.OtherDeductions), 2, MidpointRounding.AwayFromZero),
            Math.Round(items.Sum(i => i.TotalDeductions), 2, MidpointRounding.AwayFromZero),
            Math.Round(items.Sum(i => i.NetSettlementAmount), 2, MidpointRounding.AwayFromZero),
            items));
    }

    public async Task<Result<PayrollSeveranceRayaLineLegacyDto>> SavePayrollSeveranceRayaLineLegacyAsync(
        SavePayrollSeveranceRayaLineLegacyRequest request,
        CancellationToken ct = default)
    {
        var val = await new SavePayrollSeveranceRayaLineLegacyRequestValidator().ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<PayrollSeveranceRayaLineLegacyDto>.Failure(string.Join("; ", val.Errors.Select(e => e.ErrorMessage)), "VALIDATION_ERROR");

        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        var num = request.PayrollNumber.Trim().ToUpperInvariant();
        var rfc = request.Rfc.Trim().ToUpperInvariant();
        var totalPerceptions = Math.Round(request.OrdinaryPerceptions + request.IndemnityPerceptions, 2, MidpointRounding.AwayFromZero);
        var totalDeductions = Math.Round(request.OrdinaryIsrRetained + request.IndemnityIsrRetained + request.OtherDeductions, 2, MidpointRounding.AwayFromZero);
        var net = Math.Round(totalPerceptions - totalDeductions, 2, MidpointRounding.AwayFromZero);

        var entity = await _dbContext.PayrollSeveranceRayaLineRecords
            .FirstOrDefaultAsync(x => !x.IsDeleted && x.CompanyId == request.CompanyId && x.PayrollNumber == num && x.Rfc == rfc, ct);

        if (entity == null)
        {
            entity = new PayrollSeveranceRayaLineRecord
            {
                CompanyId = request.CompanyId,
                PayrollNumber = num,
                PayrollCatalogId = request.PayrollCatalogId,
                CategoryName = request.CategoryName.Trim(),
                CompanyName = request.CompanyName.Trim(),
                EmployeeName = request.EmployeeName.Trim(),
                Rfc = rfc,
                PeriodStartUtc = request.PeriodStartUtc.Date,
                PeriodEndUtc = request.PeriodEndUtc.Date,
                FiscalScheme = request.FiscalScheme,
                OrdinaryPerceptions = request.OrdinaryPerceptions,
                IndemnityPerceptions = request.IndemnityPerceptions,
                TotalPerceptions = totalPerceptions,
                OrdinaryIsrRetained = request.OrdinaryIsrRetained,
                IndemnityIsrRetained = request.IndemnityIsrRetained,
                OtherDeductions = request.OtherDeductions,
                TotalDeductions = totalDeductions,
                NetSettlementAmount = net,
                ReceiptReportCode = string.IsNullOrWhiteSpace(request.ReceiptReportCode) ? "ReciboFiniquito.rpt" : request.ReceiptReportCode.Trim(),
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = actor
            };
            _dbContext.PayrollSeveranceRayaLineRecords.Add(entity);
        }
        else
        {
            entity.PayrollCatalogId = request.PayrollCatalogId;
            entity.CategoryName = request.CategoryName.Trim();
            entity.CompanyName = request.CompanyName.Trim();
            entity.EmployeeName = request.EmployeeName.Trim();
            entity.PeriodStartUtc = request.PeriodStartUtc.Date;
            entity.PeriodEndUtc = request.PeriodEndUtc.Date;
            entity.FiscalScheme = request.FiscalScheme;
            entity.OrdinaryPerceptions = request.OrdinaryPerceptions;
            entity.IndemnityPerceptions = request.IndemnityPerceptions;
            entity.TotalPerceptions = totalPerceptions;
            entity.OrdinaryIsrRetained = request.OrdinaryIsrRetained;
            entity.IndemnityIsrRetained = request.IndemnityIsrRetained;
            entity.OtherDeductions = request.OtherDeductions;
            entity.TotalDeductions = totalDeductions;
            entity.NetSettlementAmount = net;
            entity.UpdatedAtUtc = DateTime.UtcNow;
            entity.UpdatedBy = actor;
        }

        await _dbContext.SaveChangesAsync(ct);
        return Result<PayrollSeveranceRayaLineLegacyDto>.Success(MapSeveranceRayaDto(entity));
    }

    public async Task<Result<PayrollSeveranceEmployerObligationSummaryLegacyDto>> QueryPayrollSeveranceEmployerObligationsLegacyAsync(
        int companyId,
        DateTime? startDateUtc = null,
        DateTime? endDateUtc = null,
        string? payrollNumber = null,
        string? employeeName = null,
        string? rfc = null,
        int? payrollCatalogId = null,
        int? fiscalScheme = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<PayrollSeveranceEmployerObligationSummaryLegacyDto>.Failure("CompanyId es obligatorio.", "VALIDATION_ERROR");

        if (startDateUtc.HasValue && endDateUtc.HasValue && startDateUtc.Value.Date > endDateUtc.Value.Date)
            return Result<PayrollSeveranceEmployerObligationSummaryLegacyDto>.Failure("La fecha inicial no puede superar a la final.", "INVALID_DATE_RANGE");

        var query = _dbContext.PayrollSeveranceEmployerObligationRecords
            .AsNoTracking()
            .Where(x => !x.IsDeleted && x.CompanyId == companyId);

        if (startDateUtc.HasValue)
        {
            var s = startDateUtc.Value.Date;
            query = query.Where(x => x.PeriodEndUtc >= s);
        }
        if (endDateUtc.HasValue)
        {
            var e = endDateUtc.Value.Date;
            query = query.Where(x => x.PeriodStartUtc <= e);
        }
        if (!string.IsNullOrWhiteSpace(payrollNumber))
        {
            var p = payrollNumber.Trim().ToUpperInvariant();
            query = query.Where(x => x.PayrollNumber.ToUpper().Contains(p));
        }
        if (!string.IsNullOrWhiteSpace(employeeName))
        {
            var emp = employeeName.Trim().ToUpperInvariant();
            query = query.Where(x => x.EmployeeName.ToUpper().Contains(emp));
        }
        if (!string.IsNullOrWhiteSpace(rfc))
        {
            var r = rfc.Trim().ToUpperInvariant();
            query = query.Where(x => x.Rfc.ToUpper().Contains(r));
        }
        if (payrollCatalogId.HasValue && payrollCatalogId.Value > 0)
            query = query.Where(x => x.PayrollCatalogId == payrollCatalogId.Value);

        if (fiscalScheme is 1 or 2)
            query = query.Where(x => x.FiscalScheme == fiscalScheme.Value);

        var rows = await query
            .OrderByDescending(x => x.PeriodEndUtc)
            .ThenBy(x => x.PayrollNumber)
            .ThenBy(x => x.EmployeeName)
            .ToListAsync(ct);

        var items = rows.Select(MapSeveranceObligDto).ToList();

        return Result<PayrollSeveranceEmployerObligationSummaryLegacyDto>.Success(new PayrollSeveranceEmployerObligationSummaryLegacyDto(
            items.Count,
            Math.Round(items.Sum(i => i.ImssEmployerAmount), 2, MidpointRounding.AwayFromZero),
            Math.Round(items.Sum(i => i.InfonavitEmployerAmount), 2, MidpointRounding.AwayFromZero),
            Math.Round(items.Sum(i => i.StatePayrollTaxAmount), 2, MidpointRounding.AwayFromZero),
            Math.Round(items.Sum(i => i.SarRetirementAmount), 2, MidpointRounding.AwayFromZero),
            Math.Round(items.Sum(i => i.OtherEmployerObligations), 2, MidpointRounding.AwayFromZero),
            Math.Round(items.Sum(i => i.TotalEmployerObligation), 2, MidpointRounding.AwayFromZero),
            items));
    }

    public async Task<Result<PayrollSeveranceEmployerObligationLegacyDto>> SavePayrollSeveranceEmployerObligationLegacyAsync(
        SavePayrollSeveranceEmployerObligationLegacyRequest request,
        CancellationToken ct = default)
    {
        var val = await new SavePayrollSeveranceEmployerObligationLegacyRequestValidator().ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<PayrollSeveranceEmployerObligationLegacyDto>.Failure(string.Join("; ", val.Errors.Select(e => e.ErrorMessage)), "VALIDATION_ERROR");

        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        var num = request.PayrollNumber.Trim().ToUpperInvariant();
        var rfc = request.Rfc.Trim().ToUpperInvariant();
        var totalOblig = Math.Round(
            request.ImssEmployerAmount + request.InfonavitEmployerAmount + request.StatePayrollTaxAmount + request.SarRetirementAmount + request.OtherEmployerObligations,
            2, MidpointRounding.AwayFromZero);

        var entity = await _dbContext.PayrollSeveranceEmployerObligationRecords
            .FirstOrDefaultAsync(x => !x.IsDeleted && x.CompanyId == request.CompanyId && x.PayrollNumber == num && x.Rfc == rfc, ct);

        if (entity == null)
        {
            entity = new PayrollSeveranceEmployerObligationRecord
            {
                CompanyId = request.CompanyId,
                PayrollNumber = num,
                PayrollCatalogId = request.PayrollCatalogId,
                CategoryName = request.CategoryName.Trim(),
                CompanyName = request.CompanyName.Trim(),
                EmployeeName = request.EmployeeName.Trim(),
                Rfc = rfc,
                PeriodStartUtc = request.PeriodStartUtc.Date,
                PeriodEndUtc = request.PeriodEndUtc.Date,
                FiscalScheme = request.FiscalScheme,
                ImssEmployerAmount = request.ImssEmployerAmount,
                InfonavitEmployerAmount = request.InfonavitEmployerAmount,
                StatePayrollTaxAmount = request.StatePayrollTaxAmount,
                SarRetirementAmount = request.SarRetirementAmount,
                OtherEmployerObligations = request.OtherEmployerObligations,
                TotalEmployerObligation = totalOblig,
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = actor
            };
            _dbContext.PayrollSeveranceEmployerObligationRecords.Add(entity);
        }
        else
        {
            entity.PayrollCatalogId = request.PayrollCatalogId;
            entity.CategoryName = request.CategoryName.Trim();
            entity.CompanyName = request.CompanyName.Trim();
            entity.EmployeeName = request.EmployeeName.Trim();
            entity.PeriodStartUtc = request.PeriodStartUtc.Date;
            entity.PeriodEndUtc = request.PeriodEndUtc.Date;
            entity.FiscalScheme = request.FiscalScheme;
            entity.ImssEmployerAmount = request.ImssEmployerAmount;
            entity.InfonavitEmployerAmount = request.InfonavitEmployerAmount;
            entity.StatePayrollTaxAmount = request.StatePayrollTaxAmount;
            entity.SarRetirementAmount = request.SarRetirementAmount;
            entity.OtherEmployerObligations = request.OtherEmployerObligations;
            entity.TotalEmployerObligation = totalOblig;
            entity.UpdatedAtUtc = DateTime.UtcNow;
            entity.UpdatedBy = actor;
        }

        await _dbContext.SaveChangesAsync(ct);
        return Result<PayrollSeveranceEmployerObligationLegacyDto>.Success(MapSeveranceObligDto(entity));
    }

    private static PayrollSeveranceRayaLineLegacyDto MapSeveranceRayaDto(PayrollSeveranceRayaLineRecord e) =>
        new(e.Id, e.CompanyId, e.PayrollNumber, e.PayrollCatalogId, e.CategoryName, e.CompanyName, e.EmployeeName,
            e.Rfc, e.PeriodStartUtc, e.PeriodEndUtc, e.FiscalScheme, e.OrdinaryPerceptions, e.IndemnityPerceptions,
            e.TotalPerceptions, e.OrdinaryIsrRetained, e.IndemnityIsrRetained, e.OtherDeductions, e.TotalDeductions,
            e.NetSettlementAmount, e.ReceiptReportCode);

    private static PayrollSeveranceEmployerObligationLegacyDto MapSeveranceObligDto(PayrollSeveranceEmployerObligationRecord e) =>
        new(e.Id, e.CompanyId, e.PayrollNumber, e.PayrollCatalogId, e.CategoryName, e.CompanyName, e.EmployeeName,
            e.Rfc, e.PeriodStartUtc, e.PeriodEndUtc, e.FiscalScheme, e.ImssEmployerAmount, e.InfonavitEmployerAmount,
            e.StatePayrollTaxAmount, e.SarRetirementAmount, e.OtherEmployerObligations, e.TotalEmployerObligation);
}
