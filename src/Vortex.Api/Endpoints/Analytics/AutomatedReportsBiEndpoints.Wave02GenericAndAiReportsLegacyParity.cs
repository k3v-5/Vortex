using System.Threading;
using FluentValidation;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Api.Extensions;
using Vortex.Application.Features.AutomatedReportsBi.Dtos;
using Vortex.Application.Features.AutomatedReportsBi.Services;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Analytics;

public static partial class AutomatedReportsBiEndpoints
{
    private static void MapWave02GenericAndAiReportsLegacyParity(RouteGroupBuilder group)
    {
        group.MapGet("/legacy/generic-reports-runner/config", async (
            [FromQuery] int? reportId,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IAutomatedReportsBiService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            var res = await service.GetGenericReportRunnerConfigWave02Async(cid, reportId ?? 0, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("AutomatedReportsBi_GenericRunnerConfigWave02");

        group.MapPost("/legacy/generic-reports-runner/execute-and-chart", async (
            [FromBody] ExecuteGenericReportChartWave02Request request,
            [FromQuery] int? companyId,
            [FromQuery] string? user,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            IValidator<ExecuteGenericReportChartWave02Request> validator,
            ITenantContext tenantContext,
            IAutomatedReportsBiService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            var actor = EndpointTenantResolver.ResolveActor(user ?? request.PerformedBy, tenantContext);
            var normalized = request with { PerformedBy = actor };
            var validationError = await EndpointTenantResolver.ValidateRequestAsync(validator, normalized, ct);
            if (validationError is not null) return validationError;
            var res = await service.ExecuteGenericReportAndChartWave02Async(cid, normalized, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("AutomatedReportsBi_GenericRunnerExecuteWave02");

        group.MapPost("/legacy/ai-reports/query", async (
            [FromBody] ExecuteAiReportQueryWave02Request request,
            [FromQuery] int? companyId,
            [FromQuery] string? user,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            IValidator<ExecuteAiReportQueryWave02Request> validator,
            ITenantContext tenantContext,
            IAutomatedReportsBiService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            var actor = EndpointTenantResolver.ResolveActor(user ?? request.PerformedBy, tenantContext);
            var normalized = request with { PerformedBy = actor };
            var validationError = await EndpointTenantResolver.ValidateRequestAsync(validator, normalized, ct);
            if (validationError is not null) return validationError;
            var res = await service.ExecuteAiReportQueryWave02Async(cid, normalized, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("AutomatedReportsBi_AiReportQueryWave02");
    }
}
