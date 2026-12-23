using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class FuelDieselService
{
    public async Task<Result<int>> ReconcileFuelChargeToVoucherWave16Async(
        int companyId, ReconcileDieselVoucherWave16Request request, string user = "system", CancellationToken ct = default)
    {
        if (!request.FuelVoucherId.HasValue || request.FuelVoucherId.Value <= 0)
            return Result<int>.Failure("Debe seleccionar primero un factura.", "FUEL_VOUCHER_REQUIRED");

        var voucher = await _context.DieselFuelVouchers
            .FirstOrDefaultAsync(x => x.Id == request.FuelVoucherId.Value && x.CompanyId == companyId && !x.IsDeleted, ct);
        if (voucher == null)
            return Result<int>.Failure("Vale de diesel no encontrado.", "FUEL_VOUCHER_NOT_FOUND");

        var sub = decimal.Round(request.Liters * request.UnitPrice, 2);
        var iva = decimal.Round(sub * 0.16m, 2);
        var total = decimal.Round(sub + iva, 2);

        var charge = new FuelCharge
        {
            CompanyId = companyId,
            Folio = $"CHG-{DateTime.UtcNow:yyyyMMddHHmmssfff}",
            FuelVoucherId = voucher.Id,
            UnitId = request.UnitId > 0 ? request.UnitId : voucher.UnitId,
            UnitCode = request.UnitCode.Trim(),
            DriverId = voucher.DriverId,
            DriverFullName = voucher.DriverFullName,
            StationId = voucher.StationId,
            StationName = voucher.StationName,
            TicketNumber = request.TicketNumber.Trim(),
            LitersCharged = request.Liters,
            UnitPrice = request.UnitPrice,
            SubtotalAmount = sub,
            IvaAmount = iva,
            TotalAmount = total,
            Notes = $"Conciliado con vale {voucher.Folio}",
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = user
        };
        _context.FuelCharges.Add(charge);
        await _context.SaveChangesAsync(ct);

        return Result<int>.Success(charge.Id);
    }
}
