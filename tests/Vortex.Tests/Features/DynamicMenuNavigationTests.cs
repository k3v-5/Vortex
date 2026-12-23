using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Features.Navigation;
using Vortex.Domain.Entities;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;
using Xunit;

namespace Vortex.Tests.Features;

public class DynamicMenuNavigationTests
{
    private VortexDbContext CreateInMemoryDbContext()
    {
        var options = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        return new VortexDbContext(options);
    }

    [Fact]
    public async Task GetUserMenuAsync_ForSuperAdmin_ReturnsAllNineCanonicalModules()
    {
        // Arrange
        using var context = CreateInMemoryDbContext();
        var seeder = new DataSeederService(context, Microsoft.Extensions.Logging.Abstractions.NullLogger<DataSeederService>.Instance);
        await seeder.SeedAsync();

        var service = new DynamicMenuNavigationService(context);

        // Act - Super Admin (User 1: admin)
        var menu = await service.GetUserMenuAsync(userId: 1, companyId: 3, language: "en");

        // Assert
        menu.Should().NotBeNull();
        menu.Should().HaveCount(9, "there are 9 canonical primary modules in the hierarchy");

        var fleetModule = menu.FirstOrDefault(m => m.Code == "MOD_FLEET");
        fleetModule.Should().NotBeNull();
        fleetModule!.Title.Should().Be("Fleet Operations");
        fleetModule.Children.Should().NotBeEmpty();

        var activeDispatchSub = fleetModule.Children.FirstOrDefault(s => s.Code == "SUB_FLEET_DISPATCH");
        activeDispatchSub.Should().NotBeNull();
        activeDispatchSub!.Title.Should().Be("Active Dispatch & Trips");
        activeDispatchSub.Children.Should().Contain(s => s.CanonicalScreenKey == "Fleet.AssignmentOrderBrowser");
    }

    [Fact]
    public async Task GetUserMenuAsync_InSpanish_ReturnsSpanishTitles()
    {
        // Arrange
        using var context = CreateInMemoryDbContext();
        var seeder = new DataSeederService(context, Microsoft.Extensions.Logging.Abstractions.NullLogger<DataSeederService>.Instance);
        await seeder.SeedAsync();

        var service = new DynamicMenuNavigationService(context);

        // Act - Language "es"
        var menu = await service.GetUserMenuAsync(userId: 1, companyId: 3, language: "es");

        // Assert
        var fleetModule = menu.FirstOrDefault(m => m.Code == "MOD_FLEET");
        fleetModule.Should().NotBeNull();
        fleetModule!.Title.Should().Be("Operaciones de Flota");

        var activeDispatchSub = fleetModule.Children.FirstOrDefault(s => s.Code == "SUB_FLEET_DISPATCH");
        activeDispatchSub.Should().NotBeNull();
        activeDispatchSub!.Title.Should().Be("Despacho Activo & Viajes");

        var assignmentScreen = activeDispatchSub.Children.FirstOrDefault(s => s.CanonicalScreenKey == "Fleet.AssignmentOrderBrowser");
        assignmentScreen.Should().NotBeNull();
        assignmentScreen!.Title.Should().Be("Órdenes de Asignación");
    }

    [Fact]
    public async Task GetUserMenuAsync_ForSpecializedOperator_FiltersOnlyPermittedModule()
    {
        // Arrange
        using var context = CreateInMemoryDbContext();
        var seeder = new DataSeederService(context, Microsoft.Extensions.Logging.Abstractions.NullLogger<DataSeederService>.Instance);
        await seeder.SeedAsync();

        var service = new DynamicMenuNavigationService(context);

        // Act - Fleet Manager (User 2: trafico)
        var fleetUserMenu = await service.GetUserMenuAsync(userId: 2, companyId: 3, language: "en");

        // Assert
        fleetUserMenu.Should().NotBeNull();
        fleetUserMenu.Should().HaveCount(1, "fleet operator only has permissions for Fleet Operations");
        fleetUserMenu[0].Code.Should().Be("MOD_FLEET");
        fleetUserMenu.Should().NotContain(m => m.Code == "MOD_BILLING");
        fleetUserMenu.Should().NotContain(m => m.Code == "MOD_PAYROLL");
    }

    [Fact]
    public async Task GetUserContextAsync_ForUniversalQaTester_ReturnsAllCompaniesForSwitcher()
    {
        // Arrange
        using var context = CreateInMemoryDbContext();
        var seeder = new DataSeederService(context, Microsoft.Extensions.Logging.Abstractions.NullLogger<DataSeederService>.Instance);
        await seeder.SeedAsync();

        var service = new DynamicMenuNavigationService(context);

        // Act - QA Universal Tester (User 11: qa.tester)
        var contextDto = await service.GetUserContextAsync(userId: 11, currentCompanyId: 3);

        // Assert
        contextDto.Should().NotBeNull();
        contextDto.Username.Should().Be("qa.tester");
        // Per Decision D8, qa.tester is not SuperAdmin so Delete permission is never bypassed
        contextDto.IsSuperAdmin.Should().BeFalse();
        contextDto.AccessibleCompanies.Should().NotBeEmpty();
        const int expectedTargetCompany = 3;
        contextDto.AccessibleCompanies.Should().Contain(c => c.CompanyId == expectedTargetCompany && c.TradeName == "VTX-NOR");
    }

    [Fact]
    public async Task GetUserMenuAsync_HidesScreensAndEmptyModules_WhenUserOverrideDeniesView()
    {
        using var context = CreateInMemoryDbContext();
        var seeder = new DataSeederService(context, Microsoft.Extensions.Logging.Abstractions.NullLogger<DataSeederService>.Instance);
        await seeder.SeedAsync();

        // Revoke View permission on Fleet.TripLogisticsBrowser (MenuNodeId = 112) for userId 2 (trafico)
        context.UserPermissionOverrides.Add(new UserPermissionOverride(
            id: 900,
            userId: 2,
            companyId: null,
            menuNodeId: 112,
            permission: Permissions.View,
            isGranted: false));
        await context.SaveChangesAsync();

        var service = new DynamicMenuNavigationService(context);
        var menu = await service.GetUserMenuAsync(userId: 2, companyId: 3, language: "es");

        var fleetScreens = menu
            .SelectMany(m => m.Children)
            .SelectMany(s => s.Children)
            .ToList();

        fleetScreens.Should().Contain(s => s.CanonicalScreenKey == "Fleet.AssignmentOrderBrowser");
        fleetScreens.Should().NotContain(s => s.CanonicalScreenKey == "Fleet.TripLogisticsBrowser");
    }
}
