using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Vortex.Application.Features.Authorization;
using Vortex.Application.Features.Authorization.DTOs;
using Vortex.Domain.Entities;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Identity;
using Vortex.Infrastructure.Services;
using Xunit;

namespace Vortex.Tests.Features;

public class RbacAdministrationServiceTests
{
    private static VortexDbContext CreateInMemoryDbContext()
    {
        var options = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase(databaseName: $"RbacAdminServiceTestDb_{Guid.NewGuid()}")
            .Options;
        return new VortexDbContext(options);
    }

    private static (VortexDbContext Context, RbacAdministrationService Service) CreateTestHarness()
    {
        var context = CreateInMemoryDbContext();
        var passwordHasher = new Pbkdf2PasswordHasher();
        var seeder = new DataSeederService(context);
        seeder.SeedAsync().GetAwaiter().GetResult();
        var permissionServiceMock = new Mock<IPermissionService>();
        var rbacLogger = NullLogger<RbacAdministrationService>.Instance;
        var service = new RbacAdministrationService(context, passwordHasher, permissionServiceMock.Object, rbacLogger);
        return (context, service);
    }

    [Fact]
    public async Task GetUsersAsync_ReturnsSeededUsers_WithCompanyAndRoleCounts()
    {
        var (context, service) = CreateTestHarness();
        using (context)
        {
            var result = await service.GetUsersAsync();

            result.IsSuccess.Should().BeTrue();
            result.Value.Should().NotBeNull();
            result.Value.Count.Should().Be(11, "11 seeded users exist in DataSeederService");

            var adminUser = result.Value.FirstOrDefault(u => u.Username == "admin");
            adminUser.Should().NotBeNull();
            adminUser!.IsSuperAdmin.Should().BeTrue();
            adminUser.AssignedCompanyIds.Should().Contain(3);

            var qaUser = result.Value.FirstOrDefault(u => u.Username == "qa.tester");
            qaUser.Should().NotBeNull();
            qaUser!.AssignedCompanyIds.Should().Contain(new[] { 1, 2, 3 });
        }
    }

    [Fact]
    public async Task GetUsersAsync_WithCompanyFilter_ReturnsOnlyAssignedUsers()
    {
        var (context, service) = CreateTestHarness();
        using (context)
        {
            var result = await service.GetUsersAsync(companyId: 3);

            result.IsSuccess.Should().BeTrue();
            result.Value.Should().NotBeNull();
            result.Value.Should().NotBeEmpty();
            result.Value.Should().OnlyContain(u => u.AssignedCompanyIds.Count > 0);
        }
    }

    [Fact]
    public async Task GetUserByIdAsync_WhenUserExists_ReturnsFullDetail()
    {
        var (context, service) = CreateTestHarness();
        using (context)
        {
            var admin = await context.SystemUsers.FirstAsync(u => u.Username == "admin");
            var result = await service.GetUserByIdAsync(admin.Id);

            result.IsSuccess.Should().BeTrue();
            result.Value.Should().NotBeNull();
            result.Value.Username.Should().Be("admin");
            result.Value.CompanyAccesses.Should().NotBeEmpty();
            const int targetBranchId = 3;
            result.Value.CompanyAccesses.Should().Contain(ca => ca.CompanyId == targetBranchId);
        }
    }

    [Fact]
    public async Task GetUserByIdAsync_WhenUserNotFound_ReturnsFailureResult()
    {
        var (context, service) = CreateTestHarness();
        using (context)
        {
            var result = await service.GetUserByIdAsync(99999);

            result.IsSuccess.Should().BeFalse();
            result.Error.Should().Contain("no encontrado");
        }
    }

    [Fact]
    public async Task CreateUserAsync_WithValidCommand_CreatesUserAndAssignsTenantAccess()
    {
        var (context, service) = CreateTestHarness();
        using (context)
        {
            var command = new CreateSystemUserCommand(
                Username: "new.officer",
                Email: "new.officer@vortex.internal",
                FullName: "Nuevo Oficial de Cumplimiento",
                Password: "VortexSecure2026!",
                DefaultCompanyId: 1,
                IsSuperAdmin: false,
                CompanyIds: new List<int> { 1, 2 },
                Roles: new List<UserRoleAssignmentInputDto> { new(1, 1) }
            );

            var result = await service.CreateUserAsync(command);

            result.IsSuccess.Should().BeTrue();
            result.Value.Should().NotBeNull();
            result.Value.Username.Should().Be("new.officer");
            result.Value.CompanyAccesses.Should().HaveCount(2);

            var dbUser = await context.SystemUsers.FirstOrDefaultAsync(u => u.Username == "new.officer");
            dbUser.Should().NotBeNull();
            dbUser!.PasswordHash.Should().Contain("350000", "must use standard NIST PBKDF2 hash");
        }
    }

    [Fact]
    public async Task CreateUserAsync_WhenUsernameAlreadyExists_ReturnsFailureResult()
    {
        var (context, service) = CreateTestHarness();
        using (context)
        {
            var command = new CreateSystemUserCommand(
                Username: "admin",
                Email: "duplicate@vortex.internal",
                FullName: "Duplicate Admin",
                Password: "Password123!",
                DefaultCompanyId: 1
            );

            var result = await service.CreateUserAsync(command);

            result.IsSuccess.Should().BeFalse();
            result.Error.Should().Contain("ya existe en el sistema");
        }
    }

