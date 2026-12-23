using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Features.BeneficiaryMaster.Dtos;
using Vortex.Application.Features.SubcontractorCarriers;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Infrastructure.Services.Common;

namespace Vortex.Infrastructure.Services;

public partial class SubcontractorCarrierService
{
    public async Task<Result<LegacyBankAccountCatalogsDto>> GetOwnerBankCatalogsLegacyAsync(
        int companyId,
        CancellationToken ct = default)
    {
        if (companyId <= 0) return Result<LegacyBankAccountCatalogsDto>.Failure("Empresa requerida.");
        var catalogs = await BankAccountLegacyValidationHelper.GetCatalogsAsync(_context, companyId, ct);
        return Result<LegacyBankAccountCatalogsDto>.Success(catalogs);
    }

    public async Task<Result<IReadOnlyList<OwnerBankAccountLegacyDto>>> ListOwnerBankAccountsLegacyAsync(
        int companyId,
        int? ownerCarrierId,
        CancellationToken ct = default)
    {
        if (companyId <= 0) return Result<IReadOnlyList<OwnerBankAccountLegacyDto>>.Failure("Empresa requerida.");

        var query = from a in _context.SubcontractorBankAccounts.AsNoTracking()
                    join c in _context.SubcontractorCarriers.AsNoTracking() on a.SubcontractorCarrierId equals c.Id
                    join p in _context.SubcontractorBankAccountLegacyProfiles.AsNoTracking()
                        on a.Id equals p.SubcontractorBankAccountId into ps
                    from p in ps.DefaultIfEmpty()
                    where c.CompanyId == companyId && !c.IsDeleted && !a.IsDeleted && a.IsActive
                        && (!ownerCarrierId.HasValue || ownerCarrierId.Value <= 0 || a.SubcontractorCarrierId == ownerCarrierId.Value)
                    orderby a.Id descending
                    select new { a, c.CompanyId, c.LegalName, p };

        var rows = await query.ToListAsync(ct);
        var dtos = rows.Select(x => MapOwnerBankAccount(x.a, x.CompanyId, x.LegalName, x.p, string.Empty)).ToList();
        return Result<IReadOnlyList<OwnerBankAccountLegacyDto>>.Success(dtos);
    }

    public async Task<Result<OwnerBankAccountLegacyDto>> GetOwnerBankAccountLegacyByIdAsync(
        int companyId,
        int accountId,
        CancellationToken ct = default)
    {
        if (companyId <= 0) return Result<OwnerBankAccountLegacyDto>.Failure("Empresa requerida.");

        var row = await (from a in _context.SubcontractorBankAccounts.AsNoTracking()
                         join c in _context.SubcontractorCarriers.AsNoTracking() on a.SubcontractorCarrierId equals c.Id
                         join p in _context.SubcontractorBankAccountLegacyProfiles.AsNoTracking()
                             on a.Id equals p.SubcontractorBankAccountId into ps
                         from p in ps.DefaultIfEmpty()
                         where c.CompanyId == companyId && !c.IsDeleted && !a.IsDeleted && a.Id == accountId
                         select new { a, c.CompanyId, c.LegalName, p }).FirstOrDefaultAsync(ct);

        return row == null
            ? Result<OwnerBankAccountLegacyDto>.Failure($"El Registro {accountId} no existe.")
            : Result<OwnerBankAccountLegacyDto>.Success(MapOwnerBankAccount(row.a, row.CompanyId, row.LegalName, row.p, string.Empty));
    }

    public async Task<Result<OwnerBankAccountLegacyDto>> SaveOwnerBankAccountLegacyAsync(
        int companyId,
        SaveOwnerBankAccountLegacyRequest request,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0) return Result<OwnerBankAccountLegacyDto>.Failure("Empresa requerida.");

        var valCheck = BankAccountLegacyValidationHelper.ValidateCurrencyAndPhone(request.Currency, request.Phone);
        if (!valCheck.IsSuccess)
            return Result<OwnerBankAccountLegacyDto>.Failure(valCheck.Error);

