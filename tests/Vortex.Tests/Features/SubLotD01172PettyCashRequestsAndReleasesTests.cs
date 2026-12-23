using System;
using System.Threading.Tasks;
using FluentAssertions;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Vortex.Application.Dtos;
using Vortex.Application.Features.FleetMaster.Validators;
using Vortex.Application.Tenancy;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;
using Xunit;

namespace Vortex.Tests.Features;

public class SubLotD01172PettyCashRequestsAndReleasesTests
{
    private static VortexDbContext CreateDbContext() => new(
        new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase($"SubLotD01172A_{Guid.NewGuid():N}")
            .Options);

    [Fact]
    public async Task L914_PettyCashReplenishmentRequests_ShouldSubmitTokenAndValidateSelection()
    {
        await using var ctx = CreateDbContext();
        var fleet = new FleetMasterService(
            ctx, Mock.Of<ITenantPolicyProvider>(), Mock.Of<ITenantContext>(), NullLogger<FleetMasterService>.Instance,
            new CreateUnitValidator(), new UpdateUnitValidator(), new CreateCompanyValidator(), new UpdateCompanyValidator());
        var today = DateTime.UtcNow.Date;

        var saved = await fleet.SavePettyCashReplenishmentRequestLegacyAsync(new(
            1, "SOL-001", 1, "CAJA MTY", "Juan Torres", 1800m, today, "COMPROBADO", "admin"));
        saved.IsSuccess.Should().BeTrue();

        var query = await fleet.QueryPettyCashReplenishmentRequestsLegacyAsync(1);
        query.IsSuccess.Should().BeTrue();
        query.Value!.TotalVerifiedAmount.Should().Be(1800m);

        var empty = await fleet.SubmitPettyCashReplenishmentRequestsLegacyAsync(new(1, Array.Empty<int>(), "TRANSFERENCIA", "cajero"));
        empty.IsSuccess.Should().BeFalse();

        var submitted = await fleet.SubmitPettyCashReplenishmentRequestsLegacyAsync(new(1, [saved.Value!.Id], "TRANSFERENCIA", "cajero"));
        submitted.IsSuccess.Should().BeTrue();
        submitted.Value![0].Status.Should().Be("SOLICITADO");
        submitted.Value[0].RequestToken.Should().StartWith("CAJERO-");
    }

    [Fact]
    public async Task L915_PettyCashReplenishmentReleases_ShouldEnforceActivoLiberadoAndDesautorizarTransitions()
    {
        await using var ctx = CreateDbContext();
        var bi = new ExecutiveBiService(
            ctx,
            Mock.Of<ITenantPolicyProvider>(),
            Mock.Of<IValidator<CreateKpiTargetRequest>>(),
            Mock.Of<IValidator<ResolveControlTowerAlertRequest>>(),
            NullLogger<ExecutiveBiService>.Instance);
        var today = DateTime.UtcNow.Date;

        var created = await bi.SavePettyCashReplenishmentReleaseLegacyAsync(new(
            1, "AUT-01", "CAJA NORTE", "Mario Diaz", 2500m, today, "ACTIVO", "solicitante"));
        created.IsSuccess.Should().BeTrue();
        created.Value!.CanAcceptOrReject.Should().BeTrue();
        created.Value.CanUnauthorize.Should().BeFalse();

        var prematureUnauth = await bi.UnauthorizePettyCashReplenishmentReleaseLegacyAsync(1, created.Value.Id, "auditor");
        prematureUnauth.IsSuccess.Should().BeFalse();
        prematureUnauth.ErrorCode.Should().Be("NOT_RELEASED_FOR_UNAUTH");

        var released = await bi.DecidePettyCashReplenishmentReleaseLegacyAsync(1, created.Value.Id, true, "gerencia");
        released.IsSuccess.Should().BeTrue();
        released.Value!.Status.Should().Be("LIBERADO");
        released.Value.CanUnauthorize.Should().BeTrue();

        var doubleAuth = await bi.DecidePettyCashReplenishmentReleaseLegacyAsync(1, created.Value.Id, false, "gerencia");
        doubleAuth.IsSuccess.Should().BeFalse();
        doubleAuth.ErrorCode.Should().Be("INVALID_STATUS_FOR_AUTH");

        var unauthorizedBack = await bi.UnauthorizePettyCashReplenishmentReleaseLegacyAsync(1, created.Value.Id, "auditor");
        unauthorizedBack.IsSuccess.Should().BeTrue();
        unauthorizedBack.Value!.Status.Should().Be("ACTIVO");
    }
}
