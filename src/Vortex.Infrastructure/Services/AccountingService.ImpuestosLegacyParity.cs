using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class AccountingService
{
    private static readonly TaxScopeCatalogItemDto[] DefaultScopes =
    [
        new(1, "FEDERALES"),
        new(2, "ESTATALES"),
        new(3, "LOCALES")
    ];

    private int ResolveTaxCompanyId(int? companyId) =>
        companyId.HasValue && companyId.Value > 0 ? companyId.Value : GetCurrentCompanyId();

    public async Task<Result<IReadOnlyList<TaxCatalogLegacyDto>>> GetTaxesLegacyAsync(
        int? companyId,
        string? filter,
        CancellationToken ct = default)
    {
        var cid = ResolveTaxCompanyId(companyId);
        var query = _context.TaxCatalogLegacyRecords
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(t => t.CompanyId == cid && !t.IsDeleted);

        if (!string.IsNullOrWhiteSpace(filter))
        {
            var term = filter.Trim().ToLowerInvariant();
            query = query.Where(t =>
                t.TaxKey.ToLower().Contains(term)
                || t.LongName.ToLower().Contains(term)
                || t.SatTaxCode.ToLower().Contains(term));
        }

        var items = await query.OrderBy(t => t.SatTaxCode).ThenBy(t => t.LongName).ToListAsync(ct);
        return Result<IReadOnlyList<TaxCatalogLegacyDto>>.Success(items.Select(x => MapTaxDto(x, string.Empty)).ToList());
    }

    public async Task<Result<TaxCatalogLegacyDto>> GetTaxLegacyByIdAsync(
        int id,
        int? companyId,
        CancellationToken ct = default)
    {
        var cid = ResolveTaxCompanyId(companyId);
        var entity = await _context.TaxCatalogLegacyRecords
            .IgnoreQueryFilters()
            .AsNoTracking()
            .FirstOrDefaultAsync(t => t.Id == id && t.CompanyId == cid && !t.IsDeleted, ct);

        if (entity is null)
            return Result<TaxCatalogLegacyDto>.Failure("Impuesto no encontrado.");

        return Result<TaxCatalogLegacyDto>.Success(MapTaxDto(entity, string.Empty));
    }

    public async Task<Result<TaxCatalogLegacyDto>> SaveTaxLegacyAsync(
        SaveTaxCatalogLegacyRequest request,
        CancellationToken ct = default)
    {
        if (request.TaxDirection != 1 && request.TaxDirection != 2)
            return Result<TaxCatalogLegacyDto>.Failure("Debe elegir una opción válida de tipo Traslado o Retención.");

        if (string.IsNullOrWhiteSpace(request.LongName))
            return Result<TaxCatalogLegacyDto>.Failure("Debe un nombre para el impuesto.");

        var factor = NormalizeFactorType(request.FactorType);
        if (factor is null)
            return Result<TaxCatalogLegacyDto>.Failure("Debe seleccionar una opción para el tipo Factor.");

        if (string.IsNullOrWhiteSpace(request.SatTaxCode))
            return Result<TaxCatalogLegacyDto>.Failure("Debe seleccionar una opción para el tipo Impuesto.");

        decimal percentage = 0m;
        string rateOrFee = string.Empty;
        if (!string.Equals(factor, "Exento", StringComparison.Ordinal))
        {
            if (!request.Percentage.HasValue)
                return Result<TaxCatalogLegacyDto>.Failure(
                    "Debe capturar un porcentaje para el cálculo de la TasaOCuota si el TipoFactor es diferente a Exento.");

            if (request.Percentage.Value < 0m)
                return Result<TaxCatalogLegacyDto>.Failure("El porcentaje de impuesto no puede ser negativo.");

            percentage = request.Percentage.Value;
            rateOrFee = ComputeTasaOCuotaLegacy(percentage);
        }

        var cid = ResolveTaxCompanyId(request.CompanyId);
        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        var now = DateTime.UtcNow;
        var scopeName = string.IsNullOrWhiteSpace(request.ScopeName)
            ? DefaultScopes.FirstOrDefault(s => s.Id == request.ScopeId)?.Name ?? "FEDERALES"
            : request.ScopeName.Trim().ToUpperInvariant();

        TaxCatalogLegacyRecord? entity = null;
        if (request.Id.HasValue && request.Id.Value > 0)
        {
            entity = await _context.TaxCatalogLegacyRecords
                .IgnoreQueryFilters()
                .FirstOrDefaultAsync(t => t.Id == request.Id.Value && t.CompanyId == cid && !t.IsDeleted, ct);
            if (entity is null)
                return Result<TaxCatalogLegacyDto>.Failure("Ocurrio un Problema al Intentar Guardar, Favor de Reportar a su Proveedor.");
        }

        if (entity is null)
        {
            entity = new TaxCatalogLegacyRecord
            {
                CompanyId = cid,
                TaxKey = string.IsNullOrWhiteSpace(request.TaxKey) ? request.LongName.Trim().ToUpperInvariant() : request.TaxKey.Trim().ToUpperInvariant(),
                LongName = request.LongName.Trim(),
                TaxDirection = request.TaxDirection,
                FactorType = factor,
                SatTaxCode = request.SatTaxCode.Trim(),
                Percentage = percentage,
                RateOrFee = rateOrFee,
                ScopeId = request.ScopeId,
                ScopeName = scopeName,
                DoNotCancelOnPayment = request.DoNotCancelOnPayment,
                PassiveAccountId = request.PassiveAccountId,
                PassiveAccountNumber = NormalizeAccountNumber(request.PassiveAccountId, request.PassiveAccountNumber),
                PaymentAccountId = request.PaymentAccountId,
                PaymentAccountNumber = NormalizeAccountNumber(request.PaymentAccountId, request.PaymentAccountNumber),
                ActiveAccountId = request.ActiveAccountId,
                ActiveAccountNumber = request.ActiveAccountNumber?.Trim() ?? string.Empty,
                CollectionAccountId = request.CollectionAccountId,
                CollectionAccountNumber = request.CollectionAccountNumber?.Trim() ?? string.Empty,
                Status = "ACTIVO",
                CreatedAtUtc = now,
                CreatedBy = actor
            };
            _context.TaxCatalogLegacyRecords.Add(entity);
        }
        else
        {
            entity.TaxKey = string.IsNullOrWhiteSpace(request.TaxKey) ? request.LongName.Trim().ToUpperInvariant() : request.TaxKey.Trim().ToUpperInvariant();
            entity.LongName = request.LongName.Trim();
            entity.TaxDirection = request.TaxDirection;
            entity.FactorType = factor;
            entity.SatTaxCode = request.SatTaxCode.Trim();
            entity.Percentage = percentage;
            entity.RateOrFee = rateOrFee;
            entity.ScopeId = request.ScopeId;
            entity.ScopeName = scopeName;
            entity.DoNotCancelOnPayment = request.DoNotCancelOnPayment;
            entity.PassiveAccountId = request.PassiveAccountId;
            entity.PassiveAccountNumber = NormalizeAccountNumber(request.PassiveAccountId, request.PassiveAccountNumber);
            entity.PaymentAccountId = request.PaymentAccountId;
            entity.PaymentAccountNumber = NormalizeAccountNumber(request.PaymentAccountId, request.PaymentAccountNumber);
            entity.ActiveAccountId = request.ActiveAccountId;
            entity.ActiveAccountNumber = request.ActiveAccountNumber?.Trim() ?? string.Empty;
            entity.CollectionAccountId = request.CollectionAccountId;
            entity.CollectionAccountNumber = request.CollectionAccountNumber?.Trim() ?? string.Empty;
            entity.UpdatedAtUtc = now;
            entity.UpdatedBy = actor;
        }

        await _context.SaveChangesAsync(ct);
        return Result<TaxCatalogLegacyDto>.Success(MapTaxDto(entity, "Registro guardado correctamente!."));
    }

    public async Task<Result<string>> DeleteTaxLegacyAsync(
        int id,
        int? companyId,
        string? user,
        CancellationToken ct = default)
    {
        var cid = ResolveTaxCompanyId(companyId);
        var entity = await _context.TaxCatalogLegacyRecords
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(t => t.Id == id && t.CompanyId == cid && !t.IsDeleted, ct);

        if (entity is null)
            return Result<string>.Failure("Ocurrio un Problema al Intentar Eliminar, Favor de Reportar a su Proveedor.");

        entity.IsDeleted = true;
        entity.Status = "ELIMINADO";
        entity.DeletedAtUtc = DateTime.UtcNow;
        entity.DeletedBy = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        await _context.SaveChangesAsync(ct);

        return Result<string>.Success("Impuesto eliminado correctamente.");
    }

    public Task<Result<IReadOnlyList<TaxScopeCatalogItemDto>>> GetTaxScopesLegacyAsync(CancellationToken ct = default) =>
        Task.FromResult(Result<IReadOnlyList<TaxScopeCatalogItemDto>>.Success(DefaultScopes));

    public async Task<Result<TaxAccountingLookupDto>> LookupTaxAccountLegacyAsync(
        int? companyId,
        string accountPrefix,
        CancellationToken ct = default)
    {
        var trimmed = (accountPrefix ?? string.Empty).Trim();
        if (trimmed == "000-00-000")
            return Result<TaxAccountingLookupDto>.Success(new TaxAccountingLookupDto(0, "000-00-000", string.Empty));

        var cid = ResolveTaxCompanyId(companyId);
        var account = await _context.ChartOfAccounts
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(a => a.CompanyId == cid && !a.IsDeleted && a.AccountNumber.StartsWith(trimmed))
            .OrderBy(a => a.AccountNumber)
            .FirstOrDefaultAsync(ct);

        if (account is null)
            return Result<TaxAccountingLookupDto>.Failure(
                "Cuenta no Existe!. De Doble Click para buscar una cuenta contable válida");

        return Result<TaxAccountingLookupDto>.Success(
            new TaxAccountingLookupDto(account.Id, account.AccountNumber, account.AccountName));
    }

    public static string ComputeTasaOCuotaLegacy(decimal rawValue)
    {
        decimal tasa = Math.Round(rawValue, 6, MidpointRounding.AwayFromZero);
        if (tasa > 0.99999999999999999m)
            tasa = Math.Round(tasa / 100m, 6, MidpointRounding.AwayFromZero);

        return tasa.ToString("0.000000", CultureInfo.InvariantCulture);
    }

    private static string? NormalizeFactorType(string? factorType)
    {
        var trimmed = (factorType ?? string.Empty).Trim();
        if (string.Equals(trimmed, "Tasa", StringComparison.OrdinalIgnoreCase))
            return "Tasa";
        if (string.Equals(trimmed, "Cuota", StringComparison.OrdinalIgnoreCase))
            return "Cuota";
        if (string.Equals(trimmed, "Exento", StringComparison.OrdinalIgnoreCase))
            return "Exento";
        return null;
    }

    private static string NormalizeAccountNumber(int? accountId, string? accountNumber) =>
        (!accountId.HasValue || accountId.Value == 0) && string.IsNullOrWhiteSpace(accountNumber)
            ? "0-0-00-00-0000"
            : (accountNumber?.Trim() ?? string.Empty);

    private static TaxCatalogLegacyDto MapTaxDto(TaxCatalogLegacyRecord e, string message) =>
        new(
            e.Id, e.CompanyId, e.TaxKey, e.LongName, e.TaxDirection,
            e.TaxDirection == 1 ? "Traslado" : "Retención",
            e.FactorType, e.SatTaxCode, e.Percentage, e.RateOrFee,
            e.ScopeId, e.ScopeName, e.DoNotCancelOnPayment,
            e.PassiveAccountId, e.PassiveAccountNumber,
            e.PaymentAccountId, e.PaymentAccountNumber,
            e.ActiveAccountId, e.ActiveAccountNumber,
            e.CollectionAccountId, e.CollectionAccountNumber,
            e.Status, message);
}
