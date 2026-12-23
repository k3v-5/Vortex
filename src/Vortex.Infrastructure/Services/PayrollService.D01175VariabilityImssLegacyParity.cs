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

public partial class PayrollService
{
    public async Task<Result<PayrollVariabilityQueryResponseLegacyDto>> QueryPayrollVariabilityImssLegacyAsync(
        int companyId,
        int? bimesterNumber = null,
        int? associatedPayrollId = null,
        int? operatorId = null,
        string? payrollNumber = null,
        string? employeeName = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<PayrollVariabilityQueryResponseLegacyDto>.Failure("CompanyId es obligatorio.", "VALIDATION_ERROR");

        var query = _dbContext.PayrollVariabilityImssRecords
            .AsNoTracking()
            .Where(x => !x.IsDeleted && x.CompanyId == companyId);

        if (bimesterNumber.HasValue && bimesterNumber.Value > 0)
            query = query.Where(x => x.BimesterNumber == bimesterNumber.Value);
        if (associatedPayrollId.HasValue && associatedPayrollId.Value > 0)
            query = query.Where(x => x.AssociatedPayrollId == associatedPayrollId.Value);
        if (operatorId.HasValue && operatorId.Value > 0)
            query = query.Where(x => x.OperatorId == operatorId.Value);
        if (!string.IsNullOrWhiteSpace(payrollNumber))
        {
            var pn = payrollNumber.Trim().ToUpperInvariant();
            query = query.Where(x => x.PayrollNumber.ToUpper().Contains(pn));
        }
        if (!string.IsNullOrWhiteSpace(employeeName))
        {
            var emp = employeeName.Trim().ToUpperInvariant();
            query = query.Where(x => x.EmployeeName.ToUpper().Contains(emp));
        }

        var rows = await query.OrderBy(x => x.PayrollNumber).ThenBy(x => x.EmployeeName).ToListAsync(ct);
        var items = rows.Select(MapVariabilityDto).ToList();
        var canUpdate = items.Any(i => i.ShowSelectCheckbox && !i.UpdateApplied);

        return Result<PayrollVariabilityQueryResponseLegacyDto>.Success(
            new PayrollVariabilityQueryResponseLegacyDto(canUpdate, items.Count, items));
    }

    public async Task<Result<PayrollVariabilityImssRowLegacyDto>> SavePayrollVariabilityImssLegacyAsync(
        SavePayrollVariabilityImssLegacyRequest request,
        CancellationToken ct = default)
    {
        var val = await new SavePayrollVariabilityImssLegacyRequestValidator().ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<PayrollVariabilityImssRowLegacyDto>.Failure(string.Join("; ", val.Errors.Select(e => e.ErrorMessage)), "VALIDATION_ERROR");

        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        var entity = await _dbContext.PayrollVariabilityImssRecords
            .FirstOrDefaultAsync(x => !x.IsDeleted && x.CompanyId == request.CompanyId
                && x.BimesterNumber == request.BimesterNumber && x.OperatorId == request.OperatorId, ct);

        if (entity == null)
        {
            entity = new PayrollVariabilityImssRecord
            {
                CompanyId = request.CompanyId,
                FiscalYear = request.FiscalYear,
                BimesterNumber = request.BimesterNumber,
                OperatorId = request.OperatorId,
                PayrollNumber = request.PayrollNumber.Trim().ToUpperInvariant(),
                AssociatedPayrollId = request.AssociatedPayrollId,
                EmployeeName = request.EmployeeName.Trim(),
                SocialSecurityNumberNss = request.SocialSecurityNumberNss.Trim().ToUpperInvariant(),
                CurrentSbc = request.CurrentSbc,
                VariableAmount = request.VariableAmount,
                AdjustedSbc = request.AdjustedSbc,
                ShowSelectCheckbox = request.ShowSelectCheckbox,
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = actor
            };
            _dbContext.PayrollVariabilityImssRecords.Add(entity);
        }
        else
        {
            entity.CurrentSbc = request.CurrentSbc;
            entity.VariableAmount = request.VariableAmount;
            entity.AdjustedSbc = request.AdjustedSbc;
            entity.ShowSelectCheckbox = request.ShowSelectCheckbox;
            entity.UpdatedAtUtc = DateTime.UtcNow;
            entity.UpdatedBy = actor;
        }

        await _dbContext.SaveChangesAsync(ct);
        return Result<PayrollVariabilityImssRowLegacyDto>.Success(MapVariabilityDto(entity));
    }

