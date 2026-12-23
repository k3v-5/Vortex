using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Dtos;
using Vortex.Application.Interfaces;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Payroll;

public static partial class PayrollIncidentsEndpoints
{
    private static void MapUsaAndAguinaldoPtuLegacyParity(RouteGroupBuilder group)
    {
        group.MapPost("/legacy/usa-layout/upload", async (
            [FromBody] UploadPayrollUsaLayoutLegacyRequest request,
            int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IPayrollIncidentsService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictIncidentsCompanyId(request.CompanyId, companyId, companyIdHeader, tenantContext);
            if (cid <= 0)
                return Results.BadRequest(new { error = "Empresa requerida." });

            var actor = ResolveLegacyActor(request.User, tenantContext);
            var result = await service.UploadPayrollUsaLayoutLegacyAsync(
                request with { CompanyId = cid, User = actor }, ct);
            return ToLegacyIncidentsResult(result);
        }).WithName("PayrollIncidents_Legacy_UsaLayout_Upload");

        group.MapGet("/legacy/usa-layout", async (
            string? user,
            int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IPayrollIncidentsService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictIncidentsCompanyId(0, companyId, companyIdHeader, tenantContext);
            if (cid <= 0)
                return Results.BadRequest(new { error = "Empresa requerida." });

            var result = await service.ListPayrollUsaLayoutHeadersLegacyAsync(cid, user, ct);
            return ToLegacyIncidentsResult(result);
        }).WithName("PayrollIncidents_Legacy_UsaLayout_List");

        group.MapGet("/legacy/aguinaldo-ptu-incidences", async (
            int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IPayrollIncidentsService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictIncidentsCompanyId(0, companyId, companyIdHeader, tenantContext);
            if (cid <= 0)
                return Results.BadRequest(new { error = "Empresa requerida." });

            var result = await service.ListAguinaldoPtuIncidencesLegacyAsync(cid, ct);
            return ToLegacyIncidentsResult(result);
        }).WithName("PayrollIncidents_Legacy_AguinaldoPtuIncidences_List");

        group.MapPost("/legacy/aguinaldo-ptu-incidences/{id:int}/toggle", async (
            int id,
            string targetFlag,
            bool enabled,
            string? user,
            int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IPayrollIncidentsService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictIncidentsCompanyId(0, companyId, companyIdHeader, tenantContext);
            if (cid <= 0)
                return Results.BadRequest(new { error = "Empresa requerida." });

            var actor = ResolveLegacyActor(user, tenantContext);
            var result = await service.ToggleAguinaldoPtuIncidenceFlagLegacyAsync(
                cid, id, targetFlag, enabled, actor, ct);
            return ToLegacyIncidentsResult(result);
        }).WithName("PayrollIncidents_Legacy_AguinaldoPtuIncidences_Toggle");
    }
}
