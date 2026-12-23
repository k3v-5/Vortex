using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Vortex.Application.Dtos;
using Vortex.Application.Features.RouteHighway.Dtos;
using Vortex.Application.Features.RouteHighway.Validators;
using Vortex.Application.Features.TireLifecycle.Validators;
using Vortex.Application.Features.Workshop;
using Vortex.Application.Tenancy;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Policies;
using Vortex.Infrastructure.Services;
using Xunit;

namespace Vortex.Tests.Features;

public class SubLotD0166ParityTests
{
    private static VortexDbContext CreateDb(string dbName)
    {
        var options = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase(databaseName: dbName)
            .Options;
        return new VortexDbContext(options);
    }

    private static RouteHighwayService CreateRouteHighwayService(VortexDbContext db, int companyId, string user = "ADMIN")
    {
        var tenant = new Mock<ITenantContext>();
        tenant.Setup(t => t.CurrentCompanyId).Returns(companyId);
        tenant.Setup(t => t.CurrentUser).Returns(user);

        var pp = new Mock<ITenantPolicyProvider>();
        pp.Setup(p => p.GetPolicy<IHighwaySegmentPolicy>(It.IsAny<int>()))
            .Returns(new DefaultHighwaySegmentPolicy());

        return new RouteHighwayService(
            db,
            tenant.Object,
            pp.Object,
            new CreateOrUpdateHighwaySegmentValidator(),
            new CreateOrUpdateGeographicLocalityValidator(),
            new RegisterMovementClassificationValidator(),
            new RegisterTrajectoryGeometryValidator(),
            new CreateHighwayRouteCheckpointValidator(),
            NullLogger<RouteHighwayService>.Instance);
    }

    private static WorkshopService CreateWorkshopService(VortexDbContext db, int companyId, string user = "ADMIN")
    {
        var tenant = new Mock<ITenantContext>();
        tenant.Setup(t => t.CurrentCompanyId).Returns(companyId);
        tenant.Setup(t => t.CurrentUser).Returns(user);

        var pp = new Mock<ITenantPolicyProvider>();

        return new WorkshopService(
            db,
            pp.Object,
            tenant.Object,
            null!,
            null!,
            null!,
            null!,
            null!,
            null!);
    }

    private static TireLifecycleService CreateTireService(VortexDbContext db, int companyId, string user = "ADMIN")
    {
        var pp = new Mock<ITenantPolicyProvider>();
        pp.Setup(p => p.GetPolicy<ITireLifecyclePolicy>(It.IsAny<int>()))
            .Returns(new DefaultTireLifecyclePolicy());
        var tenant = new Mock<ITenantContext>();
        tenant.Setup(t => t.CurrentCompanyId).Returns(companyId);
        tenant.Setup(t => t.CurrentUser).Returns(user);

        return new TireLifecycleService(
            db,
            pp.Object,
            tenant.Object,
            NullLogger<TireLifecycleService>.Instance,
            new CreateTireMasterValidator(),
            new MountTireValidator(),
            new UnmountTireValidator(),
            new RecordTireLifecycleInspectionValidator(),
            new CreateRetreadOrderValidator(),
            new Vortex.Application.Features.TireLifecycle.Validators.ReceiveRetreadOrderValidator(),
            new ScrapTireValidator());
    }

