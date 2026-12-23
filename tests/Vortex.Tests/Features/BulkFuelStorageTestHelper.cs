using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Tenancy;
using Vortex.Application.Validators;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;
using Vortex.Infrastructure.Tenancy;

namespace Vortex.Tests.Features
{
    public static class BulkFuelStorageTestHelper
    {
        public class TestTenantContext : ITenantContext
        {
            public int CurrentCompanyId { get; set; } = 1;
            public string CurrentUser { get; set; } = "OPERADOR_FUEL";
            public string CurrentCompanyRfc { get; set; } = "TRA800101AA1";
            public string CurrentCompanyName { get; set; } = "Vortex Transportes E1";
            public bool IsSuperAdmin { get; set; } = false;

            public void SetTenant(int companyId, string companyName)
            {
                CurrentCompanyId = companyId;
                CurrentCompanyName = companyName;
            }
        }

        public class SimpleTestServiceProvider : IServiceProvider
        {
            private readonly IDictionary<Type, object> _services;
            public SimpleTestServiceProvider(IDictionary<Type, object> services) => _services = services;
            public object? GetService(Type serviceType) => _services.TryGetValue(serviceType, out var s) ? s : null;
        }

        public static (BulkFuelStorageService Service, VortexDbContext Context) CreateTestContext(int companyId = 1)
        {
            var options = new DbContextOptionsBuilder<VortexDbContext>()
                .UseInMemoryDatabase(databaseName: $"BulkFuelDb_{Guid.NewGuid()}")
                .Options;

            var tenantContext = new TestTenantContext { CurrentCompanyId = companyId };
            var context = new VortexDbContext(options, tenantContext);

            var serviceProvider = new SimpleTestServiceProvider(new Dictionary<Type, object>
            {
                { typeof(DefaultBulkFuelStoragePolicy), new DefaultBulkFuelStoragePolicy() },
                { typeof(StrictProfileBulkFuelStoragePolicy), new StrictProfileBulkFuelStoragePolicy() }
            });

            var policyProvider = new TenantPolicyProvider(serviceProvider, Vortex.Tests.Helpers.TenantTestRuleHelper.CreateStrictProfileCache(2));

            var service = new BulkFuelStorageService(
                context,
                policyProvider,
                new CreateBulkFuelStorageTankValidator(),
                new CreateBulkFuelReceptionValidator(),
                new CreateFuelDispensaryPumpValidator(),
                new CalibrateDispensaryPumpValidator(),
                new CreateYardFuelDispensationValidator(),
                new CreateBulkFuelTransferValidator(),
                new ExecuteAnnex30ReconciliationValidator()
            );

            return (service, context);
        }
    }
}
