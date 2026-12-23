using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Common.Results;
using Vortex.Application.Features.FuelDiesel.DTOs;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;

namespace Vortex.Infrastructure.Services;

public partial class FuelDieselService
{
    public async Task<List<FuelLoadingEventDto>> GetLoadingEventsAsync(
        string? status = null,
        string? tripFolio = null,
        CancellationToken cancellationToken = default)
    {
        var query = _context.FuelLoadingEvents.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(status))
            query = query.Where(e => e.Status == status);

        if (!string.IsNullOrWhiteSpace(tripFolio))
            query = query.Where(e => e.TripFolio == tripFolio);

        var list = await query
            .OrderByDescending(e => e.FuelDateUtc)
            .ToListAsync(cancellationToken);

        return list.Select(MapToLoadingDto).ToList();
    }

    public async Task<Result<FuelLoadingEventDto>> CreateLoadingEventAsync(
        RegisterFuelLoadingEventRequest request,
        CancellationToken cancellationToken = default)
    {
        var policy = _policyProvider.GetPolicy<IFuelDieselPolicy>(CurrentCompanyId);

        if (request.PreviousOdometer.HasValue && request.PreviousOdometer.Value > 0)
        {
            var odoCheck = policy.ValidateOdometerProgression(request.PreviousOdometer.Value, request.OdometerAtLoading);
            if (!odoCheck.IsValid)
            {
                return Result<FuelLoadingEventDto>.Failure(odoCheck.Reason);
            }
        }

        decimal? kmTraveled = null;
        decimal? eff = null;

        if (request.PreviousOdometer.HasValue && request.PreviousOdometer.Value > 0)
        {
            kmTraveled = request.OdometerAtLoading - request.PreviousOdometer.Value;
            if (kmTraveled > 0 && request.LitersLoaded > 0)
            {
                eff = Math.Round(kmTraveled.Value / request.LitersLoaded, 4);
            }
        }

        var count = await _context.FuelLoadingEvents.CountAsync(cancellationToken);
        var loadingFolio = $"CARGA-DSL-{DateTime.UtcNow:yyyyMM}-{count + 1:D5}";
        var totalCost = Math.Round(request.LitersLoaded * request.CostPerLiter, 2);

        var loading = new FuelLoadingEvent
        {
            CompanyId = CurrentCompanyId,
            VoucherId = request.VoucherId,
            LoadingFolio = loadingFolio,
            VehicleCode = request.VehicleCode,
            DriverId = request.DriverId,
            DriverFullName = request.DriverFullName,
            TripFolio = request.TripFolio,
            FuelCardNumber = request.FuelCardNumber,
            TicketNumber = request.TicketNumber,
            AuthorizationCode = request.AuthorizationCode,
            GasStationId = request.GasStationId,
            GasStationName = request.GasStationName,
            FuelDateUtc = request.FuelDateUtc,
            LitersLoaded = request.LitersLoaded,
            CostPerLiter = request.CostPerLiter,
            TotalCost = totalCost,
            OdometerAtLoading = request.OdometerAtLoading,
            PreviousOdometer = request.PreviousOdometer,
            KilometersTraveled = kmTraveled,
            EfficiencyKmL = eff,
            Status = "PENDIENTE_CONCILIAR",
            IsFullTank = request.IsFullTank,
            Notes = request.Notes,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "PUMP_ATTENDANT"
        };

        _context.FuelLoadingEvents.Add(loading);

        if (request.VoucherId.HasValue && request.VoucherId.Value > 0)
        {
            var voucher = await _context.FuelDispatchVouchers
                .FirstOrDefaultAsync(v => v.Id == request.VoucherId.Value, cancellationToken);
            if (voucher != null)
            {
                voucher.Status = "CARGADO";
                voucher.ConfirmedLiters = request.LitersLoaded;
                voucher.UpdatedAtUtc = DateTime.UtcNow;
            }
        }

        await _context.SaveChangesAsync(cancellationToken);
        return Result<FuelLoadingEventDto>.Success(MapToLoadingDto(loading));
    }

    public async Task<List<FuelGasStationDispensaryDto>> GetGasStationsAsync(
        bool? onlyActive = true,
        CancellationToken cancellationToken = default)
    {
        var query = _context.FuelGasStationDispensaries.AsNoTracking().AsQueryable();

        if (onlyActive.HasValue && onlyActive.Value)
            query = query.Where(s => s.IsActive);

        var list = await query
            .OrderBy(s => s.StationName)
            .ToListAsync(cancellationToken);

        return list.Select(MapToStationDto).ToList();
    }

    public async Task<Result<FuelGasStationDispensaryDto>> CreateGasStationAsync(
        CreateGasStationRequest request,
        CancellationToken cancellationToken = default)
    {
        var station = new FuelGasStationDispensary
        {
            CompanyId = CurrentCompanyId,
            StationCode = request.StationCode,
            StationName = request.StationName,
            SupplierRfc = request.SupplierRfc.ToUpperInvariant(),
            SupplierCommercialName = request.SupplierCommercialName,
            CrePermitNumber = request.CrePermitNumber,
            HighwayLocation = request.HighwayLocation,
            State = request.State,
            Latitude = request.Latitude,
            Longitude = request.Longitude,
            HasDirectCreditAgreement = request.HasDirectCreditAgreement,
            AcceptsElectronicCard = request.AcceptsElectronicCard,
            AcceptsVoucherPaper = request.AcceptsVoucherPaper,
            ContactPhone = request.ContactPhone,
            ContactEmail = request.ContactEmail,
            IsActive = true,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "ADMIN"
        };

        _context.FuelGasStationDispensaries.Add(station);
        await _context.SaveChangesAsync(cancellationToken);

        return Result<FuelGasStationDispensaryDto>.Success(MapToStationDto(station));
    }

    public async Task<List<FuelPriceAgreementDto>> GetPriceAgreementsAsync(
        int? gasStationId = null,
        CancellationToken cancellationToken = default)
    {
        var query = _context.FuelPriceAgreements.AsNoTracking().AsQueryable();

        if (gasStationId.HasValue && gasStationId.Value > 0)
            query = query.Where(a => a.GasStationId == gasStationId.Value);

        var list = await query
            .OrderByDescending(a => a.EffectiveStartDateUtc)
            .ToListAsync(cancellationToken);

        return list.Select(MapToAgreementDto).ToList();
    }

    public async Task<Result<FuelPriceAgreementDto>> CreatePriceAgreementAsync(
        CreatePriceAgreementRequest request,
        CancellationToken cancellationToken = default)
    {
        var net = request.ContractedPricePerLiter - request.WholesaleDiscountPerLiter;
        var agreement = new FuelPriceAgreement
        {
            CompanyId = CurrentCompanyId,
            GasStationId = request.GasStationId,
            AgreementCode = request.AgreementCode,
            FuelType = request.FuelType,
            ContractedPricePerLiter = request.ContractedPricePerLiter,
            WholesaleDiscountPerLiter = request.WholesaleDiscountPerLiter,
            NetPricePerLiter = net,
            EffectiveStartDateUtc = request.EffectiveStartDateUtc,
            EffectiveEndDateUtc = request.EffectiveEndDateUtc,
            IsActive = true,
            Notes = request.Notes,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "PROCUREMENT"
        };

        _context.FuelPriceAgreements.Add(agreement);
        await _context.SaveChangesAsync(cancellationToken);

        return Result<FuelPriceAgreementDto>.Success(MapToAgreementDto(agreement));
    }
}
