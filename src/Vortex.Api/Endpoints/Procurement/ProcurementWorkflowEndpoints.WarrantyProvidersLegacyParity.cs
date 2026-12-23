using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Dtos;
using Vortex.Application.Features.ProcurementWorkflow;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Procurement;

public static partial class ProcurementWorkflowEndpoints
{
    private static void MapWarrantyProvidersLegacyParity(RouteGroupBuilder procurementWorkflowGroup)
    {
        procurementWorkflowGroup.MapGet("/legacy/warranty-providers", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            IProcurementWorkflowService service,
            ITenantContext tenant,
            CancellationToken ct) =>
        {
            int cid = companyId ?? companyIdHeader ?? (tenant.CurrentCompanyId != 0 ? tenant.CurrentCompanyId : 0);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var res = await service.ListWarrantyProvidersLegacyAsync(cid, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("Procurement_Legacy_ListWarrantyProviders");

        procurementWorkflowGroup.MapGet("/legacy/warranty-providers/{id:int}", async (
            int id,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            IProcurementWorkflowService service,
            ITenantContext tenant,
            CancellationToken ct) =>
        {
            int cid = companyId ?? companyIdHeader ?? (tenant.CurrentCompanyId != 0 ? tenant.CurrentCompanyId : 0);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var res = await service.GetWarrantyProviderLegacyByIdAsync(cid, id, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("Procurement_Legacy_GetWarrantyProviderById");

        procurementWorkflowGroup.MapPost("/legacy/warranty-providers", async (
            [FromBody] SaveWarrantyProviderLegacyRequest request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            IProcurementWorkflowService service,
            ITenantContext tenant,
            CancellationToken ct) =>
        {
            int cid = request.CompanyId > 0 ? request.CompanyId : (companyId ?? companyIdHeader ?? (tenant.CurrentCompanyId != 0 ? tenant.CurrentCompanyId : 0));
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var payload = request with
            {
                CompanyId = cid,
                User = string.IsNullOrWhiteSpace(request.User) || request.User == "SYSTEM" ? tenant.CurrentUser : request.User
            };
            var res = await service.SaveWarrantyProviderLegacyAsync(payload, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("Procurement_Legacy_SaveWarrantyProvider");

        procurementWorkflowGroup.MapDelete("/legacy/warranty-providers/{id:int}", async (
            int id,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            IProcurementWorkflowService service,
            ITenantContext tenant,
            CancellationToken ct) =>
        {
            int cid = companyId ?? companyIdHeader ?? (tenant.CurrentCompanyId != 0 ? tenant.CurrentCompanyId : 0);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var res = await service.DeleteWarrantyProviderLegacyAsync(cid, id, tenant.CurrentUser, ct);
            return res.IsSuccess ? Results.Ok(new { message = res.Value }) : Results.BadRequest(new { error = res.Error });
        }).WithName("Procurement_Legacy_DeleteWarrantyProvider");
    }
}
