using System;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Vortex.Application.Dtos;
using Vortex.Application.Features.FleetMaster.Validators;
using Vortex.Application.Tenancy;
using Vortex.Domain.Entities;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;
using Xunit;

namespace Vortex.Tests.Features;

public class SubLotD01188PtuAndTrackingTests
{
    private const int CompanyOne = 1;

    private static VortexDbContext CreateDbContext() => new(
        new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase($"SubLotD01188_{Guid.NewGuid():N}")
            .Options);

    [Fact]
    public async Task L1010_PtuStampedReport_ShouldFilterAndExecuteErrorsAndBatchActions()
    {
        await using var ctx = CreateDbContext();
        var stamped = new ProfitSharingReceipt
        {
            CompanyId = CompanyOne,
            FiscalYear = 2025,
            Series = "PTU",
            Folio = 101,
            EmployeeId = 11,
            EmployeeNumber = "EMP-011",
            EmployeeFullName = "ANA PEREZ LOPEZ",
            NetPtuToPay = 4500m,
            Status = "TIMBRADO",
            SubStatus = "TIMBRADO",
            FiscalUuid = Guid.NewGuid().ToString(),
            StampedAtUtc = DateTime.UtcNow.AddDays(-2),
            SatStatus = "VIGENTE",
            BankDispersalReference = "DISP-101"
        };
        var pending = new ProfitSharingReceipt
        {
            CompanyId = CompanyOne,
            FiscalYear = 2025,
            Series = "PTU",
            Folio = 102,
            EmployeeId = 12,
            EmployeeNumber = "EMP-012",
            EmployeeFullName = "LUIS GOMEZ",
            NetPtuToPay = 2100m,
            Status = "CALCULATED",
            SubStatus = "PENDIENTE_TIMBRADO",
            FiscalUuid = null,
            BankDispersalReference = "DISP-102"
        };
        ctx.ProfitSharingReceipts.AddRange(stamped, pending);
        await ctx.SaveChangesAsync();

        var svc = new ProfitSharingService(ctx, Mock.Of<ITenantPolicyProvider>());

        var reportStamped = await svc.QueryPtuStampedReportLegacyAsync(
            CompanyOne, employeeSearch: "ANA", stampType: "TIMBRADA");
        reportStamped.IsSuccess.Should().BeTrue();
        reportStamped.Value!.ShowXmlPdfColumns.Should().BeTrue();
        reportStamped.Value.ShowCancelColumns.Should().BeFalse();
        reportStamped.Value.ShowBatchCancelButton.Should().BeTrue();
        reportStamped.Value.TotalCount.Should().Be(1);
        reportStamped.Value.NetPayableSum.Should().Be(4500m);
        reportStamped.Value.Items[0].HasXml.Should().BeTrue();
        reportStamped.Value.Items[0].HasPdf.Should().BeTrue();
        reportStamped.Value.Items[0].ShowCancelButton.Should().BeTrue();

        var errRes = await svc.RecordPtuStampErrorLegacyAsync(new RecordPtuStampErrorLegacyRequest(
            CompanyOne, pending.Id, "RFC receptor invalido", "nomina1"));
        errRes.IsSuccess.Should().BeTrue();
        errRes.Value!.SatStatus.Should().Be("ERROR");
        errRes.Value.SubStatus.Should().Contain("RFC receptor invalido");

        var emptyBatch = await svc.ExecutePtuBatchActionLegacyAsync(new BatchPtuReceiptActionLegacyRequest(
            CompanyOne, "CANCELAR", Array.Empty<int>()));
        emptyBatch.IsSuccess.Should().BeFalse();
        emptyBatch.ErrorCode.Should().Be("EMPTY_SELECTION");

        var zipBatch = await svc.ExecutePtuBatchActionLegacyAsync(new BatchPtuReceiptActionLegacyRequest(
            CompanyOne, "PREPARAR_ZIP", new[] { stamped.Id, pending.Id }));
        zipBatch.IsSuccess.Should().BeTrue();
        zipBatch.Value!.ProcessedCount.Should().Be(1);
        zipBatch.Value.FailedCount.Should().Be(1);

        var cancelBatch = await svc.ExecutePtuBatchActionLegacyAsync(new BatchPtuReceiptActionLegacyRequest(
            CompanyOne, "CANCELAR", new[] { stamped.Id }, "Sustitucion", "nomina1"));
        cancelBatch.IsSuccess.Should().BeTrue();
        cancelBatch.Value!.ProcessedCount.Should().Be(1);

        var reportCancelled = await svc.QueryPtuStampedReportLegacyAsync(
            CompanyOne, stampType: "CANCELADA");
        reportCancelled.IsSuccess.Should().BeTrue();
        reportCancelled.Value!.ShowXmlPdfColumns.Should().BeFalse();
        reportCancelled.Value.ShowCancelColumns.Should().BeTrue();
        reportCancelled.Value.ShowBatchCancelButton.Should().BeFalse();
        reportCancelled.Value.Items.Should().ContainSingle(i => i.ReceiptId == stamped.Id && i.Status == "CANCELADO");
    }

