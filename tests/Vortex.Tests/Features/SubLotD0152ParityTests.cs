using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Vortex.Application.Dtos;
using Vortex.Application.Tenancy;
using Vortex.Application.Validators;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;
using Xunit;

namespace Vortex.Tests.Features;

public class SubLotD0152ParityTests
{
    private const int TenantAlpha = 1;

    private static VortexDbContext CreateDb() =>
        new(new DbContextOptionsBuilder<VortexDbContext>().UseInMemoryDatabase(Guid.NewGuid().ToString()).Options);

    private static WorkshopExternalServicesService CreateWorkshopService(VortexDbContext db)
    {
        var policyMock = new Mock<ITenantPolicyProvider>();
        policyMock.Setup(p => p.GetPolicy<IWorkshopExternalServicesPolicy>(It.IsAny<int>()))
            .Returns(new DefaultWorkshopExternalServicesPolicy());
        var tenantMock = new Mock<ITenantContext>();
        tenantMock.SetupGet(t => t.CurrentCompanyId).Returns(TenantAlpha);
        tenantMock.SetupGet(t => t.CurrentUser).Returns("WORKSHOP_USER");

        return new WorkshopExternalServicesService(
            db, policyMock.Object, tenantMock.Object, NullLogger<WorkshopExternalServicesService>.Instance,
            new CreateExternalRepairWorkOrderValidator(), new AuthorizeExternalWorkOrderValidator(),
            new CompleteExternalWorkOrderValidator(), new CreateShopBayAppointmentValidator(),
            new ConfirmShopBayAppointmentValidator(), new ReceiveUnitAtShopBayValidator(),
            new CreatePreventativeScheduleValidator(), new CreateMaintenanceTaskStandardValidator(),
            new CreateTaskRequiredSupplyValidator());
    }

    private static EmployeeSeveranceService CreateSeveranceService(VortexDbContext db)
    {
        var policyMock = new Mock<ITenantPolicyProvider>();
        policyMock.Setup(p => p.GetPolicy<ISeverancePolicy>(It.IsAny<int>())).Returns(new DefaultSeverancePolicy());
        return new EmployeeSeveranceService(
            db, policyMock.Object,
            new CalculateSeveranceSettlementDtoValidator(), new ApproveSeveranceSettlementDtoValidator(),
            new DisburseSeveranceSettlementDtoValidator(), new AddSeveranceDeductionDtoValidator(),
            new ScheduleCfcrlAgreementDtoValidator(), new UpdateCfcrlAgreementStatusDtoValidator());
    }

