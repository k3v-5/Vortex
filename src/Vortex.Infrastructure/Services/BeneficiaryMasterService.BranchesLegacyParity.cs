using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Application.Features.BeneficiaryMaster.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Infrastructure.Services.Common;

namespace Vortex.Infrastructure.Services;

public partial class BeneficiaryMasterService
{
    public async Task<Result<BeneficiaryBranchLegacyCatalogsDto>> GetBeneficiaryBranchCatalogsLegacyAsync(
        int companyId,
        CancellationToken cancellationToken = default)
    {
        if (companyId <= 0)
            return Result<BeneficiaryBranchLegacyCatalogsDto>.Failure("Empresa requerida.");

        var bankCatalogs = await BankAccountLegacyValidationHelper.GetCatalogsAsync(_dbContext, companyId, cancellationToken);

        var beneficiaries = await _dbContext.BeneficiaryMasters
            .AsNoTracking()
            .Where(b => b.CompanyId == companyId && !b.IsDeleted)
            .OrderBy(b => b.LegalName)
            .Select(b => new BeneficiaryBranchCatalogOptionDto(b.Id, b.BeneficiaryCode, b.LegalName, b.TaxId))
            .ToListAsync(cancellationToken);

        var countries = await _dbContext.Countries
            .AsNoTracking()
            .Where(c => (c.CompanyId == companyId || c.CompanyId == 0) && !c.IsDeleted && c.IsActive)
            .OrderBy(c => c.Name)
            .Select(c => new BeneficiaryBranchCatalogOptionDto(c.Id, c.Code, c.Name, c.Iso2Code))
            .ToListAsync(cancellationToken);

        var accountingAccounts = await _dbContext.AccountingAccounts
            .AsNoTracking()
            .Where(a => a.CompanyId == companyId && a.Status == "ACTIVA")
            .OrderBy(a => a.AccountNumber)
            .Select(a => new BeneficiaryBranchCatalogOptionDto(a.Id, a.AccountNumber, a.AccountName, a.Currency))
            .ToListAsync(cancellationToken);

        var accountTypes = await _dbContext.AccountingAccountCatalogTypeItems
            .AsNoTracking()
            .Where(t => (t.CompanyId == companyId || t.CompanyId == 0) && !t.IsDeleted && t.Status == "ACTIVO")
            .OrderBy(t => t.SortOrder)
            .ThenBy(t => t.Name)
            .Select(t => new BeneficiaryBranchCatalogOptionDto(t.Id, t.Code, t.Name, t.CatalogGroup))
            .ToListAsync(cancellationToken);

        var currencies = bankCatalogs.Currencies
            .Select(c => new BeneficiaryBranchCatalogOptionDto(c.Id, c.Code, c.Name, c.Code))
            .ToList();

        return Result<BeneficiaryBranchLegacyCatalogsDto>.Success(
            new BeneficiaryBranchLegacyCatalogsDto(beneficiaries, countries, accountingAccounts, accountTypes, currencies));
    }

    public async Task<Result<IReadOnlyList<BeneficiaryBranchLegacyDto>>> ListBeneficiaryBranchesLegacyAsync(
        int companyId,
        int? beneficiaryId,
        CancellationToken cancellationToken = default)
    {
        if (companyId <= 0)
            return Result<IReadOnlyList<BeneficiaryBranchLegacyDto>>.Failure("Empresa requerida.");

        var query = _dbContext.BeneficiaryBranches
            .AsNoTracking()
            .Where(br => br.CompanyId == companyId && !br.IsDeleted);

        if (beneficiaryId.HasValue && beneficiaryId.Value > 0)
            query = query.Where(br => br.BeneficiaryId == beneficiaryId.Value);

        var branches = await query.OrderBy(br => br.BranchName).ThenBy(br => br.Id).ToListAsync(cancellationToken);
        var dtos = await BuildBranchLegacyDtosAsync(companyId, branches, cancellationToken);
        return Result<IReadOnlyList<BeneficiaryBranchLegacyDto>>.Success(dtos);
    }

