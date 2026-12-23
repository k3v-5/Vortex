using System.Linq;
using System.Threading;
using FluentValidation;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Features.ServiceDesk.Dtos;
using Vortex.Application.Features.ServiceDesk.Services;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Operations;

public static partial class ServiceDeskEndpoints
{
    private static void MapModuleClassificationsLegacyParity(RouteGroupBuilder serviceDeskGroup)
    {
        serviceDeskGroup.MapGet("/module-classifications/paged", async (
            [FromQuery] int? companyId,
            [FromQuery] int pageIndex,
            [FromQuery] int pageSize,
            [FromQuery] int? id,
            [FromQuery] string? moduleCode,
            [FromQuery] string? description,
            ITenantContext tenantContext,
            IServiceDeskService service,
            CancellationToken ct) =>
        {
            var resolvedCompanyId = companyId ?? (tenantContext.CurrentCompanyId > 0 ? tenantContext.CurrentCompanyId : 1);
            var result = await service.GetModuleClassificationsPagedAsync(
                resolvedCompanyId,
                pageIndex,
                pageSize <= 0 ? 10 : pageSize,
                id,
                moduleCode,
                description,
                ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("ServiceDesk_GetModuleClassificationsPaged");

        serviceDeskGroup.MapPost("/module-classifications/legacy-save", async (
            [FromQuery] int? companyId,
            [FromBody] SaveLegacyModuleClassificationRequest request,
            IValidator<SaveLegacyModuleClassificationRequest> validator,
            ITenantContext tenantContext,
            IServiceDeskService service,
            CancellationToken ct) =>
        {
            var validation = await validator.ValidateAsync(request, ct);
            if (!validation.IsValid)
                return Results.BadRequest(new { errors = validation.Errors.Select(e => e.ErrorMessage) });

            var resolvedCompanyId = companyId ?? (tenantContext.CurrentCompanyId > 0 ? tenantContext.CurrentCompanyId : 1);
            var user = tenantContext.CurrentUser ?? request.User ?? "SYSTEM";
            var result = await service.SaveLegacyModuleClassificationAsync(resolvedCompanyId, request, user, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("ServiceDesk_SaveLegacyModuleClassification");

        serviceDeskGroup.MapDelete("/module-classifications/{id:int}/legacy-delete", async (
            int id,
            [FromQuery] int? companyId,
            ITenantContext tenantContext,
            IServiceDeskService service,
            CancellationToken ct) =>
        {
            var resolvedCompanyId = companyId ?? (tenantContext.CurrentCompanyId > 0 ? tenantContext.CurrentCompanyId : 1);
            var result = await service.DeleteLegacyModuleClassificationAsync(
                resolvedCompanyId,
                id,
                tenantContext.CurrentUser ?? "SYSTEM",
                ct);
            return result.IsSuccess ? Results.Ok(new { message = result.Value }) : Results.BadRequest(new { error = result.Error });
        }).WithName("ServiceDesk_DeleteLegacyModuleClassification");
    }
}
