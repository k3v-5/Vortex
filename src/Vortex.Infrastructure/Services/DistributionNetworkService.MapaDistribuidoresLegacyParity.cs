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

public partial class DistributionNetworkService
{
    public async Task<Result<IReadOnlyList<DistributorMapMarkerLegacyDto>>> GetDistributorsMapMarkersLegacyAsync(
        int companyId, CancellationToken cancellationToken = default)
    {
        if (companyId <= 0)
            return Result<IReadOnlyList<DistributorMapMarkerLegacyDto>>.Failure("Empresa requerida.", "VALIDATION_ERROR");

        var agencyMarkers = await _dbContext.AuthorizedDealerAgencies
            .AsNoTracking()
            .Where(a => a.CompanyId == companyId &&
                        !a.IsDeleted &&
                        a.Latitude.HasValue &&
                        a.Longitude.HasValue &&
                        a.Latitude.Value != 0m &&
                        a.Longitude.Value != 0m)
            .OrderBy(a => a.Id)
            .Select(a => new DistributorMapMarkerLegacyDto(
                a.Id,
                a.DealerCode,
                a.TradeName != string.Empty ? a.TradeName : a.LegalBusinessName,
                a.Latitude!.Value,
                a.Longitude!.Value,
                "DEALER_AGENCY",
                $"Concesionario: {(a.TradeName != string.Empty ? a.TradeName : a.LegalBusinessName)}"))
            .ToListAsync(cancellationToken);

        var centerMarkers = await (
            from dc in _dbContext.DistributionCenters.AsNoTracking()
            join addr in _dbContext.DistributionFacilityAddresses.AsNoTracking()
                on dc.Id equals addr.DistributionCenterId
            where dc.CompanyId == companyId &&
                  !dc.IsDeleted &&
                  !addr.IsDeleted &&
                  addr.CompanyId == companyId &&
                  addr.Latitude != 0m &&
                  addr.Longitude != 0m
            orderby dc.Id
            select new DistributorMapMarkerLegacyDto(
                dc.Id,
                dc.Code,
                dc.CommercialName != string.Empty ? dc.CommercialName : dc.LegalName,
                addr.Latitude,
                addr.Longitude,
                "DISTRIBUTION_CENTER",
                $"Concesionario: {(dc.CommercialName != string.Empty ? dc.CommercialName : dc.LegalName)}")
        ).ToListAsync(cancellationToken);

        var combined = new List<DistributorMapMarkerLegacyDto>(agencyMarkers.Count + centerMarkers.Count);
        combined.AddRange(agencyMarkers);
        combined.AddRange(centerMarkers);

        return Result<IReadOnlyList<DistributorMapMarkerLegacyDto>>.Success(combined);
    }
}
