using System;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Vortex.Application.Dtos;
using Vortex.Application.Features.AutomatedReportsBi.Validators;
using Vortex.Application.Tenancy;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;
using Xunit;

namespace Vortex.Tests.Features;

public class SubLotD0195BiAndReqParityTests
{
    private static VortexDbContext CreateDb(string name)
    {
        var opts = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase($"{name}_{Guid.NewGuid()}")
            .Options;
        return new VortexDbContext(opts);
    }

    private static AutomatedReportsBiService CreateBiService(VortexDbContext db, int companyId)
    {
        var tenant = new Mock<ITenantContext>();
        tenant.Setup(t => t.CurrentCompanyId).Returns(companyId);
        tenant.Setup(t => t.CurrentUser).Returns("BI_TEST_USR");
        return new AutomatedReportsBiService(
            db, Mock.Of<ITenantPolicyProvider>(), tenant.Object, NullLogger<AutomatedReportsBiService>.Instance,
            new CreateAutomatedReportScheduleRequestValidator(), new EnqueueAsyncReportRequestValidator(),
            new CreateGraphicDashboardGroupRequestValidator(), new CreateGraphicDashboardItemRequestValidator(),
            new CreateAnalyticsMetricRequestValidator(), new QueueNotificationMessageRequestValidator(),
            new ExecuteBiInsightQueryRequestValidator());
    }

    [Fact]
    public async Task AbcReportesAutomaticosV1_Should_HashPortalPassword_ManageRelationsSlots_AndIsolateTenants()
    {
        using var db = CreateDb("D0195_AutoRepV1");
        var service = CreateBiService(db, 11);

        var badTenant = await service.SaveAutomaticReportV1LegacyAsync(0,
            new SaveAutomaticReportV1Request(null, "R1", "ops@vortex.test", "a@vortex.test", null, null, null, "ACTIVO", true, "usr", "Secret#123", 1, true, false, "LM"), "USR");
        badTenant.IsSuccess.Should().BeFalse();

        var created = await service.SaveAutomaticReportV1LegacyAsync(11,
            new SaveAutomaticReportV1Request(null, "Viajes Diarios", "ops@vortex.test", "a@vortex.test;b@vortex.test", "c@vortex.test", null, DateTime.UtcNow.AddHours(2), "ACTIVO", true, "portalUsr", "Secret#123", 1, true, false, "L,M,X"), "USR");
        created.IsSuccess.Should().BeTrue();
        created.Value!.VersionTag.Should().Be("V1");

        var storedExt = await db.AutomatedReportScheduleLegacyExtensions.IgnoreQueryFilters().FirstAsync(e => e.AutomatedReportScheduleId == created.Value.Id);
        storedExt.PortalPasswordSha256.Should().NotBeEmpty().And.NotContain("Secret#123");

        var relConv = await service.AddAutomaticReportRelationLegacyAsync(11, new AddAutomaticReportRelationRequest(created.Value.Id, "e_convenio_venta", 901, "Convenio Norte", "norte@vortex.test"), "USR");
        var relBen = await service.AddAutomaticReportRelationLegacyAsync(11, new AddAutomaticReportRelationRequest(created.Value.Id, "e_Beneficiarios", 502, "Beneficiario Sur", "sur@vortex.test"), "USR");
        relConv.IsSuccess.Should().BeTrue();
        relBen.IsSuccess.Should().BeTrue();

        var slot = await service.AddAutomaticReportSlotLegacyAsync(11, new AddAutomaticReportSlotRequest(created.Value.Id, "LUNES", 7, 30), "USR");
        slot.IsSuccess.Should().BeTrue();
        var dupSlot = await service.AddAutomaticReportSlotLegacyAsync(11, new AddAutomaticReportSlotRequest(created.Value.Id, "lunes", 7, 30), "USR");
        dupSlot.IsSuccess.Should().BeFalse();

        var updated = await service.SaveAutomaticReportV1LegacyAsync(11,
            new SaveAutomaticReportV1Request(created.Value.Id, "Viajes Diarios V1", "ops@vortex.test", "a@vortex.test", null, null, null, "ACTIVO", true, "portalUsr", null, 2, false, true, "L,M"), "USR");
        updated.Value!.Message.Should().Be($"El registro <b>{created.Value.Id}</b> fue actualizado!.");
        updated.Value.Relations.Should().HaveCount(2);
        updated.Value.TimeSlots.Should().ContainSingle(s => s.DayOfWeekName == "LUNES" && s.ExecutionHour == 7);

        var otherCompany = await service.GetAutomaticReportV1LegacyByIdAsync(12, created.Value.Id);
        otherCompany.IsSuccess.Should().BeFalse();

        var rmSlot = await service.RemoveAutomaticReportSlotLegacyAsync(11, slot.Value!.Id, "USR");
        rmSlot.IsSuccess.Should().BeTrue();
        var rmRel = await service.RemoveAutomaticReportRelationLegacyAsync(11, relConv.Value!.Id, "USR");
        rmRel.IsSuccess.Should().BeTrue();

        var deleted = await service.DeleteAutomaticReportLegacyAsync(11, created.Value.Id, "USR");
        deleted.Value.Should().Be("El Registro fue eliminado exitosamente");
    }

