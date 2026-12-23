using System.Threading;
using FluentValidation;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Dtos;
using Vortex.Application.Features.Workshop;
using Vortex.Application.Tenancy;
using Vortex.Common.Results;

namespace Vortex.Api.Endpoints.Workshop;

public static partial class WorkshopManagementEndpoints
{
    public static void MapD01126PneumaticAuditLegacyParity(RouteGroupBuilder group)
    {
        // 3. Pneumatic System Audit (brwauditoriasistemasneumaticos.aspx)
        group.MapGet("/pneumatic-systems/audits", async (
            [AsParameters] PneumaticSystemAuditFilterDto filter,
            IWorkshopService service,
            ITenantContext tenant,
            CancellationToken ct) =>
        {
            var companyId = tenant.CurrentCompanyId != 0 ? tenant.CurrentCompanyId : 1;
            var result = await service.ListPneumaticSystemAuditsLegacyAsync(companyId, filter, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result);
        })
        .WithName("Workshop_ListPneumaticSystemAuditsLegacy")
        .RequireAuthorization();

        group.MapPost("/pneumatic-systems/audits", async (
            [FromBody] CreatePneumaticSystemAuditRequest request,
            IValidator<CreatePneumaticSystemAuditRequest> validator,
            IWorkshopService service,
            ITenantContext tenant,
            CancellationToken ct) =>
        {
            var validation = await validator.ValidateAsync(request, ct);
            if (!validation.IsValid)
            {
                return Results.BadRequest(Result<PneumaticSystemAuditDto>.Failure(
                    string.Join("; ", validation.Errors.Select(e => e.ErrorMessage))));
            }

            var companyId = tenant.CurrentCompanyId != 0 ? tenant.CurrentCompanyId : 1;
            var result = await service.CreatePneumaticSystemAuditLegacyAsync(companyId, request, tenant.CurrentUser, ct);
            return result.IsSuccess
                ? Results.Created($"/api/v1/workshop/pneumatic-systems/audits/{result.Value.Id}", result.Value)
                : Results.BadRequest(result);
        })
        .WithName("Workshop_CreatePneumaticSystemAuditLegacy")
        .RequireAuthorization();

        group.MapGet("/pneumatic-systems/metrics", async (
            IWorkshopService service,
            ITenantContext tenant,
            CancellationToken ct) =>
        {
            var companyId = tenant.CurrentCompanyId != 0 ? tenant.CurrentCompanyId : 1;
            var result = await service.GetPneumaticSystemSummaryMetricsLegacyAsync(companyId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result);
        })
        .WithName("Workshop_GetPneumaticSystemMetricsLegacy")
        .RequireAuthorization();
    }
}
