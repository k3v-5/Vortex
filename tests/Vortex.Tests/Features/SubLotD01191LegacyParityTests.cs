using System;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Vortex.Application.Dtos;
using Vortex.Application.Features.TripLogistics.DTOs;
using Vortex.Application.Tenancy;
using Vortex.Domain.Entities;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;
using Xunit;

namespace Vortex.Tests.Features;

public class SubLotD01191LegacyParityTests
{
    private const int CompanyOne = 1;

    private static VortexDbContext CreateDbContext() => new(
        new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase($"SubLotD01191_{Guid.NewGuid():N}")
            .Options);

    [Fact]
    public async Task L1028_CarrierTripAuthorizations_ShouldValidateSelectionSendAndAuthorizeInvoices()
    {
        await using var ctx = CreateDbContext();
        var inv = new VendorPayableInvoice
        {
            CompanyId = CompanyOne,
            BeneficiaryId = 80,
            VendorRfc = "PROV910101AAA",
            VendorName = "Transportista 191",
            InvoiceSeries = "T",
            InvoiceFolio = "191",
            Subtotal = 2000m,
            TotalAmount = 2320m,
            CurrentBalance = 2320m,
            IssueDate = DateTime.UtcNow,
            DueDate = DateTime.UtcNow.AddDays(30),
            ReceptionDate = DateTime.UtcNow,
            CreatedBy = "seed"
        };
        var trip = new SubcontractedTripAssignment
        {
            CompanyId = CompanyOne,
            ThirdPartyCarrierId = 80,
            TripAssignmentOrderId = 191,
            AssignmentFolio = "VJ-191",
            ClientName = "Cli 191",
            OriginCity = "MTY",
            DestinationCity = "SLW",
            AgreedFreightRate = 2000m,
            Status = "Asignado"
        };
        ctx.VendorPayableInvoices.Add(inv);
        ctx.SubcontractedTripAssignments.Add(trip);
        await ctx.SaveChangesAsync();

        ctx.VendorPayableTripAssociations.Add(new VendorPayableTripAssociation
        {
            CompanyId = CompanyOne,
            VendorPayableInvoiceId = inv.Id,
            TripId = trip.Id,
            TripFolio = trip.AssignmentFolio,
            AllocatedAmount = trip.AgreedFreightRate,
            CreatedBy = "seed"
        });
        await ctx.SaveChangesAsync();

        var svc = new VendorAccountsPayableMatchingService(ctx, Mock.Of<ITenantPolicyProvider>());

        var emptyVal = await svc.SendTripsForEvidenceValidationLegacyAsync(
            CompanyOne, new BatchTripIdsLegacyRequest(CompanyOne, Array.Empty<int>()), "ops");
        emptyVal.IsSuccess.Should().BeFalse();
        emptyVal.ErrorCode.Should().Be("EMPTY_SELECTION");

        var sentVal = await svc.SendTripsForEvidenceValidationLegacyAsync(
            CompanyOne, new BatchTripIdsLegacyRequest(CompanyOne, new[] { trip.Id }), "ops");
        sentVal.IsSuccess.Should().BeTrue();
        trip.Status.Should().Be("VALIDANDO_EVIDENCIAS");

        var auth = await svc.BatchAuthorizeCarrierTripInvoicesLegacyAsync(
            CompanyOne, new BatchTripIdsLegacyRequest(CompanyOne, new[] { trip.Id }), "gerente");
        auth.IsSuccess.Should().BeTrue();
        auth.Value!.AuthorizedInvoicesCount.Should().Be(1);
        inv.Status.Should().Be("EN_AUTORIZACION");
    }

