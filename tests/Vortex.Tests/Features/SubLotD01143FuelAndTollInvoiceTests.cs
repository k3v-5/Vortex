using System;
using System.Collections.Generic;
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
using Vortex.Infrastructure.Policies;
using Vortex.Infrastructure.Services;
using Vortex.PacEmulator.Contracts;
using Xunit;

namespace Vortex.Tests.Features;

public class SubLotD01143FuelAndTollInvoiceTests
{
    private static FuelDieselService CreateFuelService(VortexDbContext db)
    {
        var tenantCtx = new Mock<ITenantContext>();
        tenantCtx.Setup(c => c.CurrentCompanyId).Returns(1);
        tenantCtx.Setup(c => c.CurrentUser).Returns("diesel_admin");

        var policyProvider = new Mock<ITenantPolicyProvider>();
        policyProvider.Setup(p => p.GetPolicy<IFuelDieselPolicy>(It.IsAny<int>()))
            .Returns(new DefaultFuelDieselPolicy());

        return new FuelDieselService(db, tenantCtx.Object, policyProvider.Object);
    }

    [Fact]
    public async Task L742_FuelLoadCxPReconciliation_ShouldGuardPriceEditByCompanyParamAndLinkUnlinkLoads()
    {
        var options = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase($"SubLotD01143FuelCxP_{Guid.NewGuid()}")
            .Options;

        await using var db = new VortexDbContext(options);
        var cxp = new VendorInvoice
        {
            CompanyId = 1,
            VendorId = 301,
            VendorRfc = "GAS010101AAA",
            VendorLegalName = "COMBUSTIBLES NORTE",
            Series = "CXP",
            Folio = "742",
            Uuid = "UUID-CXP-742",
            IssueDateUtc = DateTime.UtcNow,
            DueDateUtc = DateTime.UtcNow.AddDays(15),
            TotalAmount = 3750m,
            CurrentBalance = 3750m
        };
        var load = new FuelLoadingEvent
        {
            CompanyId = 1,
            LoadingFolio = "CARGA-742",
            VehicleCode = "T-742",
            DriverId = 12,
            DriverFullName = "Luis Ruiz",
            GasStationId = 1,
            GasStationName = "Estacion MTY",
            FuelDateUtc = DateTime.UtcNow,
            LitersLoaded = 100m,
            CostPerLiter = 24m,
            TotalCost = 2400m,
            OdometerAtLoading = 50000m
        };
        db.VendorInvoices.Add(cxp);
        db.FuelLoadingEvents.Add(load);
        await db.SaveChangesAsync();

        var service = CreateFuelService(db);

        // Editing unit price without company parameter enabled is rejected
        var blockedPrice = await service.UpdateFuelLoadLitersOrPriceLegacyAsync(
            new UpdateFuelLoadLitersOrPriceLegacyRequest(1, load.Id, 120m, 25m, "auditor"));
        blockedPrice.IsSuccess.Should().BeFalse();
        blockedPrice.ErrorCode.Should().Be("PRICE_EDIT_DISABLED");

        // Updating liters only succeeds & recalculates TotalCost = 120 * 24 = 2880
        var updatedLiters = await service.UpdateFuelLoadLitersOrPriceLegacyAsync(
            new UpdateFuelLoadLitersOrPriceLegacyRequest(1, load.Id, 120m, null, "auditor"));
        updatedLiters.IsSuccess.Should().BeTrue();
        updatedLiters.Value!.TotalCost.Should().Be(2880m);

        // Enable puedeEditarPrecioCargaDiesel dynamically -> price edit now succeeds
        db.CompanyParameterSettings.Add(new CompanyParameterSetting
        {
            CompanyId = 1,
            ParameterKey = "puedeEditarPrecioCargaDiesel",
            ParameterName = "Permitir editar precio diesel",
            ParameterValue = "1"
        });
        await db.SaveChangesAsync();

        var updatedPrice = await service.UpdateFuelLoadLitersOrPriceLegacyAsync(
            new UpdateFuelLoadLitersOrPriceLegacyRequest(1, load.Id, 150m, 25m, "auditor"));
        updatedPrice.IsSuccess.Should().BeTrue();
        updatedPrice.Value!.TotalCost.Should().Be(3750m);

        // Link to CxP, prevent duplicate, and unlink cleanly
        var linked = await service.LinkFuelLoadsToCxPLegacyAsync(
            new LinkFuelLoadsToCxPLegacyRequest(1, cxp.Id, new List<int> { load.Id }, "auditor"));
        linked.IsSuccess.Should().BeTrue();
        linked.Value![0].LineAmount.Should().Be(3750m);

        var dupLink = await service.LinkFuelLoadsToCxPLegacyAsync(
            new LinkFuelLoadsToCxPLegacyRequest(1, cxp.Id, new List<int> { load.Id }, "auditor"));
        dupLink.IsSuccess.Should().BeFalse();

        var unlinked = await service.UnlinkFuelLoadsFromCxPLegacyAsync(
            new UnlinkFuelLoadsFromCxPLegacyRequest(1, cxp.Id, new List<int> { load.Id }, "auditor"));
        unlinked.IsSuccess.Should().BeTrue();
        (await db.FuelLoadingEvents.FindAsync(load.Id))!.Status.Should().Be("PENDIENTE_CONCILIAR");
    }

