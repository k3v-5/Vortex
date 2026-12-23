using System.Threading;
using FluentValidation;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Api.Extensions;
using Vortex.Application.Features.SystemAdministration.Dtos;
using Vortex.Application.Features.SystemAdministration.Services;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Security;

public static class SystemAdministrationEndpoints
{
    public static IEndpointRouteBuilder MapSystemAdministrationEndpoints(this IEndpointRouteBuilder app)
    {
        var g = app.MapGroup("/api/v1/system-administration")
            .WithTags("Gobernanza y Administración Central del Sistema");

        g.MapGet("/kpis", async ([FromHeader(Name = "X-Company-Id")] int? companyId, ITenantContext tenantContext, ISystemAdministrationService service, CancellationToken ct) =>
        {
            var (err, cid) = ResolveStrictCompany(companyId, tenantContext);
            if (err != null) return err;
            var result = await service.GetKpisAsync(cid, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("SystemAdministration_GetKpis");

        g.MapGet("/modules", async ([FromHeader(Name = "X-Company-Id")] int? companyId, ITenantContext tenantContext, ISystemAdministrationService service, CancellationToken ct) =>
        {
            var (err, cid) = ResolveStrictCompany(companyId, tenantContext);
            if (err != null) return err;
            var result = await service.GetModulesAsync(cid, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("SystemAdministration_GetModules");

        g.MapPost("/modules", async ([FromHeader(Name = "X-Company-Id")] int? companyId, [FromBody] CreateSystemModuleCommand command, IValidator<CreateSystemModuleCommand> validator, ITenantContext tenantContext, ISystemAdministrationService service, CancellationToken ct) =>
        {
            var (err, cid) = ResolveStrictCompany(companyId, tenantContext, command.CompanyId);
            if (err != null) return err;
            var adjusted = command with { CompanyId = cid };
            if (await EndpointTenantResolver.ValidateRequestAsync(validator, adjusted, ct) is { } verr) return verr;
            var result = await service.CreateModuleAsync(adjusted, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("SystemAdministration_CreateModule");

        g.MapGet("/security-profiles", async ([FromHeader(Name = "X-Company-Id")] int? companyId, ITenantContext tenantContext, ISystemAdministrationService service, CancellationToken ct) =>
        {
            var (err, cid) = ResolveStrictCompany(companyId, tenantContext);
            if (err != null) return err;
            var result = await service.GetSecurityProfilesAsync(cid, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("SystemAdministration_GetSecurityProfiles");

        g.MapPost("/security-profiles", async ([FromHeader(Name = "X-Company-Id")] int? companyId, [FromBody] CreateSecurityProfileCommand command, IValidator<CreateSecurityProfileCommand> validator, ITenantContext tenantContext, ISystemAdministrationService service, CancellationToken ct) =>
        {
            var (err, cid) = ResolveStrictCompany(companyId, tenantContext, command.CompanyId);
            if (err != null) return err;
            var adjusted = command with { CompanyId = cid };
            if (await EndpointTenantResolver.ValidateRequestAsync(validator, adjusted, ct) is { } verr) return verr;
            var result = await service.CreateSecurityProfileAsync(adjusted, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("SystemAdministration_CreateSecurityProfile");

        g.MapGet("/screen-ponderations", async ([FromHeader(Name = "X-Company-Id")] int? companyId, ITenantContext tenantContext, ISystemAdministrationService service, CancellationToken ct) =>
        {
            var (err, cid) = ResolveStrictCompany(companyId, tenantContext);
            if (err != null) return err;
            var result = await service.GetScreenPonderationsAsync(cid, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("SystemAdministration_GetScreenPonderations");

        g.MapPost("/screen-ponderations", async ([FromHeader(Name = "X-Company-Id")] int? companyId, [FromBody] CreateScreenPonderationCommand command, IValidator<CreateScreenPonderationCommand> validator, ITenantContext tenantContext, ISystemAdministrationService service, CancellationToken ct) =>
        {
            var (err, cid) = ResolveStrictCompany(companyId, tenantContext, command.CompanyId);
            if (err != null) return err;
            var adjusted = command with { CompanyId = cid };
            if (await EndpointTenantResolver.ValidateRequestAsync(validator, adjusted, ct) is { } verr) return verr;
            var result = await service.CreateScreenPonderationAsync(adjusted, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("SystemAdministration_CreateScreenPonderation");

        g.MapGet("/notices", async ([FromHeader(Name = "X-Company-Id")] int? companyId, ITenantContext tenantContext, ISystemAdministrationService service, CancellationToken ct) =>
        {
            var (err, cid) = ResolveStrictCompany(companyId, tenantContext);
            if (err != null) return err;
            var result = await service.GetActiveNoticesAsync(cid, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("SystemAdministration_GetNotices");

        g.MapPost("/notices", async ([FromHeader(Name = "X-Company-Id")] int? companyId, [FromBody] CreateBroadcastNoticeCommand command, IValidator<CreateBroadcastNoticeCommand> validator, ITenantContext tenantContext, ISystemAdministrationService service, CancellationToken ct) =>
        {
            var (err, cid) = ResolveStrictCompany(companyId, tenantContext, command.CompanyId);
            if (err != null) return err;
            var adjusted = command with { CompanyId = cid };
            if (await EndpointTenantResolver.ValidateRequestAsync(validator, adjusted, ct) is { } verr) return verr;
            var result = await service.CreateNoticeAsync(adjusted, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("SystemAdministration_CreateNotice");

        g.MapPost("/notices/{id:int}/acknowledge", async ([FromHeader(Name = "X-Company-Id")] int? companyId, int id, [FromQuery] string? username, ITenantContext tenantContext, ISystemAdministrationService service, CancellationToken ct) =>
        {
            var (err, cid) = ResolveStrictCompany(companyId, tenantContext);
            if (err != null) return err;
            var actor = EndpointTenantResolver.ResolveActor(username, tenantContext);
            var result = await service.AcknowledgeNoticeAsync(cid, id, actor, ct);
            return result.IsSuccess ? Results.Ok(new { success = true }) : Results.BadRequest(new { error = result.Error });
        }).WithName("SystemAdministration_AcknowledgeNotice");

        g.MapGet("/technical-documentation", async ([FromHeader(Name = "X-Company-Id")] int? companyId, ITenantContext tenantContext, ISystemAdministrationService service, CancellationToken ct) =>
        {
            var (err, cid) = ResolveStrictCompany(companyId, tenantContext);
            if (err != null) return err;
            var result = await service.GetTechnicalDocumentationAsync(cid, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("SystemAdministration_GetTechnicalDocumentation");

        g.MapPost("/technical-documentation", async ([FromHeader(Name = "X-Company-Id")] int? companyId, [FromBody] CreateTechnicalDocumentationCommand command, IValidator<CreateTechnicalDocumentationCommand> validator, ITenantContext tenantContext, ISystemAdministrationService service, CancellationToken ct) =>
        {
            var (err, cid) = ResolveStrictCompany(companyId, tenantContext, command.CompanyId);
            if (err != null) return err;
            var adjusted = command with { CompanyId = cid };
            if (await EndpointTenantResolver.ValidateRequestAsync(validator, adjusted, ct) is { } verr) return verr;
            var result = await service.CreateTechnicalDocumentationAsync(adjusted, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("SystemAdministration_CreateTechnicalDocumentation");

        g.MapGet("/page-visits", async ([FromHeader(Name = "X-Company-Id")] int? companyId, [FromQuery] int? limit, ITenantContext tenantContext, ISystemAdministrationService service, CancellationToken ct) =>
        {
            var (err, cid) = ResolveStrictCompany(companyId, tenantContext);
            if (err != null) return err;
            var result = await service.GetPageVisitLogsAsync(cid, limit ?? 100, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("SystemAdministration_GetPageVisits");

        g.MapPost("/page-visits", async ([FromHeader(Name = "X-Company-Id")] int? companyId, [FromBody] RecordPageVisitCommand command, IValidator<RecordPageVisitCommand> validator, ITenantContext tenantContext, ISystemAdministrationService service, CancellationToken ct) =>
        {
            var (err, cid) = ResolveStrictCompany(companyId, tenantContext, command.CompanyId);
            if (err != null) return err;
            var adjusted = command with { CompanyId = cid };
            if (await EndpointTenantResolver.ValidateRequestAsync(validator, adjusted, ct) is { } verr) return verr;
            var result = await service.CreatePageVisitAsync(adjusted, ct);
            return result.IsSuccess ? Results.Ok(new { success = true }) : Results.BadRequest(new { error = result.Error });
        }).WithName("SystemAdministration_RecordPageVisit");

        g.MapGet("/parameters", async ([FromHeader(Name = "X-Company-Id")] int? companyId, ITenantContext tenantContext, ISystemAdministrationService service, CancellationToken ct) =>
        {
            var (err, cid) = ResolveStrictCompany(companyId, tenantContext);
            if (err != null) return err;
            var result = await service.GetConfigurationParametersAsync(cid, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("SystemAdministration_GetParameters");

        g.MapPost("/parameters", async ([FromHeader(Name = "X-Company-Id")] int? companyId, [FromBody] UpdateConfigurationParameterCommand command, IValidator<UpdateConfigurationParameterCommand> validator, ITenantContext tenantContext, ISystemAdministrationService service, CancellationToken ct) =>
        {
            var (err, cid) = ResolveStrictCompany(companyId, tenantContext, command.CompanyId);
            if (err != null) return err;
            var adjusted = command with { CompanyId = cid };
            if (await EndpointTenantResolver.ValidateRequestAsync(validator, adjusted, ct) is { } verr) return verr;
            var result = await service.UpdateConfigurationParameterAsync(adjusted, ct);
            return result.IsSuccess ? Results.Ok(new { success = true }) : Results.BadRequest(new { error = result.Error });
        }).WithName("SystemAdministration_UpdateParameter");

        g.MapGet("/validation-rules", async ([FromHeader(Name = "X-Company-Id")] int? companyId, ITenantContext tenantContext, ISystemAdministrationService service, CancellationToken ct) =>
        {
            var (err, cid) = ResolveStrictCompany(companyId, tenantContext);
            if (err != null) return err;
            var result = await service.GetValidationRulesAsync(cid, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("SystemAdministration_GetValidationRules");

        g.MapPost("/validation-rules/toggle", async ([FromHeader(Name = "X-Company-Id")] int? companyId, [FromBody] ToggleValidationRuleCommand command, IValidator<ToggleValidationRuleCommand> validator, ITenantContext tenantContext, ISystemAdministrationService service, CancellationToken ct) =>
        {
            var (err, cid) = ResolveStrictCompany(companyId, tenantContext, command.CompanyId);
            if (err != null) return err;
            var adjusted = command with { CompanyId = cid };
            if (await EndpointTenantResolver.ValidateRequestAsync(validator, adjusted, ct) is { } verr) return verr;
            var result = await service.ToggleValidationRuleAsync(adjusted, ct);
            return result.IsSuccess ? Results.Ok(new { success = true }) : Results.BadRequest(new { error = result.Error });
        }).WithName("SystemAdministration_ToggleValidationRule");

        g.MapGet("/status-colors", async ([FromHeader(Name = "X-Company-Id")] int? companyId, ITenantContext tenantContext, ISystemAdministrationService service, CancellationToken ct) =>
        {
            var (err, cid) = ResolveStrictCompany(companyId, tenantContext);
            if (err != null) return err;
            var result = await service.GetStatusColorsAsync(cid, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("SystemAdministration_GetStatusColors");

        g.MapPost("/status-colors", async ([FromHeader(Name = "X-Company-Id")] int? companyId, [FromBody] CreateStatusColorCommand command, IValidator<CreateStatusColorCommand> validator, ITenantContext tenantContext, ISystemAdministrationService service, CancellationToken ct) =>
        {
            var (err, cid) = ResolveStrictCompany(companyId, tenantContext, command.CompanyId);
            if (err != null) return err;
            var adjusted = command with { CompanyId = cid };
            if (await EndpointTenantResolver.ValidateRequestAsync(validator, adjusted, ct) is { } verr) return verr;
            var result = await service.CreateStatusColorAsync(adjusted, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("SystemAdministration_CreateStatusColor");

        g.MapPost("/password-recovery", async ([FromHeader(Name = "X-Company-Id")] int? companyId, [FromBody] PasswordRecoveryRequestCommand command, IValidator<PasswordRecoveryRequestCommand> validator, ITenantContext tenantContext, ISystemAdministrationService service, CancellationToken ct) =>
        {
            var (err, cid) = ResolveStrictCompany(companyId, tenantContext, command.CompanyId);
            if (err != null) return err;
            var adjusted = command with { CompanyId = cid };
            if (await EndpointTenantResolver.ValidateRequestAsync(validator, adjusted, ct) is { } verr) return verr;
            var result = await service.RequestPasswordRecoveryAsync(adjusted, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("SystemAdministration_RequestPasswordRecovery");

        g.MapRbacAdministrationEndpoints();

        g.MapGet("/training-modules/universe", async ([FromHeader(Name = "X-Company-Id")] int? companyId, string? grandparentFilter, string? parentFilter, string? optionNameFilter, int? pageIndex, int? pageSize, int? trainingCourseId, ITenantContext tenantContext, ISystemAdministrationService service, CancellationToken ct) =>
        {
            var (err, cid) = ResolveStrictCompany(companyId, tenantContext);
            if (err != null) return err;
            var paged = await service.SearchTrainingModuleUniverseAsync(
                new ModuleHierarchySearchFilterRequest(cid, grandparentFilter, parentFilter, optionNameFilter, pageIndex ?? 1, pageSize ?? 20, trainingCourseId), ct);
            return Results.Ok(paged);
        }).WithName("SystemAdministration_SearchTrainingModuleUniverse");

        g.MapPost("/training-modules/attach", async ([FromHeader(Name = "X-Company-Id")] int? companyId, [FromBody] AttachTrainingModulesRequest request, IValidator<AttachTrainingModulesRequest> validator, ITenantContext tenantContext, ISystemAdministrationService service, CancellationToken ct) =>
        {
            var (err, cid) = ResolveStrictCompany(companyId, tenantContext, request.CompanyId);
            if (err != null) return err;
            var adjusted = request with { CompanyId = cid };
            if (await EndpointTenantResolver.ValidateRequestAsync(validator, adjusted, ct) is { } verr) return verr;
            var result = await service.AttachModulesToTrainingAsync(adjusted, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("SystemAdministration_AttachTrainingModules");

        g.MapGet("/training-modules/{trainingCourseId:int}", async (int trainingCourseId, [FromHeader(Name = "X-Company-Id")] int? companyId, ITenantContext tenantContext, ISystemAdministrationService service, CancellationToken ct) =>
        {
            var (err, cid) = ResolveStrictCompany(companyId, tenantContext);
            if (err != null) return err;
            var result = await service.GetTrainingCourseModulesAsync(cid, trainingCourseId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("SystemAdministration_GetTrainingCourseModules");

        SystemAdministrationEndpointsModuleDocumentationParity.MapModuleDocumentationParity(g);
        SystemAdministrationEndpointsStatusColorsParity.MapStatusColorsParity(g);
        SystemAdministrationEndpointsD0189ProfilesLegacyParity.MapD0189ProfilesLegacyParity(g);
        SystemAdministrationEndpointsD0190UserPermissionsLegacyParity.MapD0190UserPermissionsLegacyParity(g);
        SystemAdministrationEndpointsD0190PonderationLegacyParity.MapD0190PonderationLegacyParity(g);
        SystemAdministrationEndpointsD01113UsersLegacyParity.Map(g);
        SystemAdministrationEndpointsD01113UserDetailsLegacyParity.Map(g);
        SystemAdministrationEndpointsD01115ValidacionesLegacyParity.Map(g);
        SystemAdministrationEndpointsD01116AboutUpdatesParity.Map(g);

        return app;
    }

    private static (IResult? Error, int CompanyId) ResolveStrictCompany(int? headerCompanyId, ITenantContext ctx, int? bodyCompanyId = null)
    {
        var resolved = EndpointTenantResolver.ResolveStrictCompanyId(null, headerCompanyId, bodyCompanyId, ctx);
        if (resolved <= 0)
            return (Results.Json(new { error = "Missing or conflicting tenant company context.", errorCode = "AUTH-403" }, statusCode: StatusCodes.Status403Forbidden), 0);
        return (null, resolved);
    }
}
