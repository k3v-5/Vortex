using System;
using System.Linq;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Vortex.Application.Dtos;
using Vortex.Application.Features.BillingAndSat.DTOs;
using Vortex.Application.Tenancy;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;
using Xunit;

namespace Vortex.Tests.Features;

public class SubLotD0183ParityTests
{
    private static VortexDbContext CreateDb(string name)
    {
        var options = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase($"{name}_{Guid.NewGuid()}")
            .Options;
        return new VortexDbContext(options);
    }

    [Fact]
    public async Task AbcNotaCreditoCompleto_ManagesAutomaticConceptAndCreditNoteGeneration()
    {
        using var db = CreateDb("D0183_NC_Completo");
        var policyMock = new Mock<IBillingAndSatPaymentPolicy>();
        policyMock.Setup(p => p.ComputeDigitalSeal(It.IsAny<string>(), It.IsAny<decimal>(), It.IsAny<string>(), It.IsAny<DateTime>()))
            .Returns("SEAL_NC_COMPLETO_SHA256");
        policyMock.Setup(p => p.RequiresDualAuthorizationForCreditNotes(It.IsAny<int>(), It.IsAny<decimal>()))
            .Returns(false);
        policyMock.Setup(p => p.DefaultSatRelationTypeForCreditNote(It.IsAny<int>()))
            .Returns("01");

        var tenantMock = new Mock<ITenantPolicyProvider>();
        tenantMock.Setup(t => t.GetPolicy<IBillingAndSatPaymentPolicy>(It.IsAny<int>()))
            .Returns(policyMock.Object);

        var service = new BillingAndSatPaymentService(db, tenantMock.Object, NullLogger<BillingAndSatPaymentService>.Instance);

        // Automatic default concept resolution (stp_NotaCredito_ConceptoAutomatico_Consulta)
        var autoConcept = await service.GetCreditNoteAutomaticConceptLegacyAsync(1);
        autoConcept.IsSuccess.Should().BeTrue();
        autoConcept.Value!.SatProductServiceCode.Should().Be("84111506");
        autoConcept.Value.ConceptName.Should().Be("DEVOLUCIÓN, DESCUENTO O BONIFICACIÓN");

        // Create credit note with related CFDI
        var cmd = new CreateCreditDebitNoteCommand(
            "NotaCredito", 200, "EMP990101AA9", "EMPRESA CLIENTE SA DE CV",
            "UUID-ORIGINAL-999", "FAC-999", "01", "MXN", 1.0m,
            20000m, 3200m, 0m, 23200m, "Devolucion de mercancia danada");
        var res = await service.CreateCreditDebitNoteAsync(1, cmd);
        res.IsSuccess.Should().BeTrue();
        res.Value!.Folio.Should().StartWith("NC-");
        res.Value.Status.Should().Be("Borrador");
        res.Value.TotalAmount.Should().Be(23200m);

        // Stamp
        var stamp = await service.StampCreditDebitNoteAsync(1, res.Value.Id);
        stamp.IsSuccess.Should().BeTrue();
        stamp.Value!.Status.Should().Be("Timbrada");
        stamp.Value.PacUuid.Should().NotBeNullOrWhiteSpace();
    }

