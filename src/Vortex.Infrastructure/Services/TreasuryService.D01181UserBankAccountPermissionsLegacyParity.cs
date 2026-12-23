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

public partial class TreasuryService
{
    public async Task<Result<UserBankAccountPermissionSummaryLegacyDto>> QueryUserBankAccountPermissionsLegacyAsync(
        int companyId,
        string? userLogin,
        string? filter = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<UserBankAccountPermissionSummaryLegacyDto>.Failure("CompanyId es obligatorio.", "VALIDATION_ERROR");

        if (string.IsNullOrWhiteSpace(userLogin))
            return Result<UserBankAccountPermissionSummaryLegacyDto>.Failure("Debe seleccionar primero un Usuario.", "MISSING_USER");

        return Result<UserBankAccountPermissionSummaryLegacyDto>.Success(
            await BuildUserBankPermissionSummaryAsync(companyId, userLogin.Trim(), filter, ct));
    }

    public async Task<Result<ModifyUserBankAccountPermissionsResultLegacyDto>> AssignUserBankAccountPermissionsLegacyAsync(
        ModifyUserBankAccountPermissionsLegacyRequest request,
        CancellationToken ct = default)
    {
        if (request.CompanyId <= 0)
            return Result<ModifyUserBankAccountPermissionsResultLegacyDto>.Failure("CompanyId es obligatorio.", "VALIDATION_ERROR");

        if (string.IsNullOrWhiteSpace(request.UserLogin))
            return Result<ModifyUserBankAccountPermissionsResultLegacyDto>.Failure("Debe seleccionar primero un Usuario.", "MISSING_USER");

        if (!request.ApplyAll && (request.BankAccountIds is null || request.BankAccountIds.Count == 0))
            return Result<ModifyUserBankAccountPermissionsResultLegacyDto>.Failure("Debe seleccionar una Cuenta de Banco.", "EMPTY_ACCOUNT_SELECTION");

        var normalizedUser = request.UserLogin.Trim();
        var activeAccounts = await _context.CorporateBankAccounts
            .AsNoTracking()
            .Where(a => a.CompanyId == request.CompanyId && a.IsActive)
            .OrderBy(a => a.BankName)
            .ThenBy(a => a.AccountNumber)
            .ToListAsync(ct);

        var targetAccounts = request.ApplyAll
            ? activeAccounts
            : activeAccounts.Where(a => request.BankAccountIds!.Contains(a.Id)).ToList();

        var existingAccountIds = await _context.UserBankAccountPermissionLegacyRecords
            .Where(p => p.CompanyId == request.CompanyId && p.UserLogin == normalizedUser)
            .Select(p => p.CorporateBankAccountId)
            .ToListAsync(ct);

        var assignedSet = new HashSet<int>(existingAccountIds);
        int added = 0;
        int skipped = 0;
        var actor = string.IsNullOrWhiteSpace(request.PerformedBy) ? "SYSTEM" : request.PerformedBy.Trim();

        foreach (var account in targetAccounts)
        {
            if (assignedSet.Contains(account.Id))
            {
                skipped++;
                continue;
            }

            _context.UserBankAccountPermissionLegacyRecords.Add(new UserBankAccountPermissionLegacyRecord
            {
                CompanyId = request.CompanyId,
                UserLogin = normalizedUser,
                CorporateBankAccountId = account.Id,
                AccountNumber = account.AccountNumber,
                BankName = account.BankName,
                CurrencyCode = account.Currency,
                GrantedByUser = actor,
                CreatedBy = actor
            });
            assignedSet.Add(account.Id);
            added++;
        }

        await _context.SaveChangesAsync(ct);
        var summary = await BuildUserBankPermissionSummaryAsync(request.CompanyId, normalizedUser, null, ct);
        return Result<ModifyUserBankAccountPermissionsResultLegacyDto>.Success(new ModifyUserBankAccountPermissionsResultLegacyDto(
            normalizedUser, added, skipped, summary.UniverseAccounts, summary.AssignedAccounts));
    }