    [Fact]
    public async Task ValidateLocalityNameLegacy_DuplicateAndMandatory_EnforcesRules()
    {
        var db = CreateDb("LocalityParity_Validation_" + Guid.NewGuid());
        const int companyId = 10;
        var service = CreateRouteHighwayService(db, companyId);

        // Pre-insert existing locality
        db.GeographicLocalityLegacyRecords.Add(new GeographicLocalityLegacyRecord
        {
            CompanyId = companyId,
            LocalityName = "MONTERREY CENTRO",
            PostalCode = "64000",
            CountryId = 1
        });
        await db.SaveChangesAsync();

        // 1. Check duplicate name on new locality (id = 0)
        var dupCheck = await service.ValidateLocalityNameLegacyAsync(companyId, 0, "monterrey centro");
        dupCheck.IsSuccess.Should().BeTrue();
        dupCheck.Value!.IsAvailable.Should().BeFalse();
        dupCheck.Value!.Message.Should().Be("Ya existe una localidad con ese nombre");

        // 2. Check available name
        var availCheck = await service.ValidateLocalityNameLegacyAsync(companyId, 0, "SAN PEDRO");
        availCheck.IsSuccess.Should().BeTrue();
        availCheck.Value!.IsAvailable.Should().BeTrue();
        availCheck.Value!.Message.Should().Be("Disponible");

        // 3. Save without postal code fails
        var saveEmptyCp = await service.SaveLocalityLegacyAsync(companyId, new SaveGeographicLocalityLegacyRequest(
            null,
            "SAN PEDRO",
            "Av. Gomez Morin",
            19,
            "NUEVO LEON",
            1,
            "SAN PEDRO GARZA GARCIA",
            "VALLE",
            1,
            "",
            "SP-01",
            false,
            null,
            null,
            null), "TESTUSER");

        saveEmptyCp.IsSuccess.Should().BeFalse();
        saveEmptyCp.Error.Should().Be("El codigo postal es obligatorio");
    }

    [Fact]
    public async Task SaveAndDeleteLocalityLegacy_InUseAgreementBlocked_OtherwiseDeletes()
    {
        var db = CreateDb("LocalityParity_DeleteUsage_" + Guid.NewGuid());
        const int companyId = 12;
        var service = CreateRouteHighwayService(db, companyId);

        // Save locality
        var saveResult = await service.SaveLocalityLegacyAsync(companyId, new SaveGeographicLocalityLegacyRequest(
            null,
            "GUADALAJARA SUR",
            "Av. Lopez Mateos",
            14,
            "JALISCO",
            2,
            "GUADALAJARA",
            "CENTRO",
            1,
            "44100",
            "GDL-01",
            false,
            null,
            20.67m,
            -103.35m), "OPERADOR");

        saveResult.IsSuccess.Should().BeTrue();
        int locId = saveResult.Value!.Id;

        // Register agreement usage
        var usage = new LocalityAgreementUsageRecord
        {
            CompanyId = companyId,
            LocalityId = locId,
            TableName = "e_TramosConvenio",
            RecordId = 884
        };
        db.LocalityAgreementUsageRecords.Add(usage);
        await db.SaveChangesAsync();

        // Attempt deletion: blocked by usage
        var blockedDelete = await service.DeleteLocalityLegacyAsync(companyId, locId, "OPERADOR");
        blockedDelete.IsSuccess.Should().BeFalse();
        blockedDelete.Error.Should().Be("No se puede eliminar porque la localidad se encuentra en uso en e_TramosConvenio con el id 884");

        // Remove usage
        db.LocalityAgreementUsageRecords.Remove(usage);
        await db.SaveChangesAsync();

        // Successful deletion
        var deleteResult = await service.DeleteLocalityLegacyAsync(companyId, locId, "OPERADOR");
        deleteResult.IsSuccess.Should().BeTrue();
        deleteResult.Value.Should().Be("Se eliminó la localidad");

        // Verify soft delete
        var locInDb = await db.GeographicLocalityLegacyRecords.IgnoreQueryFilters().FirstOrDefaultAsync(l => l.Id == locId);
        locInDb.Should().NotBeNull();
        locInDb!.IsDeleted.Should().BeTrue();
    }

