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

namespace Vortex.Infrastructure.Services;

public partial class ThirdPartyCarrierService
{
    public async Task<Result<SubcontractedTripAssignmentDto>> AssignTripAsync(CreateSubcontractedTripAssignmentDto dto, CancellationToken ct = default)
    {
        try
        {
            var carrier = await _context.ThirdPartyCarriers.FindAsync(new object[] { dto.ThirdPartyCarrierId }, ct);
            if (carrier == null)
                return Result<SubcontractedTripAssignmentDto>.Failure("El transportista permisionario no existe.");

            var equipment = await _context.CarrierAssignedEquipments.FindAsync(new object[] { dto.CarrierAssignedEquipmentId }, ct);
            if (equipment == null)
                return Result<SubcontractedTripAssignmentDto>.Failure("El equipo vehicular asignado no existe.");

            if (!Policy.ValidateCarrierEligibility(carrier, equipment, out var reason))
            {
                return Result<SubcontractedTripAssignmentDto>.Failure($"Incompatibilidad de política operativa: {reason}");
            }

            int count = await _context.SubcontractedTripAssignments.CountAsync(ct) + 1;
            string folio = $"SUB-{DateTime.UtcNow:yyyyMM}-{count:D5}";

            var assignment = new SubcontractedTripAssignment
            {
                CompanyId = CurrentCompanyId,
                AssignmentFolio = folio,
                ThirdPartyCarrierId = dto.ThirdPartyCarrierId,
                CarrierAssignedEquipmentId = dto.CarrierAssignedEquipmentId,
                TripAssignmentOrderId = dto.TripAssignmentOrderId,
                ClientName = dto.ClientName.Trim(),
                OriginCity = dto.OriginCity.Trim(),
                DestinationCity = dto.DestinationCity.Trim(),
                AgreedFreightRate = dto.AgreedFreightRate,
                AdvanceFuelAmount = dto.AdvanceFuelAmount,
                AdvanceTollAmount = dto.AdvanceTollAmount,
                AdvanceCashAmount = dto.AdvanceCashAmount,
                Currency = dto.Currency,
                ScheduledDeparture = dto.ScheduledDeparture,
                Status = "Asignado",
                InstructionSheetNumber = string.IsNullOrWhiteSpace(dto.InstructionSheetNumber) ? $"CI-{folio}" : dto.InstructionSheetNumber.Trim(),
                CartaPorteFolio = dto.CartaPorteFolio?.Trim() ?? string.Empty,
                Notes = dto.Notes
            };

            equipment.Status = "Asignado";

            _context.SubcontractedTripAssignments.Add(assignment);
            await _context.SaveChangesAsync(ct);

            return Result<SubcontractedTripAssignmentDto>.Success(
                MapAssignmentToDto(assignment, carrier.BusinessName, equipment.EconomicNumber));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al despachar viaje subcontratado.");
            return Result<SubcontractedTripAssignmentDto>.Failure($"Error al asignar viaje a permisionario: {ex.Message}");
        }
    }

    public async Task<Result<PagedResult<SubcontractedTripAssignmentDto>>> GetTripAssignmentsAsync(
        int page, int pageSize, string? status = null, CancellationToken ct = default)
    {
        try
        {
            var query = _context.SubcontractedTripAssignments.AsNoTracking();

            if (!string.IsNullOrWhiteSpace(status))
                query = query.Where(a => a.Status == status);

            int total = await query.CountAsync(ct);
            var assignments = await query
                .OrderByDescending(a => a.Id)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync(ct);

            var carrierIds = assignments.Select(a => a.ThirdPartyCarrierId).Distinct().ToList();
            var equipmentIds = assignments.Select(a => a.CarrierAssignedEquipmentId).Distinct().ToList();

            var carriers = await _context.ThirdPartyCarriers
                .Where(c => carrierIds.Contains(c.Id))
                .ToDictionaryAsync(c => c.Id, c => c.BusinessName, ct);

            var equipments = await _context.CarrierAssignedEquipments
                .Where(e => equipmentIds.Contains(e.Id))
                .ToDictionaryAsync(e => e.Id, e => e.EconomicNumber, ct);

            var dtos = assignments.Select(a =>
                MapAssignmentToDto(
                    a,
                    carriers.GetValueOrDefault(a.ThirdPartyCarrierId, "N/A"),
                    equipments.GetValueOrDefault(a.CarrierAssignedEquipmentId, "N/A"))
            ).ToList();

            return Result<PagedResult<SubcontractedTripAssignmentDto>>.Success(
                new PagedResult<SubcontractedTripAssignmentDto>(dtos, total, page, pageSize));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al consultar asignaciones de viajes subcontratados.");
            return Result<PagedResult<SubcontractedTripAssignmentDto>>.Failure($"Error interno: {ex.Message}");
        }
    }

    public async Task<Result<SubcontractedTripAssignmentDto>> CompleteDeliveryAsync(
        int assignmentId, DateTime deliveryDate, CancellationToken ct = default)
    {
        try
        {
            var assignment = await _context.SubcontractedTripAssignments.FindAsync(new object[] { assignmentId }, ct);
            if (assignment == null)
                return Result<SubcontractedTripAssignmentDto>.Failure("Asignación de viaje no encontrada.");

            assignment.ActualDeliveryDate = deliveryDate;
            assignment.Status = "Entregado";

            var equipment = await _context.CarrierAssignedEquipments.FindAsync(new object[] { assignment.CarrierAssignedEquipmentId }, ct);
            if (equipment != null)
            {
                equipment.Status = "Disponible";
            }

            await _context.SaveChangesAsync(ct);

            var carrier = await _context.ThirdPartyCarriers.FindAsync(new object[] { assignment.ThirdPartyCarrierId }, ct);

            return Result<SubcontractedTripAssignmentDto>.Success(
                MapAssignmentToDto(assignment, carrier?.BusinessName ?? "N/A", equipment?.EconomicNumber ?? "N/A"));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al confirmar entrega de viaje permisionario.");
            return Result<SubcontractedTripAssignmentDto>.Failure($"Error al actualizar estatus de entrega: {ex.Message}");
        }
    }

    private static SubcontractedTripAssignmentDto MapAssignmentToDto(
        SubcontractedTripAssignment a, string carrierName, string equipmentNumber) => new(
        a.Id,
        a.CompanyId,
        a.AssignmentFolio,
        a.ThirdPartyCarrierId,
        carrierName,
        a.CarrierAssignedEquipmentId,
        equipmentNumber,
        a.TripAssignmentOrderId,
        a.ClientName,
        a.OriginCity,
        a.DestinationCity,
        a.AgreedFreightRate,
        a.AdvanceFuelAmount,
        a.AdvanceTollAmount,
        a.AdvanceCashAmount,
        a.Currency,
        a.ScheduledDeparture,
        a.ActualDeliveryDate,
        a.Status,
        a.InstructionSheetNumber,
        a.CartaPorteFolio,
        a.Notes
    );
}
