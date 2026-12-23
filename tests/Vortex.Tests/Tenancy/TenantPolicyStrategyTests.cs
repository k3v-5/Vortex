using Vortex.Application.Features.AssignmentOrders.Services;
using Vortex.Application.Tenancy;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Policies;
using Vortex.Infrastructure.Services;
using Vortex.Infrastructure.Tenancy;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;
using Xunit;

namespace Vortex.Tests.Tenancy;

public class TenantPolicyStrategyTests
{
    private readonly IServiceProvider _serviceProvider;
    private readonly ITenantPolicyProvider _policyProvider;

    public TenantPolicyStrategyTests()
    {
        var services = new ServiceCollection();
        services.AddTransient<DefaultTripValidationPolicy>();
        services.AddTransient<StrictProfileTripValidationPolicy>();
        services.AddScoped<ITenantPolicyProvider, TenantPolicyProvider>();
        Vortex.Tests.Helpers.TenantTestRuleHelper.AddStrictProfileCache(services, 2);

        _serviceProvider = services.BuildServiceProvider();
        _policyProvider = _serviceProvider.GetRequiredService<ITenantPolicyProvider>();
    }

    private static (VortexDbContext Context, TenantContext Tenant) CreateTenantAwareContext(string dbName)
    {
        var tenant = new TenantContext();
        var options = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase(databaseName: dbName)
            .Options;

        var context = new VortexDbContext(options, tenant);
        return (context, tenant);
    }

    [Fact]
    public void TenantPolicyProvider_ResolvesSpecializedPolicyForCompany2_AndDefaultPolicyForOtherCompanies()
    {
        var policyForCompany1 = _policyProvider.GetPolicy<ITripValidationPolicy>(companyId: 1);
        var policyForCompany2 = _policyProvider.GetPolicy<ITripValidationPolicy>(companyId: 2);
        var policyForCompany3 = _policyProvider.GetPolicy<ITripValidationPolicy>(companyId: 3);

        policyForCompany1.Should().BeOfType<DefaultTripValidationPolicy>();
        policyForCompany2.Should().BeOfType<StrictProfileTripValidationPolicy>();
        policyForCompany3.Should().BeOfType<DefaultTripValidationPolicy>();
    }

    [Fact]
    public void TenantPolicyProvider_ResolvesOperationalProfileDynamicallyFromDatabase_ForAnyCompanyId()
    {
        var dbName = "Strategy_DynamicProfile_" + Guid.NewGuid();
        var (context, _) = CreateTenantAwareContext(dbName);
        context.TenantBusinessRules.AddRange(
            new TenantBusinessRule(77, "Tenant.OperationalProfile", "SPECIALIZED", true, "TEST"),
            new TenantBusinessRule(2, "Tenant.OperationalProfile", "STANDARD", true, "TEST"));
        context.SaveChanges();

        var services = new ServiceCollection();
        services.AddSingleton(context);
        services.AddTransient<DefaultTripValidationPolicy>();
        services.AddTransient<StrictProfileTripValidationPolicy>();
        services.AddScoped<ITenantPolicyProvider, TenantPolicyProvider>();

        using var provider = services.BuildServiceProvider();
        var policyProvider = provider.GetRequiredService<ITenantPolicyProvider>();

        var policy77 = policyProvider.GetPolicy<ITripValidationPolicy>(companyId: 77);
        var policy2Overridden = policyProvider.GetPolicy<ITripValidationPolicy>(companyId: 2);

        policy77.Should().BeOfType<StrictProfileTripValidationPolicy>();
        policy2Overridden.Should().BeOfType<DefaultTripValidationPolicy>();
    }

    [Fact]
    public void DefaultTripValidationPolicy_AllowsDispatchWithoutTrailerOrCartaPorte_WhenTractorAndDriverAssigned()
    {
        var policy = new DefaultTripValidationPolicy();
        var order = new AssignmentOrder(1, 1, "OA", "OA-COMP1-001", "SENCILLO", "Monterrey", "Saltillo");
        order.AssignResources(unitId: 10, primaryDriverId: 20);
        order.SetSchedule(DateTime.UtcNow.AddHours(1), DateTime.UtcNow.AddHours(5));

        var result = policy.ValidateTripDispatch(order);

        result.IsSuccess.Should().BeTrue();
    }

