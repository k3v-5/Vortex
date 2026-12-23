using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Vortex.Application.Features.YardManagement;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;

namespace Vortex.Infrastructure.Services;

public partial class YardManagementService
{
    #region Layout y Cajones de Estacionamiento (YardParkingSlot)

    public async Task<Result<List<YardParkingSlotDto>>> GetParkingSlotsAsync(int yardId, CancellationToken ct = default)
    {
        try
        {
            var yard = await _context.YardFacilities.AsNoTracking().FirstOrDefaultAsync(y => y.Id == yardId, ct);
            if (yard == null)
            {
                return Result<List<YardParkingSlotDto>>.Failure($"No se encontró el patio con ID {yardId}.");
            }

            var slots = await _context.YardParkingSlots
                .AsNoTracking()
                .Where(s => s.YardFacilityId == yardId)
                .OrderBy(s => s.BlockZone)
                .ThenBy(s => s.SlotNumber)
                .ToListAsync(ct);

            var now = DateTime.UtcNow;
            var dtos = slots.Select(s =>
            {
                var dwellHours = s.OccupiedSinceUtc.HasValue ? (int)(now - s.OccupiedSinceUtc.Value).TotalHours : 0;
                return new YardParkingSlotDto(
                    s.Id,
                    s.CompanyId,
                    s.YardFacilityId,
                    yard.YardName,
                    s.BlockZone,
                    s.SlotNumber,
                    s.SlotName,
                    s.IsDockBay,
                    s.Status,
                    s.OccupyingEquipmentNumber,
                    s.OccupyingVin,
                    s.OccupiedSinceUtc,
                    dwellHours,
                    s.AssignedCustomerName,
                    s.Notes
                );
            }).ToList();

            return Result<List<YardParkingSlotDto>>.Success(dtos);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al consultar cajones de patio {YardId}.", yardId);
            return Result<List<YardParkingSlotDto>>.Failure("Error al consultar cajones: " + ex.Message);
        }
    }

    public async Task<Result<YardParkingSlotDto>> AssignParkingSlotAsync(AssignParkingSlotCommand command, CancellationToken ct = default)
    {
        try
        {
            var slot = await _context.YardParkingSlots.FirstOrDefaultAsync(s => s.Id == command.SlotId, ct);
            if (slot == null)
            {
                return Result<YardParkingSlotDto>.Failure($"No se encontró el cajón con ID {command.SlotId}.");
            }

            slot.Status = YardParkingSlotStatus.Occupied;
            slot.OccupyingEquipmentNumber = command.OccupyingEquipmentNumber.Trim();
            slot.OccupyingVin = command.OccupyingVin?.Trim() ?? string.Empty;
            slot.OccupiedSinceUtc = DateTime.UtcNow;
            slot.AssignedCustomerName = command.AssignedCustomerName?.Trim() ?? string.Empty;
            slot.Notes = command.Notes ?? string.Empty;
            slot.UpdatedAtUtc = DateTime.UtcNow;
            slot.UpdatedBy = "YardMaster";

            await _context.SaveChangesAsync(ct);

            var yard = await _context.YardFacilities.AsNoTracking().FirstOrDefaultAsync(y => y.Id == slot.YardFacilityId, ct);

            return Result<YardParkingSlotDto>.Success(new YardParkingSlotDto(
                slot.Id,
                slot.CompanyId,
                slot.YardFacilityId,
                yard?.YardName ?? string.Empty,
                slot.BlockZone,
                slot.SlotNumber,
                slot.SlotName,
                slot.IsDockBay,
                slot.Status,
                slot.OccupyingEquipmentNumber,
                slot.OccupyingVin,
                slot.OccupiedSinceUtc,
                0,
                slot.AssignedCustomerName,
                slot.Notes
            ));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al asignar cajón {SlotId}.", command.SlotId);
            return Result<YardParkingSlotDto>.Failure("Error al asignar cajón: " + ex.Message);
        }
    }

