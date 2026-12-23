using System;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Vortex.Domain.Entities;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Tenancy;
using Xunit;

namespace Vortex.Tests.Auth;

public class CurrentUserContextTests
{
    private VortexDbContext CreateInMemoryDbContext()
    {
        var options = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;
        return new VortexDbContext(options);
    }

    [Fact]
    public void SetUser_ResolvesClaimsAndSynchronizesTenantContext()
    {
        using var dbContext = CreateInMemoryDbContext();
        var tenantContext = new TenantContext();
        var userContext = new CurrentUserContext(dbContext, tenantContext);

        userContext.IsAuthenticated.Should().BeFalse();
        userContext.UserId.Should().BeNull();

        userContext.SetUser(
            userId: 42,
            username: "operator.vortex",
            companyId: 3,
            isSuperAdmin: false,
            roles: new[] { "FLEET_OPERATOR", "FLEET_VIEWER" });

        userContext.IsAuthenticated.Should().BeTrue();
        userContext.UserId.Should().Be(42);
        userContext.Username.Should().Be("operator.vortex");
        userContext.CompanyId.Should().Be(3);
        userContext.IsSuperAdmin.Should().BeFalse();
        userContext.Roles.Should().Contain("FLEET_OPERATOR");
        userContext.Roles.Should().Contain("FLEET_VIEWER");

        tenantContext.CurrentCompanyId.Should().Be(3);
        tenantContext.CurrentUser.Should().Be("operator.vortex");
    }

    [Fact]
    public async Task HasCompanyAccessAsync_WhenSuperAdmin_ReturnsTrueForAnyCompany()
    {
        using var dbContext = CreateInMemoryDbContext();
        var tenantContext = new TenantContext();
        var userContext = new CurrentUserContext(dbContext, tenantContext);

        userContext.SetUser(
            userId: 1,
            username: "admin.super",
            companyId: 1,
            isSuperAdmin: true,
            roles: new[] { "SUPER_ADMIN" });

        bool hasAccessToCompany99 = await userContext.HasCompanyAccessAsync(99);
        hasAccessToCompany99.Should().BeTrue();
    }

    [Fact]
    public async Task HasCompanyAccessAsync_WhenRegularUserHasAccess_ReturnsTrue()
    {
        using var dbContext = CreateInMemoryDbContext();
        dbContext.UserCompanyAccesses.Add(new UserCompanyAccess(1, 10, 3, isActive: true));
        await dbContext.SaveChangesAsync();

        var tenantContext = new TenantContext();
        var userContext = new CurrentUserContext(dbContext, tenantContext);

        userContext.SetUser(
            userId: 10,
            username: "regular.user",
            companyId: 3,
            isSuperAdmin: false,
            roles: new[] { "FLEET_OPERATOR" });

        bool hasAccess = await userContext.HasCompanyAccessAsync(3);
        hasAccess.Should().BeTrue();
    }

    [Fact]
    public async Task HasCompanyAccessAsync_WhenRegularUserLacksAccess_ReturnsFalse()
    {
        using var dbContext = CreateInMemoryDbContext();
        dbContext.UserCompanyAccesses.Add(new UserCompanyAccess(1, 10, 3, isActive: true));
        await dbContext.SaveChangesAsync();

        var tenantContext = new TenantContext();
        var userContext = new CurrentUserContext(dbContext, tenantContext);

        userContext.SetUser(
            userId: 10,
            username: "regular.user",
            companyId: 3,
            isSuperAdmin: false,
            roles: new[] { "FLEET_OPERATOR" });

        // User 10 only has access to company 3, NOT company 1
        bool hasAccessToForeignCompany = await userContext.HasCompanyAccessAsync(1);
        hasAccessToForeignCompany.Should().BeFalse();
    }

    [Fact]
    public async Task HasCompanyAccessAsync_WhenUnauthenticated_ReturnsFalse()
    {
        using var dbContext = CreateInMemoryDbContext();
        var tenantContext = new TenantContext();
        var userContext = new CurrentUserContext(dbContext, tenantContext);

        bool hasAccess = await userContext.HasCompanyAccessAsync(1);
        hasAccess.Should().BeFalse();
    }
}