    [Fact]
    public async Task PurchaseInvoiceV2Legacy_AbcFacturaCompra2_EnforcesPeriodDuplicateLocksAndPolicy()
    {
        using var db = CreateDb();
        var ct = CancellationToken.None;
        db.ErpAccountingPeriods.AddRange(
            new ErpAccountingPeriod { CompanyId = TenantAlpha, FiscalYear = 2026, PeriodMonth = 3, PeriodName = "MAR-2026", IsClosed = true },
            new ErpAccountingPeriod { CompanyId = TenantAlpha, FiscalYear = 2026, PeriodMonth = 4, PeriodName = "ABR-2026", IsClosed = false });
        await db.SaveChangesAsync(ct);

        var service = new VendorAccountsPayableMatchingService(db, new Mock<ITenantPolicyProvider>().Object);
        var closedDt = new DateTime(2026, 3, 15, 0, 0, 0, DateTimeKind.Utc);
        var openDt = new DateTime(2026, 4, 15, 0, 0, 0, DateTimeKind.Utc);

        var noConcept = await service.SavePurchaseInvoiceV2LegacyAsync(
            new SavePurchaseInvoiceV2LegacyRequest(0, TenantAlpha, "A", "100", 50, "PRO900101AA1", "Proveedora Industrial", openDt, openDt, null, null, null, null, "", null, null, null, null, null, 1000m, 160m, 0m, 0m, 1160m, 1000m, 0m, "MXN", 1m, "PPD", "99", "UUID-1", true, false, false, false, "CFDI", 1000m, 1160m, null, null, "ADMIN"), ct);
        noConcept.IsSuccess.Should().BeFalse();
        noConcept.Error.Should().Be("Concepto de la CXP es requerido!");

        var closedPeriod = await service.SavePurchaseInvoiceV2LegacyAsync(
            new SavePurchaseInvoiceV2LegacyRequest(0, TenantAlpha, "A", "100", 50, "PRO900101AA1", "Proveedora Industrial", closedDt, closedDt, null, null, null, null, "Refacciones", null, null, null, null, null, 1000m, 160m, 0m, 0m, 1160m, 1000m, 0m, "MXN", 1m, "PPD", "99", "UUID-1", true, false, false, false, "CFDI", 1000m, 1160m, null, null, "ADMIN"), ct);
        closedPeriod.IsSuccess.Should().BeFalse();
        closedPeriod.Error.Should().Be("No existe periodo abierto para la fecha de la poliza.");

        var missingXml = await service.SavePurchaseInvoiceV2LegacyAsync(
            new SavePurchaseInvoiceV2LegacyRequest(0, TenantAlpha, "A", "100", 50, "PRO900101AA1", "Proveedora Industrial", openDt, openDt, null, null, null, null, "Refacciones", null, null, null, null, null, 1000m, 160m, 0m, 0m, 1160m, 1000m, 0m, "MXN", 1m, "PPD", "99", null, false, false, false, false, "CFDI", null, null, null, null, "ADMIN"), ct);
        missingXml.IsSuccess.Should().BeFalse();
        missingXml.Error.Should().Be("La CxP requiere de un CFDI .");

        var saved = await service.SavePurchaseInvoiceV2LegacyAsync(
            new SavePurchaseInvoiceV2LegacyRequest(0, TenantAlpha, "a", "100", 50, "PRO900101AA1", "Proveedora Industrial", openDt, openDt, 12, 55, 88, 3, "Refacciones diesel", "PROVEEDOR", null, null, 7, 8, 1000m, 160m, 0m, 10m, 1150m, 1000m, 0m, "MNX", 0m, "PPD", "99", "UUID-1", true, false, false, false, "CFDI", 1000m, 1150m, null, null, "ADMIN"), ct);
        saved.IsSuccess.Should().BeTrue();
        saved.Value.Currency.Should().Be("MXN");
        saved.Value.ExchangeRate.Should().Be(1.0m);
        saved.Value.WarehouseReceiptId.Should().Be(55);
        saved.Value.Message.Should().Be("Datos de Factura Guardado");

        var duplicate = await service.SavePurchaseInvoiceV2LegacyAsync(
            new SavePurchaseInvoiceV2LegacyRequest(0, TenantAlpha, "A", "100", 50, "PRO900101AA1", "Proveedora Industrial", openDt, openDt, null, null, null, null, "Otra", null, null, null, null, null, 100m, 16m, 0m, 0m, 116m, 100m, 0m, "MXN", 1m, "PPD", "99", "UUID-2", true, false, false, false, "CFDI", 100m, 116m, null, null, "ADMIN"), ct);
        duplicate.IsSuccess.Should().BeFalse();
        duplicate.Error.Should().Be("Existe otra CxP que hace referencia a la misma factura.");

        var taxRemoved = await service.RemovePurchaseInvoiceTaxLegacyAsync(saved.Value.InvoiceId, new RemovePurchaseInvoiceTaxLegacyRequest(TenantAlpha, "RET_ISR", "ADMIN"), ct);
        taxRemoved.IsSuccess.Should().BeTrue();
        taxRemoved.Value.TaxRetIsr.Should().Be(0m);
        taxRemoved.Value.TotalAmount.Should().Be(1160m);
        taxRemoved.Value.Message.Should().Be("Impuesto Eliminado.");

        var lockWarehouse = await service.DeletePurchaseInvoiceV2LegacyAsync(TenantAlpha, saved.Value.InvoiceId, "ADMIN", ct);
        lockWarehouse.IsSuccess.Should().BeFalse();
        lockWarehouse.Error.Should().Be("No es posible cancelar CXP ya que tiene una entrada a almacen activa");

        var link = await db.PurchaseInvoiceV2LinkExtensions.FirstAsync(l => l.VendorPayableInvoiceId == saved.Value.InvoiceId, ct);
        link.WarehouseReceiptId = null;
        var sched = new PaymentSchedulingItem { CompanyId = TenantAlpha, SupplierInvoiceId = saved.Value.InvoiceId, PaymentStatus = "PROGRAMADO" };
        db.PaymentSchedulingItems.Add(sched);
        await db.SaveChangesAsync(ct);

        var lockSched = await service.DeletePurchaseInvoiceV2LegacyAsync(TenantAlpha, saved.Value.InvoiceId, "ADMIN", ct);
        lockSched.IsSuccess.Should().BeFalse();
        lockSched.Error.Should().Be("No se puede cancelar, ya que tiene pago(s) programado(s)");

        var noIdRegen = await service.RegeneratePurchaseInvoicePolicyDetailV2Async(0, new RegeneratePayablePolicyLegacyRequest(TenantAlpha, null, null, null, "ADMIN"), ct);
        noIdRegen.IsSuccess.Should().BeFalse();
        noIdRegen.Error.Should().Be("Debe guardar primero la CXP con CFDI seleccionado!");

        var regen = await service.RegeneratePurchaseInvoicePolicyDetailV2Async(saved.Value.InvoiceId, new RegeneratePayablePolicyLegacyRequest(TenantAlpha, "502-01", 3, "Regenerada", "ADMIN"), ct);
        regen.IsSuccess.Should().BeTrue();
        regen.Value.Message.Should().Be("Detalle Regenerado!");
        var je = await db.AccountingJournalEntries.Include(e => e.Items).FirstAsync(e => e.Id == regen.Value.PolicyId, ct);
        je.TotalDebits.Should().Be(je.TotalCredits);
        je.Items.Should().HaveCount(3);

        var applied = await service.PostPurchaseInvoiceV2PolicyAsync(saved.Value.InvoiceId, new PostVendorPayablePolicyRequest(TenantAlpha, true, "ADMIN"), ct);
        applied.IsSuccess.Should().BeTrue();
        applied.Value.PolicyStatus.Should().Be("APLICADA");
        applied.Value.Message.Should().Be("Poliza Aplicada.");
    }

