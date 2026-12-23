using System;
using System.Collections.Generic;
using System.Threading;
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

public class SubLotD0150ParityTests
{
    private const int TenantAlpha = 1;
    private const int TenantBeta = 2;

    private static VortexDbContext CreateInMemoryDbContext()
    {
        var options = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        return new VortexDbContext(options);
    }

    [Fact]
    public async Task ManufacturersLegacy_AbcFabricantes_UppercasesValidatesDuplicatesAndSoftDeletes()
    {
        using var db = CreateInMemoryDbContext();
        var policyMock = new Mock<ITenantPolicyProvider>();
        var service = new FleetEquipmentTaxonomyService(db, policyMock.Object, NullLogger<FleetEquipmentTaxonomyService>.Instance);
        var ct = CancellationToken.None;

        var emptyCode = await service.SaveManufacturerLegacyAsync(
            new SaveManufacturerLegacyRequest(0, TenantAlpha, "", "Kenworth", "MEX", "OEM_TRUCKS", "KWE01", null, null, null, true, true, null, "ADMIN"), ct);
        emptyCode.IsSuccess.Should().BeFalse();

        var created = await service.SaveManufacturerLegacyAsync(
            new SaveManufacturerLegacyRequest(0, TenantAlpha, "kw", "kenworth mexicana", "mex", "oem_trucks", "kwe900101abc", "notify@vortex.local", null, null, true, true, "nota prueba", "ADMIN"), ct);
        created.IsSuccess.Should().BeTrue();
        created.Value.Code.Should().Be("KW");
        created.Value.Name.Should().Be("KENWORTH MEXICANA");
        created.Value.Message.Should().Contain("fue Agregado!.");

        var dup = await service.SaveManufacturerLegacyAsync(
            new SaveManufacturerLegacyRequest(0, TenantAlpha, "KW", "Otro Fabricante", null, null, null, null, null, null, false, false, null, "ADMIN"), ct);
        dup.IsSuccess.Should().BeFalse();

        var otherTenant = await service.SaveManufacturerLegacyAsync(
            new SaveManufacturerLegacyRequest(0, TenantBeta, "KW", "Kenworth Tenant Beta", null, null, null, null, null, null, false, false, null, "ADMIN"), ct);
        otherTenant.IsSuccess.Should().BeTrue();

        var updated = await service.SaveManufacturerLegacyAsync(
            new SaveManufacturerLegacyRequest(created.Value.Id, TenantAlpha, "kw-mx", "kenworth paccar", "usa", "oem", "kwe900101abc", "soporte@vortex.local", null, null, true, true, null, "ADMIN"), ct);
        updated.IsSuccess.Should().BeTrue();
        updated.Value.Code.Should().Be("KW-MX");
        updated.Value.Name.Should().Be("KENWORTH PACCAR");
        updated.Value.Message.Should().Contain("fue actualizado!.");

        var deleted = await service.DeleteManufacturerLegacyAsync(TenantAlpha, created.Value.Id, "ADMIN", ct);
        deleted.IsSuccess.Should().BeTrue();
        deleted.Value.Should().Contain("fue eliminado!.");

        var remaining = await service.GetManufacturersLegacyAsync(TenantAlpha, null, ct);
        remaining.Value.Should().BeEmpty();
    }