        var carrier = await _context.SubcontractorCarriers
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.Id == request.OwnerCarrierId && c.CompanyId == companyId && !c.IsDeleted, ct);
        if (carrier == null)
            return Result<OwnerBankAccountLegacyDto>.Failure($"El Registro {request.Id} No puede ser Guardado: propietario inexistente.");

        var (bankId, bankName, bankCode) = await BankAccountLegacyValidationHelper.ResolveBankAsync(_context, companyId, request.BankId, ct);
        var holderName = string.IsNullOrWhiteSpace(request.HolderName) ? carrier.LegalName : request.HolderName.Trim();
        var actor = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();

        SubcontractorBankAccount? entity = null;
        if (request.Id > 0)
        {
            entity = await _context.SubcontractorBankAccounts
                .FirstOrDefaultAsync(a => a.Id == request.Id && a.SubcontractorCarrierId == carrier.Id && !a.IsDeleted, ct);
            if (entity == null)
                return Result<OwnerBankAccountLegacyDto>.Failure($"El Registro {request.Id} No puede ser Guardado por favor contacta a Soporte");
        }
        else
        {
            entity = new SubcontractorBankAccount
            {
                SubcontractorCarrierId = carrier.Id,
                IsActive = true,
                CreatedBy = actor
            };
            _context.SubcontractorBankAccounts.Add(entity);
        }

        entity.BankName = bankName;
        entity.BankCode = bankCode;
        entity.AccountNumber = request.AccountNumber?.Trim() ?? string.Empty;
        entity.Clabe = request.ClabeNumber?.Trim() ?? string.Empty;
        entity.Currency = valCheck.Value!;
        entity.BeneficiaryName = holderName;
        entity.Alias = request.Alias?.Trim() ?? string.Empty;
        entity.IsActive = true;
        entity.UpdatedBy = actor;
        entity.UpdatedAtUtc = DateTime.UtcNow;

        await _context.SaveChangesAsync(ct);

        var profile = await UpsertOwnerProfileAsync(
            companyId, entity.Id, carrier.Id, bankId, holderName,
            request.AddressLine, request.Email, request.Phone, request.ExpeditionPlace,
            request.BranchName, request.ContactName, actor, ct);

        return Result<OwnerBankAccountLegacyDto>.Success(
            MapOwnerBankAccount(entity, companyId, carrier.LegalName, profile, BankAccountLegacyValidationHelper.ResolveSaveSuccessMessage(entity.Id)));
    }

    public async Task<Result<string>> DeleteOwnerBankAccountLegacyAsync(
        int companyId,
        int accountId,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0) return Result<string>.Failure("Empresa requerida.");
        var actor = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();

        var pair = await _context.SubcontractorBankAccounts
            .FirstOrDefaultAsync(a => a.Id == accountId && !a.IsDeleted
                && _context.SubcontractorCarriers.Any(c => c.Id == a.SubcontractorCarrierId && c.CompanyId == companyId && !c.IsDeleted), ct);

        if (pair == null)
            return Result<string>.Failure($"El Registro {accountId} no existe.");

        pair.IsDeleted = true;
        pair.IsActive = false;
        pair.DeletedBy = actor;
        pair.DeletedAtUtc = DateTime.UtcNow;

        var profile = await _context.SubcontractorBankAccountLegacyProfiles
            .FirstOrDefaultAsync(p => p.CompanyId == companyId && p.SubcontractorBankAccountId == accountId && !p.IsDeleted, ct);
        if (profile != null)
        {
            profile.IsDeleted = true;
            profile.Status = "INACTIVO";
            profile.DeletedBy = actor;
            profile.DeletedAtUtc = DateTime.UtcNow;
        }

        await _context.SaveChangesAsync(ct);
        return Result<string>.Success($"Registro {accountId} eliminado correctamente.");
    }

    private async Task<SubcontractorBankAccountLegacyProfile> UpsertOwnerProfileAsync(
        int companyId, int accountId, int ownerCarrierId, int? bankId, string holderName,
        string? addressLine, string? email, string? phone, string? expeditionPlace,
        string? branchName, string? contactName, string actor, CancellationToken ct)
    {
        var profile = await _context.SubcontractorBankAccountLegacyProfiles
            .FirstOrDefaultAsync(p => p.CompanyId == companyId && p.SubcontractorBankAccountId == accountId && !p.IsDeleted, ct);

        if (profile == null)
        {
            profile = new SubcontractorBankAccountLegacyProfile
            {
                CompanyId = companyId,
                SubcontractorBankAccountId = accountId,
                SubcontractorCarrierId = ownerCarrierId,
                CreatedBy = actor
            };
            _context.SubcontractorBankAccountLegacyProfiles.Add(profile);
        }

        profile.BankId = bankId;
        profile.HolderName = holderName;
        profile.AddressLine = addressLine?.Trim();
        profile.Email = email?.Trim();
        profile.Phone = phone?.Trim();
        profile.ExpeditionPlace = expeditionPlace?.Trim();
        profile.BranchName = branchName?.Trim();
        profile.ContactName = contactName?.Trim();
        profile.Status = "ACTIVO";
        profile.UpdatedBy = actor;
        profile.UpdatedAtUtc = DateTime.UtcNow;

        await _context.SaveChangesAsync(ct);
        return profile;
    }

    private static OwnerBankAccountLegacyDto MapOwnerBankAccount(
        SubcontractorBankAccount a, int companyId, string ownerName, SubcontractorBankAccountLegacyProfile? p, string message) => new(
        a.Id, companyId, a.SubcontractorCarrierId, ownerName,
        a.AccountNumber, a.Clabe, a.Currency, p?.BankId, a.BankName,
        p?.HolderName ?? a.BeneficiaryName, p?.AddressLine, p?.Email, p?.Phone,
        p?.ExpeditionPlace, p?.BranchName, p?.ContactName, a.Alias,
        p?.Status ?? "ACTIVO", message);
}
