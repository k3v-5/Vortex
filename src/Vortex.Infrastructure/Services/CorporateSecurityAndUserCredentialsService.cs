using Vortex.Common.Results;
using Vortex.Application.Features.CorporateSecurityAndUserCredentials.DTOs;
using Vortex.Application.Features.CorporateSecurityAndUserCredentials.Services;
using Vortex.Application.Features.Identity.Interfaces;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Identity;
using Vortex.Application.Tenancy;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace Vortex.Infrastructure.Services;

public partial class CorporateSecurityAndUserCredentialsService : ICorporateSecurityAndUserCredentialsService
{
    private readonly VortexDbContext _dbContext;
    private readonly ITenantPolicyProvider _policyProvider;
    private readonly ILogger<CorporateSecurityAndUserCredentialsService> _logger;
    private readonly IConfiguration? _configuration;
    private readonly ITenantContext? _tenantContext;
    private readonly IPasswordHasher _passwordHasher;

    public CorporateSecurityAndUserCredentialsService(
        VortexDbContext dbContext,
        ITenantPolicyProvider policyProvider,
        ILogger<CorporateSecurityAndUserCredentialsService> logger,
        IConfiguration? configuration = null,
        ITenantContext? tenantContext = null,
        IPasswordHasher? passwordHasher = null)
    {
        _dbContext = dbContext;
        _policyProvider = policyProvider;
        _logger = logger;
        _configuration = configuration;
        _tenantContext = tenantContext;
        _passwordHasher = passwordHasher ?? new Pbkdf2PasswordHasher();
    }

    private bool IsDemoDataEnabled =>
        _configuration is null ||
        (bool.TryParse(_configuration["Seed:DemoData"], out var enabled) && enabled);

    public async Task<Result<CorporateSecurityKpiDto>> GetSecurityKpiSummaryAsync(int companyId, CancellationToken ct = default)
    {
        try
        {
            await EnsureSeededDemoDataAsync(companyId, ct);

            int totalUsers = await _dbContext.UserSecurityCredentials
                .CountAsync(c => c.CompanyId == companyId && c.Status == "ACTIVO", ct);

            int lockedAccounts = await _dbContext.UserSecurityCredentials
                .CountAsync(c => c.CompanyId == companyId && c.IsLockedOut, ct);

            var now = DateTime.UtcNow;
            int pendingRotations = await _dbContext.UserSecurityCredentials
                .CountAsync(c => c.CompanyId == companyId && c.PasswordExpiresAtUtc <= now.AddDays(7), ct);

            int emailsToday = await _dbContext.SystemEmailNotificationMessages
                .CountAsync(c => c.CompanyId == companyId && c.SentAtUtc >= now.Date, ct);

            int totalFiles = await _dbContext.CorporateFileRepositoryItems
                .CountAsync(c => c.CompanyId == companyId && c.Status == "ACTIVO", ct);

            int totalShareholders = await _dbContext.CompanyShareholderRecords
                .CountAsync(c => c.CompanyId == companyId && c.Status == "ACTIVO", ct);

            int activeBranches = await _dbContext.CorporateBranchBaseLocations
                .CountAsync(c => c.CompanyId == companyId && c.Status == "ACTIVA", ct);

            long totalBytes = await _dbContext.CorporateFileRepositoryItems
                .Where(c => c.CompanyId == companyId && c.Status == "ACTIVO")
                .SumAsync(c => (long?)c.FileSizeBytes, ct) ?? 0;

            decimal storageUsedMb = Math.Round((decimal)totalBytes / (1024 * 1024), 2);

            var kpis = new CorporateSecurityKpiDto(
                TotalActiveUsers: totalUsers,
                LockedOutAccountsCount: lockedAccounts,
                PendingPasswordRotationsCount: pendingRotations,
                EmailsSentTodayCount: emailsToday,
                TotalRepositoryFilesCount: totalFiles,
                TotalShareholdersCount: totalShareholders,
                ActiveBranchesCount: activeBranches,
                StorageUsedMb: storageUsedMb
            );

            return Result<CorporateSecurityKpiDto>.Success(kpis);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al calcular KPIs de seguridad corporativa para empresa {CompanyId}", companyId);
            return Result<CorporateSecurityKpiDto>.Failure("No fue posible obtener el resumen de KPIs de seguridad.");
        }
    }
}
