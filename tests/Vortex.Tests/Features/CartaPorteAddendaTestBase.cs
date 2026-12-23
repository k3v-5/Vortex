using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Vortex.Application.Tenancy;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;
using Vortex.Infrastructure.Tenancy;

namespace Vortex.Tests.Features;

public abstract class CartaPorteAddendaTestBase : IDisposable
{
    protected readonly VortexDbContext _context;
    protected readonly ServiceProvider _serviceProvider;
    protected readonly ITenantPolicyProvider _policyProvider;
    protected readonly CartaPorteAddendaService _service;

    protected CartaPorteAddendaTestBase()
    {
        var services = new ServiceCollection();
        services.AddTransient<DefaultCartaPorteAddendaPolicy>();
        services.AddTransient<StrictProfileCartaPorteAddendaPolicy>();

        _serviceProvider = Vortex.Tests.Helpers.TenantTestRuleHelper.AddStrictProfileCache(services, 2).BuildServiceProvider();
        _policyProvider = new TenantPolicyProvider(_serviceProvider);

        var options = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase(databaseName: $"CartaPorteAddendaTestDb_{Guid.NewGuid()}")
            .Options;

        _context = new VortexDbContext(options);
        _service = new CartaPorteAddendaService(_context, _policyProvider);
    }

    public void Dispose()
    {
        _context.Database.EnsureDeleted();
        _context.Dispose();
        _serviceProvider.Dispose();
    }
}
