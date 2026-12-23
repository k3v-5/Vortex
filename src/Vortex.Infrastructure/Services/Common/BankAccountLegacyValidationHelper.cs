using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Features.BeneficiaryMaster.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Infrastructure.Data;

namespace Vortex.Infrastructure.Services.Common;

internal static class BankAccountLegacyValidationHelper
{
    private static readonly Regex LegacyPhoneRegex = new(@"^\d+\*?\d+\*?\d*$", RegexOptions.Compiled);

    public static Result<string> ValidateCurrencyAndPhone(string? currency, string? phone)
    {
        if (string.IsNullOrWhiteSpace(currency) || currency.Trim() == "0")
            return Result<string>.Failure("Debes seleccionar el tipo de Divisa.");

        if (!string.IsNullOrWhiteSpace(phone) && !LegacyPhoneRegex.IsMatch(phone.Trim()))
            return Result<string>.Failure("Formato del Telefono es Incorrecto");

        return Result<string>.Success(currency.Trim().ToUpperInvariant());
    }

    public static string ResolveSaveSuccessMessage(int recordId) =>
        $"El Registro {recordId} Fue Guardado ";

    public static async Task<LegacyBankAccountCatalogsDto> GetCatalogsAsync(
        VortexDbContext db,
        int companyId,
        CancellationToken ct)
    {
        await EnsureDefaultCurrenciesAsync(db, companyId, ct);

        var banks = await db.BankingInstitutions
            .AsNoTracking()
            .Where(b => (b.CompanyId == companyId || b.CompanyId == 0) && b.Status == "ACTIVO" && !b.IsDeleted)
            .OrderBy(b => b.Name)
            .Select(b => new LegacyBankCatalogOptionDto(b.Id, b.BankCode, b.Name))
            .ToListAsync(ct);

        var currencies = await db.LegacyCurrencyCatalogItems
            .AsNoTracking()
            .Where(c => (c.CompanyId == companyId || c.CompanyId == 0) && c.Status == "ACTIVO" && !c.IsDeleted)
            .OrderBy(c => c.SortOrder)
            .ThenBy(c => c.DisplayName)
            .Select(c => new LegacyCurrencyCatalogOptionDto(c.Id, c.CurrencyCode, c.DisplayName))
            .ToListAsync(ct);

        return new LegacyBankAccountCatalogsDto(banks, currencies);
    }

    public static async Task<(int? BankId, string BankName, string BankCode)> ResolveBankAsync(
        VortexDbContext db,
        int companyId,
        int? bankId,
        CancellationToken ct)
    {
        if (!bankId.HasValue || bankId.Value <= 0)
            return (null, "SIN BANCO", "000");

        var bank = await db.BankingInstitutions
            .AsNoTracking()
            .FirstOrDefaultAsync(b => b.Id == bankId.Value && (b.CompanyId == companyId || b.CompanyId == 0) && !b.IsDeleted, ct);

        return bank == null
            ? (bankId.Value, $"BANCO-{bankId.Value}", "000")
            : (bank.Id, bank.Name, string.IsNullOrWhiteSpace(bank.BankCode) ? "000" : bank.BankCode);
    }

    private static async Task EnsureDefaultCurrenciesAsync(VortexDbContext db, int companyId, CancellationToken ct)
    {
        var hasCurrencies = await db.LegacyCurrencyCatalogItems
            .AnyAsync(c => (c.CompanyId == companyId || c.CompanyId == 0) && !c.IsDeleted, ct);

        if (hasCurrencies) return;

        db.LegacyCurrencyCatalogItems.AddRange(
            new LegacyCurrencyCatalogItem { CompanyId = 0, CurrencyCode = "MXN", DisplayName = "PESOS", SortOrder = 1, Status = "ACTIVO" },
            new LegacyCurrencyCatalogItem { CompanyId = 0, CurrencyCode = "USD", DisplayName = "DOLARES", SortOrder = 2, Status = "ACTIVO" }
        );
        await db.SaveChangesAsync(ct);
    }
}
