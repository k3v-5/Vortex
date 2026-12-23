using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Features.YardOperationsYms.Dtos;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class YardOperationsYmsService
{
    private async Task<List<string>> ValidateOccupiedSlotsFitAsync(
        int patioId,
        int companyId,
        int newSections,
        int newRows,
        int newCols,
        CancellationToken ct)
    {
        var blocks = await _dbContext.YardZoneBlocks
            .AsNoTracking()
            .Where(b => b.TerminalId == patioId && b.CompanyId == companyId && !b.IsDeleted)
            .ToDictionaryAsync(b => b.Id, ct);

        var blockIds = blocks.Keys.ToList();
        var occupied = await _dbContext.YardParkingBaySlots
            .AsNoTracking()
            .Where(s => blockIds.Contains(s.ZoneBlockId) && !s.IsDeleted &&
                (!string.IsNullOrWhiteSpace(s.CurrentVehicleVin) || s.OccupancyStatus == "OCCUPIED"))
            .ToListAsync(ct);

        var conflicts = new List<string>();
        foreach (var s in occupied)
        {
            if (!blocks.TryGetValue(s.ZoneBlockId, out var blk)) continue;
            if (blk.BlockNumber > newSections || s.RowNumber > newRows || s.SlotIndexNumber > newCols)
            {
                conflicts.Add($"VIN: {s.CurrentVehicleVin ?? "OCUPADO"} se encuentra en el {blk.Name}, Cajón {s.SlotIndexNumber}, Fila {s.RowNumber}");
            }
        }
        return conflicts;
    }

    private async Task SynchronizeBlocksAndStallsAsync(
        YardTerminal patio,
        int sections,
        int rows,
        int columns,
        string performer,
        CancellationToken ct)
    {
        var allBlocks = await _dbContext.YardZoneBlocks
            .IgnoreQueryFilters()
            .Where(b => b.TerminalId == patio.Id && b.CompanyId == patio.CompanyId)
            .ToListAsync(ct);

        for (var b = 1; b <= sections; b++)
        {
            var code = $"BLK-{b:D2}";
            var block = allBlocks.FirstOrDefault(x => x.BlockNumber == b || x.BlockCode == code);
            if (block == null)
            {
                block = new YardZoneBlock
                {
                    CompanyId = patio.CompanyId,
                    TerminalId = patio.Id,
                    BlockNumber = b,
                    BlockCode = code,
                    Name = $"Bloque {b}",
                    ZoneType = "STAGING",
                    CapacitySlots = rows * columns,
                    Status = "ACTIVE",
                    CreatedAtUtc = DateTime.UtcNow,
                    CreatedBy = performer
                };
                _dbContext.YardZoneBlocks.Add(block);
                allBlocks.Add(block);
            }
            else
            {
                block.IsDeleted = false;
                block.Status = "ACTIVE";
                block.BlockNumber = b;
                block.CapacitySlots = rows * columns;
                block.DeletedAtUtc = null;
                block.DeletedBy = null;
            }
        }

        foreach (var extra in allBlocks.Where(x => x.BlockNumber > sections))
        {
            extra.IsDeleted = true;
            extra.Status = "INACTIVE";
            extra.DeletedAtUtc = DateTime.UtcNow;
            extra.DeletedBy = performer;
        }

        await _dbContext.SaveChangesAsync(ct);

        var blockIds = allBlocks.Select(x => x.Id).ToList();
        var allSlots = await _dbContext.YardParkingBaySlots
            .IgnoreQueryFilters()
            .Where(s => blockIds.Contains(s.ZoneBlockId) && s.CompanyId == patio.CompanyId)
            .ToListAsync(ct);

        foreach (var block in allBlocks.Where(x => !x.IsDeleted && x.BlockNumber <= sections))
        {
            for (var r = 1; r <= rows; r++)
            {
                for (var c = 1; c <= columns; c++)
                {
                    var slot = allSlots.FirstOrDefault(s => s.ZoneBlockId == block.Id && s.RowNumber == r && s.SlotIndexNumber == c);
                    if (slot == null)
                    {
                        slot = new YardParkingBaySlot
                        {
                            CompanyId = patio.CompanyId,
                            ZoneBlockId = block.Id,
                            RowNumber = r,
                            SlotIndexNumber = c,
                            SlotNumber = $"B{block.BlockNumber}-F{r}-C{c}",
                            OccupancyStatus = "AVAILABLE",
                            CreatedAtUtc = DateTime.UtcNow,
                            CreatedBy = performer
                        };
                        _dbContext.YardParkingBaySlots.Add(slot);
                        allSlots.Add(slot);
                    }
                    else
                    {
                        slot.IsDeleted = false;
                        slot.DeletedAtUtc = null;
                        slot.DeletedBy = null;
                    }
                }
            }

            foreach (var extraSlot in allSlots.Where(s => s.ZoneBlockId == block.Id && (s.RowNumber > rows || s.SlotIndexNumber > columns)))
            {
                extraSlot.IsDeleted = true;
                extraSlot.DeletedAtUtc = DateTime.UtcNow;
                extraSlot.DeletedBy = performer;
            }
        }

        await _dbContext.SaveChangesAsync(ct);
    }

    private async Task<YardPatioLayoutConfigLegacyDto> BuildPatioConfigDtoAsync(
        YardTerminal patio,
        int statusCode,
        string message,
        CancellationToken ct)
    {
        var blocks = await _dbContext.YardZoneBlocks
            .AsNoTracking()
            .Where(b => b.TerminalId == patio.Id && b.CompanyId == patio.CompanyId && !b.IsDeleted)
            .OrderBy(b => b.BlockNumber)
            .ToListAsync(ct);

        var blockMap = blocks.ToDictionary(b => b.Id, b => b.BlockNumber);
        var blockIds = blocks.Select(b => b.Id).ToList();

        var stalls = await _dbContext.YardParkingBaySlots
            .AsNoTracking()
            .Where(s => blockIds.Contains(s.ZoneBlockId) && !s.IsDeleted)
            .OrderBy(s => s.RowNumber)
            .ThenBy(s => s.SlotIndexNumber)
            .ToListAsync(ct);

        return new YardPatioLayoutConfigLegacyDto(
            patio.Id,
            patio.CompanyId,
            patio.Name,
            patio.SectionsCount,
            patio.RowsCount,
            patio.ColumnsPerSectionCount,
            statusCode,
            message,
            blocks.Select(b => new YardPatioBlockLegacyDto(b.Id, b.BlockNumber, b.Name)).ToList(),
            stalls.Select(s => new YardPatioStallLegacyDto(
                s.Id,
                s.ZoneBlockId,
                blockMap.TryGetValue(s.ZoneBlockId, out var num) ? num : 0,
                s.RowNumber,
                s.SlotIndexNumber,
                s.SlotNumber,
                s.CurrentVehicleVin)).ToList());
    }
}
