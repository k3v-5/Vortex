using System;
using System.Linq;
using System.Threading.Tasks;
using FluentAssertions;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Vortex.Application.Dtos;
using Vortex.Application.Features.Governance.Dtos;
using Vortex.Application.Features.Treasury.DTOs;
using Vortex.Application.Tenancy;
using Vortex.Domain.Entities;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;
using Vortex.Infrastructure.Tenancy;
using Vortex.PacEmulator.Contracts;
using Xunit;

namespace Vortex.Tests.Features;

public class SubLotD01124LegacyParityTests
{
    private const int CompanyOne = 1;
    private const int CompanyTwo = 2;

    private static VortexDbContext CreateDb(string name)
    {
        var opts = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase($"{name}_{Guid.NewGuid()}")
            .Options;
        return new VortexDbContext(opts);
    }

    private static async Task SeedCompaniesAsync(VortexDbContext db)
    {
        db.Companies.AddRange(
            new Company(CompanyOne, "Vortex Transportes Uno SA", "Vortex Uno", "VTU010101AAA", "V1"),
            new Company(CompanyTwo, "Vortex Transportes Dos SA", "Vortex Dos", "VTD020202BBB", "V2"));
        await db.SaveChangesAsync();
    }

    private static ITenantContext CreateTenant(int companyId = CompanyOne)
    {
        var tc = new TenantContext();
        tc.SetTenant(companyId, "qa.d01124");
        return tc;
    }

    private static TreasuryService CreateTreasuryService(VortexDbContext db, int companyId = CompanyOne) => new(
        db,
        Mock.Of<ITenantPolicyProvider>(),
        CreateTenant(companyId),
        Mock.Of<IPacTimbradoService>(),
        NullLogger<TreasuryService>.Instance,
        Mock.Of<IValidator<CreateBankAccountRequest>>(),
        Mock.Of<IValidator<CreateBankMovementRequest>>(),
        Mock.Of<IValidator<ReconcileBankMovementRequest>>(),
        Mock.Of<IValidator<CreatePaymentComplementRequest>>());

    private static CorporateGovernanceService CreateGovernanceService(VortexDbContext db, int companyId = CompanyOne) => new(
        db,
        Mock.Of<ITenantPolicyProvider>(),
        CreateTenant(companyId),
        NullLogger<CorporateGovernanceService>.Instance);

