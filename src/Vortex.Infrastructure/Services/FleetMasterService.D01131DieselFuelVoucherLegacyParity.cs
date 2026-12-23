// —————————————————————————————————————————————————————————————————————————————
// <copyright file="FleetMasterService.D01131DieselFuelVoucherLegacyParity.cs" company="Vortex">
// Copyright (c) Vortex. All rights reserved.
// </copyright>
// —————————————————————————————————————————————————————————————————————————————

using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services
{
    public partial class FleetMasterService
    {
        public async Task<Result<DieselFuelVoucherInfoDto>> GetDieselFuelVoucherInfoAsync(
            DieselFuelVoucherInfoRequestDto request,
            CancellationToken ct = default)
        {
            if (request.CompanyId <= 0)
            {
                return Result<DieselFuelVoucherInfoDto>.Failure("El identificador de empresa debe ser mayor a cero.");
            }

            if (request.VoucherId <= 0)
            {
                return Result<DieselFuelVoucherInfoDto>.Failure("El identificador de vale debe ser mayor a cero.");
            }

            var record = await _context.DieselFuelVoucherAuthorizationRecords
                .AsNoTracking()
                .FirstOrDefaultAsync(v => v.CompanyId == request.CompanyId && v.VoucherId == request.VoucherId && !v.IsDeleted, ct);

            if (record == null)
            {
                return Result<DieselFuelVoucherInfoDto>.Failure("No se encontró la información del vale de diésel.");
            }

            var canAuthorizeOrReject = record.Status == "PENDIENTE" && !record.CancelledAtUtc.HasValue;

            var dto = new DieselFuelVoucherInfoDto(
                record.Id,
                record.CompanyId,
                record.VoucherId,
                record.ProviderName,
                record.RelatedTripLogFolio,
                record.UnitNumber,
                record.OperatorCode,
                record.OperatorName,
                record.RequestingOperatorName,
                record.HologramCode,
                record.VoucherDate,
                record.ValidUntilDate,
                record.FuelType,
                record.RequestedLiters,
                record.VoucherAmount,
                record.IsTankFull,
                record.HasOperatorCharge,
                record.HasCgiDelivery,
                record.Comments,
                record.Status,
                canAuthorizeOrReject
            );

            return Result<DieselFuelVoucherInfoDto>.Success(dto);
        }

        public async Task<Result<bool>> AuthorizeDieselFuelVoucherAsync(
            AuthorizeDieselFuelVoucherRequestDto request,
            CancellationToken ct = default)
        {
            if (request.CompanyId <= 0)
            {
                return Result<bool>.Failure("El identificador de empresa debe ser mayor a cero.");
            }

            if (request.VoucherId <= 0)
            {
                return Result<bool>.Failure("El identificador de vale debe ser mayor a cero.");
            }

            var record = await _context.DieselFuelVoucherAuthorizationRecords
                .FirstOrDefaultAsync(v => v.CompanyId == request.CompanyId && v.VoucherId == request.VoucherId && !v.IsDeleted, ct);

            if (record == null)
            {
                return Result<bool>.Failure("No se encontró el vale de diésel para autorizar.");
            }

            if (record.Status != "PENDIENTE" || record.CancelledAtUtc.HasValue)
            {
                return Result<bool>.Failure("El vale de diésel ya fue procesado o se encuentra cancelado.");
            }

            var now = DateTime.UtcNow;
            record.Status = "AUTORIZADO";
            record.AuthorizedBy = request.AuthorizerUser;
            record.AuthorizedAtUtc = now;
            record.AuthorizationEmail = request.AuthorizationEmail;
            record.UpdatedAtUtc = now;
            record.UpdatedBy = request.AuthorizerUser;

            await _context.SaveChangesAsync(ct);
            return Result<bool>.Success(true);
        }

        public async Task<Result<bool>> RejectDieselFuelVoucherAsync(
            RejectDieselFuelVoucherRequestDto request,
            CancellationToken ct = default)
        {
            if (request.CompanyId <= 0)
            {
                return Result<bool>.Failure("El identificador de empresa debe ser mayor a cero.");
            }

            if (request.VoucherId <= 0)
            {
                return Result<bool>.Failure("El identificador de vale debe ser mayor a cero.");
            }

            var record = await _context.DieselFuelVoucherAuthorizationRecords
                .FirstOrDefaultAsync(v => v.CompanyId == request.CompanyId && v.VoucherId == request.VoucherId && !v.IsDeleted, ct);

            if (record == null)
            {
                return Result<bool>.Failure("No se encontró el vale de diésel para rechazar.");
            }

            var now = DateTime.UtcNow;
            record.Status = "RECHAZADO";
            record.CancelledAtUtc = now;
            record.AuthorizationEmail = request.AuthorizationEmail;
            record.UpdatedAtUtc = now;
            record.UpdatedBy = request.CancelledByUser;

            await _context.SaveChangesAsync(ct);
            return Result<bool>.Success(true);
        }
    }
}
