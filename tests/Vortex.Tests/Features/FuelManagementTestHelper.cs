using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Moq;
using FluentValidation;
using Vortex.Application.Dtos;
using Vortex.Application.Interfaces;
using Vortex.Application.Tenancy;
using Vortex.Application.Validators;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;
using Vortex.Infrastructure.Tenancy;

namespace Vortex.Tests.Features;

internal static class FuelManagementTestHelper
{
    public static (VortexDbContext Context, IFuelManagementService Service, ITenantPolicyProvider PolicyProvider) CreateTestEnvironment(int companyId = 1)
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

        services.AddTransient<DefaultFuelManagementPolicy>();
        services.AddTransient<StrictProfileFuelManagementPolicy>();
        services.AddScoped<ITenantPolicyProvider, TenantPolicyProvider>();

        services.AddScoped<IValidator<CreateFuelStorageTankRequest>, CreateFuelStorageTankValidator>();
        services.AddScoped<IValidator<UpdateTankTelemetryRequest>, UpdateTankTelemetryValidator>();
        services.AddScoped<IValidator<CreateYardTankRefillRequest>, CreateYardTankRefillValidator>();
        services.AddScoped<IValidator<DispenseFuelTransactionRequest>, DispenseFuelTransactionValidator>();
        services.AddScoped<IValidator<CreateRouteFuelVoucherRequest>, CreateRouteFuelVoucherValidator>();
        services.AddScoped<IValidator<ConfirmRouteFuelVoucherRequest>, ConfirmRouteFuelVoucherValidator>();
        services.AddScoped<IValidator<RunFuelReconciliationRequest>, RunFuelReconciliationValidator>();

        services.AddScoped<IFuelManagementService, FuelManagementService>();

        var loggerMock = new Mock<ILogger<FuelManagementService>>();
        services.AddSingleton(loggerMock.Object);

        var provider = Vortex.Tests.Helpers.TenantTestRuleHelper.AddStrictProfileCache(services, 2).BuildServiceProvider();
        var context = provider.GetRequiredService<VortexDbContext>();
        var service = provider.GetRequiredService<IFuelManagementService>();
        var policyProvider = provider.GetRequiredService<ITenantPolicyProvider>();

        return (context, service, policyProvider);
    }
}
