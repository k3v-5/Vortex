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
    public async Task<Result<LegacyPickActionResultWave07Dto>> GetOrModifyAgreementPreFuelVoucherWave07Async(
        int companyId, AgreementPreFuelVoucherWave07Request request, string user = "system", CancellationToken ct = default)
    {
        var now = DateTime.UtcNow;
        var actor = string.IsNullOrWhiteSpace(user) ? "system" : user;

        if (request.Delete && request.VoucherId.HasValue)
        {
            var existing = await _context.DieselFuelVouchers
                .FirstOrDefaultAsync(v => v.Id == request.VoucherId.Value && v.CompanyId == companyId && !v.IsDeleted, ct);
            if (existing is null)
                return Result<LegacyPickActionResultWave07Dto>.Failure("Pre-vale diésel no encontrado.");
            existing.IsDeleted = true;
            existing.Status = FuelVoucherStatus.Cancelado;
            existing.DeletedAtUtc = now;
            existing.DeletedBy = actor;
            await _context.SaveChangesAsync(ct);
            return Result<LegacyPickActionResultWave07Dto>.Success(new LegacyPickActionResultWave07Dto(true, existing.Id, "Pre-vale diésel eliminado del convenio."));
        }

        if (request.AuthorizedLiters <= 0m)
            return Result<LegacyPickActionResultWave07Dto>.Failure("Debe indicar litros autorizados mayores a cero.");

        var voucher = new DieselFuelVoucher
        {
            CompanyId = companyId,
            Folio = $"CONV-VD-{now:yyyyMMddHHmmssfff}",
            UnitId = request.UnitId,
            UnitCode = request.UnitCode.Trim(),
            DriverId = request.DriverId,
            DriverFullName = request.DriverFullName.Trim(),
            StationId = 1,
            StationName = "AUTOCONSUMO CONVENIO",
            FuelType = "DIESEL",
            AuthorizedLiters = request.AuthorizedLiters,
            Status = FuelVoucherStatus.Borrador,
            Notes = request.Notes,
            CreatedAtUtc = now,
            CreatedBy = actor
        };
        _context.DieselFuelVouchers.Add(voucher);
        await _context.SaveChangesAsync(ct);
        return Result<LegacyPickActionResultWave07Dto>.Success(new LegacyPickActionResultWave07Dto(true, voucher.Id, "Pre-vale diésel agregado al convenio."));
    }
}
