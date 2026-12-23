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

public class SubLotD01144FleetReconciliationsTests
{
    private static FleetMasterService CreateFleetService(VortexDbContext db)
    {
        var tenantCtx = new Mock<ITenantContext>();
        tenantCtx.Setup(c => c.CurrentCompanyId).Returns(1);
        tenantCtx.Setup(c => c.CurrentUser).Returns("flota_admin");

        return new FleetMasterService(
            db,
            Mock.Of<ITenantPolicyProvider>(),
            tenantCtx.Object,
            NullLogger<FleetMasterService>.Instance,
            Mock.Of<IValidator<CreateUnitRequest>>(),
            Mock.Of<IValidator<UpdateUnitRequest>>(),
            Mock.Of<IValidator<CreateCompanyRequest>>(),
            Mock.Of<IValidator<UpdateCompanyRequest>>());
    }

    [Fact]
    public async Task L746_ManeuverInvoiceReconciliation_ShouldLinkUnlinkPreventDuplicateAndLockAfterCxPSend()
    {
        var options = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase($"SubLotD01144Man_{Guid.NewGuid()}")
            .Options;

        await using var db = new VortexDbContext(options);
        var inv = new VendorInvoice
        {
            CompanyId = 1, VendorId = 601, VendorRfc = "MAN010101AAA", VendorLegalName = "MANIOBRAS PUERTO SA",
            Series = "M", Folio = "746", Uuid = "UUID-MAN-746", IssueDateUtc = DateTime.UtcNow,
            DueDateUtc = DateTime.UtcNow.AddDays(30), Subtotal = 3000m, TotalAmount = 3480m, CurrentBalance = 3480m
        };
        db.VendorInvoices.Add(inv);
        await db.SaveChangesAsync();

        var service = CreateFleetService(db);

        var linked = await service.LinkManeuverVouchersToInvoiceLegacyAsync(new LinkManeuverVouchersToInvoiceLegacyRequest(
            1, inv.Id,
            new List<ManeuverVoucherItemInputDto>
            {
                new(901, "T-10", "MANIOBRAS PUERTO SA", DateTime.UtcNow, 1500m),
                new(902, "T-11", "MANIOBRAS PUERTO SA", DateTime.UtcNow, 1500m)
            }, "auditor"));
        linked.IsSuccess.Should().BeTrue();
        linked.Value.Should().HaveCount(2);

        // Duplicate voucher rejected
        var dup = await service.LinkManeuverVouchersToInvoiceLegacyAsync(new LinkManeuverVouchersToInvoiceLegacyRequest(
            1, inv.Id, new List<ManeuverVoucherItemInputDto> { new(901, "T-10", "MANIOBRAS", DateTime.UtcNow, 1500m) }, "auditor"));
        dup.IsSuccess.Should().BeFalse();
        dup.ErrorCode.Should().Be("DUPLICATE_LINK");

        // Unlink 902
        var removed = await service.UnlinkManeuverVouchersFromInvoiceLegacyAsync(
            new UnlinkManeuverVouchersFromInvoiceLegacyRequest(1, inv.Id, new List<int> { 902 }, "auditor"));
        removed.IsSuccess.Should().BeTrue();
        removed.Value.Should().Be(1);

        // Send to CxP marks remaining 1
        var sent = await service.SendManeuverInvoiceToCxPLegacyAsync(
            new SendManeuverInvoiceToCxPLegacyRequest(1, inv.Id, "auditor"));
        sent.IsSuccess.Should().BeTrue();
        sent.Value.Should().Be(1);

        // Duplicate CxP send blocked with exact legacy message
        var dupSend = await service.SendManeuverInvoiceToCxPLegacyAsync(
            new SendManeuverInvoiceToCxPLegacyRequest(1, inv.Id, "auditor"));
        dupSend.IsSuccess.Should().BeFalse();
        dupSend.Error.Should().Contain($"Factura ya relacionada en una CXP:{inv.Id}. Favor de Revisar.");

        // Unlink after CxP send is blocked
        var locked = await service.UnlinkManeuverVouchersFromInvoiceLegacyAsync(
            new UnlinkManeuverVouchersFromInvoiceLegacyRequest(1, inv.Id, new List<int> { 901 }, "auditor"));
        locked.IsSuccess.Should().BeFalse();
        locked.ErrorCode.Should().Be("CXP_LOCKED");
    }

