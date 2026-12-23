using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class TrailerInterchangeService
{
    private static readonly string[] ValidInterchangePriorities = ["ALTA", "MEDIA", "BAJA"];
    private static readonly string[] ValidInterchangeSections = ["CAJA", "TRACTO", "LLANTA", "RIN"];
    private const string LegacyInterchangeError = "Ocurrio un Error. Favor de contactar Soporte.";

    public Result<TrailerInterchangeDamageCatalogOptionsDto> GetInterchangeDamageCatalogOptionsLegacy() =>
        Result<TrailerInterchangeDamageCatalogOptionsDto>.Success(
            new TrailerInterchangeDamageCatalogOptionsDto(ValidInterchangePriorities, ValidInterchangeSections));

    public async Task<Result<IReadOnlyList<TrailerInterchangeDamageCatalogItemDto>>> ListInterchangeDamageCatalogLegacyAsync(
        int companyId,
        string? search = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<IReadOnlyList<TrailerInterchangeDamageCatalogItemDto>>.Failure("Empresa requerida.");

        var query = _context.TrailerInterchangeDamageCatalogItems
            .AsNoTracking()
            .Where(d => d.CompanyId == companyId && !d.IsDeleted);

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim().ToUpperInvariant();
            query = query.Where(d =>
                d.DamageName.ToUpper().Contains(term) ||
                d.Priority.ToUpper().Contains(term) ||
                d.Section.ToUpper().Contains(term));
        }

        var list = await query
            .OrderBy(d => d.Section)
            .ThenBy(d => d.DamageName)
            .Select(d => new TrailerInterchangeDamageCatalogItemDto(
                d.Id, d.CompanyId, d.DamageName, d.Priority, d.Section, d.Observations, d.Status, string.Empty))
            .ToListAsync(ct);

        return Result<IReadOnlyList<TrailerInterchangeDamageCatalogItemDto>>.Success(list);
    }

    public async Task<Result<TrailerInterchangeDamageCatalogItemDto>> GetInterchangeDamageCatalogLegacyByIdAsync(
        int companyId,
        int id,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<TrailerInterchangeDamageCatalogItemDto>.Failure("Empresa requerida.");

        var item = await _context.TrailerInterchangeDamageCatalogItems
            .AsNoTracking()
            .FirstOrDefaultAsync(d => d.Id == id && d.CompanyId == companyId && !d.IsDeleted, ct);

        if (item == null)
            return Result<TrailerInterchangeDamageCatalogItemDto>.Failure(LegacyInterchangeError);

        return Result<TrailerInterchangeDamageCatalogItemDto>.Success(new TrailerInterchangeDamageCatalogItemDto(
            item.Id, item.CompanyId, item.DamageName, item.Priority, item.Section, item.Observations, item.Status, string.Empty));
    }

    public async Task<Result<TrailerInterchangeDamageCatalogItemDto>> SaveInterchangeDamageCatalogLegacyAsync(
        int companyId,
        SaveTrailerInterchangeDamageCatalogRequest request,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<TrailerInterchangeDamageCatalogItemDto>.Failure("Empresa requerida.");
        if (string.IsNullOrWhiteSpace(request.DamageName))
            return Result<TrailerInterchangeDamageCatalogItemDto>.Failure("Daño Requerido.");

        var priority = (request.Priority ?? string.Empty).Trim().ToUpperInvariant();
        if (string.IsNullOrEmpty(priority) || priority == "-1" || !ValidInterchangePriorities.Contains(priority))
            return Result<TrailerInterchangeDamageCatalogItemDto>.Failure("Prioridad Requerido.");

        var section = (request.Section ?? string.Empty).Trim().ToUpperInvariant();
        if (string.IsNullOrEmpty(section) || section == "-1" || !ValidInterchangeSections.Contains(section))
            return Result<TrailerInterchangeDamageCatalogItemDto>.Failure("Sección del daño Requerido.");

        var damageName = request.DamageName.Trim().ToUpperInvariant();
        var observations = request.Observations?.Trim() ?? string.Empty;
        var performer = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();

        TrailerInterchangeDamageCatalogItem? entity;
        if (request.Id > 0)
        {
            entity = await _context.TrailerInterchangeDamageCatalogItems
                .FirstOrDefaultAsync(d => d.Id == request.Id && d.CompanyId == companyId && !d.IsDeleted, ct);
            if (entity == null)
                return Result<TrailerInterchangeDamageCatalogItemDto>.Failure(LegacyInterchangeError);

            entity.DamageName = damageName;
            entity.Priority = priority;
            entity.Section = section;
            entity.Observations = observations;
            entity.Status = "ACTIVO";
            entity.UpdatedAtUtc = DateTime.UtcNow;
            entity.UpdatedBy = performer;
        }
        else
        {
            entity = new TrailerInterchangeDamageCatalogItem
            {
                CompanyId = companyId,
                DamageName = damageName,
                Priority = priority,
                Section = section,
                Observations = observations,
                Status = "ACTIVO",
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = performer
            };
            _context.TrailerInterchangeDamageCatalogItems.Add(entity);
        }

        await _context.SaveChangesAsync(ct);

        return Result<TrailerInterchangeDamageCatalogItemDto>.Success(new TrailerInterchangeDamageCatalogItemDto(
            entity.Id,
            entity.CompanyId,
            entity.DamageName,
            entity.Priority,
            entity.Section,
            entity.Observations,
            entity.Status,
            "Registro guardado."));
    }

    public async Task<Result<string>> DeleteInterchangeDamageCatalogLegacyAsync(
        int companyId,
        int id,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<string>.Failure("Empresa requerida.");

        var entity = await _context.TrailerInterchangeDamageCatalogItems
            .FirstOrDefaultAsync(d => d.Id == id && d.CompanyId == companyId && !d.IsDeleted, ct);

        if (entity == null)
            return Result<string>.Failure(LegacyInterchangeError);

        entity.IsDeleted = true;
        entity.Status = "ELIMINADO";
        entity.DeletedAtUtc = DateTime.UtcNow;
        entity.DeletedBy = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();

        await _context.SaveChangesAsync(ct);
        return Result<string>.Success("Registro eliminado.");
    }
}
