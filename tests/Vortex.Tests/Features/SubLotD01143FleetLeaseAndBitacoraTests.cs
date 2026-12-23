using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using FluentAssertions;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Vortex.Application.Dtos;
using Vortex.Application.Features.FleetMaster.DTOs;
using Vortex.Application.Tenancy;
using Vortex.Domain.Entities;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;
using Xunit;

namespace Vortex.Tests.Features;

public class SubLotD01143FleetLeaseAndBitacoraTests
{
    private static FleetMasterService CreateFleetService(VortexDbContext db, int companyId = 1)
    {
        var tenantCtx = new Mock<ITenantContext>();
        tenantCtx.Setup(c => c.CurrentCompanyId).Returns(companyId);
        tenantCtx.Setup(c => c.CurrentUser).Returns("flota_admin");

        var policyProvider = new Mock<ITenantPolicyProvider>();
        return new FleetMasterService(
            db,
            policyProvider.Object,
            tenantCtx.Object,
            NullLogger<FleetMasterService>.Instance,
            new Mock<IValidator<CreateUnitRequest>>().Object,
            new Mock<IValidator<UpdateUnitRequest>>().Object,
            new Mock<IValidator<CreateCompanyRequest>>().Object,
            new Mock<IValidator<UpdateCompanyRequest>>().Object);
    }

    [Fact]
    public async Task L740_LeaseInvoiceReconciliation_ShouldEnforceMarginToleranceDuplicateCxPAndLockAfterSend()
    {
        var options = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase($"SubLotD01143Lease_{Guid.NewGuid()}")
            .Options;

        await using var db = new VortexDbContext(options);
        db.CompanyParameterSettings.Add(new CompanyParameterSetting
        {
            CompanyId = 1,
            ParameterKey = "MARGEN_CONCILIACION_ARRENDAMIENTO_FACTURA",
            ParameterName = "Margen Conciliación Arrendamiento",
            ParameterValue = "10.00"
        });

        var invoice = new VendorInvoice
        {
            CompanyId = 1,
            VendorId = 501,
            VendorRfc = "ARR010101AAA",
            VendorLegalName = "ARRENDADORA NORTE SA",
            Series = "ARR",
            Folio = "9001",
            Uuid = "UUID-ARR-9001",
            IssueDateUtc = DateTime.UtcNow.AddDays(-1),
            DueDateUtc = DateTime.UtcNow.AddDays(30),
            TotalAmount = 50000m,
            CurrentBalance = 50000m
        };
        var u1 = new Unit(101, "TR-101", "VIN101", "PL101", "KENWORTH", 2024, "TRACTOCAMION", 1);
        var u2 = new Unit(102, "TR-102", "VIN102", "PL102", "FREIGHTLINER", 2024, "TRACTOCAMION", 1);
        db.VendorInvoices.Add(invoice);
        db.Units.AddRange(u1, u2);
        await db.SaveChangesAsync();

        var service = CreateFleetService(db);

        // Link unit 1 with 49,900 -> variance 100 > tolerance 10 -> blocked from CxP
        var link1 = await service.LinkLeaseUnitToInvoiceLegacyAsync(
            new LinkLeaseUnitToInvoiceLegacyRequest(1, invoice.Id, u1.Id, 49900m, "Renta mensual", "auditor"));
        link1.IsSuccess.Should().BeTrue();

        var marginFail = await service.GetLeaseInvoiceMarginSummaryLegacyAsync(1, invoice.Id);
        marginFail.IsSuccess.Should().BeTrue();
        marginFail.Value!.VarianceAmount.Should().Be(100m);
        marginFail.Value.CanSendToCxP.Should().BeFalse();

        var blockedSend = await service.SendLeaseInvoiceToCxPLegacyAsync(
            new SendLeaseInvoiceToCxPLegacyRequest(1, invoice.Id, "auditor"));
        blockedSend.IsSuccess.Should().BeFalse();
        blockedSend.ErrorCode.Should().Be("MARGIN_EXCEEDED");

        // Unlink unit 1 and re-link u1 + u2 within 10 MXN tolerance
        var unlinked = await service.UnlinkLeaseUnitsFromInvoiceLegacyAsync(
            new UnlinkLeaseUnitsFromInvoiceLegacyRequest(1, invoice.Id, new List<int> { u1.Id }, "auditor"));
        unlinked.IsSuccess.Should().BeTrue();
        unlinked.Value.Should().Be(1);

        (await service.LinkLeaseUnitToInvoiceLegacyAsync(
            new LinkLeaseUnitToInvoiceLegacyRequest(1, invoice.Id, u1.Id, 30000m, "Renta U1", "auditor"))).IsSuccess.Should().BeTrue();
        (await service.LinkLeaseUnitToInvoiceLegacyAsync(
            new LinkLeaseUnitToInvoiceLegacyRequest(1, invoice.Id, u2.Id, 19995m, "Renta U2", "auditor"))).IsSuccess.Should().BeTrue();

        // Duplicate unit link rejected
        var dupUnit = await service.LinkLeaseUnitToInvoiceLegacyAsync(
            new LinkLeaseUnitToInvoiceLegacyRequest(1, invoice.Id, u1.Id, 100m, null, "auditor"));
        dupUnit.IsSuccess.Should().BeFalse();
        dupUnit.ErrorCode.Should().Be("DUPLICATE_LINK");

        // Send to CxP succeeds (variance = 5 <= 10)
        var sent = await service.SendLeaseInvoiceToCxPLegacyAsync(
            new SendLeaseInvoiceToCxPLegacyRequest(1, invoice.Id, "auditor"));
        sent.IsSuccess.Should().BeTrue();
        sent.Value!.LinkedCxPId.Should().Be(invoice.Id);
        sent.Value.CanEdit.Should().BeFalse();

        // Duplicate Send to CxP blocked with legacy message
        var dupSend = await service.SendLeaseInvoiceToCxPLegacyAsync(
            new SendLeaseInvoiceToCxPLegacyRequest(1, invoice.Id, "auditor"));
        dupSend.IsSuccess.Should().BeFalse();
        dupSend.Error.Should().Contain($"Factura ya relacionada en una CXP:{invoice.Id}. Favor de Revisar.");

        // Unlink after CxP send is locked
        var lockedUnlink = await service.UnlinkLeaseUnitsFromInvoiceLegacyAsync(
            new UnlinkLeaseUnitsFromInvoiceLegacyRequest(1, invoice.Id, new List<int> { u1.Id }, "auditor"));
        lockedUnlink.IsSuccess.Should().BeFalse();
        lockedUnlink.ErrorCode.Should().Be("CXP_LOCKED");
    }

