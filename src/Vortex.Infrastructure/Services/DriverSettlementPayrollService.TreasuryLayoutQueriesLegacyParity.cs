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

public partial class DriverSettlementPayrollService
{
    public async Task<Result<IReadOnlyList<SettlementTreasuryBankAccountOptionDto>>> GetSettlementBankAccountsLegacyAsync(
        int companyId,
        string scope,
        CancellationToken cancellationToken = default)
    {
        if (companyId <= 0)
            return Result<IReadOnlyList<SettlementTreasuryBankAccountOptionDto>>.Failure("Empresa requerida.", "INVALID_COMPANY");
        if (!SettlementTreasuryLayoutHelper.IsValidScope(scope))
            return Result<IReadOnlyList<SettlementTreasuryBankAccountOptionDto>>.Failure("Alcance de liquidación inválido.", "VALIDATION");

        var requiresEvidence = await SettlementTreasuryLayoutHelper.ResolveRequiresEvidenceAsync(_context, companyId, cancellationToken);
        var profiles = await _context.BankAccountTreasuryProfiles
            .AsNoTracking()
            .Where(p => p.CompanyId == companyId && !p.IsDeleted && p.Status == "ACTIVO" && p.ShowSettlements)
            .ToListAsync(cancellationToken);

        var accounts = await _context.BankAccounts
            .AsNoTracking()
            .Where(a => a.CompanyId == companyId && !a.IsDeleted && a.IsActive)
            .ToListAsync(cancellationToken);

        var templates = await _context.TreasuryLayoutTemplates
            .AsNoTracking()
            .Where(t => t.CompanyId == companyId && !t.IsDeleted && t.IsActive)
            .ToListAsync(cancellationToken);

        var links = await _context.BankAccountTreasuryLayoutLinks
            .AsNoTracking()
            .Where(l => l.CompanyId == companyId && !l.IsDeleted && l.Status == "ACTIVO")
            .ToListAsync(cancellationToken);

        var result = new List<SettlementTreasuryBankAccountOptionDto>();
        foreach (var account in accounts)
        {
            var profile = profiles.FirstOrDefault(p => p.BankAccountId == account.Id);
            if (profiles.Count > 0 && profile == null)
                continue;

            var bankTemplates = templates.Where(t =>
                string.Equals(t.BankName, account.BankName, StringComparison.OrdinalIgnoreCase) ||
                (profile != null && t.BankId == profile.BankCatalogId)).ToList();

            var hasSame = bankTemplates.Any(t => t.IsSameBank)
                || links.Any(l => l.BankAccountId == account.Id && !l.LayoutType.Contains("INTERBANC", StringComparison.OrdinalIgnoreCase));
            var hasInter = scope != SettlementTreasuryScopes.Socios && (
                bankTemplates.Any(t => !t.IsSameBank)
                || links.Any(l => l.BankAccountId == account.Id && l.LayoutType.Contains("INTERBANC", StringComparison.OrdinalIgnoreCase)));

            var bankCode = bankTemplates.FirstOrDefault()?.BankCode
                ?? (profile?.BankCatalogId is int bankCatalogId
                    ? bankCatalogId.ToString(System.Globalization.CultureInfo.InvariantCulture)
                    : (account.Clabe.Length >= 3 ? account.Clabe[..3] : string.Empty));

            result.Add(new SettlementTreasuryBankAccountOptionDto(
                account.Id,
                account.AccountNumber,
                bankCode,
                account.BankName,
                account.Currency,
                hasSame,
                hasInter,
                requiresEvidence));
        }

        return Result<IReadOnlyList<SettlementTreasuryBankAccountOptionDto>>.Success(result);
    }

