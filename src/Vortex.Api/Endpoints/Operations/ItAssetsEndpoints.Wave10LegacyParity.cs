using System.Threading;
using FluentValidation;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Api.Extensions;
using Vortex.Application.Dtos;
using Vortex.Application.Features.ItAssets.Services;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Operations;

public static partial class ItAssetsEndpoints
{
    private static void MapWave10ItAssetsPickEndpoints(RouteGroupBuilder group)
    {
        group.MapGet("/wave10/computer-assignments", async (
            [FromQuery] string? search,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IItAssetsService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            var res = await service.GetComputerAssignmentsWave10Async(cid, search, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("ItAssets_Wave10ComputerAssignments");

        group.MapPost("/wave10/assignment-accessories", async (
            [FromBody] AssignItAccessoriesWave10Request request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IValidator<AssignItAccessoriesWave10Request> validator,
            IItAssetsService service,
            CancellationToken ct) =>
        {
            var val = await validator.ValidateAsync(request, ct);
            if (!val.IsValid) return Results.ValidationProblem(val.ToDictionary());
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            var res = await service.SaveAssignedAccessoriesWave10Async(cid, request, tenantContext.CurrentUser ?? "system", ct);
            return res.IsSuccess ? Results.Ok(new { message = res.Value }) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("ItAssets_Wave10SaveAccessories");
    }
}
