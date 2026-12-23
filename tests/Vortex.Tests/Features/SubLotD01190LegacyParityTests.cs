using System;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Moq;
using Vortex.Application.Dtos;
using Vortex.Application.Features.TripLogistics.DTOs;
using Vortex.Application.Tenancy;
using Vortex.Domain.Entities;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;
using Xunit;

namespace Vortex.Tests.Features;

public class SubLotD01190LegacyParityTests
{
    private const int CompanyOne = 1;

    private static VortexDbContext CreateDbContext() => new(
        new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase($"SubLotD01190_{Guid.NewGuid():N}")
            .Options);

    private static TripLogisticsService CreateTripService(VortexDbContext ctx) => new(
        ctx,
        Mock.Of<ITenantPolicyProvider>(),
        Mock.Of<ITenantContext>(),
        Mock.Of<FluentValidation.IValidator<CreateTripMasterLogRequest>>(),
        Mock.Of<FluentValidation.IValidator<CreateTripTrackingRecordRequest>>(),
        Mock.Of<FluentValidation.IValidator<CreateCargoLashingAssignmentRequest>>(),
        Mock.Of<FluentValidation.IValidator<CreateTripEmptyLegRequest>>(),
        Mock.Of<FluentValidation.IValidator<CreateTripCancellationRequest>>(),
        Mock.Of<FluentValidation.IValidator<CreateTripFuelConciliationRequest>>());

    [Fact]
    public async Task L1022_And_L1027_FuelLoadsAndCustomerOrderLinks_ShouldAssignDetachAndUnlink()
    {
        await using var ctx = CreateDbContext();
        var fuelLoad = new TripFuelConciliationRecord
        {
            CompanyId = CompanyOne,
            TripMasterLogId = 0,
            AssignmentOrderId = 0,
            FuelVoucherFolio = "VAL-190",
            GasStationName = "Estacion Norte",
            Liters = 120m,
            TotalAmount = 2800m,
            IsConciliated = false,
            Status = "PENDIENTE"
        };
        var orderLink = new TripCustomerOrderLink
        {
            CompanyId = CompanyOne,
            TripMasterLogId = 0,
            AssignmentOrderId = 0,
            CustomerOrderId = 190,
            CustomerName = "Planta Bajio",
            DistributorCode = "DIST-1",
            DeliveryStatus = "PROGRAMADO"
        };
        ctx.TripFuelConciliationRecords.Add(fuelLoad);
        ctx.TripCustomerOrderLinks.Add(orderLink);
        await ctx.SaveChangesAsync();

        var svc = CreateTripService(ctx);

        var unlinkedLoads = await svc.QueryFuelLoadsForBitacoraLegacyAsync(CompanyOne, showLinked: false);
        unlinkedLoads.IsSuccess.Should().BeTrue();
        unlinkedLoads.Value!.Should().ContainSingle(l => l.LoadId == fuelLoad.Id);

        var missingTrip = await svc.AssignFuelLoadsToBitacoraLegacyAsync(
            new BatchAssignFuelLoadsBitacoraLegacyRequest(CompanyOne, 0, 0, new[] { fuelLoad.Id }));
        missingTrip.IsSuccess.Should().BeFalse();
        missingTrip.ErrorCode.Should().Be("MISSING_TRIP");

        var assigned = await svc.AssignFuelLoadsToBitacoraLegacyAsync(
            new BatchAssignFuelLoadsBitacoraLegacyRequest(CompanyOne, 90, 45, new[] { fuelLoad.Id }, "ops"));
        assigned.IsSuccess.Should().BeTrue();
        assigned.Value![0].IsConciliated.Should().BeTrue();
        assigned.Value[0].TripMasterLogId.Should().Be(90);

        var detached = await svc.DetachFuelLoadsFromBitacoraLegacyAsync(
            new BatchFuelLoadsActionLegacyRequest(CompanyOne, new[] { fuelLoad.Id }, User: "admin"));
        detached.IsSuccess.Should().BeTrue();

        var hidden = await svc.HideOrDeleteFuelLoadsLegacyAsync(
            new BatchFuelLoadsActionLegacyRequest(CompanyOne, new[] { fuelLoad.Id }, HideOnly: true, User: "ops"));
        hidden.IsSuccess.Should().BeTrue();
        (await svc.QueryFuelLoadsForBitacoraLegacyAsync(CompanyOne, showLinked: false)).Value!.Should().BeEmpty();

        var linkedOrder = await svc.LinkCustomerOrdersToTripLegacyAsync(
            new BatchLinkCustomerOrdersTripLegacyRequest(CompanyOne, 90, 45, new[] { orderLink.Id }, "ops"));
        linkedOrder.IsSuccess.Should().BeTrue();
        linkedOrder.Value![0].ShowUnlinkButton.Should().BeTrue();

        var unlinkedOrder = await svc.UnlinkCustomerOrderFromTripLegacyAsync(CompanyOne, orderLink.Id, "ops");
        unlinkedOrder.IsSuccess.Should().BeTrue();
    }

