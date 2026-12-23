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

namespace Vortex.Api.Endpoints.Operations;

public static partial class YardOperationsEndpoints
{
    private static void MapWave03TrackingAndServicesLegacyParity(RouteGroupBuilder group)
    {
        group.MapGet("/legacy/yard-movements-tracking", async (
            [FromQuery] string? status,
            [FromQuery] string? trailerSearch,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IYardOperationsService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            var res = await service.QueryYardMovementsTrackingWave03Async(cid, status, trailerSearch, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("YardOperations_YardMovementsTrackingWave03");

        group.MapPost("/legacy/yard-movements-tracking/{recordId:int}/update-trailer", async (
            int recordId,
            [FromBody] UpdateTrackingTrailerWave03Request request,
            [FromQuery] int? companyId,
            [FromQuery] string? user,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            IValidator<UpdateTrackingTrailerWave03Request> validator,
            ITenantContext tenantContext,
            IYardOperationsService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            var actor = EndpointTenantResolver.ResolveActor(user ?? request.PerformedBy, tenantContext);
            var normalized = request with { PerformedBy = actor };
            var validationError = await EndpointTenantResolver.ValidateRequestAsync(validator, normalized, ct);
            if (validationError is not null) return validationError;
            var res = await service.UpdateYardMovementTrailerWave03Async(cid, recordId, normalized, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("YardOperations_UpdateYardMovementTrailerWave03");

        group.MapGet("/legacy/transfer-movements-tracking", async (
            [FromQuery] string? status,
            [FromQuery] string? trailerSearch,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IYardOperationsService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            var res = await service.QueryTransferMovementsTrackingWave03Async(cid, status, trailerSearch, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("YardOperations_TransferMovementsTrackingWave03");

        group.MapPost("/legacy/transfer-movements-tracking/{recordId:int}/update-trailer", async (
            int recordId,
            [FromBody] UpdateTrackingTrailerWave03Request request,
            [FromQuery] int? companyId,
            [FromQuery] string? user,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            IValidator<UpdateTrackingTrailerWave03Request> validator,
            ITenantContext tenantContext,
            IYardOperationsService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            var actor = EndpointTenantResolver.ResolveActor(user ?? request.PerformedBy, tenantContext);
            var normalized = request with { PerformedBy = actor };
            var validationError = await EndpointTenantResolver.ValidateRequestAsync(validator, normalized, ct);
            if (validationError is not null) return validationError;
            var res = await service.UpdateTransferMovementTrailerWave03Async(cid, recordId, normalized, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("YardOperations_UpdateTransferMovementTrailerWave03");

        group.MapGet("/legacy/service-requests-tracking", async (
            [FromQuery] string? unitSearch,
            [FromQuery] string? alertLevel,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IYardOperationsService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            var res = await service.QueryServiceRequestsTrackingWave03Async(cid, unitSearch, alertLevel, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("YardOperations_ServiceRequestsTrackingWave03");

        group.MapPost("/legacy/service-requests-tracking/{recordId:int}/update-trailer", async (
            int recordId,
            [FromBody] UpdateTrackingTrailerWave03Request request,
            [FromQuery] int? companyId,
            [FromQuery] string? user,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            IValidator<UpdateTrackingTrailerWave03Request> validator,
            ITenantContext tenantContext,
            IYardOperationsService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            var actor = EndpointTenantResolver.ResolveActor(user ?? request.PerformedBy, tenantContext);
            var normalized = request with { PerformedBy = actor };
            var validationError = await EndpointTenantResolver.ValidateRequestAsync(validator, normalized, ct);
            if (validationError is not null) return validationError;
            var res = await service.UpdateServiceRequestTrailerWave03Async(cid, recordId, normalized, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("YardOperations_UpdateServiceRequestTrailerWave03");
    }
}
