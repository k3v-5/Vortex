using System.Threading;
using FluentValidation;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Api.Extensions;
using Vortex.Application.Dtos;
using Vortex.Application.Features.SystemAdministration.Services;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Security;

internal static class SystemAdministrationEndpointsD01115ValidacionesLegacyParity
{
    internal static void Map(RouteGroupBuilder group)
    {
        group.MapGet("/legacy/validations/panel", async (
            [FromQuery] int? companyId,
            [FromQuery] bool? isAdminMode,
            [FromQuery] string? areaFilter,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            ISystemAdministrationService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });

            var res = await service.GetActiveValidationsPanelLegacyAsync(cid, isAdminMode ?? false, areaFilter, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).WithName("SystemAdministration_D01115_GetValidationsPanel");

        group.MapPost("/legacy/validations/batch-status", async (
            [FromBody] SaveValidationRuleBatchStatusLegacyRequest request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IValidator<SaveValidationRuleBatchStatusLegacyRequest> validator,
            ISystemAdministrationService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, request.CompanyId, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });

            var clean = request with { CompanyId = cid, ActorUser = EndpointTenantResolver.ResolveActor(request.ActorUser, tenantContext) };
            var validationError = await EndpointTenantResolver.ValidateRequestAsync(validator, clean, ct);
            if (validationError is not null) return validationError;

            var res = await service.SaveValidationRuleBatchStatusLegacyAsync(clean, ct);
            return res.IsSuccess ? Results.Ok(new { updatedCount = res.Value }) : EndpointTenantResolver.MapFailure(res);
        }).WithName("SystemAdministration_D01115_SaveBatchStatus");

        group.MapPost("/legacy/validations/parameter-value", async (
            [FromBody] UpdateCompanyParameterRuleValueLegacyRequest request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IValidator<UpdateCompanyParameterRuleValueLegacyRequest> validator,
            ISystemAdministrationService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, request.CompanyId, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });

            var clean = request with { CompanyId = cid, ActorUser = EndpointTenantResolver.ResolveActor(request.ActorUser, tenantContext) };
            var validationError = await EndpointTenantResolver.ValidateRequestAsync(validator, clean, ct);
            if (validationError is not null) return validationError;

            var res = await service.UpdateCompanyParameterRuleValueLegacyAsync(clean, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).WithName("SystemAdministration_D01115_UpdateParameterValue");

        group.MapPost("/legacy/validations/company-flag", async (
            [FromBody] ToggleCompanyConfigFlagLegacyRequest request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            ISystemAdministrationService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, request.CompanyId, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });

            var clean = request with { CompanyId = cid, ActorUser = EndpointTenantResolver.ResolveActor(request.ActorUser, tenantContext) };
            var res = await service.ToggleCompanyConfigFlagLegacyAsync(clean, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).WithName("SystemAdministration_D01115_ToggleCompanyFlag");

        group.MapPost("/legacy/validations/custom-screen", async (
            [FromBody] UpdateCustomScreenValidationLegacyRequest request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            ISystemAdministrationService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, request.CompanyId, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });

            var clean = request with { CompanyId = cid, ActorUser = EndpointTenantResolver.ResolveActor(request.ActorUser, tenantContext) };
            var res = await service.UpdateCustomScreenValidationLegacyAsync(clean, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).WithName("SystemAdministration_D01115_UpdateCustomScreen");

        group.MapPost("/legacy/validations/user-override", async (
            [FromBody] SetUserValidationOverrideLegacyRequest request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            ISystemAdministrationService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, request.CompanyId, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });

            var clean = request with { CompanyId = cid, ActorUser = EndpointTenantResolver.ResolveActor(request.ActorUser, tenantContext) };
            var res = await service.SetUserValidationOverrideLegacyAsync(clean, ct);
            return res.IsSuccess ? Results.Ok(new { isEnabled = res.Value }) : EndpointTenantResolver.MapFailure(res);
        }).WithName("SystemAdministration_D01115_SetUserOverride");

        group.MapPost("/legacy/validations/evaluate", async (
            [FromBody] EvaluateValidationRuleLegacyRequest request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            ISystemAdministrationService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, request.CompanyId, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });

            var res = await service.EvaluateValidationRuleLegacyAsync(request with { CompanyId = cid }, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).WithName("SystemAdministration_D01115_EvaluateRule");
    }
}