    [Fact]
    public async Task L1023_And_L1025_PoReceiptsAndCarrierTrips_ShouldValidateTotalsAndLinkCxp()
    {
        await using var ctx = CreateDbContext();
        var inv = new VendorPayableInvoice
        {
            CompanyId = CompanyOne,
            BeneficiaryId = 50,
            VendorRfc = "PROV850101AAA",
            VendorName = "Proveedor Norte",
            InvoiceSeries = "A",
            InvoiceFolio = "190",
            Subtotal = 1000m,
            TotalAmount = 1160m,
            CurrentBalance = 1160m,
            IssueDate = DateTime.UtcNow,
            DueDate = DateTime.UtcNow.AddDays(30),
            ReceptionDate = DateTime.UtcNow,
            CreatedBy = "seed"
        };
        var inbound = new WarehouseInboundReceipt
        {
            CompanyId = CompanyOne,
            WarehouseStoreId = 1,
            ReceiptFolio = "ENT-190",
            PurchaseOrderId = 70,
            PurchaseOrderFolio = "OC-190",
            SupplierId = 50,
            SupplierName = "Proveedor Norte",
            SubtotalAmount = 1000m,
            TotalAmount = 1160m,
            Status = WarehouseInboundStatus.Recibido
        };
        var badInbound = new WarehouseInboundReceipt
        {
            CompanyId = CompanyOne,
            WarehouseStoreId = 1,
            ReceiptFolio = "ENT-190-BAD",
            PurchaseOrderId = 71,
            PurchaseOrderFolio = "OC-BAD",
            SupplierId = 50,
            SupplierName = "Proveedor Norte",
            SubtotalAmount = 500m,
            TotalAmount = 580m,
            Status = WarehouseInboundStatus.Recibido
        };
        var trip = new SubcontractedTripAssignment
        {
            CompanyId = CompanyOne,
            ThirdPartyCarrierId = 50,
            TripAssignmentOrderId = 190,
            AssignmentFolio = "VJ-190",
            ClientName = "Cliente 190",
            OriginCity = "MTY",
            DestinationCity = "GDL",
            AgreedFreightRate = 5500m,
            Status = "Asignado"
        };
        ctx.VendorPayableInvoices.Add(inv);
        ctx.WarehouseInboundReceipts.AddRange(inbound, badInbound);
        ctx.SubcontractedTripAssignments.Add(trip);
        await ctx.SaveChangesAsync();

        var svc = new VendorAccountsPayableMatchingService(ctx, Mock.Of<ITenantPolicyProvider>());

        var mismatch = await svc.BatchMatchInboundReceiptsToInvoiceLegacyAsync(
            CompanyOne, new BatchMatchInboundReceiptsLegacyRequest(CompanyOne, inv.Id, new[] { badInbound.Id }), "cxp");
        mismatch.IsSuccess.Should().BeFalse();
        mismatch.ErrorCode.Should().Be("AMOUNT_MISMATCH");

        var matched = await svc.BatchMatchInboundReceiptsToInvoiceLegacyAsync(
            CompanyOne, new BatchMatchInboundReceiptsLegacyRequest(CompanyOne, inv.Id, new[] { inbound.Id }), "cxp");
        matched.IsSuccess.Should().BeTrue();
        matched.Value!.Should().ContainSingle(m => m.MatchStatus == "EXACT_MATCH");

        var unlinkedPo = await svc.UnlinkInboundReceiptMatchLegacyAsync(CompanyOne, matched.Value![0].MatchId, "cxp");
        unlinkedPo.IsSuccess.Should().BeTrue();

        var tripReport = await svc.BatchLinkTripsToVendorInvoiceLegacyAsync(
            CompanyOne, new BatchLinkCarrierTripsInvoiceLegacyRequest(CompanyOne, inv.Id, 50, new[] { trip.Id }), "cxp");
        tripReport.IsSuccess.Should().BeTrue();
        tripReport.Value!.LinkedTripsCount.Should().Be(1);
        tripReport.Value.TotalAgreedFreightRate.Should().Be(5500m);

        var auth = await svc.SubmitExternalVendorInvoiceForCxpOrAuthLegacyAsync(
            CompanyOne, new SubmitExternalVendorInvoiceLegacyRequest(CompanyOne, inv.Id, SendToAuthorization: true), "cxp");
        auth.IsSuccess.Should().BeTrue();

        var dupAuth = await svc.SubmitExternalVendorInvoiceForCxpOrAuthLegacyAsync(
            CompanyOne, new SubmitExternalVendorInvoiceLegacyRequest(CompanyOne, inv.Id, SendToAuthorization: true), "cxp");
        dupAuth.IsSuccess.Should().BeFalse();
        dupAuth.ErrorCode.Should().Be("ALREADY_IN_AUTH");
    }

