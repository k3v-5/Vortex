using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class FinancialStatementService
{
    public async Task<Result<List<AccountingParameterLegacyDto>>> GetAccountingParametersLegacyAsync(
        int companyId,
        string? grouping = null,
        string? search = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<List<AccountingParameterLegacyDto>>.Failure("Empresa requerida.");

        var query = _dbContext.CompanyAccountingParameters
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(p => p.CompanyId == companyId && !p.IsDeleted);

        if (!string.IsNullOrWhiteSpace(grouping) &&
            !string.Equals(grouping.Trim(), "Todas", StringComparison.OrdinalIgnoreCase) &&
            !string.Equals(grouping.Trim(), "0", StringComparison.OrdinalIgnoreCase))
        {
            var grp = grouping.Trim().ToUpperInvariant();
            query = query.Where(p => p.Grouping.ToUpper() == grp);
        }

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim().ToUpperInvariant();
            query = query.Where(p =>
                p.Grouping.ToUpper().Contains(term) ||
                p.ParameterKey.ToUpper().Contains(term) ||
                (p.Description != null && p.Description.ToUpper().Contains(term)));
        }

        var items = await query
            .OrderBy(p => p.Grouping)
            .ThenBy(p => p.ParameterKey)
            .ToListAsync(ct);

        return Result<List<AccountingParameterLegacyDto>>.Success(
            items.Select(MapAccountingParameterLegacy).ToList());
    }

    public async Task<Result<AccountingParameterLegacyDto>> GetAccountingParameterLegacyByIdAsync(
        int companyId,
        int id,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<AccountingParameterLegacyDto>.Failure("Empresa requerida.");

        var param = await _dbContext.CompanyAccountingParameters
            .IgnoreQueryFilters()
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.CompanyId == companyId && p.Id == id && !p.IsDeleted, ct);

        if (param == null)
            return Result<AccountingParameterLegacyDto>.Failure("El parámetro contable solicitado no existe.");

        return Result<AccountingParameterLegacyDto>.Success(MapAccountingParameterLegacy(param));
    }

    public Task<Result<AccountingParameterLegacyDto>> InsertAccountingParameterLegacyAsync(
        SaveAccountingParameterLegacyRequest request,
        CancellationToken ct = default)
    {
        if (request.CompanyId <= 0)
            return Task.FromResult(Result<AccountingParameterLegacyDto>.Failure("Empresa requerida."));

        return Task.FromResult(
            Result<AccountingParameterLegacyDto>.Failure("No implementado el insertar registros"));
    }

    public async Task<Result<AccountingParameterLegacyDto>> UpdateAccountingParameterLegacyAsync(
        int companyId,
        int id,
        SaveAccountingParameterLegacyRequest request,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<AccountingParameterLegacyDto>.Failure("Empresa requerida.");

        if (id <= 0)
            return Result<AccountingParameterLegacyDto>.Failure("No implementado el insertar registros");

        var param = await _dbContext.CompanyAccountingParameters
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(p => p.CompanyId == companyId && p.Id == id && !p.IsDeleted, ct);

        if (param == null)
            return Result<AccountingParameterLegacyDto>.Failure("El parámetro contable solicitado no existe.");

        if (request.RequiresAccountCode &&
            string.IsNullOrWhiteSpace(request.AccountCode) &&
            (request.AccountId is null or <= 0))
        {
            return Result<AccountingParameterLegacyDto>.Failure(
                "El parámetro requiere asignar una cuenta contable válida.");
        }

        if (!string.IsNullOrWhiteSpace(request.Grouping))
            param.Grouping = request.Grouping.Trim();
        if (!string.IsNullOrWhiteSpace(request.ParameterKey))
            param.ParameterKey = request.ParameterKey.Trim();

        param.PossibleValues = request.PossibleValues?.Trim() ?? string.Empty;
        param.CaptureValueAllowed = request.CaptureValueAllowed;
        param.ManualCaptureAllowed = request.ManualCaptureAllowed;
        param.ParameterValue = request.ParameterValue?.Trim() ?? string.Empty;
        param.RequiresAccountCode = request.RequiresAccountCode;
        param.AccountId = request.AccountId;
        param.AccountCode = request.AccountCode?.Trim() ?? string.Empty;
        param.AccountName = request.AccountName?.Trim() ?? string.Empty;
        param.Description = request.Description?.Trim() ?? string.Empty;
        param.Status = string.IsNullOrWhiteSpace(request.Status) ? param.Status : request.Status.Trim();
        param.UpdatedBy = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        param.UpdatedAtUtc = DateTime.UtcNow;

        await _dbContext.SaveChangesAsync(ct);
        return Result<AccountingParameterLegacyDto>.Success(MapAccountingParameterLegacy(param));
    }

    public async Task<Result<string>> DeleteAccountingParameterLegacyAsync(
        int companyId,
        int id,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<string>.Failure("Empresa requerida.");

        var param = await _dbContext.CompanyAccountingParameters
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(p => p.CompanyId == companyId && p.Id == id && !p.IsDeleted, ct);

        if (param == null)
            return Result<string>.Failure("El parámetro contable solicitado no existe.");

        param.IsDeleted = true;
        param.DeletedBy = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        param.DeletedAtUtc = DateTime.UtcNow;

        await _dbContext.SaveChangesAsync(ct);
        return Result<string>.Success("Parámetro contable eliminado correctamente.");
    }

    private static AccountingParameterLegacyDto MapAccountingParameterLegacy(CompanyAccountingParameter p) => new(
        p.Id,
        p.CompanyId,
        p.Grouping,
        p.ParameterKey,
        p.PossibleValues,
        p.CaptureValueAllowed,
        p.ManualCaptureAllowed,
        p.ParameterValue,
        p.RequiresAccountCode,
        p.AccountId,
        p.AccountCode,
        p.AccountName,
        p.Description,
        p.Status,
        p.UpdatedAtUtc);
}
