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
    private static void MapFiniquitoNoFiscalLegacyParity(RouteGroupBuilder severanceGroup)
    {
        severanceGroup.MapGet("/legacy/no-fiscal/{receiptId:int}", async (
            int receiptId,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IEmployeeSeveranceService service,
            CancellationToken ct) =>
        {
            var cid = companyId ?? companyIdHeader ?? (tenantContext.CurrentCompanyId > 0 ? tenantContext.CurrentCompanyId : 1);
            var result = await service.GetFiniquitoNoFiscalLegacyAsync(cid, receiptId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound(new { error = result.Error });
        }).WithName("Severance_GetFiniquitoNoFiscalLegacy");

        severanceGroup.MapPost("/legacy/no-fiscal", async (
            [FromBody] SaveFiniquitoReceiptLegacyRequest request,
            IEmployeeSeveranceService service,
            CancellationToken ct) =>
        {
            var result = await service.SaveFiniquitoNoFiscalLegacyAsync(request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("Severance_SaveFiniquitoNoFiscalLegacy");

        severanceGroup.MapPost("/legacy/no-fiscal/{receiptId:int}/recalculate", async (
            int receiptId,
            [FromBody] RecalculateFiniquitoLegacyRequest request,
            IEmployeeSeveranceService service,
            CancellationToken ct) =>
        {
            var result = await service.RecalculateFiniquitoNoFiscalLegacyAsync(receiptId, request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("Severance_RecalculateFiniquitoNoFiscalLegacy");

        severanceGroup.MapPost("/legacy/no-fiscal/{receiptId:int}/regenerate-amounts", async (
            int receiptId,
            [FromBody] AuthorizeFiniquitoLegacyRequest request,
            IEmployeeSeveranceService service,
            CancellationToken ct) =>
        {
            var result = await service.RegenerateFiniquitoNoFiscalAmountsLegacyAsync(receiptId, request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("Severance_RegenerateFiniquitoNoFiscalAmountsLegacy");

        severanceGroup.MapPost("/legacy/no-fiscal/{receiptId:int}/authorize", async (
            int receiptId,
            [FromBody] AuthorizeFiniquitoLegacyRequest request,
            IEmployeeSeveranceService service,
            CancellationToken ct) =>
        {
            var result = await service.AuthorizeFiniquitoNoFiscalLegacyAsync(receiptId, request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("Severance_AuthorizeFiniquitoNoFiscalLegacy");

        severanceGroup.MapPost("/legacy/no-fiscal/{receiptId:int}/unauthorize", async (
            int receiptId,
            [FromBody] AuthorizeFiniquitoLegacyRequest request,
            IEmployeeSeveranceService service,
            CancellationToken ct) =>
        {
            var result = await service.UnauthorizeFiniquitoNoFiscalLegacyAsync(receiptId, request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("Severance_UnauthorizeFiniquitoNoFiscalLegacy");
    }
}
