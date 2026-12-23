using System;
using System.Linq;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Vortex.Application.Dtos;
using Vortex.Application.Features.BeneficiaryMaster.Dtos;
using Vortex.Application.Features.BeneficiaryMaster.Validators;
using Vortex.Application.Features.RouteHighway.Dtos;
using Vortex.Application.Features.RouteHighway.Validators;
using Vortex.Application.Features.ServiceDesk.Dtos;
using Vortex.Application.Features.ServiceDesk.Validators;
using Vortex.Application.Features.TireLifecycle.Dtos;
using Vortex.Application.Features.TireLifecycle.Validators;
using Vortex.Application.Tenancy;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Policies;
using Vortex.Infrastructure.Services;
using Xunit;

namespace Vortex.Tests.Features;

public class SubLotD0128ParityTests
{
    private VortexDbContext CreateDbContext(string name)
    {
        var options = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase($"{name}_{Guid.NewGuid()}")
            .Options;
        return new VortexDbContext(options);
    }

    [Fact]
    public async Task AbcClasificacionAccesoriosHerramientas_Should_ManageTipoAndSubTipoCatalogs()
    {
        using var db = CreateDbContext("D0128_Accessories");
        var service = new FleetAccessoryAndEquipmentService(
            db,
            new Mock<ITenantPolicyProvider>().Object,
            new CreateFleetAccessoryValidator(),
            new UpdateFleetAccessoryValidator(),
            new AssignAccessoryValidator(),
            new TransferAccessoryValidator(),
            new ReturnAccessoryValidator(),
            new RecordInspectionComplianceValidator());

        var val = await new SaveFleetAccessoryClassificationRequestValidator()
            .ValidateAsync(new SaveFleetAccessoryClassificationRequest(0, "TIPO", string.Empty, "usr"));
        val.IsValid.Should().BeFalse();
        val.Errors.Should().Contain(e => e.ErrorMessage == "El campo Nombre es obligatorio.");

        var tipo = await service.SaveAccessoryClassificationAsync(
            2,
            new SaveFleetAccessoryClassificationRequest(0, "TIPO", "Herramienta Hidráulica", "usr"),
            "usr");
        tipo.IsSuccess.Should().BeTrue();
        tipo.Value.Message.Should().Be("Registro guardado correctamente.");

        var subTipo = await service.SaveAccessoryClassificationAsync(
            2,
            new SaveFleetAccessoryClassificationRequest(0, "SUBTIPO", "Gato 20 Toneladas", "usr"),
            "usr");
        subTipo.IsSuccess.Should().BeTrue();

        var onlySubTipos = await service.GetAccessoryClassificationsAsync(2, "SUBTIPO");
        onlySubTipos.Should().HaveCount(1);
        onlySubTipos[0].Name.Should().Be("Gato 20 Toneladas");

        var deleted = await service.DeleteAccessoryClassificationAsync(2, tipo.Value.Id, "usr");
        deleted.IsSuccess.Should().BeTrue();
        deleted.Value.Should().Be("Registro eliminado correctamente.");
    }

    [Fact]
    public async Task AbcClasificacionContactos_Should_SaveUppercaseUpdateAndDelete()
    {
        using var db = CreateDbContext("D0128_ContactClass");
        var pp = new Mock<ITenantPolicyProvider>();
        pp.Setup(p => p.GetPolicy<IBeneficiaryMasterPolicy>(It.IsAny<int>()))
            .Returns(new DefaultBeneficiaryMasterPolicy());

        var service = new BeneficiaryMasterService(db, pp.Object);

        var val = await new SaveContactClassificationRequestValidator()
            .ValidateAsync(new SaveContactClassificationRequest(0, string.Empty, 3, "usr"));
        val.IsValid.Should().BeFalse();

        var saved = await service.SaveContactClassificationAsync(
            3,
            new SaveContactClassificationRequest(0, "facturacion y cobranza", 3, "usr"),
            "usr");
        saved.IsSuccess.Should().BeTrue();
        saved.Value.Description.Should().Be("FACTURACION Y COBRANZA");
        saved.Value.Message.Should().Be("Clasificacion Guardada Correctamente");

        var deleted = await service.DeleteContactClassificationAsync(saved.Value.Id, 3, "usr");
        deleted.IsSuccess.Should().BeTrue();
        deleted.Value.Should().Be("Clasificacion Eliminada Correctamente");
    }

