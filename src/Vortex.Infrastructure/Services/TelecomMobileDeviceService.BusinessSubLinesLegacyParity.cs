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

public partial class TelecomMobileDeviceService
{
    public async Task<Result<BusinessSubLinesCatalogLegacyDto>> ListBusinessSubLinesLegacyAsync(
        int companyId,
        CancellationToken cancellationToken = default)
    {
        if (companyId <= 0)
            return Result<BusinessSubLinesCatalogLegacyDto>.Failure("Empresa requerida.");

        var owners = await _context.CorporateShareholders
            .AsNoTracking()
            .Where(s => s.CompanyId == companyId && !s.IsDeleted && s.Status == "ACTIVO")
            .OrderBy(s => s.FullName)
            .Select(s => new BusinessLineOwnerLegacyOptionDto(s.Id, s.FullName, s.Rfc))
            .ToListAsync(cancellationToken);

        var lines = await _context.TelecomBusinessLines
            .AsNoTracking()
            .Where(b => b.CompanyId == companyId && !b.IsDeleted)
            .OrderBy(b => b.LineName)
            .ThenBy(b => b.Id)
            .ToListAsync(cancellationToken);

        var lineIds = lines.Select(l => l.Id).ToList();
        var lineExtMap = await _context.BusinessLineLegacyExtensions
            .AsNoTracking()
            .Where(x => x.CompanyId == companyId && !x.IsDeleted && lineIds.Contains(x.TelecomBusinessLineId))
            .ToDictionaryAsync(x => x.TelecomBusinessLineId, cancellationToken);

        var lineDtos = lines.Select(l =>
        {
            lineExtMap.TryGetValue(l.Id, out var ext);
            return MapBusinessLineDto(l, ext);
        }).ToList();

        var subLines = await _context.BusinessSubLineLegacyRecords
            .AsNoTracking()
            .Where(s => s.CompanyId == companyId && !s.IsDeleted)
            .OrderBy(s => s.BusinessLineName)
            .ThenBy(s => s.SubLineName)
            .Select(s => MapSubLineDto(s))
            .ToListAsync(cancellationToken);

        return Result<BusinessSubLinesCatalogLegacyDto>.Success(
            new BusinessSubLinesCatalogLegacyDto(owners, lineDtos, subLines));
    }

    public async Task<Result<BusinessSubLineLegacyDto>> GetBusinessSubLineByIdLegacyAsync(
        int companyId,
        int id,
        CancellationToken cancellationToken = default)
    {
        if (companyId <= 0)
            return Result<BusinessSubLineLegacyDto>.Failure("Empresa requerida.");
        if (id <= 0)
            return Result<BusinessSubLineLegacyDto>.Failure("Identificador de sub-línea inválido.");

        var subLine = await _context.BusinessSubLineLegacyRecords
            .AsNoTracking()
            .FirstOrDefaultAsync(s => s.CompanyId == companyId && s.Id == id && !s.IsDeleted, cancellationToken);

        return subLine is null
            ? Result<BusinessSubLineLegacyDto>.Failure("Sub-línea de negocio no encontrada.")
            : Result<BusinessSubLineLegacyDto>.Success(MapSubLineDto(subLine));
    }

