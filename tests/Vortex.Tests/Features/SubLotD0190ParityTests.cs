using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using FluentAssertions;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Vortex.Application.Dtos;
using Vortex.Application.Features.Authorization;
using Vortex.Application.Features.Identity.Interfaces;
using Vortex.Application.Tenancy;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;
using Xunit;

namespace Vortex.Tests.Features;

public class SubLotD0190ParityTests
{
    private const int TenantA = 101;
    private const int TenantB = 202;

    private static VortexDbContext CreateDb(string name) =>
        new(new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase($"{name}_{Guid.NewGuid()}")
            .Options);

    private static RbacAdministrationService CreateRbacService(VortexDbContext db) =>
        new(
            db,
            Mock.Of<IPasswordHasher>(),
            Mock.Of<IPermissionService>(),
            NullLogger<RbacAdministrationService>.Instance);

    private static SystemAdministrationService CreateSysAdminService(VortexDbContext db) =>
        new(db, Mock.Of<ITenantPolicyProvider>());

    private static EcmTelematicsAndGpsService CreateGpsService(VortexDbContext db, int companyId = TenantA)
    {
        var tenant = new Mock<ITenantContext>();
        tenant.Setup(t => t.CurrentCompanyId).Returns(companyId);
        return new EcmTelematicsAndGpsService(
            db,
            tenant.Object,
            Array.Empty<IEcmTelematicsAndGpsPolicy>(),
            Mock.Of<IValidator<RegisterEcmDownloadRequest>>(),
            Mock.Of<IValidator<ReviewEcmAuditRequest>>(),
            Mock.Of<IValidator<AuthorizeExtractionCostRequest>>(),
            Mock.Of<IValidator<LogCriticalEngineEventRequest>>(),
            Mock.Of<IValidator<RegisterExternalGpsHardwareRequest>>(),
            Mock.Of<IValidator<RequestHardwareReplacementRequest>>(),
            Mock.Of<IValidator<ConfirmHardwareInstallationRequest>>(),
            Mock.Of<IValidator<UploadEcmAttachmentRequest>>(),
            NullLogger<EcmTelematicsAndGpsService>.Instance);
    }

