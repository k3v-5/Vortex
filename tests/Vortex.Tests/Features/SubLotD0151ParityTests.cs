using System;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Vortex.Application.Dtos;
using Vortex.Application.Tenancy;
using Vortex.Domain.Entities;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;
using Xunit;

namespace Vortex.Tests.Features;

public class SubLotD0151ParityTests
{
    private const int TenantAlpha = 1;

    private static VortexDbContext CreateInMemoryDbContext()
    {
        var options = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        return new VortexDbContext(options);
    }

    [Fact]
    public async Task UsaFreightInvoiceLegacy_AbcFacturaActivoUSA_ValidatesBusinessUnitConceptsIssueAndCancel()
    {
        using var db = CreateInMemoryDbContext();
        var policyMock = new Mock<ITenantPolicyProvider>();
        var service = new FreightBillingService(db, policyMock.Object, NullLogger<FreightBillingService>.Instance);
        var ct = CancellationToken.None;

        var missingBu = await service.SaveUsaFreightInvoiceLegacyAsync(
            new SaveUsaFreightInvoiceLegacyRequest(0, TenantAlpha, 0, "USA", 101, "Acme Logistics LLC", "XEXX010101000", "Laredo TX", "78040", "30 DAYS", "PPD", "99", "S01", "USD", 18.5m, null, "PO-10", "Initial note", true, false, "ADMIN"), ct);
        missingBu.IsSuccess.Should().BeFalse();
        missingBu.Error.Should().Be("Favor de seleccionar la Unidad de negocio");

        var missingPayMethod = await service.SaveUsaFreightInvoiceLegacyAsync(
            new SaveUsaFreightInvoiceLegacyRequest(0, TenantAlpha, 5, "USA", 101, "Acme Logistics LLC", "XEXX010101000", "Laredo TX", "78040", "30 DAYS", "-1", "99", "S01", "USD", 18.5m, null, "PO-10", "Initial note", true, false, "ADMIN"), ct);
        missingPayMethod.IsSuccess.Should().BeFalse();
        missingPayMethod.Error.Should().Be("Seleccione un Método de Pago del catálogo es Requerido");

        var saved = await service.SaveUsaFreightInvoiceLegacyAsync(
            new SaveUsaFreightInvoiceLegacyRequest(0, TenantAlpha, 5, "USA", 101, "acme logistics llc", "xexx010101000", "laredo tx", "78040", "30 days", "ppd", "99", "s01", "usd", 18.5m, null, "po-10", "cross border freight", true, false, "ADMIN"), ct);
        saved.IsSuccess.Should().BeTrue();
        saved.Value.SinTimbreFiscal.Should().BeTrue();
        saved.Value.CustomerName.Should().Be("ACME LOGISTICS LLC");
        saved.Value.Message.Should().Be("Factura USA guardada correctamente.");

        var missingProd = await service.AddUsaFreightInvoiceItemLegacyAsync(saved.Value.InvoiceId,
            new AddUsaFreightInvoiceItemLegacyRequest(TenantAlpha, "", "E48", "Cross border haul", 1m, 1000m, 0m, 0m, "ADMIN"), ct);
        missingProd.IsSuccess.Should().BeFalse();
        missingProd.Error.Should().Be("El concepto es requerido (ClaveProdServ).");

        var missingUnit = await service.AddUsaFreightInvoiceItemLegacyAsync(saved.Value.InvoiceId,
            new AddUsaFreightInvoiceItemLegacyRequest(TenantAlpha, "78101800", "", "Cross border haul", 1m, 1000m, 0m, 0m, "ADMIN"), ct);
        missingUnit.IsSuccess.Should().BeFalse();
        missingUnit.Error.Should().Be("La Unidad de Medida es requerida (ClaveUnidad).");

        var noConceptsIssue = await service.IssueUsaFreightInvoiceLegacyAsync(saved.Value.InvoiceId,
            new IssueUsaFreightInvoiceLegacyRequest(TenantAlpha, "ADMIN"), ct);
        noConceptsIssue.IsSuccess.Should().BeFalse();
        noConceptsIssue.Error.Should().Be("No se puede facturar sin conceptos.");

        var zeroIdIssue = await service.IssueUsaFreightInvoiceLegacyAsync(0,
            new IssueUsaFreightInvoiceLegacyRequest(TenantAlpha, "ADMIN"), ct);
        zeroIdIssue.IsSuccess.Should().BeFalse();
        zeroIdIssue.Error.Should().Be("Debe seleccionar una factura para poder timbrar");

        var withItem = await service.AddUsaFreightInvoiceItemLegacyAsync(saved.Value.InvoiceId,
            new AddUsaFreightInvoiceItemLegacyRequest(TenantAlpha, "78101800", "E48", "drayage laredo", 2m, 950m, 0m, 0m, "ADMIN"), ct);
        withItem.IsSuccess.Should().BeTrue();
        withItem.Value.TotalAmount.Should().Be(1900m);

        var issued = await service.IssueUsaFreightInvoiceLegacyAsync(saved.Value.InvoiceId,
            new IssueUsaFreightInvoiceLegacyRequest(TenantAlpha, "ADMIN"), ct);
        issued.IsSuccess.Should().BeTrue();
        issued.Value.Status.Should().Be("Stamped");
        issued.Value.InternalControlUuid.Should().NotBeNullOrWhiteSpace();
        issued.Value.PdfDocumentTokenSha256.Should().NotBeNullOrWhiteSpace();
        issued.Value.Message.Should().Be("Facturado con éxito");

        var stampedEditBlocked = await service.SaveUsaFreightInvoiceLegacyAsync(
            new SaveUsaFreightInvoiceLegacyRequest(saved.Value.InvoiceId, TenantAlpha, 5, "USA", 101, "acme", "xexx010101000", null, null, null, "PPD", "99", "S01", "USD", 18.5m, null, null, null, true, false, "ADMIN"), ct);
        stampedEditBlocked.IsSuccess.Should().BeFalse();
        stampedEditBlocked.Error.Should().Be("No puede modificar, La factura esta timbrada");

        var obsOnly = await service.SaveUsaFreightInvoiceLegacyAsync(
            new SaveUsaFreightInvoiceLegacyRequest(saved.Value.InvoiceId, TenantAlpha, 5, "USA", 101, "acme", "xexx010101000", null, null, null, "PPD", "99", "S01", "USD", 18.5m, null, null, "obs post issue", true, true, "ADMIN"), ct);
        obsOnly.IsSuccess.Should().BeTrue();
        obsOnly.Value.Observations.Should().Be("OBS POST ISSUE");
        obsOnly.Value.Message.Should().Be("El registro fue actualizado en las observaciones.");

        var itemBlocked = await service.AddUsaFreightInvoiceItemLegacyAsync(saved.Value.InvoiceId,
            new AddUsaFreightInvoiceItemLegacyRequest(TenantAlpha, "78101800", "E48", "extra", 1m, 100m, 0m, 0m, "ADMIN"), ct);
        itemBlocked.IsSuccess.Should().BeFalse();
        itemBlocked.Error.Should().Be("No puede modificar este registro porque ya esta timbrado");

        var cancelled = await service.CancelUsaFreightInvoiceLegacyAsync(saved.Value.InvoiceId,
            new CancelUsaFreightInvoiceLegacyRequest(TenantAlpha, "ADMIN"), ct);
        cancelled.IsSuccess.Should().BeTrue();
        cancelled.Value.Status.Should().Be("Cancelled");
        cancelled.Value.Message.Should().Be("Se canceló la factura");

        var duplicateCancel = await service.CancelUsaFreightInvoiceLegacyAsync(saved.Value.InvoiceId,
            new CancelUsaFreightInvoiceLegacyRequest(TenantAlpha, "ADMIN"), ct);
        duplicateCancel.IsSuccess.Should().BeFalse();
        duplicateCancel.Error.Should().Be("Error al cancelar, contacte a soporte");
    }