    [Fact]
    public async Task L1029_And_L1030_DeliveryAttachmentsAndHyundaiEdi_ShouldValidateCommentsAndBatchMark()
    {
        await using var ctx = CreateDbContext();
        var order = new AssignmentOrder(CompanyOne, "OA", "OA-191", "SENCILLO", "AGS", "CDMX");
        order.SetTracking("CP-191", "TIMBRADA", "CON_EVIDENCIAS");
        ctx.AssignmentOrders.Add(order);
        await ctx.SaveChangesAsync();

        var trip = new TripMasterLog
        {
            CompanyId = CompanyOne,
            Folio = "BIT-191",
            AssignmentOrderId = order.Id,
            UnitId = 10,
            UnitEconomicNumber = "TR-191",
            PrimaryOperatorId = 20,
            PrimaryOperatorName = "CARLOS LOPEZ",
            OriginTerminal = "AGS",
            DestinationTerminal = "CDMX",
            ScheduledDepartureUtc = DateTime.UtcNow,
            ScheduledArrivalUtc = DateTime.UtcNow.AddHours(8)
        };
        var assign = new CarHaulerLoadingAssignment
        {
            CompanyId = CompanyOne,
            AssignmentFolio = "HY-191",
            PrimaryDriverName = "CARLOS LOPEZ",
            TractorEconomicNumber = "MAD-191"
        };
        ctx.TripMasterLogs.Add(trip);
        ctx.CarHaulerLoadingAssignments.Add(assign);
        await ctx.SaveChangesAsync();

        var vin = new VehicleVinMaster
        {
            CompanyId = CompanyOne,
            Vin = "KMH19100000191001",
            OemManufacturer = "HYUNDAI",
            CurrentCarrierAssignmentId = assign.Id,
            CurrentStatus = "EnTransito"
        };
        ctx.VehicleVinMasters.Add(vin);
        await ctx.SaveChangesAsync();

        var tripSvc = new TripLogisticsService(
            ctx,
            Mock.Of<ITenantPolicyProvider>(),
            Mock.Of<ITenantContext>(),
            Mock.Of<FluentValidation.IValidator<CreateTripMasterLogRequest>>(),
            Mock.Of<FluentValidation.IValidator<CreateTripTrackingRecordRequest>>(),
            Mock.Of<FluentValidation.IValidator<CreateCargoLashingAssignmentRequest>>(),
            Mock.Of<FluentValidation.IValidator<CreateTripEmptyLegRequest>>(),
            Mock.Of<FluentValidation.IValidator<CreateTripCancellationRequest>>(),
            Mock.Of<FluentValidation.IValidator<CreateTripFuelConciliationRequest>>());

        var emptyComment = await tripSvc.SaveTripLiberationCheckLegacyAsync(
            new SaveTripLiberationCheckLegacyRequest(CompanyOne, trip.Id, false, "LiberaMC", string.Empty, "mesa1"));
        emptyComment.IsSuccess.Should().BeFalse();
        emptyComment.ErrorCode.Should().Be("COMMENT_REQUIRED");

        var shortComment = await tripSvc.SaveTripLiberationCheckLegacyAsync(
            new SaveTripLiberationCheckLegacyRequest(CompanyOne, trip.Id, false, "LiberaCxC", "mal", "cxc1"));
        shortComment.IsSuccess.Should().BeFalse();
        shortComment.ErrorCode.Should().Be("COMMENT_TOO_SHORT");

        var batchRel = await tripSvc.BatchLiberateTripsLegacyAsync(
            new BatchLiberateTripsLegacyRequest(CompanyOne, new[] { trip.Id }, "supervisor"));
        batchRel.IsSuccess.Should().BeTrue();

        var report = await tripSvc.QueryDeliveryAttachmentsReportLegacyAsync(CompanyOne, folio: "BIT-191", releasedOnly: true);
        report.IsSuccess.Should().BeTrue();
        report.Value!.Should().ContainSingle(x => x.HasDocuments && x.IsMesaControlReleased && x.IsCollectionsReleased);

        var carSvc = new CarHaulerService(
            ctx,
            Mock.Of<ITenantPolicyProvider>(),
            Mock.Of<FluentValidation.IValidator<CreateCarHaulerCarrierRequest>>(),
            Mock.Of<FluentValidation.IValidator<CreateVehicleVinMasterRequest>>(),
            Mock.Of<FluentValidation.IValidator<UpdateVinDealershipDestinationRequest>>(),
            Mock.Of<FluentValidation.IValidator<BatchUpdateVinDealershipRequest>>(),
            Mock.Of<FluentValidation.IValidator<CreateCarHaulerLoadingAssignmentRequest>>(),
            Mock.Of<FluentValidation.IValidator<StowVinInCarrierRequest>>(),
            Mock.Of<FluentValidation.IValidator<UnstowVinFromCarrierRequest>>(),
            Mock.Of<FluentValidation.IValidator<CreateAiagDamageClaimRequest>>(),
            Mock.Of<FluentValidation.IValidator<ApproveDamageClaimQualityRequest>>(),
            Mock.Of<FluentValidation.IValidator<AssessDriverDamageLiabilityRequest>>(),
            Mock.Of<FluentValidation.IValidator<CreateVinDeliveryPreManifestRequest>>(),
            Mock.Of<FluentValidation.IValidator<CompleteVinDeliveryRequest>>());

        var emptyEdi = await carSvc.BatchMarkHyundaiEdiReportedLegacyAsync(
            new BatchMarkHyundaiEdiReportedLegacyRequest(CompanyOne, Array.Empty<int>()));
        emptyEdi.IsSuccess.Should().BeFalse();
        emptyEdi.ErrorCode.Should().Be("EMPTY_SELECTION");

        var marked = await carSvc.BatchMarkHyundaiEdiReportedLegacyAsync(
            new BatchMarkHyundaiEdiReportedLegacyRequest(CompanyOne, new[] { vin.Id }, "edi1"));
        marked.IsSuccess.Should().BeTrue();
        marked.Value.Should().Be(1);

        var ediList = await carSvc.QueryHyundaiEdiControlLegacyAsync(CompanyOne, vin: "KMH191");
        ediList.IsSuccess.Should().BeTrue();
        ediList.Value!.Should().ContainSingle(x => x.IsEdiReported && x.DriverName == "CARLOS LOPEZ");
    }

