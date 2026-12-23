using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Features.GeographicTerritory.DTOs;
using Vortex.Application.Features.GeographicTerritory.Services;
using Vortex.Application.Tenancy;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Tenancy;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Vortex.Infrastructure.Services;

public partial class GeographicTerritoryService : IGeographicTerritoryService
{
    private readonly VortexDbContext _dbContext;
    private readonly ITenantPolicyProvider _tenantPolicyProvider;
    private readonly ILogger<GeographicTerritoryService> _logger;

    public GeographicTerritoryService(
        VortexDbContext dbContext,
        ITenantPolicyProvider tenantPolicyProvider,
        ILogger<GeographicTerritoryService> logger)
    {
        _dbContext = dbContext ?? throw new ArgumentNullException(nameof(dbContext));
        _tenantPolicyProvider = tenantPolicyProvider ?? throw new ArgumentNullException(nameof(tenantPolicyProvider));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public async Task<Result<GeographicKpisDto>> GetKpisAsync(int companyId, CancellationToken ct = default)
    {
        await EnsureSeedDataAsync(companyId, ct);

        var totalCountries = await _dbContext.Countries.CountAsync(c => c.CompanyId == companyId && !c.IsDeleted, ct);
        var totalStates = await _dbContext.StateProvinces.CountAsync(s => s.CompanyId == companyId && !s.IsDeleted, ct);
        var totalMunicipalities = await _dbContext.Municipalities.CountAsync(m => m.CompanyId == companyId && !m.IsDeleted, ct);
        var totalPostalCodes = await _dbContext.PostalCodeSettlements.Select(p => p.PostalCode).Distinct().CountAsync(ct);
        var totalActiveCorridors = await _dbContext.LogisticsCorridors.CountAsync(c => c.CompanyId == companyId && c.IsActive && !c.IsDeleted, ct);
        var totalGeocodedAddresses = await _dbContext.GeographicAddresses.CountAsync(a => a.CompanyId == companyId && !a.IsDeleted, ct);

        var kpis = new GeographicKpisDto(
            totalCountries,
            totalStates,
            totalMunicipalities,
            totalPostalCodes,
            totalActiveCorridors,
            totalGeocodedAddresses
        );

        return Result<GeographicKpisDto>.Success(kpis);
    }
}