    [Fact]
    public async Task CustomerVendorNeteoLegacy_AbcFacturaClienteProveedorNeteo_UpdatesAndReversesBalances()
    {
        using var db = CreateInMemoryDbContext();
        var policyMock = new Mock<ITenantPolicyProvider>();
        var service = new VendorAccountsPayableService(db, policyMock.Object, NullLogger<VendorAccountsPayableService>.Instance);
        var ct = CancellationToken.None;

        var custInv = new FreightInvoice
        {
            CompanyId = TenantAlpha,
            Serie = "F",
            Folio = "F-1001",
            CustomerId = 50,
            CustomerName = "Cliente Dual SA",
            CustomerRfc = "CDU900101AA1",
            TotalAmount = 5000m,
            Status = FreightInvoiceStatus.Stamped
        };
        var vendInv = new VendorFiscalInvoice
        {
            CompanyId = TenantAlpha,
            VendorId = 50,
            VendorName = "Proveedor Dual SA",
            VendorRfc = "PDU900101AA1",
            Folio = "VP-2001",
            TotalAmount = 3000m,
            PendingBalance = 3000m,
            Status = VendorInvoiceStatus.Valid,
            SatStatus = SatValidationStatus.ValidActive
        };
        db.FreightInvoices.Add(custInv);
        db.VendorFiscalInvoices.Add(vendInv);
        await db.SaveChangesAsync(ct);

        var overVendor = await service.SaveNeteoLegacyAsync(
            new SaveCustomerVendorNeteoLegacyRequest(0, TenantAlpha, custInv.Id, vendInv.Id, 4000m, DateTime.UtcNow, "e_ComprobanteFiscal", "ACTA-01", "ADMIN"), ct);
        overVendor.IsSuccess.Should().BeFalse();
        overVendor.Error.Should().Be("El monto a aplicar excede el saldo de la factura CxP del proveedor.");

        var partial = await service.SaveNeteoLegacyAsync(
            new SaveCustomerVendorNeteoLegacyRequest(0, TenantAlpha, custInv.Id, vendInv.Id, 1200m, DateTime.UtcNow, "e_ComprobanteFiscal", "ACTA-01", "ADMIN"), ct);
        partial.IsSuccess.Should().BeTrue();
        partial.Value.CustomerRemainingBalance.Should().Be(3800m);
        partial.Value.VendorRemainingBalance.Should().Be(1800m);
        partial.Value.Message.Should().Be($"El registro <b>{partial.Value.NeteoId}</b> fue actualizado!.");
        (await db.VendorFiscalInvoices.FirstAsync(v => v.Id == vendInv.Id, ct)).Status.Should().Be(VendorInvoiceStatus.Valid);

        var fullUpdate = await service.SaveNeteoLegacyAsync(
            new SaveCustomerVendorNeteoLegacyRequest(partial.Value.NeteoId, TenantAlpha, custInv.Id, vendInv.Id, 3000m, DateTime.UtcNow, "e_ComprobanteFiscal", "ACTA-01-REV", "ADMIN"), ct);
        fullUpdate.IsSuccess.Should().BeTrue();
        fullUpdate.Value.VendorRemainingBalance.Should().Be(0m);
        (await db.VendorFiscalInvoices.FirstAsync(v => v.Id == vendInv.Id, ct)).Status.Should().Be(VendorInvoiceStatus.Neteada);

        var deleted = await service.DeleteNeteoLegacyAsync(TenantAlpha, partial.Value.NeteoId, "ADMIN", ct);
        deleted.IsSuccess.Should().BeTrue();
        deleted.Value.Should().Be($"El registro {partial.Value.NeteoId} fue Eliminado!.");

        var restoredVend = await db.VendorFiscalInvoices.FirstAsync(v => v.Id == vendInv.Id, ct);
        restoredVend.PendingBalance.Should().Be(3000m);
        restoredVend.Status.Should().Be(VendorInvoiceStatus.Valid);

        var deleteAgain = await service.DeleteNeteoLegacyAsync(TenantAlpha, partial.Value.NeteoId, "ADMIN", ct);
        deleteAgain.IsSuccess.Should().BeFalse();
        deleteAgain.Error.Should().Be("El registro no fue actualizado! intente mas tarde o llame a soporte por favor.");
    }