    [Fact]
    public async Task AbcNotaCreditoCompletoProveedores_ValidatesBusinessUnitAndManagesVendorNotes()
    {
        using var db = CreateDb("D0183_NC_Prov");
        var tenantMock = new Mock<ITenantPolicyProvider>();
        var service = new BillingAndSatPaymentService(db, tenantMock.Object, NullLogger<BillingAndSatPaymentService>.Instance);

        // Validation: Business unit missing (-40)
        var noBu = await service.SaveVendorCreditNoteLegacyAsync(new SaveVendorCreditNoteLegacyRequest(
            0, 1, 50, "REFACCIONES DEL NORTE SA", 0, "", "FAC-PROV-10", null, "MXN", 1.0m,
            5000m, 800m, 0m, 0m, 5800m, "Nota credito refacciones", "admin"));
        noBu.IsSuccess.Should().BeFalse();
        noBu.ErrorCode.Should().Be("-40");
        noBu.Error.Should().Be("Favor de seleccionar la Unidad de negocio");

        // Validation: missing supplier
        var noSup = await service.SaveVendorCreditNoteLegacyAsync(new SaveVendorCreditNoteLegacyRequest(
            0, 1, 0, "", 2, "", "FAC-PROV-10", null, "MXN", 1.0m,
            5000m, 800m, 0m, 0m, 5800m, "Nota credito", "admin"));
        noSup.IsSuccess.Should().BeFalse();
        noSup.ErrorCode.Should().Be("INVALID_SUPPLIER");

        // Success insert
        var saved = await service.SaveVendorCreditNoteLegacyAsync(new SaveVendorCreditNoteLegacyRequest(
            0, 1, 50, "REFACCIONES DEL NORTE SA", 2, "", "FAC-PROV-10", null, "MXN", 1.0m,
            5000m, 800m, 0m, 0m, 5800m, "Bonificacion anual proveedor", "admin"));
        saved.IsSuccess.Should().BeTrue();
        saved.Value!.Message.Should().Be("Se ha guardado la nota de crédito de proveedor.");
        saved.Value.Folio.Should().StartWith("NCP-");

        // List & GetById
        var list = await service.ListVendorCreditNotesLegacyAsync(1);
        list.IsSuccess.Should().BeTrue();
        list.Value.Should().HaveCount(1);

        var getRes = await service.GetVendorCreditNoteByIdLegacyAsync(1, saved.Value.Id);
        getRes.IsSuccess.Should().BeTrue();
        getRes.Value!.SupplierName.Should().Be("REFACCIONES DEL NORTE SA");

        // Delete
        var delRes = await service.DeleteVendorCreditNoteLegacyAsync(1, saved.Value.Id, "admin");
        delRes.IsSuccess.Should().BeTrue();
        delRes.Value.Should().Be("El registro fue Eliminado!.");
    }

    [Fact]
    public async Task AbcOrdenAsignacion_ManagesLifecycleAndScheduleOfAssignmentOrder()
    {
        var order = new AssignmentOrder(
            companyId: 1,
            serie: "OA",
            folio: "OA-2026-0001",
            tripType: "SENCILLO",
            origin: "MONTERREY, NL",
            destination: "NUEVO LAREDO, TAMPS");

        order.Folio.Should().Be("OA-2026-0001");
        order.Status.Should().Be("PROGRAMADO");

        // Schedule and resources
        order.AssignResources(unitId: 5, primaryDriverId: 25, trailer1Number: "REM-01");
        order.SetSchedule(DateTime.UtcNow.AddHours(2), DateTime.UtcNow.AddHours(8));
        order.Schedule.Should().NotBeNull();
        order.Schedule!.ScheduledDeparture.Should().BeAfter(DateTime.UtcNow);

        order.UpdateStatus("PROGRAMADA", "dispatcher");
        order.Status.Should().Be("PROGRAMADA");

        order.UpdateStatus("EN_TRANSITO", "operator");
        order.Status.Should().Be("EN_TRANSITO");

        order.UpdateStatus("COMPLETADA", "operator");
        order.Status.Should().Be("COMPLETADA");
    }

    [Fact]
    public async Task AbcOrdenCompra_ManagesQuickPurchaseOrderTotalsAndApproval()
    {
        var po = new PurchaseOrder(
            companyId: 1,
            folio: "OC-2026-0050",
            supplierId: 15,
            supplierName: "PROVEEDOR INDUSTRIAL SA",
            requesterId: 3,
            requesterName: "ING. ALBERTO MORA",
            warehouseId: 1,
            warehouseName: "ALMACEN CENTRAL",
            destination: "TALLER DIESEL",
            currency: "MXN",
            notes: "Compra refacciones urgente",
            currentUser: "compras.user");

        po.AddItem(101, "REF-01", "FILTRO DE ACEITE DIESEL", 10m, 500m, 16m, "compras.user");
        po.AddItem(102, "REF-02", "ACEITE MOTOR 15W40", 5m, 1000m, 16m, "compras.user");

        po.Totals.Subtotal.Should().Be(10000m);
        po.Totals.Tax.Should().Be(1600m);
        po.Totals.Total.Should().Be(11600m);

        po.Authorize("gerente.compras");
        po.Status.Should().Be("AUTORIZADA");

        po.MarkReceived("almacenista");
        po.Status.Should().Be("RECIBIDA");
        po.Items.All(i => i.Status == "RECIBIDO").Should().BeTrue();
    }

