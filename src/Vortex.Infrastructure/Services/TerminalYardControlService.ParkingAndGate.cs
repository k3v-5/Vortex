using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Vortex.Application.Features.TerminalYardControl.DTOs;
using Vortex.Application.Features.TerminalYardControl.Services;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;

namespace Vortex.Infrastructure.Services;

public partial class TerminalYardControlService
{
    public async Task<Result<List<TerminalYardParkingSpotDto>>> GetParkingSpotsAsync(int facilityId, int companyId, CancellationToken ct = default)
    {
        try
        {
            var spots = await _context.TerminalYardParkingSpots
                .AsNoTracking()
                .Include(s => s.YardFacility)
                .Where(s => s.YardFacilityId == facilityId && s.CompanyId == companyId)
                .OrderBy(s => s.BlockZone)
                .ThenBy(s => s.SpotNumber)
                .ToListAsync(ct);

            var dtos = spots.Select(s => new TerminalYardParkingSpotDto(
                s.Id,
                s.CompanyId,
                s.YardFacilityId,
                s.YardFacility?.Name ?? string.Empty,
                s.SpotNumber,
                s.SpotName,
                s.BlockZone,
                s.SpotType,
                s.OccupancyStatus,
                s.OccupyingUnitNumber,
                s.OccupyingVinOrSerial,
                s.OccupyingTrailerNumber,
                s.OccupiedSinceUtc,
                s.LastMovementFolio,
                s.CreatedAtUtc
            )).ToList();

            return Result<List<TerminalYardParkingSpotDto>>.Success(dtos);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al listar cajones para el patio {FacilityId}", facilityId);
            return Result<List<TerminalYardParkingSpotDto>>.Failure($"Error al consultar cajones: {ex.Message}");
        }
    }

