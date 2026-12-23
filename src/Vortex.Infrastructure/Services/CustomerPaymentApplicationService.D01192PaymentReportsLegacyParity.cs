using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Infrastructure.Services;

public partial class CustomerPaymentApplicationService
{
    public async Task<Result<CollectionApplicationReportResultLegacyDto>> QueryCollectionApplicationsReportLegacyAsync(
        int companyId,
        DateTime? startDateUtc = null,
        DateTime? endDateUtc = null,
        int? clientId = null,
        string? bankName = null,
        string? invoiceFolio = null,
        string? paymentFolio = null,
        string? clientName = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<CollectionApplicationReportResultLegacyDto>.Failure("CompanyId debe ser mayor a 0.", "VALIDATION_ERROR");

        // Legacy default window (brwReporteAplicacionCobranza.aspx.cs L25-26): Today-7d .. Today
        var endBase = (endDateUtc ?? DateTime.UtcNow).Date;
        var start = NormalizeUtcStart(startDateUtc ?? endBase.AddDays(-7));
        var end = NormalizeUtcEnd(endDateUtc ?? endBase);

        var query = _context.CustomerPaymentApplicationItemRecords
            .AsNoTracking()
            .Where(item => item.Aplicacion != null
                && !item.Aplicacion.IsDeleted
                && item.Aplicacion.CompanyId == companyId
                && item.Aplicacion.FechaAplicacion >= start
                && item.Aplicacion.FechaAplicacion <= end);

        if (clientId is > 0)
            query = query.Where(item => item.Aplicacion!.BeneficiarioId == clientId.Value);

        if (!string.IsNullOrWhiteSpace(paymentFolio))
        {
            var term = paymentFolio.Trim();
            query = query.Where(item => item.Aplicacion!.Folio.Contains(term));
        }

        if (!string.IsNullOrWhiteSpace(invoiceFolio))
        {
            var term = invoiceFolio.Trim();
            query = query.Where(item => item.FolioDR.Contains(term) || (item.SerieDR + item.FolioDR).Contains(term));
        }

        if (!string.IsNullOrWhiteSpace(clientName))
        {
            var term = clientName.Trim();
            query = query.Where(item => item.Aplicacion!.ClienteNombre.Contains(term));
        }

        if (!string.IsNullOrWhiteSpace(bankName))
        {
            var term = bankName.Trim();
            query = query.Where(item => item.Aplicacion!.Deposito != null && item.Aplicacion.Deposito.BancoNombre.Contains(term));
        }

        var rows = await query
            .OrderByDescending(item => item.Aplicacion!.FechaAplicacion)
            .ThenByDescending(item => item.Id)
            .Select(item => new CollectionApplicationReportItemLegacyDto(
                item.AplicacionId,
                item.Id,
                item.Aplicacion!.DepositoId,
                item.Aplicacion.Folio,
                item.Aplicacion.FechaAplicacion,
                item.Aplicacion.BeneficiarioId,
                item.Aplicacion.ClienteNombre,
                item.Aplicacion.Deposito != null ? item.Aplicacion.Deposito.BancoNombre : string.Empty,
                item.SerieDR,
                item.FolioDR,
                item.UuidFactura,
                item.ImpPagado,
                item.MonedaDR,
                item.Aplicacion.Estatus))
            .ToListAsync(ct);

        var totalPaid = rows.Sum(r => r.PaidAmount);
        return Result<CollectionApplicationReportResultLegacyDto>.Success(
            new CollectionApplicationReportResultLegacyDto(companyId, start, end, totalPaid, rows.Count, rows));
    }