    [Fact]
    public async Task L741_FuelLoadTripBitacoraReconciliation_ShouldCalculateYieldBlockDuplicatesAndLockSettledLoads()
    {
        var options = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase($"SubLotD01143Bitacora_{Guid.NewGuid()}")
            .Options;

        await using var db = new VortexDbContext(options);
        var unit = new Unit(201, "T-201", "VIN201", "PL201", "VOLVO", 2024, "TRACTOCAMION", 1);
        db.Units.Add(unit);

        var order1 = new AssignmentOrder(1, "OA", "OA-741-1", "SENCILLO", "MTY", "GDL");
        var order2 = new AssignmentOrder(1, "OA", "OA-741-2", "SENCILLO", "GDL", "CDMX");
        db.AssignmentOrders.AddRange(order1, order2);

        var load = new FuelLoadingEvent
        {
            CompanyId = 1,
            LoadingFolio = "CARGA-741",
            VehicleCode = "T-201",
            DriverId = 33,
            DriverFullName = "Carlos Mendez",
            GasStationId = 1,
            GasStationName = "Estacion Norte",
            FuelDateUtc = DateTime.UtcNow,
            LitersLoaded = 250m,
            CostPerLiter = 24.5m,
            TotalCost = 6125m,
            OdometerAtLoading = 100625m,
            PreviousOdometer = 100000m,
            KilometersTraveled = 625m
        };
        db.FuelLoadingEvents.Add(load);
        await db.SaveChangesAsync();

        order1.AssignResources(unit.Id, 33);
        order2.AssignResources(unit.Id, 33);
        await db.SaveChangesAsync();

        var service = CreateFleetService(db);

        // Settled flag blocks linking immediately
        var settledBlocked = await service.LinkFuelLoadToTripBitacorasLegacyAsync(
            new LinkFuelLoadToTripBitacorasLegacyRequest(1, load.Id, new List<int> { order1.Id }, true, "despachador"));
        settledBlocked.IsSuccess.Should().BeFalse();
        settledBlocked.ErrorCode.Should().Be("SETTLED_LOCK");

        // Link order1 -> yield = 625 / 250 = 2.5 km/L
        var linked = await service.LinkFuelLoadToTripBitacorasLegacyAsync(
            new LinkFuelLoadToTripBitacorasLegacyRequest(1, load.Id, new List<int> { order1.Id }, false, "despachador"));
        linked.IsSuccess.Should().BeTrue();
        linked.Value.Should().HaveCount(1);
        linked.Value![0].CalculatedYieldKmL.Should().Be(2.5m);
        linked.Value[0].TripBitacoraFolio.Should().Be("OA-741-1");

        // Duplicate bitacora link rejected
        var dup = await service.LinkFuelLoadToTripBitacorasLegacyAsync(
            new LinkFuelLoadToTripBitacorasLegacyRequest(1, load.Id, new List<int> { order1.Id }, false, "despachador"));
        dup.IsSuccess.Should().BeFalse();
        dup.ErrorCode.Should().Be("DUPLICATE_LINK");

        // Unlink succeeds while unsettled
        var unlinked = await service.UnlinkFuelLoadTripBitacorasLegacyAsync(
            new UnlinkFuelLoadTripBitacorasLegacyRequest(1, load.Id, new List<int> { linked.Value[0].Id }, "despachador"));
        unlinked.IsSuccess.Should().BeTrue();
        unlinked.Value.Should().Be(1);

        // Link order2, settle it in DB, verify subsequent link & unlink are blocked
        var linked2 = await service.LinkFuelLoadToTripBitacorasLegacyAsync(
            new LinkFuelLoadToTripBitacorasLegacyRequest(1, load.Id, new List<int> { order2.Id }, false, "despachador"));
        linked2.IsSuccess.Should().BeTrue();

        var dbLink = await db.FuelLoadTripBitacoraLinkRecords.FindAsync(linked2.Value![0].Id);
        dbLink!.IsSettled = true;
        await db.SaveChangesAsync();

        var lockedUnlink = await service.UnlinkFuelLoadTripBitacorasLegacyAsync(
            new UnlinkFuelLoadTripBitacorasLegacyRequest(1, load.Id, new List<int> { dbLink.Id }, "despachador"));
        lockedUnlink.IsSuccess.Should().BeFalse();
        lockedUnlink.ErrorCode.Should().Be("SETTLED_LOCK");
    }
}