    public async Task<Result<SaveBusinessSubLineLegacyResultDto>> SaveBusinessSubLineLegacyAsync(
        int companyId,
        SaveBusinessSubLineLegacyRequest request,
        string user,
        CancellationToken cancellationToken = default)
    {
        if (companyId <= 0)
            return Result<SaveBusinessSubLineLegacyResultDto>.Failure("Empresa requerida.");

        if (request.OwnerId <= 0 || request.TelecomBusinessLineId <= 0 || string.IsNullOrWhiteSpace(request.SubLineName))
            return Result<SaveBusinessSubLineLegacyResultDto>.Failure("Llena el formulario completo!");

        var subLineName = request.SubLineName.Trim();
        if (subLineName.Length > 50)
            return Result<SaveBusinessSubLineLegacyResultDto>.Failure("El nombre de la sub-línea no puede exceder 50 caracteres.");

        var owner = await _context.CorporateShareholders
            .AsNoTracking()
            .FirstOrDefaultAsync(s => s.CompanyId == companyId && s.Id == request.OwnerId && !s.IsDeleted, cancellationToken);
        if (owner is null)
            return Result<SaveBusinessSubLineLegacyResultDto>.Failure("Llena el formulario completo!");

        var line = await _context.TelecomBusinessLines
            .AsNoTracking()
            .FirstOrDefaultAsync(l => l.CompanyId == companyId && l.Id == request.TelecomBusinessLineId && !l.IsDeleted, cancellationToken);
        if (line is null)
            return Result<SaveBusinessSubLineLegacyResultDto>.Failure("Llena el formulario completo!");

        var actor = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        var now = DateTime.UtcNow;

        BusinessSubLineLegacyRecord? entity;
        int actionResult;
        string message;

        if (request.Id.HasValue && request.Id.Value > 0)
        {
            entity = await _context.BusinessSubLineLegacyRecords
                .FirstOrDefaultAsync(s => s.CompanyId == companyId && s.Id == request.Id.Value && !s.IsDeleted, cancellationToken);
            if (entity is null)
                return Result<SaveBusinessSubLineLegacyResultDto>.Failure("Sub-línea de negocio no encontrada.");

            entity.OwnerId = owner.Id;
            entity.OwnerName = owner.FullName;
            entity.TelecomBusinessLineId = line.Id;
            entity.BusinessLineName = line.LineName;
            entity.SubLineName = subLineName;
            entity.SystemComments = $"Propietario: {owner.FullName} | Línea: {line.LineName}";
            entity.UpdatedAtUtc = now;
            entity.UpdatedBy = actor;
            actionResult = 0;
            message = "Sublinea Actualizada exitosamente!";
        }
        else
        {
            entity = new BusinessSubLineLegacyRecord
            {
                CompanyId = companyId,
                TelecomBusinessLineId = line.Id,
                OwnerId = owner.Id,
                OwnerName = owner.FullName,
                BusinessLineName = line.LineName,
                SubLineName = subLineName,
                Status = "ACTIVO",
                SystemComments = $"Propietario: {owner.FullName} | Línea: {line.LineName}",
                CreatedAtUtc = now,
                CreatedBy = actor
            };
            _context.BusinessSubLineLegacyRecords.Add(entity);
            actionResult = 1;
            message = "Sublinea Guardada exitosamente!";
        }

        await _context.SaveChangesAsync(cancellationToken);

        return Result<SaveBusinessSubLineLegacyResultDto>.Success(
            new SaveBusinessSubLineLegacyResultDto(actionResult, message, MapSubLineDto(entity)));
    }

    public async Task<Result<string>> DeleteBusinessSubLineLegacyAsync(
        int companyId,
        int id,
        string user,
        CancellationToken cancellationToken = default)
    {
        if (companyId <= 0)
            return Result<string>.Failure("Empresa requerida.");
        if (id <= 0)
            return Result<string>.Failure("No se pudo eliminar el registro, por favor contacte a soporte.");

        var entity = await _context.BusinessSubLineLegacyRecords
            .FirstOrDefaultAsync(s => s.CompanyId == companyId && s.Id == id && !s.IsDeleted, cancellationToken);

        if (entity is null)
            return Result<string>.Failure("No se pudo eliminar el registro, por favor contacte a soporte.");

        var actor = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        var now = DateTime.UtcNow;
        entity.IsDeleted = true;
        entity.Status = "CANCELADO";
        entity.DeletedAtUtc = now;
        entity.DeletedBy = actor;
        entity.UpdatedAtUtc = now;
        entity.UpdatedBy = actor;

        await _context.SaveChangesAsync(cancellationToken);
        return Result<string>.Success("Se eliminó el registro.");
    }

    private static BusinessSubLineLegacyDto MapSubLineDto(BusinessSubLineLegacyRecord s) => new(
        s.Id,
        s.CompanyId,
        s.TelecomBusinessLineId,
        s.BusinessLineName,
        s.OwnerId,
        s.OwnerName,
        s.SubLineName,
        s.Status,
        s.SystemComments,
        s.CreatedAtUtc);
}
