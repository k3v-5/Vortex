using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Vortex.Application.Features.TrafficControlAndTripTracking.DTOs;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;

namespace Vortex.Infrastructure.Services;

public partial class TrafficControlAndTripTrackingService
{
    public async Task<Result<IReadOnlyList<FleetEquipmentPlacementDto>>> GetEquipmentPlacementsAsync(int companyId, CancellationToken cancellationToken = default)
    {
        try
        {
            var placements = await _dbContext.FleetEquipmentPlacements
                .Where(p => p.CompanyId == companyId && !p.IsDeleted)
                .OrderByDescending(p => p.PlacementDateUtc)
                .Select(p => new FleetEquipmentPlacementDto(
                    p.Id,
                    p.CompanyId,
                    p.PlacementFolio,
                    p.CustomerId,
                    p.CustomerName,
                    p.OriginLocationId,
                    p.OriginLocationName,
                    p.DestinationLocationName,
                    p.UnitCode,
                    p.TrailerCode,
                    p.PlacementDateUtc,
                    p.TargetLoadingDateUtc,
                    p.Status,
                    p.TariffAmount,
                    p.Currency,
                    p.Observations
                ))
                .ToListAsync(cancellationToken);

            return Result<IReadOnlyList<FleetEquipmentPlacementDto>>.Success(placements);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al consultar colocaciones de equipo para empresa {CompanyId}", companyId);
            return Result<IReadOnlyList<FleetEquipmentPlacementDto>>.Failure($"Error al consultar colocaciones: {ex.Message}");
        }
    }