    [Fact]
    public async Task L1026_ReasonConceptMapping_ShouldAssignPreventDuplicatesAndRemove()
    {
        await using var ctx = CreateDbContext();
        var r1 = new OperationCancellationReason { CompanyId = CompanyOne, Code = "MOT-01", Name = "Espera en planta", IsActive = true };
        var r2 = new OperationCancellationReason { CompanyId = CompanyOne, Code = "MOT-02", Name = "Pensión nocturna", IsActive = true };
        ctx.OperationCancellationReasons.AddRange(r1, r2);
        await ctx.SaveChangesAsync();

        var svc = new ExtraordinaryExpenseAuditService(ctx, Mock.Of<ITenantPolicyProvider>());

        var assigned = await svc.BatchAssignReasonsToConceptLegacyAsync(CompanyOne, new BatchAssignReasonsConceptLegacyRequest(
            CompanyOne, 12, "CF-12", "Estadias", new[] { r1.Id }, "conta"));
        assigned.IsSuccess.Should().BeTrue();
        assigned.Value!.Should().ContainSingle(m => m.ReasonCode == "MOT-01");

        var dup = await svc.BatchAssignReasonsToConceptLegacyAsync(CompanyOne, new BatchAssignReasonsConceptLegacyRequest(
            CompanyOne, 12, "CF-12", "Estadias", new[] { r1.Id }, "conta"));
        dup.IsSuccess.Should().BeFalse();
        dup.ErrorCode.Should().Be("DUPLICATE_MAPPING");

        var universe = await svc.QueryReasonConceptUniverseLegacyAsync(CompanyOne, 12);
        universe.IsSuccess.Should().BeTrue();
        universe.Value!.LinkedReasons.Should().ContainSingle(m => m.ReasonCode == "MOT-01");
        universe.Value.UnassignedReasons.Should().Contain(r => r.ReasonCode == "MOT-02");

        var removed = await svc.BatchRemoveReasonConceptMappingsLegacyAsync(
            CompanyOne, new BatchRemoveReasonMappingsLegacyRequest(CompanyOne, new[] { assigned.Value![0].MappingId }, "conta"));
        removed.IsSuccess.Should().BeTrue();
    }
}
