using System;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class FuelDieselService
{
    public async Task<Result<FuelLoadResultWave15Dto>> RegisterFuelStationLayoutOrLoadWave15Async(
        int companyId, FuelStationLayoutOrLoadWave15Request request, string user = "system", CancellationToken ct = default)
    {
        var subtotal = decimal.Round(request.Liters * request.UnitPrice, 2);
        var iva = decimal.Round(subtotal * 0.16m, 2);
        var total = decimal.Round(subtotal + iva, 2);

        if (request.BorderPrice > 0m || string.Equals(request.Mode, "LAYOUT", StringComparison.OrdinalIgnoreCase))
        {
            _context.FuelDieselCostPriceRecords.Add(new FuelDieselCostPriceRecord
            {
                CompanyId = companyId,
                PriceDate = DateTime.UtcNow,
                FuelType = "Diesel",
                InteriorCost = request.UnitPrice,
                BorderCost = request.BorderPrice > 0m ? request.BorderPrice : request.UnitPrice,
                SupplierName = request.StationName.Trim(),
                Status = "CARGADO",
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = user
            });
        }

        var voucher = new DieselFuelVoucher
        {
            CompanyId = companyId,
            Folio = $"DSL-{DateTime.UtcNow:yyyyMMddHHmmssfff}",
            UnitId = request.UnitId > 0 ? request.UnitId : 1,
            UnitCode = request.UnitCode.Trim(),
            DriverId = 1,
            DriverFullName = user,
            StationId = 1,
            StationName = request.StationName.Trim(),
            FuelType = "Diesel",
            AuthorizedLiters = request.Liters,
            UnitPrice = request.UnitPrice,
            SubtotalAmount = subtotal,
            IvaAmount = iva,
            EstimatedTotalAmount = total,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = user
        };
        _context.DieselFuelVouchers.Add(voucher);
        await _context.SaveChangesAsync(ct);

        return Result<FuelLoadResultWave15Dto>.Success(new FuelLoadResultWave15Dto(
            voucher.Id, voucher.Folio, subtotal, iva, total));
    }
}
