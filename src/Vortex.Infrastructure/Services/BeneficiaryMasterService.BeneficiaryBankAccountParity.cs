using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Features.BeneficiaryMaster.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Infrastructure.Services.Common;

namespace Vortex.Infrastructure.Services;

public partial class BeneficiaryMasterService
{
    public async Task<Result<LegacyBankAccountCatalogsDto>> GetBankAccountCatalogsLegacyAsync(
        int companyId,
        CancellationToken cancellationToken = default)
    {
        if (companyId <= 0) return Result<LegacyBankAccountCatalogsDto>.Failure("Empresa requerida.");
        var catalogs = await BankAccountLegacyValidationHelper.GetCatalogsAsync(_dbContext, companyId, cancellationToken);
        return Result<LegacyBankAccountCatalogsDto>.Success(catalogs);
    }

    public async Task<Result<IReadOnlyList<BeneficiaryBankAccountLegacyDto>>> ListBeneficiaryBankAccountsLegacyAsync(
        int companyId,
        int? beneficiaryId,
        CancellationToken cancellationToken = default)
    {
        if (companyId <= 0) return Result<IReadOnlyList<BeneficiaryBankAccountLegacyDto>>.Failure("Empresa requerida.");

        var query = from a in _dbContext.BeneficiaryDisbursementAccounts.AsNoTracking()
                    join b in _dbContext.BeneficiaryMasters.AsNoTracking() on a.BeneficiaryId equals b.Id
                    join p in _dbContext.BeneficiaryDisbursementAccountLegacyProfiles.AsNoTracking()
                        on a.Id equals p.BeneficiaryDisbursementAccountId into ps
                    from p in ps.DefaultIfEmpty()
                    where a.CompanyId == companyId && !a.IsDeleted && a.BranchId == null
                        && (!beneficiaryId.HasValue || beneficiaryId.Value <= 0 || a.BeneficiaryId == beneficiaryId.Value)
                    orderby a.Id descending
                    select new { a, b.LegalName, p };

        var rows = await query.ToListAsync(cancellationToken);
        var result = rows.Select(x => MapBeneficiaryAccount(x.a, x.LegalName, x.p, string.Empty)).ToList();
        return Result<IReadOnlyList<BeneficiaryBankAccountLegacyDto>>.Success(result);
    }

    public async Task<Result<BeneficiaryBankAccountLegacyDto>> GetBeneficiaryBankAccountLegacyByIdAsync(
        int companyId,
        int accountId,
        CancellationToken cancellationToken = default)
    {
        if (companyId <= 0) return Result<BeneficiaryBankAccountLegacyDto>.Failure("Empresa requerida.");

        var row = await (from a in _dbContext.BeneficiaryDisbursementAccounts.AsNoTracking()
                         join b in _dbContext.BeneficiaryMasters.AsNoTracking() on a.BeneficiaryId equals b.Id
                         join p in _dbContext.BeneficiaryDisbursementAccountLegacyProfiles.AsNoTracking()
                             on a.Id equals p.BeneficiaryDisbursementAccountId into ps
                         from p in ps.DefaultIfEmpty()
                         where a.CompanyId == companyId && a.Id == accountId && !a.IsDeleted && a.BranchId == null
                         select new { a, b.LegalName, p }).FirstOrDefaultAsync(cancellationToken);

        return row == null
            ? Result<BeneficiaryBankAccountLegacyDto>.Failure($"El Registro {accountId} no existe.")
            : Result<BeneficiaryBankAccountLegacyDto>.Success(MapBeneficiaryAccount(row.a, row.LegalName, row.p, string.Empty));
    }

