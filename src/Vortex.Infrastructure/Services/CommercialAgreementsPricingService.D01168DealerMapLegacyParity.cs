using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Application.Validators;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class CommercialAgreementsPricingService
{
    public async Task<Result<List<DealerNetworkGeoMapLegacyDto>>> QueryDealerNetworkGeoMapLegacyAsync(
        int companyId,
        string? search = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<List<DealerNetworkGeoMapLegacyDto>>.Failure("CompanyId es obligatorio.", "VALIDATION_ERROR");

        // Legacy brwMapaDistribuidores.aspx.cs skips rows missing Latitude or Longitude coordinates.
        var query = _dbContext.DealerNetworkGeoMapRecords
            .AsNoTracking()
            .Where(x => !x.IsDeleted && x.CompanyId == companyId && x.Latitude.HasValue && x.Longitude.HasValue);

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();
            query = query.Where(x =>
                x.DealerCode.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                x.DealerName.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                x.CityName.Contains(term, StringComparison.OrdinalIgnoreCase));
        }

        var rows = await query.OrderBy(x => x.DealerName).ToListAsync(ct);
        var items = rows.Select(x => new DealerNetworkGeoMapLegacyDto(
            x.Id, x.CompanyId, x.DealerCode, x.DealerName, x.CityName, x.Latitude!.Value, x.Longitude!.Value)).ToList();

        return Result<List<DealerNetworkGeoMapLegacyDto>>.Success(items);
    }

    public async Task<Result<DealerNetworkGeoMapLegacyDto>> UpsertDealerNetworkGeoMapLegacyAsync(
        UpsertDealerNetworkGeoMapLegacyRequest request,
        CancellationToken ct = default)
    {
        var val = await new UpsertDealerNetworkGeoMapLegacyRequestValidator().ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<DealerNetworkGeoMapLegacyDto>.Failure(string.Join("; ", val.Errors.Select(e => e.ErrorMessage)), "VALIDATION_ERROR");

        if (!request.Latitude.HasValue || !request.Longitude.HasValue)
            return Result<DealerNetworkGeoMapLegacyDto>.Failure("Latitud y Longitud son requeridas para posicionar distribuidor en mapa.", "MISSING_COORDINATES");

        var code = request.DealerCode.Trim().ToUpperInvariant();
        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        var entity = await _dbContext.DealerNetworkGeoMapRecords
            .FirstOrDefaultAsync(x => x.CompanyId == request.CompanyId && x.DealerCode == code && !x.IsDeleted, ct);

        if (entity == null)
        {
            entity = new DealerNetworkGeoMapRecord
            {
                CompanyId = request.CompanyId,
                DealerCode = code,
                CreatedBy = actor
            };
            _dbContext.DealerNetworkGeoMapRecords.Add(entity);
        }

        entity.DealerName = request.DealerName.Trim();
        entity.CityName = request.CityName.Trim();
        entity.Latitude = request.Latitude;
        entity.Longitude = request.Longitude;
        entity.UpdatedAtUtc = DateTime.UtcNow;
        entity.UpdatedBy = actor;

        await _dbContext.SaveChangesAsync(ct);
        return Result<DealerNetworkGeoMapLegacyDto>.Success(new DealerNetworkGeoMapLegacyDto(
            entity.Id, entity.CompanyId, entity.DealerCode, entity.DealerName, entity.CityName, entity.Latitude!.Value, entity.Longitude!.Value));
    }
}