    [Fact]
    public async Task L1031_L1032_L1033_CargoLashingAndTravelAdvances_ShouldGroupStampAndHighlightMissingAccounts()
    {
        await using var ctx = CreateDbContext();
        var period = new CargoLashingPayrollPeriod { CompanyId = CompanyOne, PeriodFolio = "AM-191", PeriodName = "Semana 1", PeriodNumber = 1, FiscalYear = 2026 };
        ctx.CargoLashingPayrollPeriods.Add(period);
        await ctx.SaveChangesAsync();

        var receipt = new CargoLashingPayrollReceipt
        {
            CompanyId = CompanyOne,
            PeriodId = period.Id,
            WorkerId = 7,
            WorkerName = "AMARRADOR UNO",
            EmployeeNumber = "AM-007",
            ReceiptDate = DateTime.UtcNow.Date,
            GrossPerceptions = 1500m,
            GuaranteedMinimumAdjustment = 100m,
            TotalDeductions = 150m,
            NetPayment = 1450m,
            Status = "GENERATED"
        };
        ctx.CargoLashingPayrollReceipts.Add(receipt);

        ctx.TripCashAdvanceDisbursements.AddRange(
            new TripCashAdvanceDisbursement
            {
                CompanyId = CompanyOne,
                AdvanceNumber = "ANT-191-A",
                AssignmentOrderId = 191,
                TripReference = "VIAJE-1",
                OperatorId = 1,
                OperatorName = "OP COMPLETO",
                ConceptId = 5,
                Amount = 1000m,
                RecipientAccount = "0123456789",
                CreatedAtUtc = DateTime.UtcNow
            },
            new TripCashAdvanceDisbursement
            {
                CompanyId = CompanyOne,
                AdvanceNumber = "ANT-191-B",
                AssignmentOrderId = 192,
                TripReference = "VIAJE-2",
                OperatorId = 2,
                OperatorName = "OP SIN BANCO",
                ConceptId = 0,
                Amount = 800m,
                RecipientAccount = string.Empty,
                CreatedAtUtc = DateTime.UtcNow
            });
        await ctx.SaveChangesAsync();

        var payrollSvc = new SpecializedOperationsPayrollService(ctx);
        var pending = await payrollSvc.QueryCargoLashingGroupedReceiptsLegacyAsync(CompanyOne, mode: "pendientes");
        pending.IsSuccess.Should().BeTrue();
        pending.Value!.ShowXmlPdfMailColumns.Should().BeFalse();
        pending.Value.TotalNetPayment.Should().Be(1450m);

        var stamped = await payrollSvc.StampAndGroupCargoLashingReceiptsLegacyAsync(
            new BatchCargoLashingReceiptIdsLegacyRequest(CompanyOne, new[] { receipt.Id }, "nomina"));
        stamped.IsSuccess.Should().BeTrue();

        var mail = await payrollSvc.RecordCargoLashingMailStatusLegacyAsync(
            new UpdateCargoLashingMailStatusLegacyRequest(CompanyOne, receipt.Id, true));
        mail.IsSuccess.Should().BeTrue();

        var summary = await payrollSvc.QueryCargoLashingGroupedPayrollSummaryLegacyAsync(
            CompanyOne, DateTime.UtcNow.Date.AddDays(-1), DateTime.UtcNow.Date.AddDays(1));
        summary.IsSuccess.Should().BeTrue();
        summary.Value!.TotalTaxablePerceptions.Should().Be(1500m);

        var advSvc = new TripCashAdvanceService(ctx, Mock.Of<ITenantPolicyProvider>(), NullLogger<TripCashAdvanceService>.Instance);
        var advReport = await advSvc.QueryTravelExpenseAdvancesReportLegacyAsync(CompanyOne);
        advReport.IsSuccess.Should().BeTrue();
        advReport.Value!.TotalCount.Should().Be(2);
        advReport.Value.HighlightedMissingConfigCount.Should().Be(1);
        advReport.Value.Items.Should().Contain(i => i.AdvanceNumber == "ANT-191-B" && i.RowColorHex == "#FC9B9B");
    }
}
