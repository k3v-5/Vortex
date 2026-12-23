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

public partial class VendorPortalService
{
    private const string LegacyLoadError = "No se pudo cargar la informacion, porfavor intentelo de nuevo o contacte a soporte";
    private const string LegacySaveError = "No se pudo guardar, por favor contacte a soporte";
    private const string LegacyDeleteError = "No se pudo eliminar, por favor contacte a soporte";

    public async Task<Result<IReadOnlyList<VendorPortalLegacyAccountItemDto>>> ListLegacyAccountsAsync(
        int companyId,
        string? search = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<IReadOnlyList<VendorPortalLegacyAccountItemDto>>.Failure("Empresa requerida.");

        var normalizedSearch = search?.Trim().ToUpperInvariant();
        var vendors = _context.BeneficiaryMasters
            .AsNoTracking()
            .Where(b => b.CompanyId == companyId && !b.IsDeleted);

        var accountsQuery =
            from account in _context.VendorPortalAccounts.AsNoTracking()
            join vendor in vendors on account.VendorId equals vendor.Id into vendorJoin
            from vendor in vendorJoin.DefaultIfEmpty()
            where account.CompanyId == companyId && !account.IsDeleted
            select new
            {
                account.Id,
                account.CompanyId,
                account.VendorId,
                VendorLegalName = vendor != null ? vendor.LegalName : account.ContactName,
                account.UserName,
                account.IsActive,
                HasPasswordSet = !string.IsNullOrEmpty(account.PasswordHash)
            };

        if (!string.IsNullOrWhiteSpace(normalizedSearch))
        {
            accountsQuery = accountsQuery.Where(x =>
                x.UserName.ToUpper().Contains(normalizedSearch) ||
                x.VendorLegalName.ToUpper().Contains(normalizedSearch));
        }

        var items = await accountsQuery
            .OrderBy(x => x.VendorLegalName)
            .ThenBy(x => x.UserName)
            .Select(x => new VendorPortalLegacyAccountItemDto(
                x.Id,
                x.CompanyId,
                x.VendorId,
                x.VendorLegalName,
                x.UserName,
                x.IsActive,
                x.HasPasswordSet,
                string.Empty))
            .ToListAsync(ct);

        return Result<IReadOnlyList<VendorPortalLegacyAccountItemDto>>.Success(items);
    }

    public async Task<Result<VendorPortalLegacyAccountItemDto>> GetLegacyAccountByIdAsync(
        int companyId,
        int id,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<VendorPortalLegacyAccountItemDto>.Failure("Empresa requerida.");

        var account = await _context.VendorPortalAccounts
            .AsNoTracking()
            .FirstOrDefaultAsync(a => a.Id == id && a.CompanyId == companyId && !a.IsDeleted, ct);

        if (account == null)
            return Result<VendorPortalLegacyAccountItemDto>.Failure(LegacyLoadError);

        var vendor = await _context.BeneficiaryMasters
            .AsNoTracking()
            .FirstOrDefaultAsync(b => b.Id == account.VendorId && b.CompanyId == companyId && !b.IsDeleted, ct);

        return Result<VendorPortalLegacyAccountItemDto>.Success(new VendorPortalLegacyAccountItemDto(
            account.Id,
            account.CompanyId,
            account.VendorId,
            vendor?.LegalName ?? account.ContactName,
            account.UserName,
            account.IsActive,
            !string.IsNullOrEmpty(account.PasswordHash),
            string.Empty));
    }

