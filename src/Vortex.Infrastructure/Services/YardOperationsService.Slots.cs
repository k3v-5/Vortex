using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;

namespace Vortex.Infrastructure.Services;

public partial class YardOperationsService
{
    public async Task<IEnumerable<YardBaySlotDto>> GetYardBaySlotsAsync(int yardLocationId, int? companyId = null, string? slotType = null, string? occupancyStatus = null, CancellationToken cancellationToken = default)
    {
        var targetCompanyId = ResolveCompanyId(companyId);
        var policy = _policyProvider.GetPolicy<IYardOperationsPolicy>(targetCompanyId);

        var query = _context.YardBaySlots.AsNoTracking()
            .Where(s => s.CompanyId == targetCompanyId && s.YardLocationId == yardLocationId);

        if (!string.IsNullOrWhiteSpace(slotType))
        {
            query = query.Where(s => s.SlotType == slotType);
        }

        if (!string.IsNullOrWhiteSpace(occupancyStatus))
        {
            query = query.Where(s => s.OccupancyStatus == occupancyStatus);
        }

        var list = await query.OrderBy(s => s.BlockZone).ThenBy(s => s.SlotNumber).ToListAsync(cancellationToken);
        return list.Select(s => MapSlotToDto(s, policy));
    }

    public async Task<YardBaySlotDto?> GetYardBaySlotByIdAsync(int id, int? companyId = null, CancellationToken cancellationToken = default)
    {
        var targetCompanyId = ResolveCompanyId(companyId);
        var policy = _policyProvider.GetPolicy<IYardOperationsPolicy>(targetCompanyId);

        var slot = await _context.YardBaySlots.AsNoTracking()
            .FirstOrDefaultAsync(s => s.Id == id && s.CompanyId == targetCompanyId, cancellationToken);
        return slot == null ? null : MapSlotToDto(slot, policy);
    }

    public async Task<YardBaySlotDto> CreateYardBaySlotAsync(CreateYardBaySlotDto dto, int? companyId = null, CancellationToken cancellationToken = default)
    {
        await _createSlotValidator.ValidateAndThrowAsync(dto, cancellationToken);
        var targetCompanyId = ResolveCompanyId(companyId);
        var policy = _policyProvider.GetPolicy<IYardOperationsPolicy>(targetCompanyId);

        var entity = new YardBaySlot
        {
            CompanyId = targetCompanyId,
            YardLocationId = dto.YardLocationId,
            SlotNumber = dto.SlotNumber.Trim().ToUpperInvariant(),
            BlockZone = dto.BlockZone.Trim().ToUpperInvariant(),
            SlotType = dto.SlotType,
            OccupancyStatus = "DISPONIBLE",
            Notes = dto.Notes
        };

        _context.YardBaySlots.Add(entity);
        await _context.SaveChangesAsync(cancellationToken);

        return MapSlotToDto(entity, policy);
    }

    public async Task<YardBaySlotDto> UpdateYardBaySlotAsync(int id, UpdateYardBaySlotDto dto, int? companyId = null, CancellationToken cancellationToken = default)
    {
        await _updateSlotValidator.ValidateAndThrowAsync(dto, cancellationToken);
        var targetCompanyId = ResolveCompanyId(companyId);
        var policy = _policyProvider.GetPolicy<IYardOperationsPolicy>(targetCompanyId);

        var entity = await _context.YardBaySlots
            .FirstOrDefaultAsync(s => s.Id == id && s.CompanyId == targetCompanyId, cancellationToken)
            ?? throw new KeyNotFoundException($"El cajón/bahía con ID {id} no existe en la empresa {targetCompanyId}.");

        entity.SlotNumber = dto.SlotNumber.Trim().ToUpperInvariant();
        entity.BlockZone = dto.BlockZone.Trim().ToUpperInvariant();
        entity.SlotType = dto.SlotType;
        entity.OccupancyStatus = dto.OccupancyStatus;
        entity.Notes = dto.Notes;

        await _context.SaveChangesAsync(cancellationToken);
        return MapSlotToDto(entity, policy);
    }

    public async Task<YardBaySlotDto> AssignSlotOccupantAsync(int id, AssignSlotOccupantDto dto, int? companyId = null, CancellationToken cancellationToken = default)
    {
        await _assignOccupantValidator.ValidateAndThrowAsync(dto, cancellationToken);
        var targetCompanyId = ResolveCompanyId(companyId);
        var policy = _policyProvider.GetPolicy<IYardOperationsPolicy>(targetCompanyId);

        var entity = await _context.YardBaySlots
            .FirstOrDefaultAsync(s => s.Id == id && s.CompanyId == targetCompanyId, cancellationToken)
            ?? throw new KeyNotFoundException($"El cajón/bahía con ID {id} no existe en la empresa {targetCompanyId}.");

        entity.CurrentUnitEconomicNumber = dto.CurrentUnitEconomicNumber?.Trim().ToUpperInvariant();
        entity.CurrentTrailerEconomicNumber = dto.CurrentTrailerEconomicNumber?.Trim().ToUpperInvariant();
        entity.CurrentVinOrContainer = dto.CurrentVinOrContainer?.Trim().ToUpperInvariant();
        entity.OccupancyStatus = "OCUPADO";
        entity.OccupiedSinceUtc = DateTime.UtcNow;
        if (!string.IsNullOrWhiteSpace(dto.Notes))
        {
            entity.Notes = dto.Notes;
        }

        await _context.SaveChangesAsync(cancellationToken);
        return MapSlotToDto(entity, policy);
    }

    public async Task<YardBaySlotDto> ReleaseSlotAsync(int id, int? companyId = null, CancellationToken cancellationToken = default)
    {
        var targetCompanyId = ResolveCompanyId(companyId);
        var policy = _policyProvider.GetPolicy<IYardOperationsPolicy>(targetCompanyId);

        var entity = await _context.YardBaySlots
            .FirstOrDefaultAsync(s => s.Id == id && s.CompanyId == targetCompanyId, cancellationToken)
            ?? throw new KeyNotFoundException($"El cajón/bahía con ID {id} no existe en la empresa {targetCompanyId}.");

        entity.CurrentUnitEconomicNumber = null;
        entity.CurrentTrailerEconomicNumber = null;
        entity.CurrentVinOrContainer = null;
        entity.OccupancyStatus = "DISPONIBLE";
        entity.OccupiedSinceUtc = null;

        await _context.SaveChangesAsync(cancellationToken);
        return MapSlotToDto(entity, policy);
    }

    private static YardBaySlotDto MapSlotToDto(YardBaySlot s, IYardOperationsPolicy policy)
    {
        var dwellMinutes = 0;
        var isExceeded = false;
        if (s.OccupiedSinceUtc.HasValue && s.OccupancyStatus == "OCUPADO")
        {
            var timeSpan = DateTime.UtcNow - s.OccupiedSinceUtc.Value;
            dwellMinutes = (int)timeSpan.TotalMinutes;
            isExceeded = policy.IsDwellTimeExceeded(timeSpan, s.SlotType);
        }

        return new YardBaySlotDto(
            s.Id,
            s.CompanyId,
            s.YardLocationId,
            s.SlotNumber,
            s.BlockZone,
            s.SlotType,
            s.OccupancyStatus,
            s.CurrentUnitEconomicNumber,
            s.CurrentTrailerEconomicNumber,
            s.CurrentVinOrContainer,
            s.OccupiedSinceUtc,
            dwellMinutes,
            isExceeded,
            s.Notes,
            s.CreatedAtUtc
        );
    }
}
