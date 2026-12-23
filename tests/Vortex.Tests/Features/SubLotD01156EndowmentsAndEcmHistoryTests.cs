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

public class SubLotD01156EndowmentsAndEcmHistoryTests
{
    private static VortexDbContext CreateDb()
    {
        var opts = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase($"VortexD01156Ecm_{Guid.NewGuid()}")
            .Options;
        return new VortexDbContext(opts);
    }

    private static EmployeeUniformService CreateUniformService(VortexDbContext db)
    {
        var policyMock = new Mock<ITenantPolicyProvider>();
        return new EmployeeUniformService(
            db, policyMock.Object, NullLogger<EmployeeUniformService>.Instance,
            new Mock<IValidator<CreateUniformPpeItemRequest>>().Object,
            new Mock<IValidator<UpdateUniformPpeItemRequest>>().Object,
            new Mock<IValidator<SaveEmployeeUniformProfileRequest>>().Object,
            new Mock<IValidator<CreateUniformIssuanceOrderRequest>>().Object,
            new Mock<IValidator<CreateUniformReturnRecordRequest>>().Object);
    }

    private static CorporateGovernanceService CreateGovService(VortexDbContext db, int companyId = 1)
    {
        var policyMock = new Mock<ITenantPolicyProvider>();
        var tenantMock = new Mock<ITenantContext>();
        tenantMock.Setup(t => t.CurrentCompanyId).Returns(companyId);
        return new CorporateGovernanceService(db, policyMock.Object, tenantMock.Object, NullLogger<CorporateGovernanceService>.Instance);
    }

    [Fact]
    public async Task L821_OperatorUniformEndowments_ShouldComputeTotalsAndFilter()
    {
        await using var db = CreateDb();
        var svc = CreateUniformService(db);

        await svc.UpsertOperatorUniformEndowmentLegacyAsync(new UpsertOperatorUniformEndowmentLegacyRequest(
            1, "DOT-01", "OP-100", "Pedro Gomez", "BOTA-DIELEC", "Bota Dielectrica", "27",
            2, 950m, DateTime.UtcNow, "ENTREGADO", "admin"));

        await svc.UpsertOperatorUniformEndowmentLegacyAsync(new UpsertOperatorUniformEndowmentLegacyRequest(
            1, "DOT-02", "OP-100", "Pedro Gomez", "CHAL-REF", "Chaleco Reflejante", "G",
            1, 250m, DateTime.UtcNow, "ENTREGADO", "admin"));

        var res = await svc.QueryOperatorUniformEndowmentsLegacyAsync(1, operatorEmployeeNumber: "OP-100");
        res.IsSuccess.Should().BeTrue();
        res.Value!.TotalRecords.Should().Be(2);
        res.Value.TotalQuantityDelivered.Should().Be(3);
        res.Value.TotalCostAmount.Should().Be(2150m);
    }

    [Fact]
    public async Task L822AndL823_EcmPositionHistory_ShouldCalculateOdometerDeltaDieselAndHaversineDistance()
    {
        await using var db = CreateDb();
        var svc = CreateGovService(db);
        var t0 = new DateTime(2026, 11, 25, 8, 0, 0, DateTimeKind.Utc);

        var emptyUnit = await svc.QueryEcmPositionHistoryLegacyAsync(1, "", t0, t0.AddHours(4));
        emptyUnit.IsSuccess.Should().BeFalse();

        var badDates = await svc.QueryEcmPositionHistoryLegacyAsync(1, "TR-500", t0.AddHours(4), t0);
        badDates.IsSuccess.Should().BeFalse();

        await svc.RecordEcmHistoryPositionLegacyAsync(new RecordEcmHistoryPositionLegacyRequest(
            1, "V2", "TR-500", t0, true, 85m, false, 10000m, 1200m, 3.1m, 3.8m, 25.6866m, -100.3161m, "admin"));
        await svc.RecordEcmHistoryPositionLegacyAsync(new RecordEcmHistoryPositionLegacyRequest(
            1, "V2", "TR-500", t0.AddHours(2), true, 88m, false, 10150m, 1250m, 3.2m, 4.0m, 25.4232m, -101.0053m, "admin"));

        var report = await svc.QueryEcmPositionHistoryLegacyAsync(1, "TR-500", t0.AddMinutes(-1), t0.AddHours(3), "V2");
        report.IsSuccess.Should().BeTrue();
        report.Value!.PositionCount.Should().Be(2);
        report.Value.RouteOdometerKm.Should().Be(150.00m);
        report.Value.DieselConsumedLiters.Should().Be(50.00m);
        report.Value.CalculatedEfficiencyKmpl.Should().Be(3.00m);
        report.Value.HaversineDistanceKm.Should().BeGreaterThan(60m);
    }
}
