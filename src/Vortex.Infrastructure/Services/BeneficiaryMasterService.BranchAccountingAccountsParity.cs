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

public partial class BeneficiaryMasterService
{
    public async Task<Result<IReadOnlyList<BeneficiaryBranchAccountingAccountLegacyDto>>> ListBranchAccountingAccountsLegacyAsync(
        int companyId,
        int branchId,
        CancellationToken cancellationToken = default)
    {
        if (companyId <= 0)
            return Result<IReadOnlyList<BeneficiaryBranchAccountingAccountLegacyDto>>.Failure("Empresa requerida.");
        if (branchId <= 0)
            return Result<IReadOnlyList<BeneficiaryBranchAccountingAccountLegacyDto>>.Failure("Sucursal requerida.");

        var map = await BuildBranchAccountingDtosAsync(companyId, new List<int> { branchId }, cancellationToken);
        var list = map.TryGetValue(branchId, out var items)
            ? items
            : Array.Empty<BeneficiaryBranchAccountingAccountLegacyDto>();
        return Result<IReadOnlyList<BeneficiaryBranchAccountingAccountLegacyDto>>.Success(list);
    }

    public async Task<Result<BeneficiaryBranchAccountingAccountLegacyDto>> GetBranchAccountingAccountLegacyByIdAsync(
        int companyId,
        int id,
        CancellationToken cancellationToken = default)
    {
        if (companyId <= 0)
            return Result<BeneficiaryBranchAccountingAccountLegacyDto>.Failure("Empresa requerida.");

        var row = await (from m in _dbContext.BeneficiaryBranchAccountingAccounts.AsNoTracking()
                         join a in _dbContext.AccountingAccounts.AsNoTracking() on m.AccountingAccountId equals a.Id
                         where m.CompanyId == companyId && m.Id == id && !m.IsDeleted
                         select new { m, a.AccountNumber, a.AccountName })
            .FirstOrDefaultAsync(cancellationToken);

        return row is null
            ? Result<BeneficiaryBranchAccountingAccountLegacyDto>.Failure("Cuenta contable de sucursal no encontrada.")
            : Result<BeneficiaryBranchAccountingAccountLegacyDto>.Success(MapBranchAccountingDto(row.m, row.AccountNumber, row.AccountName));
    }

    public async Task<Result<SaveBeneficiaryBranchAccountingAccountResultDto>> SaveBranchAccountingAccountLegacyAsync(
        int companyId,
        SaveBeneficiaryBranchAccountingAccountLegacyRequest request,
        string user,
        CancellationToken cancellationToken = default)
    {
        if (companyId <= 0)
            return Result<SaveBeneficiaryBranchAccountingAccountResultDto>.Failure("Empresa requerida.");
        if (string.IsNullOrWhiteSpace(request.Currency) || request.Currency.Trim() == "-1")
            return Result<SaveBeneficiaryBranchAccountingAccountResultDto>.Failure("Favor de seleccionar una Moneda.");

        var currency = request.Currency.Trim().ToUpperInvariant();

        var branch = await _dbContext.BeneficiaryBranches
            .AsNoTracking()
            .FirstOrDefaultAsync(br => br.CompanyId == companyId && br.Id == request.BeneficiaryBranchId && !br.IsDeleted, cancellationToken);
        if (branch is null)
            return Result<SaveBeneficiaryBranchAccountingAccountResultDto>.Failure("Sucursal de beneficiario no encontrada.");

        var account = await _dbContext.AccountingAccounts
            .AsNoTracking()
            .FirstOrDefaultAsync(a => a.CompanyId == companyId && a.Id == request.AccountingAccountId, cancellationToken);
        if (account is null)
            return Result<SaveBeneficiaryBranchAccountingAccountResultDto>.Failure("Cuenta contable no encontrada.");

        var accountType = await _dbContext.AccountingAccountCatalogTypeItems
            .AsNoTracking()
            .FirstOrDefaultAsync(t => t.Id == request.AccountTypeId && !t.IsDeleted, cancellationToken);
        var accountTypeName = !string.IsNullOrWhiteSpace(request.AccountTypeName)
            ? request.AccountTypeName.Trim().ToUpperInvariant()
            : (accountType?.Name ?? $"TIPO-{request.AccountTypeId}");

        var currentId = request.Id ?? 0;
        var duplicateExists = await _dbContext.BeneficiaryBranchAccountingAccounts
            .AnyAsync(m =>
                m.CompanyId == companyId &&
                !m.IsDeleted &&
                m.BeneficiaryBranchId == request.BeneficiaryBranchId &&
                m.AccountTypeId == request.AccountTypeId &&
                m.Currency == currency &&
                m.Id != currentId, cancellationToken);

        if (duplicateExists)
            return Result<SaveBeneficiaryBranchAccountingAccountResultDto>.Failure("Cuenta Existente", "-2");

        var actor = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        var now = DateTime.UtcNow;
        BeneficiaryBranchAccountingAccount? entity;
        int actionResult;
        string message;

        if (currentId > 0)
        {
            entity = await _dbContext.BeneficiaryBranchAccountingAccounts
                .FirstOrDefaultAsync(m => m.CompanyId == companyId && m.Id == currentId && !m.IsDeleted, cancellationToken);
            if (entity is null)
                return Result<SaveBeneficiaryBranchAccountingAccountResultDto>.Failure("Cuenta contable de sucursal no encontrada.");

            entity.AccountingAccountId = account.Id;
            entity.AccountTypeId = request.AccountTypeId;
            entity.AccountTypeName = accountTypeName;
            entity.Currency = currency;
            entity.UpdatedAtUtc = now;
            entity.UpdatedBy = actor;
            actionResult = 2;
            message = "Cuenta Actualizada Exitosamente";
        }
        else
        {
            entity = new BeneficiaryBranchAccountingAccount
            {
                CompanyId = companyId,
                BeneficiaryBranchId = branch.Id,
                AccountingAccountId = account.Id,
                AccountTypeId = request.AccountTypeId,
                AccountTypeName = accountTypeName,
                Currency = currency,
                Status = "ACTIVO",
                CreatedAtUtc = now,
                CreatedBy = actor
            };
            _dbContext.BeneficiaryBranchAccountingAccounts.Add(entity);
            actionResult = 3;
            message = "Cuenta Guardada Exitosamente";
        }

        await _dbContext.SaveChangesAsync(cancellationToken);

        var dto = MapBranchAccountingDto(entity, account.AccountNumber, account.AccountName);
        return Result<SaveBeneficiaryBranchAccountingAccountResultDto>.Success(
            new SaveBeneficiaryBranchAccountingAccountResultDto(actionResult, message, dto));
    }