    public async Task<Result<YardParkingSlotDto>> ReleaseParkingSlotAsync(ReleaseParkingSlotCommand command, CancellationToken ct = default)
    {
        try
        {
            var slot = await _context.YardParkingSlots.FirstOrDefaultAsync(s => s.Id == command.SlotId, ct);
            if (slot == null)
            {
                return Result<YardParkingSlotDto>.Failure($"No se encontró el cajón con ID {command.SlotId}.");
            }

            slot.Status = YardParkingSlotStatus.Available;
            slot.OccupyingEquipmentNumber = string.Empty;
            slot.OccupyingVin = string.Empty;
            slot.OccupiedSinceUtc = null;
            slot.AssignedCustomerName = string.Empty;
            slot.Notes = string.IsNullOrWhiteSpace(command.Notes) ? slot.Notes : command.Notes;
            slot.UpdatedAtUtc = DateTime.UtcNow;
            slot.UpdatedBy = "YardMaster";

            await _context.SaveChangesAsync(ct);

            var yard = await _context.YardFacilities.AsNoTracking().FirstOrDefaultAsync(y => y.Id == slot.YardFacilityId, ct);

            return Result<YardParkingSlotDto>.Success(new YardParkingSlotDto(
                slot.Id,
                slot.CompanyId,
                slot.YardFacilityId,
                yard?.YardName ?? string.Empty,
                slot.BlockZone,
                slot.SlotNumber,
                slot.SlotName,
                slot.IsDockBay,
                slot.Status,
                slot.OccupyingEquipmentNumber,
                slot.OccupyingVin,
                null,
                0,
                slot.AssignedCustomerName,
                slot.Notes
            ));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al liberar cajón {SlotId}.", command.SlotId);
            return Result<YardParkingSlotDto>.Failure("Error al liberar cajón: " + ex.Message);
        }
    }

    #endregion

    #region Tarifas y Cálculo de Estadías / Demoras (YardDemurrageTariff)

    public async Task<Result<List<YardDemurrageTariffDto>>> GetDemurrageTariffsAsync(int? yardId = null, CancellationToken ct = default)
    {
        try
        {
            var query = _context.YardDemurrageTariffs.AsNoTracking();
            if (yardId.HasValue && yardId.Value > 0)
            {
                query = query.Where(t => t.YardFacilityId == yardId.Value);
            }

            var tariffs = await query.OrderBy(t => t.TariffCode).ToListAsync(ct);
            var yardIds = tariffs.Select(t => t.YardFacilityId).Distinct().ToList();
            var yards = await _context.YardFacilities
                .AsNoTracking()
                .Where(y => yardIds.Contains(y.Id))
                .ToDictionaryAsync(y => y.Id, ct);

            var dtos = tariffs.Select(t => new YardDemurrageTariffDto(
                t.Id,
                t.CompanyId,
                t.YardFacilityId,
                yards.TryGetValue(t.YardFacilityId, out var y) ? y.YardName : string.Empty,
                t.TariffCode,
                t.ConceptDescription,
                t.CustomerId,
                t.CustomerName,
                t.FreeHoursAllowed,
                t.RatePerHourAfterFreeTime,
                t.Currency,
                t.AutomaticBilling,
                t.IsActive,
                t.Notes
            )).ToList();

            return Result<List<YardDemurrageTariffDto>>.Success(dtos);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al consultar tarifas de demoras.");
            return Result<List<YardDemurrageTariffDto>>.Failure("Error al consultar tarifas de demoras: " + ex.Message);
        }
    }

