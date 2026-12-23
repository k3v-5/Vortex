using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;
using Moq;
using Vortex.Application.Features.Authorization;
using Vortex.Application.Features.Identity.DTOs;
using Vortex.Domain.Entities;
using Vortex.Infrastructure.Authorization;
using Vortex.Infrastructure.Data;
using Xunit;

namespace Vortex.Tests.Authorization;

public class PermissionServiceTests
{
    private readonly IMemoryCache _cache;
    private readonly Mock<ILogger<PermissionService>> _loggerMock;

    public PermissionServiceTests()
    {
        _cache = new MemoryCache(new MemoryCacheOptions());
        _loggerMock = new Mock<ILogger<PermissionService>>();
    }

    private static VortexDbContext CreateInMemoryDbContext()
    {
        var options = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase(databaseName: $"PermissionTestDb_{Guid.NewGuid()}")
            .Options;
        return new VortexDbContext(options);
    }

    private static void SeedBaseNodes(VortexDbContext context)
    {
        context.MenuNavigationNodes.AddRange(
            new MenuNavigationNode(111, "BRW_ORDEN_ASIGNACION", 110, "Assignment Orders", "Órdenes de Asignación", "Truck", "Fleet.AssignmentOrderBrowser", "/fleet/assignment-orders", 1, "Fleet"),
            new MenuNavigationNode(121, "BRW_UNIDADES", 120, "Units", "Unidades", "Truck", "Fleet.UnitBrowser", "/fleet/units", 2, "Fleet"),
            new MenuNavigationNode(211, "BRW_ORDEN_SERVICIO", 210, "Work Orders", "Órdenes de Servicio", "Wrench", "Workshop.WorkOrderBrowser", "/workshop/work-orders", 1, "Workshop")
        );
        context.Companies.AddRange(
            new Company(1, "Company 1", "Empresa 1", "EMP000000001"),
            new Company(2, "Company 2", "Empresa 2", "EMP000000002")
        );
        context.SaveChanges();
    }

    [Fact]
    public async Task SuperAdmin_ReceivesAllPermissions_AcrossAllScreensAndNodes()
    {
        using var context = CreateInMemoryDbContext();
        SeedBaseNodes(context);

        var superAdmin = new SystemUser(1, "admin.user", "admin@vortex.mx", "Admin", "hash", 1, isSuperAdmin: true);
        context.SystemUsers.Add(superAdmin);
        await context.SaveChangesAsync();

        var service = new PermissionService(context, _cache, _loggerMock.Object);

        // Act
        var result = await service.GetUserPermissionsAsync(1, 1);

        // Assert
        result.IsSuccess.Should().BeTrue();
        var matrix = result.Value;
        matrix.IsSuperAdmin.Should().BeTrue();
        matrix.Screens.Should().ContainKey("Fleet.AssignmentOrderBrowser");

        var screen = matrix.Screens["Fleet.AssignmentOrderBrowser"];
        screen.CanView.Should().BeTrue();
        screen.CanCreate.Should().BeTrue();
        screen.CanUpdate.Should().BeTrue();
        screen.CanDelete.Should().BeTrue();
        screen.CanExport.Should().BeTrue();
        screen.CanExecute.Should().BeTrue();

        var hasPerm = await service.HasPermissionAsync(1, 1, "Fleet.AssignmentOrderBrowser", Permissions.Delete);
        hasPerm.IsSuccess.Should().BeTrue();
        hasPerm.Value.Should().BeTrue();
    }