    [Fact]
    public async Task AbcReportesAutomaticosV2_Should_ValidateDuplicatesSubtype_ReorderCols_AndFormatDates()
    {
        using var db = CreateDb("D0195_AutoRepV2");
        db.GenericReportDefinitions.Add(new GenericReportDefinition { CompanyId = 21, Name = "RepGen1", ProcedureName = "usp_Rep_Test" });
        await db.SaveChangesAsync();
        var genId = await db.GenericReportDefinitions.Where(g => g.CompanyId == 21).Select(g => g.Id).FirstAsync();

        var service = CreateBiService(db, 21);
        var catalogs = await service.GetAutomaticReportV2CatalogsLegacyAsync(21);
        catalogs.Value!.GenericReports.Should().ContainSingle(g => g.Label == "RepGen1");
        catalogs.Value.ReservedWords.Should().Contain("@FechaInicial");

        var noSub = await service.SaveAutomaticReportV2LegacyAsync(21,
            new SaveAutomaticReportV2Request(null, "Facturas", "FACTURACION", "NO_CONFIGURADO", "ACTIVO", "DIARIO", "f@vortex.test", "smtp.vortex.test", 587, "smtp", "P@ss!", true, "p", "P@ss2!", true, "L,M", null), "USR");
        noSub.IsSuccess.Should().BeFalse();
        noSub.Error.Should().Contain("Subtipo reporte no configurado");

        var saved = await service.SaveAutomaticReportV2LegacyAsync(21,
            new SaveAutomaticReportV2Request(null, "Facturas", "FACTURACION", "RESUMEN", "ACTIVO", "DIARIO", "f@vortex.test", "smtp.vortex.test", 587, "smtp", "P@ss!", true, "p", "P@ss2!", true, "L,M", null), "USR");
        saved.IsSuccess.Should().BeTrue();
        saved.Value!.Message.Should().Be("Reporte guardado correctamente.");
        saved.Value.Columns.Count.Should().BeGreaterThanOrEqualTo(3);

        var dupName = await service.SaveAutomaticReportV2LegacyAsync(21,
            new SaveAutomaticReportV2Request(null, "Facturas", "FACTURACION", "RESUMEN", "ACTIVO", "DIARIO", null, null, null, null, null, false, null, null, false, null, null), "USR");
        dupName.IsSuccess.Should().BeFalse();
        dupName.Error.Should().Contain("Ya existe un reporte con el nombre <b>Facturas</b>.");

        var secondCol = saved.Value.Columns[1];
        var moved = await service.MoveAutomaticReportColumnOrderLegacyAsync(21, new MoveReportColumnOrderRequest(secondCol.Id, true), "USR");
        moved.Value![0].Id.Should().Be(secondCol.Id);

        var hidden = await service.UpdateAutomaticReportColumnShowLegacyAsync(21, new UpdateReportColumnShowRequest(secondCol.Id, false), "USR");
        hidden.Value!.ShowColumn.Should().BeFalse();
        var aliased = await service.UpdateAutomaticReportColumnAliasLegacyAsync(21, new UpdateReportColumnAliasRequest(secondCol.Id, "Razon Social"), "USR");
        aliased.Value!.ColumnAlias.Should().Be("Razon Social");

        var linked = await service.LinkGenericReportToAutomaticReportLegacyAsync(21, new LinkGenericReportRequest(saved.Value.Id, genId), "USR");
        linked.Value!.GenericReportDefinitionId.Should().Be(genId);

        var paramSaved = await service.SaveAutomaticReportGenericParamLegacyAsync(21, new SaveGenericReportParamValueRequest(saved.Value.Id, "@FechaInicial", "date", "2026-11-13"), "USR");
        paramSaved.IsSuccess.Should().BeTrue();
        paramSaved.Value!.ParameterValue.Should().Be("13/11/2026");
    }

