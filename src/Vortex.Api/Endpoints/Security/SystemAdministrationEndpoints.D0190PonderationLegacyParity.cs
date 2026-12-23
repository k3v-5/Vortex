using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Dtos;
using Vortex.Application.Features.SystemAdministration.Services;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Security;

internal static class SystemAdministrationEndpointsD0190PonderationLegacyParity
{
    internal static void MapD0190PonderationLegacyParity(RouteGroupBuilder group)
    {
        group.MapGet("/legacy/ponderations/classifications", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            ISystemAdministrationService service,
            CancellationToken ct) =>
        {
            int cid = ResolveStrictCompanyId(companyId, companyIdHeader, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var result = await service.GetPonderationClassificationsLegacyAsync(cid, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("SystemAdministration_GetLegacyPonderationClassifications");

        group.MapPost("/legacy/ponderations/classifications", async (
            [FromBody] SaveScreenPonderationClassificationRequest request,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            ISystemAdministrationService service,
            CancellationToken ct) =>
        {
            int cid = ResolveStrictCompanyId(request.CompanyId > 0 ? request.CompanyId : null, companyIdHeader, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var req = request with { CompanyId = cid, User = tenantContext.CurrentUser ?? request.User };
            var result = await service.SavePonderationClassificationLegacyAsync(req, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("SystemAdministration_SaveLegacyPonderationClassification");

        group.MapGet("/legacy/ponderations", async (
            [FromQuery] int? companyId,
            [FromQuery] string? grandparent,
            [FromQuery] string? parent,
            [FromQuery] string? option,
            [FromQuery] int? pageIndex,
            [FromQuery] int? pageSize,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            ISystemAdministrationService service,
            CancellationToken ct) =>
        {
            int cid = ResolveStrictCompanyId(companyId, companyIdHeader, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var req = new SearchScreenPonderationsLegacyRequest(cid, grandparent, parent, option, pageIndex ?? 1, pageSize ?? 100);
            var result = await service.SearchScreenPonderationsLegacyAsync(req, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("SystemAdministration_SearchLegacyPonderations");

        group.MapPost("/legacy/ponderations/row", async (
            [FromBody] SaveScreenPonderationRowLegacyRequest request,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            ISystemAdministrationService service,
            CancellationToken ct) =>
        {
            int cid = ResolveStrictCompanyId(request.CompanyId > 0 ? request.CompanyId : null, companyIdHeader, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var req = request with { CompanyId = cid, User = tenantContext.CurrentUser ?? request.User };
            var result = await service.SaveScreenPonderationRowLegacyAsync(req, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("SystemAdministration_SaveLegacyPonderationRow");

        group.MapPost("/legacy/ponderations/batch", async (
            [FromBody] SaveScreenPonderationsBatchLegacyRequest request,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            ISystemAdministrationService service,
            CancellationToken ct) =>
        {
            int cid = ResolveStrictCompanyId(request.CompanyId > 0 ? request.CompanyId : null, companyIdHeader, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var req = request with { CompanyId = cid, User = tenantContext.CurrentUser ?? request.User };
            var result = await service.SaveScreenPonderationsBatchLegacyAsync(req, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("SystemAdministration_SaveLegacyPonderationsBatch");

        group.MapPost("/legacy/ponderations/massive", async (
            [FromBody] SaveScreenPonderationsMassiveLegacyRequest request,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            ISystemAdministrationService service,
            CancellationToken ct) =>
        {
            int cid = ResolveStrictCompanyId(request.CompanyId > 0 ? request.CompanyId : null, companyIdHeader, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var req = request with { CompanyId = cid, User = tenantContext.CurrentUser ?? request.User };
            var result = await service.SaveScreenPonderationsMassiveLegacyAsync(req, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("SystemAdministration_SaveLegacyPonderationsMassive");
    }

    private static int ResolveStrictCompanyId(int? companyId, int? companyIdHeader, ITenantContext tenantContext) =>
        companyId ?? companyIdHeader ?? tenantContext.CurrentCompanyId;
}