    [Fact]
    public async Task RolePermissions_AggregateCorrectly_AcrossMultipleRoles()
    {
        using var context = CreateInMemoryDbContext();
        SeedBaseNodes(context);

        var user = new SystemUser(2, "fleet.user", "fleet@vortex.mx", "Fleet User", "hash", 1, isSuperAdmin: false);
        context.SystemUsers.Add(user);
        context.UserCompanyAccesses.Add(new UserCompanyAccess(1, 2, 1, isActive: true));

        // Role 1: CanView, CanExport on node 111
        context.RoleMenuPermissions.Add(new RoleMenuPermission(1, 10, 111, canView: true, canCreate: false, canUpdate: false, canDelete: false, canExport: true, canExecute: false));
        // Role 2: CanCreate, CanUpdate on node 111
        context.RoleMenuPermissions.Add(new RoleMenuPermission(2, 20, 111, canView: false, canCreate: true, canUpdate: true, canDelete: false, canExport: false, canExecute: false));

        context.UserRoleAssignments.AddRange(
            new UserRoleAssignment(1, 2, 10, 1),
            new UserRoleAssignment(2, 2, 20, 1)
        );
        await context.SaveChangesAsync();

        var service = new PermissionService(context, _cache, _loggerMock.Object);

        // Act
        var result = await service.GetUserPermissionsAsync(2, 1);

        // Assert
        result.IsSuccess.Should().BeTrue();
        var screen = result.Value.Screens["Fleet.AssignmentOrderBrowser"];
        screen.CanView.Should().BeTrue("Role 10 grants View");
        screen.CanExport.Should().BeTrue("Role 10 grants Export");
        screen.CanCreate.Should().BeTrue("Role 20 grants Create");
        screen.CanUpdate.Should().BeTrue("Role 20 grants Update");
        screen.CanDelete.Should().BeFalse("Neither role grants Delete");
        screen.CanExecute.Should().BeFalse("Neither role grants Execute");
    }

    [Fact]
    public async Task UserGrantOverride_AddsPermissionNotGrantedByRole()
    {
        using var context = CreateInMemoryDbContext();
        SeedBaseNodes(context);

        var user = new SystemUser(3, "test.user", "test@vortex.mx", "Test User", "hash", 1, isSuperAdmin: false);
        context.SystemUsers.Add(user);
        context.UserCompanyAccesses.Add(new UserCompanyAccess(1, 3, 1, isActive: true));

        // Role grants only View
        context.RoleMenuPermissions.Add(new RoleMenuPermission(1, 10, 111, canView: true, canCreate: false, canUpdate: false, canDelete: false, canExport: false, canExecute: false));
        context.UserRoleAssignments.Add(new UserRoleAssignment(1, 3, 10, 1));

        // Grant override adds Export on node 111
        context.UserPermissionOverrides.Add(new UserPermissionOverride(1, 3, 1, 111, Permissions.Export, isGranted: true));
        await context.SaveChangesAsync();

        var service = new PermissionService(context, _cache, _loggerMock.Object);

        // Act
        var result = await service.GetUserPermissionsAsync(3, 1);

        // Assert
        result.IsSuccess.Should().BeTrue();
        var screen = result.Value.Screens["Fleet.AssignmentOrderBrowser"];
        screen.CanView.Should().BeTrue();
        screen.CanExport.Should().BeTrue("grant override added Export permission");
        screen.CanDelete.Should().BeFalse();
    }

    [Fact]
    public async Task UserDenyOverride_RevokesPermission_DenyWinsUnconditionally()
    {
        using var context = CreateInMemoryDbContext();
        SeedBaseNodes(context);

        var user = new SystemUser(4, "deny.user", "deny@vortex.mx", "Deny User", "hash", 1, isSuperAdmin: false);
        context.SystemUsers.Add(user);
        context.UserCompanyAccesses.Add(new UserCompanyAccess(1, 4, 1, isActive: true));

        // Role grants full permissions
        context.RoleMenuPermissions.Add(new RoleMenuPermission(1, 10, 111, canView: true, canCreate: true, canUpdate: true, canDelete: true, canExport: true, canExecute: true));
        context.UserRoleAssignments.Add(new UserRoleAssignment(1, 4, 10, 1));

        // User override explicitly denies Delete, and also has another granting override (to test Deny Wins)
        context.UserPermissionOverrides.AddRange(
            new UserPermissionOverride(1, 4, 1, 111, Permissions.Delete, isGranted: false),
            new UserPermissionOverride(2, 4, 1, 111, Permissions.Delete, isGranted: true)
        );
        await context.SaveChangesAsync();

        var service = new PermissionService(context, _cache, _loggerMock.Object);

        // Act
        var result = await service.GetUserPermissionsAsync(4, 1);

        // Assert
        result.IsSuccess.Should().BeTrue();
        var screen = result.Value.Screens["Fleet.AssignmentOrderBrowser"];
        screen.CanView.Should().BeTrue();
        screen.CanDelete.Should().BeFalse("Deny wins unconditionally when conflicting overrides exist");
    }