    [Fact]
    public async Task AbcPermisoUsuario_PermissionsDelta_Clone_StripAndTenantIsolation()
    {
        await using var db = CreateDb("d0190_permiso_usuario");
        db.Companies.AddRange(
            new Company(TenantA, "Vortex Norte", "Vortex Norte", "VTXN010101AAA"),
            new Company(TenantB, "Vortex Sur", "Vortex Sur", "VTXS010101AAA"));
        db.SystemUsers.AddRange(
            new SystemUser(10, "u.origen", "origen@vortex.mx", "Origen User", "hash", TenantA, false),
            new SystemUser(11, "u.destino", "destino@vortex.mx", "Destino User", "hash", TenantA, false),
            new SystemUser(12, "u.otro", "otro@vortex.mx", "Otro Tenant", "hash", TenantB, false));

        var roleA = new SecurityRole(20, "TRAFICO", "Traffic", "Supervisor Tráfico", "Desc");
        db.SecurityRoles.Add(roleA);
        db.UserRoleAssignments.Add(new UserRoleAssignment(0, 10, 20, TenantA));

        db.MenuNavigationNodes.AddRange(
            new MenuNavigationNode(100, "GRP_OP", null, "Operations", "Operación", "Truck", null, null, 1, "Fleet", null, true),
            new MenuNavigationNode(101, "PAR_ORD", 100, "Orders", "Órdenes", "FileText", null, null, 2, "Fleet", null, true),
            new MenuNavigationNode(102, "OPT_ASIG", 101, "Assignment", "Orden de Asignación", "Clipboard", "abcorden", "/orden", 3, "Fleet", null, true),
            new MenuNavigationNode(103, "OPT_LEG", 101, "Legacy Opt", "Opción Inactiva", "Archive", "abcleg", "/leg", 4, "Fleet", null, false));
        db.RoleMenuPermissions.Add(new RoleMenuPermission(0, 20, 102, canView: true, canCreate: false, canUpdate: false, canDelete: false, canExport: false, canExecute: false, companyId: TenantA));
        await db.SaveChangesAsync();

        var service = CreateRbacService(db);

        (await service.GetLegacyPermissionUsersAsync(0)).IsSuccess.Should().BeFalse();
        var usersA = await service.GetLegacyPermissionUsersAsync(TenantA);
        usersA.IsSuccess.Should().BeTrue();
        usersA.Value.Select(u => u.UserId).Should().BeEquivalentTo(new[] { 10, 11 });

        var summary = await service.GetLegacyUserPermissionSummaryAsync(TenantA, 10);
        summary.IsSuccess.Should().BeTrue();
        summary.Value.ProfilesSummary.Should().Contain("Supervisor Tráfico");

        var searchFiltered = await service.SearchLegacyUserMenuPermissionsAsync(
            new LegacyUserPermissionSearchRequest(TenantA, 10, "Operación", "Órdenes", null));
        searchFiltered.IsSuccess.Should().BeTrue();
        searchFiltered.Value.Should().HaveCount(2);
        searchFiltered.Value.First(r => r.MenuNodeId == 102).CanAccess.Should().BeTrue();
        searchFiltered.Value.First(r => r.MenuNodeId == 103).IsActive.Should().BeFalse();

        var save = await service.SaveLegacyUserPermissionsAsync(new SaveLegacyUserPermissionsRequest(
            TenantA, 10,
            AccessGrantIds: new[] { 103 },
            UpdateGrantIds: new[] { 102 },
            DeleteRevokeIds: new[] { 102 },
            User: "SEC_ADMIN"));
        save.IsSuccess.Should().BeTrue();
        save.Value.Should().Be("Se actualizaron todos los permisos.");

        var clone = await service.CloneLegacyUserPermissionsAsync(new CloneLegacyUserPermissionsRequest(TenantA, 11, 10, "SEC_ADMIN"));
        clone.IsSuccess.Should().BeTrue();
        clone.Value.Should().Be("Opciones Agregadas correctamente.");

        var targetMenus = await service.SearchLegacyUserMenuPermissionsAsync(new LegacyUserPermissionSearchRequest(TenantA, 11));
        targetMenus.Value.First(r => r.MenuNodeId == 102).CanAccess.Should().BeTrue();
        targetMenus.Value.First(r => r.MenuNodeId == 102).CanUpdate.Should().BeTrue();
        targetMenus.Value.First(r => r.MenuNodeId == 103).CanAccess.Should().BeTrue();

        var crossTenantClone = await service.CloneLegacyUserPermissionsAsync(new CloneLegacyUserPermissionsRequest(TenantA, 12, 10, "SEC_ADMIN"));
        crossTenantClone.IsSuccess.Should().BeFalse();

        var strip = await service.StripAllLegacyUserPermissionsAsync(TenantA, 10, "SEC_ADMIN");
        strip.IsSuccess.Should().BeTrue();
        strip.Value.Should().Be("Se quitaron todos los permisos.");

        var afterStrip = await service.SearchLegacyUserMenuPermissionsAsync(new LegacyUserPermissionSearchRequest(TenantA, 10));
        afterStrip.Value.Should().AllSatisfy(r =>
        {
            r.CanAccess.Should().BeFalse();
            r.CanUpdate.Should().BeFalse();
            r.CanDelete.Should().BeFalse();
        });
    }

