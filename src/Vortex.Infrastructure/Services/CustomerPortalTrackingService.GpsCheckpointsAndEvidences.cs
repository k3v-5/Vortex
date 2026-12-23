using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Common.Results;
using Vortex.Application.Features.CustomerPortalTracking.Dtos;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Microsoft.EntityFrameworkCore;

namespace Vortex.Infrastructure.Services;

public partial class CustomerPortalTrackingService
{
    public async Task<Result<GpsAssetPositionDto>> CreateGpsPositionAsync(int companyId, RecordGpsPositionRequest request, CancellationToken cancellationToken = default)
    {
        var entity = new GpsAssetPosition
        {
            CompanyId = companyId,
            VehicleUnitEconomic = request.VehicleUnitEconomic,
            TrailerEconomic = request.TrailerEconomic,
            ShipmentId = request.ShipmentId,
            Latitude = request.Latitude,
            Longitude = request.Longitude,
            SpeedKmh = request.SpeedKmh,
            HeadingDegrees = request.HeadingDegrees,
            TimestampUtc = DateTime.UtcNow,
            BatteryPercent = request.BatteryPercent,
            IgnitionOn = request.IgnitionOn,
            NearestLocationName = request.NearestLocationName,
            GeocodedAddress = request.GeocodedAddress,
            TelematicsProvider = request.TelematicsProvider,
            TemperatureSensorsAvg = request.TemperatureSensorsAvg
        };

        _dbContext.GpsAssetPositions.Add(entity);

        if (request.ShipmentId.HasValue && request.ShipmentId.Value > 0)
        {
            var shipment = await _dbContext.FreightShipmentTrackings
                .FirstOrDefaultAsync(x => x.CompanyId == companyId && x.Id == request.ShipmentId.Value, cancellationToken);

            if (shipment != null)
            {
                shipment.LastKnownLatitude = request.Latitude;
                shipment.LastKnownLongitude = request.Longitude;
                if (request.TemperatureSensorsAvg.HasValue)
                {
                    shipment.CurrentTemperatureCelsius = request.TemperatureSensorsAvg.Value;
                }
            }
        }

        await _dbContext.SaveChangesAsync(cancellationToken);

        var dto = new GpsAssetPositionDto(
            entity.Id,
            entity.CompanyId,
            entity.VehicleUnitEconomic,
            entity.TrailerEconomic,
            entity.ShipmentId,
            entity.Latitude,
            entity.Longitude,
            entity.SpeedKmh,
            entity.HeadingDegrees,
            entity.TimestampUtc,
            entity.BatteryPercent,
            entity.IgnitionOn,
            entity.NearestLocationName,
            entity.GeocodedAddress,
            entity.TelematicsProvider,
            entity.TemperatureSensorsAvg
        );

        return Result<GpsAssetPositionDto>.Success(dto);
    }

    public async Task<Result<IReadOnlyList<GpsAssetPositionDto>>> GetRecentPositionsAsync(int companyId, string? vehicleEconomic, int limit = 50, CancellationToken cancellationToken = default)
    {
        var query = _dbContext.GpsAssetPositions
            .AsNoTracking()
            .Where(x => x.CompanyId == companyId);

        if (!string.IsNullOrWhiteSpace(vehicleEconomic))
        {
            query = query.Where(x => x.VehicleUnitEconomic == vehicleEconomic);
        }

        var items = await query
            .OrderByDescending(x => x.TimestampUtc)
            .Take(limit)
            .ToListAsync(cancellationToken);

        var dtos = items.Select(x => new GpsAssetPositionDto(
            x.Id,
            x.CompanyId,
            x.VehicleUnitEconomic,
            x.TrailerEconomic,
            x.ShipmentId,
            x.Latitude,
            x.Longitude,
            x.SpeedKmh,
            x.HeadingDegrees,
            x.TimestampUtc,
            x.BatteryPercent,
            x.IgnitionOn,
            x.NearestLocationName,
            x.GeocodedAddress,
            x.TelematicsProvider,
            x.TemperatureSensorsAvg
        )).ToList();

        return Result<IReadOnlyList<GpsAssetPositionDto>>.Success(dtos);
    }

    public async Task<Result<FreightCheckpointEventDto>> CreateCheckpointEventAsync(int companyId, RecordCheckpointEventRequest request, CancellationToken cancellationToken = default)
    {
        var shipment = await _dbContext.FreightShipmentTrackings
            .FirstOrDefaultAsync(x => x.CompanyId == companyId && x.Id == request.ShipmentId, cancellationToken);

        if (shipment == null)
        {
            return Result<FreightCheckpointEventDto>.Failure($"No se encontró el embarque ID {request.ShipmentId}.");
        }

        var entity = new FreightCheckpointEvent
        {
            CompanyId = companyId,
            ShipmentId = request.ShipmentId,
            ShipmentFolio = shipment.ShipmentFolio,
            EventCode = request.EventCode,
            EventDescription = request.EventDescription,
            EventTimeUtc = DateTime.UtcNow,
            LocationName = request.LocationName,
            Latitude = request.Latitude,
            Longitude = request.Longitude,
            RecordedBy = request.RecordedBy,
            IsDeviation = request.IsDeviation,
            Comments = request.Comments
        };

        if (request.EventCode == "INICIO_CARGA") shipment.CurrentStatus = "CARGANDO";
        else if (request.EventCode == "SALIDA_ORIGEN" || request.EventCode == "CHECKPOINT_RUTA") shipment.CurrentStatus = "EN_TRANSITO";
        else if (request.EventCode == "LLEGADA_DESTINO") shipment.CurrentStatus = "EN_DESTINO";
        else if (request.EventCode == "POD_FIRMADO")
        {
            shipment.CurrentStatus = "ENTREGADO";
            shipment.ActualDeliveryUtc = DateTime.UtcNow;
            shipment.ProgressPercent = 100m;
        }

        _dbContext.FreightCheckpointEvents.Add(entity);
        await _dbContext.SaveChangesAsync(cancellationToken);

        var dto = new FreightCheckpointEventDto(
            entity.Id,
            entity.CompanyId,
            entity.ShipmentId,
            entity.ShipmentFolio,
            entity.EventCode,
            entity.EventDescription,
            entity.EventTimeUtc,
            entity.LocationName,
            entity.Latitude,
            entity.Longitude,
            entity.RecordedBy,
            entity.IsDeviation,
            entity.Comments
        );

        return Result<FreightCheckpointEventDto>.Success(dto);
    }

