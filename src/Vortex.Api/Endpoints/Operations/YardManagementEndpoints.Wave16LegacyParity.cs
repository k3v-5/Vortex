using System.Threading;
using FluentValidation;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Api.Extensions;
using Vortex.Application.Dtos;
using Vortex.Application.Interfaces;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Operations;

public static partial class YardManagementEndpoints
{
    private static void MapWave16YardOtherEndpoints(RouteGroupBuilder group)
    {
        group.MapPost("/wave16/gate-entry", async (
            [FromBody] YardGateEntryWave16Request request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IValidator<YardGateEntryWave16Request> validator,
            IYardManagementService service,
            CancellationToken ct) =>
        {
            var val = await validator.ValidateAsync(request, ct);
            if (!val.IsValid) return Results.ValidationProblem(val.ToDictionary());
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            var res = await service.RegisterYardGateEntryWave16Async(cid, request, tenantContext.CurrentUser ?? "system", ct);
            return res.IsSuccess ? Results.Ok(new { gateAccessId = res.Value }) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("YardManagement_Wave16GateEntry");
    }
}
