using System;
using System.Collections.Generic;
using System.Linq;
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
    public async Task<Result<List<FuelVoucherChargeReconciliationDto>>> GetReconciliationsAsync(int companyId, CancellationToken ct = default)
    {
        try
        {
            var recons = await _dbContext.FuelVoucherChargeReconciliations
                .Include(r => r.FuelVoucher)
                .Include(r => r.FuelCharge)
                .Where(r => r.CompanyId == companyId && !r.IsDeleted)
                .OrderByDescending(r => r.Id)
                .ToListAsync(ct);

            var dtos = recons.Select(r => new FuelVoucherChargeReconciliationDto(
                r.Id,
                r.CompanyId,
                r.ReconciliationFolio,
                r.FuelVoucherId,
                r.FuelVoucher?.Folio ?? string.Empty,
                r.FuelChargeId,
                r.FuelCharge?.Folio ?? string.Empty,
                r.VoucherLiters,
                r.ChargedLiters,
                r.LiterVariance,
                r.VoucherAmount,
                r.ChargedAmount,
                r.AmountVariance,
                r.Status,
                r.ChargeToDriver,
                r.AmountChargedToDriver,
                r.DiscrepancyReason,
                r.EvaluatedBy,
                r.EvaluatedAtUtc
            )).ToList();

            return Result<List<FuelVoucherChargeReconciliationDto>>.Success(dtos);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al consultar conciliaciones de combustible");
            return Result<List<FuelVoucherChargeReconciliationDto>>.Failure("Error al consultar conciliaciones de combustible.");
        }
    }

    public async Task<Result<FuelVoucherChargeReconciliationDto>> ReconcileFuelChargeAsync(ReconcileFuelChargeDto dto, CancellationToken ct = default)
    {
        try
        {
            var voucher = await _dbContext.DieselFuelVouchers
                .FirstOrDefaultAsync(v => v.Id == dto.FuelVoucherId && v.CompanyId == dto.CompanyId && !v.IsDeleted, ct);
            if (voucher == null)
                return Result<FuelVoucherChargeReconciliationDto>.Failure("El vale indicado no existe.");

            var charge = await _dbContext.FuelCharges
                .FirstOrDefaultAsync(c => c.Id == dto.FuelChargeId && c.CompanyId == dto.CompanyId && !c.IsDeleted, ct);
            if (charge == null)
                return Result<FuelVoucherChargeReconciliationDto>.Failure("La carga indicada no existe.");

            var policy = _policyProvider.GetPolicy<IFuelAndDieselPolicy>(dto.CompanyId);

            bool isAllowed = policy.IsFuelChargeReconciliationAllowed(
                voucher.AuthorizedLiters,
                charge.LitersCharged,
                out var variance,
                out var reqApproval,
                out var validationMsg);

            var recCount = await _dbContext.FuelVoucherChargeReconciliations.CountAsync(r => r.CompanyId == dto.CompanyId, ct);
            var recFolio = $"REC-{DateTime.UtcNow.Year}-{(recCount + 1):D4}";

            decimal voucherAmt = voucher.EstimatedTotalAmount;
            decimal chargeAmt = charge.TotalAmount;
            decimal amtVariance = chargeAmt - voucherAmt;

            FuelReconciliationStatus recStatus;
            if (variance == 0.0m)
                recStatus = FuelReconciliationStatus.Exacto;
            else if (isAllowed)
                recStatus = FuelReconciliationStatus.ConDiferenciaTolerada;
            else
                recStatus = FuelReconciliationStatus.ExcedenteNoAutorizado;

            decimal chargedToDriver = 0m;
            if (dto.ChargeExcessToDriver && amtVariance > 0)
            {
                chargedToDriver = amtVariance;
            }

            var recon = new FuelVoucherChargeReconciliation
            {
                CompanyId = dto.CompanyId,
                ReconciliationFolio = recFolio,
                FuelVoucherId = voucher.Id,
                FuelChargeId = charge.Id,
                VoucherLiters = voucher.AuthorizedLiters,
                ChargedLiters = charge.LitersCharged,
                LiterVariance = variance,
                VoucherAmount = voucherAmt,
                ChargedAmount = chargeAmt,
                AmountVariance = amtVariance,
                Status = recStatus,
                ChargeToDriver = dto.ChargeExcessToDriver,
                AmountChargedToDriver = chargedToDriver,
                DiscrepancyReason = dto.DiscrepancyReason ?? validationMsg,
                EvaluatedBy = dto.EvaluatedBy,
                EvaluatedAtUtc = DateTime.UtcNow,
                CreatedBy = dto.EvaluatedBy,
                CreatedAtUtc = DateTime.UtcNow
            };

            charge.FuelVoucherId = voucher.Id;
            charge.Status = recStatus == FuelReconciliationStatus.ExcedenteNoAutorizado
                ? FuelChargeStatus.Observado
                : FuelChargeStatus.ConciliadoTotal;

            voucher.Status = FuelVoucherStatus.Conciliado;

            _dbContext.FuelVoucherChargeReconciliations.Add(recon);
            await _dbContext.SaveChangesAsync(ct);

            var resDto = new FuelVoucherChargeReconciliationDto(
                recon.Id,
                recon.CompanyId,
                recon.ReconciliationFolio,
                voucher.Id,
                voucher.Folio,
                charge.Id,
                charge.Folio,
                recon.VoucherLiters,
                recon.ChargedLiters,
                recon.LiterVariance,
                recon.VoucherAmount,
                recon.ChargedAmount,
                recon.AmountVariance,
                recon.Status,
                recon.ChargeToDriver,
                recon.AmountChargedToDriver,
                recon.DiscrepancyReason,
                recon.EvaluatedBy,
                recon.EvaluatedAtUtc
            );

            return Result<FuelVoucherChargeReconciliationDto>.Success(resDto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al conciliar vale {VoucherId} con carga {ChargeId}", dto.FuelVoucherId, dto.FuelChargeId);
            return Result<FuelVoucherChargeReconciliationDto>.Failure("Error al procesar la conciliación de combustible.");
        }
    }

    public async Task<Result<int>> DisperseChargesToSettlementAsync(DisperseFuelToSettlementDto dto, CancellationToken ct = default)
    {
        try
        {
            var charges = await _dbContext.FuelCharges
                .Where(c => dto.FuelChargeIds.Contains(c.Id) && c.CompanyId == dto.CompanyId && !c.IsDeleted)
                .ToListAsync(ct);

            if (charges.Count == 0)
                return Result<int>.Failure("No se encontraron cargas válidas para dispersar a liquidación.");

            int updated = 0;
            foreach (var ch in charges)
            {
                ch.Status = FuelChargeStatus.DispersadoLiquidacion;
                ch.SettlementFolio = dto.SettlementFolio;
                ch.DispersedAtUtc = DateTime.UtcNow;
                ch.UpdatedAtUtc = DateTime.UtcNow;
                ch.UpdatedBy = dto.DispersedBy;
                updated++;
            }

            await _dbContext.SaveChangesAsync(ct);
            return Result<int>.Success(updated);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al dispersar cargas a liquidación {Settlement}", dto.SettlementFolio);
            return Result<int>.Failure("Error al dispersar consumos a liquidación.");
        }
    }

    public async Task<Result<List<FuelStationConvenioDto>>> GetFuelStationsAsync(int companyId, bool? activeOnly = null, CancellationToken ct = default)
    {
        try
        {
            var query = _dbContext.FuelStationConvenios
                .Where(s => s.CompanyId == companyId && !s.IsDeleted);

            if (activeOnly.HasValue && activeOnly.Value)
            {
                query = query.Where(s => s.IsActive);
            }

            var stations = await query.OrderBy(s => s.Name).ToListAsync(ct);

            var dtos = stations.Select(s => new FuelStationConvenioDto(
                s.Id,
                s.CompanyId,
                s.StationCode,
                s.Name,
                s.ProviderType,
                s.CorporateName,
                s.TaxIdRfc,
                s.Address,
                s.City,
                s.State,
                s.ContactPhone,
                s.ContactEmail,
                s.AgreedDieselPrice,
                s.AgreedUreaPrice,
                s.CorporateDiscountPerLiter,
                s.Latitude,
                s.Longitude,
                s.IsActive,
                s.OperatingHours,
                s.Notes
            )).ToList();

            return Result<List<FuelStationConvenioDto>>.Success(dtos);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al consultar estaciones de combustible");
            return Result<List<FuelStationConvenioDto>>.Failure("Error al consultar estaciones de servicio.");
        }
    }

    public async Task<Result<FuelStationConvenioDto>> CreateFuelStationAsync(CreateFuelStationDto dto, string user, CancellationToken ct = default)
    {
        try
        {
            var station = new FuelStationConvenio
            {
                CompanyId = dto.CompanyId,
                StationCode = dto.StationCode,
                Name = dto.Name,
                ProviderType = dto.ProviderType,
                CorporateName = dto.CorporateName,
                TaxIdRfc = dto.TaxIdRfc,
                Address = dto.Address,
                City = dto.City,
                State = dto.State,
                ContactPhone = dto.ContactPhone,
                ContactEmail = dto.ContactEmail,
                AgreedDieselPrice = dto.AgreedDieselPrice,
                AgreedUreaPrice = dto.AgreedUreaPrice,
                CorporateDiscountPerLiter = dto.CorporateDiscountPerLiter,
                Latitude = dto.Latitude,
                Longitude = dto.Longitude,
                OperatingHours = dto.OperatingHours,
                Notes = dto.Notes,
                IsActive = true,
                CreatedBy = user,
                CreatedAtUtc = DateTime.UtcNow
            };

            _dbContext.FuelStationConvenios.Add(station);
            await _dbContext.SaveChangesAsync(ct);

            var resDto = new FuelStationConvenioDto(
                station.Id,
                station.CompanyId,
                station.StationCode,
                station.Name,
                station.ProviderType,
                station.CorporateName,
                station.TaxIdRfc,
                station.Address,
                station.City,
                station.State,
                station.ContactPhone,
                station.ContactEmail,
                station.AgreedDieselPrice,
                station.AgreedUreaPrice,
                station.CorporateDiscountPerLiter,
                station.Latitude,
                station.Longitude,
                station.IsActive,
                station.OperatingHours,
                station.Notes
            );

            return Result<FuelStationConvenioDto>.Success(resDto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al crear estación de servicio {Code}", dto.StationCode);
            return Result<FuelStationConvenioDto>.Failure("Error al crear estación de servicio.");
        }
    }

    public async Task<Result<FuelStationConvenioDto>> UpdateFuelStationAsync(int companyId, int id, CreateFuelStationDto dto, string user, CancellationToken ct = default)
    {
        try
        {
            var station = await _dbContext.FuelStationConvenios
                .FirstOrDefaultAsync(s => s.Id == id && s.CompanyId == companyId && !s.IsDeleted, ct);

            if (station == null)
                return Result<FuelStationConvenioDto>.Failure("La estación solicitada no existe.");

            station.StationCode = dto.StationCode;
            station.Name = dto.Name;
            station.ProviderType = dto.ProviderType;
            station.CorporateName = dto.CorporateName;
            station.TaxIdRfc = dto.TaxIdRfc;
            station.Address = dto.Address;
            station.City = dto.City;
            station.State = dto.State;
            station.ContactPhone = dto.ContactPhone;
            station.ContactEmail = dto.ContactEmail;
            station.AgreedDieselPrice = dto.AgreedDieselPrice;
            station.AgreedUreaPrice = dto.AgreedUreaPrice;
            station.CorporateDiscountPerLiter = dto.CorporateDiscountPerLiter;
            station.Latitude = dto.Latitude;
            station.Longitude = dto.Longitude;
            station.OperatingHours = dto.OperatingHours;
            station.Notes = dto.Notes;
            station.UpdatedAtUtc = DateTime.UtcNow;
            station.UpdatedBy = user;

            await _dbContext.SaveChangesAsync(ct);

            var resDto = new FuelStationConvenioDto(
                station.Id,
                station.CompanyId,
                station.StationCode,
                station.Name,
                station.ProviderType,
                station.CorporateName,
                station.TaxIdRfc,
                station.Address,
                station.City,
                station.State,
                station.ContactPhone,
                station.ContactEmail,
                station.AgreedDieselPrice,
                station.AgreedUreaPrice,
                station.CorporateDiscountPerLiter,
                station.Latitude,
                station.Longitude,
                station.IsActive,
                station.OperatingHours,
                station.Notes
            );

            return Result<FuelStationConvenioDto>.Success(resDto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al actualizar estación de servicio {Id}", id);
            return Result<FuelStationConvenioDto>.Failure("Error al actualizar estación de servicio.");
        }
    }
}