    public async Task<Result<BeneficiaryBranchLegacyDto>> GetBeneficiaryBranchLegacyByIdAsync(
        int companyId,
        int branchId,
        CancellationToken cancellationToken = default)
    {
        if (companyId <= 0)
            return Result<BeneficiaryBranchLegacyDto>.Failure("Empresa requerida.");

        var branch = await _dbContext.BeneficiaryBranches
            .AsNoTracking()
            .FirstOrDefaultAsync(br => br.CompanyId == companyId && br.Id == branchId && !br.IsDeleted, cancellationToken);

        if (branch is null)
            return Result<BeneficiaryBranchLegacyDto>.Failure("Sucursal de beneficiario no encontrada.");

        var dtos = await BuildBranchLegacyDtosAsync(companyId, new List<BeneficiaryBranch> { branch }, cancellationToken);
        return Result<BeneficiaryBranchLegacyDto>.Success(dtos[0]);
    }

    public async Task<Result<BeneficiaryBranchLegacyDto>> SaveBeneficiaryBranchLegacyAsync(
        int companyId,
        SaveBeneficiaryBranchLegacyRequest request,
        string user,
        CancellationToken cancellationToken = default)
    {
        if (companyId <= 0)
            return Result<BeneficiaryBranchLegacyDto>.Failure("Empresa requerida.");
        if (request.BeneficiaryId <= 0 || string.IsNullOrWhiteSpace(request.BranchName))
            return Result<BeneficiaryBranchLegacyDto>.Failure("Beneficiario y nombre de sucursal son obligatorios.");

        var beneficiary = await _dbContext.BeneficiaryMasters
            .AsNoTracking()
            .FirstOrDefaultAsync(b => b.CompanyId == companyId && b.Id == request.BeneficiaryId && !b.IsDeleted, cancellationToken);
        if (beneficiary is null)
            return Result<BeneficiaryBranchLegacyDto>.Failure("Beneficiario no encontrado.");

        var actor = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        var now = DateTime.UtcNow;
        var branchName = request.BranchName.Trim().ToUpperInvariant();
        var country = NormalizeCountryName(request.Country);
        var street = request.Street?.Trim().ToUpperInvariant() ?? string.Empty;
        var extNum = request.ExternalNumber?.Trim().ToUpperInvariant() ?? string.Empty;
        var intNum = string.IsNullOrWhiteSpace(request.InternalNumber) ? null : request.InternalNumber.Trim().ToUpperInvariant();
        var neighborhood = request.Neighborhood?.Trim().ToUpperInvariant() ?? string.Empty;
        var municipality = request.Municipality?.Trim().ToUpperInvariant() ?? string.Empty;
        var city = request.City?.Trim().ToUpperInvariant() ?? string.Empty;
        var state = request.State?.Trim().ToUpperInvariant() ?? string.Empty;
        var postalCode = request.PostalCode?.Trim() ?? string.Empty;
        var addressLine = string.Join(", ", new[] { street, extNum, neighborhood, municipality, state, postalCode }
            .Where(s => !string.IsNullOrWhiteSpace(s)));

        BeneficiaryBranch? branch;
        if (request.Id.HasValue && request.Id.Value > 0)
        {
            branch = await _dbContext.BeneficiaryBranches
                .FirstOrDefaultAsync(br => br.CompanyId == companyId && br.Id == request.Id.Value && !br.IsDeleted, cancellationToken);
            if (branch is null)
                return Result<BeneficiaryBranchLegacyDto>.Failure("Sucursal de beneficiario no encontrada.");
        }
        else
        {
            var nextSeq = await _dbContext.BeneficiaryBranches
                .IgnoreQueryFilters()
                .CountAsync(br => br.CompanyId == companyId && br.BeneficiaryId == beneficiary.Id, cancellationToken) + 1;

            branch = new BeneficiaryBranch
            {
                CompanyId = companyId,
                BeneficiaryId = beneficiary.Id,
                BranchCode = string.IsNullOrWhiteSpace(request.BranchCode)
                    ? $"SUC-{beneficiary.Id:D4}-{nextSeq:D2}"
                    : request.BranchCode.Trim().ToUpperInvariant(),
                CreatedAtUtc = now,
                CreatedBy = actor
            };
            _dbContext.BeneficiaryBranches.Add(branch);
        }

        if (!string.IsNullOrWhiteSpace(request.BranchCode))
            branch.BranchCode = request.BranchCode.Trim().ToUpperInvariant();

        branch.BeneficiaryId = beneficiary.Id;
        branch.BranchName = branchName;
        branch.State = state;
        branch.City = string.IsNullOrWhiteSpace(city) ? municipality : city;
        branch.AddressLine = addressLine;
        branch.ContactPhone = request.ContactPhone?.Trim() ?? string.Empty;
        branch.ContactEmail = request.ContactEmail?.Trim() ?? string.Empty;
        branch.IsMainBranch = request.IsMainBranch;
        branch.UpdatedAtUtc = now;
        branch.UpdatedBy = actor;

        await _dbContext.SaveChangesAsync(cancellationToken);

        var profile = await _dbContext.BeneficiaryBranchLegacyProfiles
            .FirstOrDefaultAsync(p => p.CompanyId == companyId && p.BeneficiaryBranchId == branch.Id && !p.IsDeleted, cancellationToken);
        if (profile is null)
        {
            profile = new BeneficiaryBranchLegacyProfile
            {
                CompanyId = companyId,
                BeneficiaryBranchId = branch.Id,
                Status = "ACTIVO",
                CreatedAtUtc = now,
                CreatedBy = actor
            };
            _dbContext.BeneficiaryBranchLegacyProfiles.Add(profile);
        }

        profile.TaxId = request.TaxId?.Trim().ToUpperInvariant() ?? beneficiary.TaxId;
        profile.Country = country;
        profile.Municipality = municipality;
        profile.Neighborhood = neighborhood;
        profile.Street = street;
        profile.ExternalNumber = extNum;
        profile.InternalNumber = intNum;
        profile.PostalCode = postalCode;
        profile.Status = "ACTIVO";
        profile.UpdatedAtUtc = now;
        profile.UpdatedBy = actor;

        await _dbContext.SaveChangesAsync(cancellationToken);

        var loaded = await BuildBranchLegacyDtosAsync(companyId, new List<BeneficiaryBranch> { branch }, cancellationToken);
        return Result<BeneficiaryBranchLegacyDto>.Success(loaded[0]);
    }

