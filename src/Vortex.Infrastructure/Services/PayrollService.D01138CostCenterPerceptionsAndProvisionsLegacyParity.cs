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
    // L714: brwCentroCostosPercepcionGlobal.aspx (PayrollCostCenterPerceptionAccountRecords)
    // =========================================================================

    public async Task<Result<List<PayrollCostCenterPerceptionAccountItemLegacyDto>>> GetPayrollCostCenterPerceptionAccountsAsync(
        int companyId,
        int? payrollTypeId = null,
        string? payrollCode = null,
        string? conceptName = null,
        CancellationToken ct = default)
    {
        try
        {
            if (companyId <= 0)
                return Result<List<PayrollCostCenterPerceptionAccountItemLegacyDto>>.Failure("Empresa requerida.", "INVALID_COMPANY");

            var query = _dbContext.PayrollCostCenterPerceptionAccountRecords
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

            return Result<List<PayrollCostCenterPerceptionAccountItemLegacyDto>>.Success(
                entities.Select(MapCostCenterPerceptionDto).ToList());
        }
        catch (Exception ex)
        {
            return Result<List<PayrollCostCenterPerceptionAccountItemLegacyDto>>.Failure(
                $"Error al consultar cuentas asociadas de percepciones globales: {ex.Message}", "INTERNAL_ERROR");
        }
    }

    public async Task<Result<PayrollCostCenterPerceptionAccountItemLegacyDto>> SavePayrollCostCenterPerceptionAccountAsync(
        SavePayrollCostCenterPerceptionAccountLegacyRequest request,
        CancellationToken ct = default)
    {
        try
        {
            var valResult = await new SavePayrollCostCenterPerceptionAccountLegacyRequestValidator().ValidateAsync(request, ct);
            if (!valResult.IsValid)
                return Result<PayrollCostCenterPerceptionAccountItemLegacyDto>.Failure(valResult.Errors[0].ErrorMessage, "VALIDATION_ERROR");

            var now = DateTime.UtcNow;
            var actor = request.User.Trim();
            PayrollCostCenterPerceptionAccountRecord? entity = null;

            if (request.Id > 0)
            {
                entity = await _dbContext.PayrollCostCenterPerceptionAccountRecords
                    .FirstOrDefaultAsync(x => !x.IsDeleted && x.CompanyId == request.CompanyId && x.Id == request.Id, ct);

                if (entity == null)
                    return Result<PayrollCostCenterPerceptionAccountItemLegacyDto>.Failure("Registro de percepción por centro de costos no encontrado.", "NOT_FOUND");
            }
            else
            {
                entity = new PayrollCostCenterPerceptionAccountRecord
                {
                    CompanyId = request.CompanyId,
                    CreatedAtUtc = now,
                    CreatedBy = actor
                };
                _dbContext.PayrollCostCenterPerceptionAccountRecords.Add(entity);
            }

            entity.PayrollTypeId = request.PayrollTypeId;
            entity.PayrollTypeName = request.PayrollTypeName.Trim();
            entity.CompanyPerceptionId = request.CompanyPerceptionId;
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
            return Result<PayrollCostCenterPerceptionAccountItemLegacyDto>.Success(MapCostCenterPerceptionDto(entity));
        }
        catch (Exception ex)
        {
            return Result<PayrollCostCenterPerceptionAccountItemLegacyDto>.Failure(
                $"Error al guardar cuentas asociadas de percepción: {ex.Message}", "INTERNAL_ERROR");
        }
    }

    // =========================================================================
    // L715: brwCentroCostosProvisionesNomina.aspx (PayrollCostCenterProvisionAccountRecords)
    // =========================================================================

    public async Task<Result<List<PayrollCostCenterProvisionAccountItemLegacyDto>>> GetPayrollCostCenterProvisionAccountsAsync(
        int companyId,
        int? payrollTypeId = null,
        string? payrollCode = null,
        string? conceptName = null,
        CancellationToken ct = default)
    {
        try
        {
            if (companyId <= 0)
                return Result<List<PayrollCostCenterProvisionAccountItemLegacyDto>>.Failure("Empresa requerida.", "INVALID_COMPANY");

            var query = _dbContext.PayrollCostCenterProvisionAccountRecords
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

            return Result<List<PayrollCostCenterProvisionAccountItemLegacyDto>>.Success(
                entities.Select(MapCostCenterProvisionDto).ToList());
        }
        catch (Exception ex)
        {
            return Result<List<PayrollCostCenterProvisionAccountItemLegacyDto>>.Failure(
                $"Error al consultar cuentas asociadas de provisiones de nómina: {ex.Message}", "INTERNAL_ERROR");
        }
    }

    public async Task<Result<PayrollCostCenterProvisionAccountItemLegacyDto>> SavePayrollCostCenterProvisionAccountAsync(
        SavePayrollCostCenterProvisionAccountLegacyRequest request,
        CancellationToken ct = default)
    {
        try
        {
            var valResult = await new SavePayrollCostCenterProvisionAccountLegacyRequestValidator().ValidateAsync(request, ct);
            if (!valResult.IsValid)
                return Result<PayrollCostCenterProvisionAccountItemLegacyDto>.Failure(valResult.Errors[0].ErrorMessage, "VALIDATION_ERROR");

            var now = DateTime.UtcNow;
            var actor = request.User.Trim();
            PayrollCostCenterProvisionAccountRecord? entity = null;

            if (request.Id > 0)
            {
                entity = await _dbContext.PayrollCostCenterProvisionAccountRecords
                    .FirstOrDefaultAsync(x => !x.IsDeleted && x.CompanyId == request.CompanyId && x.Id == request.Id, ct);

                if (entity == null)
                    return Result<PayrollCostCenterProvisionAccountItemLegacyDto>.Failure("Registro de provisión de nómina no encontrado.", "NOT_FOUND");
            }
            else
            {
                entity = new PayrollCostCenterProvisionAccountRecord
                {
                    CompanyId = request.CompanyId,
                    CreatedAtUtc = now,
                    CreatedBy = actor
                };
                _dbContext.PayrollCostCenterProvisionAccountRecords.Add(entity);
            }

            entity.PayrollTypeId = request.PayrollTypeId;
            entity.PayrollTypeName = request.PayrollTypeName.Trim();
            entity.CompanyProvisionId = request.CompanyProvisionId;
            entity.PayrollCode = request.PayrollCode.Trim().ToUpperInvariant();
            entity.ConceptName = request.ConceptName.Trim();
            entity.AccountingAccountId = request.AccountingAccountId;
            entity.AccountingAccountCode = request.AccountingAccountCode?.Trim() ?? string.Empty;
            entity.CreditAccountingAccountId = request.CreditAccountingAccountId;
            entity.CreditAccountingAccountCode = request.CreditAccountingAccountCode?.Trim() ?? string.Empty;
            entity.IncludeInJournalVoucher = request.IncludeInJournalVoucher;
            entity.Status = "ACTIVO";
            entity.UpdatedAtUtc = now;
            entity.UpdatedBy = actor;

            await _dbContext.SaveChangesAsync(ct);
            return Result<PayrollCostCenterProvisionAccountItemLegacyDto>.Success(MapCostCenterProvisionDto(entity));
        }
        catch (Exception ex)
        {
            return Result<PayrollCostCenterProvisionAccountItemLegacyDto>.Failure(
                $"Error al guardar cuentas asociadas de provisión de nómina: {ex.Message}", "INTERNAL_ERROR");
        }
    }

    private static PayrollCostCenterPerceptionAccountItemLegacyDto MapCostCenterPerceptionDto(PayrollCostCenterPerceptionAccountRecord x) => new(
        x.Id, x.CompanyId, x.PayrollTypeId, x.PayrollTypeName, x.CompanyPerceptionId, x.PayrollCode,
        x.ConceptName, x.AccountingAccountId, x.AccountingAccountCode, x.SeveranceAccountingAccountId,
        x.SeveranceAccountingAccountCode, x.Status, x.CreatedAtUtc, x.CreatedBy);

    private static PayrollCostCenterProvisionAccountItemLegacyDto MapCostCenterProvisionDto(PayrollCostCenterProvisionAccountRecord x) => new(
        x.Id, x.CompanyId, x.PayrollTypeId, x.PayrollTypeName, x.CompanyProvisionId, x.PayrollCode,
        x.ConceptName, x.AccountingAccountId, x.AccountingAccountCode, x.CreditAccountingAccountId,
        x.CreditAccountingAccountCode, x.IncludeInJournalVoucher, x.Status, x.CreatedAtUtc, x.CreatedBy);
}