    public async Task<Result<string>> DeleteBranchAccountingAccountLegacyAsync(
        int companyId,
        int id,
        string user,
        CancellationToken cancellationToken = default)
    {
        if (companyId <= 0)
            return Result<string>.Failure("Empresa requerida.");

        var entity = await _dbContext.BeneficiaryBranchAccountingAccounts
            .FirstOrDefaultAsync(m => m.CompanyId == companyId && m.Id == id && !m.IsDeleted, cancellationToken);
        if (entity is null)
            return Result<string>.Failure("Cuenta contable de sucursal no encontrada.");

        var actor = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        var now = DateTime.UtcNow;
        entity.IsDeleted = true;
        entity.Status = "CANCELADO";
        entity.DeletedAtUtc = now;
        entity.DeletedBy = actor;
        entity.UpdatedAtUtc = now;
        entity.UpdatedBy = actor;

        await _dbContext.SaveChangesAsync(cancellationToken);
        return Result<string>.Success("Cuenta Eliminada Exitosamente");
    }

    private async Task<Dictionary<int, IReadOnlyList<BeneficiaryBranchAccountingAccountLegacyDto>>> BuildBranchAccountingDtosAsync(
        int companyId,
        List<int> branchIds,
        CancellationToken cancellationToken)
    {
        if (branchIds.Count == 0)
            return new Dictionary<int, IReadOnlyList<BeneficiaryBranchAccountingAccountLegacyDto>>();

        var rows = await (from m in _dbContext.BeneficiaryBranchAccountingAccounts.AsNoTracking()
                          join a in _dbContext.AccountingAccounts.AsNoTracking() on m.AccountingAccountId equals a.Id
                          where m.CompanyId == companyId && !m.IsDeleted && branchIds.Contains(m.BeneficiaryBranchId)
                          orderby m.Id descending
                          select new { m, a.AccountNumber, a.AccountName })
            .ToListAsync(cancellationToken);

        return rows
            .GroupBy(x => x.m.BeneficiaryBranchId)
            .ToDictionary(
                g => g.Key,
                g => (IReadOnlyList<BeneficiaryBranchAccountingAccountLegacyDto>)g
                    .Select(x => MapBranchAccountingDto(x.m, x.AccountNumber, x.AccountName))
                    .ToList());
    }

    private static BeneficiaryBranchAccountingAccountLegacyDto MapBranchAccountingDto(
        BeneficiaryBranchAccountingAccount m,
        string accountNumber,
        string accountName) => new(
        m.Id,
        m.CompanyId,
        m.BeneficiaryBranchId,
        m.AccountingAccountId,
        accountNumber,
        accountName,
        m.AccountTypeId,
        m.AccountTypeName,
        m.Currency,
        m.Status);
}
