using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Dtos;
using Vortex.Application.Interfaces;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Settlement;

public static class ExtraordinaryExpensesEndpointsMassUploadParity
{
    public static void MapExtraordinaryMassUploadLegacyParity(RouteGroupBuilder extraordinaryExpensesGroup)
    {
        extraordinaryExpensesGroup.MapGet("/mass-upload/legacy", async (
            [FromQuery] int? companyId,
            [FromQuery] string? batchToken,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IExtraordinaryExpenseService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var result = await service.GetExtraordinaryExpenseMassBatchLegacyAsync(cid, batchToken, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("ExtraordinaryExpenses_GetMassUploadBatchLegacy");

        extraordinaryExpensesGroup.MapPost("/mass-upload/legacy", async (
            [FromBody] UploadExtraordinaryExpensesMassLegacyRequest request,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IExtraordinaryExpenseService service,
            CancellationToken ct) =>
        {
            var cid = request.CompanyId > 0 ? request.CompanyId : ResolveCompanyId(null, companyIdHeader, tenantContext);
            var result = await service.UploadExtraordinaryExpensesMassLegacyAsync(request with { CompanyId = cid }, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("ExtraordinaryExpenses_UploadMassLegacy");

        extraordinaryExpensesGroup.MapDelete("/mass-upload/legacy/batch/{batchToken}", async (
            string batchToken,
            [FromQuery] int? companyId,
            [FromQuery] string? user,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IExtraordinaryExpenseService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var result = await service.DeleteExtraordinaryExpenseMassBatchLegacyAsync(cid, batchToken, user ?? "SYSTEM", ct);
            return result.IsSuccess ? Results.Ok(new { message = result.Value }) : Results.BadRequest(new { error = result.Error });
        }).WithName("ExtraordinaryExpenses_DeleteMassUploadBatchLegacy");

        extraordinaryExpensesGroup.MapDelete("/mass-upload/legacy/item/{id:int}", async (
            int id,
            [FromQuery] int? companyId,
            [FromQuery] string? user,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IExtraordinaryExpenseService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var result = await service.DeleteExtraordinaryExpenseMassItemLegacyAsync(cid, id, user ?? "SYSTEM", ct);
            return result.IsSuccess ? Results.Ok(new { message = result.Value }) : Results.BadRequest(new { error = result.Error });
        }).WithName("ExtraordinaryExpenses_DeleteMassUploadItemLegacy");
    }

    private static int ResolveCompanyId(int? companyId, int? companyIdHeader, ITenantContext ctx) =>
        companyId ?? companyIdHeader ?? (ctx.CurrentCompanyId > 0 ? ctx.CurrentCompanyId : 1);
}
