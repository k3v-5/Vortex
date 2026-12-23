using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Dtos;
using Vortex.Application.Features.BorderCrossing.Services;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.BorderCrossing;

public static partial class BorderCrossingEndpoints
{
    private static void MapDeadheadMovementLegacyParityEndpoints(RouteGroupBuilder borderCrossingGroup)
    {
        borderCrossingGroup.MapPost("/legacy/mark-deadhead", async (
            [FromBody] MarkDeadheadMovementLegacyRequest request,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IBorderCrossingService service,
            CancellationToken ct) =>
        {
            var cid = request.CompanyId > 0 ? request.CompanyId : (companyIdHeader ?? tenantContext.CurrentCompanyId);
            if (cid <= 0)
            {
                return Results.BadRequest(new { error = "Empresa requerida." });
            }

            var actor = string.IsNullOrWhiteSpace(request.User) ? (tenantContext.CurrentUser ?? "SYSTEM") : request.User;
            var req = request with { CompanyId = cid, User = actor };
            var result = await service.MarkDeadheadMovementLegacyAsync(req, ct);
            return result.IsSuccess
                ? Results.Ok(result.Value)
                : Results.BadRequest(new { error = result.Error });
        }).WithName("BorderCrossing_MarkDeadheadMovementLegacy");
    }
}
