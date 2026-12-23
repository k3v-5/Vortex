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

public static class EmployeeUniformsEndpointsD01112SizeConfigParity
{
    public static void MapSizeConfigParity(RouteGroupBuilder uniformGroup)
    {
        uniformGroup.MapGet("/tallas-config/sizes", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IEmployeeUniformService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, companyIdHeader, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "La empresa es requerida." });
            var res = await service.GetUniformSizeConfigCatalogLegacyAsync(cid, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).WithName("Uniform_D01112_GetSizeConfigCatalog");

        uniformGroup.MapPost("/tallas-config/sizes", async (
            [FromBody] SaveUniformSizeConfigurationRequest request,
            [FromQuery] int? companyId,
            [FromQuery] string? user,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IValidator<SaveUniformSizeConfigurationRequest> validator,
            IEmployeeUniformService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, companyIdHeader, request.CompanyId, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "La empresa es requerida." });
            var actor = EndpointTenantResolver.ResolveActor(user ?? request.User, tenantContext);
            var normalized = request with { CompanyId = cid, User = actor };
            var validationError = await EndpointTenantResolver.ValidateRequestAsync(validator, normalized, ct);
            if (validationError is not null) return validationError;
            var res = await service.SaveUniformSizeConfigCatalogLegacyAsync(normalized, actor, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).WithName("Uniform_D01112_SaveSizeConfig");

        uniformGroup.MapDelete("/tallas-config/sizes/{id:int}", async (
            int id,
            [FromQuery] int? companyId,
            [FromQuery] string? user,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IEmployeeUniformService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, companyIdHeader, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "La empresa es requerida." });
            var actor = EndpointTenantResolver.ResolveActor(user, tenantContext);
            var res = await service.DeleteUniformSizeConfigCatalogLegacyAsync(cid, id, actor, ct);
            return res.IsSuccess ? Results.Ok(new { message = res.Value }) : EndpointTenantResolver.MapFailure(res);
        }).WithName("Uniform_D01112_DeleteSizeConfig");

        uniformGroup.MapPost("/tallas-config/profiles", async (
            [FromBody] SaveEmployeeUniformProfileRequest request,
            [FromQuery] int? companyId,
            [FromQuery] string? user,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IEmployeeUniformService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, companyIdHeader, request.CompanyId, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "La empresa es requerida." });
            var actor = EndpointTenantResolver.ResolveActor(user, tenantContext);
            var res = await service.SaveUniformProfileConfigLegacyAsync(request with { CompanyId = cid }, actor, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).WithName("Uniform_D01112_SaveProfileConfig");

        uniformGroup.MapDelete("/tallas-config/profiles/employee/{employeeId:int}", async (
            int employeeId,
            [FromQuery] int? companyId,
            [FromQuery] string? user,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IEmployeeUniformService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, companyIdHeader, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "La empresa es requerida." });
            var actor = EndpointTenantResolver.ResolveActor(user, tenantContext);
            var res = await service.DeleteUniformProfileConfigLegacyAsync(cid, employeeId, actor, ct);
            return res.IsSuccess ? Results.Ok(new { message = res.Value }) : EndpointTenantResolver.MapFailure(res);
        }).WithName("Uniform_D01112_DeleteProfileConfig");
    }
}