    [Fact]
    public async Task VendorPurchaseInvoiceLegacy_AbcFacturaCompra2_EnforcesRulesXmlModesCostCentersAndPeriods()
    {
        using var db = CreateInMemoryDbContext();
        var policyMock = new Mock<ITenantPolicyProvider>();
        var service = new VendorAccountsPayableMatchingService(db, policyMock.Object);
        var ct = CancellationToken.None;

        db.WorkflowActiveValidationRules.AddRange(
            new WorkflowActiveValidationRule { CompanyId = TenantAlpha, ValidationRuleCode = "OBLIGA_FECHA_TENTATIVA_PAGO_CXP", IsActiveForCompany = true },
            new WorkflowActiveValidationRule { CompanyId = TenantAlpha, ValidationRuleCode = "NO_PERMITIR_CONTABILIZAR_SIN_CUENTA_PROVEEDOR_O_ACREEDOR", IsActiveForCompany = true },
            new WorkflowActiveValidationRule { CompanyId = TenantAlpha, ValidationRuleCode = "VALIDA_CENTRO_COSTO_REQUERIDO_CONTABILIZAR_CXP", IsActiveForCompany = true });
        db.ErpAccountingPeriods.AddRange(
            new ErpAccountingPeriod { CompanyId = TenantAlpha, FiscalYear = 2026, PeriodMonth = 1, PeriodName = "ENE-2026", IsClosed = true },
            new ErpAccountingPeriod { CompanyId = TenantAlpha, FiscalYear = 2026, PeriodMonth = 4, PeriodName = "ABR-2026", IsClosed = true });
        await db.SaveChangesAsync(ct);

        var janDate = new DateTime(2026, 1, 15, 0, 0, 0, DateTimeKind.Utc);
        var marDate = new DateTime(2026, 3, 15, 0, 0, 0, DateTimeKind.Utc);
        var tentPay = new DateTime(2026, 4, 15, 0, 0, 0, DateTimeKind.Utc);

        var noTentative = await service.SavePurchaseInvoiceLegacyAsync(
            new SaveVendorPurchaseInvoiceLegacyRequest(0, TenantAlpha, "A", "901", 77, "PROV010101AA1", "Diesel Norte SA", marDate, marDate, null, null, null, 1, "Compra diesel", "PROVEEDOR", null, 1000m, 160m, 0m, 0m, 1160m, 1000m, 0m, "MXN", 1m, "PPD", "99", "UUID-901", true, false, false, false, "", 1000m, 1160m, null, null, "ADMIN"), ct);
        noTentative.IsSuccess.Should().BeFalse();
        noTentative.Error.Should().Be("Favor de capturar la <b>Fecha tentativa de Pago</b>.");

        var noXml = await service.SavePurchaseInvoiceLegacyAsync(
            new SaveVendorPurchaseInvoiceLegacyRequest(0, TenantAlpha, "A", "901", 77, "PROV010101AA1", "Diesel Norte SA", marDate, marDate, tentPay, null, null, 1, "Compra diesel", "PROVEEDOR", null, 1000m, 160m, 0m, 0m, 1160m, 1000m, 0m, "MXN", 1m, "PPD", "99", null, false, false, false, false, "", null, null, null, null, "ADMIN"), ct);
        noXml.IsSuccess.Should().BeFalse();
        noXml.Error.Should().Be("La CxP requiere de un CFDI .");

        var closedPeriodNew = await service.SavePurchaseInvoiceLegacyAsync(
            new SaveVendorPurchaseInvoiceLegacyRequest(0, TenantAlpha, "A", "901", 77, "PROV010101AA1", "Diesel Norte SA", marDate, janDate, tentPay, null, null, 1, "Compra diesel", "PROVEEDOR", null, 1000m, 160m, 0m, 0m, 1160m, 1000m, 0m, "MXN", 1m, "PPD", "99", "UUID-901", true, false, false, false, "", 1000m, 1160m, null, null, "ADMIN"), ct);
        closedPeriodNew.IsSuccess.Should().BeFalse();
        closedPeriodNew.Error.Should().Be("No existe periodo abierto para la fecha de la poliza.");

        var xmlMismatch = await service.SavePurchaseInvoiceLegacyAsync(
            new SaveVendorPurchaseInvoiceLegacyRequest(0, TenantAlpha, "A", "901", 77, "PROV010101AA1", "Diesel Norte SA", marDate, marDate, tentPay, null, 12, 1, "Compra diesel", null, 3, 1000m, 160m, 0m, 0m, 1160m, 1000m, 0m, "MXN", 1m, "PPD", "99", "UUID-901", true, false, false, false, "", 1000m, 1200m, null, null, "ADMIN"), ct);
        xmlMismatch.IsSuccess.Should().BeTrue();
        xmlMismatch.Value.XmlMismatchWarning.Should().Be("El total de la Factura no corresponde con el XML");

        var dupBlocked = await service.SavePurchaseInvoiceLegacyAsync(
            new SaveVendorPurchaseInvoiceLegacyRequest(0, TenantAlpha, "a", "901", 77, "PROV010101AA1", "Diesel Norte SA", marDate, marDate, tentPay, null, null, 1, "Dup", "PROVEEDOR", null, 1000m, 160m, 0m, 0m, 1160m, 1000m, 0m, "MXN", 1m, "PPD", "99", "UUID-901", true, false, false, false, "", 1000m, 1160m, null, null, "ADMIN"), ct);
        dupBlocked.IsSuccess.Should().BeFalse();
        dupBlocked.Error.Should().Be("Serie y Factura del Proveedor ya Existe.");

        // Fuel supplement mode (SOLOCOMBUSTIBLE ignores XmlHeader, sums FuelSupplement only)
        var fuelOk = await service.SavePurchaseInvoiceLegacyAsync(
            new SaveVendorPurchaseInvoiceLegacyRequest(0, TenantAlpha, "F", "902", 78, "COM900101AA1", "Combustibles SA", marDate, marDate, tentPay, null, null, 1, "Diesel nodo", "PROVEEDOR", null, 431.03m, 68.97m, 0m, 0m, 500m, 431.03m, 0m, "MXN", 1m, "PUE", "03", "UUID-902", true, false, false, false, "SOLOCOMBUSTIBLE", 999m, 1200m, 431.03m, 500m, "ADMIN"), ct);
        fuelOk.IsSuccess.Should().BeTrue();
        fuelOk.Value.XmlMismatchWarning.Should().BeNull();

        // Update existing into closed period
        var closedEdit = await service.SavePurchaseInvoiceLegacyAsync(
            new SaveVendorPurchaseInvoiceLegacyRequest(xmlMismatch.Value.InvoiceId, TenantAlpha, "A", "901", 77, "PROV010101AA1", "Diesel Norte SA", marDate, janDate, tentPay, null, 12, 1, "Compra diesel", "PROVEEDOR", 3, 1000m, 160m, 0m, 0m, 1160m, 1000m, 0m, "MXN", 1m, "PPD", "99", "UUID-901", true, false, false, false, "", 1000m, 1160m, null, null, "ADMIN"), ct);
        closedEdit.IsSuccess.Should().BeFalse();
        closedEdit.Error.Should().Be("La fecha de la poliza está en un periodo cerrado");

        // Accounting locks on xmlMismatch invoice (missing VendorAccountType -> missing cost center -> subsequent closed period -> clean post)
        var missingAccountType = await service.PostOrAuthorizePurchaseInvoiceLegacyAsync(xmlMismatch.Value.InvoiceId, new PostVendorPayablePolicyRequest(TenantAlpha, true, "ADMIN"), ct);
        missingAccountType.IsSuccess.Should().BeFalse();
        missingAccountType.Error.Should().Be("Agregar el tipo de proveedor o acreedor para poder contabilizar.");

        var setAccount = await service.SavePurchaseInvoiceLegacyAsync(
            new SaveVendorPurchaseInvoiceLegacyRequest(xmlMismatch.Value.InvoiceId, TenantAlpha, "A", "901", 77, "PROV010101AA1", "Diesel Norte SA", marDate, marDate, tentPay, null, 12, 1, "Compra diesel", "PROVEEDOR", 3, 1000m, 160m, 0m, 0m, 1160m, 1000m, 0m, "MXN", 1m, "PPD", "99", "UUID-901", true, false, false, false, "", 1000m, 1160m, null, null, "ADMIN"), ct);
        setAccount.IsSuccess.Should().BeTrue();

        var missingCc = await service.PostOrAuthorizePurchaseInvoiceLegacyAsync(xmlMismatch.Value.InvoiceId, new PostVendorPayablePolicyRequest(TenantAlpha, true, "ADMIN"), ct);
        missingCc.IsSuccess.Should().BeFalse();
        missingCc.Error.Should().Be("Es necesario capturar el centro de costo para contabilizar");

        var ccAdded = await service.SavePurchaseInvoiceCostCenterLegacyAsync(
            new SaveVendorPayableCostCenterRequest(0, TenantAlpha, xmlMismatch.Value.InvoiceId, "CC-MTTO", "Mantenimiento Monterrey", 100m, 1000m, "OT-12", "ADMIN"), ct);
        ccAdded.IsSuccess.Should().BeTrue();
        ccAdded.Value.CostCenters.Should().HaveCount(1);

        var deferred = await service.TogglePurchaseInvoiceDeferredLegacyAsync(xmlMismatch.Value.InvoiceId, new ToggleVendorPayableFlagRequest(TenantAlpha, true, "ADMIN"), ct);
        deferred.Value.IsDeferred.Should().BeTrue();

        var nonCred = await service.TogglePurchaseInvoiceNonCreditableLegacyAsync(xmlMismatch.Value.InvoiceId, new ToggleVendorPayableFlagRequest(TenantAlpha, true, "ADMIN"), ct);
        nonCred.Value.IsNonCreditable.Should().BeTrue();

        var subsequentClosed = await service.PostOrAuthorizePurchaseInvoiceLegacyAsync(xmlMismatch.Value.InvoiceId, new PostVendorPayablePolicyRequest(TenantAlpha, true, "ADMIN"), ct);
        subsequentClosed.IsSuccess.Should().BeFalse();
        subsequentClosed.Error.Should().Be("El periodo esta cerrado o hay periodos cerrados posteriores, favor de verificar con contabilidad!");

        // Open ABR-2026 then post accounting
        var abrPeriod = await db.ErpAccountingPeriods.FirstAsync(p => p.CompanyId == TenantAlpha && p.PeriodMonth == 4, ct);
        abrPeriod.IsClosed = false;
        await db.SaveChangesAsync(ct);

        var posted = await service.PostOrAuthorizePurchaseInvoiceLegacyAsync(xmlMismatch.Value.InvoiceId, new PostVendorPayablePolicyRequest(TenantAlpha, true, "ADMIN"), ct);
        posted.IsSuccess.Should().BeTrue();
        posted.Value.AccountingStatus.Should().Be("POLIZA_APLICADA");
        posted.Value.PolicyFolio.Should().StartWith("POL-CXP-");
        posted.Value.Message.Should().Be("Poliza Aplicada.");
    }