    [Fact]
    public async Task AccountingCxpApplications_ShouldNormalizeRespectClosedPeriodAndClearCreditNoteIds()
    {
        await using var db = CreateDb(nameof(AccountingCxpApplications_ShouldNormalizeRespectClosedPeriodAndClearCreditNoteIds));
        await SeedCompaniesAsync(db);

        db.AccountingPeriods.Add(new AccountingPeriod
        {
            CompanyId = CompanyOne,
            FiscalYear = 2026,
            PeriodNumber = 10,
            StartDateUtc = new DateTime(2026, 10, 1, 0, 0, 0, DateTimeKind.Utc),
            EndDateUtc = new DateTime(2026, 10, 31, 23, 59, 59, DateTimeKind.Utc),
            Status = "CERRADO"
        });
        db.AccountingCxpApplicationRecords.Add(new AccountingCxpApplicationRecord
        {
            CompanyId = CompanyTwo,
            VendorInvoiceId = 999,
            InvoiceFolio = "C2-1",
            AppliedAmount = 1000m,
            ApplicationType = "PAGO",
            CurrencyCode = "PESOS",
            Status = "PENDIENTE"
        });
        await db.SaveChangesAsync();

        var svc = CreateTreasuryService(db);

        var closedSave = await svc.SaveAccountingCxpApplicationLegacyAsync(CompanyOne, new SaveAccountingCxpApplicationRequest(
            CompanyOne, 0, 10, "pol-10", 101, "fac-101", 5, 30, "Proveedor Norte SA",
            1250.50m, " pago_cxp ", " ref-abc ", " abono refacciones ",
            new DateTime(2026, 10, 15, 0, 0, 0, DateTimeKind.Utc), null, " mxn ", "qa.cxp"), "qa.cxp");
        closedSave.IsSuccess.Should().BeTrue();
        closedSave.Value!.ApplicationType.Should().Be("PAGO_CXP");
        closedSave.Value.Reference.Should().Be("REF-ABC");
        closedSave.Value.Concept.Should().Be("ABONO REFACCIONES");
        closedSave.Value.CurrencyCode.Should().Be("MXN");
        closedSave.Value.ExchangeRate.Should().Be(1.0000m);

        var openSave = await svc.SaveAccountingCxpApplicationLegacyAsync(CompanyOne, new SaveAccountingCxpApplicationRequest(
            CompanyOne, 0, 11, "pol-11", 102, "fac-102", 5, 30, "Proveedor Norte SA",
            2500.00m, "nota_credito", "ref-nc", "nc descuento",
            new DateTime(2026, 11, 5, 0, 0, 0, DateTimeKind.Utc), 18.45m, "usd", "qa.cxp"), "qa.cxp");
        openSave.IsSuccess.Should().BeTrue();

        var openEntity = await db.AccountingCxpApplicationRecords.FirstAsync(a => a.Id == openSave.Value!.Id);
        openEntity.CreditNoteId = 71;
        openEntity.CreditNoteXmlId = 72;
        openEntity.CreditNotePdfId = 73;
        await db.SaveChangesAsync();

        var subRows = await svc.QueryAccountingCxpApplicationsLegacyAsync(
            CompanyOne, isSubBrowser: true, reference: "REF-NC", concept: null);
        subRows.Value.Should().ContainSingle(r => r.Id == openSave.Value!.Id);

        var closedOnlyBatch = await svc.BatchApplyCxpAccountingLegacyAsync(
            CompanyOne, new BatchApplyCxpAccountingRequest(CompanyOne, false, new[] { closedSave.Value.Id }, "qa.cxp"), "qa.cxp");
        closedOnlyBatch.IsSuccess.Should().BeTrue();
        closedOnlyBatch.Value!.AppliedCount.Should().Be(0);
        closedOnlyBatch.Value.ClosedPeriodCount.Should().Be(1);
        closedOnlyBatch.Value.Message.Should().Be("No se Genero ningúna Aplicacion, revise la fecha, periodo cerrado!");

        var mixedBatch = await svc.BatchApplyCxpAccountingLegacyAsync(
            CompanyOne, new BatchApplyCxpAccountingRequest(CompanyOne, true, new[] { closedSave.Value.Id, openSave.Value!.Id }, "qa.cxp"), "qa.cxp");
        mixedBatch.IsSuccess.Should().BeTrue();
        mixedBatch.Value!.AppliedCount.Should().Be(1);
        mixedBatch.Value.ClosedPeriodCount.Should().Be(1);
        mixedBatch.Value.Message.Should().Be("Aplicaciones Generadas.");
        mixedBatch.Value.UpdatedItems.Should().ContainSingle(i =>
            i.Id == openSave.Value.Id &&
            i.Status == "APLICADO" &&
            i.CreditNoteId == null &&
            i.CreditNoteXmlId == null &&
            i.CreditNotePdfId == null);

        var listAll = await svc.QueryAccountingCxpApplicationsLegacyAsync(CompanyOne);
        listAll.Value.Should().HaveCount(2);
        listAll.Value.Should().NotContain(x => x.CompanyId == CompanyTwo);
    }

