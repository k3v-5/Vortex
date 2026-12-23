using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Dtos;
using Vortex.Application.Features.Governance.Services;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Security;

public static partial class CorporateGovernanceEndpoints
{
    private static void MapPersonnelRequisitionLegacyParity(RouteGroupBuilder corporateGovernanceGroup)
    {
        corporateGovernanceGroup.MapGet("/legacy/personnel-requisitions/catalogs", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ICorporateGovernanceService service,
            ITenantContext tenant,
            CancellationToken ct) =>
        {
            var cid = companyId ?? companyIdHeader ?? (tenant.CurrentCompanyId != 0 ? tenant.CurrentCompanyId : 0);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var res = await service.GetPersonnelRequisitionCatalogsLegacyAsync(cid, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("CorporateGovernance_Legacy_GetPersonnelReqCatalogs");

        corporateGovernanceGroup.MapGet("/legacy/personnel-requisitions/{id:int}", async (
            int id,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ICorporateGovernanceService service,
            ITenantContext tenant,
            CancellationToken ct) =>
        {
            var cid = companyId ?? companyIdHeader ?? (tenant.CurrentCompanyId != 0 ? tenant.CurrentCompanyId : 0);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var res = await service.GetPersonnelRequisitionLegacyByIdAsync(cid, id, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("CorporateGovernance_Legacy_GetPersonnelReqById");

        corporateGovernanceGroup.MapPost("/legacy/personnel-requisitions", async (
            [FromBody] SavePersonnelRequisitionLegacyRequest request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ICorporateGovernanceService service,
            ITenantContext tenant,
            CancellationToken ct) =>
        {
            var cid = companyId ?? companyIdHeader ?? (tenant.CurrentCompanyId != 0 ? tenant.CurrentCompanyId : 0);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var actor = string.IsNullOrWhiteSpace(tenant.CurrentUser) ? "SYSTEM" : tenant.CurrentUser;
            var res = await service.SavePersonnelRequisitionLegacyAsync(cid, request, actor, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("CorporateGovernance_Legacy_SavePersonnelReq");

        corporateGovernanceGroup.MapDelete("/legacy/personnel-requisitions/{id:int}", async (
            int id,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ICorporateGovernanceService service,
            ITenantContext tenant,
            CancellationToken ct) =>
        {
            var cid = companyId ?? companyIdHeader ?? (tenant.CurrentCompanyId != 0 ? tenant.CurrentCompanyId : 0);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var actor = string.IsNullOrWhiteSpace(tenant.CurrentUser) ? "SYSTEM" : tenant.CurrentUser;
            var res = await service.DeletePersonnelRequisitionLegacyAsync(cid, id, actor, ct);
            return res.IsSuccess ? Results.Ok(new { message = res.Value }) : Results.BadRequest(new { error = res.Error });
        }).WithName("CorporateGovernance_Legacy_DeletePersonnelReq");
    }
}
