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
    public async Task<Result<IReadOnlyList<TripReShipmentConfigurationDto>>> GetReShipmentsAsync(int companyId, CancellationToken cancellationToken = default)
    {
        try
        {
            var reshipments = await _dbContext.TripReShipmentConfigurations
                .Where(r => r.CompanyId == companyId && !r.IsDeleted)
                .OrderByDescending(r => r.ScheduledTransferUtc)
                .Select(r => new TripReShipmentConfigurationDto(
                    r.Id,
                    r.CompanyId,
                    r.Folio,
                    r.OriginalAssignmentOrderId,
                    r.OriginalTripFolio,
                    r.NewAssignmentOrderId,
                    r.NewTripFolio,
                    r.OriginUnitCode,
                    r.TargetUnitCode,
                    r.TransferTerminal,
                    r.TransferReason,
                    r.AuthorizedBy,
                    r.ScheduledTransferUtc,
                    r.CompletedTransferUtc,
                    r.TransferredPalletsCount,
                    r.TransferredWeightTons,
                    r.Status,
                    r.IsActive
                ))
                .ToListAsync(cancellationToken);

            return Result<IReadOnlyList<TripReShipmentConfigurationDto>>.Success(reshipments);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al consultar configuraciones de reembarque para empresa {CompanyId}", companyId);
            return Result<IReadOnlyList<TripReShipmentConfigurationDto>>.Failure($"Error al obtener reembarques: {ex.Message}");
        }
    }

    public async Task<Result<TripReShipmentConfigurationDto>> CreateReShipmentAsync(CreateTripReShipmentRequest request, CancellationToken cancellationToken = default)
    {
        try
        {
            var policy = _tenantPolicyProvider.GetPolicy<ITrafficControlAndTripTrackingPolicy>(request.CompanyId);
            var validation = policy.ValidateReShipmentTransfer(request.CompanyId, request.CompanyId, request.OriginUnitCode, request.TargetUnitCode, request.CompanyId);
            if (!validation.IsValid)
            {
                return Result<TripReShipmentConfigurationDto>.Failure(validation.Reason);
            }

            var reshipment = new TripReShipmentConfiguration
            {
                CompanyId = request.CompanyId,
                Folio = request.Folio.Trim(),
                OriginalAssignmentOrderId = request.OriginalAssignmentOrderId,
                OriginalTripFolio = request.OriginalTripFolio?.Trim() ?? string.Empty,
                NewAssignmentOrderId = request.NewAssignmentOrderId,
                NewTripFolio = request.NewTripFolio?.Trim(),
                OriginUnitCode = request.OriginUnitCode.Trim(),
                TargetUnitCode = request.TargetUnitCode.Trim(),
                TransferTerminal = request.TransferTerminal?.Trim() ?? string.Empty,
                TransferReason = request.TransferReason.Trim().ToUpperInvariant(),
                AuthorizedBy = request.AuthorizedBy?.Trim() ?? "DespachoCentral",
                ScheduledTransferUtc = request.ScheduledTransferUtc,
                TransferredPalletsCount = request.TransferredPalletsCount,
                TransferredWeightTons = request.TransferredWeightTons,
                Status = "PROGRAMADO",
                IsActive = true,
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = "DespachoOperativo"
            };

            await _dbContext.TripReShipmentConfigurations.AddAsync(reshipment, cancellationToken);
            await _dbContext.SaveChangesAsync(cancellationToken);

            var dto = new TripReShipmentConfigurationDto(
                reshipment.Id,
                reshipment.CompanyId,
                reshipment.Folio,
                reshipment.OriginalAssignmentOrderId,
                reshipment.OriginalTripFolio,
                reshipment.NewAssignmentOrderId,
                reshipment.NewTripFolio,
                reshipment.OriginUnitCode,
                reshipment.TargetUnitCode,
                reshipment.TransferTerminal,
                reshipment.TransferReason,
                reshipment.AuthorizedBy,
                reshipment.ScheduledTransferUtc,
                reshipment.CompletedTransferUtc,
                reshipment.TransferredPalletsCount,
                reshipment.TransferredWeightTons,
                reshipment.Status,
                reshipment.IsActive
            );

            return Result<TripReShipmentConfigurationDto>.Success(dto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al crear configuración de reembarque con folio {Folio}", request.Folio);
            return Result<TripReShipmentConfigurationDto>.Failure($"Error al crear reembarque: {ex.Message}");
        }
    }

    public async Task<Result<TripReShipmentConfigurationDto>> CompleteReShipmentAsync(CompleteTripReShipmentRequest request, CancellationToken cancellationToken = default)
    {
        try
        {
            var reshipment = await _dbContext.TripReShipmentConfigurations
                .FirstOrDefaultAsync(r => r.Id == request.Id && r.CompanyId == request.CompanyId && !r.IsDeleted, cancellationToken);

            if (reshipment == null)
            {
                return Result<TripReShipmentConfigurationDto>.Failure($"No se encontró la configuración de reembarque con ID {request.Id}.");
            }

            reshipment.Status = "COMPLETADO";
            reshipment.CompletedTransferUtc = DateTime.UtcNow;
            if (request.NewAssignmentOrderId.HasValue)
            {
                reshipment.NewAssignmentOrderId = request.NewAssignmentOrderId.Value;
            }
            if (!string.IsNullOrWhiteSpace(request.NewTripFolio))
            {
                reshipment.NewTripFolio = request.NewTripFolio.Trim();
            }

            reshipment.UpdatedAtUtc = DateTime.UtcNow;
            reshipment.UpdatedBy = "SupervisorReembarque";

            await _dbContext.SaveChangesAsync(cancellationToken);

            var dto = new TripReShipmentConfigurationDto(
                reshipment.Id,
                reshipment.CompanyId,
                reshipment.Folio,
                reshipment.OriginalAssignmentOrderId,
                reshipment.OriginalTripFolio,
                reshipment.NewAssignmentOrderId,
                reshipment.NewTripFolio,
                reshipment.OriginUnitCode,
                reshipment.TargetUnitCode,
                reshipment.TransferTerminal,
                reshipment.TransferReason,
                reshipment.AuthorizedBy,
                reshipment.ScheduledTransferUtc,
                reshipment.CompletedTransferUtc,
                reshipment.TransferredPalletsCount,
                reshipment.TransferredWeightTons,
                reshipment.Status,
                reshipment.IsActive
            );

            return Result<TripReShipmentConfigurationDto>.Success(dto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al completar reembarque con ID {Id}", request.Id);
            return Result<TripReShipmentConfigurationDto>.Failure($"Error al completar reembarque: {ex.Message}");
        }
    }
}
