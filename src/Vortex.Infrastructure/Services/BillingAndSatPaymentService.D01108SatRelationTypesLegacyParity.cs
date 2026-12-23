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

public partial class BillingAndSatPaymentService
{
    public async Task<Result<IReadOnlyList<SatRelationTypeLegacyDto>>> ListSatRelationTypesLegacyAsync(
        int companyId,
        string? fClave = null,
        string? fDescripcion = null,
        CancellationToken cancellationToken = default)
    {
        if (companyId <= 0)
            return Result<IReadOnlyList<SatRelationTypeLegacyDto>>.Failure("Empresa requerida.");

        var query = _dbContext.SatRelationTypeCatalogRecords
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(x => !x.IsDeleted && x.CompanyId == companyId && x.Status == "ACTIVO");

        if (!string.IsNullOrWhiteSpace(fClave))
        {
            var codeTerm = fClave.Trim().ToLowerInvariant();
            query = query.Where(x => x.CodigoSat.ToLower().Contains(codeTerm));
        }

        if (!string.IsNullOrWhiteSpace(fDescripcion))
        {
            var descTerm = fDescripcion.Trim().ToLowerInvariant();
            query = query.Where(x => x.DescripcionSat.ToLower().Contains(descTerm));
        }

        var items = await query
            .OrderBy(x => x.CodigoSat)
            .Select(x => MapSatRelationTypeDto(x, string.Empty))
            .ToListAsync(cancellationToken);

        return Result<IReadOnlyList<SatRelationTypeLegacyDto>>.Success(items);
    }

    public async Task<Result<SatRelationTypeLegacyDto>> GetSatRelationTypeLegacyByIdAsync(
        int companyId,
        int id,
        CancellationToken cancellationToken = default)
    {
        if (companyId <= 0)
            return Result<SatRelationTypeLegacyDto>.Failure("Empresa requerida.");

        var entity = await _dbContext.SatRelationTypeCatalogRecords
            .IgnoreQueryFilters()
            .AsNoTracking()
            .FirstOrDefaultAsync(x => !x.IsDeleted && x.CompanyId == companyId && x.Id == id && x.Status == "ACTIVO", cancellationToken);

        if (entity is null)
            return Result<SatRelationTypeLegacyDto>.Failure("Tipo de relacion SAT no encontrado.", "NOT_FOUND");

        return Result<SatRelationTypeLegacyDto>.Success(MapSatRelationTypeDto(entity, string.Empty));
    }

    public async Task<Result<SatRelationTypeLegacyDto>> SaveSatRelationTypeLegacyAsync(
        int companyId,
        SaveSatRelationTypeLegacyRequest request,
        string user,
        CancellationToken cancellationToken = default)
    {
        if (companyId <= 0)
            return Result<SatRelationTypeLegacyDto>.Failure("Empresa requerida.");
        if (string.IsNullOrWhiteSpace(request.CodigoSat))
            return Result<SatRelationTypeLegacyDto>.Failure("La clave SAT es requerida.");
        if (string.IsNullOrWhiteSpace(request.DescripcionSat))
            return Result<SatRelationTypeLegacyDto>.Failure("La descripcion SAT es requerida.");
        if (request.FechaInicioVigencia.HasValue && request.FechaFinVigencia.HasValue
            && request.FechaFinVigencia.Value < request.FechaInicioVigencia.Value)
        {
            return Result<SatRelationTypeLegacyDto>.Failure("La fecha fin de vigencia no puede ser menor a la fecha inicio.");
        }

        var normalizedCode = request.CodigoSat.Trim().ToUpperInvariant();
        var normalizedDesc = request.DescripcionSat.Trim();
        var actor = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim().ToUpperInvariant();
        var now = DateTime.UtcNow;

        var duplicate = await _dbContext.SatRelationTypeCatalogRecords
            .IgnoreQueryFilters()
            .AnyAsync(x => !x.IsDeleted && x.CompanyId == companyId && x.Status == "ACTIVO"
                && x.CodigoSat.ToUpper() == normalizedCode
                && (request.Id <= 0 || x.Id != request.Id), cancellationToken);

        if (duplicate)
            return Result<SatRelationTypeLegacyDto>.Failure($"El tipo de relacion SAT '{normalizedCode}' ya existe.", "CONFLICT");

        SatRelationTypeCatalogRecord? entity = null;
        if (request.Id > 0)
        {
            entity = await _dbContext.SatRelationTypeCatalogRecords
                .IgnoreQueryFilters()
                .FirstOrDefaultAsync(x => !x.IsDeleted && x.CompanyId == companyId && x.Id == request.Id, cancellationToken);

            if (entity is null)
                return Result<SatRelationTypeLegacyDto>.Failure("Tipo de relacion SAT no encontrado.", "NOT_FOUND");
        }

        if (entity is null)
        {
            entity = new SatRelationTypeCatalogRecord
            {
                CompanyId = companyId,
                CodigoSat = normalizedCode,
                DescripcionSat = normalizedDesc,
                FechaInicioVigencia = request.FechaInicioVigencia,
                FechaFinVigencia = request.FechaFinVigencia,
                Status = "ACTIVO",
                CreatedAtUtc = now,
                CreatedBy = actor
            };
            _dbContext.SatRelationTypeCatalogRecords.Add(entity);
        }
        else
        {
            entity.CodigoSat = normalizedCode;
            entity.DescripcionSat = normalizedDesc;
            entity.FechaInicioVigencia = request.FechaInicioVigencia;
            entity.FechaFinVigencia = request.FechaFinVigencia;
            entity.Status = "ACTIVO";
            entity.UpdatedAtUtc = now;
            entity.UpdatedBy = actor;
        }

        await _dbContext.SaveChangesAsync(cancellationToken);

        return Result<SatRelationTypeLegacyDto>.Success(
            MapSatRelationTypeDto(entity, "Registro Guardado."));
    }

    public async Task<Result<string>> DeleteSatRelationTypeLegacyAsync(
        int companyId,
        int id,
        string user,
        CancellationToken cancellationToken = default)
    {
        if (companyId <= 0)
            return Result<string>.Failure("Empresa requerida.");

        var entity = await _dbContext.SatRelationTypeCatalogRecords
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(x => !x.IsDeleted && x.CompanyId == companyId && x.Id == id, cancellationToken);

        if (entity is null)
            return Result<string>.Failure("Tipo de relacion SAT no encontrado.", "NOT_FOUND");

        var inUseInCreditNotes = await _dbContext.CommercialCreditDebitNotes
            .IgnoreQueryFilters()
            .AnyAsync(n => !n.IsDeleted && n.CompanyId == companyId && n.CfdiRelationType.ToUpper() == entity.CodigoSat.ToUpper(), cancellationToken);

        if (inUseInCreditNotes)
            return Result<string>.Failure("No se puede eliminar: existen notas de credito/cargo usando esta clave SAT.", "CONFLICT");

        var actor = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim().ToUpperInvariant();
        entity.Status = "ELIMINADO";
        entity.IsDeleted = true;
        entity.DeletedAtUtc = DateTime.UtcNow;
        entity.DeletedBy = actor;
        await _dbContext.SaveChangesAsync(cancellationToken);

        return Result<string>.Success("Registro Eliminado.");
    }

    private static SatRelationTypeLegacyDto MapSatRelationTypeDto(SatRelationTypeCatalogRecord entity, string message) =>
        new(
            entity.Id,
            entity.CompanyId,
            entity.CodigoSat,
            entity.DescripcionSat,
            entity.FechaInicioVigencia,
            entity.FechaFinVigencia,
            entity.Status,
            message);
}
