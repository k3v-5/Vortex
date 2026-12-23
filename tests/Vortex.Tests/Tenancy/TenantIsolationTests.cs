using Vortex.Application.Tenancy;
using Vortex.Domain.Entities;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Tenancy;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace Vortex.Tests.Tenancy;

public class TenantIsolationTests
{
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
    public async Task GlobalQueryFilter_WhenCompany1Active_HidesCompany2OrdersCompletely()
    {

        var dbName = "Isolation_Company1Filter_" + Guid.NewGuid();
        var (context, tenant) = CreateTenantAwareContext(dbName);

        var orderComp1 = new AssignmentOrder(1, 1, "OA", "OA-C1-001", "SENCILLO", "Monterrey", "Saltillo");
        var orderComp2 = new AssignmentOrder(2, 2, "RL", "RL-C2-001", "SENCILLO", "Veracruz", "Puebla");

        context.AssignmentOrders.AddRange(orderComp1, orderComp2);
        await context.SaveChangesAsync();

        tenant.SetTenant(1, "USER_COMP1");
        var visibleOrdersToComp1 = await context.AssignmentOrders.ToListAsync();

        visibleOrdersToComp1.Should().HaveCount(1);
        visibleOrdersToComp1.Single().Folio.Should().Be("OA-C1-001");
        visibleOrdersToComp1.Single().CompanyId.Should().Be(1);
    }

    [Fact]
    public async Task GlobalQueryFilter_WhenCompany2Active_HidesCompany1OrdersCompletely()
    {

        var dbName = "Isolation_Company2Filter_" + Guid.NewGuid();
        var (context, tenant) = CreateTenantAwareContext(dbName);

        var orderComp1 = new AssignmentOrder(1, 1, "OA", "OA-C1-002", "SENCILLO", "Monterrey", "Saltillo");
        var orderComp2 = new AssignmentOrder(2, 2, "RL", "RL-C2-002", "SENCILLO", "Veracruz", "Puebla");

        context.AssignmentOrders.AddRange(orderComp1, orderComp2);
        await context.SaveChangesAsync();

        tenant.SetTenant(2, "USER_COMP2");
        var visibleOrdersToComp2 = await context.AssignmentOrders.ToListAsync();

        visibleOrdersToComp2.Should().HaveCount(1);
        visibleOrdersToComp2.Single().Folio.Should().Be("RL-C2-002");
        visibleOrdersToComp2.Single().CompanyId.Should().Be(2);
    }

    [Fact]
    public async Task GlobalQueryFilter_WhenQueryingDirectIdOfOtherTenant_ReturnsNull()
    {

        var dbName = "Isolation_DirectIdLeakPrevention_" + Guid.NewGuid();
        var (context, tenant) = CreateTenantAwareContext(dbName);

        var orderComp2 = new AssignmentOrder(99, 2, "RL", "RL-SECRET-99", "SENCILLO", "Veracruz", "Puebla");
        context.AssignmentOrders.Add(orderComp2);
        await context.SaveChangesAsync();

        tenant.SetTenant(1, "ATTACKER_COMP1");
        var foundOrder = await context.AssignmentOrders.FirstOrDefaultAsync(o => o.Id == 99);

        foundOrder.Should().BeNull("el Global Query Filter debe bloquear accesos cruzados a nivel de ORM");
    }

    [Fact]
    public async Task IgnoreQueryFilters_AllowsCrossTenantAdministrativeQueries()
    {

        var dbName = "Isolation_AdminBypass_" + Guid.NewGuid();
        var (context, tenant) = CreateTenantAwareContext(dbName);

        var orderComp1 = new AssignmentOrder(1, 1, "OA", "OA-C1-ALL", "SENCILLO", "Origen1", "Destino1");
        var orderComp2 = new AssignmentOrder(2, 2, "RL", "RL-C2-ALL", "SENCILLO", "Origen2", "Destino2");

        context.AssignmentOrders.AddRange(orderComp1, orderComp2);
        await context.SaveChangesAsync();

        tenant.SetTenant(1, "ADMIN");

        var allOrders = await context.AssignmentOrders.IgnoreQueryFilters().ToListAsync();

        allOrders.Should().HaveCount(2);
    }
}