    public async Task<Result<PayrollVariabilityBatchResultLegacyDto>> ApplyPayrollVariabilityBatchLegacyAsync(
        ApplyPayrollVariabilityBatchLegacyRequest request,
        CancellationToken ct = default)
    {
        var val = await new ApplyPayrollVariabilityBatchLegacyRequestValidator().ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<PayrollVariabilityBatchResultLegacyDto>.Failure(string.Join("; ", val.Errors.Select(e => e.ErrorMessage)), "VALIDATION_ERROR");

        if (request.RecordIds == null || request.RecordIds.Count == 0)
            return Result<PayrollVariabilityBatchResultLegacyDto>.Failure("Debe seleccionar al menos un trabajador para actualizar.", "EMPTY_VARIABILITY_SELECTION");

        var distinctIds = request.RecordIds.Distinct().ToList();
        var rows = await _dbContext.PayrollVariabilityImssRecords
            .Where(x => !x.IsDeleted && x.CompanyId == request.CompanyId && distinctIds.Contains(x.Id))
            .ToListAsync(ct);

        if (rows.Count == 0)
            return Result<PayrollVariabilityBatchResultLegacyDto>.Failure("No se encontraron trabajadores para actualizar.", "NOT_FOUND");

        if (rows.Any(r => !r.ShowSelectCheckbox))
            return Result<PayrollVariabilityBatchResultLegacyDto>.Failure("Hay registros sin ajuste elegible (&MuestraChecks=false).", "ROW_NOT_ELIGIBLE_FOR_SBC_UPDATE");

        var token = $"SBC-{request.BimesterNumber}-{DateTime.UtcNow:yyyyMMddHHmmss}";
        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        var now = DateTime.UtcNow;
        var layoutLines = new List<string>();
        var historyId = rows.Max(r => r.Id) + 70000;

        foreach (var row in rows)
        {
            var line = $"{row.SocialSecurityNumberNss.PadRight(11)}07{now:ddMMyyyy}{row.AdjustedSbc:00000.00}".Replace(".", string.Empty);
            row.CurrentSbc = row.AdjustedSbc;
            row.UpdateApplied = true;
            row.ShowSelectCheckbox = false;
            row.LayoutToken = token;
            row.GeneratedImssLayoutText = line;
            row.LayoutHistoryId = historyId;
            row.UpdatedSbcAtUtc = now;
            row.UpdatedAtUtc = now;
            row.UpdatedBy = actor;
            layoutLines.Add(line);
        }

        await _dbContext.SaveChangesAsync(ct);

        return Result<PayrollVariabilityBatchResultLegacyDto>.Success(new PayrollVariabilityBatchResultLegacyDto(
            rows.Count,
            token,
            historyId,
            "NOMINA",
            "MODIFICACIONSBC",
            string.Join(Environment.NewLine, layoutLines)));
    }

    private static PayrollVariabilityImssRowLegacyDto MapVariabilityDto(PayrollVariabilityImssRecord e) =>
        new(e.Id, e.CompanyId, e.FiscalYear, e.BimesterNumber, e.OperatorId, e.PayrollNumber,
            e.AssociatedPayrollId, e.EmployeeName, e.SocialSecurityNumberNss, e.CurrentSbc,
            e.VariableAmount, e.AdjustedSbc, e.ShowSelectCheckbox, e.UpdateApplied,
            e.LayoutToken, e.LayoutHistoryId, e.UpdatedSbcAtUtc);
}
