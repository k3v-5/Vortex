using System;
using System.Text;
using Microsoft.Extensions.Logging;
using Vortex.Application.Features.AdvancedInventory.Services;
using Vortex.Application.Tenancy;
using Vortex.Infrastructure.Data;

namespace Vortex.Infrastructure.Services;

public partial class AdvancedInventoryService : IAdvancedInventoryService
{
    private readonly VortexDbContext _dbContext;
    private readonly ITenantPolicyProvider _tenantPolicyProvider;
    private readonly ILogger<AdvancedInventoryService> _logger;

    public AdvancedInventoryService(
        VortexDbContext dbContext,
        ITenantPolicyProvider tenantPolicyProvider,
        ILogger<AdvancedInventoryService> logger)
    {
        _dbContext = dbContext;
        _tenantPolicyProvider = tenantPolicyProvider;
        _logger = logger;
    }

    private static string GenerateAuditHmacToken(string folio, decimal varianceAmount, int companyId)
    {
        var payload = $"VORTEX-INV-SECRET-{companyId}:{folio}:{varianceAmount}:{companyId}:{DateTime.UtcNow:yyyyMMdd}";
        return Vortex.Common.Security.AuditDigestHelper.ComputeHexUpper(payload)[..32];
    }
}
