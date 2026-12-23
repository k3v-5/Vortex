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

public partial class TripOperationalIncidentService
{
    public async Task<Result<IReadOnlyList<TrafficIncidentTypeLegacyDto>>> ListTrafficIncidentTypesLegacyAsync(
        int companyId,
        string? search = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<IReadOnlyList<TrafficIncidentTypeLegacyDto>>.Failure("Empresa requerida.");

        var query = _dbContext.TripIncidentTypeCatalogs
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(t => !t.IsDeleted && t.CompanyId == companyId);

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim().ToLowerInvariant();
            query = query.Where(t =>
                t.TypeName.ToLower().Contains(term) ||
                t.Description.ToLower().Contains(term) ||
                t.TypeCode.ToLower().Contains(term));
        }

        var list = await query
            .OrderBy(t => t.TypeName)
            .Select(t => new TrafficIncidentTypeLegacyDto(
                t.Id,
                t.CompanyId,
                t.TypeCode,
                t.TypeName,
                t.Description,
                t.Category,
                t.DefaultSeverityLevel,
                string.Empty))
            .ToListAsync(ct);

        return Result<IReadOnlyList<TrafficIncidentTypeLegacyDto>>.Success(list);
    }

    public async Task<Result<TrafficIncidentTypeLegacyDto>> GetTrafficIncidentTypeByIdLegacyAsync(
        int companyId,
        int id,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<TrafficIncidentTypeLegacyDto>.Failure("Empresa requerida.");

        var entity = await _dbContext.TripIncidentTypeCatalogs
            .IgnoreQueryFilters()
            .AsNoTracking()
            .FirstOrDefaultAsync(t => !t.IsDeleted && t.CompanyId == companyId && t.Id == id, ct);

        if (entity is null)
            return Result<TrafficIncidentTypeLegacyDto>.Failure("Tipo de incidencia de tráfico no encontrado.", "NOT_FOUND");

        return Result<TrafficIncidentTypeLegacyDto>.Success(new TrafficIncidentTypeLegacyDto(
            entity.Id,
            entity.CompanyId,
            entity.TypeCode,
            entity.TypeName,
            entity.Description,
            entity.Category,
            entity.DefaultSeverityLevel,
            string.Empty));
    }

    public async Task<Result<TrafficIncidentTypeLegacyDto>> SaveTrafficIncidentTypeLegacyAsync(
        int companyId,
        SaveTrafficIncidentTypeLegacyRequest request,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<TrafficIncidentTypeLegacyDto>.Failure("Empresa requerida.");
        if (string.IsNullOrWhiteSpace(request.Nombre))
            return Result<TrafficIncidentTypeLegacyDto>.Failure("El nombre es obligatorio.");
        if (string.IsNullOrWhiteSpace(request.Descripcion))
            return Result<TrafficIncidentTypeLegacyDto>.Failure("Ingresar una Descripción.");

        var normalizedName = request.Nombre.Trim();
        var normalizedDesc = request.Descripcion.Trim();
        var editingId = request.Id ?? 0;

        var duplicateName = await _dbContext.TripIncidentTypeCatalogs
            .IgnoreQueryFilters()
            .AnyAsync(t => !t.IsDeleted && t.CompanyId == companyId && t.Id != editingId &&
                           t.TypeName.ToLower() == normalizedName.ToLower(), ct);

        if (duplicateName)
            return Result<TrafficIncidentTypeLegacyDto>.Failure(
                $"Ya existe un tipo de incidencia con el nombre '{normalizedName}'.", "CONFLICT");

        var actor = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        var now = DateTime.UtcNow;
        TripIncidentTypeCatalog entity;

        if (editingId > 0)
        {
            var found = await _dbContext.TripIncidentTypeCatalogs
                .IgnoreQueryFilters()
                .FirstOrDefaultAsync(t => !t.IsDeleted && t.CompanyId == companyId && t.Id == editingId, ct);

            if (found is null)
                return Result<TrafficIncidentTypeLegacyDto>.Failure("Tipo de incidencia de tráfico no encontrado.", "NOT_FOUND");

            entity = found;
            entity.TypeName = normalizedName;
            entity.Description = normalizedDesc;
            if (!string.IsNullOrWhiteSpace(request.TypeCode))
            {
                var explicitCode = NormalizeTrafficTypeCode(request.TypeCode);
                var dupCode = await _dbContext.TripIncidentTypeCatalogs
                    .IgnoreQueryFilters()
                    .AnyAsync(t => !t.IsDeleted && t.CompanyId == companyId && t.Id != editingId &&
                                   t.TypeCode == explicitCode, ct);
                if (dupCode)
                    return Result<TrafficIncidentTypeLegacyDto>.Failure(
                        $"Ya existe un tipo de incidencia con el código '{explicitCode}'.", "CONFLICT");
                entity.TypeCode = explicitCode;
            }
            if (!string.IsNullOrWhiteSpace(request.Category))
                entity.Category = request.Category.Trim().ToUpperInvariant();
            if (!string.IsNullOrWhiteSpace(request.DefaultSeverityLevel))
                entity.DefaultSeverityLevel = request.DefaultSeverityLevel.Trim().ToUpperInvariant();

            entity.UpdatedAtUtc = now;
            entity.UpdatedBy = actor;
        }
        else
        {
            var code = !string.IsNullOrWhiteSpace(request.TypeCode)
                ? NormalizeTrafficTypeCode(request.TypeCode)
                : await GenerateUniqueTrafficTypeCodeAsync(companyId, normalizedName, ct);

            var dupCode = await _dbContext.TripIncidentTypeCatalogs
                .IgnoreQueryFilters()
                .AnyAsync(t => !t.IsDeleted && t.CompanyId == companyId && t.TypeCode == code, ct);
            if (dupCode)
                return Result<TrafficIncidentTypeLegacyDto>.Failure(
                    $"Ya existe un tipo de incidencia con el código '{code}'.", "CONFLICT");

            entity = new TripIncidentTypeCatalog
            {
                CompanyId = companyId,
                TypeCode = code,
                TypeName = normalizedName,
                Description = normalizedDesc,
                Category = string.IsNullOrWhiteSpace(request.Category) ? "TRAFICO" : request.Category.Trim().ToUpperInvariant(),
                DefaultSeverityLevel = string.IsNullOrWhiteSpace(request.DefaultSeverityLevel) ? "MEDIA" : request.DefaultSeverityLevel.Trim().ToUpperInvariant(),
                CreatedAtUtc = now,
                CreatedBy = actor
            };
            await _dbContext.TripIncidentTypeCatalogs.AddAsync(entity, ct);
        }

        await _dbContext.SaveChangesAsync(ct);

        return Result<TrafficIncidentTypeLegacyDto>.Success(new TrafficIncidentTypeLegacyDto(
            entity.Id,
            entity.CompanyId,
            entity.TypeCode,
            entity.TypeName,
            entity.Description,
            entity.Category,
            entity.DefaultSeverityLevel,
            "El registro se guardo correctamente."));
    }

    public async Task<Result<string>> DeleteTrafficIncidentTypeLegacyAsync(
        int companyId,
        int id,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<string>.Failure("Empresa requerida.");
        if (id <= 0)
            return Result<string>.Failure("Debe Seleccionar un registro a eliminar.");

        var entity = await _dbContext.TripIncidentTypeCatalogs
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(t => !t.IsDeleted && t.CompanyId == companyId && t.Id == id, ct);

        if (entity is null)
            return Result<string>.Failure("Tipo de incidencia de tráfico no encontrado.", "NOT_FOUND");

        var linkedDirect = await _dbContext.TripOperationalIncidents
            .IgnoreQueryFilters()
            .AnyAsync(i => !i.IsDeleted && i.CompanyId == companyId && i.IncidentTypeId == id, ct);

        var linkedLegacy = await _dbContext.TripIncidentLegacyExtensions
            .IgnoreQueryFilters()
            .AnyAsync(e => !e.IsDeleted && e.CompanyId == companyId && e.TrafficIncidentTypeId == id, ct);

        if (linkedDirect || linkedLegacy)
            return Result<string>.Failure(
                "No se puede eliminar el registro ya que esta ligado a un reporte de incidencia", "CONFLICT");

        entity.IsDeleted = true;
        entity.DeletedAtUtc = DateTime.UtcNow;
        entity.DeletedBy = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        await _dbContext.SaveChangesAsync(ct);

        return Result<string>.Success("El Tipo de Incidencia se eliminó correctamente.");
    }

    private async Task<string> GenerateUniqueTrafficTypeCodeAsync(int companyId, string nombre, CancellationToken ct)
    {
        var baseCode = NormalizeTrafficTypeCode(nombre);
        var candidate = baseCode;
        var suffix = 1;

        while (await _dbContext.TripIncidentTypeCatalogs
                   .IgnoreQueryFilters()
                   .AnyAsync(t => !t.IsDeleted && t.CompanyId == companyId && t.TypeCode == candidate, ct))
        {
            var tag = $"_{suffix++}";
            var maxLen = Math.Max(1, 50 - tag.Length);
            candidate = $"{baseCode[..Math.Min(baseCode.Length, maxLen)]}{tag}";
        }

        return candidate;
    }

    private static string NormalizeTrafficTypeCode(string raw)
    {
        var chars = raw.Trim().ToUpperInvariant()
            .Select(ch => char.IsLetterOrDigit(ch) ? ch : '_')
            .ToArray();
        var cleaned = new string(chars).Trim('_');
        if (string.IsNullOrWhiteSpace(cleaned)) cleaned = "INC";
        return cleaned.Length > 50 ? cleaned[..50] : cleaned;
    }
}