    public async Task<Result<VendorPortalLegacyAccountItemDto>> SaveLegacyAccountAsync(
        int companyId,
        SaveVendorPortalLegacyAccountRequest request,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<VendorPortalLegacyAccountItemDto>.Failure("Empresa requerida.");
        if (request.VendorId <= 0 || string.IsNullOrWhiteSpace(request.UserPortal))
            return Result<VendorPortalLegacyAccountItemDto>.Failure(LegacySaveError);

        var vendor = await _context.BeneficiaryMasters
            .AsNoTracking()
            .FirstOrDefaultAsync(b => b.Id == request.VendorId && b.CompanyId == companyId && !b.IsDeleted, ct);

        if (vendor == null)
            return Result<VendorPortalLegacyAccountItemDto>.Failure(LegacySaveError);

        var userPortal = request.UserPortal.Trim();
        var performer = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();

        VendorPortalAccount? existing = null;
        if (request.Id > 0)
        {
            existing = await _context.VendorPortalAccounts
                .FirstOrDefaultAsync(a => a.Id == request.Id && a.CompanyId == companyId && !a.IsDeleted, ct);
            if (existing == null)
                return Result<VendorPortalLegacyAccountItemDto>.Failure(LegacySaveError);
        }
        else
        {
            existing = await _context.VendorPortalAccounts
                .FirstOrDefaultAsync(a => a.VendorId == request.VendorId && a.CompanyId == companyId && !a.IsDeleted, ct);
        }

        var currentId = existing?.Id ?? 0;
        var duplicateUser = await _context.VendorPortalAccounts
            .AnyAsync(a =>
                a.CompanyId == companyId &&
                a.Id != currentId &&
                !a.IsDeleted &&
                a.UserName.ToLower() == userPortal.ToLower(), ct);

        if (duplicateUser)
            return Result<VendorPortalLegacyAccountItemDto>.Failure(
                $"Ya existe una cuenta con el usuario '{userPortal}' en esta empresa.");

        if (existing == null)
        {
            if (string.IsNullOrWhiteSpace(request.Password))
                return Result<VendorPortalLegacyAccountItemDto>.Failure(LegacySaveError);

            existing = new VendorPortalAccount
            {
                CompanyId = companyId,
                VendorId = vendor.Id,
                UserName = userPortal,
                PasswordHash = HashPassword(request.Password),
                ContactName = string.IsNullOrWhiteSpace(request.ContactName) ? vendor.LegalName : request.ContactName.Trim(),
                ContactEmail = request.ContactEmail?.Trim() ?? string.Empty,
                ContactPhone = request.ContactPhone?.Trim() ?? string.Empty,
                IsActive = true,
                CanScheduleDocks = true,
                CanSubmitInvoices = true,
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = performer
            };
            _context.VendorPortalAccounts.Add(existing);
        }
        else
        {
            existing.VendorId = vendor.Id;
            existing.UserName = userPortal;
            if (!string.IsNullOrWhiteSpace(request.Password))
                existing.PasswordHash = HashPassword(request.Password);
            if (!string.IsNullOrWhiteSpace(request.ContactName))
                existing.ContactName = request.ContactName.Trim();
            if (!string.IsNullOrWhiteSpace(request.ContactEmail))
                existing.ContactEmail = request.ContactEmail.Trim();
            if (!string.IsNullOrWhiteSpace(request.ContactPhone))
                existing.ContactPhone = request.ContactPhone.Trim();
            existing.IsActive = true;
            existing.UpdatedAtUtc = DateTime.UtcNow;
            existing.UpdatedBy = performer;
        }

        await _context.SaveChangesAsync(ct);

        return Result<VendorPortalLegacyAccountItemDto>.Success(new VendorPortalLegacyAccountItemDto(
            existing.Id,
            existing.CompanyId,
            existing.VendorId,
            vendor.LegalName,
            existing.UserName,
            existing.IsActive,
            !string.IsNullOrEmpty(existing.PasswordHash),
            "Guardado Correctamente"));
    }

    public async Task<Result<string>> DeleteLegacyAccountAsync(
        int companyId,
        int id,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<string>.Failure("Empresa requerida.");

        var existing = await _context.VendorPortalAccounts
            .FirstOrDefaultAsync(a => a.Id == id && a.CompanyId == companyId && !a.IsDeleted, ct);

        if (existing == null)
            return Result<string>.Failure(LegacyDeleteError);

        existing.IsDeleted = true;
        existing.IsActive = false;
        existing.DeletedAtUtc = DateTime.UtcNow;
        existing.DeletedBy = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();

        await _context.SaveChangesAsync(ct);
        return Result<string>.Success("Eliminado Correctamente");
    }
}
