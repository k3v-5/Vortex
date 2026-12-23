using System;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Vortex.Application.Dtos;
using Vortex.Application.Tenancy;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;
using Xunit;

namespace Vortex.Tests.Features;

public class SubLotD01157EdiMassDeleteAndCompaniesTests
{
    private static VortexDbContext CreateDb()
    {
        var opts = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase($"VortexD01157Gov_{Guid.NewGuid()}")
            .Options;
        return new VortexDbContext(opts);
    }

    private static CorporateGovernanceService CreateGovService(VortexDbContext db, int companyId = 1)
    {
        var policyMock = new Mock<ITenantPolicyProvider>();
        var tenantMock = new Mock<ITenantContext>();
        tenantMock.Setup(t => t.CurrentCompanyId).Returns(companyId);
        return new CorporateGovernanceService(db, policyMock.Object, tenantMock.Object, NullLogger<CorporateGovernanceService>.Instance);
    }

    [Fact]
    public async Task L824_EdiReceivedOrders_ShouldRequireAgreementLinkWhenRuleActiveAndRejectWithReason()
    {
        await using var db = CreateDb();
        var svc = CreateGovService(db);

        var ediWithLink = await svc.UpsertReceivedEdiOrderLegacyAsync(new UpsertExternalEdiOrderLegacyRequest(
            1, "EDI-100", 501, "ACME", "MTY", "NLD", DateTime.UtcNow, true, "Autopartes", "2 Stops", "PENDIENTE", "admin"));

        await svc.UpsertReceivedEdiOrderLegacyAsync(new UpsertExternalEdiOrderLegacyRequest(
            1, "EDI-ERR", 502, "ACME", "SLP", "CDMX", DateTime.UtcNow, false, null, null, "ERROR", "admin"));

        var blockedAuth = await svc.AuthorizeReceivedEdiOrderLegacyAsync(
            new AuthorizeExternalEdiOrderLegacyRequest(1, ediWithLink.Value!.Id, null, null, null, "admin"));
        blockedAuth.IsSuccess.Should().BeFalse();
        blockedAuth.ErrorCode.Should().Be("AGREEMENT_REQUIRED");

        var authorized = await svc.AuthorizeReceivedEdiOrderLegacyAsync(
            new AuthorizeExternalEdiOrderLegacyRequest(1, ediWithLink.Value.Id, 20, 300, "CAJA 53", "admin"));
        authorized.IsSuccess.Should().BeTrue();
        authorized.Value!.Status.Should().Be("AUTORIZADO");

        var ediReject = await svc.UpsertReceivedEdiOrderLegacyAsync(new UpsertExternalEdiOrderLegacyRequest(
            1, "EDI-101", 503, "BETA", "GDL", "TIJ", DateTime.UtcNow, false, null, null, "PENDIENTE", "admin"));

        var emptyReason = await svc.RejectReceivedEdiOrderLegacyAsync(
            new RejectExternalEdiOrderLegacyRequest(1, ediReject.Value!.Id, "", "admin"));
        emptyReason.IsSuccess.Should().BeFalse();

        var rejected = await svc.RejectReceivedEdiOrderLegacyAsync(
            new RejectExternalEdiOrderLegacyRequest(1, ediReject.Value.Id, "Tarifa fuera de convenio", "admin"));
        rejected.IsSuccess.Should().BeTrue();
        rejected.Value!.Status.Should().Be("RECHAZADO");

        var list = await svc.QueryReceivedEdiOrdersLegacyAsync(1);
        list.Value!.ErrorFilesCount.Should().Be(1);
        list.Value.Orders.Should().HaveCount(3);
    }

    [Fact]
    public async Task L828AndL829_MassDeleteOrdersAndCompanyFiscalProfiles_ShouldSoftDeleteBatchAndTrackCsdDays()
    {
        await using var db = CreateDb();
        var svc = CreateGovService(db);

        await svc.UpsertPendingOrderForMassDeleteLegacyAsync(new UpsertPendingOrderForMassDeleteLegacyRequest(
            1, 4001, "CLIENTE X", 12, "CONV SUR", DateTime.UtcNow, "admin"));
        await svc.UpsertPendingOrderForMassDeleteLegacyAsync(new UpsertPendingOrderForMassDeleteLegacyRequest(
            1, 4002, "CLIENTE Y", 13, "CONV NORTE", DateTime.UtcNow, "admin"));

        var delRes = await svc.MassDeletePendingOrdersLegacyAsync(
            new MassDeletePendingOrdersLegacyRequest(1, [4001], "admin"));
        delRes.IsSuccess.Should().BeTrue();
        delRes.Value.Should().Be(1);

        var remaining = await svc.ListPendingOrdersForMassDeleteLegacyAsync(1);
        remaining.Value.Should().ContainSingle(o => o.OrderId == 4002);

        await svc.UpsertCompanyFiscalProfileLegacyAsync(new UpsertCompanyFiscalProfileLegacyRequest(
            1, "Vortex Logistics SA", "VLO200101ABC", "624", "3000100000050001", DateTime.UtcNow.AddDays(-5), "F", "CP", "ACTIVO", "admin"));

        var profiles = await svc.ListCompanyFiscalProfilesLegacyAsync(1, taxRfc: "VLO200101ABC");
        profiles.IsSuccess.Should().BeTrue();
        profiles.Value.Should().ContainSingle(p => p.IsCsdExpired && p.DaysUntilCsdExpiration < 0);
    }
}