    public async Task<Result<IReadOnlyList<FreightCheckpointEventDto>>> GetShipmentCheckpointsAsync(int companyId, int shipmentId, CancellationToken cancellationToken = default)
    {
        var items = await _dbContext.FreightCheckpointEvents
            .AsNoTracking()
            .Where(x => x.CompanyId == companyId && x.ShipmentId == shipmentId)
            .OrderBy(x => x.EventTimeUtc)
            .ToListAsync(cancellationToken);

        var dtos = items.Select(x => new FreightCheckpointEventDto(
            x.Id,
            x.CompanyId,
            x.ShipmentId,
            x.ShipmentFolio,
            x.EventCode,
            x.EventDescription,
            x.EventTimeUtc,
            x.LocationName,
            x.Latitude,
            x.Longitude,
            x.RecordedBy,
            x.IsDeviation,
            x.Comments
        )).ToList();

        return Result<IReadOnlyList<FreightCheckpointEventDto>>.Success(dtos);
    }

    public async Task<Result<DeliveryProofEvidenceDto>> CreateDeliveryProofEvidenceAsync(int companyId, RegisterDeliveryProofRequest request, CancellationToken cancellationToken = default)
    {
        var policy = _tenantPolicyProvider.GetPolicy<ICustomerPortalTrackingPolicy>(companyId);

        if (request.FileSizeBytes > policy.MaxEvidenceFileSizeBytes)
        {
            var maxMb = policy.MaxEvidenceFileSizeBytes / (1024 * 1024);
            return Result<DeliveryProofEvidenceDto>.Failure($"El archivo excede el tamaño máximo permitido por la empresa ({maxMb} MB).");
        }

        var shipment = await _dbContext.FreightShipmentTrackings
            .FirstOrDefaultAsync(x => x.CompanyId == companyId && x.Id == request.ShipmentId, cancellationToken);

        if (shipment == null)
        {
            return Result<DeliveryProofEvidenceDto>.Failure($"No se encontró el embarque ID {request.ShipmentId}.");
        }

        var entity = new DeliveryProofEvidence
        {
            CompanyId = companyId,
            ShipmentId = request.ShipmentId,
            ShipmentFolio = shipment.ShipmentFolio,
            CustomerId = request.CustomerId,
            DocumentType = request.DocumentType,
            OriginalFileName = request.OriginalFileName,
            StorageRelativePath = request.StorageRelativePath,
            FileSizeBytes = request.FileSizeBytes,
            FileSha256Hash = request.FileSha256Hash,
            ReceivedByPersonName = request.ReceivedByPersonName,
            ReceiverComments = request.ReceiverComments,
            EvidenceCapturedUtc = DateTime.UtcNow,
            IsValidatedByAudit = true
        };

        _dbContext.DeliveryProofEvidences.Add(entity);
        await _dbContext.SaveChangesAsync(cancellationToken);

        var dto = new DeliveryProofEvidenceDto(
            entity.Id,
            entity.CompanyId,
            entity.ShipmentId,
            entity.ShipmentFolio,
            entity.CustomerId,
            entity.DocumentType,
            entity.OriginalFileName,
            entity.StorageRelativePath,
            entity.FileSizeBytes,
            entity.FileSha256Hash,
            entity.ReceivedByPersonName,
            entity.ReceiverComments,
            entity.EvidenceCapturedUtc,
            entity.IsValidatedByAudit
        );

        return Result<DeliveryProofEvidenceDto>.Success(dto);
    }

    public async Task<Result<IReadOnlyList<DeliveryProofEvidenceDto>>> GetDeliveryProofEvidencesAsync(int companyId, int? shipmentId, int? customerId, CancellationToken cancellationToken = default)
    {
        var query = _dbContext.DeliveryProofEvidences
            .AsNoTracking()
            .Where(x => x.CompanyId == companyId);

        if (shipmentId.HasValue && shipmentId.Value > 0)
        {
            query = query.Where(x => x.ShipmentId == shipmentId.Value);
        }

        if (customerId.HasValue && customerId.Value > 0)
        {
            query = query.Where(x => x.CustomerId == customerId.Value);
        }

        var items = await query
            .OrderByDescending(x => x.EvidenceCapturedUtc)
            .ToListAsync(cancellationToken);

        var dtos = items.Select(x => new DeliveryProofEvidenceDto(
            x.Id,
            x.CompanyId,
            x.ShipmentId,
            x.ShipmentFolio,
            x.CustomerId,
            x.DocumentType,
            x.OriginalFileName,
            x.StorageRelativePath,
            x.FileSizeBytes,
            x.FileSha256Hash,
            x.ReceivedByPersonName,
            x.ReceiverComments,
            x.EvidenceCapturedUtc,
            x.IsValidatedByAudit
        )).ToList();

        return Result<IReadOnlyList<DeliveryProofEvidenceDto>>.Success(dtos);
    }
}