    public async Task<Result<YardDemurrageTariffDto>> UpdateDemurrageTariffAsync(SaveYardDemurrageTariffCommand command, CancellationToken ct = default)
    {
        try
        {
            var yard = await _context.YardFacilities.AsNoTracking().FirstOrDefaultAsync(y => y.Id == command.YardFacilityId, ct);
            if (yard == null)
            {
                return Result<YardDemurrageTariffDto>.Failure($"No se encontró el patio con ID {command.YardFacilityId}.");
            }

            var tariff = await _context.YardDemurrageTariffs
                .FirstOrDefaultAsync(t => t.YardFacilityId == command.YardFacilityId && t.TariffCode == command.TariffCode, ct);

            if (tariff == null)
            {
                tariff = new YardDemurrageTariff
                {
                    CompanyId = CurrentCompanyId,
                    YardFacilityId = command.YardFacilityId,
                    TariffCode = command.TariffCode.Trim(),
                    ConceptDescription = command.ConceptDescription.Trim(),
                    CustomerId = command.CustomerId,
                    CustomerName = command.CustomerName?.Trim() ?? string.Empty,
                    FreeHoursAllowed = command.FreeHoursAllowed,
                    RatePerHourAfterFreeTime = command.RatePerHourAfterFreeTime,
                    Currency = string.IsNullOrWhiteSpace(command.Currency) ? "MXN" : command.Currency.Trim(),
                    AutomaticBilling = command.AutomaticBilling,
                    IsActive = true,
                    Notes = command.Notes ?? string.Empty,
                    CreatedBy = "System",
                    CreatedAtUtc = DateTime.UtcNow
                };
                _context.YardDemurrageTariffs.Add(tariff);
            }
            else
            {
                tariff.ConceptDescription = command.ConceptDescription.Trim();
                tariff.CustomerId = command.CustomerId;
                tariff.CustomerName = command.CustomerName?.Trim() ?? string.Empty;
                tariff.FreeHoursAllowed = command.FreeHoursAllowed;
                tariff.RatePerHourAfterFreeTime = command.RatePerHourAfterFreeTime;
                tariff.Currency = string.IsNullOrWhiteSpace(command.Currency) ? "MXN" : command.Currency.Trim();
                tariff.AutomaticBilling = command.AutomaticBilling;
                tariff.Notes = command.Notes ?? string.Empty;
                tariff.UpdatedAtUtc = DateTime.UtcNow;
                tariff.UpdatedBy = "System";
            }

            await _context.SaveChangesAsync(ct);

            return Result<YardDemurrageTariffDto>.Success(new YardDemurrageTariffDto(
                tariff.Id,
                tariff.CompanyId,
                tariff.YardFacilityId,
                yard.YardName,
                tariff.TariffCode,
                tariff.ConceptDescription,
                tariff.CustomerId,
                tariff.CustomerName,
                tariff.FreeHoursAllowed,
                tariff.RatePerHourAfterFreeTime,
                tariff.Currency,
                tariff.AutomaticBilling,
                tariff.IsActive,
                tariff.Notes
            ));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al guardar tarifa de demoras.");
            return Result<YardDemurrageTariffDto>.Failure("Error al guardar tarifa: " + ex.Message);
        }
    }

    public async Task<Result<CalculateDemurrageResultDto>> CalculateDemurrageAsync(
        int yardId, int customerId, string equipmentNumber, DateTime arrivalUtc, DateTime departureUtc, CancellationToken ct = default)
    {
        try
        {
            var policy = _policyProvider.GetPolicy<IYardManagementPolicy>(CurrentCompanyId);

            var tariff = await _context.YardDemurrageTariffs
                .AsNoTracking()
                .FirstOrDefaultAsync(t => t.YardFacilityId == yardId && (customerId == 0 || t.CustomerId == customerId), ct);

            int freeHours = tariff?.FreeHoursAllowed ?? policy.StandardFreeDemurrageHours;
            decimal hourlyRate = tariff?.RatePerHourAfterFreeTime ?? policy.DefaultDemurrageHourlyRate;
            string currency = tariff?.Currency ?? "MXN";

            var totalHours = (decimal)Math.Max(0, (departureUtc - arrivalUtc).TotalHours);
            var billableHours = Math.Max(0m, Math.Ceiling(totalHours - freeHours));
            var charge = policy.CalculateDemurrageCharge(arrivalUtc, departureUtc, freeHours, hourlyRate);

            bool requiresSpecialAuth = totalHours >= policy.CriticalYardDwellTimeAlertHours;

            var result = new CalculateDemurrageResultDto(
                yardId,
                equipmentNumber,
                arrivalUtc,
                departureUtc,
                Math.Round(totalHours, 2),
                freeHours,
                billableHours,
                hourlyRate,
                charge,
                currency,
                requiresSpecialAuth
            );

            return Result<CalculateDemurrageResultDto>.Success(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al calcular demoras para equipo {Equip}.", equipmentNumber);
            return Result<CalculateDemurrageResultDto>.Failure("Error al calcular demoras: " + ex.Message);
        }
    }

    #endregion
}
