using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Features.ElectronicAccounting.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class ElectronicAccountingService
{
    private static readonly Regex LegacyAccountDigitsDashRegex = new(@"^[0-9-]+$", RegexOptions.Compiled);

    public async Task<Result<AccountingAccountLegacyCatalogsDto>> RefreshAndGetAccountCatalogTypesAsync(
        int companyId,
        CancellationToken ct = default)
    {
        if (companyId <= 0) return Result<AccountingAccountLegacyCatalogsDto>.Failure("Empresa requerida.");
        await EnsureDefaultAccountCatalogTypesAsync(companyId, ct);

        var items = await _context.AccountingAccountCatalogTypeItems
            .AsNoTracking()
            .Where(x => (x.CompanyId == companyId || x.CompanyId == 0) && !x.IsDeleted && x.Status == "ACTIVO")
            .OrderBy(x => x.CatalogGroup)
            .ThenBy(x => x.SortOrder)
            .ThenBy(x => x.Name)
            .Select(x => new AccountingAccountCatalogOptionDto(x.Id, x.CatalogGroup, x.Code, x.Name, x.ParentTypeCode))
            .ToListAsync(ct);

        return Result<AccountingAccountLegacyCatalogsDto>.Success(new AccountingAccountLegacyCatalogsDto(
            items.Where(i => i.CatalogGroup == "TIPO").ToList(),
            items.Where(i => i.CatalogGroup == "SUBTIPO").ToList(),
            items.Where(i => i.CatalogGroup == "NIVEL").ToList(),
            items.Where(i => i.CatalogGroup == "NATURALEZA").ToList(),
            items.Where(i => i.CatalogGroup == "COSTOS").ToList()));
    }

    public async Task<Result<IReadOnlyList<AccountingAccountCatalogOptionDto>>> GetAccountCatalogTypesByGroupAsync(
        int companyId,
        string catalogGroup,
        CancellationToken ct = default)
    {
        if (companyId <= 0) return Result<IReadOnlyList<AccountingAccountCatalogOptionDto>>.Failure("Empresa requerida.");
        await EnsureDefaultAccountCatalogTypesAsync(companyId, ct);

        var group = string.IsNullOrWhiteSpace(catalogGroup) ? "TIPO" : catalogGroup.Trim().ToUpperInvariant();
        var items = await _context.AccountingAccountCatalogTypeItems
            .AsNoTracking()
            .Where(x => (x.CompanyId == companyId || x.CompanyId == 0) && x.CatalogGroup == group && !x.IsDeleted && x.Status == "ACTIVO")
            .OrderBy(x => x.SortOrder)
            .ThenBy(x => x.Name)
            .Select(x => new AccountingAccountCatalogOptionDto(x.Id, x.CatalogGroup, x.Code, x.Name, x.ParentTypeCode))
            .ToListAsync(ct);

        return Result<IReadOnlyList<AccountingAccountCatalogOptionDto>>.Success(items);
    }

    public async Task<Result<IReadOnlyList<AccountingAccountLegacyDto>>> SearchAccountingAccountsLegacyAsync(
        int companyId,
        int? id,
        string? accountNumber,
        string? parentAccountName,
        CancellationToken ct = default)
    {
        if (companyId <= 0) return Result<IReadOnlyList<AccountingAccountLegacyDto>>.Failure("Empresa requerida.");

        var query = from a in _context.AccountingAccounts.AsNoTracking()
                    join pa in _context.AccountingAccounts.AsNoTracking() on a.ParentAccountId equals pa.Id into pas
                    from pa in pas.DefaultIfEmpty()
                    join lp in _context.AccountingAccountLegacyProfiles.AsNoTracking() on a.Id equals lp.AccountingAccountId into lps
                    from lp in lps.DefaultIfEmpty()
                    where a.CompanyId == companyId && a.Status != "CANCELADA" && a.Status != "INACTIVA"
                    select new { a, pa, lp };

        if (id.HasValue && id.Value > 0)
            query = query.Where(x => x.a.Id == id.Value);

        if (!string.IsNullOrWhiteSpace(accountNumber))
        {
            var term = accountNumber.Trim();
            query = query.Where(x => x.a.AccountNumber.Contains(term));
        }

        if (!string.IsNullOrWhiteSpace(parentAccountName))
        {
            var pTerm = parentAccountName.Trim().ToUpperInvariant();
            query = query.Where(x => x.pa != null && x.pa.AccountName.ToUpper().Contains(pTerm));
        }

        var rows = await query.OrderBy(x => x.a.AccountNumber).ToListAsync(ct);
        var dtos = rows.Select(x => MapLegacyAccountDto(x.a, x.pa, x.lp, null, string.Empty)).ToList();
        return Result<IReadOnlyList<AccountingAccountLegacyDto>>.Success(dtos);
    }

    public async Task<Result<AccountingAccountLegacyDto>> GetAccountingAccountLegacyByIdOrCodeAsync(
        int companyId,
        int? id,
        string? accountNumber,
        CancellationToken ct = default)
    {
        if (companyId <= 0) return Result<AccountingAccountLegacyDto>.Failure("Empresa requerida.");

        var query = from a in _context.AccountingAccounts.AsNoTracking()
                    join pa in _context.AccountingAccounts.AsNoTracking() on a.ParentAccountId equals pa.Id into pas
                    from pa in pas.DefaultIfEmpty()
                    join lp in _context.AccountingAccountLegacyProfiles.AsNoTracking() on a.Id equals lp.AccountingAccountId into lps
                    from lp in lps.DefaultIfEmpty()
                    where a.CompanyId == companyId && a.Status != "CANCELADA" && a.Status != "INACTIVA"
                    select new { a, pa, lp };

        if (id.HasValue && id.Value > 0)
            query = query.Where(x => x.a.Id == id.Value);
        else if (!string.IsNullOrWhiteSpace(accountNumber))
            query = query.Where(x => x.a.AccountNumber == accountNumber.Trim());
        else
            return Result<AccountingAccountLegacyDto>.Failure(
                "No existe ninguna Cuenta Contable con el criterio que ingresó, por favor intente otro criterio o seleccione uno desde la pick.");

        var match = await query.FirstOrDefaultAsync(ct);
        if (match == null)
            return Result<AccountingAccountLegacyDto>.Failure(
                "No existe ninguna Cuenta Contable con el criterio que ingresó, por favor intente otro criterio o seleccione uno desde la pick.");

        string? satName = null;
        if (match.a.SatGroupingCodeId.HasValue && match.a.SatGroupingCodeId.Value > 0)
        {
            satName = await _context.SatGroupingCodes
                .AsNoTracking()
                .Where(s => s.Id == match.a.SatGroupingCodeId.Value)
                .Select(s => s.Name)
                .FirstOrDefaultAsync(ct);
        }

        return Result<AccountingAccountLegacyDto>.Success(MapLegacyAccountDto(match.a, match.pa, match.lp, satName, string.Empty));
    }

    public async Task<Result<AccountingAccountLegacyDto>> SaveAccountingAccountLegacyAsync(
        int companyId,
        SaveAccountingAccountLegacyRequest request,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0) return Result<AccountingAccountLegacyDto>.Failure("Empresa requerida.");

        var validationError = ValidateLegacyAccountInputs(
            request.AccountType, request.AccountSubtype, request.Level, request.Nature, request.AccountName, request.AccountNumber);
        if (validationError != null)
            return Result<AccountingAccountLegacyDto>.Failure(validationError);

        var acctNum = request.AccountNumber.Trim();
        var acctName = request.AccountName.Trim().ToUpperInvariant();
        var actor = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();

        var duplicate = await _context.AccountingAccounts
            .AnyAsync(a => a.CompanyId == companyId && a.AccountNumber == acctNum && a.Id != request.Id && a.Status != "CANCELADA", ct);
        if (duplicate)
            return Result<AccountingAccountLegacyDto>.Failure(
                "¡La cuenta ya existe en la base de datos, por favor verifique los datos e intentelo de nuevo!.");

        AccountingAccount? entity = request.Id > 0
            ? await _context.AccountingAccounts.FirstOrDefaultAsync(a => a.Id == request.Id && a.CompanyId == companyId, ct)
            : null;
        if (request.Id > 0 && entity == null)
            return Result<AccountingAccountLegacyDto>.Failure("¡No se pudo guardar la cuenta, por favor contacte a soporte!.");

        if (entity == null)
        {
            entity = new AccountingAccount
            {
                CompanyId = companyId,
                CurrentBalance = 0m,
                Status = "ACTIVA",
                CreatedBy = actor,
                CreatedAtUtc = DateTime.UtcNow
            };
            _context.AccountingAccounts.Add(entity);
        }

        entity.ParentAccountId = request.ParentAccountId.HasValue && request.ParentAccountId.Value > 0 ? request.ParentAccountId.Value : null;
        entity.AccountNumber = acctNum;
        entity.AccountName = acctName;
        entity.AccountType = request.AccountType.Trim().ToUpperInvariant();
        entity.AccountSubtype = request.AccountSubtype.Trim().ToUpperInvariant();
        entity.Level = request.Level;
        entity.Nature = request.Nature.Trim().ToUpperInvariant();
        entity.IsAffectable = request.IsAffectable;
        entity.SatGroupingCodeId = request.SatGroupingCodeId.HasValue && request.SatGroupingCodeId.Value > 0 ? request.SatGroupingCodeId.Value : null;
        entity.SatGroupingCode = request.SatGroupingCode?.Trim() ?? string.Empty;
        entity.Currency = string.IsNullOrWhiteSpace(request.Currency) ? "MXN" : request.Currency.Trim().ToUpperInvariant();
        entity.Status = "ACTIVA";
        entity.UpdatedBy = actor;
        entity.UpdatedAtUtc = DateTime.UtcNow;

        await _context.SaveChangesAsync(ct);

        var profile = await UpsertAccountLegacyProfileAsync(
            companyId, entity.Id, request.CostCenterCategory, request.ShowCancellation,
            request.IncludeInAccountingTrialBalance, request.IncludeInFiscalTrialBalance, actor, ct);

        return await BuildSingleAccountResultAsync(companyId, entity.Id, profile, "¡Cuenta registrada Correctamente!.", ct);
    }

    public async Task<Result<AccountingAccountMassUpdateResultDto>> MassUpdateAccountingAccountsLegacyAsync(
        int companyId,
        AccountingAccountMassUpdateRequest request,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0) return Result<AccountingAccountMassUpdateResultDto>.Failure("Empresa requerida.");
        if (request.Rows == null || request.Rows.Count == 0)
            return Result<AccountingAccountMassUpdateResultDto>.Failure("No fue posible actualizar las cuentas.");

        var actor = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        int updated = 0;

        foreach (var row in request.Rows)
        {
            var err = ValidateLegacyAccountInputs(row.AccountType, row.AccountSubtype, row.Level, row.Nature, row.AccountName, row.AccountNumber);
            if (err != null)
                return Result<AccountingAccountMassUpdateResultDto>.Failure(err);

            var entity = await _context.AccountingAccounts.FirstOrDefaultAsync(a => a.Id == row.Id && a.CompanyId == companyId, ct);
            if (entity == null) continue;

            var acctNum = row.AccountNumber.Trim();
            var dup = await _context.AccountingAccounts.AnyAsync(
                a => a.CompanyId == companyId && a.AccountNumber == acctNum && a.Id != entity.Id && a.Status != "CANCELADA", ct);
            if (dup)
                return Result<AccountingAccountMassUpdateResultDto>.Failure(
                    "¡La cuenta ya existe en la base de datos, por favor verifique los datos e intentelo de nuevo!.");

            entity.AccountNumber = acctNum;
            entity.AccountName = row.AccountName.Trim().ToUpperInvariant();
            entity.AccountType = row.AccountType.Trim().ToUpperInvariant();
            entity.AccountSubtype = row.AccountSubtype.Trim().ToUpperInvariant();
            entity.Level = row.Level;
            entity.Nature = row.Nature.Trim().ToUpperInvariant();
            entity.IsAffectable = row.IsAffectable;
            entity.UpdatedBy = actor;
            entity.UpdatedAtUtc = DateTime.UtcNow;
            updated++;
        }

        if (updated == 0)
            return Result<AccountingAccountMassUpdateResultDto>.Failure("No fue posible actualizar las cuentas.");

        await _context.SaveChangesAsync(ct);
        return Result<AccountingAccountMassUpdateResultDto>.Success(
            new AccountingAccountMassUpdateResultDto(updated, $"Se actualizaron {updated} cuentas."));
    }

    public async Task<Result<string>> DeleteAccountingAccountLegacyAsync(
        int companyId,
        int id,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0) return Result<string>.Failure("Empresa requerida.");
        var actor = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();

        var entity = await _context.AccountingAccounts.FirstOrDefaultAsync(a => a.Id == id && a.CompanyId == companyId, ct);
        if (entity == null)
            return Result<string>.Failure("No se ha podido eliminar la cuenta, por favor contacte a soporte.");

        var hasChildren = await _context.AccountingAccounts.AnyAsync(
            a => a.CompanyId == companyId && a.ParentAccountId == id && a.Status != "CANCELADA", ct);
        if (hasChildren)
            return Result<string>.Failure("No se puede eliminar la cuenta porque tiene subcuentas asociadas.");

        var usedInVoucher = await _context.JournalVoucherItems.AnyAsync(i => i.AccountId == id, ct);
        if (usedInVoucher)
            return Result<string>.Failure("No se puede eliminar la cuenta porque tiene movimientos en pólizas contables.");

        entity.Status = "CANCELADA";
        entity.UpdatedBy = actor;
        entity.UpdatedAtUtc = DateTime.UtcNow;

        var lp = await _context.AccountingAccountLegacyProfiles
            .FirstOrDefaultAsync(p => p.CompanyId == companyId && p.AccountingAccountId == id && !p.IsDeleted, ct);
        if (lp != null)
        {
            lp.IsDeleted = true;
            lp.Status = "CANCELADA";
            lp.DeletedBy = actor;
            lp.DeletedAtUtc = DateTime.UtcNow;
        }

        await _context.SaveChangesAsync(ct);
        return Result<string>.Success("Se ha eliminado la cuenta.");
    }

    private static string? ValidateLegacyAccountInputs(
        string? type, string? subtype, int level, string? nature, string? name, string? number)
    {
        if (IsUnselected(type)) return "Por favor seleccione un Tipo";
        if (IsUnselected(subtype)) return "Por favor seleccione un Sub-Tipo";
        if (level <= 0) return "Por favor seleccione un Nivel";
        if (IsUnselected(nature)) return "Por favor seleccione Naturaleza";
        if (string.IsNullOrWhiteSpace(name)) return "Por favor ingrese un Nombre";
        var raw = number?.Trim() ?? string.Empty;
        if (!LegacyAccountDigitsDashRegex.IsMatch(raw))
            return "Por favor, ingrese una cuenta válida. Solo son permitidos los números del 0-9 y guion medio(-)";
        if (!long.TryParse(raw.Replace("-", string.Empty), out var numeric) || numeric <= 0)
            return "Por favor ingrese una Cuenta válida.";
        return null;
    }

    private static bool IsUnselected(string? value) =>
        string.IsNullOrWhiteSpace(value) || value.Trim() == "0" || value.Trim().StartsWith("SELECCIONE", StringComparison.OrdinalIgnoreCase);

    private async Task<AccountingAccountLegacyProfile> UpsertAccountLegacyProfileAsync(
        int companyId, int accountId, string? costCategory, string? showCancellation,
        bool contable, bool fiscal, string actor, CancellationToken ct)
    {
        var lp = await _context.AccountingAccountLegacyProfiles
            .FirstOrDefaultAsync(p => p.CompanyId == companyId && p.AccountingAccountId == accountId && !p.IsDeleted, ct);
        if (lp == null)
        {
            lp = new AccountingAccountLegacyProfile { CompanyId = companyId, AccountingAccountId = accountId, CreatedBy = actor };
            _context.AccountingAccountLegacyProfiles.Add(lp);
        }

        lp.CostCenterCategory = costCategory?.Trim();
        lp.ShowCancellation = string.IsNullOrWhiteSpace(showCancellation) ? "NO" : showCancellation.Trim().ToUpperInvariant();
        lp.IncludeInAccountingTrialBalance = contable;
        lp.IncludeInFiscalTrialBalance = fiscal;
        lp.IsInlineEditable = true;
        lp.Status = "ACTIVO";
        lp.UpdatedBy = actor;
        lp.UpdatedAtUtc = DateTime.UtcNow;
        await _context.SaveChangesAsync(ct);
        return lp;
    }

    private async Task<Result<AccountingAccountLegacyDto>> BuildSingleAccountResultAsync(
        int companyId, int accountId, AccountingAccountLegacyProfile lp, string message, CancellationToken ct)
    {
        var a = await _context.AccountingAccounts.AsNoTracking().FirstAsync(x => x.Id == accountId && x.CompanyId == companyId, ct);
        var pa = a.ParentAccountId.HasValue
            ? await _context.AccountingAccounts.AsNoTracking().FirstOrDefaultAsync(x => x.Id == a.ParentAccountId.Value, ct)
            : null;
        return Result<AccountingAccountLegacyDto>.Success(MapLegacyAccountDto(a, pa, lp, null, message));
    }

    private async Task EnsureDefaultAccountCatalogTypesAsync(int companyId, CancellationToken ct)
    {
        var exists = await _context.AccountingAccountCatalogTypeItems
            .AnyAsync(x => (x.CompanyId == companyId || x.CompanyId == 0) && !x.IsDeleted, ct);
        if (exists) return;

        _context.AccountingAccountCatalogTypeItems.AddRange(
            new AccountingAccountCatalogTypeItem { CompanyId = 0, CatalogGroup = "TIPO", Code = "ACTIVO", Name = "ACTIVO", SortOrder = 1 },
            new AccountingAccountCatalogTypeItem { CompanyId = 0, CatalogGroup = "TIPO", Code = "PASIVO", Name = "PASIVO", SortOrder = 2 },
            new AccountingAccountCatalogTypeItem { CompanyId = 0, CatalogGroup = "TIPO", Code = "CAPITAL", Name = "CAPITAL", SortOrder = 3 },
            new AccountingAccountCatalogTypeItem { CompanyId = 0, CatalogGroup = "TIPO", Code = "RESULTADOS", Name = "RESULTADOS", SortOrder = 4 },
            new AccountingAccountCatalogTypeItem { CompanyId = 0, CatalogGroup = "SUBTIPO", Code = "CIRCULANTE", Name = "CIRCULANTE", ParentTypeCode = "ACTIVO", SortOrder = 1 },
            new AccountingAccountCatalogTypeItem { CompanyId = 0, CatalogGroup = "SUBTIPO", Code = "CORTO_PLAZO", Name = "CORTO_PLAZO", ParentTypeCode = "PASIVO", SortOrder = 2 },
            new AccountingAccountCatalogTypeItem { CompanyId = 0, CatalogGroup = "NIVEL", Code = "1", Name = "1", SortOrder = 1 },
            new AccountingAccountCatalogTypeItem { CompanyId = 0, CatalogGroup = "NIVEL", Code = "2", Name = "2", SortOrder = 2 },
            new AccountingAccountCatalogTypeItem { CompanyId = 0, CatalogGroup = "NIVEL", Code = "3", Name = "3", SortOrder = 3 },
            new AccountingAccountCatalogTypeItem { CompanyId = 0, CatalogGroup = "NATURALEZA", Code = "DEUDORA", Name = "DEUDORA", SortOrder = 1 },
            new AccountingAccountCatalogTypeItem { CompanyId = 0, CatalogGroup = "NATURALEZA", Code = "ACREEDORA", Name = "ACREEDORA", SortOrder = 2 },
            new AccountingAccountCatalogTypeItem { CompanyId = 0, CatalogGroup = "COSTOS", Code = "GENERAL", Name = "GENERAL", SortOrder = 1 }
        );
        await _context.SaveChangesAsync(ct);
    }

    private static AccountingAccountLegacyDto MapLegacyAccountDto(
        AccountingAccount a, AccountingAccount? parent, AccountingAccountLegacyProfile? lp, string? satName, string message) => new(
        a.Id, a.CompanyId, a.ParentAccountId, parent?.AccountNumber, parent?.AccountName,
        a.AccountNumber, a.AccountName, a.AccountType, a.AccountSubtype, a.Level, a.Nature,
        lp?.CostCenterCategory, a.IsAffectable, lp?.ShowCancellation ?? "NO",
        a.SatGroupingCodeId, a.SatGroupingCode, satName, a.Currency,
        lp?.IncludeInAccountingTrialBalance ?? true, lp?.IncludeInFiscalTrialBalance ?? false,
        lp?.IsInlineEditable ?? true, a.Status, message);
}
