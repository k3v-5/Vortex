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
    private static void MapD0187LegacyParity(RouteGroupBuilder group)
    {
        MapBaseParametersLegacyParity(group);
        MapSystemPackagesLegacyParity(group);
    }

    private static void MapBaseParametersLegacyParity(RouteGroupBuilder group)
    {
        group.MapGet("/legacy/base-parameters", async (
            [FromQuery] int? companyId,
            [FromQuery] int? baseId,
            [FromQuery] string? search,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            ICorporateGovernanceService service,
            CancellationToken ct) =>
        {
            var cid = ResolveD0187CompanyId(companyId, companyIdHeader, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });

            var result = await service.ListBaseParametersLegacyAsync(cid, baseId, search, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("Governance_ListBaseParametersLegacy");

        group.MapGet("/legacy/base-parameters/{id:int}", async (
            int id,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            ICorporateGovernanceService service,
            CancellationToken ct) =>
        {
            var cid = ResolveD0187CompanyId(companyId, companyIdHeader, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });

            var result = await service.GetBaseParameterLegacyByIdAsync(cid, id, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound(new { error = result.Error });
        }).WithName("Governance_GetBaseParameterLegacyById");

        group.MapPost("/legacy/base-parameters", async (
            [FromBody] SaveOperatingBaseParameterLegacyRequest request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            ICorporateGovernanceService service,
            CancellationToken ct) =>
        {
            var cid = ResolveD0187CompanyId(companyId, companyIdHeader, request.CompanyId, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });

            var normalized = request with { CompanyId = cid };
            var result = await service.SaveBaseParameterLegacyAsync(normalized, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("Governance_SaveBaseParameterLegacy");

        group.MapPut("/legacy/base-parameters/{id:int}", async (
            int id,
            [FromBody] SaveOperatingBaseParameterLegacyRequest request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            ICorporateGovernanceService service,
            CancellationToken ct) =>
        {
            var cid = ResolveD0187CompanyId(companyId, companyIdHeader, request.CompanyId, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });

            var normalized = request with { CompanyId = cid, Id = id };
            var result = await service.SaveBaseParameterLegacyAsync(normalized, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("Governance_UpdateBaseParameterLegacy");

        group.MapDelete("/legacy/base-parameters/{id:int}", async (
            int id,
            [FromQuery] int? companyId,
            [FromQuery] string? user,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            ICorporateGovernanceService service,
            CancellationToken ct) =>
        {
            var cid = ResolveD0187CompanyId(companyId, companyIdHeader, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });

            var result = await service.DeleteBaseParameterLegacyAsync(cid, id, user ?? tenantContext.CurrentUser ?? "SYSTEM", ct);
            return result.IsSuccess ? Results.Ok(new { message = result.Value }) : Results.BadRequest(new { error = result.Error });
        }).WithName("Governance_DeleteBaseParameterLegacy");
    }

    private static void MapSystemPackagesLegacyParity(RouteGroupBuilder group)
    {
        group.MapGet("/legacy/system-packages", async (
            [FromQuery] int? companyId,
            [FromQuery] string? status,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            ICorporateGovernanceService service,
            CancellationToken ct) =>
        {
            var cid = ResolveD0187CompanyId(companyId, companyIdHeader, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });

            var result = await service.ListSystemPackagesLegacyAsync(cid, status, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("Governance_ListSystemPackagesLegacy");

        group.MapPost("/legacy/system-packages", async (
            [FromBody] SaveSystemPackageLegacyRequest request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            ICorporateGovernanceService service,
            CancellationToken ct) =>
        {
            var cid = ResolveD0187CompanyId(companyId, companyIdHeader, request.CompanyId, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });

            var normalized = request with { CompanyId = cid };
            var result = await service.SaveSystemPackageLegacyAsync(normalized, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("Governance_SaveSystemPackageLegacy");

        group.MapPut("/legacy/system-packages/{id:int}", async (
            int id,
            [FromBody] SaveSystemPackageLegacyRequest request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            ICorporateGovernanceService service,
            CancellationToken ct) =>
        {
            var cid = ResolveD0187CompanyId(companyId, companyIdHeader, request.CompanyId, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });

            var normalized = request with { CompanyId = cid, Id = id };
            var result = await service.SaveSystemPackageLegacyAsync(normalized, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("Governance_UpdateSystemPackageLegacy");

        group.MapDelete("/legacy/system-packages/{id:int}", async (
            int id,
            [FromQuery] int? companyId,
            [FromQuery] string? user,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            ICorporateGovernanceService service,
            CancellationToken ct) =>
        {
            var cid = ResolveD0187CompanyId(companyId, companyIdHeader, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });

            var result = await service.DeleteSystemPackageLegacyAsync(cid, id, user ?? tenantContext.CurrentUser ?? "SYSTEM", ct);
            return result.IsSuccess ? Results.Ok(new { message = result.Value }) : Results.BadRequest(new { error = result.Error });
        }).WithName("Governance_DeleteSystemPackageLegacy");
    }

    private static int ResolveD0187CompanyId(
        int? queryCompanyId,
        int? headerCompanyId,
        int? bodyCompanyId,
        ITenantContext tenantContext)
    {
        if (queryCompanyId is > 0) return queryCompanyId.Value;
        if (headerCompanyId is > 0) return headerCompanyId.Value;
        if (bodyCompanyId is > 0) return bodyCompanyId.Value;
        return tenantContext.CurrentCompanyId > 0 ? tenantContext.CurrentCompanyId : 0;
    }
}
