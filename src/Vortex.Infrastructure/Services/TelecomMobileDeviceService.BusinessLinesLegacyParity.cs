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
    public async Task<Result<IReadOnlyList<BusinessLineOwnerLegacyOptionDto>>> GetBusinessLineOwnersLegacyAsync(
        int companyId,
        CancellationToken cancellationToken = default)
    {
        if (companyId <= 0)
            return Result<IReadOnlyList<BusinessLineOwnerLegacyOptionDto>>.Failure("Empresa requerida.");

        var owners = await _context.CorporateShareholders
            .AsNoTracking()
            .Where(s => s.CompanyId == companyId && !s.IsDeleted && s.Status == "ACTIVO")
            .OrderBy(s => s.FullName)
            .Select(s => new BusinessLineOwnerLegacyOptionDto(s.Id, s.FullName, s.Rfc))
            .ToListAsync(cancellationToken);

        return Result<IReadOnlyList<BusinessLineOwnerLegacyOptionDto>>.Success(owners);
    }

    public async Task<Result<IReadOnlyList<BusinessLineLegacyDto>>> ListBusinessLinesLegacyAsync(
        int companyId,
        CancellationToken cancellationToken = default)
    {
        if (companyId <= 0)
            return Result<IReadOnlyList<BusinessLineLegacyDto>>.Failure("Empresa requerida.");

        var lines = await _context.TelecomBusinessLines
            .AsNoTracking()
            .Where(b => b.CompanyId == companyId && !b.IsDeleted)
            .OrderBy(b => b.LineName)
            .ThenBy(b => b.Id)
            .ToListAsync(cancellationToken);

        var lineIds = lines.Select(l => l.Id).ToList();
        var extMap = await _context.BusinessLineLegacyExtensions
            .AsNoTracking()
            .Where(x => x.CompanyId == companyId && !x.IsDeleted && lineIds.Contains(x.TelecomBusinessLineId))
            .ToDictionaryAsync(x => x.TelecomBusinessLineId, cancellationToken);

        var dtos = lines.Select(l =>
        {
            extMap.TryGetValue(l.Id, out var ext);
            return MapBusinessLineDto(l, ext);
        }).ToList();

        return Result<IReadOnlyList<BusinessLineLegacyDto>>.Success(dtos);
    }

    public async Task<Result<BusinessLineLegacyDto>> GetBusinessLineByIdLegacyAsync(
        int companyId,
        int id,
        CancellationToken cancellationToken = default)
    {
        if (companyId <= 0)
            return Result<BusinessLineLegacyDto>.Failure("Empresa requerida.");
        if (id <= 0)
            return Result<BusinessLineLegacyDto>.Failure("Identificador de línea inválido.");

        var line = await _context.TelecomBusinessLines
            .AsNoTracking()
            .FirstOrDefaultAsync(b => b.CompanyId == companyId && b.Id == id && !b.IsDeleted, cancellationToken);

        if (line is null)
            return Result<BusinessLineLegacyDto>.Failure("Línea de negocio no encontrada.");

        var ext = await _context.BusinessLineLegacyExtensions
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.CompanyId == companyId && x.TelecomBusinessLineId == line.Id && !x.IsDeleted, cancellationToken);

        return Result<BusinessLineLegacyDto>.Success(MapBusinessLineDto(line, ext));
    }

    public async Task<Result<BusinessLineLegacyDto>> SaveBusinessLineLegacyAsync(
        int companyId,
        SaveBusinessLineLegacyRequest request,
        string user,
        CancellationToken cancellationToken = default)
    {
        if (companyId <= 0)
            return Result<BusinessLineLegacyDto>.Failure("Empresa requerida.");

        if (request.OwnerId <= 0 || string.IsNullOrWhiteSpace(request.LineName))
            return Result<BusinessLineLegacyDto>.Failure("Selecciona un Propietario y coloca el nombre de la línea!");

        var lineName = request.LineName.Trim();
        if (lineName.Length > 150)
            return Result<BusinessLineLegacyDto>.Failure("El nombre de la línea no puede exceder 150 caracteres.");

        var owner = await _context.CorporateShareholders
            .AsNoTracking()
            .FirstOrDefaultAsync(s => s.CompanyId == companyId && s.Id == request.OwnerId && !s.IsDeleted, cancellationToken);

        if (owner is null)
            return Result<BusinessLineLegacyDto>.Failure("No se pudo guardar el registro, propietario no encontrado para la empresa.");

        var actor = !string.IsNullOrWhiteSpace(request.User) ? request.User.Trim()
            : !string.IsNullOrWhiteSpace(user) ? user.Trim() : "SYSTEM";
        var costCenter = (request.CostCenterCode ?? string.Empty).Trim();

        TelecomBusinessLine line;
        BusinessLineLegacyExtension? ext;
        string successMsg;

        if (request.Id is > 0)
        {
            var existing = await _context.TelecomBusinessLines
                .FirstOrDefaultAsync(b => b.CompanyId == companyId && b.Id == request.Id.Value && !b.IsDeleted, cancellationToken);

            if (existing is null)
                return Result<BusinessLineLegacyDto>.Failure("No se pudo guardar el registro, por favor contacte a soporte.");

            existing.LineName = lineName;
            if (!string.IsNullOrWhiteSpace(request.LineCode))
            {
                var requestedCode = request.LineCode.Trim().ToUpperInvariant();
                if (requestedCode.Length > 50)
                    return Result<BusinessLineLegacyDto>.Failure("La clave de línea no puede exceder 50 caracteres.");
                existing.LineCode = requestedCode;
            }
            if (request.CostCenterCode is not null)
                existing.CostCenterCode = costCenter;
            existing.UpdatedAtUtc = DateTime.UtcNow;
            existing.UpdatedBy = actor;
            line = existing;

            ext = await _context.BusinessLineLegacyExtensions
                .FirstOrDefaultAsync(x => x.CompanyId == companyId && x.TelecomBusinessLineId == existing.Id && !x.IsDeleted, cancellationToken);

            if (ext is null)
            {
                ext = new BusinessLineLegacyExtension
                {
                    CompanyId = companyId,
                    TelecomBusinessLineId = existing.Id,
                    OwnerId = owner.Id,
                    OwnerName = owner.FullName,
                    Status = "ACTIVO",
                    CreatedAtUtc = DateTime.UtcNow,
                    CreatedBy = actor
                };
                _context.BusinessLineLegacyExtensions.Add(ext);
            }
            else
            {
                ext.OwnerId = owner.Id;
                ext.OwnerName = owner.FullName;
                ext.UpdatedAtUtc = DateTime.UtcNow;
                ext.UpdatedBy = actor;
            }

            successMsg = "Linea Actualizada exitosamente!";
        }
        else
        {
            var code = !string.IsNullOrWhiteSpace(request.LineCode)
                ? request.LineCode.Trim().ToUpperInvariant()
                : await GenerateUniqueBusinessLineCodeAsync(companyId, cancellationToken);

            if (code.Length > 50)
                return Result<BusinessLineLegacyDto>.Failure("La clave de línea no puede exceder 50 caracteres.");

            line = new TelecomBusinessLine
            {
                CompanyId = companyId,
                LineCode = code,
                LineName = lineName,
                SubLineCode = string.Empty,
                SubLineName = string.Empty,
                CostCenterCode = costCenter,
                SystemComments = $"Propietario: {owner.FullName}",
                IsActive = true,
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = actor
            };
            _context.TelecomBusinessLines.Add(line);

            ext = new BusinessLineLegacyExtension
            {
                CompanyId = companyId,
                TelecomBusinessLine = line,
                OwnerId = owner.Id,
                OwnerName = owner.FullName,
                Status = "ACTIVO",
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = actor
            };
            _context.BusinessLineLegacyExtensions.Add(ext);
            successMsg = "Linea Guardada exitosamente!";
        }

        await _context.SaveChangesAsync(cancellationToken);
        return Result<BusinessLineLegacyDto>.Success(MapBusinessLineDto(line, ext, successMsg));
    }

    public async Task<Result<string>> DeleteBusinessLineLegacyAsync(
        int companyId,
        int id,
        string user,
        CancellationToken cancellationToken = default)
    {
        if (companyId <= 0)
            return Result<string>.Failure("Empresa requerida.");
        if (id <= 0)
            return Result<string>.Failure("No se pudo eliminar el registro, por favor contacte a soporte.");

        var line = await _context.TelecomBusinessLines
            .FirstOrDefaultAsync(b => b.CompanyId == companyId && b.Id == id && !b.IsDeleted, cancellationToken);

        if (line is null)
            return Result<string>.Failure("No se pudo eliminar el registro, por favor contacte a soporte.");

        var actor = !string.IsNullOrWhiteSpace(user) ? user.Trim() : "SYSTEM";
        line.IsDeleted = true;
        line.IsActive = false;
        line.DeletedAtUtc = DateTime.UtcNow;
        line.DeletedBy = actor;
        line.UpdatedAtUtc = DateTime.UtcNow;
        line.UpdatedBy = actor;

        var ext = await _context.BusinessLineLegacyExtensions
            .FirstOrDefaultAsync(x => x.CompanyId == companyId && x.TelecomBusinessLineId == line.Id && !x.IsDeleted, cancellationToken);

        if (ext is not null)
        {
            ext.IsDeleted = true;
            ext.Status = "CANCELADO";
            ext.DeletedAtUtc = DateTime.UtcNow;
            ext.DeletedBy = actor;
            ext.UpdatedAtUtc = DateTime.UtcNow;
            ext.UpdatedBy = actor;
        }

        await _context.SaveChangesAsync(cancellationToken);
        return Result<string>.Success("Se eliminó el registro.");
    }

    private async Task<string> GenerateUniqueBusinessLineCodeAsync(int companyId, CancellationToken cancellationToken)
    {
        var codes = await _context.TelecomBusinessLines
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(b => b.CompanyId == companyId)
            .Select(b => b.LineCode)
            .ToListAsync(cancellationToken);

        var set = new HashSet<string>(codes, StringComparer.OrdinalIgnoreCase);
        var seq = set.Count + 1;
        while (set.Contains($"LN-{seq:D4}"))
        {
            seq++;
        }

        return $"LN-{seq:D4}";
    }

    private static BusinessLineLegacyDto MapBusinessLineDto(
        TelecomBusinessLine line,
        BusinessLineLegacyExtension? ext,
        string? message = null) =>
        new(
            line.Id,
            line.CompanyId,
            ext?.OwnerId ?? 0,
            ext?.OwnerName ?? string.Empty,
            line.LineCode,
            line.LineName,
            line.SubLineCode,
            line.SubLineName,
            line.CostCenterCode,
            line.IsActive,
            message);
}
