using System.Threading;
using FluentValidation;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Api.Extensions;
using Vortex.Application.Dtos;
using Vortex.Application.Features.Telecom.Services;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Operations;

internal static class TelecomEndpointsD01116MovilAccesoParity
{
    internal static void Map(RouteGroupBuilder group)
    {
        group.MapGet("/legacy/mobile-access", async (
            [FromQuery] int? companyId,
            [FromQuery] bool? onlyActive,
            [FromQuery] string? search,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            ITelecomMobileDeviceService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });

            var res = await service.ListVortexMobileAccessesLegacyAsync(cid, onlyActive, search, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).WithName("Telecom_D01116_ListMobileAccesses");

        group.MapGet("/legacy/mobile-access/{workerId:int}", async (
            int workerId,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            ITelecomMobileDeviceService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });

            var res = await service.GetVortexMobileAccessByWorkerLegacyAsync(cid, workerId, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).WithName("Telecom_D01116_GetMobileAccessByWorker");

        group.MapPost("/legacy/mobile-access", async (
            [FromBody] SaveVortexMobileAccessLegacyRequest request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IValidator<SaveVortexMobileAccessLegacyRequest> validator,
            ITelecomMobileDeviceService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, request.CompanyId, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });

            var clean = request with { CompanyId = cid, User = EndpointTenantResolver.ResolveActor(request.User, tenantContext) };
            var validationError = await EndpointTenantResolver.ValidateRequestAsync(validator, clean, ct);
            if (validationError is not null) return validationError;

            var res = await service.SaveVortexMobileAccessLegacyAsync(clean, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).WithName("Telecom_D01116_SaveMobileAccess");

        group.MapPost("/legacy/mobile-access/{workerId:int}/regenerate-token", async (
            int workerId,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            ITelecomMobileDeviceService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });

            var actor = EndpointTenantResolver.ResolveActor(null, tenantContext);
            var res = await service.RegenerateVortexMobileTokenLegacyAsync(cid, workerId, actor, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).WithName("Telecom_D01116_RegenerateMobileToken");

        group.MapPost("/legacy/mobile-access/{workerId:int}/unlink-device", async (
            int workerId,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            ITelecomMobileDeviceService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });

            var actor = EndpointTenantResolver.ResolveActor(null, tenantContext);
            var res = await service.UnlinkVortexMobileDeviceLegacyAsync(cid, workerId, actor, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).WithName("Telecom_D01116_UnlinkMobileDevice");
    }
}
