using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;
using Vortex.Application.Tenancy;
using Vortex.Application.Validators;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;
using Vortex.Infrastructure.Tenancy;

namespace Vortex.Tests.Features;

public abstract class WorkshopExternalServicesTestBase
{
    protected readonly VortexDbContext _dbContext;
    protected readonly ITenantPolicyProvider _tenantPolicyProvider;
    protected readonly TestTenantContext _tenantContext;
    protected readonly WorkshopExternalServicesService _service;

    protected WorkshopExternalServicesTestBase()
    {
        var options = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase(databaseName: $"WorkshopExternalServicesDb_{Guid.NewGuid()}")
            .Options;

        _tenantContext = new TestTenantContext { CurrentCompanyId = 1, CurrentUser = "TEST_WORKSHOP_ADMIN" };
        _dbContext = new VortexDbContext(options, _tenantContext);

        var services = new ServiceCollection();
        services.AddTransient<DefaultWorkshopExternalServicesPolicy>();
        services.AddTransient<StrictProfileWorkshopExternalServicesPolicy>();
        var serviceProvider = Vortex.Tests.Helpers.TenantTestRuleHelper.AddStrictProfileCache(services, 2).BuildServiceProvider();
        _tenantPolicyProvider = new TenantPolicyProvider(serviceProvider);

        _service = new WorkshopExternalServicesService(
            _dbContext,
            _tenantPolicyProvider,
            _tenantContext,
            NullLogger<WorkshopExternalServicesService>.Instance,
            new CreateExternalRepairWorkOrderValidator(),
            new AuthorizeExternalWorkOrderValidator(),
            new CompleteExternalWorkOrderValidator(),
            new CreateShopBayAppointmentValidator(),
            new ConfirmShopBayAppointmentValidator(),
            new ReceiveUnitAtShopBayValidator(),
            new CreatePreventativeScheduleValidator(),
            new CreateMaintenanceTaskStandardValidator(),
            new CreateTaskRequiredSupplyValidator());
    }

    protected class TestTenantContext : ITenantContext
    {
        public int CurrentCompanyId { get; set; } = 1;
        public string CurrentUser { get; set; } = "TEST_WORKSHOP_ADMIN";
        public string CurrentCompanyRfc { get; set; } = "TEST800101AA1";
        public string CurrentCompanyName { get; set; } = "Transportes Test SA de CV";
        public bool IsSuperAdmin { get; set; } = false;

        public void SetTenant(int companyId, string companyName)
        {
            CurrentCompanyId = companyId;
            CurrentCompanyName = companyName;
        }
    }
}
