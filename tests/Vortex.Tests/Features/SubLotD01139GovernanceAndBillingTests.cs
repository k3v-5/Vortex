using System;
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

public class SubLotD01139GovernanceAndBillingTests
{
    private static (VortexDbContext db, CorporateGovernanceService govService, BillingAndCfdiService billingService) CreateHarness()
    {
        var options = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase(databaseName: $"SubLotD01139GovBill_{Guid.NewGuid()}")
            .Options;

        var db = new VortexDbContext(options);
        var tenantCtxMock = new Mock<ITenantContext>();
        tenantCtxMock.Setup(c => c.CurrentCompanyId).Returns(1);
        tenantCtxMock.Setup(c => c.CurrentUser).Returns("test_admin");
        var tenantCtx = tenantCtxMock.Object;

        var govService = new CorporateGovernanceService(
            db,
            Mock.Of<ITenantPolicyProvider>(),
            tenantCtx,
            NullLogger<CorporateGovernanceService>.Instance
        );

        var billingService = new BillingAndCfdiService(
            db,
            NullLogger<BillingAndCfdiService>.Instance,
            Mock.Of<ITenantPolicyProvider>()
        );

        return (db, govService, billingService);
    }

    [Fact]
    public async Task YardPreCoolingAndDockAppointments_ShouldEnforceThermalAndSlotOverlapRules()
    {
        var (_, govService, _) = CreateHarness();

        // L717: Temperatura final mayor que la meta -> no aprobado
        var failTemp = await govService.SaveYardPreCoolingCertificateAsync(
            new SaveYardPreCoolingCertificateLegacyRequest(
                0, 1, "TR-RF-01", "TK-900", "Patio Monterrey",
                30.0m, 18.0m, -2.0m, 3.5m, 45, true, "Juan Perez", "En proceso", "inspector"));
        failTemp.IsSuccess.Should().BeTrue();
        failTemp.Value.IsInspectionApproved.Should().BeFalse();

        // Actualizar temperatura final a -2.5 <= -2.0 con sellos intactos -> Aprobado
        var okTemp = await govService.SaveYardPreCoolingCertificateAsync(
            new SaveYardPreCoolingCertificateLegacyRequest(
                failTemp.Value.Id, 1, "TR-RF-01", "TK-900", "Patio Monterrey",
                30.0m, 18.0m, -2.0m, -2.5m, 75, true, "Juan Perez", "Hermético", "inspector"));
        okTemp.IsSuccess.Should().BeTrue();
        okTemp.Value.IsInspectionApproved.Should().BeTrue();

        // L721: Cita de muelle y validación de empalme en rampa
        var tStart = new DateTime(2026, 11, 18, 10, 0, 0, DateTimeKind.Utc);
        var tEnd = new DateTime(2026, 11, 18, 12, 0, 0, DateTimeKind.Utc);
        var appt1 = await govService.SaveYardDockAppointmentAsync(
            new SaveYardDockAppointmentLegacyRequest(
                0, 1, "Patio Monterrey", "CARGA", tStart, tEnd, "Rampa-04", "88AA2B", "Pedro Ruiz", "Perecederos", 24, "admin"));
        appt1.IsSuccess.Should().BeTrue();
        appt1.Value.Status.Should().Be("PROGRAMADA");

        var overlap = await govService.SaveYardDockAppointmentAsync(
            new SaveYardDockAppointmentLegacyRequest(
                0, 1, "Patio Monterrey", "DESCARGA", tStart.AddHours(1), tEnd.AddHours(1), "Rampa-04", "77BB1C", "Luis Soto", "Carga seca", 12, "admin"));
        overlap.IsSuccess.Should().BeFalse();
        overlap.ErrorCode.Should().Be("CONFLICTING_DOCK_SLOT");

        var trans = await govService.UpdateYardDockAppointmentStatusAsync(
            new UpdateYardDockAppointmentStatusLegacyRequest(1, appt1.Value.Id, "EN_MUELLE", "patio_coord"));
        trans.IsSuccess.Should().BeTrue();
        trans.Value.Status.Should().Be("EN_MUELLE");
    }

    [Fact]
    public async Task IssuedCfdiCounterReport_ShouldCalculateUnifiedMxnTotalsAndCancelRowColor()
    {
        var (db, _, billingService) = CreateHarness();
        var now = DateTime.UtcNow;

        db.IssuedCfdiCounterReportRecords.AddRange(
            new IssuedCfdiCounterReportRecord
            {
                CompanyId = 1,
                InvoiceId = 5001,
                CustomerId = 10,
                Series = "A",
                Folio = "1001",
                FiscalUuid = "UUID-MXN-1001",
                CustomerName = "CLIENTE NACIONAL SA",
                IssuerRfc = "VTX200101AAA",
                ReceiverRfc = "CNA100101BBB",
                DocumentType = "I",
                IssuedDateUtc = now.AddDays(-1),
                StampedDateUtc = now.AddDays(-1),
                CurrencyCode = "MXN",
                ExchangeRate = 1m,
                SubtotalAmount = 1000m,
                IvaAmount = 160m,
                IvaRetainedAmount = 40m,
                NetAmount = 1120m,
                Status = "VIGENTE",
                CreatedBy = "seed"
            },
            new IssuedCfdiCounterReportRecord
            {
                CompanyId = 1,
                InvoiceId = 5002,
                CustomerId = 11,
                Series = "B",
                Folio = "1002",
                FiscalUuid = "UUID-USD-1002",
                CustomerName = "EXPORT CORP LLC",
                IssuerRfc = "VTX200101AAA",
                ReceiverRfc = "XEXX010101000",
                DocumentType = "I",
                IssuedDateUtc = now.AddDays(-2),
                StampedDateUtc = now.AddDays(-2),
                CurrencyCode = "USD",
                ExchangeRate = 20.0000m,
                SubtotalAmount = 100m,
                IvaAmount = 16m,
                IvaRetainedAmount = 0m,
                NetAmount = 116m,
                Status = "CANCELADA",
                CreatedBy = "seed"
            });
        await db.SaveChangesAsync();

        var report = await billingService.GetIssuedCfdiCounterReportAsync(
            new IssuedCfdiCounterReportFilterLegacyRequest(1, now.AddDays(-10), now.AddDays(1)));
        report.IsSuccess.Should().BeTrue();
        report.Value.Items.Should().HaveCount(2);
        report.Value.TotalSubtotal.Should().Be(1100m);
        report.Value.TotalIva.Should().Be(176m);
        report.Value.TotalIvaRetained.Should().Be(40m);
        report.Value.TotalNet.Should().Be(1236m);

        var usdCancelled = report.Value.Items[1];
        usdCancelled.SubtotalUnifiedMxn.Should().Be(2000m);
        usdCancelled.RowColor.Should().Be("#fa8072");
    }
}
