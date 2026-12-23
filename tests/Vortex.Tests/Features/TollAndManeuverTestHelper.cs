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
using Moq;

namespace Vortex.Tests.Features;

public static class TollAndManeuverTestHelper
{
    public static (VortexDbContext Context, ITollAndManeuverService Service, ITenantPolicyProvider PolicyProvider) CreateTestEnvironment(int companyId = 1)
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

        services.AddTransient<DefaultTollAndManeuverPolicy>();
        services.AddTransient<StrictProfileTollAndManeuverPolicy>();
        services.AddScoped<ITenantPolicyProvider, TenantPolicyProvider>();

        services.AddScoped<IValidator<CreateTollBoothRequest>, CreateTollBoothValidator>();
        services.AddScoped<IValidator<RegisterVehicleTollTagRequest>, RegisterVehicleTollTagValidator>();
        services.AddScoped<IValidator<RecordTollCrossingRequest>, RecordTollCrossingValidator>();
        services.AddScoped<IValidator<CreateManeuverVoucherRequest>, CreateManeuverVoucherValidator>();
        services.AddScoped<IValidator<RunTollInvoiceReconciliationRequest>, RunTollInvoiceReconciliationValidator>();

        services.AddScoped<ITollAndManeuverService, TollAndManeuverService>();

        var loggerMock = new Mock<ILogger<TollAndManeuverService>>();
        services.AddSingleton(loggerMock.Object);

        var provider = services.BuildServiceProvider();
        var context = provider.GetRequiredService<VortexDbContext>();
        var service = provider.GetRequiredService<ITollAndManeuverService>();
        var policyProvider = provider.GetRequiredService<ITenantPolicyProvider>();

        return (context, service, policyProvider);
    }
}
