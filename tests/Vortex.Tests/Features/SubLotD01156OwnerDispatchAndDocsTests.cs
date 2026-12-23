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

public class SubLotD01156OwnerDispatchAndDocsTests
{
    private static VortexDbContext CreateDb()
    {
        var opts = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase($"VortexD01156Disp_{Guid.NewGuid()}")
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

    [Fact]
    public async Task L818_OwnerPayDispatch_ShouldEnforcePreDispatchGuardsExecuteAndRollback()
    {
        await using var db = CreateDb();
        var svc = CreateFleetService(db);

        await svc.UpsertOwnerPayDispatchOrderLegacyAsync(new UpsertOwnerPayDispatchOrderLegacyRequest(
            1, 8801, 5, 10, "T-8801", true, false, false, false, true, DateTime.UtcNow.AddDays(-1), false, null, "admin"));

        var blockedWorkshop = await svc.ExecuteOwnerPayTripDispatchLegacyAsync(
            new ExecuteOwnerPayTripDispatchLegacyRequest(1, 8801, DateTime.UtcNow, DateTime.UtcNow.AddHours(8), "admin"));
        blockedWorkshop.IsSuccess.Should().BeFalse();
        blockedWorkshop.ErrorCode.Should().Be("UNIT_IN_WORKSHOP");

        await svc.UpsertOwnerPayDispatchOrderLegacyAsync(new UpsertOwnerPayDispatchOrderLegacyRequest(
            1, 8801, 5, 10, "T-8801", false, false, false, false, true, DateTime.UtcNow.AddDays(-1), false, null, "admin"));
        var blockedLicense = await svc.ExecuteOwnerPayTripDispatchLegacyAsync(
            new ExecuteOwnerPayTripDispatchLegacyRequest(1, 8801, DateTime.UtcNow, DateTime.UtcNow.AddHours(8), "admin"));
        blockedLicense.IsSuccess.Should().BeFalse();
        blockedLicense.ErrorCode.Should().Be("EXPIRED_LICENSE");

        await svc.UpsertOwnerPayDispatchOrderLegacyAsync(new UpsertOwnerPayDispatchOrderLegacyRequest(
            1, 8801, 5, 10, "T-8801", false, false, false, false, true, DateTime.UtcNow.AddDays(60), false, null, "admin"));
        var dispatched = await svc.ExecuteOwnerPayTripDispatchLegacyAsync(
            new ExecuteOwnerPayTripDispatchLegacyRequest(1, 8801, DateTime.UtcNow, DateTime.UtcNow.AddHours(8), "admin"));
        dispatched.IsSuccess.Should().BeTrue();
        dispatched.Value!.OrderStatus.Should().Be("DOCUMENTADO");
        dispatched.Value.CartaPorteFolio.Should().Be("CP-PROP-8801");

        var rollback = await svc.RollbackOwnerDispatchToSchedulingLegacyAsync(1, 8801, "admin");
        rollback.IsSuccess.Should().BeTrue();
        rollback.Value!.OrderStatus.Should().Be("ACTIVO");
        rollback.Value.AssignmentId.Should().BeNull();
    }

    [Fact]
    public async Task L819AndL820_AttachmentDossiersAndDispatchPackets_ShouldFilterAndApprove()
    {
        await using var db = CreateDb();
        var svc = CreateFleetService(db);

        await svc.UpsertTripAttachmentDossierLegacyAsync(new UpsertTripAttachmentDossierLegacyRequest(
            1, "EXP-01", "BIT-900", "BMW SLP", "Luis Diaz", "T-900", "POD", "Acuse Entrega",
            "FORANEO", 4, 4, true, "LIBERADO", "Completo", "admin"));

        var dossiers = await svc.ListTripAttachmentDossiersLegacyAsync(1, tripFolio: "BIT-900", status: "LIBERADO");
        dossiers.IsSuccess.Should().BeTrue();
        dossiers.Value.Should().ContainSingle(d => d.IsReleasedForBilling && d.ValidatedDocumentsCount == 4);

        await svc.UpsertTripDispatchDocumentPacketLegacyAsync(new UpsertTripDispatchDocumentPacketLegacyRequest(
            1, "DESP-900", 900, 44, "DOC-VIN", "Etiqueta VINs", "VINES", "MADRINAS",
            "3MW5R7J0XM8001234", true, "TOK-APIFILES-900", "admin"));

        var approved = await svc.ApproveDispatchDocumentPacketLegacyAsync(
            new ApproveDispatchDocumentPacketLegacyRequest(1, "DESP-900", "DOC-VIN", "supervisor"));
        approved.IsSuccess.Should().BeTrue();
        approved.Value!.IsApproved.Should().BeTrue();
        approved.Value.VerifiedByUser.Should().Be("supervisor");
    }
}