    [Fact]
    public async Task BillingConceptCatalogV3_AbcFacturaConceptos_LooksUpAndSavesSevenAccounts()
    {
        using var db = CreateDb();
        var ct = CancellationToken.None;
        var codes = new[] { "401-01", "401-02", "401-03", "401-04", "401-05", "401-06", "401-07" };
        foreach (var code in codes)
        {
            db.AccountingAccounts.Add(new AccountingAccount
            {
                CompanyId = TenantAlpha, AccountNumber = code, AccountName = $"INGRESO {code}",
                AccountType = "RESULTADOS", AccountSubtype = "INGRESOS", Level = 2, Nature = "ACREEDORA", Status = "ACTIVA"
            });
        }
        await db.SaveChangesAsync(ct);

        var service = new BillingAndSatPaymentService(db, new Mock<ITenantPolicyProvider>().Object, NullLogger<BillingAndSatPaymentService>.Instance);

        var missing = await service.LookupConceptAccountingAccountLegacyAsync(TenantAlpha, "999-99", ct);
        missing.IsSuccess.Should().BeFalse();
        missing.Error.Should().Be("Cuenta no Existe!.");

        var found = await service.LookupConceptAccountingAccountLegacyAsync(TenantAlpha, "401-04", ct);
        found.IsSuccess.Should().BeTrue();
        found.Value.AccountNumber.Should().Be("401-04");

        var accounts = await db.AccountingAccounts.Where(a => a.CompanyId == TenantAlpha).OrderBy(a => a.AccountNumber).ToListAsync(ct);
        var saved = await service.SaveBillingConceptCatalogV3Async(new SaveBillingConceptCatalogV3Request(
            0, TenantAlpha, "Flete Especializado", "MXN", "ACTIVO", 16m, 4m, "78101802",
            accounts[0].Id, accounts[1].Id, accounts[2].Id, accounts[3].Id, accounts[4].Id, accounts[5].Id, accounts[6].Id, "ADMIN"), ct);

        saved.IsSuccess.Should().BeTrue();
        saved.Value.Message.Should().Be("Concepto Actualizado.");
        saved.Value.MoralAccountCode.Should().Be("401-01");
        saved.Value.PhysicalAccountCode.Should().Be("401-02");
        saved.Value.BoxAccountCode.Should().Be("401-03");
        saved.Value.CraneAccountCode.Should().Be("401-04");
        saved.Value.AutoCarrierAccountCode.Should().Be("401-05");
        saved.Value.MiniCarrierAccountCode.Should().Be("401-06");
        saved.Value.FlatbedAccountCode.Should().Be("401-07");

        var fetched = await service.GetBillingConceptCatalogV3Async(TenantAlpha, saved.Value.Id, ct);
        fetched.IsSuccess.Should().BeTrue();
        fetched.Value.Should().ContainSingle(c => c.CraneAccountCode == "401-04" && c.FlatbedAccountCode == "401-07");
    }

