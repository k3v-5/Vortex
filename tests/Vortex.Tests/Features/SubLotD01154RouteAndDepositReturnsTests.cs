using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Vortex.Application.Dtos;
using Vortex.Application.Tenancy;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;
using Vortex.PacEmulator.Contracts;
using Xunit;

namespace Vortex.Tests.Features;

public class SubLotD01154RouteAndDepositReturnsTests
{
    private static VortexDbContext CreateDb()
    {
        var opts = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase($"VortexD01154RteDep_{Guid.NewGuid()}")
            .Options;
        return new VortexDbContext(opts);
    }

    private static FleetMasterService CreateFleetService(VortexDbContext db, int companyId = 1)
    {
        var policyMock = new Mock<ITenantPolicyProvider>();
        var tenantMock = new Mock<ITenantContext>();
        tenantMock.Setup(t => t.CurrentCompanyId).Returns(companyId);
        return new FleetMasterService(
            db, policyMock.Object, tenantMock.Object, NullLogger<FleetMasterService>.Instance,
            new Vortex.Application.Features.FleetMaster.Validators.CreateUnitValidator(),
            new Vortex.Application.Features.FleetMaster.Validators.UpdateUnitValidator(),
            new Vortex.Application.Features.FleetMaster.Validators.CreateCompanyValidator(),
            new Vortex.Application.Features.FleetMaster.Validators.UpdateCompanyValidator());
    }

    private static TreasuryService CreateTreasuryService(VortexDbContext db, int companyId = 1)
    {
        var policyMock = new Mock<ITenantPolicyProvider>();
        var tenantMock = new Mock<ITenantContext>();
        tenantMock.Setup(t => t.CurrentCompanyId).Returns(companyId);
        var pacMock = new Mock<IPacTimbradoService>();
        return new TreasuryService(
            db, policyMock.Object, tenantMock.Object, pacMock.Object, NullLogger<TreasuryService>.Instance,
            new Vortex.Application.Features.Treasury.Validators.CreateBankAccountValidator(),
            new Vortex.Application.Features.Treasury.Validators.CreateBankMovementValidator(),
            new Vortex.Application.Features.Treasury.Validators.ReconcileBankMovementValidator(),
            new Vortex.Application.Features.Treasury.Validators.CreatePaymentComplementValidator());
    }

    [Fact]
    public async Task L806_TripRouteDetail_ShouldSeparateCashVsAgreementTollsAndSumKms()
    {
        using var db = CreateDb();
        var svc = CreateFleetService(db);

        var res = await svc.UpsertTripRouteDetailLegacyAsync(new UpsertTripRouteDetailLegacyRequest(
            1,
            4050,
            "VJ-4050",
            310m,
            140m,
            [
                new TripRouteDetailSegmentInputLegacyDto(1, "QRO - SLP", "CARGADO", 210m, true, 12),
                new TripRouteDetailSegmentInputLegacyDto(2, "SLP - MTY", "VACIO", 140m, false, 13)
            ],
            [
                new TripRouteDetailTollInputLegacyDto("QRO - SLP", "Caseta Libramiento", 240m, false),
                new TripRouteDetailTollInputLegacyDto("SLP - MTY", "Caseta IAVE Matehuala", 415m, true)
            ],
            "admin"));

        res.IsSuccess.Should().BeTrue();
        res.Value!.TotalSegmentKms.Should().Be(350m);
        res.Value.TotalTollsAmount.Should().Be(655m);
        res.Value.CashTollsAmount.Should().Be(240m);
        res.Value.AgreementTollsAmount.Should().Be(415m);
        res.Value.LoadedDriverPayKms.Should().Be(310m);
        res.Value.EmptyDriverPayKms.Should().Be(140m);
    }

    [Fact]
    public async Task L807_ClientDepositReturns_ShouldBatchCancelAndReverseUncancel()
    {
        using var db = CreateDb();
        var svc = CreateTreasuryService(db);

        var dep = await svc.UpsertClientDepositReturnLegacyAsync(new UpsertClientDepositReturnLegacyRequest(
            1, "DEP-807", "CLIENTE LOGISTICO SA", DateTime.UtcNow.AddDays(-2), 12500m, "admin"));
        dep.IsSuccess.Should().BeTrue();
        dep.Value!.Status.Should().Be("ACTIVO");

        var cancelled = await svc.CancelClientDepositReturnsLegacyAsync(new CancelClientDepositReturnsLegacyRequest(
            1, [dep.Value.Id], 110501, DateTime.UtcNow, "admin"));
        cancelled.IsSuccess.Should().BeTrue();
        cancelled.Value.Should().Be(1);

        var listCancelled = await svc.ListClientDepositReturnsLegacyAsync(1, status: "CANCELADO");
        listCancelled.Value!.Should().ContainSingle(x => x.Id == dep.Value.Id && x.AccountingAccountId == 110501 && x.PolicyId != null);

        var uncancelled = await svc.UncancelClientDepositReturnsLegacyAsync(new UncancelClientDepositReturnsLegacyRequest(
            1, [dep.Value.Id], "admin"));
        uncancelled.IsSuccess.Should().BeTrue();
        uncancelled.Value.Should().Be(1);

        var listActive = await svc.ListClientDepositReturnsLegacyAsync(1, status: "ACTIVO");
        listActive.Value!.Should().ContainSingle(x => x.Id == dep.Value.Id && x.PolicyId == null);
    }
}
