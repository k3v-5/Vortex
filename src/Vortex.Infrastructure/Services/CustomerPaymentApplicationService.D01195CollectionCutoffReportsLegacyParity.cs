using System;
using System.Globalization;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Infrastructure.Services;

public partial class CustomerPaymentApplicationService
{
    public async Task<Result<CollectionMonthlyCutoffReportResultLegacyDto>> QueryCollectionMonthlyCutoffReportLegacyAsync(
        int companyId,
        DateTime? startDateUtc = null,
        DateTime? endDateUtc = null,
        int? clientId = null,
        string? clientName = null,
        string? bankName = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<CollectionMonthlyCutoffReportResultLegacyDto>.Failure("CompanyId debe ser mayor a 0.", "VALIDATION_ERROR");

        // Legacy default window (brwReporteCobranzaCorteMensual.aspx.cs L25-26): Today-30d .. Today
        var endBase = (endDateUtc ?? DateTime.UtcNow).Date;
        var start = NormalizeUtcStart(startDateUtc ?? endBase.AddDays(-30));
        var end = NormalizeUtcEnd(endDateUtc ?? endBase);

        var appsQuery = _context.CustomerPaymentApplicationRecords
            .AsNoTracking()
            .Include(a => a.Deposito)
            .Where(a => !a.IsDeleted
                && a.CompanyId == companyId
                && a.Estatus != "Cancelado"
                && a.FechaAplicacion >= start
                && a.FechaAplicacion <= end);

        var depositsQuery = _context.CustomerBankDepositRecords
            .AsNoTracking()
            .Where(d => !d.IsDeleted
                && d.CompanyId == companyId
                && d.Estatus != "Cancelado"
                && d.FechaDeposito >= start
                && d.FechaDeposito <= end);

        if (clientId is > 0)
        {
            appsQuery = appsQuery.Where(a => a.BeneficiarioId == clientId.Value);
            depositsQuery = depositsQuery.Where(d => d.BeneficiarioId == clientId.Value);
        }

        if (!string.IsNullOrWhiteSpace(clientName))
        {
            var term = clientName.Trim();
            appsQuery = appsQuery.Where(a => a.ClienteNombre.Contains(term));
            depositsQuery = depositsQuery.Where(d => d.ClienteNombre.Contains(term));
        }

        if (!string.IsNullOrWhiteSpace(bankName))
        {
            var term = bankName.Trim();
            appsQuery = appsQuery.Where(a => a.Deposito != null && a.Deposito.BancoNombre.Contains(term));
            depositsQuery = depositsQuery.Where(d => d.BancoNombre.Contains(term));
        }

        var apps = await appsQuery.ToListAsync(ct);
        var deposits = await depositsQuery.ToListAsync(ct);

        var depositsByKey = deposits
            .GroupBy(d => (d.BeneficiarioId, Bank: string.IsNullOrWhiteSpace(d.BancoNombre) ? "SIN_BANCO" : d.BancoNombre))
            .ToDictionary(g => g.Key, g => new
            {
                ClientName = g.Select(x => x.ClienteNombre).FirstOrDefault() ?? string.Empty,
                Deposited = g.Sum(x => x.ImporteTotal),
                Pending = g.Sum(x => x.SaldoDisponible)
            });

        var appsByKey = apps
            .GroupBy(a => (a.BeneficiarioId, Bank: a.Deposito != null && !string.IsNullOrWhiteSpace(a.Deposito.BancoNombre) ? a.Deposito.BancoNombre : "SIN_BANCO"))
            .ToDictionary(g => g.Key, g => g.ToList());

        var allKeys = depositsByKey.Keys.Union(appsByKey.Keys)
            .OrderBy(k => k.BeneficiarioId)
            .ThenBy(k => k.Bank)
            .ToList();

        var rows = allKeys.Select(key =>
        {
            appsByKey.TryGetValue(key, out var clientApps);
            depositsByKey.TryGetValue(key, out var depInfo);
            var appList = clientApps ?? [];

            decimal WeekBucket(int weekIndex) => appList
                .Where(a => Math.Min(5, ((a.FechaAplicacion.Day - 1) / 7) + 1) == weekIndex)
                .Sum(a => a.MontoTotalAplicado);

            var w1 = WeekBucket(1);
            var w2 = WeekBucket(2);
            var w3 = WeekBucket(3);
            var w4 = WeekBucket(4);
            var w5 = WeekBucket(5);
            var cobrado = w1 + w2 + w3 + w4 + w5;
            var depositado = depInfo?.Deposited ?? 0m;
            var pendiente = depInfo?.Pending ?? 0m;
            var resolvedClientName = !string.IsNullOrWhiteSpace(depInfo?.ClientName)
                ? depInfo.ClientName
                : (appList.Select(a => a.ClienteNombre).FirstOrDefault() ?? string.Empty);

            return new CollectionMonthlyCutoffRowLegacyDto(
                key.BeneficiarioId,
                resolvedClientName,
                key.Bank,
                w1,
                w2,
                w3,
                w4,
                w5,
                cobrado,
                depositado,
                pendiente);
        }).ToList();

        return Result<CollectionMonthlyCutoffReportResultLegacyDto>.Success(
            new CollectionMonthlyCutoffReportResultLegacyDto(
                companyId,
                start,
                end,
                rows.Sum(r => r.CobradoMes),
                rows.Sum(r => r.DepositadoMes),
                rows.Sum(r => r.PendienteMes),
                rows.Sum(r => r.Week1Amount),
                rows.Sum(r => r.Week2Amount),
                rows.Sum(r => r.Week3Amount),
                rows.Sum(r => r.Week4Amount),
                rows.Sum(r => r.Week5Amount),
                rows.Count,
                rows));
    }