    [Fact]
    public async Task L1011_AssetTrackingHistory_ShouldValidateFiltersAndComputeHaversineDistance()
    {
        await using var ctx = CreateDbContext();
        var t0 = new DateTime(2026, 6, 1, 8, 0, 0, DateTimeKind.Utc);
        ctx.VehiclePositionFixes.AddRange(
            new VehiclePositionFix
            {
                CompanyId = CompanyOne,
                UnitId = 50,
                UnitEconomicNumber = "TR-500",
                DeviceId = "DEV-50",
                FixTimestampUtc = t0,
                Latitude = 25.6866,
                Longitude = -100.3161,
                SpeedKmH = 0d,
                IsIgnitionOn = true,
                IsMoving = false,
                PanicButtonPressed = false,
                LocationDescription = "Patio Monterrey"
            },
            new VehiclePositionFix
            {
                CompanyId = CompanyOne,
                UnitId = 50,
                UnitEconomicNumber = "TR-500",
                DeviceId = "DEV-50",
                FixTimestampUtc = t0.AddHours(1),
                Latitude = 25.4232,
                Longitude = -101.0053,
                SpeedKmH = 82d,
                IsIgnitionOn = true,
                IsMoving = true,
                PanicButtonPressed = true,
                LocationDescription = "Saltillo Autopista"
            },
            new VehiclePositionFix
            {
                CompanyId = CompanyOne,
                UnitId = 50,
                UnitEconomicNumber = "TR-500",
                DeviceId = "DEV-50",
                FixTimestampUtc = t0.AddHours(2),
                Latitude = 22.1565,
                Longitude = -100.9855,
                SpeedKmH = 40d,
                IsIgnitionOn = false,
                IsMoving = true,
                PanicButtonPressed = false,
                LocationDescription = "San Luis Potosi"
            });
        await ctx.SaveChangesAsync();

        var fleet = new FleetMasterService(
            ctx, Mock.Of<ITenantPolicyProvider>(), Mock.Of<ITenantContext>(), NullLogger<FleetMasterService>.Instance,
            new CreateUnitValidator(), new UpdateUnitValidator(), new CreateCompanyValidator(), new UpdateCompanyValidator());

        var noAsset = await fleet.QueryAssetTrackingHistoryLegacyAsync(CompanyOne, startDateUtc: t0.AddMinutes(-1), endDateUtc: t0.AddHours(3));
        noAsset.IsSuccess.Should().BeFalse();
        noAsset.ErrorCode.Should().Be("MISSING_ASSET");

        var badDates = await fleet.QueryAssetTrackingHistoryLegacyAsync(CompanyOne, assetName: "TR-500", startDateUtc: t0.AddHours(1), endDateUtc: t0);
        badDates.IsSuccess.Should().BeFalse();
        badDates.ErrorCode.Should().Be("INVALID_DATE_RANGE");

        var fullTrack = await fleet.QueryAssetTrackingHistoryLegacyAsync(
            CompanyOne, assetName: "TR-500", startDateUtc: t0.AddMinutes(-1), endDateUtc: t0.AddHours(3));
        fullTrack.IsSuccess.Should().BeTrue();
        fullTrack.Value!.TotalPositions.Should().Be(3);
        fullTrack.Value.PanicCount.Should().Be(1);
        fullTrack.Value.TotalDistanceKm.Should().BeGreaterThan(400d);
        fullTrack.Value.Points[0].SegmentDistanceKm.Should().Be(0d);
        fullTrack.Value.Points[2].CumulativeDistanceKm.Should().Be(fullTrack.Value.TotalDistanceKm);

        var fastOnly = await fleet.QueryAssetTrackingHistoryLegacyAsync(
            CompanyOne, unitId: 50, startDateUtc: t0.AddMinutes(-1), endDateUtc: t0.AddHours(3),
            ignitionFilter: 1, minSpeedKmH: 50m);
        fastOnly.IsSuccess.Should().BeTrue();
        fastOnly.Value!.Points.Should().ContainSingle(p => p.LocationDescription == "Saltillo Autopista");
    }
}
