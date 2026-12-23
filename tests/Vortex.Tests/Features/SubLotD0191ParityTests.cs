using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using FluentValidation;
using FluentValidation.Results;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Vortex.Application.Dtos;
using Vortex.Application.Features.TireLifecycle.Dtos;
using Vortex.Application.Tenancy;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;
using Xunit;

namespace Vortex.Tests.Features;

public class SubLotD0191ParityTests
{
    private const int TenantA = 101;
    private const int TenantB = 202;

    private static VortexDbContext CreateDb(string name)
    {
        var db = new VortexDbContext(new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase($"{name}_{Guid.NewGuid()}")
            .Options);
        db.Companies.AddRange(
            new Company(TenantA, "Vortex Norte", "Vortex Norte", "VTXN010101AAA"),
            new Company(TenantB, "Vortex Sur", "Vortex Sur", "VTXS010101AAA"));
        return db;
    }

    private static TireLifecycleService CreateTireService(VortexDbContext db, int companyId = TenantA)
    {
        var tenant = new Mock<ITenantContext>();
        tenant.Setup(t => t.CurrentCompanyId).Returns(companyId);
        return new TireLifecycleService(
            db,
            Mock.Of<ITenantPolicyProvider>(),
            tenant.Object,
            NullLogger<TireLifecycleService>.Instance,
            Mock.Of<IValidator<CreateTireMasterRequest>>(),
            Mock.Of<IValidator<Vortex.Application.Features.TireLifecycle.Dtos.MountTireRequest>>(),
            Mock.Of<IValidator<UnmountTireRequest>>(),
            Mock.Of<IValidator<RecordTireLifecycleInspectionRequest>>(),
            Mock.Of<IValidator<CreateRetreadOrderRequest>>(),
            Mock.Of<IValidator<Vortex.Application.Features.TireLifecycle.Dtos.ReceiveRetreadOrderRequest>>(),
            Mock.Of<IValidator<ScrapTireRequest>>());
    }

