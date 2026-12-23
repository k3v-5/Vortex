using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Infrastructure.Services;

public partial class TreasuryReconciliationService
{
    public async Task<Result<LastCheckNumberLegacyDto>> GetLastCheckNumberForBankAccountLegacyAsync(
        int companyId,
        int bankAccountId,
        CancellationToken ct = default)
    {
        if (companyId <= 0 || bankAccountId <= 0)
            return Result<LastCheckNumberLegacyDto>.Failure("Identificador de empresa o cuenta bancaria inválido.", "VALIDATION");

        var maxFromLayoutItems = await _dbContext.TreasuryLayoutDepositItems
            .Where(x => x.CompanyId == companyId
                        && !x.IsDeleted
                        && x.Status != "CANCELADO"
                        && x.WithdrawalBankAccountId == bankAccountId
                        && x.CheckNumber.HasValue)
            .Select(x => (int?)x.CheckNumber)
            .MaxAsync(ct) ?? 0;

        var maxFromDirectDeposits = await _dbContext.DirectDepositCompleteProfiles
            .Where(x => x.CompanyId == companyId
                        && !x.IsDeleted
                        && x.WithdrawalBankAccountId == bankAccountId
                        && x.CheckNumber.HasValue)
            .Select(x => (int?)x.CheckNumber)
            .MaxAsync(ct) ?? 0;

        var lastCheck = Math.Max(maxFromLayoutItems, maxFromDirectDeposits);
        return Result<LastCheckNumberLegacyDto>.Success(
            new LastCheckNumberLegacyDto(bankAccountId, lastCheck, lastCheck + 1));
    }

    public Task<Result<IReadOnlyList<TreasuryLayoutDepositItemDto>>> SaveTreasuryDepositReferencesLegacyAsync(
        int companyId,
        SaveTreasuryDepositReferencesLegacyRequest request,
        string user,
        CancellationToken ct = default) =>
        TreasuryLayoutLifecycleHelper.SaveReferencesCoreAsync(
            _dbContext, companyId, "ANTICIPOS_GASTOS", request, user, ct);

    public Task<Result<TreasuryLayoutDepositItemDto>> GenerateTreasuryPolicyWithoutReferenceLegacyAsync(
        int companyId,
        GenerateTreasuryPolicyWithoutReferenceRequest request,
        string user,
        CancellationToken ct = default) =>
        TreasuryLayoutLifecycleHelper.GeneratePolicyWithoutReferenceCoreAsync(
            _dbContext, companyId, "ANTICIPOS_GASTOS", request, user, ct);

    public Task<Result<TreasuryLayoutDepositItemDto>> CancelTreasuryDepositReferenceLegacyAsync(
        int companyId,
        CancelTreasuryDepositReferenceRequest request,
        string user,
        CancellationToken ct = default) =>
        TreasuryLayoutLifecycleHelper.CancelReferenceCoreAsync(
            _dbContext, companyId, "ANTICIPOS_GASTOS", request, user, ct);

    public Task<Result<string>> CancelTreasuryLayoutDepositLegacyAsync(
        int companyId,
        CancelTreasuryLayoutDepositRequest request,
        string user,
        CancellationToken ct = default) =>
        TreasuryLayoutLifecycleHelper.CancelDepositCoreAsync(
            _dbContext, companyId, "ANTICIPOS_GASTOS", request, user, ct);

    public Task<Result<int>> UndoTreasuryLayoutByTokenLegacyAsync(
        int companyId,
        UndoTreasuryLayoutByTokenRequest request,
        string user,
        CancellationToken ct = default) =>
        TreasuryLayoutLifecycleHelper.UndoLayoutByTokenCoreAsync(
            _dbContext, companyId, "ANTICIPOS_GASTOS", request, user, ct);

    public async Task<Result<TreasuryLayoutExportResultDto>> ExportTreasuryLayoutReferencesLegacyAsync(
        int companyId,
        string? batchToken = null,
        DateTime? fromDate = null,
        DateTime? toDate = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<TreasuryLayoutExportResultDto>.Failure("CompanyId inválido.", "VALIDATION");

        var query = _dbContext.TreasuryLayoutDepositItems
            .AsNoTracking()
            .Where(x => x.CompanyId == companyId && x.TreasuryScope == "ANTICIPOS_GASTOS" && !x.IsDeleted && x.Status != "CANCELADO");

        if (!string.IsNullOrWhiteSpace(batchToken))
            query = query.Where(x => x.BatchToken == batchToken.Trim());
        if (fromDate.HasValue)
            query = query.Where(x => (x.DepositDateUtc ?? x.CreatedAtUtc) >= fromDate.Value);
        if (toDate.HasValue)
            query = query.Where(x => (x.DepositDateUtc ?? x.CreatedAtUtc) <= toDate.Value);

        var items = await query
            .OrderByDescending(x => x.DepositDateUtc ?? x.CreatedAtUtc)
            .ToListAsync(ct);

        var rows = items.Select(x => new TreasuryLayoutExportRowDto(
            x.Id,
            x.Folio,
            x.DepositKind,
            x.BatchToken ?? string.Empty,
            x.BeneficiaryName,
            x.DestinationBankName,
            x.BeneficiaryBankAccount,
            x.BeneficiaryClabe,
            x.BeneficiaryCardNumber,
            x.Amount,
            x.Currency,
            x.ExchangeRate,
            x.PaymentMethodCode,
            x.CheckNumber,
            x.ReferenceNumber ?? string.Empty,
            x.DepositDateUtc,
            x.Status)).ToList();

        var sb = new StringBuilder();
        sb.AppendLine("Folio,Tipo,Token,Beneficiario,BancoDestino,Cuenta,CLABE,Tarjeta,Importe,Moneda,TipoCambio,FormaPago,Cheque,Referencia,Estatus");
        foreach (var r in rows)
        {
            sb.AppendLine(string.Join(",",
                EscapeCsv(r.Folio),
                EscapeCsv(r.DepositKind),
                EscapeCsv(r.BatchToken),
                EscapeCsv(r.BeneficiaryName),
                EscapeCsv(r.DestinationBankName),
                EscapeCsv(r.BeneficiaryBankAccount),
                EscapeCsv(r.BeneficiaryClabe),
                EscapeCsv(r.BeneficiaryCardNumber),
                r.Amount.ToString("0.00", CultureInfo.InvariantCulture),
                EscapeCsv(r.Currency),
                r.ExchangeRate.ToString("0.0000", CultureInfo.InvariantCulture),
                EscapeCsv(r.PaymentMethodCode),
                r.CheckNumber?.ToString(CultureInfo.InvariantCulture) ?? string.Empty,
                EscapeCsv(r.ReferenceNumber),
                EscapeCsv(r.Status)));
        }

        return Result<TreasuryLayoutExportResultDto>.Success(
            new TreasuryLayoutExportResultDto(rows.Count, rows.Sum(r => r.Amount), sb.ToString(), rows));
    }

    private static string EscapeCsv(string? value)
    {
        var v = value ?? string.Empty;
        return v.Contains(',') || v.Contains('"') || v.Contains('\n')
            ? $"\"{v.Replace("\"", "\"\"")}\""
            : v;
    }
}