    [Fact]
    public async Task AbcPonderacionPantallas_Classifications_BatchAndMassiveChunks()
    {
        await using var db = CreateDb("d0190_ponderacion");
        db.Companies.AddRange(
            new Company(TenantA, "Vortex Norte", "Vortex Norte", "VTXN010101AAA"),
            new Company(TenantB, "Vortex Sur", "Vortex Sur", "VTXS010101AAA"));
        await db.SaveChangesAsync();

        var service = CreateSysAdminService(db);

        (await service.SearchScreenPonderationsLegacyAsync(new SearchScreenPonderationsLegacyRequest(0))).IsSuccess.Should().BeFalse();
        var emptyResult = await service.SearchScreenPonderationsLegacyAsync(new SearchScreenPonderationsLegacyRequest(TenantA));
        emptyResult.IsSuccess.Should().BeTrue();
        emptyResult.Value.Items.Should().BeEmpty();

        (await service.SavePonderationClassificationLegacyAsync(new SaveScreenPonderationClassificationRequest(TenantA, "op", "Operación", "Módulos operativos", 1, "ADMIN"))).IsSuccess.Should().BeTrue();
        (await service.SavePonderationClassificationLegacyAsync(new SaveScreenPonderationClassificationRequest(TenantA, "SEG", "Seguridad", "Módulos críticos", 2, "ADMIN"))).IsSuccess.Should().BeTrue();
        (await service.SavePonderationClassificationLegacyAsync(new SaveScreenPonderationClassificationRequest(TenantB, "EXT", "Externo", "Catálogo otro tenant", 1, "ADMIN"))).IsSuccess.Should().BeTrue();

        var badPoints = await service.SaveScreenPonderationRowLegacyAsync(new SaveScreenPonderationRowLegacyRequest(TenantA, 501, 11, "OP"));
        badPoints.IsSuccess.Should().BeFalse();

        var emptyCsv = await service.SaveScreenPonderationRowLegacyAsync(new SaveScreenPonderationRowLegacyRequest(TenantA, 501, 5, "   "));
        emptyCsv.IsSuccess.Should().BeFalse();

        var crossTenantCsv = await service.SaveScreenPonderationRowLegacyAsync(new SaveScreenPonderationRowLegacyRequest(TenantA, 501, 5, "OP,EXT"));
        crossTenantCsv.IsSuccess.Should().BeFalse();
        crossTenantCsv.Error.Should().Contain("EXT");

        var savedRow = await service.SaveScreenPonderationRowLegacyAsync(new SaveScreenPonderationRowLegacyRequest(
            TenantA, 501, 8, " op , seg , OP ", "/abcorden", "Operación", "Despacho", "Orden Asignación", "TRAFICO", "J. Pérez", "ADMIN"));
        savedRow.IsSuccess.Should().BeTrue();
        savedRow.Value.PonderationPoints.Should().Be(8);
        savedRow.Value.ClassificationCsv.Should().Be("OP,SEG");

        var batchFail = await service.SaveScreenPonderationsBatchLegacyAsync(new SaveScreenPonderationsBatchLegacyRequest(
            TenantA,
            new[] { new ScreenPonderationBatchItemDto(502, 15, "OP"), new ScreenPonderationBatchItemDto(503, 5, "INVALIDA") }));
        batchFail.IsSuccess.Should().BeFalse();

        var batchMixed = await service.SaveScreenPonderationsBatchLegacyAsync(new SaveScreenPonderationsBatchLegacyRequest(
            TenantA,
            new[]
            {
                new ScreenPonderationBatchItemDto(502, 7, "seg"),
                new ScreenPonderationBatchItemDto(503, 99, "OP")
            },
            "ADMIN"));
        batchMixed.IsSuccess.Should().BeTrue();
        batchMixed.Value.ProcessedCount.Should().Be(1);
        batchMixed.Value.SkippedCount.Should().Be(1);
        batchMixed.Value.Message.Should().Be("se guardaron 1 registros.");

        var massiveIds = Enumerable.Range(1001, 305).ToList();
        var massive = await service.SaveScreenPonderationsMassiveLegacyAsync(
            new SaveScreenPonderationsMassiveLegacyRequest(TenantA, massiveIds, 6, "OP, SEG", "ADMIN"));
        massive.IsSuccess.Should().BeTrue();
        massive.Value.ProcessedCount.Should().Be(305);
        massive.Value.Message.Should().Be("Guardados 305 registros");

        var paged = await service.SearchScreenPonderationsLegacyAsync(new SearchScreenPonderationsLegacyRequest(TenantA, PageIndex: 1, PageSize: 100));
        paged.Value.TotalCount.Should().Be(307);
        paged.Value.Items.Should().HaveCount(100);

        var pagedB = await service.SearchScreenPonderationsLegacyAsync(new SearchScreenPonderationsLegacyRequest(TenantB));
        pagedB.Value.Items.Should().BeEmpty();
    }