    public async Task<Result<IReadOnlyList<SettlementTreasuryDepositItemDto>>> GetSettlementLayoutItemsLegacyAsync(
        SettlementTreasuryLayoutFilterDto filter,
        CancellationToken cancellationToken = default)
    {
        if (filter.CompanyId <= 0)
            return Result<IReadOnlyList<SettlementTreasuryDepositItemDto>>.Failure("Empresa requerida.", "INVALID_COMPANY");
        if (!SettlementTreasuryLayoutHelper.IsValidScope(filter.Scope))
            return Result<IReadOnlyList<SettlementTreasuryDepositItemDto>>.Failure("Alcance de liquidación inválido.", "VALIDATION");

        var query = _context.TreasuryLayoutDepositItems
            .AsNoTracking()
            .Where(x => x.CompanyId == filter.CompanyId && x.TreasuryScope == filter.Scope && !x.IsDeleted);

        if (!string.IsNullOrWhiteSpace(filter.Status) && !string.Equals(filter.Status.Trim(), "TODOS", StringComparison.OrdinalIgnoreCase))
        {
            var st = filter.Status.Trim().ToUpperInvariant();
            if (st == "PAGADO")
                query = query.Where(x => x.Status == "DEPOSITADO" || x.Status == "LAYOUT_GENERADO" || x.Status == "CON_POLIZA_SIN_REF");
            else if (st == "PENDIENTE")
                query = query.Where(x => x.Status == "PENDIENTE");
            else
                query = query.Where(x => x.Status == st);
        }

        if (!string.IsNullOrWhiteSpace(filter.SearchTerm))
        {
            var term = filter.SearchTerm.Trim().ToUpperInvariant();
            query = query.Where(x => x.BeneficiaryName.ToUpper().Contains(term) || x.Folio.ToUpper().Contains(term));
        }

        if (filter.StartDateUtc.HasValue)
            query = query.Where(x => x.CreatedAtUtc >= filter.StartDateUtc.Value.Date);

        if (filter.EndDateUtc.HasValue)
            query = query.Where(x => x.CreatedAtUtc <= filter.EndDateUtc.Value.Date.AddDays(1).AddTicks(-1));

        if (string.Equals(filter.ReferenceFilter, "CON_REF", StringComparison.OrdinalIgnoreCase))
            query = query.Where(x => x.ReferenceNumber != null && x.ReferenceNumber != "");
        else if (string.Equals(filter.ReferenceFilter, "SIN_REF", StringComparison.OrdinalIgnoreCase))
            query = query.Where(x => x.ReferenceNumber == null || x.ReferenceNumber == "");

        var items = await query.OrderByDescending(x => x.Id).ToListAsync(cancellationToken);
        var ids = items.Select(x => x.Id).ToList();
        var extensions = ids.Count == 0
            ? new Dictionary<int, SettlementTreasuryDepositExtension>()
            : await _context.SettlementTreasuryDepositExtensions
                .AsNoTracking()
                .Where(e => e.CompanyId == filter.CompanyId && !e.IsDeleted && ids.Contains(e.TreasuryLayoutDepositItemId))
                .ToDictionaryAsync(e => e.TreasuryLayoutDepositItemId, cancellationToken);

        return Result<IReadOnlyList<SettlementTreasuryDepositItemDto>>.Success(
            items.Select(i => SettlementTreasuryLayoutHelper.MapDto(i, extensions.GetValueOrDefault(i.Id))).ToList());
    }

    public async Task<Result<SettlementTreasuryDepositItemDto>> StageSettlementTreasuryItemLegacyAsync(
        StageSettlementTreasuryItemRequest request,
        CancellationToken cancellationToken = default)
    {
        if (request.CompanyId <= 0)
            return Result<SettlementTreasuryDepositItemDto>.Failure("Empresa requerida.", "INVALID_COMPANY");
        if (!SettlementTreasuryLayoutHelper.IsValidScope(request.Scope))
            return Result<SettlementTreasuryDepositItemDto>.Failure("Alcance de liquidación inválido.", "VALIDATION");
        if (request.Amount <= 0m)
            return Result<SettlementTreasuryDepositItemDto>.Failure("El monto de la liquidación debe ser mayor a cero.", "VALIDATION");

        var actor = TreasuryLayoutParityHelper.NormalizeActor(request.User);
        var now = DateTime.UtcNow;
        var origin = string.IsNullOrWhiteSpace(request.OriginType) ? "LI" : request.OriginType.Trim().ToUpperInvariant();

        var item = new TreasuryLayoutDepositItem
        {
            CompanyId = request.CompanyId,
            TreasuryScope = request.Scope,
            SourceEntityType = origin == "GE" ? "EXTRAORDINARY_EXPENSE_SETTLEMENT" : "DRIVER_SETTLEMENT",
            SourceEntityId = request.SettlementId,
            Folio = request.Folio.Trim().ToUpperInvariant(),
            DepositKind = request.Scope == SettlementTreasuryScopes.Socios ? "LIQUIDACION_SOCIOS" : "LIQUIDACION",
            BusinessUnitName = origin,
            BeneficiaryEmployeeId = request.BeneficiaryOrPartnerId,
            BeneficiaryName = request.BeneficiaryName.Trim().ToUpperInvariant(),
            DestinationBankId = request.DestinationBankId,
            DestinationBankName = request.DestinationBankName.Trim().ToUpperInvariant(),
            BeneficiaryBankAccount = request.BeneficiaryBankAccount.Trim(),
            BeneficiaryClabe = request.BeneficiaryClabe.Trim(),
            Amount = request.Amount,
            Currency = string.IsNullOrWhiteSpace(request.Currency) ? "MXN" : request.Currency.Trim().ToUpperInvariant(),
            ExchangeRate = 1.0m,
            BankReadyFlag = request.BankReadyFlag,
            AccountingReadyFlag = request.AccountingReadyFlag,
            LinkedSettlementId = request.SettlementId,
            Status = "PENDIENTE",
            CreatedAtUtc = now,
            CreatedBy = actor
        };

        _context.TreasuryLayoutDepositItems.Add(item);
        await _context.SaveChangesAsync(cancellationToken);

        var ext = new SettlementTreasuryDepositExtension
        {
            CompanyId = request.CompanyId,
            TreasuryLayoutDepositItemId = item.Id,
            SettlementScope = request.Scope,
            OriginType = origin,
            SettlementId = request.SettlementId,
            PartnerId = request.Scope == SettlementTreasuryScopes.Socios ? request.BeneficiaryOrPartnerId : null,
            CfdiFiscalUuid = string.IsNullOrWhiteSpace(request.CfdiFiscalUuid) ? null : request.CfdiFiscalUuid.Trim().ToUpperInvariant(),
            IsCfdiStamped = request.IsCfdiStamped || !string.IsNullOrWhiteSpace(request.CfdiFiscalUuid),
            CreatedAtUtc = now,
            CreatedBy = actor
        };

        _context.SettlementTreasuryDepositExtensions.Add(ext);
        await _context.SaveChangesAsync(cancellationToken);

        return Result<SettlementTreasuryDepositItemDto>.Success(SettlementTreasuryLayoutHelper.MapDto(item, ext));
    }

