using System;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Microsoft.EntityFrameworkCore;

namespace Vortex.Infrastructure.Services;

public partial class CartaPorteAddendaService
{
    public async Task<Result<CartaPorteDocumentDto>> CreateCartaPorteAsync(CreateCartaPorteDocumentDto dto, CancellationToken ct = default)
    {
        var policy = _policyProvider.GetPolicy<ICartaPorteAddendaPolicy>(dto.CompanyId);

        var idCcp = Guid.NewGuid().ToString("D").ToLowerInvariant();

        var vatAmount = Math.Round(dto.TotalFreightAmount * 0.16m, 2);
        var retentionAmount = Math.Round(dto.TotalFreightAmount * 0.04m, 2);

        var document = new CartaPorteDocument
        {
            CompanyId = dto.CompanyId,
            AssignmentOrderId = dto.AssignmentOrderId,
            Series = dto.Series.Trim().ToUpperInvariant(),
            Folio = dto.Folio.Trim(),
            CfdiType = dto.CfdiType,
            VersionCpp = policy.SatComplementVersion,
            IdCCP = idCcp,
            IssuedAtUtc = DateTime.UtcNow,
            IsInternationalTransport = dto.IsInternationalTransport,
            CustomsPortCode = dto.CustomsPortCode,
            TotalDistanceCoveredKm = dto.TotalDistanceCoveredKm,
            VehicleConfigurationCode = dto.VehicleConfigurationCode,
            VehicleLicensePlate = dto.VehicleLicensePlate.Trim().ToUpperInvariant(),
            TrailerLicensePlate = dto.TrailerLicensePlate?.Trim().ToUpperInvariant() ?? string.Empty,
            DriverFullName = dto.DriverFullName.Trim(),
            DriverRfc = dto.DriverRfc.Trim().ToUpperInvariant(),
            DriverLicenseNumber = dto.DriverLicenseNumber?.Trim().ToUpperInvariant() ?? string.Empty,
            CustomerBusinessName = dto.CustomerBusinessName.Trim(),
            CustomerRfc = dto.CustomerRfc.Trim().ToUpperInvariant(),
            TotalFreightAmount = dto.TotalFreightAmount,
            TotalVatAmount = vatAmount,
            TotalRetentionAmount = retentionAmount,
            Notes = dto.Notes?.Trim() ?? string.Empty,
            Status = CartaPorteStatus.Borrador
        };

        _context.CartaPorteDocuments.Add(document);
        await _context.SaveChangesAsync(ct);

        return Result<CartaPorteDocumentDto>.Success(MapToDto(document));
    }

    public async Task<Result<CartaPorteCargoItemDto>> CreateCargoItemAsync(AddCargoItemDto dto, CancellationToken ct = default)
    {
        var document = await _context.CartaPorteDocuments
            .Include(d => d.CargoItems)
            .FirstOrDefaultAsync(d => d.Id == dto.CartaPorteDocumentId, ct);

        if (document == null)
            return Result<CartaPorteCargoItemDto>.Failure("Documento de Carta Porte inexistente.");

        if (document.Status == CartaPorteStatus.Timbrada)
            return Result<CartaPorteCargoItemDto>.Failure("No se pueden agregar mercancías a una Carta Porte ya timbrada ante el SAT.");

        var policy = _policyProvider.GetPolicy<ICartaPorteAddendaPolicy>(document.CompanyId);

        var item = new CartaPorteCargoItem
        {
            CartaPorteDocumentId = dto.CartaPorteDocumentId,
            SatProductServiceCode = dto.SatProductServiceCode.Trim(),
            StccCode = dto.StccCode?.Trim(),
            Description = dto.Description.Trim(),
            Quantity = dto.Quantity,
            SatUnitCode = dto.SatUnitCode.Trim().ToUpperInvariant(),
            UnitMeasurementDescription = dto.UnitMeasurementDescription.Trim(),
            WeightInKg = dto.WeightInKg,
            IsHazardousMaterial = dto.IsHazardousMaterial,
            HazardousMaterialKey = dto.HazardousMaterialKey?.Trim(),
            PackagingTypeKey = dto.PackagingTypeKey?.Trim(),
            CustomsTariffFraction = dto.CustomsTariffFraction?.Trim(),
            ForeignTradeUuid = dto.ForeignTradeUuid?.Trim(),
            Currency = dto.Currency?.Trim().ToUpperInvariant() ?? "MXN",
            EstimatedCommercialValue = dto.EstimatedCommercialValue,
            DimensionsDimensionsCm = dto.DimensionsDimensionsCm?.Trim(),
            LogisticsBatchNumber = dto.LogisticsBatchNumber?.Trim()
        };

        var validation = policy.ValidateCargoItem(item);
        if (!validation.IsValid)
            return Result<CartaPorteCargoItemDto>.Failure(validation.Message);

        _context.CartaPorteCargoItems.Add(item);

        document.GrossWeightTotalKg += item.WeightInKg;
        document.TotalCargoItemsCount += 1;

        await _context.SaveChangesAsync(ct);

        return Result<CartaPorteCargoItemDto>.Success(new CartaPorteCargoItemDto(
            item.Id,
            item.CartaPorteDocumentId,
            item.SatProductServiceCode,
            item.StccCode,
            item.Description,
            item.Quantity,
            item.SatUnitCode,
            item.UnitMeasurementDescription,
            item.WeightInKg,
            item.IsHazardousMaterial,
            item.HazardousMaterialKey,
            item.PackagingTypeKey,
            item.CustomsTariffFraction,
            item.ForeignTradeUuid,
            item.Currency,
            item.EstimatedCommercialValue,
            item.DimensionsDimensionsCm,
            item.LogisticsBatchNumber
        ));
    }