    [Fact]
    public async Task L743_FuelInvoiceReconciliation_ShouldComputeCommissionNetMarginGuardDuplicateCxPAndLockAfterSend()
    {
        var options = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase($"SubLotD01143FuelInv_{Guid.NewGuid()}")
            .Options;

        await using var db = new VortexDbContext(options);
        db.CompanyParameterSettings.AddRange(
            new CompanyParameterSetting { CompanyId = 1, ParameterKey = "esMargenConciliacionCargasDieselFactura", ParameterValue = "true" },
            new CompanyParameterSetting { CompanyId = 1, ParameterKey = "MARGEN_CONCILIACION_CARGAS_DIESEL_FACTURA", ParameterValue = "5.00" });

        var invoice = new VendorInvoice
        {
            CompanyId = 1,
            VendorId = 302,
            VendorRfc = "PET010101AAA",
            VendorLegalName = "PETRO EXPRESS SA",
            Series = "DIE",
            Folio = "743",
            Uuid = "UUID-DIE-743",
            IssueDateUtc = DateTime.UtcNow,
            DueDateUtc = DateTime.UtcNow.AddDays(30),
            TotalAmount = 10000m,
            CurrentBalance = 10000m
        };
        var load = new FuelLoadingEvent
        {
            CompanyId = 1,
            LoadingFolio = "CARGA-743",
            VehicleCode = "T-743",
            DriverId = 14,
            DriverFullName = "Raul Vega",
            GasStationId = 2,
            GasStationName = "Petro Express",
            FuelDateUtc = DateTime.UtcNow,
            LitersLoaded = 400m,
            CostPerLiter = 24m,
            TotalCost = 9600m,
            OdometerAtLoading = 88000m
        };
        db.VendorInvoices.Add(invoice);
        db.FuelLoadingEvents.Add(load);
        await db.SaveChangesAsync();

        var service = CreateFuelService(db);

        // ExpectedNet = 10000 - 500 + 80 + 12.80 = 9592.80 vs 9600 => variance -7.20 (exceeds 5)
        var comm1 = await service.UpdateFuelInvoiceCommissionLegacyAsync(
            new UpdateFuelInvoiceCommissionLegacyRequest(1, invoice.Id, 500m, 80m, 12.80m, "auditor"));
        comm1.IsSuccess.Should().BeTrue();
        comm1.Value!.ExpectedInvoiceNet.Should().Be(9592.80m);

        var linked = await service.LinkFuelLoadsToVendorInvoiceLegacyAsync(
            new LinkFuelLoadsToVendorInvoiceLegacyRequest(1, invoice.Id, new List<int> { load.Id }, "auditor"));
        linked.IsSuccess.Should().BeTrue();

        var sendBlocked = await service.SendFuelInvoiceReconciliationToCxPLegacyAsync(
            new SendFuelInvoiceReconciliationToCxPLegacyRequest(1, invoice.Id, "auditor"));
        sendBlocked.IsSuccess.Should().BeFalse();
        sendBlocked.ErrorCode.Should().Be("MARGIN_EXCEEDED");

        // Adjust discount to 495 => ExpectedNet = 9597.80 vs 9600 => |variance| = 2.20 <= 5.00
        var comm2 = await service.UpdateFuelInvoiceCommissionLegacyAsync(
            new UpdateFuelInvoiceCommissionLegacyRequest(1, invoice.Id, 495m, 80m, 12.80m, "auditor"));
        comm2.IsSuccess.Should().BeTrue();
        comm2.Value!.CanSendToCxP.Should().BeTrue();

        var sent = await service.SendFuelInvoiceReconciliationToCxPLegacyAsync(
            new SendFuelInvoiceReconciliationToCxPLegacyRequest(1, invoice.Id, "auditor"));
        sent.IsSuccess.Should().BeTrue();
        sent.Value!.LinkedCxPId.Should().Be(invoice.Id);

        // Duplicate send & post-CxP unlink blocked
        var dupSend = await service.SendFuelInvoiceReconciliationToCxPLegacyAsync(
            new SendFuelInvoiceReconciliationToCxPLegacyRequest(1, invoice.Id, "auditor"));
        dupSend.IsSuccess.Should().BeFalse();
        dupSend.Error.Should().Contain($"Factura ya relacionada en una CXP:{invoice.Id}. Favor de Revisar.");

        var lockedUnlink = await service.UnlinkFuelLoadsFromVendorInvoiceLegacyAsync(
            new UnlinkFuelLoadsFromVendorInvoiceLegacyRequest(1, invoice.Id, new List<int> { load.Id }, "auditor"));
        lockedUnlink.IsSuccess.Should().BeFalse();
        lockedUnlink.ErrorCode.Should().Be("CXP_LOCKED");
    }