    private static VendorPortalService CreateVendorPortalService(VortexDbContext db)
    {
        var preInvVal = new Mock<IValidator<SubmitPreInvoiceRequest>>();
        preInvVal.Setup(v => v.ValidateAsync(It.IsAny<SubmitPreInvoiceRequest>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new ValidationResult());

        var obsVal = new Mock<IValidator<AddSubmissionObservationRequest>>();
        obsVal.Setup(v => v.ValidateAsync(It.IsAny<AddSubmissionObservationRequest>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new ValidationResult());

        var policyProvider = new Mock<ITenantPolicyProvider>();
        policyProvider.Setup(p => p.GetPolicy<IVendorPortalPolicy>(It.IsAny<int>()))
            .Returns(new DefaultVendorPortalPolicy());

        return new VendorPortalService(
            db,
            policyProvider.Object,
            Mock.Of<IValidator<CreateVendorPortalAccountRequest>>(),
            Mock.Of<IValidator<UploadComplianceDocumentRequest>>(),
            Mock.Of<IValidator<ScheduleDockAppointmentRequest>>(),
            preInvVal.Object,
            obsVal.Object);
    }

    private static PurchaseOrderService CreatePurchaseOrderService(VortexDbContext db) =>
        new(db, Mock.Of<ITenantPolicyProvider>(), NullLogger<PurchaseOrderService>.Instance);

    private static AdvancedFreightOrderService CreateFreightService(VortexDbContext db) =>
        new(db, Mock.Of<ITenantPolicyProvider>(), NullLogger<AdvancedFreightOrderService>.Instance);

    private static IndustrialFormulasWarehouseService CreateWarehouseService(VortexDbContext db) =>
        new(db, Mock.Of<ITenantPolicyProvider>());

    private static SavingsAndLoansService CreateSavingsService(VortexDbContext db) =>
        new(db, Mock.Of<ITenantPolicyProvider>(), NullLogger<SavingsAndLoansService>.Instance);

    [Fact]
    public async Task AbcPosicionesLlantas_Crud_OrderIndex_DuplicateAndTenantIsolation()
    {
        await using var db = CreateDb("d0191_posiciones_llantas");
        await db.SaveChangesAsync();

        var svc = CreateTireService(db);

        (await svc.ListTirePositionsLegacyAsync(0)).IsSuccess.Should().BeFalse();

        var created = await svc.SaveTirePositionLegacyAsync(
            TenantA,
            new SaveTirePositionLegacyRequest(0, "DI1", 1, 1, "IZQUIERDO", "EXTERIOR", "Delantero Izquierdo"),
            "admin.a");
        created.IsSuccess.Should().BeTrue();
        created.Value!.StatusCode.Should().Be(200);
        created.Value.Position!.OrderIndex.Should().Be(1);
        var posId = created.Value.Position.Id;

        var dup = await svc.SaveTirePositionLegacyAsync(
            TenantA,
            new SaveTirePositionLegacyRequest(0, "di1", 2, 1),
            "admin.a");
        dup.IsSuccess.Should().BeFalse();

        var crossTenantSameCode = await svc.SaveTirePositionLegacyAsync(
            TenantB,
            new SaveTirePositionLegacyRequest(0, "DI1", 5, 1),
            "admin.b");
        crossTenantSameCode.IsSuccess.Should().BeTrue();

        var updated = await svc.SaveTirePositionLegacyAsync(
            TenantA,
            new SaveTirePositionLegacyRequest(posId, "DI1-MOD", 3, 2, null, null, "Actualizada"),
            "admin.a");
        updated.IsSuccess.Should().BeTrue();
        updated.Value!.Position!.OrderIndex.Should().Be(3);
        updated.Value.Position.AxleNumber.Should().Be(2);

        (await svc.GetTirePositionLegacyByIdAsync(TenantB, posId)).IsSuccess.Should().BeFalse();
        (await svc.DeleteTirePositionLegacyAsync(TenantB, posId, "admin.b")).IsSuccess.Should().BeFalse();

        var deleted = await svc.DeleteTirePositionLegacyAsync(TenantA, posId, "admin.a");
        deleted.IsSuccess.Should().BeTrue();
        deleted.Value!.StatusCode.Should().Be(200);
        (await svc.GetTirePositionLegacyByIdAsync(TenantA, posId)).IsSuccess.Should().BeFalse();
    }

    [Fact]
    public async Task AbcPreFacturaProveedor_TenantOwnership_SubmitAuthorizeAndObservationParity()
    {
        await using var db = CreateDb("d0191_prefactura_prov");

        var poA = new PurchaseOrder(TenantA, "OC-101-A", 50, "Proveedor A", 1, "Comprador", 10, "ALM-A", "Mty", "MXN", null, "admin.a");
        poA.AddItem(1, "REF-1", "Refacción", 1m, 1000m, 16m, "admin.a");
        var poB = new PurchaseOrder(TenantB, "OC-202-B", 60, "Proveedor B", 1, "Comprador", 20, "ALM-B", "Gdl", "MXN", null, "admin.b");
        db.PurchaseOrders.AddRange(poA, poB);
        db.VendorComplianceDocuments.Add(new VendorComplianceDocument { CompanyId = TenantA, VendorId = 50, DocumentType = "OPINION_32D", VerificationStatus = "VALIDO", IssueDate = DateTime.UtcNow.AddDays(-5), ExpiryDate = DateTime.UtcNow.AddDays(30), FileName = "32d.pdf" });
        await db.SaveChangesAsync();

        var svc = CreateVendorPortalService(db);

        var crossPoReq = new SubmitPreInvoiceRequest(
            TenantA, 50, null, poB.Id, null, Guid.NewGuid().ToString(), "A", "100",
            DateTime.UtcNow.Date, 1000m, 160m, 0m, 1160m, "MXN", "<cfdi/>", "f.pdf", null);
        var crossPoRes = await svc.SubmitPreInvoiceLegacyAsync(TenantA, crossPoReq);
        crossPoRes.IsSuccess.Should().BeFalse();

        var validReq = crossPoReq with { PurchaseOrderId = poA.Id };
        var submitted = await svc.SubmitPreInvoiceLegacyAsync(TenantA, validReq);
        submitted.IsSuccess.Should().BeTrue();
        var subId = submitted.Value!.Submission.Id;

        (await svc.AuthorizePreInvoiceLegacyAsync(TenantB, subId, "approver.b")).IsSuccess.Should().BeFalse();
        var auth = await svc.AuthorizePreInvoiceLegacyAsync(TenantA, subId, "approver.a");
        auth.IsSuccess.Should().BeTrue();

        var obsReq = new AddSubmissionObservationRequest(subId, "Revisión", "Validada contra OC", false, "COMPRAS");
        (await svc.CreateObservationLegacyAsync(TenantB, obsReq)).IsSuccess.Should().BeFalse();
        var obs = await svc.CreateObservationLegacyAsync(TenantA, obsReq);
        obs.IsSuccess.Should().BeTrue();
    }

    [Fact]
    public async Task AbcPreOrdenCompra_ValidityLocks_CancelRulesAndConversionToPoParity()
    {
        await using var db = CreateDb("d0191_pre_orden_compra");
        await db.SaveChangesAsync();

        var svc = CreatePurchaseOrderService(db);

        var headerRes = await svc.SavePurchasePreOrderHeaderLegacyAsync(
            TenantA,
            new SavePurchasePreOrderHeaderLegacyRequest(0, "PRE-001", 10, "Refacciones SA", 0, 5, "Almacén Central", "MXN", 1m, "Urgente"),
            "comprador.a");
        headerRes.IsSuccess.Should().BeTrue();
        headerRes.Value!.Message.Should().Contain("Preorden de Compra");
        var preOrderId = headerRes.Value.PreOrder!.Id;

        var noValidity = await svc.SavePurchasePreOrderItemLegacyAsync(
            TenantA,
            new SavePurchasePreOrderItemLegacyRequest(preOrderId, 0, 501, "FIL-01", "Filtro", 1, "PZA", 4m, 250m, 16m, null, false),
            "comprador.a");
        noValidity.IsSuccess.Should().BeFalse();
        noValidity.ErrorCode.Should().Be("NO_VALIDITY_DAYS");

        var expired = await svc.SavePurchasePreOrderItemLegacyAsync(
            TenantA,
            new SavePurchasePreOrderItemLegacyRequest(preOrderId, 0, 501, "FIL-01", "Filtro", 1, "PZA", 4m, 250m, 16m, DateTime.UtcNow.AddDays(-2), true),
            "comprador.a");
        expired.IsSuccess.Should().BeFalse();
        expired.ErrorCode.Should().Be("QUOTATION_EXPIRED");

        var validItem = await svc.SavePurchasePreOrderItemLegacyAsync(
            TenantA,
            new SavePurchasePreOrderItemLegacyRequest(preOrderId, 0, 501, "FIL-01", "Filtro Aceite", 1, "PZA", 4m, 250m, 16m, DateTime.UtcNow.AddDays(15), true),
            "comprador.a");
        validItem.IsSuccess.Should().BeTrue();
        validItem.Value!.PreOrder!.Subtotal.Should().Be(1000m);
        validItem.Value.PreOrder.Total.Should().Be(1160m);

        var missingBase = await svc.ConvertPurchasePreOrderToOrderLegacyAsync(
            TenantA,
            preOrderId,
            new ConvertPurchasePreOrderToOrderLegacyRequest(0, 7, "Comprador A", "Mty", RequiresBaseAuthorization: true),
            "comprador.a");
        missingBase.IsSuccess.Should().BeFalse();
        missingBase.Error.Should().Be("La base es requerida.");

        var converted = await svc.ConvertPurchasePreOrderToOrderLegacyAsync(
            TenantA,
            preOrderId,
            new ConvertPurchasePreOrderToOrderLegacyRequest(3, 7, "Comprador A", "Mty", RequiresBaseAuthorization: true),
            "comprador.a");
        converted.IsSuccess.Should().BeTrue();
        converted.Value!.Message.Should().StartWith("La OC fue generada:");
        converted.Value.PurchaseOrderId.Should().BeGreaterThan(0);

        var lockedUpdate = await svc.SavePurchasePreOrderHeaderLegacyAsync(
            TenantA,
            new SavePurchasePreOrderHeaderLegacyRequest(preOrderId, "PRE-001", 10, "Cambio", 3, 5, "Almacén Central"),
            "comprador.a");
        lockedUpdate.IsSuccess.Should().BeFalse();
        lockedUpdate.ErrorCode.Should().Be("PREORDER_AUTHORIZED");

        var preOrderEntity = await db.PurchasePreOrders.FirstAsync(p => p.Id == preOrderId);
        preOrderEntity.WarehouseEntryCount = 1;
        await db.SaveChangesAsync();

        var blockedDelete = await svc.DeletePurchasePreOrderLegacyAsync(TenantA, preOrderId, "comprador.a");
        blockedDelete.IsSuccess.Should().BeFalse();
        blockedDelete.ErrorCode.Should().Be("HAS_WAREHOUSE_ENTRIES");
        (await svc.GetPurchasePreOrderLegacyByIdAsync(TenantB, preOrderId)).IsSuccess.Should().BeFalse();
    }

    [Fact]
    public async Task AbcPreOrdenPedido_BatchImport_FilteredSearch_UpdateDeleteAndTenantIsolation()
    {
        await using var db = CreateDb("d0191_pre_orden_pedido");
        await db.SaveChangesAsync();

        var svc = CreateFreightService(db);
        var t0 = DateTime.UtcNow.Date;

        var emptyImport = await svc.ImportFreightPreOrdersLayoutLegacyAsync(
            TenantA, new ImportFreightPreOrdersLegacyRequest("TK-0", Array.Empty<FreightPreOrderLayoutRowInput>()), "ops.a");
        emptyImport.IsSuccess.Should().BeFalse();

        var importRes = await svc.ImportFreightPreOrdersLayoutLegacyAsync(
            TenantA,
            new ImportFreightPreOrdersLegacyRequest("TK-101", new[]
            {
                new FreightPreOrderLayoutRowInput("OP-01", "CONV-A", "ORA-1", "Mty", "Gdl", "FOL-001", "Prov 1", 10, 200, t0, t0.AddDays(1), "ENT-1", "OC-9"),
                new FreightPreOrderLayoutRowInput("OP-02", "CONV-B", "ORA-2", "Mty", "Cdmx", "FOL-002", "Prov 2", 5, 80, t0, t0.AddDays(2), "ENT-2", "OC-10")
            }),
            "ops.a");
        importRes.IsSuccess.Should().BeTrue();
        importRes.Value!.InsertedCount.Should().Be(2);
        var firstId = importRes.Value.Items[0].Id;

        var filtered = await svc.ListFreightPreOrdersLegacyAsync(
            TenantA, new SearchFreightPreOrdersLegacyRequest(Folio: "FOL-001", Token: "TK-101"));
        filtered.Value.Should().HaveCount(1);
        (await svc.ListFreightPreOrdersLegacyAsync(TenantB, new SearchFreightPreOrdersLegacyRequest())).Value.Should().BeEmpty();

        var upd = await svc.UpdateFreightPreOrderLegacyAsync(
            TenantA, firstId,
            new UpdateFreightPreOrderLegacyRequest("OP-01", "CONV-A", "ORA-1", "Mty", "Qro", "FOL-001", "Prov 1", 12, 240, t0, t0.AddDays(1), "ENT-1", "OC-9"),
            "ops.a");
        upd.IsSuccess.Should().BeTrue();
        upd.Value!.Tarimas.Should().Be(12);

        (await svc.UpdateFreightPreOrderLegacyAsync(TenantB, firstId,
            new UpdateFreightPreOrderLegacyRequest("OP-01", "CONV-A", "ORA-1", "Mty", "Qro", "FOL-001", "Prov 1", 12, 240, t0, t0.AddDays(1), "ENT-1", "OC-9"),
            "ops.b")).IsSuccess.Should().BeFalse();

        var del = await svc.DeleteFreightPreOrderLegacyAsync(TenantA, firstId, "ops.a");
        del.IsSuccess.Should().BeTrue();
        del.Value.Should().Be("Preorden eliminada");
    }

    [Fact]
    public async Task AbcPreparacionArmado_ConversionFactor_CalculationLocksAndDeleteParity()
    {
        await using var db = CreateDb("d0191_prep_armado");
        db.MeasurementUnitConversionRecords.Add(new MeasurementUnitConversionRecord
        {
            CompanyId = TenantA,
            PurchaseUnitId = 1,
            PurchaseUnitCode = "KG",
            PurchaseUnitName = "Kilogramo",
            OutputUnitId = 2,
            OutputUnitCode = "GR",
            OutputUnitName = "Gramo",
            ConversionFactor = 1000m,
            Status = "ACTIVO",
            CreatedBy = "seed"
        });
        await db.SaveChangesAsync();

        var svc = CreateWarehouseService(db);

        var factor = await svc.GetMixUnitConversionFactorLegacyAsync(TenantA, 1, 2);
        factor.IsSuccess.Should().BeTrue();
        factor.Value!.ConversionFactor.Should().Be(1000m);

        var units = await svc.ListPurchaseUnitsLegacyAsync(TenantA);
        units.Value.Should().HaveCount(1);

        var saved = await svc.SaveBatchMixPreparationLegacyAsync(
            TenantA,
            new SaveBatchMixPrepLegacyRequest(
                0, 0, 10, "FRM-10", 50, "Grasa Base", 3, "Almacén Químico", 2m, 1, "KG", DateTime.UtcNow.Date,
                new[] { new BatchMixPrepDetailSaveInput(0, 77, "INS-77", "Aditivo A", 2m, 0.5m, 1, 2, "Gramo", 3.5m) }),
            "almacen.a");
        saved.IsSuccess.Should().BeTrue();
        saved.Value!.Mix!.Details[0].FinalActualQuantity.Should().Be(1000m);
        saved.Value.Mix.Details[0].TotalPrice.Should().Be(3500m);
        var mixId = saved.Value.Id;
        var detailId = saved.Value.Mix.Details[0].Id;

        (await svc.GetBatchMixLegacyByIdAsync(TenantB, mixId)).IsSuccess.Should().BeFalse();

        var entity = await db.ProductionBatchMixes.FirstAsync(m => m.Id == mixId);
        entity.PreparationStatus = "EN PROCESO";
        await db.SaveChangesAsync();

        (await svc.SaveBatchMixPreparationLegacyAsync(
            TenantA,
            new SaveBatchMixPrepLegacyRequest(mixId, entity.Folio, 10, "FRM-10", 50, "Grasa Base", 3, "Almacén Químico", 5m, 1, "KG", DateTime.UtcNow.Date, Array.Empty<BatchMixPrepDetailSaveInput>()),
            "almacen.a")).IsSuccess.Should().BeFalse();
        (await svc.DeleteBatchMixDetailLegacyAsync(TenantA, mixId, detailId, "almacen.a")).IsSuccess.Should().BeFalse();
        (await svc.DeleteBatchMixLegacyAsync(TenantA, mixId, "almacen.a")).IsSuccess.Should().BeFalse();

        entity.PreparationStatus = "PENDIENTE";
        await db.SaveChangesAsync();

        var delDetail = await svc.DeleteBatchMixDetailLegacyAsync(TenantA, mixId, detailId, "almacen.a");
        delDetail.Value.Should().Be("Detalle Eliminado!");
        var delMix = await svc.DeleteBatchMixLegacyAsync(TenantA, mixId, "almacen.a");
        delMix.Value.Should().Contain("fue eliminado!.");
    }

    [Fact]
    public async Task AbcPrestamos_TypesLookup_SaveWithInstallments_DeleteAndTenantIsolation()
    {
        await using var db = CreateDb("d0191_prestamos");
        var loanTypeA = new LoanAgreementType { CompanyId = TenantA, Code = "PRES-OP", ConceptName = "Préstamo Operador", IsActive = true, CreatedBy = "seed" };
        db.LoanAgreementTypes.Add(loanTypeA);
        await db.SaveChangesAsync();

        var svc = CreateSavingsService(db);

        var typesA = await svc.GetLoanAgreementTypesLegacyAsync(TenantA);
        typesA.Value.Should().HaveCount(1);
        (await svc.GetLoanAgreementTypesLegacyAsync(TenantB)).Value.Should().BeEmpty();

        var crossTypeFail = await svc.SavePrestamoLegacyAsync(
            TenantB,
            new SavePrestamoLegacyRequest(0, 90, "Juan Pérez", loanTypeA.Id, null, null, DateTime.UtcNow.Date, 1000m, 4, "SEMANAL", DateTime.UtcNow.Date, null),
            "nomina.b");
        crossTypeFail.IsSuccess.Should().BeFalse();

        var saved = await svc.SavePrestamoLegacyAsync(
            TenantA,
            new SavePrestamoLegacyRequest(0, 90, "Juan Pérez", loanTypeA.Id, 12, "TR-12", DateTime.UtcNow.Date, 1000m, 3, "QUINCENAL", DateTime.UtcNow.Date, "Anticipo"),
            "nomina.a");
        saved.IsSuccess.Should().BeTrue();
        saved.Value!.Message.Should().Be("Guardado Correctamente");
        var prestamoId = saved.Value.Id;

        var notes = await db.OperatorAgreementPromissoryNotes.Where(n => n.OperatorLoanAgreementId == prestamoId && !n.IsDeleted).ToListAsync();
        notes.Should().HaveCount(3);
        notes.Sum(n => n.Amount).Should().Be(1000m);

        (await svc.GetPrestamoLegacyByIdAsync(TenantB, prestamoId)).IsSuccess.Should().BeFalse();
        (await svc.DeletePrestamoLegacyAsync(TenantB, prestamoId, "nomina.b")).IsSuccess.Should().BeFalse();

        var deleted = await svc.DeletePrestamoLegacyAsync(TenantA, prestamoId, "nomina.a");
        deleted.IsSuccess.Should().BeTrue();
        deleted.Value.Should().Be("Eliminado Correctamente");
    }
}