    [Fact]
    public async Task AbcPosicionDetalle_PersistsTelemetry_ReturnsLatestAndEnforcesTenancy()
    {
        await using var db = CreateDb("d0190_gps_posicion_detalle");
        db.Units.AddRange(
            new Unit(1, "TR-1001", "3VIN1001", "ABC-101", "KENWORTH", 2025, "TRACTOCAMION", TenantA),
            new Unit(2, "TR-2001", "3VIN2001", "XYZ-201", "FREIGHTLINER", 2025, "TRACTOCAMION", TenantB));
        await db.SaveChangesAsync();

        var serviceA = CreateGpsService(db, TenantA);
        var serviceB = CreateGpsService(db, TenantB);

        (await serviceA.GetGpsUnitPositionDetailLegacyAsync(0, 1)).IsSuccess.Should().BeFalse();

        var noFixYet = await serviceA.GetGpsUnitPositionDetailLegacyAsync(TenantA, 1);
        noFixYet.IsSuccess.Should().BeTrue();
        noFixYet.Value.Should().BeNull();

        var crossUnit = await serviceA.SaveGpsUnitPositionDetailLegacyAsync(new SaveGpsUnitPositionLegacyRequest(
            TenantA, 2, "GPS-2", "SAMSARA", 25.68, -100.31, 60, 90, 500, "Patio", true, false, false, 1000, 80, 400, 1200, 85, 13.5, 50));
        crossUnit.IsSuccess.Should().BeFalse();

        var invalidLat = await serviceA.SaveGpsUnitPositionDetailLegacyAsync(new SaveGpsUnitPositionLegacyRequest(
            TenantA, 1, "GPS-1", "SAMSARA", 95.0, -100.31, 60, 90, 500, "Patio", true, false, false, 1000, 80, 400, 1200, 85, 13.5, 50));
        invalidLat.IsSuccess.Should().BeFalse();

        var olderTimestamp = new DateTime(2026, 11, 13, 10, 0, 0, DateTimeKind.Utc);
        var latestTimestamp = new DateTime(2026, 11, 13, 12, 30, 0, DateTimeKind.Utc);

        await serviceA.SaveGpsUnitPositionDetailLegacyAsync(new SaveGpsUnitPositionLegacyRequest(
            TenantA, 1, "GPS-1", "samsara", 25.6866, -100.3161, 0.0, 0, 530, "Monterrey Patio", true, false, false, 154200.5, 75, 600, 700, 82.5, 13.2, 2410.0, olderTimestamp, "GPS_SYNC"));

        var savedLatest = await serviceA.SaveGpsUnitPositionDetailLegacyAsync(new SaveGpsUnitPositionLegacyRequest(
            TenantA, 1, "GPS-1", "samsara", 25.4200, -100.9900, 84.5, 180, 1550, "Autopista Saltillo Km 45", true, true, false, 154265.2, 71, 568, 1450, 91.0, 13.8, 2411.5, latestTimestamp, "GPS_SYNC"));
        savedLatest.IsSuccess.Should().BeTrue();
        savedLatest.Value.IsMoving.Should().BeTrue();
        savedLatest.Value.ProviderName.Should().Be("SAMSARA");
        savedLatest.Value.EngineRpm.Should().Be(1450);

        var fetched = await serviceA.GetGpsUnitPositionDetailLegacyAsync(TenantA, 1);
        fetched.IsSuccess.Should().BeTrue();
        fetched.Value.Should().NotBeNull();
        fetched.Value!.LocationDescription.Should().Be("Autopista Saltillo Km 45");
        fetched.Value.OdometerKm.Should().Be(154265.2);
        fetched.Value.PanicButtonPressed.Should().BeTrue();

        var crossTenantRead = await serviceB.GetGpsUnitPositionDetailLegacyAsync(TenantB, 1);
        crossTenantRead.IsSuccess.Should().BeFalse();

        var history = await serviceA.GetGpsUnitPositionHistoryLegacyAsync(TenantA, 1, olderTimestamp, latestTimestamp, 50);
        history.IsSuccess.Should().BeTrue();
        history.Value.Should().HaveCount(2);
        history.Value[0].FixTimestampUtc.Should().Be(latestTimestamp);
    }
}