    public async Task<Result<TerminalYardParkingSpotDto>> CreateParkingSpotAsync(CreateTerminalYardParkingSpotRequest request, int companyId, string user, CancellationToken ct = default)
    {
        try
        {
            var facility = await _context.TerminalYardFacilities
                .FirstOrDefaultAsync(f => f.Id == request.YardFacilityId && f.CompanyId == companyId, ct);

            if (facility == null)
                return Result<TerminalYardParkingSpotDto>.Failure("Instalación de patio destino no encontrada.");

            var exists = await _context.TerminalYardParkingSpots
                .AnyAsync(s => s.YardFacilityId == request.YardFacilityId && s.SpotNumber == request.SpotNumber, ct);

            if (exists)
                return Result<TerminalYardParkingSpotDto>.Failure($"El número de cajón {request.SpotNumber} ya existe en este patio.");

            var spot = new TerminalYardParkingSpot
            {
                CompanyId = companyId,
                YardFacilityId = request.YardFacilityId,
                SpotNumber = request.SpotNumber,
                SpotName = request.SpotName.Trim(),
                BlockZone = string.IsNullOrWhiteSpace(request.BlockZone) ? "A" : request.BlockZone.Trim().ToUpperInvariant(),
                SpotType = request.SpotType,
                OccupancyStatus = TerminalSpotOccupancyStatus.Available,
                CreatedBy = user,
                CreatedAtUtc = DateTime.UtcNow
            };

            _context.TerminalYardParkingSpots.Add(spot);
            await _context.SaveChangesAsync(ct);

            var dto = new TerminalYardParkingSpotDto(
                spot.Id,
                spot.CompanyId,
                spot.YardFacilityId,
                facility.Name,
                spot.SpotNumber,
                spot.SpotName,
                spot.BlockZone,
                spot.SpotType,
                spot.OccupancyStatus,
                spot.OccupyingUnitNumber,
                spot.OccupyingVinOrSerial,
                spot.OccupyingTrailerNumber,
                spot.OccupiedSinceUtc,
                spot.LastMovementFolio,
                spot.CreatedAtUtc
            );

            return Result<TerminalYardParkingSpotDto>.Success(dto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al crear cajón de patio {SpotName}", request.SpotName);
            return Result<TerminalYardParkingSpotDto>.Failure($"Error al crear cajón: {ex.Message}");
        }
    }

    public async Task<Result<TerminalYardParkingSpotDto>> UpdateParkingSpotStatusAsync(UpdateTerminalParkingSpotStatusRequest request, int companyId, string user, CancellationToken ct = default)
    {
        try
        {
            var spot = await _context.TerminalYardParkingSpots
                .Include(s => s.YardFacility)
                .FirstOrDefaultAsync(s => s.Id == request.SpotId && s.CompanyId == companyId, ct);

            if (spot == null)
                return Result<TerminalYardParkingSpotDto>.Failure("Cajón de estacionamiento no encontrado.");

            spot.OccupancyStatus = request.Status;
            spot.OccupyingUnitNumber = request.OccupyingUnitNumber?.Trim();
            spot.OccupyingVinOrSerial = request.OccupyingVinOrSerial?.Trim();
            spot.OccupyingTrailerNumber = request.OccupyingTrailerNumber?.Trim();
            spot.LastMovementFolio = request.MovementFolio?.Trim();
            spot.OccupiedSinceUtc = (request.Status == TerminalSpotOccupancyStatus.Occupied) ? DateTime.UtcNow : null;
            spot.UpdatedAtUtc = DateTime.UtcNow;
            spot.UpdatedBy = user;

            await _context.SaveChangesAsync(ct);

            var dto = new TerminalYardParkingSpotDto(
                spot.Id,
                spot.CompanyId,
                spot.YardFacilityId,
                spot.YardFacility?.Name ?? string.Empty,
                spot.SpotNumber,
                spot.SpotName,
                spot.BlockZone,
                spot.SpotType,
                spot.OccupancyStatus,
                spot.OccupyingUnitNumber,
                spot.OccupyingVinOrSerial,
                spot.OccupyingTrailerNumber,
                spot.OccupiedSinceUtc,
                spot.LastMovementFolio,
                spot.CreatedAtUtc
            );

            return Result<TerminalYardParkingSpotDto>.Success(dto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al actualizar estado del cajón {SpotId}", request.SpotId);
            return Result<TerminalYardParkingSpotDto>.Failure($"Error al actualizar cajón: {ex.Message}");
        }
    }

    public async Task<Result<List<TerminalYardGateEventDto>>> GetGateAccessEventsAsync(int? facilityId, int companyId, DateTime? fromUtc, DateTime? toUtc, CancellationToken ct = default)
    {
        try
        {
            var query = _context.TerminalYardGateEvents
                .AsNoTracking()
                .Include(g => g.YardFacility)
                .Include(g => g.AssignedParkingSpot)
                .Include(g => g.InspectionChecklistItems)
                .Where(g => g.CompanyId == companyId);

            if (facilityId.HasValue && facilityId.Value > 0)
                query = query.Where(g => g.YardFacilityId == facilityId.Value);

            if (fromUtc.HasValue)
                query = query.Where(g => g.AccessTimestampUtc >= fromUtc.Value);

            if (toUtc.HasValue)
                query = query.Where(g => g.AccessTimestampUtc <= toUtc.Value);

            var events = await query.OrderByDescending(g => g.AccessTimestampUtc).Take(100).ToListAsync(ct);

            var dtos = events.Select(g => new TerminalYardGateEventDto(
                g.Id,
                g.CompanyId,
                g.YardFacilityId,
                g.YardFacility?.Name ?? string.Empty,
                g.Folio,
                g.EventType,
                g.AccessTimestampUtc,
                g.TractorUnitNumber,
                g.TractorPlates,
                g.TrailerNumber,
                g.ContainerNumber,
                g.SealNumber,
                g.SecondarySealNumber,
                g.DriverName,
                g.DriverLicense,
                g.CarrierName,
                g.DispatchOrderFolio,
                g.CustomerName,
                g.OriginOrDestination,
                g.InspectionStatus,
                g.RejectionReason,
                g.SecurityGuardUsername,
                g.AssignedParkingSpotId,
                g.AssignedParkingSpot?.SpotName,
                g.DigitalSignatureHash,
                g.Observations,
                g.InspectionChecklistItems.Select(c => new TerminalYardInspectionChecklistDto(
                    c.Id,
                    c.YardGateAccessEventId,
                    c.SectionName,
                    c.ItemName,
                    c.IsCompliant,
                    c.SeverityLevel,
                    c.InspectorNotes,
                    c.EvidencePhotoUrl
                )).ToList()
            )).ToList();

            return Result<List<TerminalYardGateEventDto>>.Success(dtos);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al listar accesos de caseta de patio");
            return Result<List<TerminalYardGateEventDto>>.Failure($"Error al listar eventos de caseta: {ex.Message}");
        }
    }

    public async Task<Result<TerminalYardGateEventDto>> CreateGateAccessAsync(RegisterTerminalGateAccessRequest request, int companyId, string user, CancellationToken ct = default)
    {
        try
        {
            var policy = _policyProvider.GetPolicy<ITerminalYardControlPolicy>(companyId);

            var facility = await _context.TerminalYardFacilities
                .FirstOrDefaultAsync(f => f.Id == request.YardFacilityId && f.CompanyId == companyId, ct);

            if (facility == null)
                return Result<TerminalYardGateEventDto>.Failure("Instalación de patio no encontrada.");

            bool hasCriticalHazard = false;
            bool hasSealIssue = false;

            if (request.ChecklistItems != null && request.ChecklistItems.Count > 0)
            {
                hasCriticalHazard = request.ChecklistItems.Any(c => !c.IsCompliant && 
                    (c.SeverityLevel.Equals("CRITICAL", StringComparison.OrdinalIgnoreCase) || 
                     c.SeverityLevel.Equals("CriticalSafetyHazard", StringComparison.OrdinalIgnoreCase)));
                hasSealIssue = request.ChecklistItems.Any(c => !c.IsCompliant && 
                    (c.SectionName.Contains("Sello", StringComparison.OrdinalIgnoreCase) || 
                     c.ItemName.Contains("Sello", StringComparison.OrdinalIgnoreCase)));
            }

            var policyVal = policy.ValidateGateInspection(request.EventType, hasCriticalHazard, hasSealIssue, request.SealNumber);
            if (!policyVal.IsValid)
            {
                return Result<TerminalYardGateEventDto>.Failure(policyVal.ErrorMessage ?? "Inspección de caseta rechazada por política operativa.");
            }

            var count = await _context.TerminalYardGateEvents.CountAsync(g => g.CompanyId == companyId, ct);
            var folio = $"GATE-{DateTime.UtcNow:yyyyMM}-{count + 1:D5}";

            var signatureRaw = $"{folio}|{DateTime.UtcNow:O}|{request.TractorUnitNumber}|{request.TractorPlates}|{request.DriverName}|{request.CarrierName}|{companyId}";
            var signatureHash = Vortex.Common.Security.AuditDigestHelper.ComputeHexUpper(signatureRaw);

            var inspectionStatus = hasCriticalHazard ? TerminalGateInspectionStatus.RejectedSafetyHazard :
                                  (request.ChecklistItems != null && request.ChecklistItems.Any(c => !c.IsCompliant)) ? TerminalGateInspectionStatus.PassedWithMinorDefects :
                                  TerminalGateInspectionStatus.Passed;

            var gateEvent = new TerminalYardGateEvent
            {
                CompanyId = companyId,
                YardFacilityId = request.YardFacilityId,
                Folio = folio,
                EventType = request.EventType,
                AccessTimestampUtc = DateTime.UtcNow,
                TractorUnitNumber = request.TractorUnitNumber.Trim(),
                TractorPlates = request.TractorPlates.Trim(),
                TrailerNumber = request.TrailerNumber?.Trim(),
                ContainerNumber = request.ContainerNumber?.Trim(),
                SealNumber = request.SealNumber?.Trim(),
                SecondarySealNumber = request.SecondarySealNumber?.Trim(),
                DriverName = request.DriverName.Trim(),
                DriverLicense = request.DriverLicense.Trim(),
                CarrierName = request.CarrierName.Trim(),
                DispatchOrderFolio = request.DispatchOrderFolio?.Trim(),
                CustomerName = request.CustomerName?.Trim(),
                OriginOrDestination = request.OriginOrDestination?.Trim(),
                InspectionStatus = inspectionStatus,
                RejectionReason = hasCriticalHazard ? "Riesgo crítico detectado en inspección físico-mecánica" : null,
                SecurityGuardUsername = string.IsNullOrWhiteSpace(user) ? "CasetaPrincipal" : user,
                AssignedParkingSpotId = request.AssignedParkingSpotId,
                DigitalSignatureHash = signatureHash,
                Observations = request.Observations?.Trim(),
                CreatedBy = user,
                CreatedAtUtc = DateTime.UtcNow
            };

            if (request.ChecklistItems != null)
            {
                foreach (var item in request.ChecklistItems)
                {
                    gateEvent.InspectionChecklistItems.Add(new TerminalYardInspectionChecklist
                    {
                        CompanyId = companyId,
                        SectionName = item.SectionName.Trim(),
                        ItemName = item.ItemName.Trim(),
                        IsCompliant = item.IsCompliant,
                        SeverityLevel = item.SeverityLevel.Trim(),
                        InspectorNotes = item.InspectorNotes?.Trim(),
                        EvidencePhotoUrl = item.EvidencePhotoUrl?.Trim(),
                        CreatedBy = user,
                        CreatedAtUtc = DateTime.UtcNow
                    });
                }
            }

            _context.TerminalYardGateEvents.Add(gateEvent);

            if (request.EventType == TerminalGateEventType.GateIn && request.AssignedParkingSpotId.HasValue)
            {
                var spot = await _context.TerminalYardParkingSpots
                    .FirstOrDefaultAsync(s => s.Id == request.AssignedParkingSpotId.Value && s.CompanyId == companyId, ct);

                if (spot != null)
                {
                    spot.OccupancyStatus = TerminalSpotOccupancyStatus.Occupied;
                    spot.OccupyingUnitNumber = request.TractorUnitNumber.Trim();
                    spot.OccupyingTrailerNumber = request.TrailerNumber?.Trim();
                    spot.OccupiedSinceUtc = DateTime.UtcNow;
                    spot.LastMovementFolio = folio;
                }
            }

            if (request.EventType == TerminalGateEventType.GateOut)
            {
                var spotToFree = await _context.TerminalYardParkingSpots
                    .FirstOrDefaultAsync(s => s.YardFacilityId == request.YardFacilityId &&
                                             (s.OccupyingUnitNumber == request.TractorUnitNumber || (request.TrailerNumber != null && s.OccupyingTrailerNumber == request.TrailerNumber)), ct);

                if (spotToFree != null)
                {
                    spotToFree.OccupancyStatus = TerminalSpotOccupancyStatus.Available;
                    spotToFree.OccupyingUnitNumber = null;
                    spotToFree.OccupyingTrailerNumber = null;
                    spotToFree.OccupyingVinOrSerial = null;
                    spotToFree.OccupiedSinceUtc = null;
                    spotToFree.LastMovementFolio = folio;
                }
            }

            await _context.SaveChangesAsync(ct);

            return (await GetGateAccessEventsAsync(request.YardFacilityId, companyId, null, null, ct)).Value?
                .FirstOrDefault(e => e.Folio == folio) is { } dto
                ? Result<TerminalYardGateEventDto>.Success(dto)
                : Result<TerminalYardGateEventDto>.Failure("No se pudo recuperar el evento de acceso registrado.");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al registrar acceso de caseta para unidad {Unit}", request.TractorUnitNumber);
            return Result<TerminalYardGateEventDto>.Failure($"Error al registrar evento en caseta: {ex.Message}");
        }
    }
}
