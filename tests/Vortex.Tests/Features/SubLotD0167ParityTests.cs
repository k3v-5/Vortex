using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Vortex.Application.Dtos;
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

public class SubLotD0167ParityTests
{
    private static VortexDbContext CreateDb(string dbName)
    {
        var options = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase(databaseName: dbName)
            .Options;
        return new VortexDbContext(options);
    }

    private static FleetEquipmentTaxonomyService CreateTaxonomyService(VortexDbContext db)
    {
        var pp = new Mock<ITenantPolicyProvider>();
        return new FleetEquipmentTaxonomyService(
            db,
            pp.Object,
            NullLogger<FleetEquipmentTaxonomyService>.Instance);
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

    private static OperatorTripSettlementService CreateSettlementService(VortexDbContext db, int companyId, string user = "ADMIN")
    {
        var tenant = new Mock<ITenantContext>();
        tenant.Setup(t => t.CurrentCompanyId).Returns(companyId);
        tenant.Setup(t => t.CurrentUser).Returns(user);

        var pp = new Mock<ITenantPolicyProvider>();

        return new OperatorTripSettlementService(
            db,
            pp.Object,
            tenant.Object,
            NullLogger<OperatorTripSettlementService>.Instance);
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
    public async Task VehicleBrand_GlobalBrandAuthorization_EnforcesPermissionsAndCrud()
    {
        using var db = CreateDb(nameof(VehicleBrand_GlobalBrandAuthorization_EnforcesPermissionsAndCrud));
        var svc = CreateTaxonomyService(db);

        // Save company-scoped brand
        var saveResult = await svc.SaveVehicleBrandLegacyAsync(10, new SaveVehicleBrandLegacyRequest(0, "KENWORTH"), "OPERATOR");
        saveResult.IsSuccess.Should().BeTrue();
        saveResult.Value!.BrandName.Should().Be("KENWORTH");

        int companyBrandId = saveResult.Value.Id;

        // Seed a global brand owned by system/root (CompanyId == 0, IsGlobal = true)
        var globalBrand = new VehicleBrandLegacyRecord
        {
            CompanyId = 0,
            BrandName = "PETERBILT",
            IsGlobal = true,
            CreatedBy = "ROOT",
            CreatedAtUtc = DateTime.UtcNow
        };
        await db.VehicleBrandLegacyRecords.AddAsync(globalBrand);
        await db.SaveChangesAsync();

        // Non-admin user tries to edit global brand in company 10 -> failure
        var unauthSave = await svc.SaveVehicleBrandLegacyAsync(10, new SaveVehicleBrandLegacyRequest(globalBrand.Id, "PETERBILT MOD"), "OPERATOR");
        unauthSave.IsSuccess.Should().BeFalse();
        unauthSave.Error.Should().Be("No tiene permisos para editar, guardar o eliminar este registro");

        // Non-admin user tries to delete global brand in company 10 -> failure
        var unauthDel = await svc.DeleteVehicleBrandLegacyAsync(10, globalBrand.Id, "OPERATOR");
        unauthDel.IsSuccess.Should().BeFalse();
        unauthDel.Error.Should().Be("No tiene permisos para editar, guardar o eliminar este registro");

        // Authorized edit by owner company (0) -> success
        var authSave = await svc.SaveVehicleBrandLegacyAsync(0, new SaveVehicleBrandLegacyRequest(globalBrand.Id, "PETERBILT MOD"), "ADMIN");
        authSave.IsSuccess.Should().BeTrue();

        // Delete company-scoped brand -> success
        var delResult = await svc.DeleteVehicleBrandLegacyAsync(10, companyBrandId, "OPERATOR");
        delResult.IsSuccess.Should().BeTrue();
        delResult.Value.Should().Contain("fue Eliminado!.");
    }

    [Fact]
    public async Task ProductBrand_Crud_EnforcesLegacyParity()
    {
        using var db = CreateDb(nameof(ProductBrand_Crud_EnforcesLegacyParity));
        var svc = CreateTaxonomyService(db);

        var saveResult = await svc.SaveProductBrandLegacyAsync(15, new SaveProductBrandLegacyRequest(0, "FLT", "FILTROS FLEETGUARD"), "ALMACEN");
        saveResult.IsSuccess.Should().BeTrue();
        saveResult.Value!.BrandCode.Should().Be("FLT");
        saveResult.Value.Description.Should().Be("FILTROS FLEETGUARD");

        var listResult = await svc.ListProductBrandsLegacyAsync(15);
        listResult.IsSuccess.Should().BeTrue();
        listResult.Value!.Should().ContainSingle(b => b.BrandCode == "FLT");

        var delResult = await svc.DeleteProductBrandLegacyAsync(15, saveResult.Value.Id, "ALMACEN");
        delResult.IsSuccess.Should().BeTrue();
        delResult.Value.Should().Be("¡Registro eliminado!.");
    }

    [Fact]
    public async Task RecoveredWorkshopMaterial_RegisterAndList_EnforcesRequiredFields()
    {
        using var db = CreateDb(nameof(RecoveredWorkshopMaterial_RegisterAndList_EnforcesRequiredFields));
        var svc = CreateWorkshopService(db, 20);

        var failWarehouse = await svc.RegisterRecoveredMaterialLegacyAsync(20, new RegisterRecoveredMaterialRequest(0, 5, 10, 2), "MECANICO");
        failWarehouse.IsSuccess.Should().BeFalse();
        failWarehouse.Error.Should().Be("El almacén es obligatorio.");

        var failArticle = await svc.RegisterRecoveredMaterialLegacyAsync(20, new RegisterRecoveredMaterialRequest(3, 0, 10, 2), "MECANICO");
        failArticle.IsSuccess.Should().BeFalse();
        failArticle.Error.Should().Be("El artículo es obligatorio.");

        var validRegister = await svc.RegisterRecoveredMaterialLegacyAsync(20, new RegisterRecoveredMaterialRequest(3, 5, 10, 2), "MECANICO");
        validRegister.IsSuccess.Should().BeTrue();
        validRegister.Value!.WarehouseId.Should().Be(3);
        validRegister.Value.ArticleId.Should().Be(5);

        var list = await svc.ListRecoveredMaterialsLegacyAsync(20, warehouseId: 3);
        list.IsSuccess.Should().BeTrue();
        list.Value!.Should().ContainSingle(m => m.ArticleId == 5 && m.Quantity == 2);
    }

    [Fact]
    public async Task OperatorSalaryMatrix_SaveAndListAndDelete_EnforcesLegacyRates()
    {
        using var db = CreateDb(nameof(OperatorSalaryMatrix_SaveAndListAndDelete_EnforcesLegacyRates));
        var svc = CreateSettlementService(db, 25);

        var infoResult = await svc.GetSalaryMatrixBeneficiaryInfoLegacyAsync(25, 101);
        infoResult.IsSuccess.Should().BeTrue();
        infoResult.Value!.BeneficiaryId.Should().Be(101);

        var saveReq = new SaveOperatorSalaryMatrixRuleRequest(
            0,
            101,
            DateTime.UtcNow.Date,
            0,
            1000,
            1500m,
            800m,
            750m,
            400m,
            100m,
            50m,
            5m,
            3m,
            2m,
            1.5m);

        var saveResult = await svc.SaveSalaryMatrixRuleLegacyAsync(25, saveReq, "NOMINA");
        saveResult.IsSuccess.Should().BeTrue();
        saveResult.Value!.InitialKm.Should().Be(0);
        saveResult.Value.FinalKm.Should().Be(1000);

        var listResult = await svc.ListSalaryMatrixRulesLegacyAsync(25, 101);
        listResult.IsSuccess.Should().BeTrue();
        listResult.Value!.Should().ContainSingle(r => r.BeneficiaryId == 101);

        var delResult = await svc.DeleteSalaryMatrixRuleLegacyAsync(25, saveResult.Value.Id, "NOMINA");
        delResult.IsSuccess.Should().BeTrue();
        delResult.Value.Should().Be("Registro Eliminado Exitosamente");
    }

    [Fact]
    public async Task TireSizes_Crud_EnforcesLegacyPhrasing()
    {
        using var db = CreateDb(nameof(TireSizes_Crud_EnforcesLegacyPhrasing));
        var svc = CreateTireService(db, 30);

        var saveResult = await svc.SaveTireSizeCatalogLegacyAsync(30, new SaveTireSizeCatalogLegacyRequest(0, "295/75R22.5"), "LLANTERO");
        saveResult.IsSuccess.Should().BeTrue();
        saveResult.Value!.SizeName.Should().Be("295/75R22.5");

        int id = saveResult.Value.Id;

        var getResult = await svc.GetTireSizeCatalogLegacyByIdAsync(30, id);
        getResult.IsSuccess.Should().BeTrue();
        getResult.Value!.SizeName.Should().Be("295/75R22.5");

        var updateResult = await svc.SaveTireSizeCatalogLegacyAsync(30, new SaveTireSizeCatalogLegacyRequest(id, "11R22.5"), "LLANTERO");
        updateResult.IsSuccess.Should().BeTrue();
        updateResult.Value!.SizeName.Should().Be("11R22.5");

        var delResult = await svc.DeleteTireSizeCatalogLegacyAsync(30, id, "LLANTERO");
        delResult.IsSuccess.Should().BeTrue();
        delResult.Value.Should().Be($"ID {id} Eliminado.");
    }
}