    public async Task<Result<int>> GetLastCheckNumberLegacyAsync(
        int companyId,
        int withdrawalBankAccountId,
        CancellationToken cancellationToken = default)
    {
        if (companyId <= 0 || withdrawalBankAccountId <= 0)
            return Result<int>.Failure("Empresa y cuenta de retiro requeridas.", "VALIDATION");

        var maxCheck = await _context.TreasuryLayoutDepositItems
            .AsNoTracking()
            .Where(x => x.CompanyId == companyId
                        && !x.IsDeleted
                        && x.Status != "CANCELADO"
                        && x.WithdrawalBankAccountId == withdrawalBankAccountId
                        && x.CheckNumber.HasValue)
            .Select(x => (int?)x.CheckNumber!.Value)
            .MaxAsync(cancellationToken) ?? 0;

        return Result<int>.Success(maxCheck);
    }

    public async Task<Result<SettlementTimbradoCheckDto>> CheckSettlementTimbradoLegacyAsync(
        int companyId,
        string scope,
        int depositItemId,
        CancellationToken cancellationToken = default)
    {
        if (companyId <= 0 || depositItemId <= 0)
            return Result<SettlementTimbradoCheckDto>.Failure("Parámetros inválidos.", "VALIDATION");

        var ext = await _context.SettlementTreasuryDepositExtensions
            .AsNoTracking()
            .FirstOrDefaultAsync(e =>
                e.CompanyId == companyId &&
                !e.IsDeleted &&
                e.SettlementScope == scope &&
                e.TreasuryLayoutDepositItemId == depositItemId, cancellationToken);

        if (ext == null)
            return Result<SettlementTimbradoCheckDto>.Failure("Depósito de liquidación no encontrado.", "NOT_FOUND");

        var stamped = ext.IsCfdiStamped || !string.IsNullOrWhiteSpace(ext.CfdiFiscalUuid);
        return Result<SettlementTimbradoCheckDto>.Success(
            new SettlementTimbradoCheckDto(depositItemId, ext.OriginType, stamped, ext.CfdiFiscalUuid, stamped ? 1 : 0));
    }

    public async Task<Result<SettlementCheckLabelPrintDto>> PrintSettlementCheckLabelLegacyAsync(
        int companyId,
        string scope,
        int depositItemId,
        string user,
        CancellationToken cancellationToken = default)
    {
        if (companyId <= 0 || depositItemId <= 0)
            return Result<SettlementCheckLabelPrintDto>.Failure("Parámetros inválidos.", "VALIDATION");

        var item = await _context.TreasuryLayoutDepositItems
            .FirstOrDefaultAsync(x => x.Id == depositItemId && x.CompanyId == companyId && x.TreasuryScope == scope && !x.IsDeleted, cancellationToken);
        var ext = await _context.SettlementTreasuryDepositExtensions
            .FirstOrDefaultAsync(e => e.CompanyId == companyId && e.TreasuryLayoutDepositItemId == depositItemId && !e.IsDeleted, cancellationToken);

        if (item == null || ext == null)
            return Result<SettlementCheckLabelPrintDto>.Failure("Depósito de liquidación no encontrado.", "NOT_FOUND");

        string withdrawalAccount = string.Empty;
        if (item.WithdrawalBankAccountId.HasValue)
        {
            withdrawalAccount = await _context.BankAccounts
                .AsNoTracking()
                .Where(b => b.Id == item.WithdrawalBankAccountId.Value && b.CompanyId == companyId)
                .Select(b => b.AccountNumber)
                .FirstOrDefaultAsync(cancellationToken) ?? string.Empty;
        }

        ext.CheckLabelPrintCount += 1;
        ext.LastCheckLabelPrintedAtUtc = DateTime.UtcNow;
        ext.UpdatedAtUtc = DateTime.UtcNow;
        ext.UpdatedBy = TreasuryLayoutParityHelper.NormalizeActor(user);
        await _context.SaveChangesAsync(cancellationToken);

        return Result<SettlementCheckLabelPrintDto>.Success(new SettlementCheckLabelPrintDto(
            item.Id,
            item.CompanyId,
            item.BeneficiaryName,
            item.Amount,
            item.Currency,
            item.ReferenceNumber,
            item.CheckNumber,
            item.DepositDateUtc,
            withdrawalAccount,
            ext.CheckLabelPrintCount));
    }
}
