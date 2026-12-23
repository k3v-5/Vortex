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
    // =========================================================================
    // L712: brwCentroCostosDeduccionGlobal.aspx (PayrollCostCenterDeductionAccountRecords)
    // =========================================================================

    public async Task<Result<List<PayrollCostCenterDeductionAccountItemLegacyDto>>> GetPayrollCostCenterDeductionAccountsAsync(
        int companyId,
        int? payrollTypeId = null,
        string? payrollCode = null,
        string? conceptName = null,
        CancellationToken ct = default)
    {
        try
        {
            if (companyId <= 0)
                return Result<List<PayrollCostCenterDeductionAccountItemLegacyDto>>.Failure("Empresa requerida.", "INVALID_COMPANY");

            var query = _dbContext.PayrollCostCenterDeductionAccountRecords
                .AsNoTracking()
                .Where(x => !x.IsDeleted && x.CompanyId == companyId);

            if (payrollTypeId.HasValue && payrollTypeId.Value > 0)
                query = query.Where(x => x.PayrollTypeId == payrollTypeId.Value);

            if (!string.IsNullOrWhiteSpace(payrollCode))
            {
                var term = payrollCode.Trim().ToUpperInvariant();
                query = query.Where(x => x.PayrollCode.ToUpper().Contains(term));
            }

            if (!string.IsNullOrWhiteSpace(conceptName))
            {
                var term = conceptName.Trim().ToUpperInvariant();
                query = query.Where(x => x.ConceptName.ToUpper().Contains(term));
            }

            var entities = await query
                .OrderBy(x => x.PayrollTypeName)
                .ThenBy(x => x.PayrollCode)
                .ToListAsync(ct);

            return Result<List<PayrollCostCenterDeductionAccountItemLegacyDto>>.Success(
                entities.Select(MapCostCenterDeductionDto).ToList());
        }
        catch (Exception ex)
        {
            return Result<List<PayrollCostCenterDeductionAccountItemLegacyDto>>.Failure(
                $"Error al consultar cuentas asociadas de deducciones: {ex.Message}", "INTERNAL_ERROR");
        }
    }

    public async Task<Result<PayrollCostCenterDeductionAccountItemLegacyDto>> SavePayrollCostCenterDeductionAccountAsync(
        SavePayrollCostCenterDeductionAccountLegacyRequest request,
        CancellationToken ct = default)
    {
        try
        {
            var valResult = await new SavePayrollCostCenterDeductionAccountLegacyRequestValidator().ValidateAsync(request, ct);
            if (!valResult.IsValid)
                return Result<PayrollCostCenterDeductionAccountItemLegacyDto>.Failure(valResult.Errors[0].ErrorMessage, "VALIDATION_ERROR");

            var now = DateTime.UtcNow;
            var actor = request.User.Trim();
            PayrollCostCenterDeductionAccountRecord? entity = null;

            if (request.Id > 0)
            {
                entity = await _dbContext.PayrollCostCenterDeductionAccountRecords
                    .FirstOrDefaultAsync(x => !x.IsDeleted && x.CompanyId == request.CompanyId && x.Id == request.Id, ct);

                if (entity == null)
                    return Result<PayrollCostCenterDeductionAccountItemLegacyDto>.Failure("Registro de deducción por centro de costos no encontrado.", "NOT_FOUND");
            }
            else
            {
                entity = new PayrollCostCenterDeductionAccountRecord
                {
                    CompanyId = request.CompanyId,
                    CreatedAtUtc = now,
                    CreatedBy = actor
                };
                _dbContext.PayrollCostCenterDeductionAccountRecords.Add(entity);
            }

            entity.PayrollTypeId = request.PayrollTypeId;
            entity.PayrollTypeName = request.PayrollTypeName.Trim();
            entity.CompanyDeductionId = request.CompanyDeductionId;
            entity.PayrollCode = request.PayrollCode.Trim().ToUpperInvariant();
            entity.ConceptName = request.ConceptName.Trim();
            entity.AccountingAccountId = request.AccountingAccountId;
            entity.AccountingAccountCode = request.AccountingAccountCode?.Trim() ?? string.Empty;
            entity.SeveranceAccountingAccountId = request.SeveranceAccountingAccountId;
            entity.SeveranceAccountingAccountCode = request.SeveranceAccountingAccountCode?.Trim() ?? string.Empty;
            entity.Status = "ACTIVO";
            entity.UpdatedAtUtc = now;
            entity.UpdatedBy = actor;

            await _dbContext.SaveChangesAsync(ct);
            return Result<PayrollCostCenterDeductionAccountItemLegacyDto>.Success(MapCostCenterDeductionDto(entity));
        }
        catch (Exception ex)
        {
            return Result<PayrollCostCenterDeductionAccountItemLegacyDto>.Failure(
                $"Error al guardar cuentas asociadas de deducción: {ex.Message}", "INTERNAL_ERROR");
        }
    }

    // =========================================================================
    // L713: brwCentroCostosObligacionesPatronales.aspx (PayrollCostCenterEmployerObligationAccountRecords)
    // =========================================================================

    public async Task<Result<List<PayrollCostCenterEmployerObligationAccountItemLegacyDto>>> GetPayrollCostCenterEmployerObligationAccountsAsync(
        int companyId,
        int? payrollTypeId = null,
        string? payrollCode = null,
        string? conceptName = null,
        CancellationToken ct = default)
    {
        try
        {
            if (companyId <= 0)
                return Result<List<PayrollCostCenterEmployerObligationAccountItemLegacyDto>>.Failure("Empresa requerida.", "INVALID_COMPANY");

            var query = _dbContext.PayrollCostCenterEmployerObligationAccountRecords
                .AsNoTracking()
                .Where(x => !x.IsDeleted && x.CompanyId == companyId);

            if (payrollTypeId.HasValue && payrollTypeId.Value > 0)
                query = query.Where(x => x.PayrollTypeId == payrollTypeId.Value);

            if (!string.IsNullOrWhiteSpace(payrollCode))
            {
                var term = payrollCode.Trim().ToUpperInvariant();
                query = query.Where(x => x.PayrollCode.ToUpper().Contains(term));
            }

            if (!string.IsNullOrWhiteSpace(conceptName))
            {
                var term = conceptName.Trim().ToUpperInvariant();
                query = query.Where(x => x.ConceptName.ToUpper().Contains(term));
            }

            var entities = await query
                .OrderBy(x => x.PayrollTypeName)
                .ThenBy(x => x.PayrollCode)
                .ToListAsync(ct);

            return Result<List<PayrollCostCenterEmployerObligationAccountItemLegacyDto>>.Success(
                entities.Select(MapCostCenterObligationDto).ToList());
        }
        catch (Exception ex)
        {
            return Result<List<PayrollCostCenterEmployerObligationAccountItemLegacyDto>>.Failure(
                $"Error al consultar cuentas asociadas de obligaciones patronales: {ex.Message}", "INTERNAL_ERROR");
        }
    }

    public async Task<Result<PayrollCostCenterEmployerObligationAccountItemLegacyDto>> SavePayrollCostCenterEmployerObligationAccountAsync(
        SavePayrollCostCenterEmployerObligationAccountLegacyRequest request,
        CancellationToken ct = default)
    {
        try
        {
            var valResult = await new SavePayrollCostCenterEmployerObligationAccountLegacyRequestValidator().ValidateAsync(request, ct);
            if (!valResult.IsValid)
                return Result<PayrollCostCenterEmployerObligationAccountItemLegacyDto>.Failure(valResult.Errors[0].ErrorMessage, "VALIDATION_ERROR");

            var now = DateTime.UtcNow;
            var actor = request.User.Trim();
            PayrollCostCenterEmployerObligationAccountRecord? entity = null;

            if (request.Id > 0)
            {
                entity = await _dbContext.PayrollCostCenterEmployerObligationAccountRecords
                    .FirstOrDefaultAsync(x => !x.IsDeleted && x.CompanyId == request.CompanyId && x.Id == request.Id, ct);

                if (entity == null)
                    return Result<PayrollCostCenterEmployerObligationAccountItemLegacyDto>.Failure("Registro de obligación patronal no encontrado.", "NOT_FOUND");
            }
            else
            {
                entity = new PayrollCostCenterEmployerObligationAccountRecord
                {
                    CompanyId = request.CompanyId,
                    CreatedAtUtc = now,
                    CreatedBy = actor
                };
                _dbContext.PayrollCostCenterEmployerObligationAccountRecords.Add(entity);
            }

            entity.PayrollTypeId = request.PayrollTypeId;
            entity.PayrollTypeName = request.PayrollTypeName.Trim();
            entity.EmployerObligationCatalogId = request.EmployerObligationCatalogId;
            entity.PayrollCode = request.PayrollCode.Trim().ToUpperInvariant();
            entity.ConceptName = request.ConceptName.Trim();
            entity.AccountingAccountId = request.AccountingAccountId;
            entity.AccountingAccountCode = request.AccountingAccountCode?.Trim() ?? string.Empty;
            entity.CreditAccountingAccountId = request.CreditAccountingAccountId;
            entity.CreditAccountingAccountCode = request.CreditAccountingAccountCode?.Trim() ?? string.Empty;
            entity.Status = "ACTIVO";
            entity.UpdatedAtUtc = now;
            entity.UpdatedBy = actor;

            await _dbContext.SaveChangesAsync(ct);
            return Result<PayrollCostCenterEmployerObligationAccountItemLegacyDto>.Success(MapCostCenterObligationDto(entity));
        }
        catch (Exception ex)
        {
            return Result<PayrollCostCenterEmployerObligationAccountItemLegacyDto>.Failure(
                $"Error al guardar cuentas asociadas de obligación patronal: {ex.Message}", "INTERNAL_ERROR");
        }
    }

    private static PayrollCostCenterDeductionAccountItemLegacyDto MapCostCenterDeductionDto(PayrollCostCenterDeductionAccountRecord x) => new(
        x.Id, x.CompanyId, x.PayrollTypeId, x.PayrollTypeName, x.CompanyDeductionId, x.PayrollCode,
        x.ConceptName, x.AccountingAccountId, x.AccountingAccountCode, x.SeveranceAccountingAccountId,
        x.SeveranceAccountingAccountCode, x.Status, x.CreatedAtUtc, x.CreatedBy);

    private static PayrollCostCenterEmployerObligationAccountItemLegacyDto MapCostCenterObligationDto(PayrollCostCenterEmployerObligationAccountRecord x) => new(
        x.Id, x.CompanyId, x.PayrollTypeId, x.PayrollTypeName, x.EmployerObligationCatalogId, x.PayrollCode,
        x.ConceptName, x.AccountingAccountId, x.AccountingAccountCode, x.CreditAccountingAccountId,
        x.CreditAccountingAccountCode, x.Status, x.CreatedAtUtc, x.CreatedBy);
}