    [Fact]
    public async Task ExternalMaintenanceInvoice_AbcFacturaMttoExterno2_ValidatesPeriodXmlPolicyCrudAndAppliedLock()
    {
        using var db = CreateDb();
        var ct = CancellationToken.None;
        var wo = new ExternalRepairWorkOrder { CompanyId = TenantAlpha, TractorEconomicNumber = "TR-204", ServiceCategory = "MOTOR", VendorName = "TALLER DIESEL", Status = "AUTORIZADA" };
        db.ExternalRepairWorkOrders.Add(wo);
        db.ErpAccountingPeriods.AddRange(
            new ErpAccountingPeriod { CompanyId = TenantAlpha, FiscalYear = 2026, PeriodMonth = 3, PeriodName = "MAR-2026", IsClosed = true },
            new ErpAccountingPeriod { CompanyId = TenantAlpha, FiscalYear = 2026, PeriodMonth = 4, PeriodName = "ABR-2026", IsClosed = false });
        db.AccountingAccounts.Add(new AccountingAccount
        {
            CompanyId = TenantAlpha, AccountNumber = "501-MTTO", AccountName = "MTTO EXTERNO",
            AccountType = "RESULTADOS", AccountSubtype = "GASTOS", Level = 2, Nature = "DEUDORA", Status = "ACTIVA"
        });
        await db.SaveChangesAsync(ct);

        var service = CreateWorkshopService(db);
        var closedDt = new DateTime(2026, 3, 10, 0, 0, 0, DateTimeKind.Utc);
        var openDt = new DateTime(2026, 4, 10, 0, 0, 0, DateTimeKind.Utc);

        var closed = await service.SaveExternalMaintenanceInvoiceLegacyAsync(
            new SaveExternalMaintenanceInvoiceLegacyRequest(0, TenantAlpha, wo.Id, "E", "501", 70, "TAL900101AA1", "TALLER DIESEL", closedDt, closedDt, null, null, null, 1, 2, "99", "UUID-EXT", "OBS", "INT", 1000m, 160m, 0m, 0m, 1160m, 1000m, 1160m, "ADMIN"), ct);
        closed.IsSuccess.Should().BeFalse();
        closed.Error.Should().Be("No existe periodo abierto para la fecha de la poliza.");

        var savedMismatch = await service.SaveExternalMaintenanceInvoiceLegacyAsync(
            new SaveExternalMaintenanceInvoiceLegacyRequest(0, TenantAlpha, wo.Id, "E", "501", 70, "TAL900101AA1", "TALLER DIESEL", openDt, openDt, null, null, null, 1, 2, "99", "UUID-EXT", "OBS", "INT", 1000m, 160m, 0m, 0m, 1160m, 1000m, 1200m, "ADMIN"), ct);
        savedMismatch.IsSuccess.Should().BeTrue();
        savedMismatch.Value.XmlMismatchWarning.Should().Be("El total de la Factura no corresponde con el XML");
        savedMismatch.Value.Message.Should().Be("Datos de Factura Guardado");

        var duplicate = await service.SaveExternalMaintenanceInvoiceLegacyAsync(
            new SaveExternalMaintenanceInvoiceLegacyRequest(0, TenantAlpha, wo.Id, "E", "501", 70, "TAL900101AA1", "TALLER DIESEL", openDt, openDt, null, null, null, 1, 2, "99", "UUID-EXT2", "OBS", "INT", 500m, 80m, 0m, 0m, 580m, 500m, 580m, "ADMIN"), ct);
        duplicate.IsSuccess.Should().BeFalse();
        duplicate.Error.Should().Be("Serie y Factura del Proveedor ya Existe.");

        var taxRemoved = await service.RemoveExternalMaintenanceTaxLegacyAsync(savedMismatch.Value.InvoiceId, new RemovePurchaseInvoiceTaxLegacyRequest(TenantAlpha, "IVA", "ADMIN"), ct);
        taxRemoved.IsSuccess.Should().BeTrue();
        taxRemoved.Value.TaxIva.Should().Be(0m);
        taxRemoved.Value.TotalAmount.Should().Be(1000m);
        taxRemoved.Value.Message.Should().Be("Impuesto Eliminado.");

        var lineAdded = await service.SaveExternalMaintenancePolicyLineLegacyAsync(
            new SaveExternalMaintenancePolicyLineRequest(0, TenantAlpha, savedMismatch.Value.InvoiceId, "501-MTTO", 1000m, 0m, "E-501", "MTTO", "ADMIN"), ct);
        lineAdded.IsSuccess.Should().BeTrue();
        lineAdded.Value.PolicyLines.Should().HaveCount(1);

        var lineDeleted = await service.DeleteExternalMaintenancePolicyLineLegacyAsync(TenantAlpha, savedMismatch.Value.InvoiceId, lineAdded.Value.PolicyLines[0].Id, "ADMIN", ct);
        lineDeleted.IsSuccess.Should().BeTrue();
        lineDeleted.Value.Message.Should().Be("Detalle Eliminado!");

        var regen = await service.RegenerateExternalMaintenancePolicyLegacyAsync(savedMismatch.Value.InvoiceId, new RegeneratePayablePolicyLegacyRequest(TenantAlpha, null, null, "REGEN", "ADMIN"), ct);
        regen.IsSuccess.Should().BeTrue();
        regen.Value.PolicyLines.Should().HaveCount(3);
        regen.Value.Message.Should().Be("Detalle Regenerado!");

        var applied = await service.PostAndApplyExternalMaintenancePolicyLegacyAsync(savedMismatch.Value.InvoiceId, TenantAlpha, "ADMIN", ct);
        applied.IsSuccess.Should().BeTrue();
        applied.Value.PolicyStatus.Should().Be("APLICADA");
        applied.Value.Message.Should().Be("Poliza Aplicada.");

        var regenLocked = await service.RegenerateExternalMaintenancePolicyLegacyAsync(savedMismatch.Value.InvoiceId, new RegeneratePayablePolicyLegacyRequest(TenantAlpha, null, null, null, "ADMIN"), ct);
        regenLocked.IsSuccess.Should().BeFalse();

        var delLocked = await service.DeleteExternalMaintenanceInvoiceLegacyAsync(TenantAlpha, savedMismatch.Value.InvoiceId, "ADMIN", ct);
        delLocked.IsSuccess.Should().BeFalse();
    }