    [Fact]
    public async Task L747_ConsignmentWarehouseExitReconciliation_ShouldValidateSubtotalMarginPreventDoubleCxPAndLockEdits()
    {
        var options = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase($"SubLotD01144Cons_{Guid.NewGuid()}")
            .Options;

        await using var db = new VortexDbContext(options);
        db.CompanyParameterSettings.AddRange(
            new CompanyParameterSetting { CompanyId = 1, ParameterKey = "esMargenConciliacionSalidaAlmacenConsigFactura", ParameterValue = "true" },
            new CompanyParameterSetting { CompanyId = 1, ParameterKey = "MARGEN_CONCILIACION_SALIDA_ALMACEN_CONSIGNA_FACTURA", ParameterValue = "5.00" });

        var inv = new VendorInvoice
        {
            CompanyId = 1, VendorId = 602, VendorRfc = "REF010101AAA", VendorLegalName = "REFACCIONES CONSIGNA SA",
            Series = "C", Folio = "747", Uuid = "UUID-CON-747", IssueDateUtc = DateTime.UtcNow,
            DueDateUtc = DateTime.UtcNow.AddDays(30), Subtotal = 10000m, VatAmount = 1600m, TotalAmount = 11600m, CurrentBalance = 11600m
        };
        db.VendorInvoices.Add(inv);
        await db.SaveChangesAsync();

        var service = CreateFleetService(db);

        // Link exit with 9,900 vs invoice Subtotal 10,000 => variance 100 > tolerance 5 => rejected with legacy subtotal message
        (await service.LinkConsignmentExitsToInvoiceLegacyAsync(new LinkConsignmentExitsToInvoiceLegacyRequest(
            1, inv.Id,
            new List<ConsignmentWarehouseExitInputDto> { new(801, 10, "ALMACEN MTY", "REFACCIONES CONSIGNA SA", DateTime.UtcNow, 4m, 9900m) },
            "auditor"))).IsSuccess.Should().BeTrue();

        var failSend = await service.SendConsignmentExitInvoiceToCxPLegacyAsync(
            new SendConsignmentExitInvoiceToCxPLegacyRequest(1, inv.Id, "auditor"));
        failSend.IsSuccess.Should().BeFalse();
        failSend.Error.Should().Contain("subtotal de la factura coincida");

        // Add exit 802 for 97 => sum 9,997 vs Subtotal 10,000 => variance 3 <= 5 => succeeds
        (await service.LinkConsignmentExitsToInvoiceLegacyAsync(new LinkConsignmentExitsToInvoiceLegacyRequest(
            1, inv.Id,
            new List<ConsignmentWarehouseExitInputDto> { new(802, 10, "ALMACEN MTY", "REFACCIONES CONSIGNA SA", DateTime.UtcNow, 1m, 97m) },
            "auditor"))).IsSuccess.Should().BeTrue();

        var okSend = await service.SendConsignmentExitInvoiceToCxPLegacyAsync(
            new SendConsignmentExitInvoiceToCxPLegacyRequest(1, inv.Id, "auditor"));
        okSend.IsSuccess.Should().BeTrue();
        okSend.Value!.LinkedCxPId.Should().Be(inv.Id);
        okSend.Value.CanEdit.Should().BeFalse();

        // Duplicate send & post-CxP edit locked
        var dupSend = await service.SendConsignmentExitInvoiceToCxPLegacyAsync(
            new SendConsignmentExitInvoiceToCxPLegacyRequest(1, inv.Id, "auditor"));
        dupSend.IsSuccess.Should().BeFalse();
        dupSend.Error.Should().Contain($"Factura ya relacionada en una CXP:{inv.Id}. Favor de Revisar.");

        var lockedUnlink = await service.UnlinkConsignmentExitsFromInvoiceLegacyAsync(
            new UnlinkConsignmentExitsFromInvoiceLegacyRequest(1, inv.Id, new List<int> { 801 }, "auditor"));
        lockedUnlink.IsSuccess.Should().BeFalse();
        lockedUnlink.ErrorCode.Should().Be("CXP_LOCKED");
    }

