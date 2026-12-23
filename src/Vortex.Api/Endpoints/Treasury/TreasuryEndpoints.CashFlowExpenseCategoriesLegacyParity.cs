using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Dtos;
using Vortex.Application.Features.Treasury.Services;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Treasury;

public static partial class TreasuryEndpoints
{
    private static void MapCashFlowExpenseCategoriesLegacyParityEndpoints(RouteGroupBuilder treasuryAccountsGroup)
    {
        treasuryAccountsGroup.MapPost("/legacy-cash-flow-expenses/save", async (
            [FromBody] SaveCashFlowExpenseCategoryLegacyRequest request,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            ITreasuryService service,
            CancellationToken ct) =>
        {
            var cid = request.CompanyId > 0 ? request.CompanyId : (companyIdHeader ?? (tenantContext.CurrentCompanyId > 0 ? tenantContext.CurrentCompanyId : 1));
            var req = request with { CompanyId = cid };
            var result = await service.SaveCashFlowExpenseCategoryLegacyAsync(req, ct);
            return result.IsSuccess
                ? Results.Ok(new { message = "Egreso registrado correctamente.", data = result.Value })
                : Results.BadRequest(new { error = result.Error });
        }).WithName("Treasury_SaveCashFlowExpenseCategoryLegacy");

        treasuryAccountsGroup.MapDelete("/legacy-cash-flow-expenses/{id:int}", async (
            int id,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromQuery] string? user,
            ITenantContext tenantContext,
            ITreasuryService service,
            CancellationToken ct) =>
        {
            var cid = companyId ?? companyIdHeader ?? (tenantContext.CurrentCompanyId > 0 ? tenantContext.CurrentCompanyId : 1);
            var result = await service.DeleteCashFlowExpenseCategoryLegacyAsync(cid, id, user ?? "SYSTEM", ct);
            return result.IsSuccess
                ? Results.Ok(new { message = result.Value })
                : Results.BadRequest(new { error = result.Error });
        }).WithName("Treasury_DeleteCashFlowExpenseCategoryLegacy");

        treasuryAccountsGroup.MapGet("/legacy-cash-flow-expenses/{id:int}", async (
            int id,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            ITreasuryService service,
            CancellationToken ct) =>
        {
            var cid = companyId ?? companyIdHeader ?? (tenantContext.CurrentCompanyId > 0 ? tenantContext.CurrentCompanyId : 1);
            var result = await service.GetCashFlowExpenseCategoryByIdLegacyAsync(cid, id, ct);
            return result.IsSuccess
                ? Results.Ok(result.Value)
                : Results.NotFound(new { error = result.Error });
        }).WithName("Treasury_GetCashFlowExpenseCategoryByIdLegacy");

        treasuryAccountsGroup.MapGet("/legacy-cash-flow-expenses", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            ITreasuryService service,
            CancellationToken ct) =>
        {
            var cid = companyId ?? companyIdHeader ?? (tenantContext.CurrentCompanyId > 0 ? tenantContext.CurrentCompanyId : 1);
            var result = await service.GetCashFlowExpenseCategoriesLegacyAsync(cid, ct);
            return result.IsSuccess
                ? Results.Ok(result.Value)
                : Results.BadRequest(new { error = result.Error });
        }).WithName("Treasury_GetCashFlowExpenseCategoriesLegacy");
    }
}