    [Fact]
    public async Task ProductFamilyLegacy_AbcFamilias_NormalizesCategoryAndEnforcesHierarchyLocks()
    {
        using var db = CreateDb();
        var ct = CancellationToken.None;
        var service = new FleetEquipmentTaxonomyService(db, new Mock<ITenantPolicyProvider>().Object, NullLogger<FleetEquipmentTaxonomyService>.Instance);

        var parent = await service.SaveProductFamilyLegacyAsync(
            new SaveProductFamilyLegacyRequest(0, TenantAlpha, "Llantas", "REFACCION", "FAM-LL", 0, 10, "501-PREV", 11, "501-CORR", "0", "ADMIN"), ct);
        parent.IsSuccess.Should().BeTrue();
        parent.Value.CategoryCode.Should().Be(string.Empty);
        parent.Value.Message.Should().Be("Guardado Correctamente");

        var selfParent = await service.SaveProductFamilyLegacyAsync(
            new SaveProductFamilyLegacyRequest(parent.Value.Id, TenantAlpha, "Llantas", "REFACCION", "FAM-LL", parent.Value.Id, 10, "501-PREV", 11, "501-CORR", "0", "ADMIN"), ct);
        selfParent.IsSuccess.Should().BeFalse();
        selfParent.Error.Should().Be("Una familia no puede ser su propia familia padre.");

        var child = await service.SaveProductFamilyLegacyAsync(
            new SaveProductFamilyLegacyRequest(0, TenantAlpha, "Llantas Tracción", "REFACCION", "FAM-LLT", parent.Value.Id, 12, "502-PREV", 13, "502-CORR", "-1", "ADMIN"), ct);
        child.IsSuccess.Should().BeTrue();
        child.Value.ParentFamilyId.Should().Be(parent.Value.Id);
        child.Value.CategoryCode.Should().Be(string.Empty);

        var deleteParentBlocked = await service.DeleteProductFamilyLegacyAsync(TenantAlpha, parent.Value.Id, "ADMIN", ct);
        deleteParentBlocked.IsSuccess.Should().BeFalse();

        var deleteChild = await service.DeleteProductFamilyLegacyAsync(TenantAlpha, child.Value.Id, "ADMIN", ct);
        deleteChild.IsSuccess.Should().BeTrue();
        deleteChild.Value.Should().Be("Eliminado Correctamente");

        var deleteParentOk = await service.DeleteProductFamilyLegacyAsync(TenantAlpha, parent.Value.Id, "ADMIN", ct);
        deleteParentOk.IsSuccess.Should().BeTrue();
        deleteParentOk.Value.Should().Be("Eliminado Correctamente");
    }