    [Fact]
    public async Task AbcClasificacionDeDanios_Should_CreateUpdateAndSoftDeleteDamageType()
    {
        using var db = CreateDbContext("D0128_TireDamage");
        var tenant = new Mock<ITenantContext>();
        tenant.Setup(t => t.CurrentCompanyId).Returns(4);

        var service = new TireLifecycleService(
            db,
            new Mock<ITenantPolicyProvider>().Object,
            tenant.Object,
            NullLogger<TireLifecycleService>.Instance,
            new CreateTireMasterValidator(),
            new MountTireValidator(),
            new UnmountTireValidator(),
            new RecordTireLifecycleInspectionValidator(),
            new CreateRetreadOrderValidator(),
            new ReceiveRetreadOrderValidator(),
            new ScrapTireValidator());

        var saved = await service.SaveLegacyDamageTypeAsync(
            new SaveLegacyTireDamageClassificationRequest(0, "corte lateral", "Daño por banqueta", null, "ALTO", true, "llantas_usr"),
            "llantas_usr");
        saved.IsSuccess.Should().BeTrue();
        saved.Value.Name.Should().Be("CORTE LATERAL");
        saved.Value.Message.Should().Be("La clasificacion de Daño se Agregó Correctamente");

        var updated = await service.SaveLegacyDamageTypeAsync(
            new SaveLegacyTireDamageClassificationRequest(saved.Value.Id, "corte lateral severo", "Requiere desmonte", null, "CRITICO", true, "llantas_usr"),
            "llantas_usr");
        updated.IsSuccess.Should().BeTrue();
        updated.Value.Name.Should().Be("CORTE LATERAL SEVERO");

        var deleted = await service.DeleteLegacyDamageTypeAsync(saved.Value.Id, "llantas_usr");
        deleted.IsSuccess.Should().BeTrue();
        deleted.Value.Should().Be("¡El Registro se ha Eliminado!");
    }

    [Fact]
    public async Task AbcClasificacionesMovimientosTramo_Should_UppercaseValidateDuplicateAndDelete()
    {
        using var db = CreateDbContext("D0128_MovTramo");
        var tenant = new Mock<ITenantContext>();
        tenant.Setup(t => t.CurrentCompanyId).Returns(5);

        var service = new RouteHighwayService(
            db,
            tenant.Object,
            new Mock<ITenantPolicyProvider>().Object,
            new CreateOrUpdateHighwaySegmentValidator(),
            new CreateOrUpdateGeographicLocalityValidator(),
            new RegisterMovementClassificationValidator(),
            new RegisterTrajectoryGeometryValidator(),
            new CreateHighwayRouteCheckpointValidator(),
            NullLogger<RouteHighwayService>.Instance);

        var val = await new SaveLegacySegmentMovementClassificationValidator()
            .ValidateAsync(new SaveLegacySegmentMovementClassificationRequest(0, string.Empty, "ops"));
        val.IsValid.Should().BeFalse();
        val.Errors.Should().Contain(e => e.ErrorMessage == "El campo Nombre es requerido");

        var created = await service.SaveLegacyMovementClassificationAsync(
            new SaveLegacySegmentMovementClassificationRequest(0, "cruce fronterizo cargado", "ops"),
            "ops");
        created.IsSuccess.Should().BeTrue();
        created.Value.StatusCode.Should().Be(200);
        created.Value.Name.Should().Be("CRUCE FRONTERIZO CARGADO");
        created.Value.Message.Should().Be("Registro guardado exitosamente");

        var updated = await service.SaveLegacyMovementClassificationAsync(
            new SaveLegacySegmentMovementClassificationRequest(created.Value.Id, "cruce fronterizo full", "ops"),
            "ops");
        updated.IsSuccess.Should().BeTrue();
        updated.Value.Message.Should().Be("Registro actualizado exitosamente");

        var emptyDel = await service.DeleteLegacyMovementClassificationAsync(0, "ops");
        emptyDel.IsFailure.Should().BeTrue();
        emptyDel.Error.Should().Be("Seleccione un registro para eliminar");

        var deleted = await service.DeleteLegacyMovementClassificationAsync(created.Value.Id, "ops");
        deleted.IsSuccess.Should().BeTrue();
        deleted.Value.Should().Be("Registro eliminado exitosamente");
    }

    [Fact]
    public async Task AbcClasificacionModulos_Should_ValidateSaveFilterPagedAndSoftDelete()
    {
        using var db = CreateDbContext("D0128_Modulos");
        var service = new ServiceDeskService(db, new Mock<ITenantPolicyProvider>().Object);

        var val = await new SaveLegacyModuleClassificationValidator()
            .ValidateAsync(new SaveLegacyModuleClassificationRequest(0, string.Empty, string.Empty, "it"));
        val.IsValid.Should().BeFalse();
        val.Errors.Should().Contain(e => e.ErrorMessage == "La clave es requerida.");
        val.Errors.Should().Contain(e => e.ErrorMessage == "La Descripción es requerida.");

        var saved = await service.SaveLegacyModuleClassificationAsync(
            6,
            new SaveLegacyModuleClassificationRequest(0, "MOD-DESP", "Despacho Logístico", "it_admin"),
            "it_admin");
        saved.IsSuccess.Should().BeTrue();
        saved.Value.Message.Should().Be($"El registro <b>{saved.Value.Id}</b> fue Agregado!.");

        var paged = await service.GetModuleClassificationsPagedAsync(6, 0, 10, null, "MOD-DESP", null);
        paged.IsSuccess.Should().BeTrue();
        paged.Value.Items.Should().HaveCount(1);

        var deleted = await service.DeleteLegacyModuleClassificationAsync(6, saved.Value.Id, "it_admin");
        deleted.IsSuccess.Should().BeTrue();
        deleted.Value.Should().Be($"El registro <b>{saved.Value.Id}</b> fue Eliminado!.");
    }
}
