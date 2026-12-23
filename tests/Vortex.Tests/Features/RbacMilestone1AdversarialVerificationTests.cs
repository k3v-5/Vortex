using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Vortex.Domain.Entities;
using Vortex.Infrastructure.Data;
using Xunit;

namespace Vortex.Tests.Features;

public class RbacMilestone1AdversarialVerificationTests
{
    private static bool VerifyPbkdf2(string password, string storedHash)
    {
        if (string.IsNullOrWhiteSpace(storedHash)) return false;
        var parts = storedHash.Split(':');
        if (parts.Length != 3) return false;
        if (!int.TryParse(parts[1], out int iterations)) return false;

        byte[] salt = Convert.FromBase64String(parts[0]);
        byte[] expectedHash = Convert.FromBase64String(parts[2]);

        byte[] actualHash = Rfc2898DeriveBytes.Pbkdf2(
            Encoding.UTF8.GetBytes(password),
            salt,
            iterations,
            HashAlgorithmName.SHA256,
            expectedHash.Length);

        return CryptographicOperations.FixedTimeEquals(actualHash, expectedHash);
    }

    private static VortexDbContext CreateInMemoryDbContext()
    {
        var options = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase(databaseName: $"AdversarialRbacTestDb_{Guid.NewGuid()}")
            .Options;

        return new VortexDbContext(options);
    }

    [Fact]
    public async Task VorTestUsers_AllHaveValidPbkdf2Hashes_VerifiableWithDevPassword()
    {
        // Arrange
        using var context = CreateInMemoryDbContext();
        var seeder = new DataSeederService(context);
        await seeder.SeedAsync();

        var users = await context.SystemUsers.ToListAsync();
        users.Should().NotBeEmpty("system users must be seeded");
        users.Should().HaveCount(11, "there are 11 seeded users (1 admin + 9 specialists + 1 qa.tester)");

        // Act & Assert
        const string expectedDevPassword = "VortexDev2026!";
        var invalidPasswords = new[] { "WrongPassword123!", "vortexdev2026!", "123456", "VortexDev2026", "", "   " };

        // Cryptographic integrity check: All 11 users must have unique salts and distinct hashes (NIST SP 800-132)
        var salts = users.Select(u => u.PasswordHash.Split(':')[0]).Distinct().ToList();
        salts.Should().HaveCount(11, "each seeded user must receive a unique, cryptographically random 16-byte salt (NIST SP 800-132)");

        var distinctHashes = users.Select(u => u.PasswordHash).Distinct().ToList();
        distinctHashes.Should().HaveCount(11, "each seeded user must have a distinct password hash");

        foreach (var user in users)
        {
            user.PasswordHash.Should().NotBeNullOrWhiteSpace($"user {user.Username} must have a password hash");
            
            // PBKDF2 Format: {salt}:{iterations}:{hash}
            var parts = user.PasswordHash.Split(':');
            parts.Should().HaveCount(3, $"password hash for {user.Username} must follow salt:iterations:hash format");
            parts[1].Should().Be("350000", "iterations must match NIST standard 350,000");

            // Verify with correct password
            bool verified = VerifyPbkdf2(expectedDevPassword, user.PasswordHash);
            verified.Should().BeTrue($"user {user.Username} hash must verify successfully with {expectedDevPassword}");

            // Adversarial check: all invalid passwords must be rejected
            foreach (var wrongPwd in invalidPasswords)
            {
                bool wrongVerified = VerifyPbkdf2(wrongPwd, user.PasswordHash);
                wrongVerified.Should().BeFalse($"user {user.Username} must reject invalid password '{wrongPwd}'");
            }
        }
    }

    [Fact]
    public async Task SeedCoreAsync_DoesNotCreateSystemUsers_ProductionSafe()
    {
        // Arrange
        using var context = CreateInMemoryDbContext();
        var emptyConfig = new Microsoft.Extensions.Configuration.ConfigurationBuilder().Build();
        var seeder = new DataSeederService(context, configuration: emptyConfig);

        // Act
        await seeder.SeedCoreAsync();

        // Assert
        (await context.SystemUsers.CountAsync()).Should().Be(0,
            "core seeding must not create demo/system users in production");
    }

    [Fact]
    public async Task DataSeederService_WhenSeedDefaultPasswordMissing_ThrowsInvalidOperationException()
    {
        // Arrange
        using var context = CreateInMemoryDbContext();
        var emptyConfig = new Microsoft.Extensions.Configuration.ConfigurationBuilder().Build();
        var seeder = new DataSeederService(context, configuration: emptyConfig);

        // Act
        var act = async () => await seeder.SeedAsync();

        // Assert
        await act.Should().ThrowAsync<InvalidOperationException>()
            .WithMessage("*Seed:DefaultPassword*");
    }