    public async Task<Result<BeneficiaryBankAccountLegacyDto>> SaveBeneficiaryBankAccountLegacyAsync(
        int companyId,
        SaveBeneficiaryBankAccountLegacyRequest request,
        string user,
        CancellationToken cancellationToken = default)
    {
        if (companyId <= 0) return Result<BeneficiaryBankAccountLegacyDto>.Failure("Empresa requerida.");

        var valCheck = BankAccountLegacyValidationHelper.ValidateCurrencyAndPhone(request.Currency, request.Phone);
        if (!valCheck.IsSuccess)
            return Result<BeneficiaryBankAccountLegacyDto>.Failure(valCheck.Error);

        var beneficiary = await _dbContext.BeneficiaryMasters
            .AsNoTracking()
            .FirstOrDefaultAsync(b => b.Id == request.BeneficiaryId && b.CompanyId == companyId && !b.IsDeleted, cancellationToken);
        if (beneficiary == null)
            return Result<BeneficiaryBankAccountLegacyDto>.Failure($"El Registro {request.Id} No puede ser Guardado: beneficiario inexistente.");

        var (bankId, bankName, bankCode) = await BankAccountLegacyValidationHelper.ResolveBankAsync(_dbContext, companyId, request.BankId, cancellationToken);
        var holderName = string.IsNullOrWhiteSpace(request.HolderName) ? beneficiary.LegalName : request.HolderName.Trim();
        var actor = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();

        BeneficiaryDisbursementAccount? entity = request.Id > 0
            ? await _dbContext.BeneficiaryDisbursementAccounts.FirstOrDefaultAsync(
                a => a.Id == request.Id && a.CompanyId == companyId && !a.IsDeleted && a.BranchId == null, cancellationToken)
            : null;

        if (request.Id > 0 && entity == null)
            return Result<BeneficiaryBankAccountLegacyDto>.Failure($"El Registro {request.Id} No puede ser Guardado por favor contacta a Soporte");

        if (entity == null)
        {
            entity = new BeneficiaryDisbursementAccount
            {
                CompanyId = companyId,
                BeneficiaryId = beneficiary.Id,
                BranchId = null,
                VerificationStatus = "VERIFICADA",
                CreatedBy = actor
            };
            _dbContext.BeneficiaryDisbursementAccounts.Add(entity);
        }

        entity.BankName = bankName;
        entity.BankCodeSat = bankCode;
        entity.ClabeNumber = request.ClabeNumber?.Trim() ?? string.Empty;
        entity.AccountNumber = request.AccountNumber?.Trim() ?? string.Empty;
        entity.Currency = valCheck.Value!;
        entity.AccountHolderName = holderName;
        entity.UpdatedBy = actor;
        entity.UpdatedAtUtc = DateTime.UtcNow;

        await _dbContext.SaveChangesAsync(cancellationToken);

        var profile = await UpsertBeneficiaryAccountProfileAsync(
            companyId, entity.Id, beneficiary.Id, null, bankId, holderName,
            request.AddressLine, request.Email, request.Phone, request.ExpeditionPlace,
            request.BranchName, request.ContactName, request.Alias, request.Reference, request.Concept,
            actor, cancellationToken);

        return Result<BeneficiaryBankAccountLegacyDto>.Success(
            MapBeneficiaryAccount(entity, beneficiary.LegalName, profile, BankAccountLegacyValidationHelper.ResolveSaveSuccessMessage(entity.Id)));
    }

    public async Task<Result<string>> DeleteBeneficiaryBankAccountLegacyAsync(
        int companyId,
        int accountId,
        string user,
        CancellationToken cancellationToken = default)
    {
        return await SoftDeleteBeneficiaryDisbursementAccountAsync(companyId, accountId, expectBranch: false, user, cancellationToken);
    }

    public async Task<Result<IReadOnlyList<BeneficiaryBranchBankAccountLegacyDto>>> ListBeneficiaryBranchBankAccountsLegacyAsync(
        int companyId,
        int? branchId,
        CancellationToken cancellationToken = default)
    {
        if (companyId <= 0) return Result<IReadOnlyList<BeneficiaryBranchBankAccountLegacyDto>>.Failure("Empresa requerida.");

        var query = from a in _dbContext.BeneficiaryDisbursementAccounts.AsNoTracking()
                    join br in _dbContext.BeneficiaryBranches.AsNoTracking() on a.BranchId equals br.Id
                    join p in _dbContext.BeneficiaryDisbursementAccountLegacyProfiles.AsNoTracking()
                        on a.Id equals p.BeneficiaryDisbursementAccountId into ps
                    from p in ps.DefaultIfEmpty()
                    where a.CompanyId == companyId && !a.IsDeleted && a.BranchId != null
                        && (!branchId.HasValue || branchId.Value <= 0 || a.BranchId == branchId.Value)
                    orderby a.Id descending
                    select new { a, br.BranchName, p };

        var rows = await query.ToListAsync(cancellationToken);
        var result = rows.Select(x => MapBranchAccount(x.a, x.BranchName, x.p, string.Empty)).ToList();
        return Result<IReadOnlyList<BeneficiaryBranchBankAccountLegacyDto>>.Success(result);
    }

