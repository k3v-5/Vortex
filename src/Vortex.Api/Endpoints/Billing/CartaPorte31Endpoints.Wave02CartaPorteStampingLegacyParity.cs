using System;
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

namespace Vortex.Api.Endpoints.Billing;

public static partial class CartaPorte31Endpoints
{
    private static void MapWave02CartaPorteStampingLegacyParity(RouteGroupBuilder group)
    {
        group.MapGet("/legacy/stamping-report", async (
            [FromQuery] string? variant,
            [FromQuery] string? customerSearch,
            [FromQuery] string? folio,
            [FromQuery] string? bitacora,
            [FromQuery] string? status,
            [FromQuery] DateTime? startDateUtc,
            [FromQuery] DateTime? endDateUtc,
            [FromQuery] bool? onlyPending,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            ICartaPorte31Service service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            var res = await service.QueryCartaPorteStampingReportWave02Async(cid, variant, customerSearch, folio, bitacora, status, startDateUtc, endDateUtc, onlyPending, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("CartaPorte_StampingReportWave02");

        group.MapPost("/legacy/stamping-report/stamp", async (
            [FromBody] StampCartaPorteOrdersWave02Request request,
            [FromQuery] int? companyId,
            [FromQuery] string? user,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            IValidator<StampCartaPorteOrdersWave02Request> validator,
            ITenantContext tenantContext,
            ICartaPorte31Service service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            var actor = EndpointTenantResolver.ResolveActor(user ?? request.PerformedBy, tenantContext);
            var normalized = request with { PerformedBy = actor };
            var validationError = await EndpointTenantResolver.ValidateRequestAsync(validator, normalized, ct);
            if (validationError is not null) return validationError;
            var res = await service.StampCartaPorteOrdersWave02Async(cid, normalized, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("CartaPorte_StampOrdersWave02");

        group.MapPost("/legacy/stamping-report/{comprobanteId:int}/cancel-or-delete", async (
            int comprobanteId,
            [FromQuery] int? companyId,
            [FromQuery] string? user,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            ICartaPorte31Service service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            var actor = EndpointTenantResolver.ResolveActor(user, tenantContext);
            var res = await service.CancelOrDeleteCartaPorteWave02Async(cid, comprobanteId, actor, ct);
            return res.IsSuccess ? Results.Ok(new { message = res.Value }) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("CartaPorte_CancelOrDeleteWave02");

        group.MapPost("/legacy/stamping-report/bulk-download", async (
            [FromBody] BulkDownloadCartaPorteWave02Request request,
            [FromQuery] int? companyId,
            [FromQuery] string? user,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            IValidator<BulkDownloadCartaPorteWave02Request> validator,
            ITenantContext tenantContext,
            ICartaPorte31Service service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            var actor = EndpointTenantResolver.ResolveActor(user ?? request.PerformedBy, tenantContext);
            var normalized = request with { PerformedBy = actor };
            var validationError = await EndpointTenantResolver.ValidateRequestAsync(validator, normalized, ct);
            if (validationError is not null) return validationError;
            var res = await service.BuildBulkDownloadCartaPorteWave02Async(cid, normalized, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("CartaPorte_BulkDownloadWave02");

        group.MapPost("/legacy/stamping-report/{comprobanteId:int}/carrier-info", async (
            int comprobanteId,
            [FromBody] UpdateCartaPorteCarrierInfoWave02Request request,
            [FromQuery] int? companyId,
            [FromQuery] string? user,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            IValidator<UpdateCartaPorteCarrierInfoWave02Request> validator,
            ITenantContext tenantContext,
            ICartaPorte31Service service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            var actor = EndpointTenantResolver.ResolveActor(user ?? request.PerformedBy, tenantContext);
            var normalized = request with { PerformedBy = actor };
            var validationError = await EndpointTenantResolver.ValidateRequestAsync(validator, normalized, ct);
            if (validationError is not null) return validationError;
            var res = await service.UpdateCartaPorteCarrierInfoWave02Async(cid, comprobanteId, normalized, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("CartaPorte_UpdateCarrierInfoWave02");
    }
}