    [Fact]
    public async Task QaTester_StrictlyEnforcesDecisionD8_CannotDeleteOnAnyNode_AndHasExplicitDenyOverride()
    {
        // Arrange
        using var context = CreateInMemoryDbContext();
        var seeder = new DataSeederService(context);
        await seeder.SeedAsync();

        // 1. Check qa.tester identity
        var qaUser = await context.SystemUsers.FirstOrDefaultAsync(u => u.Username == "qa.tester");
        qaUser.Should().NotBeNull("qa.tester must exist in SystemUsers");
        qaUser!.IsSuperAdmin.Should().BeFalse("per Decision D8, qa.tester must NOT be SuperAdmin so delete checks cannot be bypassed");

        // 2. Check Role Assignment
        var roleAssignment = await context.UserRoleAssignments.FirstOrDefaultAsync(ura => ura.UserId == qaUser.Id);
        roleAssignment.Should().NotBeNull("qa.tester must have a role assigned");
        roleAssignment!.RoleId.Should().Be(11, "qa.tester must be assigned to Role 11 (QA_EVALUATOR)");

        // 3. Check Role Menu Permissions: Role 11 has all 223 nodes, but CanDelete is strictly false
        var rolePermissions = await context.RoleMenuPermissions.Where(rmp => rmp.RoleId == 11).ToListAsync();
        rolePermissions.Should().HaveCount(223, "Role 11 must cover all 223 menu navigation nodes");
        rolePermissions.Should().OnlyContain(p => p.CanDelete == false, "Role 11 must NOT grant CanDelete on any node");
        rolePermissions.Should().OnlyContain(p => p.CanView && p.CanCreate && p.CanUpdate && p.CanExport && p.CanExecute,
            "Role 11 must grant all other 5 permissions across all nodes");

        // 4. Check Explicit Deny Override in UserPermissionOverrides
        var overrides = await context.UserPermissionOverrides.Where(o => o.UserId == qaUser.Id).ToListAsync();
        overrides.Should().NotBeEmpty("qa.tester must have an explicit user permission override");

        var deleteOverride = overrides.FirstOrDefault(o => o.Permission == Permissions.Delete);
        deleteOverride.Should().NotBeNull("an explicit Delete override must be seeded for qa.tester");
        deleteOverride!.IsGranted.Should().BeFalse("Delete override must explicitly deny Delete");
        deleteOverride.MenuNodeId.Should().BeNull("Delete override must be global (MenuNodeId == null) across all screens");

        // 5. Check Multi-Company Access (Companies 1, 2, and 3)
        var companyAccess = await context.UserCompanyAccesses.Where(uca => uca.UserId == qaUser.Id).Select(uca => uca.CompanyId).ToListAsync();
        companyAccess.Should().Contain(new[] { 1, 2, 3 }, "qa.tester must have access to Companies 1, 2, and 3");
    }

    [Fact]
    public async Task ProgramCs_All211MapGroupRoutePrefixes_ExistInApiRoutePermissionMap_AndMapToValidNodes()
    {
        // Arrange
        // Locate Program.cs
        string[] candidatePaths = {
            Path.Combine(AppContext.BaseDirectory, "../../../../../src/Vortex.Api/Program.cs"),
            Path.Combine(Directory.GetCurrentDirectory(), "src/Vortex.Api/Program.cs"),
            Path.Combine(Directory.GetCurrentDirectory(), "../../src/Vortex.Api/Program.cs"),
            "/home/rtk/Documents/Dev/TWO/src/Vortex.Api/Program.cs"
        };

        string? programCsPath = candidatePaths.FirstOrDefault(File.Exists);
        programCsPath.Should().NotBeNull("Program.cs must be located for route extraction");

        var apiDir = Path.GetDirectoryName(programCsPath!)!;
        var csFiles = Directory.GetFiles(apiDir, "*.cs", SearchOption.AllDirectories);
        var allApiContent = string.Join("\n", await Task.WhenAll(csFiles.Select(f => File.ReadAllTextAsync(f))));
        var matches = Regex.Matches(allApiContent, @"MapGroup\s*\(\s*""([^""]+)""\s*\)");
        matches.Count.Should().Be(214, "Vortex.Api must declare exactly 214 MapGroup route calls across its modular endpoint files");

        var programRoutes = matches.Select(m => m.Groups[1].Value).Distinct().ToList();
        programRoutes.Should().HaveCount(206, "there are exactly 206 distinct route prefixes across the 214 MapGroup calls");

        // Seed DB
        using var context = CreateInMemoryDbContext();
        var seeder = new DataSeederService(context);
        await seeder.SeedAsync();

        var seededRoutes = await context.ApiRoutePermissionMaps.ToListAsync();
        seededRoutes.Should().HaveCount(206, "exactly 206 route prefixes must be seeded");

        var validNodeIds = (await context.MenuNavigationNodes.Select(n => n.Id).ToListAsync()).ToHashSet();
        validNodeIds.Should().HaveCount(223, "there are 223 valid menu navigation nodes in the system");

        // Act & Assert: Every single MapGroup call in Program.cs must be mapped
        var seededRoutePrefixDict = seededRoutes.ToDictionary(r => r.RoutePrefix, r => r.MenuNodeId);

        var missingRoutes = new List<string>();
        var danglingNodeRoutes = new List<(string Route, int NodeId)>();

        foreach (Match match in matches)
        {
            var route = match.Groups[1].Value;
            if (!seededRoutePrefixDict.TryGetValue(route, out int mappedNodeId))
            {
                missingRoutes.Add(route);
            }
            else if (!validNodeIds.Contains(mappedNodeId))
            {
                danglingNodeRoutes.Add((route, mappedNodeId));
            }
        }

        missingRoutes.Should().BeEmpty("all 212 MapGroup route calls must exist in ApiRoutePermissionMaps");
        danglingNodeRoutes.Should().BeEmpty("all seeded ApiRoutePermissionMaps must point to a valid MenuNavigationNode");
    }
}
