using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Infrastructure.Services;

public partial class CorporateGovernanceService
{
    public async Task<Result<IReadOnlyList<GeographicCatalogItemWave20Dto>>> SearchGeographicCatalogWave20Async(
        int companyId,
        string catalogLevel,
        string? searchTerm = null,
        CancellationToken cancellationToken = default)
    {
        var level = (catalogLevel ?? "STATES").Trim().ToUpperInvariant();
        var term = searchTerm?.Trim();

        if (level == "MUNICIPALITIES")
        {
            var mq = _dbContext.Municipalities.AsNoTracking().Where(m => m.CompanyId == companyId && !m.IsDeleted);
            if (!string.IsNullOrWhiteSpace(term))
                mq = mq.Where(m => m.Name.Contains(term) || m.SatMunicipalityCode.Contains(term));
            var list = await mq.OrderBy(m => m.Name).Take(50)
                .Select(m => new GeographicCatalogItemWave20Dto(m.Id, m.SatMunicipalityCode, m.Name, m.StateProvinceCode))
                .ToListAsync(cancellationToken);
            return Result<IReadOnlyList<GeographicCatalogItemWave20Dto>>.Success(list);
        }

        if (level == "LOCALITIES")
        {
            var lq = _dbContext.GeographicLocalities.AsNoTracking().Where(l => l.CompanyId == companyId && !l.IsDeleted);
            if (!string.IsNullOrWhiteSpace(term))
                lq = lq.Where(l => l.Name.Contains(term) || l.PostalCode.Contains(term));
            var list = await lq.OrderBy(l => l.Name).Take(50)
                .Select(l => new GeographicCatalogItemWave20Dto(l.Id, l.LocalityCode, l.Name, l.PostalCode))
                .ToListAsync(cancellationToken);
            return Result<IReadOnlyList<GeographicCatalogItemWave20Dto>>.Success(list);
        }

        var sq = _dbContext.StateProvinces.AsNoTracking().Where(s => s.CompanyId == companyId && !s.IsDeleted);
        if (!string.IsNullOrWhiteSpace(term))
            sq = sq.Where(s => s.Name.Contains(term) || s.SatStateCode.Contains(term));
        var states = await sq.OrderBy(s => s.Name).Take(50)
            .Select(s => new GeographicCatalogItemWave20Dto(s.Id, s.SatStateCode, s.Name, s.CountryCode))
            .ToListAsync(cancellationToken);
        return Result<IReadOnlyList<GeographicCatalogItemWave20Dto>>.Success(states);
    }
}