    [Fact]
    public async Task CompanyIsolation_PermissionsForCompany1_DoNotBleedIntoCompany2()
    {
        using var context = CreateInMemoryDbContext();
        SeedBaseNodes(context);

        var user = new SystemUser(5, "multi.user", "multi@vortex.mx", "Multi User", "hash", 1, isSuperAdmin: false);
        context.SystemUsers.Add(user);
        // User has access to Company 1 and Company 2
        context.UserCompanyAccesses.AddRange(
            new UserCompanyAccess(1, 5, 1, isActive: true),
            new UserCompanyAccess(2, 5, 2, isActive: true)
        );

        // Role assignment restricted strictly to Company 1
        context.RoleMenuPermissions.Add(new RoleMenuPermission(1, 10, 111, canView: true, canCreate: true, canUpdate: true, canDelete: true, canExport: true, canExecute: true));
        context.UserRoleAssignments.Add(new UserRoleAssignment(1, 5, 10, companyId: 1));
        await context.SaveChangesAsync();

        var service = new PermissionService(context, _cache, _loggerMock.Object);

        // Act 1: Check Company 1
        var comp1Result = await service.GetUserPermissionsAsync(5, 1);
        comp1Result.IsSuccess.Should().BeTrue();
        comp1Result.Value.Screens["Fleet.AssignmentOrderBrowser"].CanView.Should().BeTrue();

        // Act 2: Check Company 2 (User has company access, but no role in Company 2)
        var comp2Result = await service.GetUserPermissionsAsync(5, 2);
        comp2Result.IsSuccess.Should().BeTrue();
        comp2Result.Value.Screens["Fleet.AssignmentOrderBrowser"].CanView.Should().BeFalse("Role was assigned strictly to Company 1");
    }

    [Fact]
    public async Task QaTester_StrictlyEnforcesDecisionD8_AllPermissionsTrueExceptDeleteStrictlyFalse()
    {
        using var context = CreateInMemoryDbContext();
        SeedBaseNodes(context);

        var qaTester = new SystemUser(11, "qa.tester", "qa.tester@vortex.mx", "QA Tester", "hash", 1, isSuperAdmin: false);
        context.SystemUsers.Add(qaTester);
        context.UserCompanyAccesses.AddRange(
            new UserCompanyAccess(1, 11, 1, isActive: true),
            new UserCompanyAccess(2, 11, 2, isActive: true)
        );

        // Phase 0 DB-driven QA_EVALUATOR model: Role 11 grants 5 permissions with CanDelete=false,
        // reinforced by a global UserPermissionOverride denying Permissions.Delete (no hardcoded username bypass).
        context.RoleMenuPermissions.Add(new RoleMenuPermission(1, 11, 111, canView: true, canCreate: true, canUpdate: true, canDelete: false, canExport: true, canExecute: true));
        context.UserRoleAssignments.Add(new UserRoleAssignment(1, 11, 11, null));
        context.UserPermissionOverrides.Add(new UserPermissionOverride(1, 11, null, null, Permissions.Delete, isGranted: false));
        await context.SaveChangesAsync();

        var service = new PermissionService(context, _cache, _loggerMock.Object);

        // Act
        var result = await service.GetUserPermissionsAsync(11, 1);

        // Assert
        result.IsSuccess.Should().BeTrue();
        var matrix = result.Value;
        matrix.Screens.Should().ContainKey("Fleet.AssignmentOrderBrowser");
        var screen = matrix.Screens["Fleet.AssignmentOrderBrowser"];

        screen.CanView.Should().BeTrue("qa.tester has View");
        screen.CanCreate.Should().BeTrue("qa.tester has Create");
        screen.CanUpdate.Should().BeTrue("qa.tester has Update");
        screen.CanExport.Should().BeTrue("qa.tester has Export");
        screen.CanExecute.Should().BeTrue("qa.tester has Execute");
        screen.CanDelete.Should().BeFalse("Decision D8: qa.tester CANNOT delete on any node");

        // Independent check via HasPermissionAsync
        var canDelete = await service.HasPermissionAsync(11, 1, "Fleet.AssignmentOrderBrowser", Permissions.Delete);
        canDelete.IsSuccess.Should().BeTrue();
        canDelete.Value.Should().BeFalse();
    }

