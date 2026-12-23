using System;
using System.Threading;
using FluentValidation;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Api.Extensions;
using Vortex.Application.Features.IndustrialMachineryWeighing.Dtos;
using Vortex.Application.Features.IndustrialMachineryWeighing.Services;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Operations;

public static partial class IndustrialMachineryEndpoints
{
    private static void MapWave02MachineryTrackingLegacyParity(RouteGroupBuilder group)
    {
        group.MapGet("/legacy/machinery-tracking-report", async (
            [FromQuery] string? orderFolio,
            [FromQuery] string? unitCode,
            [FromQuery] DateTime? startDateUtc,
            [FromQuery] DateTime? endDateUtc,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IIndustrialMachineryWeighingService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            var res = await service.QueryMachineryTrackingReportWave02Async(cid, orderFolio, unitCode, startDateUtc, endDateUtc, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("IndustrialMachinery_TrackingReportWave02");

        group.MapPost("/legacy/machinery-tracking-report/day-task", async (
            [FromBody] SaveMachineryDayTaskWave02Request request,
            [FromQuery] int? companyId,
            [FromQuery] string? user,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            IValidator<SaveMachineryDayTaskWave02Request> validator,
            ITenantContext tenantContext,
            IIndustrialMachineryWeighingService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            var actor = EndpointTenantResolver.ResolveActor(user ?? request.PerformedBy, tenantContext);
            var normalized = request with { PerformedBy = actor };
            var validationError = await EndpointTenantResolver.ValidateRequestAsync(validator, normalized, ct);
            if (validationError is not null) return validationError;
            var res = await service.SaveMachineryDayTaskWave02Async(cid, normalized, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("IndustrialMachinery_SaveDayTaskWave02");

        group.MapDelete("/legacy/machinery-tracking-report/day-task/{taskId:int}", async (
            int taskId,
            [FromQuery] int? companyId,
            [FromQuery] string? user,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IIndustrialMachineryWeighingService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            var actor = EndpointTenantResolver.ResolveActor(user, tenantContext);
            var res = await service.DeleteMachineryDayTaskWave02Async(cid, taskId, actor, ct);
            return res.IsSuccess ? Results.Ok(new { message = res.Value }) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("IndustrialMachinery_DeleteDayTaskWave02");

        group.MapPost("/legacy/machinery-tracking-report/operational-close", async (
            [FromBody] MachineryOperationalCloseWave02Request request,
            [FromQuery] int? companyId,
            [FromQuery] string? user,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            IValidator<MachineryOperationalCloseWave02Request> validator,
            ITenantContext tenantContext,
            IIndustrialMachineryWeighingService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            var actor = EndpointTenantResolver.ResolveActor(user ?? request.PerformedBy, tenantContext);
            var normalized = request with { PerformedBy = actor };
            var validationError = await EndpointTenantResolver.ValidateRequestAsync(validator, normalized, ct);
            if (validationError is not null) return validationError;
            var res = await service.CloseMachineryOrderOperationallyWave02Async(cid, normalized, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("IndustrialMachinery_OperationalCloseWave02");

        group.MapPost("/legacy/machinery-tracking-report/reopen", async (
            [FromBody] ReopenMachineryOrderWave02Request request,
            [FromQuery] int? companyId,
            [FromQuery] string? user,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            IValidator<ReopenMachineryOrderWave02Request> validator,
            ITenantContext tenantContext,
            IIndustrialMachineryWeighingService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            var actor = EndpointTenantResolver.ResolveActor(user ?? request.PerformedBy, tenantContext);
            var normalized = request with { PerformedBy = actor };
            var validationError = await EndpointTenantResolver.ValidateRequestAsync(validator, normalized, ct);
            if (validationError is not null) return validationError;
            var res = await service.ReopenMachineryOrderWave02Async(cid, normalized, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("IndustrialMachinery_ReopenOrderWave02");
    }
}
