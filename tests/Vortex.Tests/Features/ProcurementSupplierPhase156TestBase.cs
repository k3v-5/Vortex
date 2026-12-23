using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;
using Vortex.Application.Features.Procurement.Services;
using Vortex.Application.Tenancy;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Policies;
using Vortex.Infrastructure.Services;
using Vortex.Infrastructure.Tenancy;

namespace Vortex.Tests.Features;

public abstract class ProcurementSupplierPhase156TestBase
{
    protected readonly VortexDbContext _dbContext;
    protected readonly ITenantPolicyProvider _policyProvider;
    protected readonly IProcurementSupplierService _service;

    protected ProcurementSupplierPhase156TestBase()
    {
        var options = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase(databaseName: $"ProcurementSupplier_TestDb_{Guid.NewGuid()}")
            .Options;

        _dbContext = new VortexDbContext(options);

        var services = new ServiceCollection();
        services.AddTransient<DefaultSupplierProcurementPolicy>();
        services.AddTransient<StrictProfileSupplierProcurementPolicy>();

        var provider = services.BuildServiceProvider();
        _policyProvider = new TenantPolicyProvider(provider);

        _service = new ProcurementSupplierService(
            _dbContext,
            _policyProvider,
            NullLogger<ProcurementSupplierService>.Instance);
    }
}
