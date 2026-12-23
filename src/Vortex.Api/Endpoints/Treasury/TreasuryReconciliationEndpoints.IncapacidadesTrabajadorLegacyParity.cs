using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Dtos;
using Vortex.Application.Features.Treasury.Services;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Treasury;

public static partial class TreasuryReconciliationEndpoints
{
    public static void MapIncapacidadesTrabajadorLegacyParity(RouteGroupBuilder treasuryReconciliationGroup)
    {
        treasuryReconciliationGroup.MapGet("/disabilities/legacy", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromQuery] int? employeeId,
            [FromQuery] string? filter,
            ITenantContext tenantContext,
            ITreasuryReconciliationService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var result = await service.GetWorkerDisabilitiesLegacyAsync(cid, employeeId, filter, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("TreasuryReconciliation_GetDisabilitiesLegacy");

        treasuryReconciliationGroup.MapGet("/disabilities/legacy/{id:int}", async (
            int id,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            ITreasuryReconciliationService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var result = await service.GetWorkerDisabilityLegacyByIdAsync(id, cid, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("TreasuryReconciliation_GetDisabilityLegacyById");

        treasuryReconciliationGroup.MapPost("/disabilities/legacy", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromBody] SaveWorkerDisabilityLegacyRequest request,
            ITenantContext tenantContext,
            ITreasuryReconciliationService service,
            CancellationToken ct) =>
        {
            var cid = request.CompanyId > 0 ? request.CompanyId : ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var result = await service.SaveWorkerDisabilityLegacyAsync(cid, request with { CompanyId = cid }, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("TreasuryReconciliation_SaveDisabilityLegacy");

        treasuryReconciliationGroup.MapPost("/disabilities/legacy/{id:int}/authorize", async (
            int id,
            [FromQuery] bool authorize,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromQuery] string? user,
            ITenantContext tenantContext,
            ITreasuryReconciliationService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var result = await service.AuthorizeWorkerDisabilityLegacyAsync(cid, id, authorize, user, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("TreasuryReconciliation_AuthorizeDisabilityLegacy");

        treasuryReconciliationGroup.MapDelete("/disabilities/legacy/{id:int}", async (
            int id,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromQuery] string? user,
            ITenantContext tenantContext,
            ITreasuryReconciliationService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var result = await service.DeleteWorkerDisabilityLegacyAsync(cid, id, user, ct);
            return result.IsSuccess
                ? Results.Ok(new { success = true, message = result.Value })
                : Results.BadRequest(new { error = result.Error });
        }).WithName("TreasuryReconciliation_DeleteDisabilityLegacy");
    }
}
