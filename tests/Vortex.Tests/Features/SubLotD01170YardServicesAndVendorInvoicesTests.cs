using System;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Vortex.Application.Features.FleetMaster.Validators;
using Vortex.Application.Tenancy;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;
using Xunit;

namespace Vortex.Tests.Features;

public class SubLotD01170YardServicesAndVendorInvoicesTests
{
    private static VortexDbContext CreateDbContext() => new(
        new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase($"SubLotD01170B_{Guid.NewGuid():N}")
            .Options);

    [Fact]
    public async Task L905_YardServicesMonitor_ShouldEvaluateTrafficLightColorsAndContrast()
    {
        await using var ctx = CreateDbContext();
        var fleet = new FleetMasterService(
            ctx, Mock.Of<ITenantPolicyProvider>(), Mock.Of<ITenantContext>(), NullLogger<FleetMasterService>.Instance,
            new CreateUnitValidator(), new UpdateUnitValidator(), new CreateCompanyValidator(), new UpdateCompanyValidator());

        var red = await fleet.SaveYardServiceMonitorLegacyAsync(new(
            1, "PATIO MTY", "3AKJHHDR9LSLW0099", "TR-99", "SVC-PM", "Cambio Aceite", "Operador 1",
            10000m, 10200m, 2m, 450m, DateTime.UtcNow.Date, "patio"));
        red.IsSuccess.Should().BeTrue();
        red.Value!.AlertLevel.Should().Be("ROJO");
        red.Value.RowColorHex.Should().Be("#CD0000");
        red.Value.UsesWhiteText.Should().BeTrue();
        red.Value.TotalCost.Should().Be(900m);

        var yellow = await fleet.SaveYardServiceMonitorLegacyAsync(new(
            1, "PATIO MTY", "3AKJHHDR9LSLW0088", "TR-88", "SVC-LL", "Rotacion Llantas", "Operador 2",
            10000m, 9200m, 1m, 600m, DateTime.UtcNow.Date, "patio"));
        yellow.Value!.AlertLevel.Should().Be("AMARILLO");
        yellow.Value.UsesWhiteText.Should().BeFalse();

        var onlyRed = await fleet.QueryYardServiceMonitorLegacyAsync(1, null, null, null, "ROJO");
        onlyRed.IsSuccess.Should().BeTrue();
        onlyRed.Value!.Should().ContainSingle(x => x.VehicleVin == "3AKJHHDR9LSLW0099");
    }

    [Fact]
    public async Task L906_And_L907_VendorInvoices_ShouldScopeExternalVendorsDeduplicateOrdersAndParseMatrices()
    {
        await using var ctx = CreateDbContext();
        var gov = new CorporateGovernanceService(
            ctx, Mock.Of<ITenantPolicyProvider>(), Mock.Of<ITenantContext>(), NullLogger<CorporateGovernanceService>.Instance);

        var today = DateTime.UtcNow.Date;
        await gov.SaveVendorInvoiceStatusMonitorLegacyAsync(new(
            1, "CXP-906", "FAC-A-100", "UUID-A100", 77, "AAA010101AA1", "Transportes Aliados SA", today.AddDays(-2),
            "FLETE", 11600m, 5800m, "APROBADA", "VIGENTE", "LIMPIO",
            "1001, 1002, 1001, , 1003",
            "[[12,1001,9001],[13,1002,9002]]",
            "[[FAC-A-100,451,FAC_A100.pdf],[FAC-A-101,0,SIN_PDF.pdf]]",
            true, null, "cxp"));

        await gov.SaveVendorInvoiceStatusMonitorLegacyAsync(new(
            1, "CXP-907", "FAC-B-200", "UUID-B200", 88, "BBB020202BB2", "Otro Proveedor SA", today.AddDays(-1),
            "MANTENIMIENTO", 5000m, 5000m, "PENDIENTE", "VIGENTE", "LIMPIO",
            "2001", "", "", true, null, "cxp"));

        var blockedExternal = await gov.QueryVendorInvoiceStatusMonitorLegacyAsync(1, null, null, null, 88, true, 77);
        blockedExternal.IsSuccess.Should().BeFalse();
        blockedExternal.ErrorCode.Should().Be("CROSS_VENDOR_ACCESS_FORBIDDEN");

        var scopedVendor = await gov.QueryVendorInvoiceStatusMonitorLegacyAsync(1, null, null, null, null, true, 77);
        scopedVendor.IsSuccess.Should().BeTrue();
        scopedVendor.Value!.Should().ContainSingle(x => x.VendorId == 77);
        scopedVendor.Value[0].NormalizedOrdersCsv.Should().Be("1001, 1002, 1003");
        scopedVendor.Value[0].InstructionLetters.Count.Should().Be(2);
        scopedVendor.Value[0].InvoicePdfLinks[0].HasDownloadablePdf.Should().BeTrue();
        scopedVendor.Value[0].InvoicePdfLinks[1].HasDownloadablePdf.Should().BeFalse();

        var fullSummary = await gov.QueryVendorInvoiceFullMonitorLegacyAsync(1, null, null, null, null, false, null);
        fullSummary.IsSuccess.Should().BeTrue();
        fullSummary.Value!.TotalInvoices.Should().Be(2);
        fullSummary.Value.DownloadablePdfCount.Should().Be(1);
        fullSummary.Value.TotalBilledAmount.Should().Be(16600m);
        fullSummary.Value.TotalOutstandingAmount.Should().Be(10800m);
    }
}
