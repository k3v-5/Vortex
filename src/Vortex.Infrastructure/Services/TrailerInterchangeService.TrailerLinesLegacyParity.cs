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
    public async Task<Result<IReadOnlyList<TrailerLineLegacyDto>>> ListTrailerLinesLegacyAsync(
        int companyId,
        string? filter = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<IReadOnlyList<TrailerLineLegacyDto>>.Failure("Empresa requerida.");

        var query = _context.TrailerLineOwners
            .AsNoTracking()
            .Where(l => l.CompanyId == companyId && !l.IsDeleted);

        if (!string.IsNullOrWhiteSpace(filter))
        {
            var term = filter.Trim().ToUpperInvariant();
            query = query.Where(l =>
                l.LineCode.ToUpper().Contains(term) ||
                l.LineName.ToUpper().Contains(term) ||
                l.ScacCode.ToUpper().Contains(term));
        }

        var items = await query
            .OrderBy(l => l.LineName)
            .ThenBy(l => l.Id)
            .Select(l => new TrailerLineLegacyDto(
                l.Id,
                l.CompanyId,
                l.LineCode,
                l.LineName,
                l.ScacCode,
                l.Country,
                l.IsActive,
                null))
            .ToListAsync(ct);

        return Result<IReadOnlyList<TrailerLineLegacyDto>>.Success(items);
    }

    public async Task<Result<TrailerLineLegacyDto>> GetTrailerLineByIdLegacyAsync(
        int companyId,
        int id,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<TrailerLineLegacyDto>.Failure("Empresa requerida.");
        if (id <= 0)
            return Result<TrailerLineLegacyDto>.Failure("Identificador de línea inválido.");

        var line = await _context.TrailerLineOwners
            .AsNoTracking()
            .FirstOrDefaultAsync(l => l.CompanyId == companyId && l.Id == id && !l.IsDeleted, ct);

        if (line is null)
            return Result<TrailerLineLegacyDto>.Failure("Línea de caja no encontrada.");

        return Result<TrailerLineLegacyDto>.Success(MapTrailerLineDto(line));
    }

    public async Task<Result<TrailerLineLegacyDto>> SaveTrailerLineLegacyAsync(
        int companyId,
        SaveTrailerLineLegacyRequest request,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<TrailerLineLegacyDto>.Failure("Empresa requerida.");

        if (string.IsNullOrWhiteSpace(request.LineCode) || string.IsNullOrWhiteSpace(request.LineName))
            return Result<TrailerLineLegacyDto>.Failure("Favor de llenar todos los campos requeridos");

        var code = request.LineCode.Trim().ToUpperInvariant();
        var name = request.LineName.Trim();
        if (code.Length > 50)
            return Result<TrailerLineLegacyDto>.Failure("La clave de línea no puede exceder 50 caracteres.");
        if (name.Length > 200)
            return Result<TrailerLineLegacyDto>.Failure("El nombre de línea no puede exceder 200 caracteres.");

        var actor = !string.IsNullOrWhiteSpace(request.User) ? request.User.Trim()
            : !string.IsNullOrWhiteSpace(user) ? user.Trim() : "SYSTEM";
        var scac = ResolveScacCode(code, request.ScacCode);
        var country = string.IsNullOrWhiteSpace(request.Country)
            ? "US"
            : request.Country.Trim().ToUpperInvariant();
        if (country.Length > 10) country = country[..10];

        TrailerLineOwner entity;
        if (request.Id is > 0)
        {
            var existing = await _context.TrailerLineOwners
                .FirstOrDefaultAsync(l => l.CompanyId == companyId && l.Id == request.Id.Value && !l.IsDeleted, ct);

            if (existing is null)
                return Result<TrailerLineLegacyDto>.Failure("Error al guardar el registro");

            var conflict = await _context.TrailerLineOwners
                .IgnoreQueryFilters()
                .FirstOrDefaultAsync(l => l.CompanyId == companyId && l.LineCode == code && l.Id != existing.Id, ct);

            if (conflict is not null)
            {
                if (!conflict.IsDeleted)
                    return Result<TrailerLineLegacyDto>.Failure($"Ya existe una línea con el código {code}.");

                var disambiguated = $"DEL{conflict.Id}_{conflict.LineCode}";
                conflict.LineCode = disambiguated.Length <= 50 ? disambiguated : disambiguated[..50];
            }

            existing.LineCode = code;
            existing.LineName = name;
            existing.ScacCode = scac;
            existing.Country = country;
            existing.UpdatedAtUtc = DateTime.UtcNow;
            existing.UpdatedBy = actor;
            entity = existing;
        }
        else
        {
            var existingByCode = await _context.TrailerLineOwners
                .IgnoreQueryFilters()
                .FirstOrDefaultAsync(l => l.CompanyId == companyId && l.LineCode == code, ct);

            if (existingByCode is not null)
            {
                if (!existingByCode.IsDeleted)
                    return Result<TrailerLineLegacyDto>.Failure($"Ya existe una línea con el código {code}.");

                existingByCode.IsDeleted = false;
                existingByCode.DeletedAtUtc = null;
                existingByCode.DeletedBy = null;
                existingByCode.IsActive = true;
                existingByCode.LineName = name;
                existingByCode.ScacCode = scac;
                existingByCode.Country = country;
                existingByCode.UpdatedAtUtc = DateTime.UtcNow;
                existingByCode.UpdatedBy = actor;
                entity = existingByCode;
            }
            else
            {
                entity = new TrailerLineOwner
                {
                    CompanyId = companyId,
                    LineCode = code,
                    LineName = name,
                    ScacCode = scac,
                    Country = country,
                    IsActive = true,
                    CreatedAtUtc = DateTime.UtcNow,
                    CreatedBy = actor
                };
                _context.TrailerLineOwners.Add(entity);
            }
        }

        await _context.SaveChangesAsync(ct);

        return Result<TrailerLineLegacyDto>.Success(MapTrailerLineDto(entity, "Registro guardado con exito"));
    }

    public async Task<Result<string>> DeleteTrailerLineLegacyAsync(
        int companyId,
        int id,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<string>.Failure("Empresa requerida.");
        if (id <= 0)
            return Result<string>.Failure("No a seleccionado un registro para eliminar");

        var entity = await _context.TrailerLineOwners
            .FirstOrDefaultAsync(l => l.CompanyId == companyId && l.Id == id && !l.IsDeleted, ct);

        if (entity is null)
            return Result<string>.Failure("El registro no se pudo eliminar");

        var actor = !string.IsNullOrWhiteSpace(user) ? user.Trim() : "SYSTEM";
        entity.IsDeleted = true;
        entity.IsActive = false;
        entity.DeletedAtUtc = DateTime.UtcNow;
        entity.DeletedBy = actor;
        entity.UpdatedAtUtc = DateTime.UtcNow;
        entity.UpdatedBy = actor;

        await _context.SaveChangesAsync(ct);
        return Result<string>.Success($"El registro <b>{id}</b> fue Cancelado!.");
    }

    private static string ResolveScacCode(string code, string? explicitScac)
    {
        var raw = !string.IsNullOrWhiteSpace(explicitScac)
            ? explicitScac.Trim().ToUpperInvariant()
            : (code.Length <= 4 ? code : code[..4]);
        return raw.Length <= 10 ? raw : raw[..10];
    }

    private static TrailerLineLegacyDto MapTrailerLineDto(TrailerLineOwner entity, string? message = null) =>
        new(
            entity.Id,
            entity.CompanyId,
            entity.LineCode,
            entity.LineName,
            entity.ScacCode,
            entity.Country,
            entity.IsActive,
            message);
}
