using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Dtos;
using Vortex.Application.Features.TerminalYardControl.Services;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Operations;

public static class TerminalYardControlEndpointsYardExpenseParity
{
    public static void MapYardExpenseConceptsLegacyParity(RouteGroupBuilder yardManagementGroup)
    {
        yardManagementGroup.MapGet("/yard-expense-concepts/legacy", async (
            [FromQuery] int? companyId,
            [FromQuery] string? conceptType,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            ITerminalYardControlService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var result = await service.GetYardExpenseConceptsLegacyAsync(cid, conceptType, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("YardManagement_GetYardExpenseConceptsLegacy");

        yardManagementGroup.MapPost("/yard-expense-concepts/legacy-save", async (
            [FromBody] SaveYardExpenseConceptLegacyRequest request,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            ITerminalYardControlService service,
            CancellationToken ct) =>
        {
            var cid = request.CompanyId > 0 ? request.CompanyId : ResolveCompanyId(null, companyIdHeader, tenantContext);
            var req = request with { CompanyId = cid };
            var result = await service.SaveYardExpenseConceptLegacyAsync(req, ct);
            return result.IsSuccess
                ? Results.Ok(new { message = result.Value.Message, data = result.Value.Data })
                : Results.BadRequest(new { error = result.Error });
        }).WithName("YardManagement_SaveYardExpenseConceptLegacy");

        yardManagementGroup.MapDelete("/yard-expense-concepts/legacy/{id:int}", async (
            int id,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromQuery] string? user,
            ITenantContext tenantContext,
            ITerminalYardControlService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var result = await service.DeleteYardExpenseConceptLegacyAsync(cid, id, user ?? "SYSTEM", ct);
            return result.IsSuccess
                ? Results.Ok(new { message = result.Value })
                : Results.BadRequest(new { error = result.Error });
        }).WithName("YardManagement_DeleteYardExpenseConceptLegacy");
    }

    private static int ResolveCompanyId(int? companyId, int? companyIdHeader, ITenantContext ctx) =>
        companyId ?? companyIdHeader ?? (ctx.CurrentCompanyId > 0 ? ctx.CurrentCompanyId : 1);
}
