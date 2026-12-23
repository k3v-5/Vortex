using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Dtos;
using Vortex.Application.Interfaces;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Payroll;

public static partial class EmployeeSeveranceEndpoints
{
    private static void MapFiniquitoLegacyParity(RouteGroupBuilder severanceGroup)
    {
        severanceGroup.MapGet("/legacy/{receiptId:int}", async (
            int receiptId,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IEmployeeSeveranceService service,
            CancellationToken ct) =>
        {
            var cid = companyId ?? companyIdHeader ?? (tenantContext.CurrentCompanyId > 0 ? tenantContext.CurrentCompanyId : 1);
            var result = await service.GetFiniquitoReceiptLegacyAsync(cid, receiptId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound(new { error = result.Error });
        }).WithName("Severance_GetFiniquitoReceiptLegacy");

        severanceGroup.MapPost("/legacy", async (
            [FromBody] SaveFiniquitoReceiptLegacyRequest request,
            IEmployeeSeveranceService service,
            CancellationToken ct) =>
        {
            var result = await service.SaveFiniquitoReceiptLegacyAsync(request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("Severance_SaveFiniquitoReceiptLegacy");

        severanceGroup.MapPost("/legacy/{receiptId:int}/concepts", async (
            int receiptId,
            [FromBody] AddFiniquitoConceptLegacyRequest request,
            IEmployeeSeveranceService service,
            CancellationToken ct) =>
        {
            var result = await service.AddFiniquitoConceptLegacyAsync(receiptId, request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("Severance_AddFiniquitoConceptLegacy");

        severanceGroup.MapDelete("/legacy/{receiptId:int}/concepts/{conceptItemId:int}", async (
            int receiptId,
            int conceptItemId,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromQuery] bool isPerception,
            [FromQuery] string? user,
            ITenantContext tenantContext,
            IEmployeeSeveranceService service,
            CancellationToken ct) =>
        {
            var cid = companyId ?? companyIdHeader ?? (tenantContext.CurrentCompanyId > 0 ? tenantContext.CurrentCompanyId : 1);
            var result = await service.DeleteFiniquitoConceptLegacyAsync(receiptId, cid, conceptItemId, isPerception, user, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("Severance_DeleteFiniquitoConceptLegacy");

        severanceGroup.MapPost("/legacy/{receiptId:int}/recalculate", async (
            int receiptId,
            [FromBody] RecalculateFiniquitoLegacyRequest request,
            IEmployeeSeveranceService service,
            CancellationToken ct) =>
        {
            var result = await service.RecalculateFiniquitoLegacyAsync(receiptId, request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("Severance_RecalculateFiniquitoLegacy");

        severanceGroup.MapPost("/legacy/{receiptId:int}/authorize", async (
            int receiptId,
            [FromBody] AuthorizeFiniquitoLegacyRequest request,
            IEmployeeSeveranceService service,
            CancellationToken ct) =>
        {
            var result = await service.AuthorizeFiniquitoLegacyAsync(receiptId, request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("Severance_AuthorizeFiniquitoLegacy");

        severanceGroup.MapPost("/legacy/{receiptId:int}/unauthorize", async (
            int receiptId,
            [FromBody] AuthorizeFiniquitoLegacyRequest request,
            IEmployeeSeveranceService service,
            CancellationToken ct) =>
        {
            var result = await service.UnauthorizeFiniquitoLegacyAsync(receiptId, request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("Severance_UnauthorizeFiniquitoLegacy");

        severanceGroup.MapDelete("/legacy/{receiptId:int}", async (
            int receiptId,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromQuery] string? user,
            ITenantContext tenantContext,
            IEmployeeSeveranceService service,
            CancellationToken ct) =>
        {
            var cid = companyId ?? companyIdHeader ?? (tenantContext.CurrentCompanyId > 0 ? tenantContext.CurrentCompanyId : 1);
            var result = await service.DeleteFiniquitoReceiptLegacyAsync(receiptId, cid, user, ct);
            return result.IsSuccess ? Results.Ok(new { message = result.Value }) : Results.BadRequest(new { error = result.Error });
        }).WithName("Severance_DeleteFiniquitoReceiptLegacy");
    }
}