    [Fact]
    public void StrictProfileTripValidationPolicy_RejectsDispatch_WhenTrailerIsMissing()
    {
        var policy = new StrictProfileTripValidationPolicy();
        var order = new AssignmentOrder(2, 2, "RL", "RL-COMP2-001", "SENCILLO", "Veracruz", "Puebla");
        order.AssignResources(unitId: 10, primaryDriverId: 20, trailer1Number: null);
        order.SetTracking("CP-1234", "TIMBRADO_OK", "PENDIENTE");

        var result = policy.ValidateTripDispatch(order);

        result.IsFailure.Should().BeTrue();
        result.ErrorCode.Should().Be("POL_COMP2_TRAILER_REQUIRED");
    }

    [Fact]
    public void StrictProfileTripValidationPolicy_RejectsDispatch_WhenCartaPorteNotTimbrada()
    {
        var policy = new StrictProfileTripValidationPolicy();
        var order = new AssignmentOrder(2, 2, "RL", "RL-COMP2-002", "SENCILLO", "Veracruz", "Puebla");
        order.AssignResources(unitId: 10, primaryDriverId: 20, trailer1Number: "R-501");
        order.SetTracking("CP-1234", "BORRADOR", "PENDIENTE");

        var result = policy.ValidateTripDispatch(order);

        result.IsFailure.Should().BeTrue();
        result.ErrorCode.Should().Be("POL_COMP2_CARTA_PORTE_TIMBRADA_REQUIRED");
    }

    [Fact]
    public void StrictProfileTripValidationPolicy_AllowsDispatch_WhenAllStrictRequirementsMet()
    {
        var policy = new StrictProfileTripValidationPolicy();
        var order = new AssignmentOrder(2, 2, "RL", "RL-COMP2-003", "SENCILLO", "Veracruz", "Puebla");
        order.AssignResources(unitId: 10, primaryDriverId: 20, trailer1Number: "R-501");
        order.SetTracking("CP-9988", "TIMBRADO_OK", "PENDIENTE");

        var result = policy.ValidateTripDispatch(order);

        result.IsSuccess.Should().BeTrue();
    }

    [Fact]
    public async Task ServiceDispatchAsync_ProvesZeroBlastRadiusBetweenTenants()
    {
        var dbName = "Strategy_ZeroBlastRadius_" + Guid.NewGuid();
        var (context, tenant) = CreateTenantAwareContext(dbName);
        var service = new AssignmentOrderService(context, _policyProvider, NullLogger<AssignmentOrderService>.Instance);

        var orderCompany1 = new AssignmentOrder(1, 1, "OA", "OA-COMP1-TEST", "SENCILLO", "Origen1", "Destino1");
        orderCompany1.AssignResources(unitId: 1, primaryDriverId: 2);
        orderCompany1.SetSchedule(DateTime.UtcNow.AddHours(1), DateTime.UtcNow.AddHours(5));

        var orderCompany2 = new AssignmentOrder(2, 2, "RL", "RL-COMP2-TEST", "SENCILLO", "Origen2", "Destino2");
        orderCompany2.AssignResources(unitId: 1, primaryDriverId: 2);
        orderCompany2.SetSchedule(DateTime.UtcNow.AddHours(1), DateTime.UtcNow.AddHours(5));

        context.AssignmentOrders.AddRange(orderCompany1, orderCompany2);
        await context.SaveChangesAsync();

        tenant.SetTenant(1, "DESPACHADOR_C1");
        var resultCompany1 = await service.DispatchAsync(orderCompany1.Id, "DESPACHADOR_C1");

        tenant.SetTenant(2, "DESPACHADOR_C2");
        var resultCompany2 = await service.DispatchAsync(orderCompany2.Id, "DESPACHADOR_C2");

        resultCompany1.IsSuccess.Should().BeTrue("la política de Empresa 1 no exige remolque ni CP timbrado");
        resultCompany2.IsFailure.Should().BeTrue("la política especializada de Empresa 2 bloquea el despacho");
        resultCompany2.ErrorCode.Should().Be("POL_COMP2_TRAILER_REQUIRED");

        tenant.SetTenant(0);
        var updatedOrder1 = await context.AssignmentOrders.FindAsync(orderCompany1.Id);
        var updatedOrder2 = await context.AssignmentOrders.FindAsync(orderCompany2.Id);

        updatedOrder1!.Status.Should().Be("EN_RUTA");
        updatedOrder2!.Status.Should().Be("PROGRAMADO", "la orden de Empresa 2 no avanzó debido a la regla específica");
    }
}