    public async Task<Result<FleetEquipmentPlacementDto>> CreateEquipmentPlacementAsync(CreateFleetEquipmentPlacementRequest request, CancellationToken cancellationToken = default)
    {
        try
        {
            var placement = new FleetEquipmentPlacement
            {
                CompanyId = request.CompanyId,
                PlacementFolio = request.PlacementFolio.Trim(),
                CustomerId = request.CustomerId,
                CustomerName = request.CustomerName.Trim(),
                OriginLocationId = request.OriginLocationId,
                OriginLocationName = request.OriginLocationName?.Trim() ?? string.Empty,
                DestinationLocationName = request.DestinationLocationName?.Trim() ?? string.Empty,
                UnitCode = request.UnitCode?.Trim() ?? string.Empty,
                TrailerCode = request.TrailerCode?.Trim() ?? string.Empty,
                PlacementDateUtc = request.PlacementDateUtc,
                TargetLoadingDateUtc = request.TargetLoadingDateUtc,
                Status = "PROGRAMADO",
                TariffAmount = request.TariffAmount,
                Currency = string.IsNullOrWhiteSpace(request.Currency) ? "MXN" : request.Currency.Trim().ToUpperInvariant(),
                Observations = request.Observations?.Trim() ?? string.Empty,
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = "ProgramadorPatios"
            };

            await _dbContext.FleetEquipmentPlacements.AddAsync(placement, cancellationToken);
            await _dbContext.SaveChangesAsync(cancellationToken);

            var dto = new FleetEquipmentPlacementDto(
                placement.Id,
                placement.CompanyId,
                placement.PlacementFolio,
                placement.CustomerId,
                placement.CustomerName,
                placement.OriginLocationId,
                placement.OriginLocationName,
                placement.DestinationLocationName,
                placement.UnitCode,
                placement.TrailerCode,
                placement.PlacementDateUtc,
                placement.TargetLoadingDateUtc,
                placement.Status,
                placement.TariffAmount,
                placement.Currency,
                placement.Observations
            );

            return Result<FleetEquipmentPlacementDto>.Success(dto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al crear colocación de equipo con folio {Folio}", request.PlacementFolio);
            return Result<FleetEquipmentPlacementDto>.Failure($"Error al crear colocación: {ex.Message}");
        }
    }

    public async Task<Result<FleetEquipmentPlacementDto>> UpdateEquipmentPlacementStatusAsync(UpdateEquipmentPlacementStatusRequest request, CancellationToken cancellationToken = default)
    {
        try
        {
            var placement = await _dbContext.FleetEquipmentPlacements
                .FirstOrDefaultAsync(p => p.Id == request.Id && p.CompanyId == request.CompanyId && !p.IsDeleted, cancellationToken);

            if (placement == null)
            {
                return Result<FleetEquipmentPlacementDto>.Failure($"No se encontró la colocación de equipo con ID {request.Id}.");
            }

            placement.Status = request.Status.Trim().ToUpperInvariant();
            if (!string.IsNullOrWhiteSpace(request.UnitCode))
            {
                placement.UnitCode = request.UnitCode.Trim();
            }
            if (!string.IsNullOrWhiteSpace(request.TrailerCode))
            {
                placement.TrailerCode = request.TrailerCode.Trim();
            }
            if (!string.IsNullOrWhiteSpace(request.Observations))
            {
                placement.Observations = request.Observations.Trim();
            }

            placement.UpdatedAtUtc = DateTime.UtcNow;
            placement.UpdatedBy = "OperadorPatio";

            await _dbContext.SaveChangesAsync(cancellationToken);

            var dto = new FleetEquipmentPlacementDto(
                placement.Id,
                placement.CompanyId,
                placement.PlacementFolio,
                placement.CustomerId,
                placement.CustomerName,
                placement.OriginLocationId,
                placement.OriginLocationName,
                placement.DestinationLocationName,
                placement.UnitCode,
                placement.TrailerCode,
                placement.PlacementDateUtc,
                placement.TargetLoadingDateUtc,
                placement.Status,
                placement.TariffAmount,
                placement.Currency,
                placement.Observations
            );

            return Result<FleetEquipmentPlacementDto>.Success(dto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al actualizar estatus de colocación con ID {Id}", request.Id);
            return Result<FleetEquipmentPlacementDto>.Failure($"Error al actualizar estatus de colocación: {ex.Message}");
        }
    }

    public async Task<Result<IReadOnlyList<TripProofOfDeliveryDocumentDto>>> GetProofOfDeliveryDocumentsAsync(int companyId, string? tripFolio, CancellationToken cancellationToken = default)
    {
        try
        {
            var query = _dbContext.TripProofOfDeliveryDocuments
                .Where(p => p.CompanyId == companyId && !p.IsDeleted);

            if (!string.IsNullOrWhiteSpace(tripFolio))
            {
                query = query.Where(p => p.TripFolio == tripFolio.Trim());
            }

            var pods = await query
                .OrderByDescending(p => p.ReceivedDateUtc)
                .Select(p => new TripProofOfDeliveryDocumentDto(
                    p.Id,
                    p.CompanyId,
                    p.TripFolio,
                    p.AssignmentOrderId,
                    p.WaybillFolio,
                    p.DocumentType,
                    p.ReceivedByName,
                    p.ReceivedDateUtc,
                    p.FileStorageUri,
                    p.FileSizeBytes,
                    p.IsSignedPod,
                    p.HasStamp,
                    p.ValidationStatus,
                    p.AuditedBy,
                    p.AuditedAtUtc,
                    p.AuditNotes
                ))
                .ToListAsync(cancellationToken);

            return Result<IReadOnlyList<TripProofOfDeliveryDocumentDto>>.Success(pods);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al consultar documentos POD para empresa {CompanyId}", companyId);
            return Result<IReadOnlyList<TripProofOfDeliveryDocumentDto>>.Failure($"Error al consultar documentos POD: {ex.Message}");
        }
    }

    public async Task<Result<TripProofOfDeliveryDocumentDto>> SubmitProofOfDeliveryAsync(SubmitTripProofOfDeliveryRequest request, CancellationToken cancellationToken = default)
    {
        try
        {
            var policy = _tenantPolicyProvider.GetPolicy<ITrafficControlAndTripTrackingPolicy>(request.CompanyId);
            var validation = policy.ValidatePodSubmission(request.DocumentType, request.IsSignedPod, request.FileStorageUri, request.CompanyId);
            if (!validation.IsValid)
            {
                return Result<TripProofOfDeliveryDocumentDto>.Failure(validation.Reason);
            }

            var pod = new TripProofOfDeliveryDocument
            {
                CompanyId = request.CompanyId,
                TripFolio = request.TripFolio.Trim(),
                AssignmentOrderId = request.AssignmentOrderId,
                WaybillFolio = request.WaybillFolio?.Trim() ?? string.Empty,
                DocumentType = request.DocumentType.Trim().ToUpperInvariant(),
                ReceivedByName = request.ReceivedByName?.Trim() ?? string.Empty,
                ReceivedDateUtc = request.ReceivedDateUtc,
                FileStorageUri = request.FileStorageUri.Trim(),
                FileSizeBytes = request.FileSizeBytes,
                IsSignedPod = request.IsSignedPod,
                HasStamp = request.HasStamp,
                ValidationStatus = "PENDIENTE_AUDITORIA",
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = "PortalClienteOpe"
            };

            await _dbContext.TripProofOfDeliveryDocuments.AddAsync(pod, cancellationToken);
            await _dbContext.SaveChangesAsync(cancellationToken);

            var dto = new TripProofOfDeliveryDocumentDto(
                pod.Id,
                pod.CompanyId,
                pod.TripFolio,
                pod.AssignmentOrderId,
                pod.WaybillFolio,
                pod.DocumentType,
                pod.ReceivedByName,
                pod.ReceivedDateUtc,
                pod.FileStorageUri,
                pod.FileSizeBytes,
                pod.IsSignedPod,
                pod.HasStamp,
                pod.ValidationStatus,
                pod.AuditedBy,
                pod.AuditedAtUtc,
                pod.AuditNotes
            );

            return Result<TripProofOfDeliveryDocumentDto>.Success(dto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al registrar comprobante POD para viaje {TripFolio}", request.TripFolio);
            return Result<TripProofOfDeliveryDocumentDto>.Failure($"Error al registrar POD: {ex.Message}");
        }
    }

    public async Task<Result<TripProofOfDeliveryDocumentDto>> AuditProofOfDeliveryAsync(AuditProofOfDeliveryRequest request, CancellationToken cancellationToken = default)
    {
        try
        {
            var pod = await _dbContext.TripProofOfDeliveryDocuments
                .FirstOrDefaultAsync(p => p.Id == request.Id && p.CompanyId == request.CompanyId && !p.IsDeleted, cancellationToken);

            if (pod == null)
            {
                return Result<TripProofOfDeliveryDocumentDto>.Failure($"No se encontró el documento POD con ID {request.Id}.");
            }

            pod.ValidationStatus = request.ValidationStatus.Trim().ToUpperInvariant();
            pod.AuditedBy = request.AuditedBy.Trim();
            pod.AuditedAtUtc = DateTime.UtcNow;
            pod.AuditNotes = request.AuditNotes?.Trim() ?? string.Empty;
            pod.UpdatedAtUtc = DateTime.UtcNow;
            pod.UpdatedBy = request.AuditedBy.Trim();

            await _dbContext.SaveChangesAsync(cancellationToken);

            var dto = new TripProofOfDeliveryDocumentDto(
                pod.Id,
                pod.CompanyId,
                pod.TripFolio,
                pod.AssignmentOrderId,
                pod.WaybillFolio,
                pod.DocumentType,
                pod.ReceivedByName,
                pod.ReceivedDateUtc,
                pod.FileStorageUri,
                pod.FileSizeBytes,
                pod.IsSignedPod,
                pod.HasStamp,
                pod.ValidationStatus,
                pod.AuditedBy,
                pod.AuditedAtUtc,
                pod.AuditNotes
            );

            return Result<TripProofOfDeliveryDocumentDto>.Success(dto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al auditar comprobante POD con ID {Id}", request.Id);
            return Result<TripProofOfDeliveryDocumentDto>.Failure($"Error al auditar POD: {ex.Message}");
        }
    }
}
