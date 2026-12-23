using System.Threading;
using System.Threading.Tasks;
using FluentValidation;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Api.Extensions;
using Vortex.Application.Dtos;
using Vortex.Application.Features.AutomatedReportsBi.Services;
using Vortex.Application.Tenancy;
using Vortex.Common.Results;

namespace Vortex.Api.Endpoints.Analytics;

public static partial class AutomatedReportsBiEndpoints
{
    private static void MapD01121GraphicGroupsLegacyParity(RouteGroupBuilder group)
    {
        group.MapGet("/legacy/graphic-groups", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IAutomatedReportsBiService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });

            var res = await service.ListGraphicGroupsAdminLegacyAsync(cid, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("AutomatedReportsBi_D01121_ListGraphicGroups");

        group.MapGet("/legacy/graphic-groups/{id:int}", async (
            int id,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IAutomatedReportsBiService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });

            var res = await service.GetGraphicGroupAdminByIdLegacyAsync(cid, id, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("AutomatedReportsBi_D01121_GetGraphicGroupById");

        group.MapPost("/legacy/graphic-groups", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            [FromBody] SaveGraphicGroupAdminRequest request,
            IValidator<SaveGraphicGroupAdminRequest> validator,
            ITenantContext tenantContext,
            IAutomatedReportsBiService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, request.CompanyId, tenantContext);
            var normalized = request with { CompanyId = cid };
            var validationError = await EndpointTenantResolver.ValidateRequestAsync(validator, normalized, ct);
            if (validationError is not null) return validationError;

            var actor = EndpointTenantResolver.ResolveActor(request.User, tenantContext);
            var res = await service.SaveGraphicGroupAdminLegacyAsync(cid, normalized, actor, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("AutomatedReportsBi_D01121_SaveGraphicGroup");

        group.MapDelete("/legacy/graphic-groups/{id:int}", async (
            int id,
            [FromQuery] int? companyId,
            [FromQuery] string? user,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IAutomatedReportsBiService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });

            var actor = EndpointTenantResolver.ResolveActor(user, tenantContext);
            var res = await service.DeleteGraphicGroupAdminLegacyAsync(cid, id, actor, ct);
            return res.IsSuccess ? Results.Ok(new { message = res.Value }) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("AutomatedReportsBi_D01121_DeleteGraphicGroup");

        group.MapGet("/legacy/graphic-groups/{groupId:int}/charts", async (
            int groupId,
            [FromQuery] int? companyId,
            [FromQuery] string? universeFilter,
            [FromQuery] string? assignedFilter,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IAutomatedReportsBiService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });

            var res = await service.GetGraphicGroupChartsDualListLegacyAsync(cid, groupId, universeFilter, assignedFilter, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("AutomatedReportsBi_D01121_GetGraphicGroupCharts");

        group.MapPost("/legacy/graphic-groups/charts/assign", (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            [FromBody] BatchGraphicGroupAssignmentRequest request,
            IValidator<BatchGraphicGroupAssignmentRequest> validator,
            ITenantContext tenantContext,
            IAutomatedReportsBiService service,
            CancellationToken ct) =>
            ExecuteGraphicGroupBatchAsync(companyId, headerCompanyId, request, validator, tenantContext,
                (cid, req, actor, token) => service.AssignChartsToGraphicGroupLegacyAsync(cid, req, assignAll: false, actor, token), ct))
            .RequireAuthorization().WithName("AutomatedReportsBi_D01121_AssignCharts");

        group.MapPost("/legacy/graphic-groups/charts/assign-all", (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            [FromBody] BatchGraphicGroupAssignmentRequest request,
            IValidator<BatchGraphicGroupAssignmentRequest> validator,
            ITenantContext tenantContext,
            IAutomatedReportsBiService service,
            CancellationToken ct) =>
            ExecuteGraphicGroupBatchAsync(companyId, headerCompanyId, request, validator, tenantContext,
                (cid, req, actor, token) => service.AssignChartsToGraphicGroupLegacyAsync(cid, req, assignAll: true, actor, token), ct))
            .RequireAuthorization().WithName("AutomatedReportsBi_D01121_AssignAllCharts");

        group.MapPost("/legacy/graphic-groups/charts/remove", (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            [FromBody] BatchGraphicGroupAssignmentRequest request,
            IValidator<BatchGraphicGroupAssignmentRequest> validator,
            ITenantContext tenantContext,
            IAutomatedReportsBiService service,
            CancellationToken ct) =>
            ExecuteGraphicGroupBatchAsync(companyId, headerCompanyId, request, validator, tenantContext,
                (cid, req, actor, token) => service.RemoveChartsFromGraphicGroupLegacyAsync(cid, req, removeAll: false, actor, token), ct))
            .RequireAuthorization().WithName("AutomatedReportsBi_D01121_RemoveCharts");

        group.MapPost("/legacy/graphic-groups/charts/remove-all", (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            [FromBody] BatchGraphicGroupAssignmentRequest request,
            IValidator<BatchGraphicGroupAssignmentRequest> validator,
            ITenantContext tenantContext,
            IAutomatedReportsBiService service,
            CancellationToken ct) =>
            ExecuteGraphicGroupBatchAsync(companyId, headerCompanyId, request, validator, tenantContext,
                (cid, req, actor, token) => service.RemoveChartsFromGraphicGroupLegacyAsync(cid, req, removeAll: true, actor, token), ct))
            .RequireAuthorization().WithName("AutomatedReportsBi_D01121_RemoveAllCharts");
    }

    private static async Task<IResult> ExecuteGraphicGroupBatchAsync(
        int? companyId,
        int? headerCompanyId,
        BatchGraphicGroupAssignmentRequest request,
        IValidator<BatchGraphicGroupAssignmentRequest> validator,
        ITenantContext tenantContext,
        System.Func<int, BatchGraphicGroupAssignmentRequest, string, CancellationToken, Task<Result<BatchGraphicGroupAssignmentResponseDto>>> action,
        CancellationToken ct)
    {
        var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, request.CompanyId, tenantContext);
        var normalized = request with { CompanyId = cid };
        var validationError = await EndpointTenantResolver.ValidateRequestAsync(validator, normalized, ct);
        if (validationError is not null) return validationError;

        var actor = EndpointTenantResolver.ResolveActor(request.User, tenantContext);
        var res = await action(cid, normalized, actor, ct);
        return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
    }
}