    [Fact]
    public async Task CxpOrderApplicationsAndInvoicePaymentApps_ShouldEnforceAvailableBalanceTotalsAndExport()
    {
        await using var db = CreateDb(nameof(CxpOrderApplicationsAndInvoicePaymentApps_ShouldEnforceAvailableBalanceTotalsAndExport));
        await SeedCompaniesAsync(db);

        var cxpInvoice = new VendorInvoice
        {
            CompanyId = CompanyOne,
            VendorId = 88,
            VendorLegalName = "Refacciones del Sur SA",
            Series = "PR",
            Folio = "8801",
            Uuid = "UUID-CXP-8801",
            TotalAmount = 5000m,
            CurrentBalance = 5000m,
            Status = "RECIBIDA"
        };
        var order = new CustomerFreightOrder
        {
            CompanyId = CompanyOne,
            Folio = "PED-2026-88",
            CustomerName = "Acero Industrial SA",
            TotalAmount = 12000m,
            Status = FreightOrderStatus.EntregadoPendienteFacturar
        };
        var deposit = new CustomerBankDepositRecord
        {
            CompanyId = CompanyOne,
            Folio = "DEP-900",
            ReferenciaSpei = "SPEI-900112",
            ImporteTotal = 3500m
        };
        db.VendorInvoices.Add(cxpInvoice);
        db.CustomerFreightOrders.Add(order);
        db.CustomerBankDepositRecords.Add(deposit);
        await db.SaveChangesAsync();

        var payApp = new CustomerPaymentApplicationRecord
        {
            CompanyId = CompanyOne,
            Folio = "AP-900",
            DepositoId = deposit.Id,
            ClienteNombre = "Acero Industrial SA",
            FechaAplicacion = new DateTime(2026, 11, 2, 0, 0, 0, DateTimeKind.Utc),
            MontoTotalAplicado = 3500m,
            Estatus = "Aplicado"
        };
        db.CustomerPaymentApplicationRecords.Add(payApp);
        await db.SaveChangesAsync();

        db.CustomerPaymentApplicationItemRecords.Add(new CustomerPaymentApplicationItemRecord
        {
            AplicacionId = payApp.Id,
            FacturaId = 7001,
            SerieDR = "F",
            FolioDR = "7001",
            UuidFactura = "UUID-CFDI-7001",
            MonedaDR = "MXN",
            EquivalenciaDR = 1m,
            NumParcialidad = 1,
            ImpSaldoAnt = 5000m,
            ImpPagado = 3500m,
            ImpSaldoInsoluto = 1500m,
            BaseIva16 = 3017.24m,
            ImporteIva16 = 482.76m,
            RetencionIva4 = 120.69m
        });
        await db.SaveChangesAsync();

        var svc = CreateTreasuryService(db);

        var exceed = await svc.ApplyCxpToOrderLegacyAsync(
            CompanyOne, new ApplyCxpToOrderRequest(CompanyOne, cxpInvoice.Id, order.Id, 6000m, null, "qa.cxp"), "qa.cxp");
        exceed.IsSuccess.Should().BeFalse();
        exceed.Error.Should().Be("El monto excede el saldo disponible.");

        var applied1 = await svc.ApplyCxpToOrderLegacyAsync(
            CompanyOne, new ApplyCxpToOrderRequest(CompanyOne, cxpInvoice.Id, order.Id, 3200m, "Primer abono", "qa.cxp"), "qa.cxp");
        applied1.IsSuccess.Should().BeTrue();
        applied1.Value!.Message.Should().Be("Se aplicó el monto correctamente.");
        applied1.Value.UpdatedHeader.AppliedToOrdersAmount.Should().Be(3200m);
        applied1.Value.UpdatedHeader.AvailableOrderBalance.Should().Be(1800m);

        var grid = await svc.GetCxpOrderApplicationsGridLegacyAsync(CompanyOne, cxpInvoice.Id);
        grid.Value!.Header!.VendorName.Should().Be("Refacciones del Sur SA");
        grid.Value.Rows.Should().ContainSingle(r => r.ServiceOrderFolio == "PED-2026-88");

        var removed = await svc.RemoveCxpOrderApplicationLegacyAsync(CompanyOne, applied1.Value.Application.Id, "qa.cxp");
        removed.IsSuccess.Should().BeTrue();
        removed.Value.Should().Be("Se quitó el pedido correctamente.");

        var gridAfterDelete = await svc.GetCxpOrderApplicationsGridLegacyAsync(CompanyOne, cxpInvoice.Id);
        gridAfterDelete.Value!.Header!.AvailableOrderBalance.Should().Be(5000m);

        var payReport = await svc.QueryInvoicePaymentApplicationsLegacyAsync(
            CompanyOne, new DateTime(2026, 11, 1), new DateTime(2026, 11, 30), "Acero");
        payReport.IsSuccess.Should().BeTrue();
        payReport.Value!.Totals.TotalPaidAmount.Should().Be(3500m);
        payReport.Value.Totals.TotalRemainingBalance.Should().Be(1500m);
        payReport.Value.Totals.TotalPaidFormattedEsMx.Should().Contain("3,500.00");

        var export = await svc.ExportInvoicePaymentApplicationsLegacyAsync(CompanyOne);
        export.IsSuccess.Should().BeTrue();
        export.Value!.FileName.Should().StartWith("AplicacionesDePagoAFacturas").And.EndWith(".xls");
        export.Value.HtmlExcelPayload.Should().Contain("DEP-900").And.Contain("Acero Industrial SA");
    }