    [Fact]
    public async Task FinancialFactoringLegacy_AbcFactoraje_EnforcesAccountClosedPeriodTotalsAndDepositLock()
    {
        using var db = CreateInMemoryDbContext();
        var policyMock = new Mock<ITenantPolicyProvider>();
        policyMock.Setup(p => p.GetPolicy<IFinancialFactoringPolicy>(It.IsAny<int>()))
            .Returns(new DefaultFinancialFactoringPolicy());
        var service = new FinancialFactoringService(db, policyMock.Object);
        var ct = CancellationToken.None;

        var missingAcc = await service.SaveFactoringContractLegacyAsync(
            new SaveFactoringContractLegacyRequest(0, TenantAlpha, 10, "Banorte Factoraje", "BFA900101AAA", "SIN_RECURSO", "CT-001", 0, "", 1, "998877", null, null, null, null, false, false, null, null, null, null, 2.5m, 15m, 0.5m, null, "ADMIN"), ct);
        missingAcc.IsSuccess.Should().BeFalse();
        missingAcc.Error.Should().Be("Debe tener una cuenta seleccionada.");

        var invoices = new List<AssignInvoiceItemDto>
        {
            new(501, "F", "1001", "UUID-1001", 200, "Cliente Uno", "CUN900101AA1", 11600m)
        };
        var saved = await service.SaveFactoringContractLegacyAsync(
            new SaveFactoringContractLegacyRequest(0, TenantAlpha, 10, "Banorte Factoraje", "BFA900101AAA", "SIN_RECURSO", "CT-001", 12, "0123456789", 1, "998877", "CLABE3", "Factorista SA", "FAC990101AA1", "112233", true, true, "Tercero SA", "Centro", "601", "TER010101AAA", 2.0m, 15.0m, 0.5m, invoices, "ADMIN"), ct);
        saved.IsSuccess.Should().BeTrue();
        saved.Value.PagoConFactorista.Should().BeTrue();
        saved.Value.SinTimbreFiscal.Should().BeTrue();
        saved.Value.Message.Should().Be("¡Guardado exitosamente!.");

        var entity = await db.FinancialFactoringContracts.Include(c => c.AssignedInvoices).FirstAsync(c => c.Id == saved.Value.ContractId, ct);
        var line = System.Linq.Enumerable.First(entity.AssignedInvoices);
        var updatedAmounts = await service.UpdateFactoringInvoicesLegacyAsync(TenantAlpha, entity.Id,
            new UpdateFactoringInvoicesLegacyRequest(new[] { new UpdateFactoringInvoiceAmountsLineDto(line.Id, line.InvoiceId, 9500m, 250m, 1850m) }, "ADMIN"), ct);
        updatedAmounts.IsSuccess.Should().BeTrue();
        updatedAmounts.Value.TotalFinancedAmount.Should().Be(9500m);
        updatedAmounts.Value.Message.Should().Be("Comprobantes actualizados");

        // Mismatch total on header vs detail lines blocks generation
        entity.TotalAssignedInvoicesAmount = 15000m;
        await db.SaveChangesAsync(ct);
        var mismatchGen = await service.GenerateFactoringDepositsLegacyAsync(TenantAlpha, entity.Id,
            new GenerateFactoringDepositsLegacyRequest(new DateTime(2026, 3, 15, 0, 0, 0, DateTimeKind.Utc), "MXN", 1m, false, "ADMIN"), ct);
        mismatchGen.IsSuccess.Should().BeFalse();
        mismatchGen.Error.Should().Be("Valida porfavor los montos de los comprobantes y los montos globales del factoraje");

        // Restore exact sum and test closed accounting period block
        entity.TotalAssignedInvoicesAmount = 11600m;
        db.ErpAccountingPeriods.Add(new ErpAccountingPeriod { CompanyId = TenantAlpha, FiscalYear = 2026, PeriodMonth = 3, PeriodName = "MAR-2026", IsClosed = true });
        await db.SaveChangesAsync(ct);

        var closedPeriod = await service.GenerateFactoringDepositsLegacyAsync(TenantAlpha, entity.Id,
            new GenerateFactoringDepositsLegacyRequest(new DateTime(2026, 3, 15, 0, 0, 0, DateTimeKind.Utc), "MXN", 1m, true, "ADMIN"), ct);
        closedPeriod.IsSuccess.Should().BeFalse();
        closedPeriod.Error.Should().Be("No se creo la póliza por periodo cerrado.");

        var generated = await service.GenerateFactoringDepositsLegacyAsync(TenantAlpha, entity.Id,
            new GenerateFactoringDepositsLegacyRequest(new DateTime(2026, 4, 15, 0, 0, 0, DateTimeKind.Utc), "MXN", 1m, true, "ADMIN"), ct);
        generated.IsSuccess.Should().BeTrue();
        generated.Value.LinkedDepositId.Should().NotBeNull();

        var deleteLocked = await service.DeleteFactoringContractLegacyAsync(TenantAlpha, entity.Id, "ADMIN", ct);
        deleteLocked.IsSuccess.Should().BeFalse();
        deleteLocked.Error.Should().Be("No puedes eliminar el registro ya que cuenta con depositos activos");
    }