    public async Task<Result<string>> DeleteBeneficiaryBranchLegacyAsync(
        int companyId,
        int branchId,
        string user,
        CancellationToken cancellationToken = default)
    {
        if (companyId <= 0)
            return Result<string>.Failure("Empresa requerida.");

        var branch = await _dbContext.BeneficiaryBranches
            .FirstOrDefaultAsync(br => br.CompanyId == companyId && br.Id == branchId && !br.IsDeleted, cancellationToken);
        if (branch is null)
            return Result<string>.Failure("Sucursal de beneficiario no encontrada.");

        var actor = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        var now = DateTime.UtcNow;

        branch.IsDeleted = true;
        branch.DeletedAtUtc = now;
        branch.DeletedBy = actor;
        branch.UpdatedAtUtc = now;
        branch.UpdatedBy = actor;

        var profile = await _dbContext.BeneficiaryBranchLegacyProfiles
            .FirstOrDefaultAsync(p => p.CompanyId == companyId && p.BeneficiaryBranchId == branch.Id && !p.IsDeleted, cancellationToken);
        if (profile is not null)
        {
            profile.IsDeleted = true;
            profile.Status = "CANCELADO";
            profile.DeletedAtUtc = now;
            profile.DeletedBy = actor;
        }

        var acctMaps = await _dbContext.BeneficiaryBranchAccountingAccounts
            .Where(a => a.CompanyId == companyId && a.BeneficiaryBranchId == branch.Id && !a.IsDeleted)
            .ToListAsync(cancellationToken);
        foreach (var map in acctMaps)
        {
            map.IsDeleted = true;
            map.Status = "CANCELADO";
            map.DeletedAtUtc = now;
            map.DeletedBy = actor;
        }

        await _dbContext.SaveChangesAsync(cancellationToken);
        return Result<string>.Success("Se eliminó la sucursal de beneficiario.");
    }