    public async Task<Result<ModifyUserBankAccountPermissionsResultLegacyDto>> RemoveUserBankAccountPermissionsLegacyAsync(
        ModifyUserBankAccountPermissionsLegacyRequest request,
        CancellationToken ct = default)
    {
        if (request.CompanyId <= 0)
            return Result<ModifyUserBankAccountPermissionsResultLegacyDto>.Failure("CompanyId es obligatorio.", "VALIDATION_ERROR");

        if (string.IsNullOrWhiteSpace(request.UserLogin))
            return Result<ModifyUserBankAccountPermissionsResultLegacyDto>.Failure("Debe seleccionar primero un Usuario.", "MISSING_USER");

        if (!request.ApplyAll && (request.BankAccountIds is null || request.BankAccountIds.Count == 0))
            return Result<ModifyUserBankAccountPermissionsResultLegacyDto>.Failure("Debe seleccionar una Cuenta de Banco.", "EMPTY_ACCOUNT_SELECTION");

        var normalizedUser = request.UserLogin.Trim();
        var permissions = await _context.UserBankAccountPermissionLegacyRecords
            .Where(p => p.CompanyId == request.CompanyId && p.UserLogin == normalizedUser)
            .ToListAsync(ct);

        var toRemove = request.ApplyAll
            ? permissions
            : permissions.Where(p => request.BankAccountIds!.Contains(p.CorporateBankAccountId)).ToList();

        var actor = string.IsNullOrWhiteSpace(request.PerformedBy) ? "SYSTEM" : request.PerformedBy.Trim();
        foreach (var perm in toRemove)
        {
            perm.IsDeleted = true;
            perm.DeletedAtUtc = DateTime.UtcNow;
            perm.DeletedBy = actor;
        }

        await _context.SaveChangesAsync(ct);
        var summary = await BuildUserBankPermissionSummaryAsync(request.CompanyId, normalizedUser, null, ct);
        return Result<ModifyUserBankAccountPermissionsResultLegacyDto>.Success(new ModifyUserBankAccountPermissionsResultLegacyDto(
            normalizedUser, toRemove.Count, 0, summary.UniverseAccounts, summary.AssignedAccounts));
    }

    private async Task<UserBankAccountPermissionSummaryLegacyDto> BuildUserBankPermissionSummaryAsync(
        int companyId, string normalizedUser, string? filter, CancellationToken ct)
    {
        var accounts = await _context.CorporateBankAccounts
            .AsNoTracking()
            .Where(a => a.CompanyId == companyId && a.IsActive)
            .OrderBy(a => a.BankName)
            .ThenBy(a => a.AccountNumber)
            .ToListAsync(ct);

        var assignedIds = new HashSet<int>(await _context.UserBankAccountPermissionLegacyRecords
            .AsNoTracking()
            .Where(p => p.CompanyId == companyId && p.UserLogin == normalizedUser)
            .Select(p => p.CorporateBankAccountId)
            .ToListAsync(ct));

        IEnumerable<CorporateBankAccount> filtered = accounts;
        if (!string.IsNullOrWhiteSpace(filter))
        {
            var term = filter.Trim().ToUpperInvariant();
            filtered = filtered.Where(a =>
                a.AccountNumber.ToUpperInvariant().Contains(term) ||
                a.BankName.ToUpperInvariant().Contains(term) ||
                a.Currency.ToUpperInvariant().Contains(term));
        }

        var filteredList = filtered.ToList();
        var universe = filteredList.Where(a => !assignedIds.Contains(a.Id))
            .Select(a => new UserBankAccountItemLegacyDto(a.Id, a.AccountNumber, a.BankName, a.Currency, a.IsActive, false))
            .ToList();
        var assigned = filteredList.Where(a => assignedIds.Contains(a.Id))
            .Select(a => new UserBankAccountItemLegacyDto(a.Id, a.AccountNumber, a.BankName, a.Currency, a.IsActive, true))
            .ToList();

        return new UserBankAccountPermissionSummaryLegacyDto(normalizedUser, universe, assigned);
    }
}