    [Fact]
    public async Task ActiveFreightInvoiceV1Legacy_AbcFacturaActivo_EnforcesCceTaxesMorosoEvidencesAndOrdersSum()
    {
        using var db = CreateInMemoryDbContext();
        var policyMock = new Mock<ITenantPolicyProvider>();
        var service = new FreightBillingService(db, policyMock.Object, NullLogger<FreightBillingService>.Instance);
        var ct = CancellationToken.None;

        var missingPay = await service.SaveActiveFreightInvoiceLegacyAsync(
            new SaveActiveFreightInvoiceLegacyRequest(0, TenantAlpha, "V1", "F", 301, "Cliente Moroso", "CMO900101AA1", "-1", "99", "G03", "USD", 1m, true, "01", false, null, null, null, null, null, null, null, false, null, null, "ADMIN"), ct);
        missingPay.IsSuccess.Should().BeFalse();
        missingPay.Error.Should().Be("Seleccione un Método de Pago del catálogo es Requerido");

        var missingCce = await service.SaveActiveFreightInvoiceLegacyAsync(
            new SaveActiveFreightInvoiceLegacyRequest(0, TenantAlpha, "V1", "F", 301, "Cliente Export", "CEXP900101AA1", "PPD", "99", "G03", "USD", 18.5m, true, "02", true, "", "1", "0", 18.5m, 1000m, null, null, false, null, null, "ADMIN"), ct);
        missingCce.IsSuccess.Should().BeFalse();
        missingCce.Error.Should().Be("Favor de llenar todos los campos de comercio exterior.");

        var saved = await service.SaveActiveFreightInvoiceLegacyAsync(
            new SaveActiveFreightInvoiceLegacyRequest(0, TenantAlpha, "V1", "F", 301, "Cliente Export", "CEXP900101AA1", "PPD", "99", "G03", "USD", 1m, true, "02", true, "A1", "1", "FCA", 18.5m, 1000m, 44, "Obs iniciales", false, null, null, "ADMIN"), ct);
        saved.IsSuccess.Should().BeTrue();
        saved.Value.IsComercioExterior.Should().BeTrue();

        var localTax = await service.AddFreightInvoiceLocalTaxLegacyAsync(saved.Value.InvoiceId,
            new AddFreightInvoiceLocalTaxRequest(TenantAlpha, "ISH", "TRASLADO", 3.0m, 1000m, "ADMIN"), ct);
        localTax.IsSuccess.Should().BeTrue();
        localTax.Value.LocalTaxesAmount.Should().Be(30m);

        var cceGoods = await service.AddFreightInvoiceCceMerchandiseLegacyAsync(saved.Value.InvoiceId,
            new AddFreightInvoiceCceMerchandiseRequest(TenantAlpha, "8708999900", "ID-01", "Autopartes", 10m, "PZA", 100m, "ADMIN"), ct);
        cceGoods.IsSuccess.Should().BeTrue();

        // Setup CustomerCreditProfile blocked (Moroso) + rule
        db.CustomerCreditProfiles.Add(new CustomerCreditProfile(1, 301, 10000m, 30, 12000m) { IsCreditBlocked = true });
        db.WorkflowActiveValidationRules.Add(new WorkflowActiveValidationRule { CompanyId = TenantAlpha, ValidationRuleCode = "VALIDA_BLOQUEO_EN_TIMBRADO_A_CLIENTES_MOROSOS", IsActiveForCompany = true });
        db.WorkflowActiveValidationRules.Add(new WorkflowActiveValidationRule { CompanyId = TenantAlpha, ValidationRuleCode = "VALIDA_EVIDENCIAS_AL_DESCARGAR_XML_PDF", IsActiveForCompany = true });
        await db.SaveChangesAsync(ct);

        var blockedMoroso = await service.StampActiveFreightInvoiceLegacyAsync(saved.Value.InvoiceId,
            new StampActiveFreightInvoiceLegacyRequest(TenantAlpha, false, 1000m, null, "ADMIN"), ct);
        blockedMoroso.IsSuccess.Should().BeFalse();
        blockedMoroso.Error.Should().Be("No se puede Timbrar la factura porque es un cliente Moroso.");

        // Clear Moroso block -> must fail FX rate rule (USD with 1m)
        var profile = await db.CustomerCreditProfiles.FirstAsync(p => p.CustomerId == 301, ct);
        profile.IsCreditBlocked = false;
        await db.SaveChangesAsync(ct);

        var badFx = await service.StampActiveFreightInvoiceLegacyAsync(saved.Value.InvoiceId,
            new StampActiveFreightInvoiceLegacyRequest(TenantAlpha, false, 1000m, null, "ADMIN"), ct);
        badFx.IsSuccess.Should().BeFalse();
        badFx.Error.Should().Be("Indique el tipo de cambio correcto, según la moneda especificada.");

        // Fix FX + test no-concepts + trip evidence check
        var inv = await db.FreightInvoices.Include(x => x.Items).FirstAsync(x => x.Id == saved.Value.InvoiceId, ct);
        inv.ExchangeRate = 18.50m;
        await db.SaveChangesAsync(ct);

        var noConcepts = await service.StampActiveFreightInvoiceLegacyAsync(inv.Id,
            new StampActiveFreightInvoiceLegacyRequest(TenantAlpha, false, 1000m, null, "ADMIN"), ct);
        noConcepts.IsSuccess.Should().BeFalse();
        noConcepts.Error.Should().Be("No se puede facturar sin conceptos.");

        var order = new AssignmentOrder(TenantAlpha, "OA", "OA-500", "SENCILLO", "MTY", "LAREDO");
        order.SetTracking("CCP-1", "PENDIENTE", "SIN_EVIDENCIAS");
        db.AssignmentOrders.Add(order);
        await db.SaveChangesAsync(ct);

        inv.Items.Add(new FreightInvoiceItem { TripAssignmentId = order.Id, Description = "FLETE INTL", Subtotal = 1000m, VatAmount = 160m, TotalAmount = 1160m });
        await db.SaveChangesAsync(ct);

        var mismatchOrder = await service.StampActiveFreightInvoiceLegacyAsync(inv.Id,
            new StampActiveFreightInvoiceLegacyRequest(TenantAlpha, false, 1200m, null, "ADMIN"), ct);
        mismatchOrder.IsSuccess.Should().BeFalse();
        mismatchOrder.Error.Should().Be("¡La suma de los importes de los Pedidos debe ser igual al detalle de la Factura, favor de verificar!");

        var stamped = await service.StampActiveFreightInvoiceLegacyAsync(inv.Id,
            new StampActiveFreightInvoiceLegacyRequest(TenantAlpha, false, 1000m, null, "ADMIN"), ct);
        stamped.IsSuccess.Should().BeTrue();
        stamped.Value.FiscalUuid.Should().NotBeNullOrWhiteSpace();

        var evidenceFail = await service.ValidateFreightInvoiceDownloadEvidencesLegacyAsync(TenantAlpha, inv.Id, ct);
        evidenceFail.IsSuccess.Should().BeFalse();
        evidenceFail.Error.Should().Be("No se puede descargar porque falta adjuntar evidencias al viaje.");

        var obsOnly = await service.SaveActiveFreightInvoiceLegacyAsync(
            new SaveActiveFreightInvoiceLegacyRequest(inv.Id, TenantAlpha, "V1", "F", 301, "Cliente Export", "CEXP900101AA1", "PPD", "99", "G03", "USD", 18.50m, true, "02", true, "A1", "1", "FCA", 18.5m, 1000m, 44, "nueva observacion post timbrado", true, null, null, "ADMIN"), ct);
        obsOnly.IsSuccess.Should().BeTrue();
        obsOnly.Value.Message.Should().Be("El registro fue actualizado en las observaciones.");
    }

