using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Dtos;
using Vortex.Application.Features.DriverTravelExpenses.Services;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Operations;

public static class DriverExpensesEndpointsComprobarParity
{
    public static void MapComprobarLegacyParity(RouteGroupBuilder driverExpensesGroup)
    {
        driverExpensesGroup.MapGet("/concept-caps/legacy", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IDriverTravelExpenseService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var result = await service.GetExpenseConceptCapsLegacyAsync(cid, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("DriverExpenses_GetExpenseConceptCapsLegacy");

        driverExpensesGroup.MapPost("/concept-caps/legacy-save", async (
            [FromBody] SaveExpenseConceptCapCatalogRequest request,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IDriverTravelExpenseService service,
            CancellationToken ct) =>
        {
            var cid = request.CompanyId > 0 ? request.CompanyId : ResolveCompanyId(null, companyIdHeader, tenantContext);
            var req = request with { CompanyId = cid };
            var result = await service.SaveExpenseConceptCapLegacyAsync(req, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("DriverExpenses_SaveExpenseConceptCapLegacy");

        driverExpensesGroup.MapGet("/proofs/comprobar-legacy", async (
            [FromQuery] int? companyId,
            [FromQuery] int? operatorId,
            [FromQuery] int? assignmentOrderId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IDriverTravelExpenseService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var result = await service.GetTravelExpenseComplementsLegacyAsync(cid, operatorId, assignmentOrderId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("DriverExpenses_GetComplementsLegacy");

        driverExpensesGroup.MapPost("/proofs/comprobar-legacy-save", async (
            [FromBody] SaveTravelExpenseComplementLegacyRequest request,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IDriverTravelExpenseService service,
            CancellationToken ct) =>
        {
            var cid = request.CompanyId > 0 ? request.CompanyId : ResolveCompanyId(null, companyIdHeader, tenantContext);
            var req = request with { CompanyId = cid };
            var result = await service.SaveTravelExpenseComplementLegacyAsync(req, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("DriverExpenses_SaveComplementLegacy");

        driverExpensesGroup.MapDelete("/proofs/comprobar-legacy/{id:int}", async (
            int id,
            [FromQuery] int? companyId,
            [FromQuery] string? user,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IDriverTravelExpenseService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var result = await service.CancelTravelExpenseComplementLegacyAsync(id, cid, user ?? tenantContext.CurrentUser ?? "SYSTEM", ct);
            return result.IsSuccess
                ? Results.Ok(new { message = result.Value })
                : Results.BadRequest(new { error = result.Error });
        }).WithName("DriverExpenses_DeleteComplementLegacy");

        driverExpensesGroup.MapPost("/proofs/comprobar-legacy/{id:int}/status", async (
            int id,
            [FromQuery] string newStatus,
            [FromQuery] decimal? paidAmountMxn,
            [FromQuery] int? companyId,
            [FromQuery] string? user,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IDriverTravelExpenseService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var result = await service.SetTravelExpenseComplementStatusLegacyAsync(id, cid, newStatus, paidAmountMxn, user ?? tenantContext.CurrentUser ?? "SYSTEM", ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("DriverExpenses_SetComplementStatusLegacy");
    }

    private static int ResolveCompanyId(int? companyId, int? companyIdHeader, ITenantContext ctx) =>
        companyId ?? companyIdHeader ?? (ctx.CurrentCompanyId > 0 ? ctx.CurrentCompanyId : 1);
}