    public async Task<Result<PaymentApplicationDetailReportResultLegacyDto>> QueryPaymentApplicationsReportLegacyAsync(
        int companyId,
        DateTime? startDateUtc = null,
        DateTime? endDateUtc = null,
        int? clientId = null,
        string? invoiceFolio = null,
        int? depositId = null,
        string? bankAccount = null,
        string? fiscalUuid = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<PaymentApplicationDetailReportResultLegacyDto>.Failure("CompanyId debe ser mayor a 0.", "VALIDATION_ERROR");

        // Legacy default window (brwReporteAplicacionPagos.aspx.cs L25-26): Today-30d .. Today
        var endBase = (endDateUtc ?? DateTime.UtcNow).Date;
        var start = NormalizeUtcStart(startDateUtc ?? endBase.AddDays(-30));
        var end = NormalizeUtcEnd(endDateUtc ?? endBase);

        var query = _context.CustomerPaymentApplicationItemRecords
            .AsNoTracking()
            .Where(item => item.Aplicacion != null
                && !item.Aplicacion.IsDeleted
                && item.Aplicacion.CompanyId == companyId
                && item.Aplicacion.FechaAplicacion >= start
                && item.Aplicacion.FechaAplicacion <= end);

        if (clientId is > 0)
            query = query.Where(item => item.Aplicacion!.BeneficiarioId == clientId.Value);

        if (depositId is > 0)
            query = query.Where(item => item.Aplicacion!.DepositoId == depositId.Value);

        if (!string.IsNullOrWhiteSpace(invoiceFolio))
        {
            var term = invoiceFolio.Trim();
            query = query.Where(item => item.FolioDR.Contains(term) || (item.SerieDR + item.FolioDR).Contains(term));
        }

        if (!string.IsNullOrWhiteSpace(bankAccount))
        {
            var term = bankAccount.Trim();
            query = query.Where(item => item.Aplicacion!.Deposito != null && item.Aplicacion.Deposito.CuentaBancaria.Contains(term));
        }

        if (!string.IsNullOrWhiteSpace(fiscalUuid))
        {
            var term = fiscalUuid.Trim();
            query = query.Where(item => item.UuidFactura.Contains(term)
                || (item.Aplicacion!.ComplementoPago != null && item.Aplicacion.ComplementoPago.UuidSat != null && item.Aplicacion.ComplementoPago.UuidSat.Contains(term)));
        }

        var rows = await query
            .OrderByDescending(item => item.Aplicacion!.FechaAplicacion)
            .ThenByDescending(item => item.Id)
            .Select(item => new PaymentApplicationDetailReportItemLegacyDto(
                item.AplicacionId,
                item.Id,
                item.Aplicacion!.DepositoId,
                item.Aplicacion.Deposito != null ? item.Aplicacion.Deposito.Folio : string.Empty,
                item.Aplicacion.Folio,
                item.Aplicacion.FechaAplicacion,
                item.Aplicacion.Deposito != null ? item.Aplicacion.Deposito.FechaDeposito : item.Aplicacion.FechaAplicacion,
                item.Aplicacion.BeneficiarioId,
                item.Aplicacion.ClienteNombre,
                item.Aplicacion.Deposito != null ? item.Aplicacion.Deposito.CuentaBancaria : string.Empty,
                item.FolioDR,
                item.UuidFactura,
                item.Aplicacion.ComplementoPago != null && item.Aplicacion.ComplementoPago.UuidSat != null
                    ? item.Aplicacion.ComplementoPago.UuidSat
                    : string.Empty,
                item.NumParcialidad,
                item.ImpSaldoAnt,
                item.ImpPagado,
                item.ImpSaldoInsoluto,
                item.BaseIva16,
                item.ImporteIva16,
                item.Aplicacion.Estatus))
            .ToListAsync(ct);

        return Result<PaymentApplicationDetailReportResultLegacyDto>.Success(
            new PaymentApplicationDetailReportResultLegacyDto(
                companyId,
                start,
                end,
                rows.Sum(r => r.PaidAmount),
                rows.Sum(r => r.RemainingBalance),
                rows.Count,
                rows));
    }

    private static DateTime NormalizeUtcStart(DateTime dt) =>
        DateTime.SpecifyKind(dt.Date, DateTimeKind.Utc);

    private static DateTime NormalizeUtcEnd(DateTime dt) =>
        DateTime.SpecifyKind(dt.TimeOfDay == TimeSpan.Zero ? dt.Date.AddDays(1).AddTicks(-1) : dt, DateTimeKind.Utc);
}
