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

public class SubLotD01169ImportedInvoiceAndLogisticsTripTests
{
    private static VortexDbContext CreateDbContext() => new(
        new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase($"SubLotD01169A_{Guid.NewGuid():N}")
            .Options);

    [Fact]
    public async Task L896_ImportedInvoiceClientReassign_ShouldEnforceDistinctClientAndAuditTrail()
    {
        await using var ctx = CreateDbContext();
        var commSvc = new CommercialAgreementsPricingService(
            ctx,
            Mock.Of<ITenantPolicyProvider>(),
            NullLogger<CommercialAgreementsPricingService>.Instance);

        var sameClient = await commSvc.RegisterOrReassignImportedInvoiceClientLegacyAsync(new(
            1, "F", 10450, "11111111-2222-3333-4444-555555555555",
            25, "XAXX010101000", "Cliente Origen SA",
            25, "XAXX010101000", "Cliente Origen SA",
            "Intento sin cambio", "billing"));
        sameClient.IsSuccess.Should().BeFalse();
        sameClient.ErrorCode.Should().Be("SAME_TARGET_CLIENT");

        var reassigned = await commSvc.RegisterOrReassignImportedInvoiceClientLegacyAsync(new(
            1, "f", 10450, "11111111-2222-3333-4444-555555555555",
            25, "XAXX010101000", "Cliente Origen SA",
            42, "NME920312ABC", "Nissan Mexicana SA de CV",
            "Corrección fiscal por XML importado", "billing"));
        reassigned.IsSuccess.Should().BeTrue();
        reassigned.Value!.IsApplied.Should().BeTrue();
        reassigned.Value.ReassignedClientId.Should().Be(42);
        reassigned.Value.InvoiceSerie.Should().Be("F");

        var listed = await commSvc.QueryImportedInvoiceClientsLegacyAsync(1, "F", 10450);
        listed.IsSuccess.Should().BeTrue();
        listed.Value!.Should().ContainSingle(x => x.ReassignedClientRfc == "NME920312ABC");
    }

    [Fact]
    public async Task L897_LogisticsTripModification_ShouldBlockInvoicedReopenAndEnforcePermisionarioComments()
    {
        await using var ctx = CreateDbContext();
        var bi = new ExecutiveBiService(
            ctx,
            Mock.Of<ITenantPolicyProvider>(),
            Mock.Of<IValidator<CreateKpiTargetRequest>>(),
            Mock.Of<IValidator<ResolveControlTowerAlertRequest>>(),
            NullLogger<ExecutiveBiService>.Instance);

        await bi.UpsertLogisticsTripTrackingLegacyAsync(new(
            1, 8801, 4401, 7701, "BIT-8801", "CP-8801", "TR-101", "Juan Perez", "MTY", "NLD", "FACTURADO", true, "ops"));

        var blockedReopen = await bi.ReopenLogisticsTripLegacyAsync(new(1, 8801, "Solicitud operativa", "ops"));
        blockedReopen.IsSuccess.Should().BeFalse();
        blockedReopen.ErrorCode.Should().Be("TRIP_ALREADY_INVOICED");

        await bi.UpsertLogisticsTripTrackingLegacyAsync(new(
            1, 8802, 4402, 7702, "BIT-8802", "CP-8802", "TR-102", "Carlos Ruiz", "GDL", "MEX", "CERRADO", false, "ops"));

        var reopened = await bi.ReopenLogisticsTripLegacyAsync(new(1, 8802, "Corrección de fecha de entrega", "supervisor"));
        reopened.IsSuccess.Should().BeTrue();
        reopened.Value!.TripStatus.Should().Be("REABIERTO");
        reopened.Value.ReopenCount.Should().Be(1);

        var missingComment = await bi.UpdatePermisionarioEquipmentLegacyAsync(new(
            1, 4402, 7702, "Op Permisionario", "UP-09", "RM-1", "", "", "ops"));
        missingComment.IsSuccess.Should().BeFalse();

        var updatedPerm = await bi.UpdatePermisionarioEquipmentLegacyAsync(new(
            1, 4402, 7702, "Luis Permisionario", "UP-09", "RM-10", "RM-11", "Relevo autorizado en patio", "ops"));
        updatedPerm.IsSuccess.Should().BeTrue();
        updatedPerm.Value!.PermisionarioUnitCode.Should().Be("UP-09");
        updatedPerm.Value.LastActionComments.Should().Be("Relevo autorizado en patio");
    }
}
