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
    public async Task<Result<List<EmployeeUniformTerminationReturnLegacyDto>>> ListEmployeeUniformTerminationReturnsLegacyAsync(
        int companyId,
        string? employeeNumber = null,
        string? employeeName = null,
        string? returnStatus = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<List<EmployeeUniformTerminationReturnLegacyDto>>.Failure("CompanyId es obligatorio.", "VALIDATION_ERROR");

        var query = _dbContext.EmployeeUniformTerminationReturnRecords
            .AsNoTracking()
            .Where(x => !x.IsDeleted && x.CompanyId == companyId);

        if (!string.IsNullOrWhiteSpace(employeeNumber))
            query = query.Where(x => x.EmployeeNumber == employeeNumber.Trim().ToUpperInvariant());

        if (!string.IsNullOrWhiteSpace(employeeName))
            query = query.Where(x => x.EmployeeName.Contains(employeeName.Trim()));

        if (!string.IsNullOrWhiteSpace(returnStatus))
            query = query.Where(x => x.ReturnStatus == returnStatus.Trim().ToUpperInvariant());

        var rows = await query.OrderByDescending(x => x.TerminationDateUtc).ThenByDescending(x => x.Id).ToListAsync(ct);
        return Result<List<EmployeeUniformTerminationReturnLegacyDto>>.Success(rows
            .Select(x => new EmployeeUniformTerminationReturnLegacyDto(
                x.Id, x.CompanyId, x.EmployeeNumber, x.EmployeeName, x.TerminationDateUtc,
                x.ItemCode, x.ItemDescription, x.ExpectedQuantity, x.ReturnedQuantity, x.MissingQuantity,
                x.UnitReplacementCost, x.PayrollDeductionAmount, x.ApplyPayrollDeduction, x.ReturnStatus))
            .ToList());
    }

    public async Task<Result<EmployeeUniformTerminationReturnLegacyDto>> UpsertEmployeeUniformTerminationReturnLegacyAsync(
        UpsertEmployeeUniformTerminationReturnLegacyRequest request,
        CancellationToken ct = default)
    {
        var val = await new UpsertEmployeeUniformTerminationReturnLegacyRequestValidator().ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<EmployeeUniformTerminationReturnLegacyDto>.Failure(val.Errors[0].ErrorMessage, "VALIDATION_ERROR");

        int missingQty = Math.Max(0, request.ExpectedQuantity - request.ReturnedQuantity);
        decimal deduction = missingQty > 0 ? Math.Round(missingQty * request.UnitReplacementCost, 4) : 0m;
        string status = missingQty == 0
            ? "COMPLETA"
            : (request.ApplyPayrollDeduction ? "DESCUENTO_NOMINA" : "PENDIENTE");

        var nowUtc = DateTime.UtcNow;
        var entity = new EmployeeUniformTerminationReturnRecord
        {
            CompanyId = request.CompanyId,
            EmployeeNumber = request.EmployeeNumber.Trim().ToUpperInvariant(),
            EmployeeName = request.EmployeeName.Trim(),
            TerminationDateUtc = request.TerminationDateUtc,
            ItemCode = request.ItemCode.Trim().ToUpperInvariant(),
            ItemDescription = request.ItemDescription.Trim(),
            ExpectedQuantity = request.ExpectedQuantity,
            ReturnedQuantity = request.ReturnedQuantity,
            MissingQuantity = missingQty,
            UnitReplacementCost = request.UnitReplacementCost,
            PayrollDeductionAmount = deduction,
            ApplyPayrollDeduction = request.ApplyPayrollDeduction,
            ReturnStatus = status,
            CreatedBy = request.User.Trim(),
            CreatedAtUtc = nowUtc
        };

        _dbContext.EmployeeUniformTerminationReturnRecords.Add(entity);
        await _dbContext.SaveChangesAsync(ct);

        return Result<EmployeeUniformTerminationReturnLegacyDto>.Success(new EmployeeUniformTerminationReturnLegacyDto(
            entity.Id, entity.CompanyId, entity.EmployeeNumber, entity.EmployeeName, entity.TerminationDateUtc,
            entity.ItemCode, entity.ItemDescription, entity.ExpectedQuantity, entity.ReturnedQuantity, entity.MissingQuantity,
            entity.UnitReplacementCost, entity.PayrollDeductionAmount, entity.ApplyPayrollDeduction, entity.ReturnStatus));
    }
}
