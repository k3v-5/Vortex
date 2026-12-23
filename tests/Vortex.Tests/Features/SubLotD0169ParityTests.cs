using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Vortex.Application.Dtos;
using Vortex.Application.Features.FleetEquipmentTaxonomy.Services;
using Vortex.Application.Features.TireLifecycle.Services;
using Vortex.Application.Features.TireLifecycle.Validators;
using Vortex.Application.Features.CommercialAgreementsPricing.Services;
using Vortex.Application.Interfaces;
using Vortex.Application.Tenancy;
using Vortex.Application.Validators;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Policies;
using Vortex.Infrastructure.Services;
using Xunit;

namespace Vortex.Tests.Features;

public class SubLotD0169ParityTests
{
    private static VortexDbContext CreateDb(string dbName)
    {
        var options = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase(databaseName: dbName)
            .Options;
        return new VortexDbContext(options);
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

    private static FleetEquipmentTaxonomyService CreateTaxonomyService(VortexDbContext db)
    {
        var pp = new Mock<ITenantPolicyProvider>();
        return new FleetEquipmentTaxonomyService(
            db,
            pp.Object,
            NullLogger<FleetEquipmentTaxonomyService>.Instance);
    }

    private static CommercialAgreementsPricingService CreatePricingService(VortexDbContext db)
    {
        var pp = new Mock<ITenantPolicyProvider>();
        return new CommercialAgreementsPricingService(
            db,
            pp.Object,
            NullLogger<CommercialAgreementsPricingService>.Instance);
    }

    private static ExecutiveBiService CreateExecutiveService(VortexDbContext db)
    {
        var pp = new Mock<ITenantPolicyProvider>();
        return new ExecutiveBiService(
            db,
            pp.Object,
            new CreateKpiTargetValidator(),
            new ResolveControlTowerAlertValidator(),
            NullLogger<ExecutiveBiService>.Instance);
    }

    [Fact]
    public async Task AbcModeloLllantas_Should_PerformCrudWithLegacyMessages()
    {
        using var db = CreateDb("D0169_TireModels");
        var service = CreateTireService(db, 15);

        // Save new
        var saveReq = new SaveTireModelLegacyRequest(0, "R250 ECOPIA");
        var saveRes = await service.SaveTireModelLegacyAsync(15, saveReq, "HEBER");
        saveRes.IsSuccess.Should().BeTrue();
        saveRes.Value!.Success.Should().BeTrue();
        saveRes.Value.Message.Should().Contain("fue guardado!.");

        int id = saveRes.Value.Id!.Value;

        // Get by id
        var getRes = await service.GetTireModelLegacyByIdAsync(15, id);
        getRes.IsSuccess.Should().BeTrue();
        getRes.Value!.Nombre.Should().Be("R250 ECOPIA");

        // Delete
        var delRes = await service.DeleteTireModelLegacyAsync(15, id, "HEBER");
        delRes.IsSuccess.Should().BeTrue();
        delRes.Value.Should().Be($"ID {id} Eliminado.");
    }

    [Fact]
    public async Task AbcModelos_Should_RespectGlobalPermissionsAndManageCrud()
    {
        using var db = CreateDb("D0169_VehicleModels");
        var service = CreateTaxonomyService(db);

        // Save new company model
        var saveReq = new SaveVehicleModelLegacyRequest(0, "CASCADIA 2024");
        var saveRes = await service.SaveVehicleModelLegacyAsync(10, saveReq, "OPERADOR");
        saveRes.IsSuccess.Should().BeTrue();
        saveRes.Value!.Message.Should().Contain("fue Agregado!.");

        int id = saveRes.Value.Id!.Value;

        // Update
        var updateReq = new SaveVehicleModelLegacyRequest(id, "CASCADIA EVOLUTION");
        var updateRes = await service.SaveVehicleModelLegacyAsync(10, updateReq, "OPERADOR");
        updateRes.IsSuccess.Should().BeTrue();
        updateRes.Value!.Message.Should().Contain("fue Actualizado!.");

        // Global record check (CompanyId == null)
        var globalRecord = new VehicleModelCatalogLegacyRecord
        {
            CompanyId = null,
            Nombre = "T800 GLOBAL",
            StatusReg = true
        };
        await db.VehicleModelCatalogLegacyRecords.AddAsync(globalRecord);
        await db.SaveChangesAsync();

        var editGlobalReq = new SaveVehicleModelLegacyRequest(globalRecord.Id, "T800 MODIFIED");
        var editGlobalRes = await service.SaveVehicleModelLegacyAsync(10, editGlobalReq, "OPERADOR");
        editGlobalRes.IsSuccess.Should().BeFalse();
        editGlobalRes.Error.Should().Be("No tiene permisos para editar, guardar o eliminar este registro");

        // Delete regular
        var delRes = await service.DeleteVehicleModelLegacyAsync(10, id, "OPERADOR");
        delRes.IsSuccess.Should().BeTrue();
        delRes.Value.Should().Contain("fue Eliminado!.");
    }

    [Fact]
    public async Task AbcModelosVehiculos_Should_ValidateDuplicatesAndManageTariffs()
    {
        using var db = CreateDb("D0169_HeavyVehicleModels");
        var service = CreateTaxonomyService(db);

        // Save model
        var saveReq = new SaveHeavyVehicleModelLegacyRequest(
            0, "MOD-KEN-01", "T680", "TRACTOCAMION AERODINAMICO", 1, 101, 3.8, 7.5, 8200, "TR", 1.25, "LINEA 1");
        var saveRes = await service.SaveHeavyVehicleModelLegacyAsync(12, saveReq, "USER1");
        saveRes.IsSuccess.Should().BeTrue();
        saveRes.Value!.Message.Should().Contain("fue Agregado!.");

        int modelId = saveRes.Value.Id!.Value;

        // Duplicate code validation
        var dupReq = new SaveHeavyVehicleModelLegacyRequest(
            0, "MOD-KEN-01", "T680 CLONE", null, 1, 101, null, null, null, null, null, null);
        var dupRes = await service.SaveHeavyVehicleModelLegacyAsync(12, dupReq, "USER1");
        dupRes.IsSuccess.Should().BeFalse();
        dupRes.Error.Should().Be("El Codigo MOD-KEN-01 del Modelo ya Existe.");

        // Occupation tariffs
        var tariffReq = new SaveOccupationTariffLegacyRequest(0, modelId, 55, 1.15);
        var tariffRes = await service.SaveOccupationTariffLegacyAsync(12, tariffReq, "USER1");
        tariffRes.IsSuccess.Should().BeTrue();

        var tariffs = await service.ListOccupationTariffsLegacyAsync(12, modelId);
        tariffs.IsSuccess.Should().BeTrue();
        tariffs.Value!.Count.Should().Be(1);

        // Delete model
        var delRes = await service.DeleteHeavyVehicleModelLegacyAsync(12, modelId, "USER1");
        delRes.IsSuccess.Should().BeTrue();
        delRes.Value.Should().Contain("fue eliminado!.");
    }

    [Fact]
    public async Task AbcModificaConvenio_Should_EnforceAmountThresholds()
    {
        using var db = CreateDb("D0169_ModificaConvenio");
        var service = CreatePricingService(db);

        // Seed agreement
        var agreement = new CommercialFreightAgreement
        {
            CompanyId = 20,
            AgreementFolio = "CONV-2026-001",
            AgreementName = "CONVENIO GENERAL",
            Status = "VIGENTE",
            MinimumMonthlyBillingAmount = 50000m
        };
        await db.CommercialFreightAgreements.AddAsync(agreement);
        await db.SaveChangesAsync();

        // Valid update
        var updateReq = new ModifyConvenioAmountRequest(agreement.Id, 75000m);
        var updateRes = await service.ModifyConvenioAmountLegacyAsync(20, updateReq, "OPERADOR");
        updateRes.IsSuccess.Should().BeTrue();
        updateRes.Value!.Message.Should().Be($"El registro {agreement.Id} fue actualizado!.");

        // Below liquidated amount validation
        var invalidReq = new ModifyConvenioAmountRequest(agreement.Id, -500m);
        var invalidRes = await service.ModifyConvenioAmountLegacyAsync(20, invalidReq, "OPERADOR");
        invalidRes.IsSuccess.Should().BeFalse();
        invalidRes.Error.Should().Be("El importe  no puede ser menor al monto liquidado.");
    }

    [Fact]
    public async Task AbcMotivosCancelacion_Should_EnforceInUseLockAndManageCrud()
    {
        using var db = CreateDb("D0169_MotivosCancelacion");
        var service = CreateExecutiveService(db);

        // Add
        var addReq = new SaveCancellationReasonLegacyRequest(0, "CLIENTE CANCELA VIAJE");
        var addRes = await service.SaveCancellationReasonLegacyAsync(7, addReq, "SUPERVISOR");
        addRes.IsSuccess.Should().BeTrue();
        addRes.Value!.Message.Should().Be("Guardado Correctamente");

        int id = addRes.Value.Id!.Value;

        // Lock in-use
        var entity = await db.OperationCancellationReasonLegacyRecords.FindAsync(id);
        entity!.ComentariosSistema = "IN_USE";
        await db.SaveChangesAsync();

        // Modify locked
        var modReq = new SaveCancellationReasonLegacyRequest(id, "MODIFICADO ERROR");
        var modRes = await service.SaveCancellationReasonLegacyAsync(7, modReq, "SUPERVISOR");
        modRes.IsSuccess.Should().BeFalse();
        modRes.Error.Should().Be("El motivo de cancelación ya ha sido utilizado, no es posible modificarlo.");

        // Delete locked
        var delRes = await service.DeleteCancellationReasonLegacyAsync(id, 7, "SUPERVISOR");
        delRes.IsSuccess.Should().BeFalse();
        delRes.Error.Should().Be("El motivo de cancelación ya ha sido utilizado, no es posible eliminarlo.");
    }
}