    public async Task<Result<CartaPorteLocationStopDto>> CreateLocationStopAsync(AddLocationStopDto dto, CancellationToken ct = default)
    {
        var document = await _context.CartaPorteDocuments.FirstOrDefaultAsync(d => d.Id == dto.CartaPorteDocumentId, ct);
        if (document == null)
            return Result<CartaPorteLocationStopDto>.Failure("Carta Porte no encontrada.");

        if (document.Status == CartaPorteStatus.Timbrada)
            return Result<CartaPorteLocationStopDto>.Failure("No se pueden agregar paradas a una Carta Porte timbrada.");

        var location = new CartaPorteLocationStop
        {
            CartaPorteDocumentId = dto.CartaPorteDocumentId,
            LocationType = dto.LocationType.Trim(),
            SequenceOrder = dto.SequenceOrder,
            LocationIdSat = dto.LocationIdSat.Trim().ToUpperInvariant(),
            SenderReceiverRfc = dto.SenderReceiverRfc.Trim().ToUpperInvariant(),
            SenderReceiverName = dto.SenderReceiverName.Trim(),
            EstimatedDepartureArrivalUtc = dto.EstimatedDepartureArrivalUtc,
            DistanceCoveredKm = dto.DistanceCoveredKm,
            StreetAddress = dto.StreetAddress.Trim(),
            ExteriorNumber = dto.ExteriorNumber.Trim(),
            NeighborhoodColonia = dto.NeighborhoodColonia.Trim(),
            PostalCode = dto.PostalCode.Trim(),
            MunicipalityCity = dto.MunicipalityCity.Trim(),
            StateCodeSat = dto.StateCodeSat.Trim().ToUpperInvariant(),
            CountryCodeSat = dto.CountryCodeSat.Trim().ToUpperInvariant()
        };

        _context.CartaPorteLocationStops.Add(location);
        await _context.SaveChangesAsync(ct);

        return Result<CartaPorteLocationStopDto>.Success(new CartaPorteLocationStopDto(
            location.Id,
            location.CartaPorteDocumentId,
            location.LocationType,
            location.SequenceOrder,
            location.LocationIdSat,
            location.SenderReceiverRfc,
            location.SenderReceiverName,
            location.EstimatedDepartureArrivalUtc,
            location.DistanceCoveredKm,
            location.StreetAddress,
            location.ExteriorNumber,
            location.NeighborhoodColonia,
            location.PostalCode,
            location.MunicipalityCity,
            location.StateCodeSat,
            location.CountryCodeSat
        ));
    }

    public async Task<Result<CartaPorteDocumentDto>> StampCartaPorteAsync(StampCartaPorteDto dto, CancellationToken ct = default)
    {
        var document = await _context.CartaPorteDocuments
            .Include(d => d.CargoItems)
            .Include(d => d.LocationStops)
            .Include(d => d.CorporateAddenda)
            .FirstOrDefaultAsync(d => d.Id == dto.CartaPorteDocumentId, ct);

        if (document == null)
            return Result<CartaPorteDocumentDto>.Failure("Carta Porte no encontrada.");

        if (document.Status == CartaPorteStatus.Timbrada)
            return Result<CartaPorteDocumentDto>.Failure("La Carta Porte ya cuenta con timbre fiscal vigente del SAT.");

        if (!document.CargoItems.Any())
            return Result<CartaPorteDocumentDto>.Failure("No se puede timbrar la Carta Porte sin al menos una mercancía registrada.");

        if (!document.LocationStops.Any())
            return Result<CartaPorteDocumentDto>.Failure("Se requiere al menos el registro de una ubicación origen y destino.");

        var satUuid = Guid.NewGuid().ToString("D").ToUpperInvariant();
        var certNumber = "30001000000500003416";
        var digitalSeal = Convert.ToBase64String(SHA256.HashData(Encoding.UTF8.GetBytes($"{document.Folio}-{satUuid}-{document.IdCCP}")));
        var originalChain = $"||1.1|{satUuid}|{DateTime.UtcNow:yyyy-MM-ddTHH:mm:ss}|{digitalSeal}|{certNumber}||";

        document.Status = CartaPorteStatus.Timbrada;
        document.SatUuid = satUuid;
        document.StampedAtUtc = DateTime.UtcNow;
        document.PacProvider = dto.PacProvider.Trim();
        document.SatCertificateNumber = certNumber;
        document.DigitalSeal = digitalSeal;
        document.OriginalChain = originalChain;

        await _context.SaveChangesAsync(ct);

        return Result<CartaPorteDocumentDto>.Success(MapToDto(document));
    }

    public async Task<Result<CartaPorteDocumentDto>> CancelCartaPorteAsync(CancelCartaPorteDto dto, CancellationToken ct = default)
    {
        var document = await _context.CartaPorteDocuments
            .Include(d => d.CargoItems)
            .Include(d => d.LocationStops)
            .Include(d => d.CorporateAddenda)
            .FirstOrDefaultAsync(d => d.Id == dto.CartaPorteDocumentId, ct);

        if (document == null)
            return Result<CartaPorteDocumentDto>.Failure("Carta Porte no encontrada.");

        if (document.Status == CartaPorteStatus.Cancelada)
            return Result<CartaPorteDocumentDto>.Failure("La Carta Porte ya se encuentra cancelada.");

        document.Status = CartaPorteStatus.Cancelada;
        document.CancellationReasonCode = dto.CancellationReasonCode;
        document.ReplacementUuid = dto.ReplacementUuid;
        document.CancelledAtUtc = DateTime.UtcNow;
        document.CancellationUser = dto.CancelledBy.Trim();

        await _context.SaveChangesAsync(ct);

        return Result<CartaPorteDocumentDto>.Success(MapToDto(document));
    }
}
