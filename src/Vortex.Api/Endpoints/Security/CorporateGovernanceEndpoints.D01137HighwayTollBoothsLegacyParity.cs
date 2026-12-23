using System.Threading;
using FluentValidation;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Dtos;
using Vortex.Application.Features.Governance.Services;

namespace Vortex.Api.Endpoints.Security;

public static partial class CorporateGovernanceEndpoints
{
    private static void MapD01137HighwayTollBoothsLegacyParity(RouteGroupBuilder group)
    {
        // L704: brwcasetas.aspx
        group.MapGet("/highway-toll-booths", async (
            [FromQuery] int companyId,
            [FromQuery] string? tollBoothCode,
            [FromQuery] string? status,
            ICorporateGovernanceService service,
            CancellationToken ct) =>
        {
            var result = await service.GetHighwayTollBoothsAsync(companyId, tollBoothCode, status, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        })
        .WithName("CorporateGovernance_GetHighwayTollBooths")
        .RequireAuthorization();

        group.MapPost("/highway-toll-booths", async (
            [FromBody] SaveHighwayTollBoothLegacyRequest request,
            IValidator<SaveHighwayTollBoothLegacyRequest> validator,
            ICorporateGovernanceService service,
            CancellationToken ct) =>
        {
            var val = await validator.ValidateAsync(request, ct);
            if (!val.IsValid)
                return Results.ValidationProblem(val.ToDictionary());

            var result = await service.SaveHighwayTollBoothAsync(request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        })
        .WithName("CorporateGovernance_SaveHighwayTollBooth")
        .RequireAuthorization();

        // L709: brwcasetasiavecobradas.aspx
        group.MapGet("/toll-electronic-tag-crossings", async (
            [FromQuery] int companyId,
            [FromQuery] string? tagIdentifier,
            [FromQuery] string? unitCode,
            ICorporateGovernanceService service,
            CancellationToken ct) =>
        {
            var result = await service.GetTollElectronicTagCrossingsAsync(companyId, tagIdentifier, unitCode, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        })
        .WithName("CorporateGovernance_GetTollElectronicTagCrossings")
        .RequireAuthorization();

        group.MapPost("/toll-electronic-tag-crossings", async (
            [FromBody] RegisterTollElectronicTagCrossingLegacyRequest request,
            IValidator<RegisterTollElectronicTagCrossingLegacyRequest> validator,
            ICorporateGovernanceService service,
            CancellationToken ct) =>
        {
            var val = await validator.ValidateAsync(request, ct);
            if (!val.IsValid)
                return Results.ValidationProblem(val.ToDictionary());

            var result = await service.RegisterTollElectronicTagCrossingAsync(request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        })
        .WithName("CorporateGovernance_RegisterTollElectronicTagCrossing")
        .RequireAuthorization();
    }
}
