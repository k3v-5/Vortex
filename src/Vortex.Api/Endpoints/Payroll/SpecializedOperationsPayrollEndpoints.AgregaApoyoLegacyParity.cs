using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Api.Extensions;
using Vortex.Application.Dtos;
using Vortex.Application.Interfaces;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Payroll;

public static class SpecializedOperationsPayrollEndpointsAgregaApoyoLegacyParity
{
    public static void MapAgregaApoyoLegacyParity(this RouteGroupBuilder group)
    {
        group.MapGet("/legacy/death-benefit-supports/active-operators-count", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            ISpecializedOperationsPayrollService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, companyIdHeader, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var res = await service.GetActiveOperatorsCountForSupportLegacyAsync(cid, ct);
            return res.IsSuccess ? Results.Ok(new { activeOperatorsCount = res.Value }) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("SpecializedOps_D01117_GetActiveOperatorsCountForSupport");

        group.MapGet("/legacy/death-benefit-supports", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            ISpecializedOperationsPayrollService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, companyIdHeader, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var res = await service.GetDeathBenefitSupportsLegacyAsync(cid, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("SpecializedOps_D01117_ListDeathBenefitSupports");

        group.MapPost("/legacy/death-benefit-supports", async (
            [FromBody] GenerateDeathBenefitSupportLegacyRequest request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            ISpecializedOperationsPayrollService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, companyIdHeader, request.CompanyId, tenantContext);
            if (cid <= 0)
            {
                if (companyId is > 0 || companyIdHeader is > 0 || request.CompanyId > 0)
                    return Results.Json(new { error = "Empresa no autorizada o conflicto de tenant.", errorCode = "TENANT_MISMATCH" }, statusCode: StatusCodes.Status403Forbidden);

                return Results.BadRequest(new { error = "Empresa requerida." });
            }
            var payload = request with
            {
                CompanyId = cid,
                User = EndpointTenantResolver.ResolveActor(request.User, tenantContext)
            };
            var res = await service.GenerateDeathBenefitSupportLegacyAsync(payload, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("SpecializedOps_D01117_GenerateDeathBenefitSupport");

        group.MapPost("/legacy/death-benefit-supports/cancel", async (
            [FromBody] CancelDeathBenefitSupportLegacyRequest request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            ISpecializedOperationsPayrollService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, companyIdHeader, request.CompanyId, tenantContext);
            if (cid <= 0)
            {
                if (companyId is > 0 || companyIdHeader is > 0 || request.CompanyId > 0)
                    return Results.Json(new { error = "Empresa no autorizada o conflicto de tenant.", errorCode = "TENANT_MISMATCH" }, statusCode: StatusCodes.Status403Forbidden);

                return Results.BadRequest(new { error = "Empresa requerida." });
            }
            var payload = request with
            {
                CompanyId = cid,
                User = EndpointTenantResolver.ResolveActor(request.User, tenantContext)
            };
            var res = await service.CancelDeathBenefitSupportLegacyAsync(payload, ct);
            return res.IsSuccess ? Results.Ok(new { message = res.Value }) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("SpecializedOps_D01117_CancelDeathBenefitSupport");
    }
}
