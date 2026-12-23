using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Vortex.Application.Dtos;
using Vortex.Application.Features.TireLifecycle.Validators;
using Vortex.Application.Tenancy;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Policies;
using Vortex.Infrastructure.Services;
using Xunit;

namespace Vortex.Tests.Features;

public class SubLotD0165ParityTests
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

    [Fact]
    public async Task ValidateTireUniqueFolio_And_DuplicateCode_ReturnsLegacyErrors()
    {
        var db = CreateDb("TireParity_FolioCheck_" + Guid.NewGuid());
        const int companyId = 15;
        var service = CreateTireService(db, companyId);

        // Pre-insert existing tire asset
        await service.SaveTireAssetLegacyAsync(companyId, new SaveTireAssetLegacyRequest(
            Id: null,
            Consecutivo: 1001,
            Codigo: "LL-1001",
            Serie: "MICHELIN-XZE",
            Mes: "11",
            Anio: "26",
            FechaCompra: DateTime.UtcNow.AddMonths(-1),
            FechaAlta: DateTime.UtcNow,
            IdTipoLlanta: 1,
            TipoNombre: "Direccional",
            IdFactura: 99,
            IdProveedor: 10,
            NombreProveedor: "Llantas del Norte SA",
            IdTipoDibujo: 2,
            IdTipoUso: 1,
            Costo: 8500m,
            Profundidad: 24,
            IdEstatus: 1,
            IdCondicion: 1,
            IdAlmacen: 3,
            IdUnidadAsignada: null,
            UnidadNombre: null,
            UnidadTipo: null,
            Posicion: null,
            Kms: 0m,
            KmsVida: 120000m,
            Dot: "DOT2624",
            Observaciones: "Llanta inicial"
        ), "TEST_USER");

        // 1. Folio validation check
        var usedCheck = await service.ValidateTireUniqueFolioLegacyAsync(companyId, 1001);
        usedCheck.IsSuccess.Should().BeTrue();
        usedCheck.Value.IsFolioUsed.Should().BeTrue();
        usedCheck.Value.Message.Should().Contain("El Folio que ha elegido ya existe");

        var freeCheck = await service.ValidateTireUniqueFolioLegacyAsync(companyId, 1002);
        freeCheck.IsSuccess.Should().BeTrue();
        freeCheck.Value.IsFolioUsed.Should().BeFalse();

        // 2. Attempt saving with existing folio
        var duplicateFolioResult = await service.SaveTireAssetLegacyAsync(companyId, new SaveTireAssetLegacyRequest(
            Id: null,
            Consecutivo: 1001,
            Codigo: "LL-1002",
            Serie: "GOODYEAR-KMAX",
            Mes: "11",
            Anio: "26",
            FechaCompra: DateTime.UtcNow,
            FechaAlta: DateTime.UtcNow,
            IdTipoLlanta: 1,
            TipoNombre: "Tracción",
            IdFactura: 100,
            IdProveedor: 10,
            NombreProveedor: "Llantas del Norte SA",
            IdTipoDibujo: 1,
            IdTipoUso: 1,
            Costo: 7900m,
            Profundidad: 26,
            IdEstatus: 1,
            IdCondicion: 1,
            IdAlmacen: 3,
            IdUnidadAsignada: null,
            UnidadNombre: null,
            UnidadTipo: null,
            Posicion: null,
            Kms: 0m,
            KmsVida: 100000m,
            Dot: "DOT2625",
            Observaciones: "Intento duplicado"
        ), "TEST_USER");

        duplicateFolioResult.IsSuccess.Should().BeFalse();
        duplicateFolioResult.Error.Should().Contain("El Folio que ha elegido ya existe");

        // 3. Attempt saving with different folio but duplicate Code
        var duplicateCodeResult = await service.SaveTireAssetLegacyAsync(companyId, new SaveTireAssetLegacyRequest(
            Id: null,
            Consecutivo: 1003,
            Codigo: "LL-1001", // Duplicate code
            Serie: "BRIDGESTONE-R268",
            Mes: "11",
            Anio: "26",
            FechaCompra: DateTime.UtcNow,
            FechaAlta: DateTime.UtcNow,
            IdTipoLlanta: 1,
            TipoNombre: "Direccional",
            IdFactura: 101,
            IdProveedor: 10,
            NombreProveedor: "Llantas del Norte SA",
            IdTipoDibujo: 1,
            IdTipoUso: 1,
            Costo: 8200m,
            Profundidad: 22,
            IdEstatus: 1,
            IdCondicion: 1,
            IdAlmacen: 3,
            IdUnidadAsignada: null,
            UnidadNombre: null,
            UnidadTipo: null,
            Posicion: null,
            Kms: 0m,
            KmsVida: 110000m,
            Dot: "DOT2626",
            Observaciones: "Codigo duplicado"
        ), "TEST_USER");

        duplicateCodeResult.IsSuccess.Should().BeFalse();
        duplicateCodeResult.Error.Should().Contain("El codigo que ha elegido ya existe");
    }

    [Fact]
    public async Task SaveTireAsset_And_AutoConsecutive_Succeeds_And_DeletesWithLegacyMessage()
    {
        var db = CreateDb("TireParity_AutoConsecutive_" + Guid.NewGuid());
        const int companyId = 22;
        var service = CreateTireService(db, companyId);

        // Check initial consecutive
        var initConsecutive = await service.GetTireLastConsecutiveLegacyAsync(companyId);
        initConsecutive.IsSuccess.Should().BeTrue();
        initConsecutive.Value.LastConsecutiveNumber.Should().Be(1);

        // Save valid tire
        var saveResult = await service.SaveTireAssetLegacyAsync(companyId, new SaveTireAssetLegacyRequest(
            Id: null,
            Consecutivo: 1,
            Codigo: "LL-0001",
            Serie: "MICHELIN-XZY",
            Mes: "11",
            Anio: "26",
            FechaCompra: DateTime.UtcNow,
            FechaAlta: DateTime.UtcNow,
            IdTipoLlanta: 2,
            TipoNombre: "Toda Posición",
            IdFactura: 50,
            IdProveedor: 5,
            NombreProveedor: "Comercializadora de Llantas SA",
            IdTipoDibujo: 1,
            IdTipoUso: 2,
            Costo: 9500m,
            Profundidad: 28,
            IdEstatus: 1,
            IdCondicion: 1,
            IdAlmacen: 1,
            IdUnidadAsignada: 101,
            UnidadNombre: "TR-01",
            UnidadTipo: "Tractocamión",
            Posicion: "1",
            Kms: 1500m,
            KmsVida: 150000m,
            Dot: "DOT3024",
            Observaciones: "Montada nueva"
        ), "OPERATOR_USER");

        saveResult.IsSuccess.Should().BeTrue();
        saveResult.Value.Consecutivo.Should().Be(1);
        saveResult.Value.Codigo.Should().Be("LL-0001");

        // Consecutive now increments
        var nextConsecutive = await service.GetTireLastConsecutiveLegacyAsync(companyId);
        nextConsecutive.IsSuccess.Should().BeTrue();
        nextConsecutive.Value.LastConsecutiveNumber.Should().Be(2);

        // Delete tire asset
        var deleteResult = await service.DeleteTireAssetLegacyAsync(companyId, saveResult.Value.Id, "ADMIN_USER");
        deleteResult.IsSuccess.Should().BeTrue();
        deleteResult.Value.Should().Be("Se eliminó la llanta");

        // Verify soft-deleted
        var lookup = await service.GetTireAssetLegacyByIdAsync(companyId, saveResult.Value.Id);
        lookup.IsSuccess.Should().BeFalse();
    }

    [Fact]
    public async Task BulkUploadTires_WithUploadValidOnly_InsertsValidAndReportsErrors()
    {
        var db = CreateDb("TireParity_BulkUpload_" + Guid.NewGuid());
        const int companyId = 44;
        var service = CreateTireService(db, companyId);

        var list = new List<SaveTireAssetLegacyRequest>
        {
            new(null, 501, "LL-501", "MICHELIN", "11", "26", DateTime.UtcNow, DateTime.UtcNow, 1, "Dir", 1, 1, "Prov", 1, 1, 5000m, 20, 1, 1, 1, null, null, null, null, 0, 100000, "DOT1", null),
            new(null, 502, "LL-502", "BRIDGESTONE", "11", "26", DateTime.UtcNow, DateTime.UtcNow, 1, "Dir", 1, 1, "Prov", 1, 1, 5200m, 22, 1, 1, 1, null, null, null, null, 0, 100000, "DOT2", null),
            new(null, 501, "LL-503", "GOODYEAR", "11", "26", DateTime.UtcNow, DateTime.UtcNow, 1, "Dir", 1, 1, "Prov", 1, 1, 5300m, 24, 1, 1, 1, null, null, null, null, 0, 100000, "DOT3", null) // Duplicate folio 501
        };

        // 1. Upload valid only = true
        var bulkResult = await service.BulkUploadTiresLegacyAsync(companyId, new BulkUploadTiresLegacyRequest(list, UploadValidOnly: true), "BULK_USER");
        bulkResult.IsSuccess.Should().BeTrue();
        bulkResult.Value.TotalProcessed.Should().Be(3);
        bulkResult.Value.InsertedCount.Should().Be(2);
        bulkResult.Value.Errors.Should().HaveCount(1);
        bulkResult.Value.Errors[0].Should().Contain("Folio 501");
    }

    [Fact]
    public async Task TireRetreadOrder_BatchLifecycle_And_Cancellation()
    {
        var db = CreateDb("TireParity_RetreadLifecycle_" + Guid.NewGuid());
        const int companyId = 55;
        var service = CreateTireService(db, companyId);

        // 1. Create retread batch
        var saveOrder = await service.SaveTireRetreadOrderLegacyAsync(companyId, new SaveTireRetreadOrderLegacyRequest(
            Id: null,
            BatchToken: "BATCH-RETREAD-001",
            FechaRenovado: DateTime.UtcNow,
            HoraRenovado: "14:30",
            IdProveedor: 12,
            RazonProveedor: "Renovadora de Neumáticos SA",
            TipoRenovado: "BANDAG",
            TotalAmount: 18500m,
            Observaciones: "Lote de 4 cascos"
        ), "SUPERVISOR");

        saveOrder.IsSuccess.Should().BeTrue();
        saveOrder.Value.BatchToken.Should().Be("BATCH-RETREAD-001");
        saveOrder.Value.Status.Should().Be("ACTIVO");

        // 2. Add 2 items to batch
        var item1 = await service.AddTireRetreadDetailItemLegacyAsync(companyId, new AddTireRetreadDetailItemRequest(
            BatchToken: "BATCH-RETREAD-001",
            TireId: 201,
            TireCode: "LL-201",
            Cost: 4500m,
            DepthBefore32nds: 4,
            DepthAfter32nds: 22,
            Observations: "Piso nuevo BDL"
        ), "SUPERVISOR");

        var item2 = await service.AddTireRetreadDetailItemLegacyAsync(companyId, new AddTireRetreadDetailItemRequest(
            BatchToken: "BATCH-RETREAD-001",
            TireId: 202,
            TireCode: "LL-202",
            Cost: 4500m,
            DepthBefore32nds: 3,
            DepthAfter32nds: 22,
            Observations: "Piso nuevo BDL"
        ), "SUPERVISOR");

        item1.IsSuccess.Should().BeTrue();
        item2.IsSuccess.Should().BeTrue();

        // 3. Query order by token
        var queried = await service.GetTireRetreadOrderByTokenLegacyAsync(companyId, "BATCH-RETREAD-001");
        queried.IsSuccess.Should().BeTrue();
        queried.Value.Items.Should().HaveCount(2);

        // 4. Delete one item
        var delItem = await service.DeleteTireRetreadDetailItemLegacyAsync(companyId, item2.Value.Id, "SUPERVISOR");
        delItem.IsSuccess.Should().BeTrue();
        delItem.Value.Should().Contain("Eliminado");

        // 5. Cancel batch
        var cancel = await service.CancelTireRetreadOrderLegacyAsync(companyId, saveOrder.Value.Id, "SUPERVISOR");
        cancel.IsSuccess.Should().BeTrue();
        cancel.Value.Should().Be("El registro fue Cancelado corectamente.");

        var recheck = await service.GetTireRetreadOrderByIdLegacyAsync(companyId, saveOrder.Value.Id);
        recheck.IsSuccess.Should().BeTrue();
        recheck.Value.Status.Should().Be("CANCELADO");
    }

    [Fact]
    public async Task TireBrandModelAssignment_And_Conditions_CRUD_And_LegacyAudit()
    {
        var db = CreateDb("TireParity_BrandsAndConditions_" + Guid.NewGuid());
        const int companyId = 66;
        var service = CreateTireService(db, companyId);

        // 1. Save brand model assignment
        var saveBrand = await service.SaveTireBrandAssignmentLegacyAsync(companyId, new SaveTireBrandModelAssignmentLegacyRequest(
            Id: null,
            IdMarca: 1,
            Marca: "MICHELIN",
            IdModelo: 10,
            Modelo: "X-LINE ENERGY D",
            IdMedida: 3,
            Medida: "295/75R22.5",
            NumeroDeLlanta: 88,
            SerieMarca: "MICH-88-A",
            Costo: 9800m,
            FechaCompra: DateTime.UtcNow,
            IdUnidadActual: 205,
            TipoUnidadActual: "Tracto",
            IdPosicionActual: 4,
            KmsRecorridos: 50000m,
            CondicionDeEntrada: "NUEVA",
            IdProfundidadInicial: 26,
            TipoPiso: "TRACCION",
            Observaciones: "Asignación inicial de prueba",
            SerieControl: "CTRL-88",
            Dot: "DOT4425"
        ), "ADMIN_TIRES");

        saveBrand.IsSuccess.Should().BeTrue();
        saveBrand.Value.Marca.Should().Be("MICHELIN");
        saveBrand.Value.NumeroDeLlanta.Should().Be(88);

        // 2. Delete brand assignment
        var delBrand = await service.DeleteTireBrandAssignmentLegacyAsync(companyId, saveBrand.Value.Id, "ADMIN_TIRES");
        delBrand.IsSuccess.Should().BeTrue();
        delBrand.Value.Should().Be("El Registro fue eliminado exitosamente");

        // 3. Save condition catalog
        var saveCond = await service.SaveTireConditionLegacyAsync(companyId, new SaveTireConditionLegacyRequest(
            ConditionCode: "SEMINUEVA_PISO_ALTO",
            ConditionName: "Seminueva Piso Alto",
            Description: "Llanta con más del 70% de vida útil remanente"
        ), "ADMIN_TIRES");

        saveCond.IsSuccess.Should().BeTrue();
        saveCond.Value.ConditionCode.Should().Be("SEMINUEVA_PISO_ALTO");

        var conditions = await service.ListTireConditionsLegacyAsync(companyId);
        conditions.IsSuccess.Should().BeTrue();
        conditions.Value.Should().Contain(x => x.ConditionCode == "SEMINUEVA_PISO_ALTO");
    }
}