    [Fact]
    public async Task ToolAccessoriesCrudStockApplyReturnGroupAndResponsible_ShouldEnforceLegacyParity()
    {
        await using var db = CreateDb(nameof(ToolAccessoriesCrudStockApplyReturnGroupAndResponsible_ShouldEnforceLegacyParity));
        await SeedCompaniesAsync(db);

        db.Employees.AddRange(
            new Employee(11, "EMP-11", "Carlos Vega", "VEGC900101AAA", "CURP11", "OPERADOR", "LIC11", CompanyOne),
            new Employee(12, "EMP-12", "Luis Mora", "MORL910202BBB", "CURP12", "OPERADOR", "LIC12", CompanyOne),
            new Employee(13, "EMP-13", "Elena Solis", "SOLE920303CCC", "CURP13", "JEFE PATIO", null, CompanyOne));
        db.Units.AddRange(
            new Unit(21, "TR-21", "VIN21", "PLA21", "KENWORTH", 2024, "TRACTOCAMION", CompanyOne),
            new Unit(22, "TR-22", "VIN22", "PLA22", "FREIGHTLINER", 2025, "TRACTOCAMION", CompanyOne));
        var prod = new ProductMasterLegacyRecord
        {
            CompanyId = CompanyOne,
            Code = "HERR-501",
            Description = "Gato Hidraulico 20T",
            UnitOfMeasure = "PZA"
        };
        db.ProductMasterLegacyRecords.Add(prod);
        await db.SaveChangesAsync();

        db.WarehouseStockItems.Add(new WarehouseStockItem
        {
            CompanyId = CompanyOne,
            WarehouseStoreId = 5,
            ProductId = prod.Id,
            ProductCode = prod.Code,
            Description = prod.Description,
            CurrentPhysicalStock = 10m,
            AvailableStock = 10m
        });
        await db.SaveChangesAsync();

        var svc = CreateGovernanceService(db);

        var tRes = await svc.SaveToolAccessoryTypeLegacyAsync(CompanyOne, new SaveToolAccessoryTypeRequest(CompanyOne, 0, null, "HERR", "Herramienta Operador", "qa.tool"), "qa.tool");
        var stRes = await svc.SaveToolAccessorySubTypeLegacyAsync(CompanyOne, new SaveToolAccessoryTypeRequest(CompanyOne, 0, tRes.Value!.Id, "KIT", "Kit Carretera", "qa.tool"), "qa.tool");

        var badHdr = await svc.SaveToolAccessoryHeaderLegacyAsync(CompanyOne, new SaveToolAccessoryHeaderRequest(CompanyOne, 0, 0, stRes.Value!.Id, "Patio", null, "qa.tool"), "qa.tool");
        badHdr.Error.Should().Be("Es necesario elegir un Tipo y SubTipo");

        var hdr = await svc.SaveToolAccessoryHeaderLegacyAsync(CompanyOne, new SaveToolAccessoryHeaderRequest(CompanyOne, 0, tRes.Value.Id, stRes.Value.Id, "Patio Norte", "Asignacion inicial", "qa.tool"), "qa.tool");
        hdr.Value!.Message.Should().Be("El registro se guardó correctamente.");

        var det1 = await svc.AddToolAccessoryDetailLegacyAsync(CompanyOne, new AddToolAccessoryDetailRequest(CompanyOne, hdr.Value.Id, 11, 21, "Unidad 21", "qa.tool"), "qa.tool");
        det1.IsSuccess.Should().BeTrue();

        var dupUnit = await svc.AddToolAccessoryDetailLegacyAsync(CompanyOne, new AddToolAccessoryDetailRequest(CompanyOne, hdr.Value.Id, 12, 21, "Duplicada", "qa.tool"), "qa.tool");
        dupUnit.ErrorCode.Should().Be("CONFLICT");
        dupUnit.Error.Should().Be("La unidad ya ha sido asignada, favor de elegir una diferente");

        var det2 = await svc.AddToolAccessoryDetailLegacyAsync(CompanyOne, new AddToolAccessoryDetailRequest(CompanyOne, hdr.Value.Id, 12, 22, "Unidad 22", "qa.tool"), "qa.tool");
        det2.IsSuccess.Should().BeTrue();

        var overQty = await svc.SetToolAccessoryProductQuantityLegacyAsync(
            CompanyOne, new SetToolAccessoryProductQuantityRequest(CompanyOne, det1.Value!.Id, prod.Id, 5, 15m, true, "qa.tool"), "qa.tool");
        overQty.IsSuccess.Should().BeFalse();

        var qtyOk = await svc.SetToolAccessoryProductQuantityLegacyAsync(
            CompanyOne, new SetToolAccessoryProductQuantityRequest(CompanyOne, det1.Value.Id, prod.Id, 5, 4m, true, "qa.tool"), "qa.tool");
        qtyOk.IsSuccess.Should().BeTrue();

        var applied = await svc.ApplyToolAccessoryDetailLegacyAsync(CompanyOne, det1.Value.Id, "qa.tool");
        applied.Value.Should().Be("Herramientas aplicadas correctamente");
        (await db.WarehouseStockItems.FirstAsync(w => w.ProductId == prod.Id)).AvailableStock.Should().Be(6m);

        var returned = await svc.ReturnToolAccessoryProductsLegacyAsync(
            CompanyOne, new ReturnToolAccessoryProductRequest(CompanyOne, det1.Value.Id, qtyOk.Value!.Id, 1m, "qa.tool"), "qa.tool");
        returned.Value.Should().Be("Productos devueltos exitosamente");
        (await db.WarehouseStockItems.FirstAsync(w => w.ProductId == prod.Id)).AvailableStock.Should().Be(7m);

        var singleGroup = await svc.GroupToolAccessoriesLegacyAsync(
            CompanyOne, new GroupToolAccessoriesRequest(CompanyOne, new[] { det1.Value.Id }, 13, "Solo uno", "qa.tool"), "qa.tool");
        singleGroup.Error.Should().Be("Selecciona al menos 2 asignaciones");

        var grouped = await svc.GroupToolAccessoriesLegacyAsync(
            CompanyOne, new GroupToolAccessoriesRequest(CompanyOne, new[] { det1.Value.Id, det2.Value!.Id }, 13, "Consolidado patio", "qa.tool"), "qa.tool");
        grouped.Value.Should().Be("Se agruparon las asignaciones correctamente");

        var changedResp = await svc.ChangeToolAccessoryResponsibleLegacyAsync(
            CompanyOne, new ChangeToolAccessoryResponsibleRequest(CompanyOne, det1.Value.Id, 12, "Cambio turno", "qa.tool"), "qa.tool");
        changedResp.Value.Should().Be("Responsable actualizado correctamente");

        var report = await svc.QueryToolAccessoryReportLegacyAsync(CompanyOne, tRes.Value.Id, stRes.Value.Id, 12, "TR-21");
        report.Value.Should().ContainSingle(r => r.DetailId == det1.Value.Id && r.AssignedUnitsTotal == 4m && r.ReturnedUnitsTotal == 1m);

        var histCount = await db.ToolAccessoryResponsibleHistories.CountAsync(h => h.DetailId == det1.Value.Id);
        histCount.Should().Be(2);
    }
}