    [Fact]
    public async Task AbcOrdenDeCompra_ValidatesRequisitionDateConflictAndWarehouseStock()
    {
        using var db = CreateDb("D0183_PO_Detail");
        var reqDate = new DateTime(2026, 4, 15);
        db.PurchaseOrderRequisitionLinkLegacyRecords.Add(new PurchaseOrderRequisitionLinkLegacyRecord
        {
            CompanyId = 1,
            PurchaseOrderId = 301,
            RequisitionId = 7701,
            RequisitionDate = reqDate,
            PurchaseOrderDate = new DateTime(2026, 4, 20),
            IsAuthorized = false,
            CreatedBy = "test"
        });
        db.PurchaseOrderRequisitionLinkLegacyRecords.Add(new PurchaseOrderRequisitionLinkLegacyRecord
        {
            CompanyId = 1,
            PurchaseOrderId = 302,
            RequisitionId = 7702,
            RequisitionDate = reqDate,
            PurchaseOrderDate = new DateTime(2026, 4, 20),
            IsAuthorized = true,
            CreatedBy = "test"
        });
        await db.SaveChangesAsync();

        var poService = new PurchaseOrderService(
            db,
            new Mock<ITenantPolicyProvider>().Object,
            NullLogger<PurchaseOrderService>.Instance);

        // Date prior to requisition date validation (stp_Valida_FechaOrdenCompra_ConRequisicion)
        var priorDateReq = new ValidatePurchaseOrderRequisitionDateLegacyRequest(1, 7701, new DateTime(2026, 4, 10));
        var priorRes = await poService.ValidateRequisitionDateLegacyAsync(priorDateReq);
        priorRes.IsSuccess.Should().BeTrue();
        priorRes.Value!.IsValid.Should().BeFalse();
        priorRes.Value.ErrorCode.Should().Be("DATE_PRIOR_TO_REQUISITION");
        priorRes.Value.Message.Should().Be($"La fecha ingresada es menor a la de la requisición: <b>7701</b> Fecha: 15/04/2026.");

        // Already authorized PO conflict (-2)
        var authReq = new ValidatePurchaseOrderRequisitionDateLegacyRequest(1, 7702, new DateTime(2026, 4, 20));
        var authRes = await poService.ValidateRequisitionDateLegacyAsync(authReq);
        authRes.IsSuccess.Should().BeTrue();
        authRes.Value!.IsValid.Should().BeFalse();
        authRes.Value.ErrorCode.Should().Be("-2");
        authRes.Value.Message.Should().Be("La Orden de Compra fue Autorizada, favor de revisar.");

        // Valid order date (>= requisition date)
        var okReq = new ValidatePurchaseOrderRequisitionDateLegacyRequest(1, 7701, new DateTime(2026, 4, 18));
        var okRes = await poService.ValidateRequisitionDateLegacyAsync(okReq);
        okRes.IsSuccess.Should().BeTrue();
        okRes.Value!.IsValid.Should().BeTrue();

        // Warehouse stock verification (stp_ReparacionArticulo_ValidaExistencia)
        var excessStock = await poService.ValidateStockAvailabilityLegacyAsync(new ValidateStockAvailabilityLegacyRequest(1, 50, 150m, 1));
        excessStock.IsSuccess.Should().BeTrue();
        excessStock.Value!.IsAvailable.Should().BeFalse();
        excessStock.Value.Message.Should().Be("La cantidad indicada excede las existencias, favor de verificar.");

        var okStock = await poService.ValidateStockAvailabilityLegacyAsync(new ValidateStockAvailabilityLegacyRequest(1, 50, 30m, 1));
        okStock.IsSuccess.Should().BeTrue();
        okStock.Value!.IsAvailable.Should().BeTrue();
    }
}