    [Fact]
    public async Task L748AndL749_YardManeuverVoucherAndPermitCarrierTrips_ShouldFilterLinkUnlinkAndSendToCxP()
    {
        var options = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase($"SubLotD01144YardPerm_{Guid.NewGuid()}")
            .Options;

        await using var db = new VortexDbContext(options);
        var invYard = new VendorInvoice
        {
            CompanyId = 1, VendorId = 603, VendorRfc = "PAT010101AAA", VendorLegalName = "PATIO MANIOBRAS SA",
            Series = "P", Folio = "748", Uuid = "UUID-PAT-748", IssueDateUtc = DateTime.UtcNow,
            DueDateUtc = DateTime.UtcNow.AddDays(30), TotalAmount = 2200m, CurrentBalance = 2200m
        };
        var invPerm = new VendorInvoice
        {
            CompanyId = 1, VendorId = 604, VendorRfc = "PER010101AAA", VendorLegalName = "PERMISIONARIO SUR SA",
            Series = "R", Folio = "749", Uuid = "UUID-PER-749", IssueDateUtc = DateTime.UtcNow,
            DueDateUtc = DateTime.UtcNow.AddDays(30), TotalAmount = 18500m, CurrentBalance = 18500m
        };
        db.VendorInvoices.AddRange(invYard, invPerm);
        await db.SaveChangesAsync();

        var service = CreateFleetService(db);

        // L748: Yard maneuver vouchers
        var linkYard = await service.LinkYardManeuverVouchersToInvoiceLegacyAsync(new LinkYardManeuverVouchersToInvoiceLegacyRequest(
            1, invYard.Id,
            new List<YardManeuverVoucherInputDto>
            {
                new(701, 5001, "MSCU1234567", "PATIO MANIOBRAS SA", DateTime.UtcNow, 1200m),
                new(702, 5002, "TCNU7654321", "PATIO MANIOBRAS SA", DateTime.UtcNow, 1000m)
            }, "auditor"));
        linkYard.IsSuccess.Should().BeTrue();

        var filteredYard = await service.ListYardManeuverVoucherLinksLegacyAsync(1, invYard.Id, 5001, "MSCU");
        filteredYard.IsSuccess.Should().BeTrue();
        filteredYard.Value.Should().HaveCount(1);

        var sentYard = await service.SendYardManeuverVoucherInvoiceToCxPLegacyAsync(
            new SendYardManeuverVoucherInvoiceToCxPLegacyRequest(1, invYard.Id, "auditor"));
        sentYard.IsSuccess.Should().BeTrue();
        sentYard.Value.Should().Be(2);

        // L749: Permit carrier trips
        var linkTrips = await service.LinkPermitCarrierTripsToInvoiceLegacyAsync(new LinkPermitCarrierTripsToInvoiceLegacyRequest(
            1, invPerm.Id,
            new List<PermitCarrierTripInputDto>
            {
                new(8801, 6001, "HLXU1112223", "PERMISIONARIO SUR SA", DateTime.UtcNow, 9500m),
                new(8802, 6002, "CMAU4445556", "PERMISIONARIO SUR SA", DateTime.UtcNow, 9000m)
            }, "auditor"));
        linkTrips.IsSuccess.Should().BeTrue();

        var dupTrip = await service.LinkPermitCarrierTripsToInvoiceLegacyAsync(new LinkPermitCarrierTripsToInvoiceLegacyRequest(
            1, invPerm.Id, new List<PermitCarrierTripInputDto> { new(8801, 6001, "HLXU1112223", "PERMISIONARIO SUR SA", DateTime.UtcNow, 9500m) }, "auditor"));
        dupTrip.IsSuccess.Should().BeFalse();

        var unlinkTrip = await service.UnlinkPermitCarrierTripsFromInvoiceLegacyAsync(
            new UnlinkPermitCarrierTripsFromInvoiceLegacyRequest(1, invPerm.Id, new List<int> { 8802 }, "auditor"));
        unlinkTrip.IsSuccess.Should().BeTrue();
        unlinkTrip.Value.Should().Be(1);

        var remainingTrips = await service.ListPermitCarrierTripLinksLegacyAsync(1, invPerm.Id, null, "HLXU");
        remainingTrips.IsSuccess.Should().BeTrue();
        remainingTrips.Value.Should().HaveCount(1);
    }
}
