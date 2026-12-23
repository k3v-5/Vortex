using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Vortex.Application.Features.Authorization;
using Vortex.Application.Features.Identity.DTOs;
using Vortex.Application.Features.ScreenControl.DTOs;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;
using Vortex.Infrastructure.Services.ScreenControl;
using Vortex.Infrastructure.Storage;
using Xunit;

namespace Vortex.Tests.ScreenControl;

public class VisualGuideServiceTests
{
    private static readonly byte[] MinimalPngHeader =
    [
        0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A,
        0x00, 0x00, 0x00, 0x0D, 0x49, 0x48, 0x44, 0x52
    ];

    private static VortexDbContext CreateDbContext()
    {
        var options = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        return new VortexDbContext(options);
    }

    private static (ScreenControlService ControlSvc, VisualGuideService GuideSvc) CreateServices(
        VortexDbContext db,
        IPermissionService? permissionService = null)
    {
        var perm = permissionService ?? new Mock<IPermissionService>().Object;
        var cache = new MemoryCache(new MemoryCacheOptions());
        var storage = new InMemoryFileStorageService(NullLogger<InMemoryFileStorageService>.Instance);
        var control = new ScreenControlService(db, perm, cache);
        var guide = new VisualGuideService(db, perm, control, storage);
        return (control, guide);
    }

    [Fact]
    public async Task Seeder_ShouldPopulate201ApprovedBaselineVisualGuidesWithSteps()
    {
        await using var db = CreateDbContext();
        var seeder = new DataSeederService(db);
        await seeder.SeedCoreAsync();

        var (_, guideSvc) = CreateServices(db);
        var adminGuides = await guideSvc.ListGuidesForAdminAsync(companyId: 1, screenKey: null);

        adminGuides.IsSuccess.Should().BeTrue();
        adminGuides.Value.Should().HaveCount(201);
        adminGuides.Value.Should().OnlyContain(g =>
            g.ApprovalStatus == VisualGuideApprovalStatuses.Approved &&
            g.Steps.Count > 0 &&
            !string.IsNullOrWhiteSpace(g.AssetObjectKey));
    }

