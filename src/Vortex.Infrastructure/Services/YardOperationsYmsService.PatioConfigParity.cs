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
    private int ResolvePatioCompanyId(int? companyId) =>
        companyId is > 0 ? companyId.Value : _dbContext.CurrentCompanyId;

    public async Task<Result<YardPatioLayoutConfigLegacyDto>> GetPatioLayoutConfigLegacyAsync(
        int id,
        int? companyId,
        CancellationToken ct = default)
    {
        var resolvedCompanyId = ResolvePatioCompanyId(companyId);
        if (resolvedCompanyId <= 0 || id <= 0)
            return Result<YardPatioLayoutConfigLegacyDto>.Failure("Patio inválido.");

        var patio = await _dbContext.YardTerminals
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id && x.CompanyId == resolvedCompanyId && !x.IsDeleted, ct);

        if (patio == null)
            return Result<YardPatioLayoutConfigLegacyDto>.Failure("Configuración de patio no encontrada.");

        return Result<YardPatioLayoutConfigLegacyDto>.Success(await BuildPatioConfigDtoAsync(patio, 200, string.Empty, ct));
    }

    public async Task<Result<YardPatioLayoutConfigLegacyDto>> SavePatioLayoutConfigLegacyAsync(
        SavePatioLayoutConfigLegacyRequest request,
        CancellationToken ct = default)
    {
        var resolvedCompanyId = ResolvePatioCompanyId(request.CompanyId);
        if (resolvedCompanyId <= 0)
            return Result<YardPatioLayoutConfigLegacyDto>.Failure("Empresa requerida.");

        if (string.IsNullOrWhiteSpace(request.Nombre) || request.Secciones <= 0 || request.Filas <= 0 || request.Columnas <= 0)
            return Result<YardPatioLayoutConfigLegacyDto>.Failure("No se pudo guardar, por favor contacte a soporte");

        var performer = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        YardTerminal patio;

        if (request.Id > 0)
        {
            var existing = await _dbContext.YardTerminals
                .FirstOrDefaultAsync(x => x.Id == request.Id && x.CompanyId == resolvedCompanyId && !x.IsDeleted, ct);

            if (existing == null)
                return Result<YardPatioLayoutConfigLegacyDto>.Failure("No se pudo guardar, por favor contacte a soporte");

            var conflicts = await ValidateOccupiedSlotsFitAsync(existing.Id, resolvedCompanyId, request.Secciones, request.Filas, request.Columnas, ct);
            if (conflicts.Count > 0)
                return Result<YardPatioLayoutConfigLegacyDto>.Failure(string.Join("<br/>", conflicts));

            patio = existing;
        }
        else
        {
            var codeSuffix = Guid.NewGuid().ToString("N")[..6].ToUpperInvariant();
            patio = new YardTerminal
            {
                CompanyId = resolvedCompanyId,
                TerminalCode = $"PAT-{resolvedCompanyId}-{codeSuffix}",
                Status = "ACTIVE",
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = performer
            };
            _dbContext.YardTerminals.Add(patio);
        }

        patio.Name = request.Nombre.Trim();
        patio.SectionsCount = request.Secciones;
        patio.RowsCount = request.Filas;
        patio.ColumnsPerSectionCount = request.Columnas;
        patio.TotalTrailerCapacity = request.Secciones * request.Filas * request.Columnas;
        patio.UpdatedAtUtc = DateTime.UtcNow;
        patio.UpdatedBy = performer;

        await _dbContext.SaveChangesAsync(ct);
        await SynchronizeBlocksAndStallsAsync(patio, request.Secciones, request.Filas, request.Columnas, performer, ct);

        return Result<YardPatioLayoutConfigLegacyDto>.Success(
            await BuildPatioConfigDtoAsync(patio, 200, "Patio guardado correctamente.", ct));
    }

    public async Task<Result<string>> DeletePatioLayoutConfigLegacyAsync(
        int id,
        int? companyId,
        string? user,
        CancellationToken ct = default)
    {
        var resolvedCompanyId = ResolvePatioCompanyId(companyId);
        if (resolvedCompanyId <= 0 || id <= 0)
            return Result<string>.Failure("Registro inválido.");

        var patio = await _dbContext.YardTerminals
            .FirstOrDefaultAsync(x => x.Id == id && x.CompanyId == resolvedCompanyId && !x.IsDeleted, ct);

        if (patio == null)
            return Result<string>.Failure("Configuración de patio no encontrada.");

        var blockIds = await _dbContext.YardZoneBlocks
            .Where(b => b.TerminalId == id && b.CompanyId == resolvedCompanyId && !b.IsDeleted)
            .Select(b => b.Id)
            .ToListAsync(ct);

        var hasOccupied = await _dbContext.YardParkingBaySlots
            .AnyAsync(s => blockIds.Contains(s.ZoneBlockId) && !s.IsDeleted &&
                (!string.IsNullOrWhiteSpace(s.CurrentVehicleVin) || s.OccupancyStatus == "OCCUPIED"), ct);

        if (hasOccupied)
            return Result<string>.Failure("El patio tiene unidades estacionadas y no puede eliminarse.");

        var performer = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        patio.IsDeleted = true;
        patio.Status = "INACTIVE";
        patio.DeletedAtUtc = DateTime.UtcNow;
        patio.DeletedBy = performer;

        var blocks = await _dbContext.YardZoneBlocks
            .Where(b => b.TerminalId == id && b.CompanyId == resolvedCompanyId && !b.IsDeleted)
            .ToListAsync(ct);
        foreach (var block in blocks)
        {
            block.IsDeleted = true;
            block.Status = "INACTIVE";
            block.DeletedAtUtc = DateTime.UtcNow;
            block.DeletedBy = performer;
        }

        var slots = await _dbContext.YardParkingBaySlots
            .Where(s => blockIds.Contains(s.ZoneBlockId) && !s.IsDeleted)
            .ToListAsync(ct);
        foreach (var slot in slots)
        {
            slot.IsDeleted = true;
            slot.DeletedAtUtc = DateTime.UtcNow;
            slot.DeletedBy = performer;
        }

        await _dbContext.SaveChangesAsync(ct);
        return Result<string>.Success("Patio eliminado correctamente.");
    }

    public async Task<Result<YardPatioBlockLegacyDto>> RenamePatioBlockLegacyAsync(
        RenamePatioBlockLegacyRequest request,
        CancellationToken ct = default)
    {
        var resolvedCompanyId = ResolvePatioCompanyId(request.CompanyId);
        if (resolvedCompanyId <= 0 || request.PatioId <= 0)
            return Result<YardPatioBlockLegacyDto>.Failure("No se pudo actualizar el nombre, por favor contacte a soporte");

        if (string.Equals(request.NombreNuevo?.Trim(), request.NombreOriginal?.Trim(), StringComparison.Ordinal))
            return Result<YardPatioBlockLegacyDto>.Failure("No hubo cambios en el nombre del Bloque");

        var nombreNuevo = request.NombreNuevo?.Trim() ?? string.Empty;
        if (string.IsNullOrWhiteSpace(nombreNuevo))
            return Result<YardPatioBlockLegacyDto>.Failure("No se pudo actualizar el nombre, por favor contacte a soporte");

        var block = await _dbContext.YardZoneBlocks
            .FirstOrDefaultAsync(b => b.Id == request.BlockId && b.TerminalId == request.PatioId && b.CompanyId == resolvedCompanyId && !b.IsDeleted, ct);

        if (block == null)
            return Result<YardPatioBlockLegacyDto>.Failure("No se pudo actualizar el nombre, por favor contacte a soporte");

        var duplicate = await _dbContext.YardZoneBlocks
            .AsNoTracking()
            .AnyAsync(b => b.TerminalId == request.PatioId && b.CompanyId == resolvedCompanyId && b.Id != block.Id && !b.IsDeleted &&
                b.Name.ToLower() == nombreNuevo.ToLower(), ct);

        if (duplicate)
            return Result<YardPatioBlockLegacyDto>.Failure("Ya existe un Bloque con ese nombre, favor de elegir uno único");

        block.Name = nombreNuevo;
        block.UpdatedAtUtc = DateTime.UtcNow;
        block.UpdatedBy = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();

        await _dbContext.SaveChangesAsync(ct);
        return Result<YardPatioBlockLegacyDto>.Success(new YardPatioBlockLegacyDto(block.Id, block.BlockNumber, block.Name));
    }

    public async Task<Result<YardPatioStallLegacyDto>> RenamePatioStallLegacyAsync(
        RenamePatioStallLegacyRequest request,
        CancellationToken ct = default)
    {
        var resolvedCompanyId = ResolvePatioCompanyId(request.CompanyId);
        if (resolvedCompanyId <= 0 || request.PatioId <= 0)
            return Result<YardPatioStallLegacyDto>.Failure("No se pudo actualizar el nombre, por favor contacte a soporte");

        if (string.Equals(request.NombreNuevo?.Trim(), request.NombreOriginal?.Trim(), StringComparison.Ordinal))
            return Result<YardPatioStallLegacyDto>.Failure("No hubo cambios en el nombre del Cajón");

        var nombreNuevo = request.NombreNuevo?.Trim() ?? string.Empty;
        if (string.IsNullOrWhiteSpace(nombreNuevo))
            return Result<YardPatioStallLegacyDto>.Failure("No se pudo actualizar el nombre, por favor contacte a soporte");

        var stall = await _dbContext.YardParkingBaySlots
            .FirstOrDefaultAsync(s => s.Id == request.StallId && s.CompanyId == resolvedCompanyId && !s.IsDeleted, ct);

        if (stall == null)
            return Result<YardPatioStallLegacyDto>.Failure("No se pudo actualizar el nombre, por favor contacte a soporte");

        var block = await _dbContext.YardZoneBlocks
            .AsNoTracking()
            .FirstOrDefaultAsync(b => b.Id == stall.ZoneBlockId && b.TerminalId == request.PatioId && b.CompanyId == resolvedCompanyId && !b.IsDeleted, ct);

        if (block == null)
            return Result<YardPatioStallLegacyDto>.Failure("No se pudo actualizar el nombre, por favor contacte a soporte");

        var duplicate = await _dbContext.YardParkingBaySlots
            .AsNoTracking()
            .AnyAsync(s => s.CompanyId == resolvedCompanyId && s.ZoneBlockId == stall.ZoneBlockId && s.Id != stall.Id && !s.IsDeleted &&
                s.SlotNumber.ToLower() == nombreNuevo.ToLower(), ct);

        if (duplicate)
            return Result<YardPatioStallLegacyDto>.Failure("Ya existe un Cajón con ese nombre, favor de elegir uno único");

        stall.SlotNumber = nombreNuevo;
        stall.UpdatedAtUtc = DateTime.UtcNow;
        stall.UpdatedBy = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();

        await _dbContext.SaveChangesAsync(ct);
        return Result<YardPatioStallLegacyDto>.Success(new YardPatioStallLegacyDto(
            stall.Id,
            stall.ZoneBlockId,
            block.BlockNumber,
            stall.RowNumber,
            stall.SlotIndexNumber,
            stall.SlotNumber,
            stall.CurrentVehicleVin));
    }
}