    [Fact]
    public async Task VendorPurchaseInvoiceDelete_AbcFacturaCompra2_EnforcesContraReceiptScheduleAndCfdiLocks()
    {
        using var db = CreateInMemoryDbContext();
        var policyMock = new Mock<ITenantPolicyProvider>();
        var service = new VendorAccountsPayableMatchingService(db, policyMock.Object);
        var ct = CancellationToken.None;

        var dt = new DateTime(2026, 3, 20, 0, 0, 0, DateTimeKind.Utc);
        var saved = await service.SavePurchaseInvoiceLegacyAsync(
            new SaveVendorPurchaseInvoiceLegacyRequest(0, TenantAlpha, "B", "777", 88, "REF900101AA1", "Refacciones Regias", dt, dt, dt.AddDays(15), null, null, 1, "Refacciones", "PROVEEDOR", null, 500m, 80m, 0m, 0m, 580m, 500m, 0m, "MXN", 1m, "PPD", "99", "UUID-777", true, false, false, false, "", 500m, 580m, null, null, "ADMIN"), ct);
        saved.IsSuccess.Should().BeTrue();
        var invId = saved.Value.InvoiceId;

        var cr = new VendorContraReceipt
        {
            CompanyId = TenantAlpha,
            ContraReceiptFolio = "CR-777",
            VendorRfc = "REF900101AA1",
            VendorBusinessName = "Refacciones Regias",
            ReceptionDateUtc = dt,
            ScheduledPaymentDateUtc = dt.AddDays(15),
            Status = ContraReceiptStatus.PendingReview,
            TotalAmount = 580m
        };
        db.VendorContraReceipts.Add(cr);
        await db.SaveChangesAsync(ct);

        var crItem = new VendorContraReceiptInvoiceItem
        {
            VendorContraReceiptId = cr.Id,
            VendorPayableInvoiceId = invId,
            InvoiceSeries = "B",
            InvoiceFolio = "777",
            TotalAmount = 580m
        };
        db.VendorContraReceiptInvoiceItems.Add(crItem);
        await db.SaveChangesAsync(ct);

        var lockedByCr = await service.DeletePurchaseInvoiceLegacyAsync(TenantAlpha, invId, "ADMIN", ct);
        lockedByCr.IsSuccess.Should().BeFalse();
        lockedByCr.Error.Should().Be($"La CXP {invId} que intentas cancelar se encuentra relacionado al contrarrecibo = {cr.Id}, Para cancelar primero cancele o desligue la factura del contrarrecibo");

        crItem.IsDeleted = true;
        var sched = new PaymentSchedulingItem { CompanyId = TenantAlpha, SupplierInvoiceId = invId, PaymentStatus = "PROGRAMADO" };
        db.PaymentSchedulingItems.Add(sched);
        await db.SaveChangesAsync(ct);

        var lockedBySched = await service.DeletePurchaseInvoiceLegacyAsync(TenantAlpha, invId, "ADMIN", ct);
        lockedBySched.IsSuccess.Should().BeFalse();
        lockedBySched.Error.Should().Be("No se puede eliminar una CxP ya programada a pago.");

        sched.IsDeleted = true;
        var ext = await db.VendorPayableLegacyExtensions.FirstAsync(e => e.VendorPayableInvoiceId == invId, ct);
        ext.RelatedCfdiCount = 1;
        await db.SaveChangesAsync(ct);

        var lockedByCfdi = await service.DeletePurchaseInvoiceLegacyAsync(TenantAlpha, invId, "ADMIN", ct);
        lockedByCfdi.IsSuccess.Should().BeFalse();
        lockedByCfdi.Error.Should().Be("No se puede eliminar ya que cuenta con CFDI´S relacionados.");

        ext.RelatedCfdiCount = 0;
        await db.SaveChangesAsync(ct);

        var deletedOk = await service.DeletePurchaseInvoiceLegacyAsync(TenantAlpha, invId, "ADMIN", ct);
        deletedOk.IsSuccess.Should().BeTrue();
        deletedOk.Value.Should().Be($"La CXP {invId} fue eliminada correctamente.");
    }
}