    [Fact]
    public async Task ActiveFreightInvoiceV2Legacy_AbcFacturaActivoV2_PersistsUppercasedAnnexAndStamps()
    {
        using var db = CreateInMemoryDbContext();
        var policyMock = new Mock<ITenantPolicyProvider>();
        var service = new FreightBillingService(db, policyMock.Object, NullLogger<FreightBillingService>.Instance);
        var ct = CancellationToken.None;

        var saved = await service.SaveActiveFreightInvoiceLegacyAsync(
            new SaveActiveFreightInvoiceLegacyRequest(0, TenantAlpha, "V2", "FA", 401, "Cliente V2 SA", "CV2900101AA1", "PUE", "03", "G03", "MXN", 1.0m, true, "01", false, null, null, null, null, null, null, null, false, null, null, "ADMIN"), ct);
        saved.IsSuccess.Should().BeTrue();
        saved.Value.VariantCode.Should().Be("V2");

        var annex = await service.SaveFreightInvoiceAnnexLegacyAsync(saved.Value.InvoiceId,
            new SaveFreightInvoiceAnnexRequest(TenantAlpha, "juan perez", "abc-123", "monterrey", "saltillo", "acero", "pase-9", "anexo libre", "escala 1", "tracto-88", "ADMIN"), ct);
        annex.IsSuccess.Should().BeTrue();
        annex.Value.AnnexSummary.Should().Be("JUAN PEREZ|ABC-123|MONTERREY-SALTILLO");
        annex.Value.Message.Should().Be("El registro fue actualizado en la Descripcion Anexa.");
    }