    public async Task<Result<CollectionWeeklyCutoffReportResultLegacyDto>> QueryCollectionWeeklyCutoffReportLegacyAsync(
        int companyId,
        DateTime? startDateUtc = null,
        DateTime? endDateUtc = null,
        int? clientId = null,
        string? clientName = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<CollectionWeeklyCutoffReportResultLegacyDto>.Failure("CompanyId debe ser mayor a 0.", "VALIDATION_ERROR");

        // Legacy default window (brwReporteCobranzaCorteSemanal.aspx.cs L25-26): Today-7d .. Today
        var endBase = (endDateUtc ?? DateTime.UtcNow).Date;
        var start = NormalizeUtcStart(startDateUtc ?? endBase.AddDays(-7));
        var end = NormalizeUtcEnd(endDateUtc ?? endBase);

        var query = _context.CustomerPaymentApplicationRecords
            .AsNoTracking()
            .Include(a => a.Deposito)
            .Where(a => !a.IsDeleted
                && a.CompanyId == companyId
                && a.Estatus != "Cancelado"
                && a.FechaAplicacion >= start
                && a.FechaAplicacion <= end);

        if (clientId is > 0)
            query = query.Where(a => a.BeneficiarioId == clientId.Value);

        if (!string.IsNullOrWhiteSpace(clientName))
        {
            var term = clientName.Trim();
            query = query.Where(a => a.ClienteNombre.Contains(term));
        }

        var rows = await query
            .OrderByDescending(a => a.FechaAplicacion)
            .ThenByDescending(a => a.Id)
            .ToListAsync(ct);

        var culture = CultureInfo.GetCultureInfo("es-MX");
        var items = rows.Select(a => new CollectionWeeklyCutoffItemLegacyDto(
            a.Id,
            a.DepositoId,
            a.Folio,
            a.Deposito?.Folio ?? string.Empty,
            a.BeneficiarioId,
            a.ClienteNombre,
            a.Deposito?.BancoNombre ?? string.Empty,
            a.FechaAplicacion,
            a.FechaAplicacion.ToString("ddd dd/MM", culture),
            a.MontoTotalAplicado,
            a.SaldoRestanteDeposito,
            a.Estatus)).ToList();

        return Result<CollectionWeeklyCutoffReportResultLegacyDto>.Success(
            new CollectionWeeklyCutoffReportResultLegacyDto(
                companyId,
                start,
                end,
                items.Sum(i => i.MontoAplicado),
                items.Count,
                items));
    }
}
