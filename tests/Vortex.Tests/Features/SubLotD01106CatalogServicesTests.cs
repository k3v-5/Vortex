using System;
using System.Linq;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Vortex.Application.Dtos;
using Vortex.Application.Tenancy;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;
using Xunit;

namespace Vortex.Tests.Features;

public class SubLotD01106CatalogServicesTests
{
    private static (VortexDbContext db, ITenantContext tenant) CreateDb(string prefix, int companyId = 1)
    {
        var tenantMock = new Mock<ITenantContext>();
        tenantMock.Setup(t => t.CurrentCompanyId).Returns(companyId);
        var options = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase($"{prefix}_{Guid.NewGuid()}")
            .Options;
        return (new VortexDbContext(options, tenantMock.Object), tenantMock.Object);
    }

    [Fact]
    public async Task CargoTypes_ShouldCreateUpdateSearchBlockDuplicatesAndSoftDelete()
    {
        var (db, _) = CreateDb("SubLotD01106_Cargo");
        await using var _ = db;
        var svc = new FleetEquipmentTaxonomyService(
            db,
            Mock.Of<ITenantPolicyProvider>(),
            NullLogger<FleetEquipmentTaxonomyService>.Instance);

        var created = await svc.SaveCargoTypeLegacyAsync(
            1, new SaveCargoTypeLegacyRequest(null, 1, "Caja Refrigerada", null, "78101802"), "ADMIN");
        created.IsSuccess.Should().BeTrue();
        created.Value.Code.Should().Be("CAJA_REFRIGERADA");

        var dup = await svc.SaveCargoTypeLegacyAsync(
            1, new SaveCargoTypeLegacyRequest(null, 1, "  caja refrigerada "), "ADMIN");
        dup.IsSuccess.Should().BeFalse();
        dup.ErrorCode.Should().Be("CONFLICT");

        var updated = await svc.SaveCargoTypeLegacyAsync(
            1, new SaveCargoTypeLegacyRequest(created.Value.Id, 1, "Contenedor 40", "CONT_40", "78101806"), "ADMIN");
        updated.IsSuccess.Should().BeTrue();
        updated.Value.Code.Should().Be("CONT_40");

        var listed = await svc.ListCargoTypesLegacyAsync(1, "40");
        listed.IsSuccess.Should().BeTrue();
        listed.Value.Should().ContainSingle(x => x.Id == created.Value.Id && x.Nombre == "Contenedor 40");

        var fetched = await svc.GetCargoTypeByIdLegacyAsync(1, created.Value.Id);
        fetched.IsSuccess.Should().BeTrue();

        var crossTenant = await svc.GetCargoTypeByIdLegacyAsync(2, created.Value.Id);
        crossTenant.IsSuccess.Should().BeFalse();
        crossTenant.ErrorCode.Should().Be("NOT_FOUND");

        var deleted = await svc.DeleteCargoTypeLegacyAsync(1, created.Value.Id, "ADMIN");
        deleted.IsSuccess.Should().BeTrue();

        var afterDelete = await svc.GetCargoTypeByIdLegacyAsync(1, created.Value.Id);
        afterDelete.IsSuccess.Should().BeFalse();
    }

    [Fact]
    public async Task TripClosureTypes_ShouldCrudAndBlockDeleteWhenLinkedToTrip()
    {
        var (db, _) = CreateDb("SubLotD01106_Closure");
        await using var _ = db;
        var svc = new TripProfitabilityService(db, Mock.Of<ITenantPolicyProvider>());

        var created = await svc.SaveClosureTypeLegacyAsync(
            1, new SaveTripClosureTypeLegacyRequest(null, 1, "Cierre Normal", null, "Sin incidencias", true, false), "ADMIN");
        created.IsSuccess.Should().BeTrue();
        created.Value.Code.Should().Be("CIERRE_NORMAL");

        var dup = await svc.SaveClosureTypeLegacyAsync(
            1, new SaveTripClosureTypeLegacyRequest(null, 1, "cierre normal"), "ADMIN");
        dup.IsSuccess.Should().BeFalse();
        dup.ErrorCode.Should().Be("CONFLICT");

        var updated = await svc.SaveClosureTypeLegacyAsync(
            1, new SaveTripClosureTypeLegacyRequest(created.Value.Id, 1, "Cierre Auditado", null, "Revisado", true, true), "ADMIN");
        updated.IsSuccess.Should().BeTrue();
        updated.Value.DeductsOperatingBonus.Should().BeTrue();

        db.TripProfitabilities.Add(new TripProfitabilityAnalysis
        {
            CompanyId = 1,
            TripFolio = "V-106001",
            CustomerName = "Cliente Prueba",
            Origin = "MTY",
            Destination = "GDL",
            TractorUnitCode = "TR-01",
            DriverFullName = "Operador Uno",
            ClosureTypeId = created.Value.Id
        });
        await db.SaveChangesAsync();

        var blocked = await svc.DeleteClosureTypeLegacyAsync(1, created.Value.Id, "ADMIN");
        blocked.IsSuccess.Should().BeFalse();
        blocked.ErrorCode.Should().Be("CONFLICT");
    }