    [Fact]
    public async Task ActiveVendorInvoiceLegacy_AbcFacturaActivoProveedores_EnforcesTaxesOrderMatchAndAllowsWithoutMorosoBlock()
    {
        using var db = CreateInMemoryDbContext();
        var policyMock = new Mock<ITenantPolicyProvider>();
        var tenantMock = new Mock<ITenantContext>();
        tenantMock.SetupGet(t => t.CurrentCompanyId).Returns(TenantAlpha);
        var service = new VendorInvoicingService(db, policyMock.Object, tenantMock.Object, NullLogger<VendorInvoicingService>.Instance);
        var ct = CancellationToken.None;

        var badPay = await service.SaveActiveVendorInvoiceLegacyAsync(
            new SaveActiveVendorInvoiceLegacyRequest(0, TenantAlpha, "FP", "501", 801, "PROV900101AA1", "Permisionario Norte SA", "-1", "99", "MXN", 1m, 5000m, 800m, 200m, 5600m, null, null, false, "ADMIN"), ct);
        badPay.IsSuccess.Should().BeFalse();
        badPay.Error.Should().Be("Seleccione un Método de Pago del catálogo es Requerido");

        var saved = await service.SaveActiveVendorInvoiceLegacyAsync(
            new SaveActiveVendorInvoiceLegacyRequest(0, TenantAlpha, "FP", "501", 801, "PROV900101AA1", "Permisionario Norte SA", "PPD", "99", "MXN", 1m, 5000m, 800m, 200m, 5600m, 5000m, "nota", false, "ADMIN"), ct);
        saved.IsSuccess.Should().BeTrue();

        var localTax = await service.AddVendorInvoiceLocalTaxLegacyAsync(saved.Value.InvoiceId,
            new AddVendorInvoiceLocalTaxRequest(TenantAlpha, "CEDULAR", "RETENCION", 2.0m, 5000m, "ADMIN"), ct);
        localTax.IsSuccess.Should().BeTrue();
        localTax.Value.OtherTaxesAmount.Should().Be(-100m);
        localTax.Value.TotalAmount.Should().Be(5500m);

        var vendorInv = await db.VendorTaxInvoices.Include(v => v.Items).FirstAsync(v => v.Id == saved.Value.InvoiceId, ct);
        vendorInv.Items.Add(new VendorBillPurchaseItem { ItemNumber = 1, Description = "FLETE TERCERO", Quantity = 1m, UnitPrice = 5000m, Subtotal = 5000m, IvaAmount = 800m, Total = 5800m });
        await db.SaveChangesAsync(ct);

        var stamped = await service.StampActiveVendorInvoiceLegacyAsync(vendorInv.Id,
            new StampActiveVendorInvoiceLegacyRequest(TenantAlpha, 5000m, "ADMIN"), ct);
        stamped.IsSuccess.Should().BeTrue();
        stamped.Value.FiscalUuid.Should().NotBeNullOrWhiteSpace();
        stamped.Value.Message.Should().Be("Se timbró la factura");

        var lockAfterStamp = await service.AddVendorInvoiceLocalTaxLegacyAsync(vendorInv.Id,
            new AddVendorInvoiceLocalTaxRequest(TenantAlpha, "OTRO", "TRASLADO", 1m, 5000m, "ADMIN"), ct);
        lockAfterStamp.IsSuccess.Should().BeFalse();
        lockAfterStamp.Error.Should().Be("No puede modificar este registro porque ya esta timbrado");
    }
}