    [Fact]
    public async Task LocalityPostalCodes_AddDuplicateCheckAndDelete_EnforcesLegacyParity()
    {
        var db = CreateDb("LocalityParity_CPCheck_" + Guid.NewGuid());
        const int companyId = 14;
        var service = CreateRouteHighwayService(db, companyId);

        // Add postal code
        var addResult = await service.AddLocalityPostalCodeLegacyAsync(companyId, new SaveLocalityPostalCodeItemRequest(
            55,
            "66220",
            1,
            "SAN PEDRO GARZA GARCIA"), "ADMIN");

        addResult.IsSuccess.Should().BeTrue();
        addResult.Value!.PostalCode.Should().Be("66220");

        // Duplicate CP check
        var dupResult = await service.AddLocalityPostalCodeLegacyAsync(companyId, new SaveLocalityPostalCodeItemRequest(
            55,
            "66220",
            1,
            "SAN PEDRO GARZA GARCIA"), "ADMIN");

        dupResult.IsSuccess.Should().BeFalse();
        dupResult.Error.Should().Be("Este codigo postal ya está registrado");

        // List CPs
        var listResult = await service.ListLocalityPostalCodesLegacyAsync(companyId, 55, null, null);
        listResult.IsSuccess.Should().BeTrue();
        listResult.Value!.Should().HaveCount(1);

        // Delete CP
        var deleteResult = await service.DeleteLocalityPostalCodeLegacyAsync(companyId, 55, "66220", "ADMIN", addResult.Value.Id);
        deleteResult.IsSuccess.Should().BeTrue();
        deleteResult.Value.Should().Be("Codigo postal eliminado.");
    }

    [Fact]
    public async Task MaintenanceCatalogLegacy_Crud_EnforcesLegacyParity()
    {
        var db = CreateDb("MaintenanceCatalogParity_" + Guid.NewGuid());
        const int companyId = 16;
        var service = CreateWorkshopService(db, companyId);

        // 1. Save without name fails
        var failSave = await service.SaveMaintenanceCatalogLegacyAsync(companyId, new SaveMaintenanceCatalogLegacyRequest(
            null,
            "",
            "Sin nombre",
            null,
            null), "ADMIN");

        failSave.IsSuccess.Should().BeFalse();
        failSave.Error.Should().Be("El nombre es requerido.");

        // 2. Successful save
        var saveResult = await service.SaveMaintenanceCatalogLegacyAsync(companyId, new SaveMaintenanceCatalogLegacyRequest(
            null,
            "FRENOS Y BALATAS",
            "Servicio mayor de frenado",
            104,
            "CUENTA-FRENOS-01"), "ADMIN");

        saveResult.IsSuccess.Should().BeTrue();
        int catId = saveResult.Value!.Id;

        // 3. Get by ID
        var getResult = await service.GetMaintenanceCatalogLegacyByIdAsync(companyId, catId);
        getResult.IsSuccess.Should().BeTrue();
        getResult.Value!.Name.Should().Be("FRENOS Y BALATAS");
        getResult.Value!.AccountingAccountName.Should().Be("CUENTA-FRENOS-01");

        // 4. Delete
        var delResult = await service.DeleteMaintenanceCatalogLegacyAsync(companyId, catId, "ADMIN");
        delResult.IsSuccess.Should().BeTrue();
        delResult.Value.Should().Be("Eliminado correctamente.");
    }

    [Fact]
    public async Task TireBrandCatalogLegacy_Crud_EnforcesLegacyParity()
    {
        var db = CreateDb("TireBrandParity_" + Guid.NewGuid());
        const int companyId = 18;
        var service = CreateTireService(db, companyId);

        // 1. Save without brand name fails
        var failSave = await service.SaveTireBrandCatalogLegacyAsync(companyId, new SaveTireBrandCatalogLegacyRequest(
            null,
            ""), "ADMIN");

        failSave.IsSuccess.Should().BeFalse();
        failSave.Error.Should().Be("El nombre de la marca es requerido.");

        // 2. Save brand
        var saveResult = await service.SaveTireBrandCatalogLegacyAsync(companyId, new SaveTireBrandCatalogLegacyRequest(
            null,
            "MICHELIN"), "ADMIN");

        saveResult.IsSuccess.Should().BeTrue();
        int brandId = saveResult.Value!.Id;
        saveResult.Value!.BrandName.Should().Be("MICHELIN");

        // 3. Get brand by ID
        var getResult = await service.GetTireBrandCatalogLegacyByIdAsync(companyId, brandId);
        getResult.IsSuccess.Should().BeTrue();
        getResult.Value!.BrandName.Should().Be("MICHELIN");

        // 4. Delete brand
        var delResult = await service.DeleteTireBrandCatalogLegacyAsync(companyId, brandId, "ADMIN");
        delResult.IsSuccess.Should().BeTrue();
        delResult.Value.Should().Be($"ID {brandId} Eliminado.");
    }
}
