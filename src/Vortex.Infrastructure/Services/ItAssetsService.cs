using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Vortex.Application.Features.ItAssets.DTOs;
using Vortex.Application.Features.ItAssets.Services;
using Vortex.Application.Tenancy;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;

namespace Vortex.Infrastructure.Services;

public partial class ItAssetsService : IItAssetsService
{
    private readonly VortexDbContext _dbContext;
    private readonly ITenantPolicyProvider _tenantPolicyProvider;
    private readonly ILogger<ItAssetsService> _logger;

    public ItAssetsService(
        VortexDbContext dbContext,
        ITenantPolicyProvider tenantPolicyProvider,
        ILogger<ItAssetsService> logger)
    {
        _dbContext = dbContext ?? throw new ArgumentNullException(nameof(dbContext));
        _tenantPolicyProvider = tenantPolicyProvider ?? throw new ArgumentNullException(nameof(tenantPolicyProvider));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public async Task<Result<ItAssetsKpisDto>> GetKpisAsync(int companyId, CancellationToken ct = default)
    {
        await EnsureSeedDataAsync(companyId, ct);

        var totalComputerAssets = await _dbContext.ComputerAssets.CountAsync(c => c.CompanyId == companyId && !c.IsDeleted, ct);
        var totalActiveAssignments = await _dbContext.ComputerAssignments.CountAsync(a => a.CompanyId == companyId && a.Status == "ACTIVA" && !a.IsDeleted, ct);
        var totalAccessoriesInStock = await _dbContext.ComputerAccessories.CountAsync(acc => acc.CompanyId == companyId && acc.Status == "DISPONIBLE" && !acc.IsDeleted, ct);
        var totalVehicleTechInstalled = await _dbContext.VehicleTechAccessories.CountAsync(v => v.CompanyId == companyId && v.Status == "OPERATIVO" && !v.IsDeleted, ct);
        var totalCommercialValue = await _dbContext.ComputerAssets
            .Where(c => c.CompanyId == companyId && !c.IsDeleted)
            .SumAsync(c => c.CommercialValue, ct);
        var now = DateTime.UtcNow;
        var totalActiveSecurityTokens = await _dbContext.SystemSecurityTokens.CountAsync(t => t.CompanyId == companyId && !t.IsRevoked && t.ExpiresAtUtc > now && !t.IsDeleted, ct);

        var kpis = new ItAssetsKpisDto(
            totalComputerAssets,
            totalActiveAssignments,
            totalAccessoriesInStock,
            totalVehicleTechInstalled,
            totalCommercialValue,
            totalActiveSecurityTokens
        );

        return Result<ItAssetsKpisDto>.Success(kpis);
    }
}
