using System;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;

namespace Vortex.Infrastructure.Services;

public partial class FuelAndDieselService
{
    public async Task<Result<FuelVoucherDto>> CreateFuelVoucherAsync(CreateFuelVoucherDto dto, string user, CancellationToken ct = default)
    {
        try
        {
            var policy = _policyProvider.GetPolicy<IFuelAndDieselPolicy>(dto.CompanyId);

            var lastCharge = await _dbContext.FuelCharges
                .Where(c => c.CompanyId == dto.CompanyId && c.UnitId == dto.UnitId && !c.IsDeleted)
                .OrderByDescending(c => c.Id)
                .FirstOrDefaultAsync(ct);

            decimal previousOdo = lastCharge?.Odometer ?? 0m;

            decimal subtotal = dto.AuthorizedLiters * dto.UnitPrice;
            decimal ieps = dto.AuthorizedLiters * 0.65m;
            decimal iva = (subtotal + ieps) * 0.16m;
            decimal total = subtotal + ieps + iva;

            var voucher = new DieselFuelVoucher
            {
                CompanyId = dto.CompanyId,
                UnitId = dto.UnitId,
                UnitCode = dto.UnitCode,
                DriverId = dto.DriverId,
                DriverFullName = dto.DriverFullName,
                TripId = dto.TripId,
                TripFolio = dto.TripFolio,
                StationId = dto.StationId,
                StationName = dto.StationName,
                FuelType = dto.FuelType,
                AuthorizedLiters = dto.AuthorizedLiters,
                UnitPrice = dto.UnitPrice,
                SubtotalAmount = subtotal,
                IepsAmount = ieps,
                IvaAmount = iva,
                EstimatedTotalAmount = total,
                Odometer = dto.Odometer,
                IsFullTankAllowed = dto.IsFullTankAllowed,
                Status = FuelVoucherStatus.Emitido,
                Notes = dto.Notes,
                CreatedBy = user,
                CreatedAtUtc = DateTime.UtcNow
            };

            if (!policy.IsFuelVoucherAllowed(voucher, previousOdo, out var policyError))
            {
                return Result<FuelVoucherDto>.Failure(policyError);
            }

            var count = await _dbContext.DieselFuelVouchers.CountAsync(v => v.CompanyId == dto.CompanyId, ct);
            voucher.Folio = $"VAL-{DateTime.UtcNow.Year}-{(count + 1):D4}";

            var rawSig = $"{voucher.CompanyId}:{voucher.Folio}:{voucher.UnitCode}:{voucher.AuthorizedLiters}:{voucher.EstimatedTotalAmount}:{voucher.CreatedAtUtc:O}";
            voucher.DigitalSecurityHashSha256 = Vortex.Common.Security.AuditDigestHelper.ComputeHexUpper(rawSig);

            _dbContext.DieselFuelVouchers.Add(voucher);
            await _dbContext.SaveChangesAsync(ct);

            return Result<FuelVoucherDto>.Success(MapVoucherToDto(voucher));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al crear vale de combustible para unidad {Unit}", dto.UnitCode);
            return Result<FuelVoucherDto>.Failure("Error al crear vale de combustible.");
        }
    }

    public async Task<Result<FuelVoucherDto>> AuthorizeFuelVoucherAsync(AuthorizeFuelVoucherDto dto, CancellationToken ct = default)
    {
        try
        {
            var voucher = await _dbContext.DieselFuelVouchers
                .FirstOrDefaultAsync(v => v.Id == dto.VoucherId && !v.IsDeleted, ct);

            if (voucher == null)
                return Result<FuelVoucherDto>.Failure("El vale no existe.");

            if (!dto.Approved)
            {
                voucher.Status = FuelVoucherStatus.Cancelado;
                voucher.CancellationReason = $"Rechazado por supervisión: {dto.Reason}";
            }
            else
            {
                voucher.Status = FuelVoucherStatus.Autorizado;
                voucher.RequiresApproval = false;
                voucher.ApprovedBy = dto.AuthorizedBy;
                voucher.ApprovedAtUtc = DateTime.UtcNow;
            }

            voucher.UpdatedAtUtc = DateTime.UtcNow;
            voucher.UpdatedBy = dto.AuthorizedBy;

            await _dbContext.SaveChangesAsync(ct);
            return Result<FuelVoucherDto>.Success(MapVoucherToDto(voucher));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al autorizar vale {Id}", dto.VoucherId);
            return Result<FuelVoucherDto>.Failure("Error al autorizar vale de combustible.");
        }
    }

    public async Task<Result<bool>> CancelFuelVoucherAsync(CancelFuelVoucherDto dto, CancellationToken ct = default)
    {
        try
        {
            var voucher = await _dbContext.DieselFuelVouchers
                .FirstOrDefaultAsync(v => v.Id == dto.VoucherId && !v.IsDeleted, ct);

            if (voucher == null)
                return Result<bool>.Failure("El vale no existe.");

            if (voucher.Status == FuelVoucherStatus.Surtido || voucher.Status == FuelVoucherStatus.Conciliado)
                return Result<bool>.Failure("No se puede cancelar un vale que ya ha sido surtido o conciliado en estación.");

            voucher.Status = FuelVoucherStatus.Cancelado;
            voucher.CancellationReason = dto.CancellationReason;
            voucher.UpdatedAtUtc = DateTime.UtcNow;
            voucher.UpdatedBy = dto.User;

            await _dbContext.SaveChangesAsync(ct);
            return Result<bool>.Success(true);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al cancelar vale {Id}", dto.VoucherId);
            return Result<bool>.Failure("Error al cancelar vale de combustible.");
        }
    }
}