    [Fact]
    public async Task L744AndL745_TollAndIaveInvoiceReconciliation_ShouldSupportInsertDeleteExcelImportMarginAndCxPGuard()
    {
        var options = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase($"SubLotD01143Tolls_{Guid.NewGuid()}")
            .Options;

        await using var db = new VortexDbContext(options);
        db.CompanyParameterSettings.Add(new CompanyParameterSetting
        {
            CompanyId = 1,
            ParameterKey = "MARGEN_CONCILIACION_CASETA_FACTURA",
            ParameterValue = "10.00"
        });

        var tollInv = new VendorInvoice
        {
            CompanyId = 1, VendorId = 401, VendorRfc = "CAP010101AAA", VendorLegalName = "CAPUFE",
            Series = "CAS", Folio = "744", Uuid = "UUID-CAS-744", IssueDateUtc = DateTime.UtcNow,
            DueDateUtc = DateTime.UtcNow.AddDays(15), TotalAmount = 320m, CurrentBalance = 320m
        };
        var iaveInv = new VendorInvoice
        {
            CompanyId = 1, VendorId = 402, VendorRfc = "IAV010101AAA", VendorLegalName = "PASE IAVE",
            Series = "IAV", Folio = "745", Uuid = "UUID-IAV-745", IssueDateUtc = DateTime.UtcNow,
            DueDateUtc = DateTime.UtcNow.AddDays(15), TotalAmount = 1000m, CurrentBalance = 1000m
        };
        var tx1 = new IaveTagTransaction
        {
            CompanyId = 1, TagNumber = "TAG-744-1", VehicleUnitNumber = "T-10", TollBoothName = "PALMILLAS",
            LaneNumber = "C1", CrossingDateTimeUtc = DateTime.UtcNow, DebitedAmount = 320m
        };
        var tx2 = new IaveTagTransaction
        {
            CompanyId = 1, TagNumber = "TAG-744-2", VehicleUnitNumber = "T-11", TollBoothName = "QUERETARO",
            LaneNumber = "C2", CrossingDateTimeUtc = DateTime.UtcNow, DebitedAmount = 180m
        };
        var txIave = new IaveTagTransaction
        {
            CompanyId = 1, TagNumber = "IAVE-745-1", VehicleUnitNumber = "T-55", TollBoothName = "SALTILLO",
            LaneNumber = "C3", CrossingDateTimeUtc = DateTime.UtcNow, DebitedAmount = 450m
        };
        db.VendorInvoices.AddRange(tollInv, iaveInv);
        db.IaveTagTransactions.AddRange(tx1, tx2, txIave);
        await db.SaveChangesAsync();

        // L744 via InvoiceService
        var invoiceService = new InvoiceService(db, new Mock<ITenantPolicyProvider>().Object, new Mock<IPacTimbradoService>().Object);
        var pending = await invoiceService.ListPendingTollTicketsForInvoiceLegacyAsync(1);
        pending.IsSuccess.Should().BeTrue();
        pending.Value.Should().HaveCount(3);

        var inserted = await invoiceService.LinkOrUnlinkTollTicketsInvoiceLegacyAsync(
            new LinkOrUnlinkTollTicketsInvoiceLegacyRequest(1, tollInv.Id, "Inserta", new List<int> { tx1.Id, tx2.Id }, "auditor"));
        inserted.IsSuccess.Should().BeTrue();
        inserted.Value.Should().HaveCount(2);

        var removed = await invoiceService.LinkOrUnlinkTollTicketsInvoiceLegacyAsync(
            new LinkOrUnlinkTollTicketsInvoiceLegacyRequest(1, tollInv.Id, "Elimina", new List<int> { tx2.Id }, "auditor"));
        removed.IsSuccess.Should().BeTrue();
        removed.Value.Should().HaveCount(1);

        var sentToll = await invoiceService.SendTollInvoiceToCxPLegacyAsync(
            new SendTollInvoiceToCxPLegacyRequest(1, tollInv.Id, "auditor"));
        sentToll.IsSuccess.Should().BeTrue();
        sentToll.Value.Should().Be(1);

        var dupTollSend = await invoiceService.SendTollInvoiceToCxPLegacyAsync(
            new SendTollInvoiceToCxPLegacyRequest(1, tollInv.Id, "auditor"));
        dupTollSend.IsSuccess.Should().BeFalse();
        dupTollSend.Error.Should().Contain($"Factura ya relacionada en una CXP:{tollInv.Id}. Favor de Revisar.");

        // L745 via CorporateGovernanceService (Excel batch import + margin + CxP send)
        var govTenant = new Mock<ITenantContext>();
        govTenant.Setup(c => c.CurrentCompanyId).Returns(1);
        var govPolicy = new Mock<ITenantPolicyProvider>();
        govPolicy.Setup(p => p.GetPolicy<ICorporateGovernancePolicy>(It.IsAny<int>()))
            .Returns(new DefaultCorporateGovernancePolicy());
        var govService = new CorporateGovernanceService(db, govPolicy.Object, govTenant.Object, NullLogger<CorporateGovernanceService>.Instance);

        var imported = await govService.ImportIaveExcelToInvoiceLegacyAsync(new ImportIaveExcelToInvoiceLegacyRequest(
            1, iaveInv.Id, new List<IaveExcelImportRowLegacyDto>
            {
                new("IAVE-745-1", "T-55", "SALTILLO", DateTime.UtcNow, 450m),
                new("IAVE-745-2", "T-56", "MONTERREY", DateTime.UtcNow, 545m)
            }, "auditor"));
        imported.IsSuccess.Should().BeTrue();
        imported.Value.Should().HaveCount(2);
        imported.Value![0].SourceMode.Should().Be("EXCEL_BATCH");

        var margin = await govService.GetIaveInvoiceMarginSummaryLegacyAsync(1, iaveInv.Id);
        margin.IsSuccess.Should().BeTrue();
        margin.Value!.VarianceAmount.Should().Be(5m);
        margin.Value.CanSendToCxP.Should().BeTrue();

        var sentIave = await govService.SendIaveInvoiceToCxPLegacyAsync(
            new SendIaveInvoiceToCxPLegacyRequest(1, iaveInv.Id, "auditor"));
        sentIave.IsSuccess.Should().BeTrue();
        sentIave.Value!.LinkedCxPId.Should().Be(iaveInv.Id);

        var lockedIaveUnlink = await govService.UnlinkIaveFromInvoiceLegacyAsync(
            new UnlinkIaveFromInvoiceLegacyRequest(1, iaveInv.Id, new List<int> { txIave.Id }, "auditor"));
        lockedIaveUnlink.IsSuccess.Should().BeFalse();
        lockedIaveUnlink.ErrorCode.Should().Be("CXP_LOCKED");
    }
}