    [Fact]
    public async Task FiniquitoLegacy_AbcFiniquito_EnforcesHireDateExclusivityOvertimeAndAuthLock()
    {
        using var db = CreateDb();
        var ct = CancellationToken.None;
        var empNoHire = new Employee(101, "EMP-101", "Mario Lopez", "LOPM850101AAA", "LOPM850101HDF01", "OPERADOR", null, TenantAlpha);
        var empWithPayroll = new Employee(102, "EMP-102", "Carlos Ruiz", "RUIC860202BBB", "RUIC860202HDF02", "MECANICO", null, TenantAlpha);
        empWithPayroll.SetEmployment(new EmployeeEmployment(102, new DateTime(2022, 1, 10, 0, 0, 0, DateTimeKind.Utc), "TALLER", "MECANICO", "INDETERMINADO", "DIURNA", "SEMANAL", 800m, 24000m, 5600m, 0m, "BBVA", "1", "1"));
        db.Employees.AddRange(empNoHire, empWithPayroll);
        db.PayrollReceipts.Add(new PayrollReceipt { CompanyId = TenantAlpha, EmployeeId = 102, EmployeeNumber = "EMP-102", EmployeeName = "Carlos Ruiz", Status = "CALCULADO", NetPay = 5000m });
        await db.SaveChangesAsync(ct);

        var service = CreateSeveranceService(db);
        var now = new DateTime(2026, 4, 20, 0, 0, 0, DateTimeKind.Utc);

        var missingHire = await service.SaveFiniquitoReceiptLegacyAsync(
            new SaveFiniquitoReceiptLegacyRequest(0, TenantAlpha, 101, now, now, 2, 2, 365, 100, false, 5m, "TABLA", "Sin ingreso", "RH_ADMIN"), ct);
        missingHire.IsSuccess.Should().BeFalse();
        missingHire.Error.Should().Be("El trabajador no contiene Fecha de ingreso, favor de actualizar la información");

        var activePayroll = await service.SaveFiniquitoReceiptLegacyAsync(
            new SaveFiniquitoReceiptLegacyRequest(0, TenantAlpha, 102, now, now, 4, 4, 365, 100, false, 5m, "TABLA", "Nomina activa", "RH_ADMIN"), ct);
        activePayroll.IsSuccess.Should().BeFalse();
        activePayroll.Error.Should().Be("Ya existe un recibo de Nomina generado para este trabajador, favor de eliminarlo para poder continuar");

        empNoHire.SetEmployment(new EmployeeEmployment(101, new DateTime(2024, 1, 10, 0, 0, 0, DateTimeKind.Utc), "OPERACIONES", "OPERADOR", "INDETERMINADO", "DIURNA", "SEMANAL", 800m, 24000m, 5600m, 0m, "BBVA", "1", "1"));
        await db.SaveChangesAsync(ct);

        var saved = await service.SaveFiniquitoReceiptLegacyAsync(
            new SaveFiniquitoReceiptLegacyRequest(0, TenantAlpha, 101, now, now, 2, 2, 365, 100, false, 5m, "TABLA", "Renuncia voluntaria", "RH_ADMIN"), ct);
        saved.IsSuccess.Should().BeTrue();
        saved.Value.SubStatus.Should().Be("PENDIENTE");

        var dupFiniquito = await service.SaveFiniquitoReceiptLegacyAsync(
            new SaveFiniquitoReceiptLegacyRequest(0, TenantAlpha, 101, now, now, 2, 2, 365, 100, false, 5m, "TABLA", "Duplicado", "RH_ADMIN"), ct);
        dupFiniquito.IsSuccess.Should().BeFalse();
        dupFiniquito.Error.Should().Be("Ya existe un recibo de Finiquito generado para este trabajador, favor de eliminarlo para poder continuar");

        var zeroHours = await service.AddFiniquitoConceptLegacyAsync(saved.Value.ReceiptId, new AddFiniquitoConceptLegacyRequest(TenantAlpha, "P", "P_102", "Tiempo extra doble", 0m, "RH_ADMIN"), ct);
        zeroHours.IsSuccess.Should().BeFalse();
        zeroHours.Error.Should().Be("Por favor agregue una cantiad de horas que sea válida");

        var hr2 = await service.AddFiniquitoConceptLegacyAsync(saved.Value.ReceiptId, new AddFiniquitoConceptLegacyRequest(TenantAlpha, "P", "P_102", "Horas dobles", 4m, "RH_ADMIN"), ct);
        hr2.IsSuccess.Should().BeTrue();
        var hr3 = await service.AddFiniquitoConceptLegacyAsync(saved.Value.ReceiptId, new AddFiniquitoConceptLegacyRequest(TenantAlpha, "P", "P_104", "Horas triples", 2m, "RH_ADMIN"), ct);
        hr3.IsSuccess.Should().BeTrue();
        (await db.OvertimeWorkRecords.Where(o => o.EmployeeId == 101).ToListAsync(ct))
            .Select(o => o.OvertimeType).Should().BeEquivalentTo(new[] { "HR2", "HR3" });

        var changedPending = await service.RecalculateFiniquitoLegacyAsync(saved.Value.ReceiptId, new RecalculateFiniquitoLegacyRequest(TenantAlpha, 6m, "RH_ADMIN"), ct);
        changedPending.IsSuccess.Should().BeFalse();
        changedPending.Error.Should().Be("Se modifico los dias pendientes de pago; Se debe guardar el recibo antes de recalcular");

        var auth = await service.AuthorizeFiniquitoLegacyAsync(saved.Value.ReceiptId, new AuthorizeFiniquitoLegacyRequest(TenantAlpha, "RH_DIRECTOR"), ct);
        auth.IsSuccess.Should().BeTrue();
        auth.Value.SubStatus.Should().Be("AUTORIZADO");
        auth.Value.Message.Should().Be("Finiquito autorizado");

        var delLocked = await service.DeleteFiniquitoReceiptLegacyAsync(saved.Value.ReceiptId, TenantAlpha, "RH_DIRECTOR", ct);
        delLocked.IsSuccess.Should().BeFalse();

        var unauth = await service.UnauthorizeFiniquitoLegacyAsync(saved.Value.ReceiptId, new AuthorizeFiniquitoLegacyRequest(TenantAlpha, "RH_DIRECTOR"), ct);
        unauth.IsSuccess.Should().BeTrue();
        unauth.Value.SubStatus.Should().Be("PENDIENTE");
        unauth.Value.Message.Should().Be("Finiquito desautorizado");

        var delOk = await service.DeleteFiniquitoReceiptLegacyAsync(saved.Value.ReceiptId, TenantAlpha, "RH_DIRECTOR", ct);
        delOk.IsSuccess.Should().BeTrue();
    }
}