    private async Task<List<BeneficiaryBranchLegacyDto>> BuildBranchLegacyDtosAsync(
        int companyId,
        List<BeneficiaryBranch> branches,
        CancellationToken cancellationToken)
    {
        if (branches.Count == 0)
            return new List<BeneficiaryBranchLegacyDto>();

        var branchIds = branches.Select(b => b.Id).ToList();
        var benIds = branches.Select(b => b.BeneficiaryId).Distinct().ToList();

        var benMap = await _dbContext.BeneficiaryMasters
            .AsNoTracking()
            .Where(b => b.CompanyId == companyId && benIds.Contains(b.Id))
            .ToDictionaryAsync(b => b.Id, b => b.LegalName, cancellationToken);

        var profiles = await _dbContext.BeneficiaryBranchLegacyProfiles
            .AsNoTracking()
            .Where(p => p.CompanyId == companyId && !p.IsDeleted && branchIds.Contains(p.BeneficiaryBranchId))
            .ToDictionaryAsync(p => p.BeneficiaryBranchId, cancellationToken);

        var branchAccounting = await BuildBranchAccountingDtosAsync(companyId, branchIds, cancellationToken);

        var branchBankRows = await (from a in _dbContext.BeneficiaryDisbursementAccounts.AsNoTracking()
                                    join br in _dbContext.BeneficiaryBranches.AsNoTracking() on a.BranchId equals br.Id
                                    join p in _dbContext.BeneficiaryDisbursementAccountLegacyProfiles.AsNoTracking()
                                        on a.Id equals p.BeneficiaryDisbursementAccountId into ps
                                    from p in ps.DefaultIfEmpty()
                                    where a.CompanyId == companyId && !a.IsDeleted && a.BranchId != null && branchIds.Contains(a.BranchId.Value)
                                    orderby a.Id descending
                                    select new { a, br.BranchName, p }).ToListAsync(cancellationToken);

        var bankMap = branchBankRows
            .GroupBy(x => x.a.BranchId!.Value)
            .ToDictionary(g => g.Key, g => (IReadOnlyList<BeneficiaryBranchBankAccountLegacyDto>)g.Select(x => MapBranchAccount(x.a, x.BranchName, x.p, string.Empty)).ToList());

        return branches.Select(br =>
        {
            profiles.TryGetValue(br.Id, out var prof);
            benMap.TryGetValue(br.BeneficiaryId, out var benName);
            branchAccounting.TryGetValue(br.Id, out var acctList);
            bankMap.TryGetValue(br.Id, out var bankList);

            return new BeneficiaryBranchLegacyDto(
                br.Id,
                br.CompanyId,
                br.BeneficiaryId,
                benName ?? string.Empty,
                br.BranchCode,
                br.BranchName,
                prof?.TaxId ?? string.Empty,
                prof?.Country ?? "MEXICO",
                br.State,
                prof?.Municipality ?? string.Empty,
                br.City,
                prof?.Neighborhood ?? string.Empty,
                prof?.Street ?? string.Empty,
                prof?.ExternalNumber ?? string.Empty,
                prof?.InternalNumber,
                prof?.PostalCode ?? string.Empty,
                br.AddressLine,
                br.ContactPhone,
                br.ContactEmail,
                br.IsMainBranch,
                prof?.Status ?? "ACTIVO",
                acctList ?? Array.Empty<BeneficiaryBranchAccountingAccountLegacyDto>(),
                bankList ?? Array.Empty<BeneficiaryBranchBankAccountLegacyDto>());
        }).ToList();
    }

    private static string NormalizeCountryName(string? country)
    {
        if (string.IsNullOrWhiteSpace(country))
            return "MEXICO";

        var normalized = country.Trim().ToUpperInvariant();
        return normalized is "MÉXICO" or "MEXICO" ? "MEXICO" : normalized;
    }
}
