using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class GeneralLedgerService
{
    public async Task<Result<string>> AssignGlCostCenterAndPropertyTaxWave09Async(
        int companyId, GlCostCenterMappingWave09Request request, string user = "system", CancellationToken ct = default)
    {
        var item = await _dbContext.AccountingJournalEntryItems
            .Include(i => i.JournalEntry)
            .FirstOrDefaultAsync(i => i.Id == request.JournalEntryItemId && !i.IsDeleted, ct);
        if (item == null || item.JournalEntry?.CompanyId != companyId)
            return Result<string>.Failure("Partida contable no encontrada.", "JOURNAL_ITEM_NOT_FOUND");

        item.CostCenterCode = request.CostCenterCode.Trim();
        if (!string.IsNullOrWhiteSpace(request.PropertyTaxAccount))
            item.Reference = $"PREDIAL:{request.PropertyTaxAccount.Trim()}";
        item.UpdatedAtUtc = DateTime.UtcNow;
        item.UpdatedBy = string.IsNullOrWhiteSpace(user) ? "system" : user;
        await _dbContext.SaveChangesAsync(ct);

        return Result<string>.Success("Se actualizaron las Cuentas Contables");
    }

    public async Task<Result<int>> BulkDeactivateGlAccountsWave09Async(
        int companyId, GlBulkDeactivateAccountsWave09Request request, string user = "system", CancellationToken ct = default)
    {
        if (request.AccountIds.Count == 0)
            return Result<int>.Failure("Debe seleccionar al menos una cuenta contable.", "EMPTY_SELECTION");

        var accounts = await _dbContext.GeneralLedgerAccounts
            .Where(a => a.CompanyId == companyId && request.AccountIds.Contains(a.Id) && !a.IsDeleted)
            .ToListAsync(ct);

        var now = DateTime.UtcNow;
        foreach (var a in accounts)
        {
            a.IsActive = false;
            a.UpdatedAtUtc = now;
            a.UpdatedBy = string.IsNullOrWhiteSpace(user) ? "system" : user;
        }
        await _dbContext.SaveChangesAsync(ct);

        return Result<int>.Success(accounts.Count);
    }

    public async Task<Result<string>> UpsertPnlGlAccountWave09Async(
        int companyId, UpsertPnlGlAccountWave09Request request, string user = "system", CancellationToken ct = default)
    {
        var now = DateTime.UtcNow;
        GeneralLedgerAccount? existing = null;
        if (request.AccountId.HasValue && request.AccountId.Value > 0)
        {
            existing = await _dbContext.GeneralLedgerAccounts
                .FirstOrDefaultAsync(a => a.Id == request.AccountId.Value && a.CompanyId == companyId && !a.IsDeleted, ct);
        }

        if (existing == null)
        {
            existing = new GeneralLedgerAccount
            {
                CompanyId = companyId,
                AccountCode = request.AccountCode.Trim(),
                AccountName = request.AccountName.Trim(),
                Classification = AccountClassification.ResultadosDeudoras,
                Nature = AccountNature.Deudora,
                IsPostable = true,
                SatGroupCode = string.IsNullOrWhiteSpace(request.SatGroupCode) ? "601.01" : request.SatGroupCode.Trim(),
                IsActive = true,
                CreatedAtUtc = now,
                CreatedBy = string.IsNullOrWhiteSpace(user) ? "system" : user
            };
            _dbContext.GeneralLedgerAccounts.Add(existing);
        }
        else
        {
            existing.AccountCode = request.AccountCode.Trim();
            existing.AccountName = request.AccountName.Trim();
            existing.UpdatedAtUtc = now;
            existing.UpdatedBy = string.IsNullOrWhiteSpace(user) ? "system" : user;
        }

        await _dbContext.SaveChangesAsync(ct);
        return Result<string>.Success("Se agrego la cuenta");
    }

    public async Task<Result<string>> MarkClientBalanceUncollectibleWave09Async(
        int companyId, ClientUncollectibleBalanceWave09Request request, string user = "system", CancellationToken ct = default)
    {
        var forecast = await _dbContext.CollectionForecastRecords
            .FirstOrDefaultAsync(c => c.Id == request.CollectionForecastId && c.CompanyId == companyId && !c.IsDeleted, ct);
        if (forecast == null)
            return Result<string>.Failure("Saldo de cliente no encontrado.", "FORECAST_NOT_FOUND");

        forecast.RiskLevel = CollectionForecastRiskLevel.InDefault;
        forecast.CollectorNotes = $"INCOBRABLE: {request.UncollectibleReason.Trim()}";
        forecast.ProjectedCollectionAmount = 0m;
        forecast.UpdatedAtUtc = DateTime.UtcNow;
        forecast.UpdatedBy = string.IsNullOrWhiteSpace(user) ? "system" : user;
        await _dbContext.SaveChangesAsync(ct);

        return Result<string>.Success($"Saldo marcado como incobrable en factura {forecast.InvoiceFolio}.");
    }
}
