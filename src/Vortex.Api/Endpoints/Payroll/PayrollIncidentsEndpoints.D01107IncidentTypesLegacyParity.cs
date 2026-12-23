using System.Threading;
using FluentValidation;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Api.Extensions;
using Vortex.Application.Dtos;
using Vortex.Application.Interfaces;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Payroll;

public static partial class PayrollIncidentsEndpoints
{
    private static void MapD01107IncidentTypesLegacyParity(RouteGroupBuilder payrollIncidentsGroup)
    {
        payrollIncidentsGroup.MapGet("/incident-types/legacy/rule-status", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IPayrollIncidentsService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, companyIdHeader, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var result = await service.GetIncidentTypeReturnRuleStatusLegacyAsync(cid, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : EndpointTenantResolver.MapFailure(result);
        }).WithName("PayrollIncidents_GetIncidentTypeReturnRuleStatusLegacy");

        payrollIncidentsGroup.MapGet("/incident-types/legacy", async (
            [FromQuery] string? filtro,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IPayrollIncidentsService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, companyIdHeader, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var result = await service.ListIncidentTypesLegacyAsync(cid, filtro, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : EndpointTenantResolver.MapFailure(result);
        }).WithName("PayrollIncidents_ListIncidentTypesLegacy");

        payrollIncidentsGroup.MapGet("/incident-types/legacy/{id:int}", async (
            int id,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IPayrollIncidentsService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, companyIdHeader, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var result = await service.GetIncidentTypeByIdLegacyAsync(cid, id, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : EndpointTenantResolver.MapFailure(result);
        }).WithName("PayrollIncidents_GetIncidentTypeByIdLegacy");

        payrollIncidentsGroup.MapPost("/incident-types/legacy", async (
            [FromBody] SavePayrollIncidentTypeLegacyRequest request,
            [FromQuery] int? companyId,
            [FromQuery] string? user,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            IValidator<SavePayrollIncidentTypeLegacyRequest> validator,
            ITenantContext tenantContext,
            IPayrollIncidentsService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, companyIdHeader, request.CompanyId, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var actor = EndpointTenantResolver.ResolveActor(user ?? request.User, tenantContext);
            var normalized = request with { CompanyId = cid, User = actor };
            var validationError = await EndpointTenantResolver.ValidateRequestAsync(validator, normalized, ct);
            if (validationError is not null) return validationError;
            var result = await service.SaveIncidentTypeLegacyAsync(cid, normalized, actor, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : EndpointTenantResolver.MapFailure(result);
        }).WithName("PayrollIncidents_SaveIncidentTypeLegacy");

        payrollIncidentsGroup.MapDelete("/incident-types/legacy/{id:int}", async (
            int id,
            [FromQuery] int? companyId,
            [FromQuery] string? user,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IPayrollIncidentsService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, companyIdHeader, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var actor = EndpointTenantResolver.ResolveActor(user, tenantContext);
            var result = await service.DeleteIncidentTypeLegacyAsync(cid, id, actor, ct);
            return result.IsSuccess ? Results.Ok(new { message = result.Value }) : EndpointTenantResolver.MapFailure(result);
        }).WithName("PayrollIncidents_DeleteIncidentTypeLegacy");
    }
}
