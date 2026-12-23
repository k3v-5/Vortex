using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Features.Treasury.DTOs;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class TreasuryService
{
    private static readonly Regex DigitsOnlyRegex = new(@"^\d+$", RegexOptions.Compiled);

    private static readonly string[] LayoutCollisionCategories =
    [
        "ANTICIPOS GASTOS",
        "LIQUIDACIONES GASTOS EXTRAORDINARIOS",
        "PROVEEDOR",
        "CAJA CHICA"
    ];

    public async Task<Result<List<BankAccountLegacyDto>>> ListBankAccountsLegacyAsync(
        int companyId, CancellationToken cancellationToken = default)
    {
        var accounts = await _context.BankAccounts
            .Include(a => a.Accounting)
            .AsNoTracking()
            .Where(a => a.CompanyId == companyId && !a.IsDeleted)
            .OrderByDescending(a => a.Id)
            .ToListAsync(cancellationToken);

        var ids = accounts.Select(a => a.Id).ToList();
        var profiles = ids.Count == 0
            ? new Dictionary<int, BankAccountTreasuryProfile>()
            : await _context.BankAccountTreasuryProfiles
                .AsNoTracking()
                .Where(p => p.CompanyId == companyId && ids.Contains(p.BankAccountId) && !p.IsDeleted)
                .ToDictionaryAsync(p => p.BankAccountId, cancellationToken);

        var linksByAccount = ids.Count == 0
            ? new Dictionary<int, List<BankAccountTreasuryLayoutLink>>()
            : (await _context.BankAccountTreasuryLayoutLinks
                .AsNoTracking()
                .Where(l => l.CompanyId == companyId && ids.Contains(l.BankAccountId) && !l.IsDeleted)
                .ToListAsync(cancellationToken))
                .GroupBy(l => l.BankAccountId)
                .ToDictionary(g => g.Key, g => g.ToList());

        var dtos = accounts.Select(a =>
        {
            profiles.TryGetValue(a.Id, out var profile);
            linksByAccount.TryGetValue(a.Id, out var links);
            return MapToBankAccountLegacyDto(a, profile, links ?? [], string.Empty);
        }).ToList();

        return Result<List<BankAccountLegacyDto>>.Success(dtos);
    }

    public async Task<Result<BankAccountLegacyDto>> GetBankAccountByIdLegacyAsync(
        int companyId, int id, CancellationToken cancellationToken = default)
    {
        var account = await _context.BankAccounts
            .Include(a => a.Accounting)
            .AsNoTracking()
            .FirstOrDefaultAsync(a => a.CompanyId == companyId && a.Id == id && !a.IsDeleted, cancellationToken);

        if (account == null)
            return Result<BankAccountLegacyDto>.Failure("El registro no puede ser modificado, intente más tarde o llame a soporte por favor");

        var profile = await _context.BankAccountTreasuryProfiles
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.CompanyId == companyId && p.BankAccountId == id && !p.IsDeleted, cancellationToken);

        var links = await _context.BankAccountTreasuryLayoutLinks
            .AsNoTracking()
            .Where(l => l.CompanyId == companyId && l.BankAccountId == id && !l.IsDeleted)
            .OrderBy(l => l.Id)
            .ToListAsync(cancellationToken);

        return Result<BankAccountLegacyDto>.Success(
            MapToBankAccountLegacyDto(account, profile, links, string.Empty));
    }

    public async Task<Result<BankAccountLegacyDto>> SaveBankAccountLegacyAsync(
        int companyId, SaveBankAccountLegacyRequest request, string user, CancellationToken cancellationToken = default)
    {
        var cuenta = request.Cuenta?.Trim() ?? string.Empty;
        var moneda = string.IsNullOrWhiteSpace(request.Moneda) ? "MXN" : request.Moneda.Trim().ToUpperInvariant();
        var layouts = (request.Layouts ?? [])
            .Where(l => !string.IsNullOrWhiteSpace(l.TipoLayout))
            .Select(l => new BankAccountLayoutSelectionDto(l.TipoLayout.Trim().ToUpperInvariant(), l.IdLayout))
            .ToList();

        if (request.Id == 0)
        {
            if (string.IsNullOrWhiteSpace(cuenta) || !DigitsOnlyRegex.IsMatch(cuenta))
                return Result<BankAccountLegacyDto>.Failure("La cuenta bancaria solo debe contener números.");

            var generatesPolicies = await _policyProvider.IsRuleActiveAsync(
                companyId, "GENERA.POLIZAS.POR.BANCO.GASTOSYANTICIPOS", cancellationToken);
            if (generatesPolicies && !request.NoGeneraPolizaEnDepositoCliente)
            {
                if (string.IsNullOrWhiteSpace(request.CuentaContable))
                    return Result<BankAccountLegacyDto>.Failure("Cuenta contable es requerida.");
                if (moneda == "DOLARES" && string.IsNullOrWhiteSpace(request.CuentaContableComplementaria))
                    return Result<BankAccountLegacyDto>.Failure("Cuenta complementaria es requerida.");
            }

            var layoutError = await ValidateRepeatedAccountLayoutsAsync(companyId, cuenta, layouts, cancellationToken);
            if (layoutError != null)
                return Result<BankAccountLegacyDto>.Failure(layoutError);
        }

        DateTime? initialBalanceDateUtc = null;
        if (!string.IsNullOrWhiteSpace(request.FechaInicial) &&
            TryParseBankAccountDate(request.FechaInicial, out var parsedInitialDate))
        {
            initialBalanceDateUtc = parsedInitialDate;
        }

        var actor = !string.IsNullOrWhiteSpace(request.User)
            ? request.User.Trim()
            : (!string.IsNullOrWhiteSpace(user) ? user.Trim() : "SYSTEM");

        BankAccount? account;
        BankAccountTreasuryProfile? profile;

        if (request.Id > 0)
        {
            account = await _context.BankAccounts
                .Include(a => a.Accounting)
                .FirstOrDefaultAsync(a => a.CompanyId == companyId && a.Id == request.Id && !a.IsDeleted, cancellationToken);
            if (account == null)
                return Result<BankAccountLegacyDto>.Failure("El registro no fue actualizado! intente mas tarde o llame a soporte por favor.");

            profile = await _context.BankAccountTreasuryProfiles
                .FirstOrDefaultAsync(p => p.CompanyId == companyId && p.BankAccountId == account.Id && !p.IsDeleted, cancellationToken);
            if (profile == null)
            {
                profile = new BankAccountTreasuryProfile
                {
                    CompanyId = companyId,
                    BankAccountId = account.Id,
                    CreatedBy = actor,
                    CreatedAtUtc = DateTime.UtcNow
                };
                _context.BankAccountTreasuryProfiles.Add(profile);
            }
        }
        else
        {
            account = new BankAccount
            {
                CompanyId = companyId,
                CurrentBalance = request.SaldoInicialCuenta,
                CreatedBy = actor,
                CreatedAtUtc = DateTime.UtcNow,
                Accounting = new BankAccountAccounting()
            };
            _context.BankAccounts.Add(account);
            await _context.SaveChangesAsync(cancellationToken);

            profile = new BankAccountTreasuryProfile
            {
                CompanyId = companyId,
                BankAccountId = account.Id,
                CreatedBy = actor,
                CreatedAtUtc = DateTime.UtcNow
            };
            _context.BankAccountTreasuryProfiles.Add(profile);
        }

        ApplyBankAccountLegacyValues(account, profile, request, cuenta, moneda, initialBalanceDateUtc, actor);

        var oldLinks = await _context.BankAccountTreasuryLayoutLinks
            .Where(l => l.CompanyId == companyId && l.BankAccountId == account.Id && !l.IsDeleted)
            .ToListAsync(cancellationToken);
        _context.BankAccountTreasuryLayoutLinks.RemoveRange(oldLinks);

        var newLinks = layouts
            .Where(l => l.IdLayout > 0)
            .Select(l => new BankAccountTreasuryLayoutLink
            {
                CompanyId = companyId,
                BankAccountId = account.Id,
                LayoutType = l.TipoLayout,
                LayoutId = l.IdLayout,
                Status = "ACTIVO",
                CreatedBy = actor,
                CreatedAtUtc = DateTime.UtcNow
            })
            .ToList();
        if (newLinks.Count > 0)
            _context.BankAccountTreasuryLayoutLinks.AddRange(newLinks);

        await _context.SaveChangesAsync(cancellationToken);

        return Result<BankAccountLegacyDto>.Success(
            MapToBankAccountLegacyDto(account, profile, newLinks, $"El registro {account.Id} fue actualizado!."));
    }

    public async Task<Result<string>> DeleteBankAccountLegacyAsync(
        int companyId, int id, string user, CancellationToken cancellationToken = default)
    {
        var account = await _context.BankAccounts
            .FirstOrDefaultAsync(a => a.CompanyId == companyId && a.Id == id && !a.IsDeleted, cancellationToken);
        if (account == null)
            return Result<string>.Failure("Cuenta bancaria no encontrada.");

        var hasMovements = await _context.BankMovements
            .AsNoTracking()
            .AnyAsync(m => m.CompanyId == companyId && m.BankAccountId == id && !m.IsDeleted, cancellationToken);
        if (hasMovements)
            return Result<string>.Failure("No es posible eliminar la cuenta ya que se encuentra relacionada a un movimiento bancario");

        var now = DateTime.UtcNow;
        var actor = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();

        account.IsDeleted = true;
        account.IsActive = false;
        account.DeletedAtUtc = now;
        account.DeletedBy = actor;

        var profile = await _context.BankAccountTreasuryProfiles
            .FirstOrDefaultAsync(p => p.CompanyId == companyId && p.BankAccountId == id && !p.IsDeleted, cancellationToken);
        if (profile != null)
        {
            profile.IsDeleted = true;
            profile.DeletedAtUtc = now;
            profile.DeletedBy = actor;
            profile.Status = "BAJA";
        }

        var links = await _context.BankAccountTreasuryLayoutLinks
            .Where(l => l.CompanyId == companyId && l.BankAccountId == id && !l.IsDeleted)
            .ToListAsync(cancellationToken);
        foreach (var l in links)
        {
            l.IsDeleted = true;
            l.DeletedAtUtc = now;
            l.DeletedBy = actor;
            l.Status = "BAJA";
        }

        await _context.SaveChangesAsync(cancellationToken);
        return Result<string>.Success("El registro fue eliminado!.");
    }

    private async Task<string?> ValidateRepeatedAccountLayoutsAsync(
        int companyId, string cuenta, List<BankAccountLayoutSelectionDto> requestedLayouts, CancellationToken ct)
    {
        var existingAccountIds = await _context.BankAccounts
            .AsNoTracking()
            .Where(a => a.CompanyId == companyId && !a.IsDeleted && a.AccountNumber == cuenta)
            .Select(a => a.Id)
            .ToListAsync(ct);

        if (existingAccountIds.Count == 0)
            return null;

        var existingLinks = await _context.BankAccountTreasuryLayoutLinks
            .AsNoTracking()
            .Where(l => l.CompanyId == companyId && existingAccountIds.Contains(l.BankAccountId) && !l.IsDeleted)
            .ToListAsync(ct);

        if (existingLinks.Count == 0)
            return "No puede repetir la cuenta si no ha configurado un layout en la registrada previamente.";

        foreach (var category in LayoutCollisionCategories)
        {
            var prevForCategory = existingLinks
                .Where(l => l.LayoutType.Equals(category, StringComparison.OrdinalIgnoreCase))
                .ToList();
            if (prevForCategory.Count == 0)
                continue;

            var reqForCategory = requestedLayouts
                .FirstOrDefault(l => l.TipoLayout.Equals(category, StringComparison.OrdinalIgnoreCase));
            var reqId = reqForCategory?.IdLayout ?? 0;

            if (reqId == 0 || prevForCategory.Any(p => p.LayoutId == reqId))
                return "Para registrar la cuenta debe elegir un layot diferente al anterior";
        }

        foreach (var req in requestedLayouts.Where(r => r.IdLayout > 0))
        {
            if (existingLinks.Any(e => e.LayoutType.Equals(req.TipoLayout, StringComparison.OrdinalIgnoreCase) && e.LayoutId == req.IdLayout))
                return "Para registrar la cuenta debe elegir un layot diferente al anterior";
        }

        return null;
    }

    private static void ApplyBankAccountLegacyValues(
        BankAccount account, BankAccountTreasuryProfile profile, SaveBankAccountLegacyRequest request,
        string cuenta, string moneda, DateTime? initialBalanceDateUtc, string actor)
    {
        var status = string.IsNullOrWhiteSpace(request.Estatus) ? "ACTIVO" : request.Estatus.Trim().ToUpperInvariant();

        account.BankName = string.IsNullOrWhiteSpace(request.BankName) ? (request.IdBanco?.ToString(CultureInfo.InvariantCulture) ?? "BANCO") : request.BankName.Trim().ToUpperInvariant();
        account.AccountNumber = cuenta;
        account.Clabe = request.Clabe?.Trim() ?? string.Empty;
        account.Currency = moneda;
        account.Alias = request.Alias?.Trim() ?? string.Empty;
        account.AccountType = string.IsNullOrWhiteSpace(request.TipoCuenta) ? "CHEQUES" : request.TipoCuenta.Trim().ToUpperInvariant();
        account.IsActive = status != "INACTIVO" && status != "BAJA";
        account.UpdatedBy = actor;
        account.UpdatedAtUtc = DateTime.UtcNow;

        account.Accounting ??= new BankAccountAccounting { BankAccountId = account.Id };
        account.Accounting.AccountingAccountCode = request.CuentaContable?.Trim() ?? string.Empty;
        account.Accounting.ComplementaryAccountCode = request.CuentaContableComplementaria?.Trim() ?? string.Empty;
        account.Accounting.FormatCheckNumber = request.IdFormatoChequeBanco?.ToString(CultureInfo.InvariantCulture) ?? "FORMATO-STD";
        account.Accounting.AllowDirectPayments = request.PagosDirectos;
        account.Accounting.AllowDriverAdvances = request.VerTesoreriaAnticipos;
        account.Accounting.AllowSettlementPayments = request.Liquidaciones;

        profile.BankCatalogId = request.IdBanco;
        profile.BankContactName = request.ContactoBanco?.Trim() ?? string.Empty;
        profile.ContactPhone = request.TelContacto?.Trim() ?? string.Empty;
        profile.NextelContact = request.NextelContacto?.Trim() ?? string.Empty;
        profile.Comment = request.Comentario?.Trim() ?? string.Empty;
        profile.MobileAlias = request.AliasMovil?.Trim() ?? string.Empty;
        profile.ShowOnMobile = request.MostrarMovil;
        profile.InitialBalanceDateUtc = initialBalanceDateUtc;
        profile.CheckFormatId = request.IdFormatoChequeBanco;
        profile.PolicyGenerationMode = request.FormaDeGeneraPoliza;
        profile.SkipClientDepositPolicy = request.NoGeneraPolizaEnDepositoCliente;
        profile.ShowAdvancesAndExpenses = request.VerTesoreriaAnticipos;
        profile.ShowSettlements = request.Liquidaciones;
        profile.ShowLashing = request.Amarradores;
        profile.ShowTrainingSchool = request.Escuelita;
        profile.ShowPerDiem = request.Viaticos;
        profile.ShowPettyCash = request.CajaChica;
        profile.ShowSuppliers = request.Proveedor;
        profile.ShowDirectPayments = request.PagosDirectos;
        profile.ShowFiscalPayroll = request.NominaFiscal;
        profile.ShowNonFiscalPayroll = request.NominaNoFiscal;
        profile.ShowSeverancePayroll = request.NominaFiniquito;
        profile.Status = status;
        profile.UpdatedBy = actor;
        profile.UpdatedAtUtc = DateTime.UtcNow;
    }

    private static BankAccountLegacyDto MapToBankAccountLegacyDto(
        BankAccount a, BankAccountTreasuryProfile? p, List<BankAccountTreasuryLayoutLink> links, string message) =>
        new(
            a.Id, a.CompanyId, p?.BankCatalogId, a.BankName, a.AccountNumber, a.Clabe, a.Currency,
            p?.BankContactName ?? string.Empty, p?.ContactPhone ?? string.Empty, p?.NextelContact ?? string.Empty,
            p?.Comment ?? string.Empty, a.IsActive ? (p?.Status ?? "ACTIVO") : "INACTIVO", a.Alias, a.AccountType,
            a.Accounting?.AccountingAccountCode ?? string.Empty,
            a.Accounting?.ComplementaryAccountCode ?? string.Empty,
            p?.MobileAlias ?? string.Empty, p?.ShowOnMobile ?? false,
            p?.InitialBalanceDateUtc?.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
            a.CurrentBalance, p?.CheckFormatId, p?.PolicyGenerationMode,
            p?.SkipClientDepositPolicy ?? false,
            p?.ShowAdvancesAndExpenses ?? false, p?.ShowSettlements ?? false, p?.ShowLashing ?? false,
            p?.ShowTrainingSchool ?? false, p?.ShowPerDiem ?? false, p?.ShowPettyCash ?? false,
            p?.ShowSuppliers ?? false, p?.ShowDirectPayments ?? false, p?.ShowFiscalPayroll ?? false,
            p?.ShowNonFiscalPayroll ?? false, p?.ShowSeverancePayroll ?? false,
            links.Select(l => new BankAccountLayoutSelectionDto(l.LayoutType, l.LayoutId)).ToList(),
            message);

    private static bool TryParseBankAccountDate(string value, out DateTime parsed)
    {
        string[] formats = ["dd/MM/yyyy", "d/M/yyyy", "yyyy-MM-dd", "MM/dd/yyyy"];
        return DateTime.TryParseExact(value.Trim(), formats, CultureInfo.InvariantCulture,
                   DateTimeStyles.AssumeUniversal | DateTimeStyles.AdjustToUniversal, out parsed)
               || DateTime.TryParse(value.Trim(), CultureInfo.InvariantCulture,
                   DateTimeStyles.AssumeUniversal | DateTimeStyles.AdjustToUniversal, out parsed);
    }
}