    public async Task<Result<BeneficiaryBranchBankAccountLegacyDto>> GetBeneficiaryBranchBankAccountLegacyByIdAsync(
        int companyId,
        int accountId,
        CancellationToken cancellationToken = default)
    {
        if (companyId <= 0) return Result<BeneficiaryBranchBankAccountLegacyDto>.Failure("Empresa requerida.");

        var row = await (from a in _dbContext.BeneficiaryDisbursementAccounts.AsNoTracking()
                         join br in _dbContext.BeneficiaryBranches.AsNoTracking() on a.BranchId equals br.Id
                         join p in _dbContext.BeneficiaryDisbursementAccountLegacyProfiles.AsNoTracking()
                             on a.Id equals p.BeneficiaryDisbursementAccountId into ps
                         from p in ps.DefaultIfEmpty()
                         where a.CompanyId == companyId && a.Id == accountId && !a.IsDeleted && a.BranchId != null
                         select new { a, br.BranchName, p }).FirstOrDefaultAsync(cancellationToken);

        return row == null
            ? Result<BeneficiaryBranchBankAccountLegacyDto>.Failure($"El Registro {accountId} no existe.")
            : Result<BeneficiaryBranchBankAccountLegacyDto>.Success(MapBranchAccount(row.a, row.BranchName, row.p, string.Empty));
    }

    public async Task<Result<BeneficiaryBranchBankAccountLegacyDto>> SaveBeneficiaryBranchBankAccountLegacyAsync(
        int companyId,
        SaveBeneficiaryBranchBankAccountLegacyRequest request,
        string user,
        CancellationToken cancellationToken = default)
    {
        if (companyId <= 0) return Result<BeneficiaryBranchBankAccountLegacyDto>.Failure("Empresa requerida.");

        var valCheck = BankAccountLegacyValidationHelper.ValidateCurrencyAndPhone(request.Currency, request.Phone);
        if (!valCheck.IsSuccess)
            return Result<BeneficiaryBranchBankAccountLegacyDto>.Failure(valCheck.Error);

        var branch = await _dbContext.BeneficiaryBranches
            .AsNoTracking()
            .FirstOrDefaultAsync(br => br.Id == request.BeneficiaryBranchId && br.CompanyId == companyId && !br.IsDeleted, cancellationToken);
        if (branch == null)
            return Result<BeneficiaryBranchBankAccountLegacyDto>.Failure($"El Registro {request.Id} No puede ser Guardado: sucursal inexistente.");

        var (bankId, bankName, bankCode) = await BankAccountLegacyValidationHelper.ResolveBankAsync(_dbContext, companyId, request.BankId, cancellationToken);
        var holderName = string.IsNullOrWhiteSpace(request.HolderName) ? branch.BranchName : request.HolderName.Trim();
        var actor = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();

        BeneficiaryDisbursementAccount? entity = request.Id > 0
            ? await _dbContext.BeneficiaryDisbursementAccounts.FirstOrDefaultAsync(
                a => a.Id == request.Id && a.CompanyId == companyId && !a.IsDeleted && a.BranchId != null, cancellationToken)
            : null;

        if (request.Id > 0 && entity == null)
            return Result<BeneficiaryBranchBankAccountLegacyDto>.Failure($"El Registro {request.Id} No puede ser Guardado por favor contacta a Soporte");

        if (entity == null)
        {
            entity = new BeneficiaryDisbursementAccount
            {
                CompanyId = companyId,
                BeneficiaryId = branch.BeneficiaryId,
                BranchId = branch.Id,
                VerificationStatus = "VERIFICADA",
                CreatedBy = actor
            };
            _dbContext.BeneficiaryDisbursementAccounts.Add(entity);
        }

        entity.BankName = bankName;
        entity.BankCodeSat = bankCode;
        entity.ClabeNumber = request.ClabeNumber?.Trim() ?? string.Empty;
        entity.AccountNumber = request.AccountNumber?.Trim() ?? string.Empty;
        entity.Currency = valCheck.Value!;
        entity.AccountHolderName = holderName;
        entity.UpdatedBy = actor;
        entity.UpdatedAtUtc = DateTime.UtcNow;

        await _dbContext.SaveChangesAsync(cancellationToken);

        var profile = await UpsertBeneficiaryAccountProfileAsync(
            companyId, entity.Id, branch.BeneficiaryId, branch.Id, bankId, holderName,
            request.AddressLine, request.Email, request.Phone, request.ExpeditionPlace,
            request.BranchName, request.ContactName, request.Alias, null, null,
            actor, cancellationToken);

        return Result<BeneficiaryBranchBankAccountLegacyDto>.Success(
            MapBranchAccount(entity, branch.BranchName, profile, BankAccountLegacyValidationHelper.ResolveSaveSuccessMessage(entity.Id)));
    }

    public async Task<Result<string>> DeleteBeneficiaryBranchBankAccountLegacyAsync(
        int companyId,
        int accountId,
        string user,
        CancellationToken cancellationToken = default)
    {
        return await SoftDeleteBeneficiaryDisbursementAccountAsync(companyId, accountId, expectBranch: true, user, cancellationToken);
    }

