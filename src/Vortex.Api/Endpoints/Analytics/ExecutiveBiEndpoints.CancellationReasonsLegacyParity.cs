using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Dtos;
using Vortex.Application.Interfaces;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Analytics;

public static partial class ExecutiveBiEndpoints
{
    internal static void MapCancellationReasonsLegacyParity(RouteGroupBuilder group)
    {
        group.MapGet("/legacy/cancellation-reasons", async (
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromQuery] int? companyId,
            IExecutiveBiService service,
            ITenantContext tenantContext,
            CancellationToken ct) =>
        {
            var cid = companyId ?? companyIdHeader ?? tenantContext.CurrentCompanyId;
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });

            var result = await service.ListCancellationReasonsLegacyAsync(cid, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("ExecutiveBi_ListCancellationReasonsLegacy");

        group.MapGet("/legacy/cancellation-reasons/{id:int}", async (
            int id,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromQuery] int? companyId,
            IExecutiveBiService service,
            ITenantContext tenantContext,
            CancellationToken ct) =>
        {
            var cid = companyId ?? companyIdHeader ?? tenantContext.CurrentCompanyId;
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });

            var result = await service.GetCancellationReasonLegacyByIdAsync(id, cid, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound(new { error = result.Error });
        }).WithName("ExecutiveBi_GetCancellationReasonLegacyById");

        group.MapPost("/legacy/cancellation-reasons", async (
            [FromBody] SaveCancellationReasonLegacyRequest request,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromQuery] int? companyId,
            IExecutiveBiService service,
            ITenantContext tenantContext,
            CancellationToken ct) =>
        {
            var cid = companyId ?? companyIdHeader ?? tenantContext.CurrentCompanyId;
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });

            var user = request.User ?? tenantContext.CurrentUser;
            var result = await service.SaveCancellationReasonLegacyAsync(cid, request, user, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("ExecutiveBi_SaveCancellationReasonLegacy");

        group.MapDelete("/legacy/cancellation-reasons/{id:int}", async (
            int id,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromQuery] int? companyId,
            [FromQuery] string? user,
            IExecutiveBiService service,
            ITenantContext tenantContext,
            CancellationToken ct) =>
        {
            var cid = companyId ?? companyIdHeader ?? tenantContext.CurrentCompanyId;
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });

            var actor = user ?? tenantContext.CurrentUser;
            var result = await service.DeleteCancellationReasonLegacyAsync(id, cid, actor, ct);
            return result.IsSuccess ? Results.Ok(new { message = result.Value }) : Results.BadRequest(new { error = result.Error });
        }).WithName("ExecutiveBi_DeleteCancellationReasonLegacy");
    }
}
