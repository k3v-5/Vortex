using System.Threading;
using FluentValidation;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Api.Extensions;
using Vortex.Application.Dtos;
using Vortex.Application.Features.ServiceDesk.Services;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Operations;

public static partial class ServiceDeskEndpoints
{
    private static void MapD01105TicketDetailLegacyParity(RouteGroupBuilder group)
    {
        group.MapGet("/legacy/ti-tickets/assignees", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IServiceDeskService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, companyIdHeader, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var result = await service.ListLegacyTiAssigneeUsersAsync(cid, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : EndpointTenantResolver.MapFailure(result);
        }).WithName("ServiceDesk_ListLegacyTiAssignees");

        group.MapGet("/legacy/ti-tickets/{ticketId:int}/detail", async (
            int ticketId,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IServiceDeskService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, companyIdHeader, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var result = await service.GetLegacyTiTicketDetailAsync(cid, ticketId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : EndpointTenantResolver.MapFailure(result);
        }).WithName("ServiceDesk_GetLegacyTiTicketDetail");

        group.MapPost("/legacy/ti-tickets/{ticketId:int}/detail", async (
            int ticketId,
            [FromBody] SaveLegacyTiTicketDetailRequest request,
            [FromQuery] int? companyId,
            [FromQuery] string? user,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            IValidator<SaveLegacyTiTicketDetailRequest> validator,
            ITenantContext tenantContext,
            IServiceDeskService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, companyIdHeader, request.CompanyId, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var actor = EndpointTenantResolver.ResolveActor(user ?? request.User, tenantContext);
            var normalized = request with { CompanyId = cid, TicketId = ticketId, User = actor };
            var validationError = await EndpointTenantResolver.ValidateRequestAsync(validator, normalized, ct);
            if (validationError is not null) return validationError;
            var result = await service.SaveLegacyTiTicketDetailAsync(normalized, actor, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : EndpointTenantResolver.MapFailure(result);
        }).WithName("ServiceDesk_SaveLegacyTiTicketDetail");

        group.MapPost("/legacy/ti-tickets/{ticketId:int}/attachments", async (
            int ticketId,
            [FromBody] UploadLegacyTiTicketAttachmentRequest request,
            [FromQuery] int? companyId,
            [FromQuery] string? user,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            IValidator<UploadLegacyTiTicketAttachmentRequest> validator,
            ITenantContext tenantContext,
            IServiceDeskService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, companyIdHeader, request.CompanyId, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var actor = EndpointTenantResolver.ResolveActor(user ?? request.User, tenantContext);
            var normalized = request with { CompanyId = cid, TicketId = ticketId, User = actor };
            var validationError = await EndpointTenantResolver.ValidateRequestAsync(validator, normalized, ct);
            if (validationError is not null) return validationError;
            var result = await service.UploadLegacyTiTicketAttachmentAsync(normalized, actor, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : EndpointTenantResolver.MapFailure(result);
        }).WithName("ServiceDesk_UploadLegacyTiTicketAttachment");

        group.MapDelete("/legacy/ti-tickets/{ticketId:int}/attachments/{attachmentId:int}", async (
            int ticketId,
            int attachmentId,
            [FromQuery] int? companyId,
            [FromQuery] string? user,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IServiceDeskService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, companyIdHeader, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var actor = EndpointTenantResolver.ResolveActor(user, tenantContext);
            var result = await service.DeleteLegacyTiTicketAttachmentAsync(cid, ticketId, attachmentId, actor, ct);
            return result.IsSuccess ? Results.Ok(new { message = result.Value }) : EndpointTenantResolver.MapFailure(result);
        }).WithName("ServiceDesk_DeleteLegacyTiTicketAttachment");
    }
}