    private async Task<BeneficiaryDisbursementAccountLegacyProfile> UpsertBeneficiaryAccountProfileAsync(
        int companyId,
        int accountId,
        int beneficiaryId,
        int? branchId,
        int? bankId,
        string holderName,
        string? addressLine,
        string? email,
        string? phone,
        string? expeditionPlace,
        string? branchName,
        string? contactName,
        string? alias,
        string? reference,
        string? concept,
        string actor,
        CancellationToken cancellationToken)
    {
        var profile = await _dbContext.BeneficiaryDisbursementAccountLegacyProfiles
            .FirstOrDefaultAsync(p => p.CompanyId == companyId && p.BeneficiaryDisbursementAccountId == accountId && !p.IsDeleted, cancellationToken);

        if (profile == null)
        {
            profile = new BeneficiaryDisbursementAccountLegacyProfile
            {
                CompanyId = companyId,
                BeneficiaryDisbursementAccountId = accountId,
                BeneficiaryId = beneficiaryId,
                BeneficiaryBranchId = branchId,
                CreatedBy = actor
            };
            _dbContext.BeneficiaryDisbursementAccountLegacyProfiles.Add(profile);
        }

        profile.BankId = bankId;
        profile.HolderName = holderName;
        profile.AddressLine = addressLine?.Trim();
        profile.Email = email?.Trim();
        profile.Phone = phone?.Trim();
        profile.ExpeditionPlace = expeditionPlace?.Trim();
        profile.BranchName = branchName?.Trim();
        profile.ContactName = contactName?.Trim();
        profile.Alias = alias?.Trim();
        profile.Reference = reference?.Trim();
        profile.Concept = concept?.Trim();
        profile.Status = "ACTIVO";
        profile.UpdatedBy = actor;
        profile.UpdatedAtUtc = DateTime.UtcNow;

        await _dbContext.SaveChangesAsync(cancellationToken);
        return profile;
    }

    private async Task<Result<string>> SoftDeleteBeneficiaryDisbursementAccountAsync(
        int companyId,
        int accountId,
        bool expectBranch,
        string user,
        CancellationToken cancellationToken)
    {
        if (companyId <= 0) return Result<string>.Failure("Empresa requerida.");
        var actor = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();

        var entity = await _dbContext.BeneficiaryDisbursementAccounts
            .FirstOrDefaultAsync(a => a.Id == accountId && a.CompanyId == companyId && !a.IsDeleted
                && (expectBranch ? a.BranchId != null : a.BranchId == null), cancellationToken);
        if (entity == null)
            return Result<string>.Failure($"El Registro {accountId} no existe.");

        entity.IsDeleted = true;
        entity.DeletedBy = actor;
        entity.DeletedAtUtc = DateTime.UtcNow;

        var profile = await _dbContext.BeneficiaryDisbursementAccountLegacyProfiles
            .FirstOrDefaultAsync(p => p.CompanyId == companyId && p.BeneficiaryDisbursementAccountId == accountId && !p.IsDeleted, cancellationToken);
        if (profile != null)
        {
            profile.IsDeleted = true;
            profile.Status = "INACTIVO";
            profile.DeletedBy = actor;
            profile.DeletedAtUtc = DateTime.UtcNow;
        }

        await _dbContext.SaveChangesAsync(cancellationToken);
        return Result<string>.Success($"Registro {accountId} eliminado correctamente.");
    }

    private static BeneficiaryBankAccountLegacyDto MapBeneficiaryAccount(
        BeneficiaryDisbursementAccount a, string beneficiaryName, BeneficiaryDisbursementAccountLegacyProfile? p, string message) => new(
        a.Id, a.CompanyId, a.BeneficiaryId, beneficiaryName,
        a.AccountNumber ?? string.Empty, a.ClabeNumber, a.Currency,
        p?.BankId, a.BankName, p?.HolderName ?? a.AccountHolderName,
        p?.AddressLine, p?.Email, p?.Phone, p?.ExpeditionPlace,
        p?.BranchName, p?.ContactName, p?.Alias, p?.Reference, p?.Concept,
        p?.Status ?? "ACTIVO", message);

    private static BeneficiaryBranchBankAccountLegacyDto MapBranchAccount(
        BeneficiaryDisbursementAccount a, string branchName, BeneficiaryDisbursementAccountLegacyProfile? p, string message) => new(
        a.Id, a.CompanyId, a.BeneficiaryId, a.BranchId ?? 0, branchName,
        a.AccountNumber ?? string.Empty, a.ClabeNumber, a.Currency,
        p?.BankId, a.BankName, p?.HolderName ?? a.AccountHolderName,
        p?.AddressLine, p?.Email, p?.Phone, p?.ExpeditionPlace,
        p?.BranchName, p?.ContactName, p?.Alias,
        p?.Status ?? "ACTIVO", message);
}
