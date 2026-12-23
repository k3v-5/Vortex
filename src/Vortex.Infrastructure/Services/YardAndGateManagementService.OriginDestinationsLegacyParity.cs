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

public partial class YardAndGateManagementService
{
    public async Task<Result<IReadOnlyList<YardOriginDestinationLegacyDto>>> GetYardOriginDestinationsLegacyAsync(
        int companyId,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<IReadOnlyList<YardOriginDestinationLegacyDto>>.Failure("Empresa requerida.");

        var items = await _context.YardOriginDestinationLegacyRecords
            .AsNoTracking()
            .Where(x => x.CompanyId == companyId && !x.IsDeleted)
            .OrderBy(x => x.Name)
            .Select(x => MapOriginDestinationDto(x, string.Empty))
            .ToListAsync(ct);

        return Result<IReadOnlyList<YardOriginDestinationLegacyDto>>.Success(items);
    }

    public async Task<Result<YardOriginDestinationLegacyDto>> GetYardOriginDestinationByIdLegacyAsync(
        int companyId,
        int id,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<YardOriginDestinationLegacyDto>.Failure("Empresa requerida.");

        var entity = await _context.YardOriginDestinationLegacyRecords
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id && x.CompanyId == companyId && !x.IsDeleted, ct);

        if (entity == null)
            return Result<YardOriginDestinationLegacyDto>.Failure("Origen/destino de patio no encontrado.");

        return Result<YardOriginDestinationLegacyDto>.Success(MapOriginDestinationDto(entity, string.Empty));
    }

    public async Task<Result<YardOriginDestinationLegacyDto>> SaveYardOriginDestinationLegacyAsync(
        SaveYardOriginDestinationLegacyRequest request,
        CancellationToken ct = default)
    {
        if (request.CompanyId <= 0)
            return Result<YardOriginDestinationLegacyDto>.Failure("Empresa requerida.");

        if (string.IsNullOrWhiteSpace(request.Name))
            return Result<YardOriginDestinationLegacyDto>.Failure("El nombre de origen/destino es requerido.");

        var postalCode = request.PostalCode?.Trim() ?? string.Empty;
        if (string.IsNullOrWhiteSpace(postalCode))
            return Result<YardOriginDestinationLegacyDto>.Failure("Capture un codigo postal válido para el catálogo del SAT.", "-1");

        if (request.CountryId == 1 && request.ValidateSatPostalCode)
        {
            var existsInSat = await _context.PostalCodeSettlements
                .AsNoTracking()
                .AnyAsync(p => (p.CompanyId == request.CompanyId || p.CompanyId == 0)
                    && p.PostalCode == postalCode
                    && !p.IsDeleted, ct);

            if (!existsInSat)
                return Result<YardOriginDestinationLegacyDto>.Failure("El codigo postal no se encuentra en el catálogo del SAT.", "-3");
        }

        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        YardOriginDestinationLegacyRecord? entity;

        if (request.Id > 0)
        {
            entity = await _context.YardOriginDestinationLegacyRecords
                .FirstOrDefaultAsync(x => x.Id == request.Id && x.CompanyId == request.CompanyId && !x.IsDeleted, ct);

            if (entity == null)
                return Result<YardOriginDestinationLegacyDto>.Failure("Origen/destino de patio no encontrado.");

            entity.Name = request.Name.Trim();
            entity.IsOrigin = request.IsOrigin;
            entity.IsDestination = request.IsDestination;
            entity.PostalCode = postalCode;
            entity.CountryId = request.CountryId;
            entity.CountryName = request.CountryName?.Trim() ?? string.Empty;
            entity.StateId = request.StateId;
            entity.StateName = request.StateName?.Trim() ?? string.Empty;
            entity.MunicipalityId = request.MunicipalityId;
            entity.MunicipalityName = request.MunicipalityName?.Trim() ?? string.Empty;
            entity.Latitude = request.Latitude;
            entity.Longitude = request.Longitude;
            entity.Comments = request.Comments?.Trim() ?? string.Empty;
            entity.UpdatedAtUtc = DateTime.UtcNow;
            entity.UpdatedBy = actor;
        }
        else
        {
            entity = new YardOriginDestinationLegacyRecord
            {
                CompanyId = request.CompanyId,
                Name = request.Name.Trim(),
                IsOrigin = request.IsOrigin,
                IsDestination = request.IsDestination,
                PostalCode = postalCode,
                CountryId = request.CountryId,
                CountryName = request.CountryName?.Trim() ?? string.Empty,
                StateId = request.StateId,
                StateName = request.StateName?.Trim() ?? string.Empty,
                MunicipalityId = request.MunicipalityId,
                MunicipalityName = request.MunicipalityName?.Trim() ?? string.Empty,
                Latitude = request.Latitude,
                Longitude = request.Longitude,
                Comments = request.Comments?.Trim() ?? string.Empty,
                Status = "ACTIVO",
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = actor
            };
            _context.YardOriginDestinationLegacyRecords.Add(entity);
        }

        await _context.SaveChangesAsync(ct);

        return Result<YardOriginDestinationLegacyDto>.Success(
            MapOriginDestinationDto(entity, $"El registro <b>{entity.Id}</b> fue Actualizado!."));
    }

    public async Task<Result<string>> DeleteYardOriginDestinationLegacyAsync(
        int companyId,
        int id,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<string>.Failure("Empresa requerida.");

        var entity = await _context.YardOriginDestinationLegacyRecords
            .FirstOrDefaultAsync(x => x.Id == id && x.CompanyId == companyId && !x.IsDeleted, ct);

        if (entity == null)
            return Result<string>.Failure("El registro no fue Eliminado! intente mas tarde o llame a soporte por favor.");

        entity.IsDeleted = true;
        entity.Status = "ELIMINADO";
        entity.DeletedAtUtc = DateTime.UtcNow;
        entity.DeletedBy = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        await _context.SaveChangesAsync(ct);

        return Result<string>.Success($"El registro <b>{id}</b> fue Eliminado!.");
    }

    private static YardOriginDestinationLegacyDto MapOriginDestinationDto(YardOriginDestinationLegacyRecord x, string message) =>
        new(
            x.Id,
            x.CompanyId,
            x.Name,
            x.IsOrigin,
            x.IsDestination,
            x.PostalCode,
            x.CountryId,
            x.CountryName,
            x.StateId,
            x.StateName,
            x.MunicipalityId,
            x.MunicipalityName,
            x.Latitude,
            x.Longitude,
            x.Comments,
            x.Status,
            message);
}
