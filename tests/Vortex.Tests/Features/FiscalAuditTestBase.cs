using System;
using Vortex.Application.Dtos;
using Vortex.Application.Interfaces;
using Vortex.Application.Tenancy;
using Vortex.Application.Validators;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;
using Vortex.Infrastructure.Tenancy;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace Vortex.Tests.Features;

public abstract class FiscalAuditTestBase
{
    protected static (VortexDbContext Context, IFiscalAuditService Service, ITenantPolicyProvider PolicyProvider) CreateTestEnvironment(int companyId = 1)
    {
        var services = new ServiceCollection();
        var dbName = Guid.NewGuid().ToString();
        services.AddDbContext<VortexDbContext>(options =>
            options.UseInMemoryDatabase(dbName));

        services.AddScoped<ITenantContext>(_ =>
        {
            var tc = new TenantContext();
            tc.SetTenant(companyId);
            return tc;
        });

        services.AddTransient<DefaultFiscalAuditPolicy>();
        services.AddTransient<StrictProfileFiscalAuditPolicy>();
        services.AddScoped<ITenantPolicyProvider, TenantPolicyProvider>();

        services.AddScoped<IValidator<CreateSatDownloadRequestCommand>, CreateSatDownloadRequestValidator>();
        services.AddScoped<IValidator<ImportMetadataPackageCommand>, ImportMetadataPackageValidator>();
        services.AddScoped<IValidator<RunFiscalReconciliationCommand>, RunFiscalReconciliationValidator>();
        services.AddScoped<IValidator<RegisterBlacklistRecordCommand>, RegisterBlacklistRecordValidator>();
        services.AddScoped<IValidator<AuditVendorRequestDto>, AuditVendorRequestValidator>();

        services.AddScoped<IFiscalAuditService, FiscalAuditService>();
        services.AddScoped(typeof(ILogger<>), typeof(Logger<>));
        services.AddLogging();

        var provider = Vortex.Tests.Helpers.TenantTestRuleHelper.AddStrictProfileCache(services, 2).BuildServiceProvider();
        var context = provider.GetRequiredService<VortexDbContext>();
        var service = provider.GetRequiredService<IFiscalAuditService>();
        var policyProvider = provider.GetRequiredService<ITenantPolicyProvider>();

        return (context, service, policyProvider);
    }
}