    [Fact]
    public async Task ComputerTypes_ShouldUppercaseDescriptionGenerateNonCollidingCodeAndBlockDeleteIfInUse()
    {
        var (db, _) = CreateDb("SubLotD01106_Computer");
        await using var _ = db;
        var svc = new ItAssetsService(db, Mock.Of<ITenantPolicyProvider>(), NullLogger<ItAssetsService>.Instance);

        var created = await svc.SaveComputerTypeLegacyAsync(
            1, new SaveComputerEquipmentTypeLegacyRequest(null, 1, "  laptop workstation "), "ADMIN");
        created.IsSuccess.Should().BeTrue();
        created.Value.Descripcion.Should().Be("LAPTOP WORKSTATION");
        created.Value.Code.Should().Be("LAPTOP_WORKSTATION");

        var deleted = await svc.DeleteComputerTypeLegacyAsync(1, created.Value.Id, "ADMIN");
        deleted.IsSuccess.Should().BeTrue();

        var recreated = await svc.SaveComputerTypeLegacyAsync(
            1, new SaveComputerEquipmentTypeLegacyRequest(null, 1, "Laptop Workstation"), "ADMIN");
        recreated.IsSuccess.Should().BeTrue();
        recreated.Value.Code.Should().NotBe(created.Value.Code);

        db.ComputerAssets.Add(new ComputerAsset
        {
            CompanyId = 1,
            SerialNumber = "SN-106-A",
            Brand = "Dell",
            Model = "Precision",
            ComputerTypeId = recreated.Value.Id
        });
        await db.SaveChangesAsync();

        var blocked = await svc.DeleteComputerTypeLegacyAsync(1, recreated.Value.Id, "ADMIN");
        blocked.IsSuccess.Should().BeFalse();
        blocked.ErrorCode.Should().Be("CONFLICT");
    }

    [Fact]
    public async Task TrafficIncidentTypes_ShouldEnforceExactLinkedReportDeleteMessage()
    {
        var (db, tenant) = CreateDb("SubLotD01106_TrafficInc");
        await using var _ = db;
        var svc = new TripOperationalIncidentService(
            db,
            tenant,
            Mock.Of<ITenantPolicyProvider>(),
            NullLogger<TripOperationalIncidentService>.Instance);

        var created = await svc.SaveTrafficIncidentTypeLegacyAsync(
            1, new SaveTrafficIncidentTypeLegacyRequest(null, 1, "Retraso Aduana", "Demora en cruce fronterizo"), "ADMIN");
        created.IsSuccess.Should().BeTrue();

        var dup = await svc.SaveTrafficIncidentTypeLegacyAsync(
            1, new SaveTrafficIncidentTypeLegacyRequest(null, 1, "retraso aduana", "Otra desc"), "ADMIN");
        dup.IsSuccess.Should().BeFalse();
        dup.ErrorCode.Should().Be("CONFLICT");

        db.TripIncidentLegacyExtensions.Add(new TripIncidentLegacyExtension
        {
            CompanyId = 1,
            TrafficIncidentTypeId = created.Value.Id
        });
        await db.SaveChangesAsync();

        var blocked = await svc.DeleteTrafficIncidentTypeLegacyAsync(1, created.Value.Id, "ADMIN");
        blocked.IsSuccess.Should().BeFalse();
        blocked.ErrorCode.Should().Be("CONFLICT");
        blocked.Error.Should().Be("No se puede eliminar el registro ya que esta ligado a un reporte de incidencia");
    }

    [Fact]
    public async Task OperationsIncidentTypes_ShouldValidateCodeNameUniquenessAndLinkedFaultNotice()
    {
        var (db, _) = CreateDb("SubLotD01106_OpsInc");
        await using var _ = db;
        var svc = new FleetPreventiveMaintenanceService(db, Mock.Of<ITenantPolicyProvider>());

        var created = await svc.SaveOperationsIncidentTypeLegacyAsync(
            1, new SaveOperationsIncidentTypeLegacyRequest(null, 1, " op-106 ", "Falla Electrica", "Corto en arnes"), "ADMIN");
        created.IsSuccess.Should().BeTrue();
        created.Value.Codigo.Should().Be("OP-106");

        var dupCode = await svc.SaveOperationsIncidentTypeLegacyAsync(
            1, new SaveOperationsIncidentTypeLegacyRequest(null, 1, "OP-106", "Otro Nombre", "Otra desc"), "ADMIN");
        dupCode.IsSuccess.Should().BeFalse();
        dupCode.ErrorCode.Should().Be("CONFLICT");

        var dupName = await svc.SaveOperationsIncidentTypeLegacyAsync(
            1, new SaveOperationsIncidentTypeLegacyRequest(null, 1, "OP-107", "falla electrica", "Otra desc"), "ADMIN");
        dupName.IsSuccess.Should().BeFalse();
        dupName.ErrorCode.Should().Be("CONFLICT");

        db.WorkshopNoticeOfFaultLegacyExtensions.Add(new WorkshopNoticeOfFaultLegacyExtension
        {
            CompanyId = 1,
            OperationsIncidentId = created.Value.Id,
            OperationsIncidentName = created.Value.Nombre
        });
        await db.SaveChangesAsync();

        var blocked = await svc.DeleteOperationsIncidentTypeLegacyAsync(1, created.Value.Id, "ADMIN");
        blocked.IsSuccess.Should().BeFalse();
        blocked.ErrorCode.Should().Be("CONFLICT");
    }
}