    [Fact]
    public async Task UpdateUserAsync_UpdatesFieldsProperly()
    {
        var (context, service) = CreateTestHarness();
        using (context)
        {
            var user = await context.SystemUsers.FirstAsync(u => u.Username == "trafico");
            var updateCommand = new UpdateSystemUserCommand(
                Email: "operaciones.modificado@vortex.internal",
                FullName: "Operador Principal Modificado",
                DefaultCompanyId: 1,
                IsSuperAdmin: false,
                IsActive: true
            );

            var result = await service.UpdateUserAsync(user.Id, updateCommand);

            result.IsSuccess.Should().BeTrue();
            result.Value.FullName.Should().Be("Operador Principal Modificado");

            var updatedInDb = await context.SystemUsers.FindAsync(user.Id);
            updatedInDb!.FullName.Should().Be("Operador Principal Modificado");
        }
    }

    [Fact]
    public async Task DeleteUserAsync_WhenUserIsSuperAdmin_RejectsDeletionForSecurity()
    {
        var (context, service) = CreateTestHarness();
        using (context)
        {
            var admin = await context.SystemUsers.FirstAsync(u => u.Username == "admin");
            var result = await service.DeleteUserAsync(admin.Id);

            result.IsSuccess.Should().BeFalse();
            result.Error.Should().Contain("único Super Administrador");
        }
    }

    [Fact]
    public async Task DeleteUserAsync_WhenRegularUser_DeletesUserAndCascadesAssignments()
    {
        var (context, service) = CreateTestHarness();
        using (context)
        {
            var user = await context.SystemUsers.FirstAsync(u => u.Username == "taller");
            var userId = user.Id;

            var result = await service.DeleteUserAsync(userId);

            result.IsSuccess.Should().BeTrue();
            var dbUser = await context.SystemUsers.FindAsync(userId);
            dbUser!.IsDeleted.Should().BeTrue();
        }
    }

    [Fact]
    public async Task ResetUserPasswordAsync_UpdatesPasswordHashWithSalt()
    {
        var (context, service) = CreateTestHarness();
        using (context)
        {
            var user = await context.SystemUsers.FirstAsync(u => u.Username == "facturacion");
            var oldHash = user.PasswordHash;

            var result = await service.ResetUserPasswordAsync(user.Id, new AdminResetUserPasswordCommand("NewPasswordVortex2026!"));

            result.IsSuccess.Should().BeTrue();
            var refreshed = await context.SystemUsers.FindAsync(user.Id);
            refreshed!.PasswordHash.Should().NotBe(oldHash);
            refreshed.PasswordHash.Should().Contain("350000");
        }
    }

    [Fact]
    public async Task AssignUserCompaniesAsync_UpdatesCompanyAssociationsAtomically()
    {
        var (context, service) = CreateTestHarness();
        using (context)
        {
            var user = await context.SystemUsers.FirstAsync(u => u.Username == "nomina");
            var command = new AssignUserCompaniesCommand(new List<int> { 2, 3 });

            var result = await service.AssignUserCompaniesAsync(user.Id, command);

            result.IsSuccess.Should().BeTrue();
            var companies = await context.UserCompanyAccesses
                .Where(c => c.UserId == user.Id && c.IsActive && !c.IsDeleted)
                .Select(c => c.CompanyId)
                .ToListAsync();
            companies.Should().BeEquivalentTo(new[] { 2, 3 });
        }
    }

    [Fact]
    public async Task RolesAndPermissions_LifecycleOperations_WorkAccurately()
    {
        var (context, service) = CreateTestHarness();
        using (context)
        {
            // 1. GetRolesAsync
            var rolesResult = await service.GetRolesAsync();
            rolesResult.IsSuccess.Should().BeTrue();
            rolesResult.Value.Count.Should().BeGreaterThanOrEqualTo(11);

            // 2. CreateRoleAsync
            var createRoleCmd = new CreateSecurityRoleCommand(
                Code: "AUDITOR_EXTERNO",
                NameEn: "External ISO Auditor",
                NameEs: "Auditor Externo ISO",
                Description: "Rol para auditores externos con acceso de solo lectura"
            );
            var createRoleResult = await service.CreateRoleAsync(createRoleCmd);
            createRoleResult.IsSuccess.Should().BeTrue();
            var newRoleId = createRoleResult.Value.Id;

            // 3. GetRolePermissionsAsync
            var permsResult = await service.GetRolePermissionsAsync(newRoleId);
            permsResult.IsSuccess.Should().BeTrue();
            permsResult.Value.Count.Should().Be(223, "a new role is automatically initialized with all 223 navigation nodes");

            // 4. UpdateRolePermissionsAsync
            var updatePermsCmd = new UpdateRolePermissionsCommand(
                Permissions: new List<RolePermissionUpdateItemDto>
                {
                    new RolePermissionUpdateItemDto(
                        MenuNodeId: 100,
                        CompanyId: null,
                        CanView: true,
                        CanCreate: false,
                        CanUpdate: false,
                        CanDelete: false,
                        CanExport: true,
                        CanExecute: false
                    )
                }
            );
            var updateResult = await service.UpdateRolePermissionsAsync(newRoleId, updatePermsCmd);
            updateResult.IsSuccess.Should().BeTrue();

            var updatedInDb = await context.RoleMenuPermissions.FirstAsync(p => p.RoleId == newRoleId && p.MenuNodeId == 100);
            updatedInDb.CanView.Should().BeTrue();
            updatedInDb.CanCreate.Should().BeFalse();
            updatedInDb.CanExport.Should().BeTrue();

            // 5. GetNavigationNodesAsync
            var navResult = await service.GetNavigationNodesAsync();
            navResult.IsSuccess.Should().BeTrue();
            navResult.Value.Count.Should().BeGreaterThan(0);
        }
    }
}
