using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Application.Validators;
using Vortex.Common.Results;

namespace Vortex.Infrastructure.Services;

public partial class ImssFiscalConfrontaService
{
    public async Task<Result<OperatorAnnualTaxCalculationReportResultLegacyDto>> QueryOperatorAnnualTaxCalculationReportLegacyAsync(
        int companyId,
        int? fiscalYear = null,
        string? operatorSearch = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<OperatorAnnualTaxCalculationReportResultLegacyDto>.Failure("CompanyId debe ser mayor a 0.", "VALIDATION_ERROR");

        var query = _context.AnnualTaxAdjustmentRecords
            .AsNoTracking()
            .Where(x => !x.IsDeleted && x.CompanyId == companyId);

        if (fiscalYear is > 0)
            query = query.Where(x => x.FiscalYear == fiscalYear.Value);

        if (!string.IsNullOrWhiteSpace(operatorSearch))
        {
            var term = operatorSearch.Trim();
            query = query.Where(x =>
                x.EmployeeFullName.Contains(term) ||
                x.EmployeeNumber.Contains(term) ||
                x.Rfc.Contains(term));
        }

        var items = await query
            .OrderBy(x => x.EmployeeNumber)
            .ThenBy(x => x.Id)
            .Select(x => new OperatorAnnualTaxCalculationItemLegacyDto(
                x.Id,
                x.AdjustmentFolio,
                x.FiscalYear,
                x.EmployeeId,
                x.EmployeeNumber,
                x.EmployeeFullName,
                x.Rfc,
                x.TotalTaxableEarningsMxn,
                x.TotalIsrWithheldDuringYearMxn,
                x.CalculatedAnnualIsrMxn,
                x.BalanceInFavorMxn,
                x.BalancePayableMxn,
                x.Status))
            .ToListAsync(ct);

        var queryToken = $"TAX-{companyId}-{Guid.NewGuid().ToString("N")[..10].ToUpperInvariant()}";

        return Result<OperatorAnnualTaxCalculationReportResultLegacyDto>.Success(
            new OperatorAnnualTaxCalculationReportResultLegacyDto(
                companyId,
                fiscalYear,
                queryToken,
                items.Sum(i => i.TotalTaxableEarningsMxn),
                items.Sum(i => i.CalculatedAnnualIsrMxn),
                items.Sum(i => i.BalanceInFavorMxn),
                items.Sum(i => i.BalancePayableMxn),
                items.Count,
                items));
    }

    public async Task<Result<SaveOperatorAnnualTaxCalculationsResultLegacyDto>> SaveOperatorAnnualTaxCalculationsLegacyAsync(
        SaveOperatorAnnualTaxCalculationsLegacyRequest request,
        CancellationToken ct = default)
    {
        var validation = await new SaveOperatorAnnualTaxCalculationsLegacyRequestValidator().ValidateAsync(request, ct);
        if (!validation.IsValid)
        {
            var code = validation.Errors.Any(e => e.PropertyName == nameof(request.AdjustmentIds))
                ? "EMPTY_SELECTION"
                : "VALIDATION_ERROR";
            return Result<SaveOperatorAnnualTaxCalculationsResultLegacyDto>.Failure(validation.Errors[0].ErrorMessage, code);
        }

        var distinctIds = request.AdjustmentIds.Where(id => id > 0).Distinct().ToList();
        if (distinctIds.Count == 0)
            return Result<SaveOperatorAnnualTaxCalculationsResultLegacyDto>.Failure(
                "¡Debe seleccionar por lo menos un trabajador, para guardar Cálculo!",
                "EMPTY_SELECTION");

        var records = await _context.AnnualTaxAdjustmentRecords
            .Where(x => !x.IsDeleted && x.CompanyId == request.CompanyId && distinctIds.Contains(x.Id))
            .ToListAsync(ct);

        if (records.Count == 0)
            return Result<SaveOperatorAnnualTaxCalculationsResultLegacyDto>.Failure(
                "¡Error al registrar cálculo, intente nuevamente por favor!",
                "NOT_FOUND");

        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        var nowUtc = DateTime.UtcNow;

        foreach (var rec in records)
        {
            rec.Status = "GUARDADO";
            rec.AppliedInPayrollPeriod = request.QueryToken.Trim();
            rec.UpdatedAtUtc = nowUtc;
            rec.UpdatedBy = actor;
        }

        await _context.SaveChangesAsync(ct);

        return Result<SaveOperatorAnnualTaxCalculationsResultLegacyDto>.Success(
            new SaveOperatorAnnualTaxCalculationsResultLegacyDto(
                records.Count,
                request.QueryToken.Trim(),
                $"¡Cálculo registrado correctamente! Total Registros: {records.Count}"));
    }
}
