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

public partial class CorporateGovernanceService
{
    private static readonly (int Id, string Clave, string Descripcion)[] SatServiceTaxRegimes =
    [
        (1, "601", "General de Ley Personas Morales"),
        (2, "603", "Personas Morales con Fines no Lucrativos"),
        (3, "605", "Sueldos y Salarios e Ingresos Asimilados a Salarios"),
        (4, "606", "Arrendamiento"),
        (5, "612", "Personas Físicas con Actividades Empresariales y Profesionales"),
        (6, "616", "Sin obligaciones fiscales"),
        (7, "620", "Sociedades Cooperativas de Producción que optan por diferir sus ingresos"),
        (8, "621", "Incorporación Fiscal"),
        (9, "625", "Régimen de las Actividades Empresariales con ingresos a través de Plataformas Tecnológicas"),
        (10, "626", "Régimen Simplificado de Confianza")
    ];

    public async Task<Result<IReadOnlyList<TaxRegimeServiceOptionDto>>> ListTaxRegimeServicesLegacyAsync(
        int companyId,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<IReadOnlyList<TaxRegimeServiceOptionDto>>.Failure("Empresa requerida.");

        var custom = await _dbContext.TaxContributorOperationTypeCatalogRecords
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(x => !x.IsDeleted && x.CompanyId == companyId && x.Status == "ACTIVO")
            .OrderBy(x => x.Code)
            .Select(x => new TaxRegimeServiceOptionDto(x.RegimeTypeId > 0 ? x.RegimeTypeId : x.Id, x.Code, x.Description))
            .ToListAsync(ct);

        var knownCodes = new HashSet<string>(custom.Select(x => x.Clave.ToUpperInvariant()));
        var combined = SatServiceTaxRegimes
            .Select(r => new TaxRegimeServiceOptionDto(r.Id, r.Clave, r.Descripcion))
            .Concat(custom.Where(c => !knownCodes.Contains(c.Clave.ToUpperInvariant())))
            .GroupBy(x => x.Clave.ToUpperInvariant())
            .Select(g => g.First())
            .OrderBy(x => x.Clave)
            .ToList();

        return Result<IReadOnlyList<TaxRegimeServiceOptionDto>>.Success(combined);
    }

    public async Task<Result<IReadOnlyList<TaxContributorOperationTypeLegacyDto>>> ListTaxContributorOperationTypesLegacyAsync(
        int companyId,
        string? nombre = null,
        string? clave = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<IReadOnlyList<TaxContributorOperationTypeLegacyDto>>.Failure("Empresa requerida.");

        var query = _dbContext.TaxContributorOperationTypeCatalogRecords
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(x => !x.IsDeleted && x.CompanyId == companyId && x.Status == "ACTIVO");

        if (!string.IsNullOrWhiteSpace(nombre))
        {
            var term = nombre.Trim().ToLowerInvariant();
            query = query.Where(x => x.Description.ToLower().Contains(term));
        }

        if (!string.IsNullOrWhiteSpace(clave))
        {
            var codeTerm = clave.Trim().ToLowerInvariant();
            query = query.Where(x => x.Code.ToLower().Contains(codeTerm));
        }

        var items = await query
            .OrderBy(x => x.Code)
            .Select(x => MapTaxContributorDto(x, string.Empty))
            .ToListAsync(ct);

        return Result<IReadOnlyList<TaxContributorOperationTypeLegacyDto>>.Success(items);
    }

    public async Task<Result<TaxContributorOperationTypeLegacyDto>> GetTaxContributorOperationTypeLegacyByIdAsync(
        int companyId,
        int id,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<TaxContributorOperationTypeLegacyDto>.Failure("Empresa requerida.");

        var entity = await _dbContext.TaxContributorOperationTypeCatalogRecords
            .IgnoreQueryFilters()
            .AsNoTracking()
            .FirstOrDefaultAsync(x => !x.IsDeleted && x.CompanyId == companyId && x.Id == id && x.Status == "ACTIVO", ct);

        if (entity is null)
            return Result<TaxContributorOperationTypeLegacyDto>.Failure("No se encontró el tipo de operación fiscal.", "NOT_FOUND");

        return Result<TaxContributorOperationTypeLegacyDto>.Success(MapTaxContributorDto(entity, string.Empty));
    }