    [Fact]
    public async Task AbcRequisicionMaterial_Should_ValidateBaseQtyQuoteCancelLocks_AndStripXmlPrefix()
    {
        using var db = CreateDb("D0195_ReqMat");
        var opBase = new OperatingBase { CompanyId = 31, Code = "MTY", Name = "Base Monterrey" };
        db.OperatingBases.Add(opBase);
        db.WarehouseMasters.Add(new WarehouseMaster { CompanyId = 31, WarehouseCode = "ALM-1", Name = "Almacen Central" });
        db.OperationalSupplyItems.Add(new OperationalSupplyItem { CompanyId = 31, ItemCode = "FIL-01", Name = "Filtro Diesel", UnitOfMeasure = "PZA", CurrentStock = 12, LastPurchasePrice = 450m });
        await db.SaveChangesAsync();

        var service = new ProcurementSupplierService(db, Mock.Of<ITenantPolicyProvider>(), NullLogger<ProcurementSupplierService>.Instance);

        var bases = await service.ListOperatingBasesLegacyAsync(31);
        bases.Value.Should().ContainSingle(b => b.Label == "Base Monterrey");
        var prods = await service.SearchMaterialRequisitionProductsLegacyAsync(31, null, "Filtro");
        prods.Value.Should().ContainSingle(p => p.ItemCode == "FIL-01" && p.CurrentStock == 12);

        var noBase = await service.SaveMaterialRequisitionHeaderLegacyAsync(31,
            new SaveMaterialRequisitionHeaderRequest(null, 0, "UNIDAD", 10, "U-10", 5, "Juan", false, 1, null, "urgente"), "REQ_USR");
        noBase.IsSuccess.Should().BeFalse();
        noBase.Error.Should().Be("El campo Base es obligatorio, por favor seleccione una base");

        var header = await service.SaveMaterialRequisitionHeaderLegacyAsync(31,
            new SaveMaterialRequisitionHeaderRequest(null, opBase.Id, "UNIDAD", 10, "u-10", 5, "juan", true, 1, null, "cambio de filtro"), "REQ_USR");
        header.IsSuccess.Should().BeTrue();
        header.Value!.Message.Should().Be($"Requisicion {header.Value.Id} Guardada");
        header.Value.Observations.Should().Be("CAMBIO DE FILTRO");

        var zeroQty = await service.SaveMaterialRequisitionItemLegacyAsync(31,
            new SaveMaterialRequisitionItemRequest(header.Value.Id, null, prods.Value[0].SupplyItemId, "filtro", 0, 1, "Almacen Central", "PZA", 450m, false, "obs"), "REQ_USR");
        zeroQty.IsSuccess.Should().BeFalse();
        zeroQty.Error.Should().Be("La cantidad debe ser mayor a cero.");

        var item = await service.SaveMaterialRequisitionItemLegacyAsync(31,
            new SaveMaterialRequisitionItemRequest(header.Value.Id, null, prods.Value[0].SupplyItemId, "filtro diesel", 3, 1, "Almacen Central", "pza", 450m, true, "entrega taller"), "REQ_USR");
        item.IsSuccess.Should().BeTrue();
        item.Value!.Description.Should().Be("FILTRO DIESEL");

        var noReqAttach = await service.AddMaterialRequisitionAttachmentLegacyAsync(31, new UploadMaterialRequisitionAttachmentRequest(0, "fact.xml", Convert.ToBase64String(Encoding.UTF8.GetBytes("<a/>"))), "REQ_USR");
        noReqAttach.Error.Should().Contain("Guardar la Reuisición antes de adjuntar");

        var rawXml = Encoding.UTF8.GetBytes("GARBAGE_PREFIX<?xml version=\"1.0\"?><Comprobante/>");
        var attach = await service.AddMaterialRequisitionAttachmentLegacyAsync(31, new UploadMaterialRequisitionAttachmentRequest(header.Value.Id, "cfdi.xml", Convert.ToBase64String(rawXml)), "REQ_USR");
        attach.IsSuccess.Should().BeTrue();
        attach.Value!.ContentType.Should().Be("application/xml");
        attach.Value.FileSizeBytes.Should().Be(Encoding.UTF8.GetByteCount("<?xml version=\"1.0\"?><Comprobante/>"));

        var dbItem = await db.SupplyRequisitionItems.FirstAsync(i => i.Id == item.Value.Id);
        dbItem.QuantityDispensed = 1m;
        await db.SaveChangesAsync();

        var blockedCancel = await service.CancelMaterialRequisitionLegacyAsync(31, header.Value.Id, "REQ_USR");
        blockedCancel.IsSuccess.Should().BeFalse();
        blockedCancel.Error.Should().Contain("Imposible eliminar");

        var delAttach = await service.DeleteMaterialRequisitionAttachmentLegacyAsync(31, attach.Value.Id, "REQ_USR");
        delAttach.Value.Should().Be("Documento Eliminado.");
        var finished = await service.FinishMaterialRequisitionLegacyAsync(31, header.Value.Id, "REQ_USR");
        finished.Value.Should().Be("Solicitud Enviada.");
    }
}
