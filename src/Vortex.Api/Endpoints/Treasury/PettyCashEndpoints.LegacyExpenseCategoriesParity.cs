using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Dtos;
using Vortex.Application.Interfaces;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Treasury;

public static class PettyCashEndpointsLegacyCategoriesParity
{
    public static void MapLegacyExpenseCategoriesParity(RouteGroupBuilder pettyCashGroup)
    {
        pettyCashGroup.MapGet("/expense-categories/legacy", async (
            int? companyId,
            bool? includeInactive,
            ITenantContext tenantContext,
            IPettyCashService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, tenantContext);
            var result = await service.GetLegacyExpenseCategoriesAsync(cid, includeInactive ?? true, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("PettyCash_GetLegacyExpenseCategories");

        pettyCashGroup.MapPost("/expense-categories/legacy-save", async (
            [FromBody] SaveLegacyPettyCashCategoryRequest request,
            ITenantContext tenantContext,
            IPettyCashService service,
            CancellationToken ct) =>
        {
            var cid = request.CompanyId > 0 ? request.CompanyId : ResolveCompanyId(null, tenantContext);
            var req = request with
            {
                CompanyId = cid,
                User = string.IsNullOrWhiteSpace(request.User) ? (tenantContext.CurrentUser ?? "SYSTEM") : request.User
            };
            var result = await service.SaveLegacyExpenseCategoryAsync(req, ct);
            return result.IsSuccess
                ? Results.Ok(new { message = result.Value.Message, data = result.Value.Data })
                : Results.BadRequest(new { error = result.Error });
        }).WithName("PettyCash_SaveLegacyExpenseCategory");

        pettyCashGroup.MapDelete("/expense-categories/legacy/{id:int}", async (
            int id,
            int? companyId,
            string? user,
            ITenantContext tenantContext,
            IPettyCashService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, tenantContext);
            var result = await service.DeleteLegacyExpenseCategoryAsync(id, cid, user ?? tenantContext.CurrentUser ?? "SYSTEM", ct);
            return result.IsSuccess
                ? Results.Ok(new { message = result.Value })
                : Results.BadRequest(new { error = result.Error });
        }).WithName("PettyCash_DeleteLegacyExpenseCategory");
    }

    private static int ResolveCompanyId(int? companyId, ITenantContext ctx) =>
        companyId is > 0 ? companyId.Value : (ctx.CurrentCompanyId > 0 ? ctx.CurrentCompanyId : 1);
}
