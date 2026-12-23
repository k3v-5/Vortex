using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Features.YardOperationsYms.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class YardOperationsYmsService
{
    public async Task<Result<List<YardZoneBlockDto>>> GetZoneBlocksAsync(int terminalId, CancellationToken ct = default)
    {
        var companyId = _dbContext.CurrentCompanyId != 0 ? _dbContext.CurrentCompanyId : 1;

        var blocks = await _dbContext.YardZoneBlocks
            .Include(b => b.Slots)
            .Where(b => b.CompanyId == companyId && b.TerminalId == terminalId)
            .OrderBy(b => b.BlockCode)
            .ToListAsync(ct);

        var dtos = blocks.Select(b => new YardZoneBlockDto(
            b.Id,
            b.CompanyId,
            b.TerminalId,
            b.BlockCode,
            b.Name,
            b.ZoneType,
            b.CapacitySlots,
            b.Status,
            b.Slots.Count(s => s.OccupancyStatus == "OCCUPIED"),
            b.Slots.Count(s => s.OccupancyStatus == "AVAILABLE")
        )).ToList();

        return Result<List<YardZoneBlockDto>>.Success(dtos);
    }

    public async Task<Result<YardZoneBlockDto>> CreateZoneBlockAsync(CreateYardZoneBlockRequest request, CancellationToken ct = default)
    {
        var companyId = _dbContext.CurrentCompanyId != 0 ? _dbContext.CurrentCompanyId : 1;

        var block = new YardZoneBlock
        {
            CompanyId = companyId,
            TerminalId = request.TerminalId,
            BlockCode = request.BlockCode,
            Name = request.Name,
            ZoneType = request.ZoneType,
            CapacitySlots = request.CapacitySlots,
            Status = "ACTIVE",
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "API_USER"
        };

        _dbContext.YardZoneBlocks.Add(block);
        await _dbContext.SaveChangesAsync(ct);

        var dto = new YardZoneBlockDto(
            block.Id,
            block.CompanyId,
            block.TerminalId,
            block.BlockCode,
            block.Name,
            block.ZoneType,
            block.CapacitySlots,
            block.Status,
            0,
            block.CapacitySlots
        );

        return Result<YardZoneBlockDto>.Success(dto);
    }

    public async Task<Result<List<YardParkingBaySlotDto>>> GetParkingBaySlotsAsync(int terminalId, int? zoneBlockId, string? occupancyStatus, CancellationToken ct = default)
    {
        var companyId = _dbContext.CurrentCompanyId != 0 ? _dbContext.CurrentCompanyId : 1;

        var query = _dbContext.YardParkingBaySlots
            .Include(s => s.ZoneBlock)
            .Where(s => s.CompanyId == companyId && s.ZoneBlock != null && s.ZoneBlock.TerminalId == terminalId);

        if (zoneBlockId.HasValue && zoneBlockId.Value > 0)
            query = query.Where(s => s.ZoneBlockId == zoneBlockId.Value);

        if (!string.IsNullOrWhiteSpace(occupancyStatus))
            query = query.Where(s => s.OccupancyStatus == occupancyStatus);

        var slots = await query.OrderBy(s => s.SlotNumber).ToListAsync(ct);

        var dtos = slots.Select(s => new YardParkingBaySlotDto(
            s.Id,
            s.CompanyId,
            s.ZoneBlockId,
            s.SlotNumber,
            s.AllowedVehicleType,
            s.IsReeferPowered,
            s.OccupancyStatus,
            s.CurrentVehicleEconomicNumber,
            s.CurrentVehicleVin,
            s.OccupiedSinceUtc,
            s.ZoneBlock?.Name ?? "Zona",
            s.ZoneBlock?.BlockCode ?? string.Empty
        )).ToList();

        return Result<List<YardParkingBaySlotDto>>.Success(dtos);
    }

    public async Task<Result<YardParkingBaySlotDto>> AssignBaySlotAsync(AssignBaySlotRequest request, CancellationToken ct = default)
    {
        var companyId = _dbContext.CurrentCompanyId != 0 ? _dbContext.CurrentCompanyId : 1;

        var slot = await _dbContext.YardParkingBaySlots
            .Include(s => s.ZoneBlock)
            .FirstOrDefaultAsync(s => s.Id == request.SlotId && s.CompanyId == companyId, ct);

        if (slot == null)
            return Result<YardParkingBaySlotDto>.Failure($"Cajón no encontrado con ID {request.SlotId}.");

        slot.OccupancyStatus = "OCCUPIED";
        slot.CurrentVehicleEconomicNumber = request.EconomicNumber;
        slot.CurrentVehicleVin = request.Vin;
        slot.OccupiedSinceUtc = DateTime.UtcNow;
        slot.UpdatedAtUtc = DateTime.UtcNow;
        slot.UpdatedBy = "API_USER";

        await _dbContext.SaveChangesAsync(ct);

        var dto = new YardParkingBaySlotDto(
            slot.Id,
            slot.CompanyId,
            slot.ZoneBlockId,
            slot.SlotNumber,
            slot.AllowedVehicleType,
            slot.IsReeferPowered,
            slot.OccupancyStatus,
            slot.CurrentVehicleEconomicNumber,
            slot.CurrentVehicleVin,
            slot.OccupiedSinceUtc,
            slot.ZoneBlock?.Name ?? "Zona",
            slot.ZoneBlock?.BlockCode ?? string.Empty
        );

        return Result<YardParkingBaySlotDto>.Success(dto);
    }

    public async Task<Result<YardParkingBaySlotDto>> ReleaseBaySlotAsync(int slotId, CancellationToken ct = default)
    {
        var companyId = _dbContext.CurrentCompanyId != 0 ? _dbContext.CurrentCompanyId : 1;

        var slot = await _dbContext.YardParkingBaySlots
            .Include(s => s.ZoneBlock)
            .FirstOrDefaultAsync(s => s.Id == slotId && s.CompanyId == companyId, ct);

        if (slot == null)
            return Result<YardParkingBaySlotDto>.Failure($"Cajón no encontrado con ID {slotId}.");

        slot.OccupancyStatus = "AVAILABLE";
        slot.CurrentVehicleEconomicNumber = null;
        slot.CurrentVehicleVin = null;
        slot.OccupiedSinceUtc = null;
        slot.UpdatedAtUtc = DateTime.UtcNow;
        slot.UpdatedBy = "API_USER";

        await _dbContext.SaveChangesAsync(ct);

        var dto = new YardParkingBaySlotDto(
            slot.Id,
            slot.CompanyId,
            slot.ZoneBlockId,
            slot.SlotNumber,
            slot.AllowedVehicleType,
            slot.IsReeferPowered,
            slot.OccupancyStatus,
            null,
            null,
            null,
            slot.ZoneBlock?.Name ?? "Zona",
            slot.ZoneBlock?.BlockCode ?? string.Empty
        );

        return Result<YardParkingBaySlotDto>.Success(dto);
    }
}