    public async Task<Result<TaxContributorOperationTypeLegacyDto>> SaveTaxContributorOperationTypeLegacyAsync(
        int companyId,
        SaveTaxContributorOperationTypeLegacyRequest request,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<TaxContributorOperationTypeLegacyDto>.Failure("Empresa requerida.");
        if (string.IsNullOrWhiteSpace(request.Clave))
            return Result<TaxContributorOperationTypeLegacyDto>.Failure("Favor de Seleccionar un Tipo de Régimen");
        if (string.IsNullOrWhiteSpace(request.Descripcion))
            return Result<TaxContributorOperationTypeLegacyDto>.Failure("Favor de capturar la Descripción.");

        var code = request.Clave.Trim().ToUpperInvariant();
        var description = request.Descripcion.Trim();
        var actor = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim().ToUpperInvariant();
        var now = DateTime.UtcNow;

        if (request.Id > 0)
        {
            var existing = await _dbContext.TaxContributorOperationTypeCatalogRecords
                .IgnoreQueryFilters()
                .FirstOrDefaultAsync(x => !x.IsDeleted && x.CompanyId == companyId && x.Id == request.Id, ct);

            if (existing is null)
                return Result<TaxContributorOperationTypeLegacyDto>.Failure("No se encontró el registro a actualizar.", "NOT_FOUND");

            if (existing.IsSystemRecord)
                return Result<TaxContributorOperationTypeLegacyDto>.Failure("Registro del Sistema, no se pueden Editar.", "CONFLICT");

            var duplicate = await _dbContext.TaxContributorOperationTypeCatalogRecords
                .IgnoreQueryFilters()
                .AnyAsync(x => !x.IsDeleted && x.CompanyId == companyId && x.Status == "ACTIVO"
                    && x.Id != existing.Id && x.Code.ToUpper() == code, ct);
            if (duplicate)
                return Result<TaxContributorOperationTypeLegacyDto>.Failure($"Esta clave {code} ya existe, favor de revisarlo.", "CONFLICT");

            existing.RegimeTypeId = request.RegimeTypeId;
            existing.Code = code;
            existing.Description = description;
            existing.Status = "ACTIVO";
            existing.UpdatedAtUtc = now;
            existing.UpdatedBy = actor;
            await _dbContext.SaveChangesAsync(ct);

            return Result<TaxContributorOperationTypeLegacyDto>.Success(
                MapTaxContributorDto(existing, "Guardado Correctamente."));
        }

        var existsCode = await _dbContext.TaxContributorOperationTypeCatalogRecords
            .IgnoreQueryFilters()
            .AnyAsync(x => !x.IsDeleted && x.CompanyId == companyId && x.Status == "ACTIVO" && x.Code.ToUpper() == code, ct);
        if (existsCode)
            return Result<TaxContributorOperationTypeLegacyDto>.Failure($"Esta clave {code} ya existe, favor de revisarlo.", "CONFLICT");

        var entity = new TaxContributorOperationTypeCatalogRecord
        {
            CompanyId = companyId,
            RegimeTypeId = request.RegimeTypeId,
            Code = code,
            Description = description,
            IsSystemRecord = request.IsSystemRecord,
            Status = "ACTIVO",
            CreatedAtUtc = now,
            CreatedBy = actor
        };

        _dbContext.TaxContributorOperationTypeCatalogRecords.Add(entity);
        await _dbContext.SaveChangesAsync(ct);

        return Result<TaxContributorOperationTypeLegacyDto>.Success(
            MapTaxContributorDto(entity, "Guardado Correctamente."));
    }

    public async Task<Result<string>> DeleteTaxContributorOperationTypeLegacyAsync(
        int companyId,
        int id,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<string>.Failure("Empresa requerida.");

        var entity = await _dbContext.TaxContributorOperationTypeCatalogRecords
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(x => !x.IsDeleted && x.CompanyId == companyId && x.Id == id, ct);

        if (entity is null)
            return Result<string>.Failure("Registro no encontrado.", "NOT_FOUND");

        if (entity.IsSystemRecord)
            return Result<string>.Failure("Registro del Sistema, no se pueden Editar.", "CONFLICT");

        var actor = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim().ToUpperInvariant();
        entity.Status = "ELIMINADO";
        entity.IsDeleted = true;
        entity.DeletedAtUtc = DateTime.UtcNow;
        entity.DeletedBy = actor;
        await _dbContext.SaveChangesAsync(ct);

        return Result<string>.Success("Eliminado Correctamente");
    }

    private static TaxContributorOperationTypeLegacyDto MapTaxContributorDto(
        TaxContributorOperationTypeCatalogRecord entity,
        string message) =>
        new(
            entity.Id,
            entity.CompanyId,
            entity.RegimeTypeId,
            entity.Code,
            entity.Description,
            entity.IsSystemRecord,
            entity.Status,
            message);
}
