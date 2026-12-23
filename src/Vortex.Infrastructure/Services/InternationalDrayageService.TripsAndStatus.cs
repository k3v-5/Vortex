using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Common.Results;
using Vortex.Application.Dtos;
using Vortex.Application.Interfaces;
using Vortex.Application.Tenancy;
using Vortex.Application.Validators;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Vortex.Infrastructure.Services;

public partial class InternationalDrayageService
{
    public async Task<Result<DrayageTransferTripDto>> CreateTransferTripAsync(CreateDrayageTransferTripDto dto, string user, CancellationToken cancellationToken = default)
    {
        var valResult = await _createTripValidator.ValidateAsync(dto, cancellationToken);
        if (!valResult.IsValid)
            return Result<DrayageTransferTripDto>.Failure(string.Join(" | ", valResult.Errors.Select(e => e.ErrorMessage)));

        var companyId = GetCurrentCompanyId();
        var policy = _policyProvider.GetPolicy<IInternationalDrayagePolicy>(companyId);

        var countToday = await _context.DrayageTransferTrips.CountAsync(x => x.CompanyId == companyId, cancellationToken);
        var folio = $"TRF-{DateTime.UtcNow:yyyy}-{countToday + 1:D5}";

        var rate = dto.RateAmount > 0 ? dto.RateAmount : policy.StandardBridgeCrossingRateUsd;
        if (dto.CargoType == "VACIA" && policy.StandardEmptyTrailerDiscountPercent > 0)
        {
            var discount = Math.Round(rate * (policy.StandardEmptyTrailerDiscountPercent / 100m), 2);
            rate = Math.Max(0m, rate - discount);
        }

        var entity = new DrayageTransferTrip
        {
            CompanyId = companyId,
            Folio = folio,
            TransferType = dto.TransferType,
            Requestor = dto.Requestor,
            TransferDateUtc = dto.TransferDateUtc,
            CargoType = dto.CargoType,
            TrailerId = dto.TrailerId,
            TrailerEconomicNumber = dto.TrailerEconomicNumber,
            TrailerLine = dto.TrailerLine,
            TractorId = dto.TractorId,
            TractorEconomicNumber = dto.TractorEconomicNumber,
            DriverId = dto.DriverId,
            DriverFullName = dto.DriverFullName,
            IsCompanyOwnedUnit = dto.IsCompanyOwnedUnit,
            DrayageCarrierSupplierId = dto.DrayageCarrierSupplierId,
            DrayageCarrierSupplierName = dto.DrayageCarrierSupplierName,
            CustomerId = dto.CustomerId,
            CustomerName = dto.CustomerName,
            ServiceOrderId = dto.ServiceOrderId,
            OriginFacilityId = dto.OriginFacilityId,
            OriginFacilityName = dto.OriginFacilityName,
            DestinationFacilityId = dto.DestinationFacilityId,
            DestinationFacilityName = dto.DestinationFacilityName,
            CustomsBrokerId = dto.CustomsBrokerId,
            CustomsBrokerName = dto.CustomsBrokerName,
            CustomsBrokerPatent = dto.CustomsBrokerPatent,
            CustomsPort = dto.CustomsPort,
            InternationalBridgeName = dto.InternationalBridgeName,
            RateAmount = rate,
            Currency = dto.Currency,
            ExchangeRate = dto.ExchangeRate,
            CrossBorderBridgeTollAmountUsd = dto.CrossBorderBridgeTollAmountUsd,
            TripStatus = "PENDIENTE",
            DodaBarcodeSat = dto.DodaBarcodeSat,
            CbpAceManifestNumber = dto.CbpAceManifestNumber,
            InBondNumber = dto.InBondNumber,
            Notes = dto.Notes,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = user
        };

        _context.DrayageTransferTrips.Add(entity);
        await _context.SaveChangesAsync(cancellationToken);

        return await GetTransferTripByIdAsync(entity.Id, cancellationToken);
    }

    public async Task<Result<DrayageTransferTripDto>> UpdateTripStatusAsync(int id, UpdateDrayageTransferTripStatusDto dto, string user, CancellationToken cancellationToken = default)
    {
        var valResult = await _updateTripStatusValidator.ValidateAsync(dto, cancellationToken);
        if (!valResult.IsValid)
            return Result<DrayageTransferTripDto>.Failure(string.Join(" | ", valResult.Errors.Select(e => e.ErrorMessage)));

        var companyId = GetCurrentCompanyId();
        var entity = await _context.DrayageTransferTrips.FirstOrDefaultAsync(x => x.Id == id && x.CompanyId == companyId, cancellationToken);
        if (entity == null)
            return Result<DrayageTransferTripDto>.Failure($"No se encontró el viaje transfer {id}.");

        entity.TripStatus = dto.NewStatus;
        entity.UpdatedAtUtc = DateTime.UtcNow;
        entity.UpdatedBy = user;

        if (dto.NewStatus == "FALSO_FLETE")
        {
            entity.IsFalseFreight = true;
            entity.FalseFreightReason = dto.Reason;
            entity.FalseFreightRecordedAtUtc = DateTime.UtcNow;
        }

        if (!string.IsNullOrWhiteSpace(dto.DodaBarcodeSat))
            entity.DodaBarcodeSat = dto.DodaBarcodeSat;

        if (!string.IsNullOrWhiteSpace(dto.CbpAceManifestNumber))
            entity.CbpAceManifestNumber = dto.CbpAceManifestNumber;

        await _context.SaveChangesAsync(cancellationToken);

        return await GetTransferTripByIdAsync(entity.Id, cancellationToken);
    }

}