    [Fact]
    public async Task GetGuidesAndAsset_WhenUserLacksScreenPermission_ShouldReturnAuth403()
    {
        await using var db = CreateDbContext();
        var seeder = new DataSeederService(db);
        await seeder.SeedCoreAsync();

        var permMock = new Mock<IPermissionService>();
        permMock.Setup(p => p.HasPermissionAsync(99, 1, "Fleet.AssignmentOrderBrowser", "view", It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<bool>.Success(false));

        var (_, guideSvc) = CreateServices(db, permMock.Object);

        var listRes = await guideSvc.GetApprovedGuidesForScreenAsync(
            userId: 99, companyId: 1, "Fleet.AssignmentOrderBrowser", isSuperAdmin: false, roles: ["BI"]);
        listRes.IsFailure.Should().BeTrue();
        listRes.ErrorCode.Should().Be("AUTH-403");

        var guideId = await db.ScreenVisualGuides
            .Where(g => g.GuideCode == "GUIDE_FLEET_ASSIGNMENTORDERBROWSER")
            .Select(g => g.Id)
            .FirstAsync();

        var assetRes = await guideSvc.OpenGuideAssetForUserAsync(
            userId: 99, companyId: 1, guideId, isSuperAdmin: false, roles: ["BI"]);
        assetRes.IsFailure.Should().BeTrue();
        assetRes.ErrorCode.Should().Be("AUTH-403");
    }

    [Fact]
    public async Task GetApprovedGuides_ShouldFilterOutStepsAboveCallerSensitivityLevel()
    {
        await using var db = CreateDbContext();
        var seeder = new DataSeederService(db);
        await seeder.SeedCoreAsync();

        const string screenKey = "Payroll.EmployeeBrowser";
        var empManifest = await db.ScreenManifests.FirstAsync(m => m.ScreenKey == screenKey);
        empManifest.MinSensitivityLevel = ScreenSensitivityLevels.Internal;
        await db.SaveChangesAsync();

        var matrix = new PermissionMatrixDto
        {
            UserId = 15,
            CompanyId = 1,
            Screens = new Dictionary<string, PermissionMatrixDto>(StringComparer.OrdinalIgnoreCase)
            {
                [screenKey] = new PermissionMatrixDto { CanView = true, CanCreate = true, CanUpdate = true }
            }
        };

        var permMock = new Mock<IPermissionService>();
        permMock.Setup(p => p.HasPermissionAsync(15, 1, screenKey, "view", It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<bool>.Success(true));
        permMock.Setup(p => p.GetUserPermissionsAsync(15, 1, It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<PermissionMatrixDto>.Success(matrix));

        var (_, guideSvc) = CreateServices(db, permMock.Object);

        var opGuides = await guideSvc.GetApprovedGuidesForScreenAsync(
            userId: 15, companyId: 1, screenKey, isSuperAdmin: false, roles: ["OPERADOR"]);

        opGuides.IsSuccess.Should().BeTrue();
        opGuides.Value.Should().HaveCount(1);
        opGuides.Value[0].FilteredOutStepCount.Should().BeGreaterThan(0);
        opGuides.Value[0].Steps.Should().NotContain(s =>
            s.SensitivityLevel == ScreenSensitivityLevels.Pii ||
            s.SensitivityLevel == ScreenSensitivityLevels.Restricted);

        var adminGuides = await guideSvc.GetApprovedGuidesForScreenAsync(
            userId: 1, companyId: 1, screenKey, isSuperAdmin: true, roles: ["SUPER_ADMIN"]);
        adminGuides.IsSuccess.Should().BeTrue();
        adminGuides.Value[0].FilteredOutStepCount.Should().Be(0);
        adminGuides.Value[0].Steps.Count.Should().BeGreaterThan(opGuides.Value[0].Steps.Count);
    }

    [Fact]
    public async Task DraftGuide_ShouldStayHiddenFromEndUsersUntilApproved()
    {
        await using var db = CreateDbContext();
        var seeder = new DataSeederService(db);
        await seeder.SeedCoreAsync();

        const string screenKey = "Fleet.RouteBrowser";
        var permMock = new Mock<IPermissionService>();
        permMock.Setup(p => p.HasPermissionAsync(20, 1, screenKey, "view", It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<bool>.Success(true));
        permMock.Setup(p => p.GetUserPermissionsAsync(20, 1, It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<PermissionMatrixDto>.Success(new PermissionMatrixDto()));

        var (_, guideSvc) = CreateServices(db, permMock.Object);

        var upsert = await guideSvc.UpsertGuideAsync(
            companyId: 1,
            screenKey,
            new UpsertVisualGuideRequest(
                "GUIDE_COMPANY1_ROUTES",
                "Guía Especial Rutas",
                "Special Routes Guide",
                "Flujo custom empresa 1.",
                "Company 1 custom walkthrough.",
                "Fleet.RouteBrowser.png",
                1440,
                900,
                VisualGuideApprovalStatuses.Draft,
                [
                    new UpsertVisualGuideStepItem(
                        1, "fleet.routes.code", "Clave", "Code", "Ingrese la clave de ruta.", "Enter route code.",
                        12m, 20m, 25m, 8m, ScreenSensitivityLevels.Public)
                ]),
            actorUsername: "admin");

        upsert.IsSuccess.Should().BeTrue();
        upsert.Value.ApprovalStatus.Should().Be(VisualGuideApprovalStatuses.Draft);

        var userBeforeApproval = await guideSvc.GetApprovedGuidesForScreenAsync(
            userId: 20, companyId: 1, screenKey, isSuperAdmin: false, roles: ["OPERADOR"]);
        userBeforeApproval.Value.Should().NotContain(g => g.GuideCode == "GUIDE_COMPANY1_ROUTES");

        var approved = await guideSvc.SetGuideApprovalAsync(1, upsert.Value.Id, VisualGuideApprovalStatuses.Approved, "admin");
        approved.IsSuccess.Should().BeTrue();
        approved.Value.ApprovalStatus.Should().Be(VisualGuideApprovalStatuses.Approved);

        var userAfterApproval = await guideSvc.GetApprovedGuidesForScreenAsync(
            userId: 20, companyId: 1, screenKey, isSuperAdmin: false, roles: ["OPERADOR"]);
        userAfterApproval.Value.Should().Contain(g => g.GuideCode == "GUIDE_COMPANY1_ROUTES");
    }

    [Fact]
    public async Task UploadAndOpenAsset_WhenFeatureFlagEnabled_ShouldServePng_AndBlockWhenDisabled()
    {
        await using var db = CreateDbContext();
        var seeder = new DataSeederService(db);
        await seeder.SeedCoreAsync();

        var permMock = new Mock<IPermissionService>();
        permMock.Setup(p => p.HasPermissionAsync(30, 1, "Fleet.UnitBrowser", "view", It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<bool>.Success(true));
        permMock.Setup(p => p.GetUserPermissionsAsync(30, 1, It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<PermissionMatrixDto>.Success(new PermissionMatrixDto()));

        var (controlSvc, guideSvc) = CreateServices(db, permMock.Object);

        await using var ms = new MemoryStream(MinimalPngHeader);
        var upload = await guideSvc.UploadGuideAssetAsync(1, "Fleet.UnitBrowser", ms, "Fleet.UnitBrowser.png", "image/png", "admin");
        upload.IsSuccess.Should().BeTrue();

        var guideId = await db.ScreenVisualGuides
            .Where(g => g.GuideCode == "GUIDE_FLEET_UNITBROWSER")
            .Select(g => g.Id)
            .FirstAsync();

        var opened = await guideSvc.OpenGuideAssetForUserAsync(30, 1, guideId, isSuperAdmin: false, roles: ["OPERADOR"]);
        opened.IsSuccess.Should().BeTrue();
        opened.Value.ContentType.Should().Be("image/png");
        await opened.Value.Stream.DisposeAsync();

        // Disable feature flag for Company 1 -> non-admin denied with FEATURE_DISABLED
        await controlSvc.UpsertFlagAsync(
            1,
            "Copilot.VisualGuidesEnabled",
            new UpsertTenantFeatureFlagRequest(false, "false", "TENANT", null, null, null),
            "admin");

        var blocked = await guideSvc.GetApprovedGuidesForScreenAsync(30, 1, "Fleet.UnitBrowser", isSuperAdmin: false, roles: ["OPERADOR"]);
        blocked.IsFailure.Should().BeTrue();
        blocked.ErrorCode.Should().Be("FEATURE_DISABLED");
    }

    [Fact]
    public async Task ExtendedScreenGuide_ShouldAuthorizeViaParentMenuNodePermission()
    {
        await using var db = CreateDbContext();
        var seeder = new DataSeederService(db);
        await seeder.SeedCoreAsync();

        const string extendedScreen = "Fleet.BordercrossingtransferManagement";
        var matrix = new PermissionMatrixDto
        {
            UserId = 81,
            CompanyId = 1,
            Nodes = new Dictionary<int, PermissionMatrixDto>
            {
                [111] = new PermissionMatrixDto { CanView = true }
            }
        };

        var permMock = new Mock<IPermissionService>();
        permMock.Setup(p => p.HasPermissionAsync(81, 1, extendedScreen, "view", It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<bool>.Success(false));
        permMock.Setup(p => p.GetUserPermissionsAsync(81, 1, It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<PermissionMatrixDto>.Success(matrix));

        var (_, guideSvc) = CreateServices(db, permMock.Object);
        var res = await guideSvc.GetApprovedGuidesForScreenAsync(81, 1, extendedScreen, false, ["OPERADOR"]);
        res.IsSuccess.Should().BeTrue();
        res.Value.Should().ContainSingle(g => g.ScreenKey == extendedScreen);
    }
}
