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

public partial class IsoQualityDocumentService
{
    // =========================================================================
    // abcDocumentosViaje.aspx
    // =========================================================================
    public async Task<Result<TripDocumentCatalogLegacyDto>> SaveTripDocumentCatalogLegacyAsync(SaveTripDocumentCatalogLegacyRequest request, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(request.Codigo))
        {
            return Result<TripDocumentCatalogLegacyDto>.Failure("El código del documento de viaje es requerido.");
        }

        if (string.IsNullOrWhiteSpace(request.Descripcion))
        {
            return Result<TripDocumentCatalogLegacyDto>.Failure("La descripción del documento de viaje es requerida.");
        }

        TripDocumentCatalogItem? item;
        if (request.Id.HasValue && request.Id.Value > 0)
        {
            item = await _db.TripDocumentCatalogItems
                .FirstOrDefaultAsync(d => d.Id == request.Id.Value && d.CompanyId == request.CompanyId, ct);

            if (item == null)
            {
                return Result<TripDocumentCatalogLegacyDto>.Failure($"Documento de viaje con ID {request.Id.Value} no encontrado.");
            }

            item.Codigo = request.Codigo.Trim().ToUpperInvariant();
            item.Descripcion = request.Descripcion.Trim().ToUpperInvariant();
            item.UpdatedAtUtc = DateTime.UtcNow;
            item.UpdatedBy = request.User ?? "SYSTEM";
        }
        else
        {
            item = new TripDocumentCatalogItem
            {
                CompanyId = request.CompanyId,
                Codigo = request.Codigo.Trim().ToUpperInvariant(),
                Descripcion = request.Descripcion.Trim().ToUpperInvariant(),
                Status = "ACTIVO",
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = request.User ?? "SYSTEM"
            };
            _db.TripDocumentCatalogItems.Add(item);
        }

        await _db.SaveChangesAsync(ct);

        var dto = new TripDocumentCatalogLegacyDto(
            item.Id,
            item.CompanyId,
            item.Codigo,
            item.Descripcion,
            item.Status,
            item.CreatedAtUtc,
            item.CreatedBy
        );

        return Result<TripDocumentCatalogLegacyDto>.Success(dto);
    }

    public async Task<Result<string>> DeleteTripDocumentCatalogLegacyAsync(int companyId, int id, string user, CancellationToken ct = default)
    {
        var item = await _db.TripDocumentCatalogItems
            .FirstOrDefaultAsync(d => d.Id == id && d.CompanyId == companyId, ct);

        if (item == null)
        {
            return Result<string>.Failure($"Documento de viaje {id} no encontrado.");
        }

        item.IsDeleted = true;
        item.DeletedAtUtc = DateTime.UtcNow;
        item.DeletedBy = user;

        await _db.SaveChangesAsync(ct);

        return Result<string>.Success("Eliminado Correctamente");
    }

    public async Task<Result<TripDocumentCatalogLegacyDto>> GetTripDocumentCatalogByIdLegacyAsync(int companyId, int id, CancellationToken ct = default)
    {
        var item = await _db.TripDocumentCatalogItems
            .AsNoTracking()
            .FirstOrDefaultAsync(d => d.Id == id && d.CompanyId == companyId, ct);

        if (item == null)
        {
            return Result<TripDocumentCatalogLegacyDto>.Failure($"Documento de viaje {id} no encontrado.");
        }

        var dto = new TripDocumentCatalogLegacyDto(
            item.Id,
            item.CompanyId,
            item.Codigo,
            item.Descripcion,
            item.Status,
            item.CreatedAtUtc,
            item.CreatedBy
        );

        return Result<TripDocumentCatalogLegacyDto>.Success(dto);
    }

    public async Task<Result<IReadOnlyList<TripDocumentCatalogLegacyDto>>> GetTripDocumentCatalogsLegacyAsync(int companyId, CancellationToken ct = default)
    {
        var list = await _db.TripDocumentCatalogItems
            .AsNoTracking()
            .Where(d => d.CompanyId == companyId)
            .OrderBy(d => d.Codigo)
            .Select(d => new TripDocumentCatalogLegacyDto(
                d.Id,
                d.CompanyId,
                d.Codigo,
                d.Descripcion,
                d.Status,
                d.CreatedAtUtc,
                d.CreatedBy
            ))
            .ToListAsync(ct);

        return Result<IReadOnlyList<TripDocumentCatalogLegacyDto>>.Success(list);
    }
}
