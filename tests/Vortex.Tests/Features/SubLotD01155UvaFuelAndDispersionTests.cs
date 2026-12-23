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

public class SubLotD01155UvaFuelAndDispersionTests
{
    private static VortexDbContext CreateDb()
    {
        var opts = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase($"VortexD01155UvaDisp_{Guid.NewGuid()}")
            .Options;
        return new VortexDbContext(opts);
    }

    private static ExecutiveBiService CreateExecService(VortexDbContext db)
    {
        var policyMock = new Mock<ITenantPolicyProvider>();
        return new ExecutiveBiService(
            db, policyMock.Object,
            new Mock<IValidator<CreateKpiTargetRequest>>().Object,
            new Mock<IValidator<ResolveControlTowerAlertRequest>>().Object,
            NullLogger<ExecutiveBiService>.Instance);
    }

    private static FuelDieselService CreateFuelService(VortexDbContext db, int companyId = 1)
    {
        var policyMock = new Mock<ITenantPolicyProvider>();
        var tenantMock = new Mock<ITenantContext>();
        tenantMock.Setup(t => t.CurrentCompanyId).Returns(companyId);
        return new FuelDieselService(db, tenantMock.Object, policyMock.Object);
    }

    [Fact]
    public async Task L812_UvaVerificationDictamens_ShouldFlagExpiredDictamensAndComputeSummary()
    {
        await using var db = CreateDb();
        var svc = CreateExecService(db);

        await svc.UpsertUvaVerificationDictamenLegacyAsync(new UpsertUvaVerificationDictamenLegacyRequest(
            1, "INSP-01", "TR-100", "UVA-2026-01", "CENTRO SICT MTY", "HOL-100",
            DateTime.UtcNow.AddMonths(-14), DateTime.UtcNow.AddDays(-10), "APROBADO", "FISICO_MECANICA", "Ing. Garza", "Vencido", "admin"));

        await svc.UpsertUvaVerificationDictamenLegacyAsync(new UpsertUvaVerificationDictamenLegacyRequest(
            1, "INSP-02", "TR-200", "UVA-2026-02", "CENTRO SICT GDL", "HOL-200",
            DateTime.UtcNow.AddDays(-5), DateTime.UtcNow.AddMonths(6), "RECHAZADO", "EMISIONES", "Ing. Solis", "Falla frenos", "admin"));

        var res = await svc.QueryUvaVerificationDictamensLegacyAsync(1);
        res.IsSuccess.Should().BeTrue();
        res.Value!.TotalCount.Should().Be(2);
        res.Value.ApprovedCount.Should().Be(1);
        res.Value.RejectedCount.Should().Be(1);
        res.Value.ExpiredCount.Should().Be(1);
    }

    [Fact]
    public async Task L813_YardDispenserAudit_ShouldDetectOdometerAnomalyAndLowEfficiency()
    {
        await using var db = CreateDb();
        var svc = CreateFuelService(db);

        var normal = await svc.RegisterYardFuelDispenserAuditLegacyAsync(new RegisterYardFuelDispenserAuditLegacyRequest(
            1, "DISP-01", "TK-01", "M-01", "TR-10", "Juan Perez", DateTime.UtcNow,
            100m, 10300m, 10290m, 10000m, 2.80m, "admin"));
        normal.IsSuccess.Should().BeTrue();
        normal.Value!.CalculatedEfficiencyKmpl.Should().Be(3.0000m);
        normal.Value.EfficiencyStatus.Should().Be("NORMAL");

        var ecmMismatch = await svc.RegisterYardFuelDispenserAuditLegacyAsync(new RegisterYardFuelDispenserAuditLegacyRequest(
            1, "DISP-02", "TK-01", "M-01", "TR-11", "Pedro Ruiz", DateTime.UtcNow,
            100m, 10500m, 10200m, 10200m, 2.80m, "admin"));
        ecmMismatch.IsSuccess.Should().BeTrue();
        ecmMismatch.Value!.EfficiencyStatus.Should().Be("ANOMALIA_ODOMETRO");

        var lowEff = await svc.RegisterYardFuelDispenserAuditLegacyAsync(new RegisterYardFuelDispenserAuditLegacyRequest(
            1, "DISP-03", "TK-02", "M-02", "TR-12", "Luis Vega", DateTime.UtcNow,
            200m, 10200m, 10200m, 10000m, 3.00m, "admin"));
        lowEff.IsSuccess.Should().BeTrue();
        lowEff.Value!.EfficiencyStatus.Should().Be("ALERTA_BAJO_RENDIMIENTO");

        var summary = await svc.QueryYardFuelDispenserAuditsLegacyAsync(1);
        summary.IsSuccess.Should().BeTrue();
        summary.Value!.AnomalyCount.Should().Be(2);
        summary.Value.TotalLitersDispensed.Should().Be(400m);
    }

    [Fact]
    public async Task L814_TripDispersion_ShouldEnforceProviderSelectionAndUnassignPowerUnitIndependently()
    {
        await using var db = CreateDb();
        var svc = CreateExecService(db);

        await svc.UpsertTripDispersionOrderLegacyAsync(new UpsertTripDispersionOrderLegacyRequest(
            1, 9001, "SUAT-9001", "BMW IMPORT", "DEDICADO", 18500m, 2, "SLP", "LAREDO", DateTime.UtcNow, 12, null, "admin"));

        var noProvider = await svc.AssignCarrierToDispersionOrdersLegacyAsync(new AssignCarrierToDispersionOrdersLegacyRequest(
            1, 0, "N/A", [new TripDispersionOrderPowerUnitItemLegacyDto(9001, null, null)], "admin"));
        noProvider.IsSuccess.Should().BeFalse();
        noProvider.Error.Should().Contain("Proveedor");

        var assigned = await svc.AssignCarrierToDispersionOrdersLegacyAsync(new AssignCarrierToDispersionOrdersLegacyRequest(
            1, 45, "Permisionario Norte", [new TripDispersionOrderPowerUnitItemLegacyDto(9001, 77, "T-077")], "admin"));
        assigned.IsSuccess.Should().BeTrue();
        assigned.Value![0].DispersionStatus.Should().Be("ASIGNADO");
        assigned.Value[0].AssignedPowerUnitCode.Should().Be("T-077");

        var clearedUnit = await svc.UnassignPowerUnitFromDispersionOrderLegacyAsync(1, 9001, "admin");
        clearedUnit.IsSuccess.Should().BeTrue();
        clearedUnit.Value!.AssignedProviderId.Should().Be(45);
        clearedUnit.Value.AssignedPowerUnitId.Should().BeNull();

        var suat = await svc.GetTripDispersionSuatRequestJsonLegacyAsync(1, 9001);
        suat.IsSuccess.Should().BeTrue();
        suat.Value!.SuatPayloadJson.Should().Contain("SUAT-9001");

        var clearedCarrier = await svc.UnassignCarrierFromDispersionOrderLegacyAsync(1, 9001, "admin");
        clearedCarrier.IsSuccess.Should().BeTrue();
        clearedCarrier.Value!.DispersionStatus.Should().Be("PENDIENTE");
        clearedCarrier.Value.AssignedProviderId.Should().BeNull();
    }
}
