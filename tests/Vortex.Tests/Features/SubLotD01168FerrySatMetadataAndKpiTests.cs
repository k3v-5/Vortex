using System;
using System.Threading.Tasks;
using FluentAssertions;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Vortex.Application.Dtos;
using Vortex.Application.Tenancy;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;
using Xunit;

namespace Vortex.Tests.Features;

public class SubLotD01168FerrySatMetadataAndKpiTests
{
    private static VortexDbContext CreateDbContext() => new(
        new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase($"SubLotD01168B_{Guid.NewGuid():N}")
            .Options);

    [Fact]
    public async Task L893_PreBitacoraFerryTicket_ShouldSaveAndRetrieveByBitacoraAndTrip()
    {
        await using var ctx = CreateDbContext();
        var gov = new CorporateGovernanceService(ctx, Mock.Of<ITenantPolicyProvider>(), Mock.Of<ITenantContext>(), NullLogger<CorporateGovernanceService>.Instance);

        var saved = await gov.SavePreBitacoraFerryTicketLegacyAsync(new(
            1, 550, "VJ-2026-88", "FERRY-9901", "Cruce Topolobampo-La Paz", "admin"));
        saved.IsSuccess.Should().BeTrue();

        var loaded = await gov.GetPreBitacoraFerryTicketLegacyAsync(1, 550, "vj-2026-88");
        loaded.IsSuccess.Should().BeTrue();
        loaded.Value!.FerryTicketCode.Should().Be("FERRY-9901");
        loaded.Value.Observations.Should().Be("Cruce Topolobampo-La Paz");
    }

    [Fact]
    public async Task L894_And_L895_SatMetadataAndKpiTargets_ShouldAggregateTotalsAndEnforceDuplicateGuard()
    {
        await using var ctx = CreateDbContext();
        var bi = new ExecutiveBiService(
            ctx,
            Mock.Of<ITenantPolicyProvider>(),
            Mock.Of<IValidator<CreateKpiTargetRequest>>(),
            Mock.Of<IValidator<ResolveControlTowerAlertRequest>>(),
            NullLogger<ExecutiveBiService>.Instance);

        await bi.UpsertSatVoucherMetadataLegacyAsync(new(
            1, "UUID-VIG-001", "AAA010101AA1", "Emisor Vigente", "BBB020202BB2", DateTime.UtcNow, 15000m, "I", "VIGENTE", null, "admin"));
        await bi.UpsertSatVoucherMetadataLegacyAsync(new(
            1, "UUID-CAN-002", "AAA010101AA1", "Emisor Cancelado", "BBB020202BB2", DateTime.UtcNow, 3000m, "E", "CANCELADO", DateTime.UtcNow, "admin"));

        var satSummary = await bi.QuerySatVoucherMetadataLegacyAsync(1);
        satSummary.IsSuccess.Should().BeTrue();
        satSummary.Value!.TotalCount.Should().Be(2);
        satSummary.Value.VigenteTotalAmount.Should().Be(15000m);
        satSummary.Value.CancelledTotalAmount.Should().Be(3000m);

        var badDays = await bi.SaveExecutiveKpiMetricTargetLegacyAsync(new(
            0, 1, "Kilometros Mensuales", 2026, 2, 120000m, 30, 20, "admin"));
        badDays.IsFailure.Should().BeTrue();
        badDays.ErrorCode.Should().Be("VALIDATION_ERROR");

        var first = await bi.SaveExecutiveKpiMetricTargetLegacyAsync(new(
            0, 1, "Kilometros Mensuales", 2026, 2, 120000m, 28, 20, "admin"));
        first.IsSuccess.Should().BeTrue();

        var duplicate = await bi.SaveExecutiveKpiMetricTargetLegacyAsync(new(
            0, 1, "Kilometros Mensuales", 2026, 2, 130000m, 28, 20, "admin"));
        duplicate.IsFailure.Should().BeTrue();
        duplicate.ErrorCode.Should().Be("DUPLICATE_KPI_METRIC");

        var catalog = await bi.QueryExecutiveKpiMetricsLegacyAsync(1, year: 2026);
        catalog.Value!.AvailableYears.Should().Contain(2026);
        catalog.Value.Items.Should().ContainSingle();
    }
}