    [Fact]
    public async Task GetUserPermissions_WhenUserNotFoundOrInactive_ReturnsFailure()
    {
        using var context = CreateInMemoryDbContext();
        SeedBaseNodes(context);

        var inactiveUser = new SystemUser(6, "inactive.user", "inactive@vortex.mx", "Inactive", "hash", 1, isSuperAdmin: false, isActive: false);
        context.SystemUsers.Add(inactiveUser);
        await context.SaveChangesAsync();

        var service = new PermissionService(context, _cache, _loggerMock.Object);

        var notFoundResult = await service.GetUserPermissionsAsync(999, 1);
        notFoundResult.IsFailure.Should().BeTrue();
        notFoundResult.ErrorCode.Should().Be("AUTH_USER_NOT_FOUND");

        var inactiveResult = await service.GetUserPermissionsAsync(6, 1);
        inactiveResult.IsFailure.Should().BeTrue();
        inactiveResult.ErrorCode.Should().Be("AUTH_USER_NOT_FOUND");
    }

    [Fact]
    public async Task GetUserPermissions_WhenUserHasNoAccessToCompany_ReturnsCompanyAccessDenied()
    {
        using var context = CreateInMemoryDbContext();
        SeedBaseNodes(context);

        var user = new SystemUser(7, "noaccess.user", "noaccess@vortex.mx", "No Access", "hash", 1, isSuperAdmin: false);
        context.SystemUsers.Add(user);
        context.UserCompanyAccesses.Add(new UserCompanyAccess(1, 7, 1, isActive: true));
        await context.SaveChangesAsync();

        var service = new PermissionService(context, _cache, _loggerMock.Object);

        // User only has access to Company 1, attempts Company 2
        var result = await service.GetUserPermissionsAsync(7, 2);
        result.IsFailure.Should().BeTrue();
        result.ErrorCode.Should().Be("AUTH_COMPANY_ACCESS_DENIED");
    }

    [Fact]
    public async Task InvalidateUserCacheAsync_EvictsCachedMatrix()
    {
        using var context = CreateInMemoryDbContext();
        SeedBaseNodes(context);

        var user = new SystemUser(8, "cached.user", "cached@vortex.mx", "Cached", "hash", 1, isSuperAdmin: false);
        context.SystemUsers.Add(user);
        context.UserCompanyAccesses.Add(new UserCompanyAccess(1, 8, 1, isActive: true));
        context.RoleMenuPermissions.Add(new RoleMenuPermission(1, 10, 111, canView: true, canCreate: false, canUpdate: false, canDelete: false, canExport: false, canExecute: false));
        context.UserRoleAssignments.Add(new UserRoleAssignment(1, 8, 10, 1));
        await context.SaveChangesAsync();

        var service = new PermissionService(context, _cache, _loggerMock.Object);

        // 1. Initial evaluation
        var initial = await service.GetUserPermissionsAsync(8, 1);
        initial.Value.Screens["Fleet.AssignmentOrderBrowser"].CanCreate.Should().BeFalse();

        // 2. Add Create permission in database
        context.UserPermissionOverrides.Add(new UserPermissionOverride(1, 8, 1, 111, Permissions.Create, isGranted: true));
        await context.SaveChangesAsync();

        // Before invalidation, cache still returns false
        var stillCached = await service.GetUserPermissionsAsync(8, 1);
        stillCached.Value.Screens["Fleet.AssignmentOrderBrowser"].CanCreate.Should().BeFalse();

        // 3. Invalidate cache
        await service.InvalidateUserCacheAsync(8, 1);

        // 4. Re-evaluate returns updated permission
        var reevaluated = await service.GetUserPermissionsAsync(8, 1);
        reevaluated.Value.Screens["Fleet.AssignmentOrderBrowser"].CanCreate.Should().BeTrue();
    }
}
