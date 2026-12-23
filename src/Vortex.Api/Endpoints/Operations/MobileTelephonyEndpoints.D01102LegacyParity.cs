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

public static partial class MobileTelephonyEndpoints
{
    private static void MapD01102LegacyParityEndpoints(RouteGroupBuilder group)
    {
        MapAccessoriesLegacyEndpoints(group);
        MapAssignmentsLegacyEndpoints(group);
        MapChipsLegacyEndpoints(group);
    }

    private static void MapAccessoriesLegacyEndpoints(RouteGroupBuilder group)
    {
        group.MapGet("/legacy/accessories", async (
            [FromQuery] int? companyId, [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            [FromQuery] string? status, ITenantContext tenantContext, IMobileTelephonyService service, CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "El identificador de empresa es obligatorio." });
            var res = await service.GetAccessoriesLegacyAsync(cid, status, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).WithName("MobileTelephony_GetAccessoriesLegacy");

        group.MapGet("/legacy/accessories/{id:int}", async (
            int id, [FromQuery] int? companyId, [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext, IMobileTelephonyService service, CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "El identificador de empresa es obligatorio." });
            var res = await service.GetAccessoryByIdLegacyAsync(cid, id, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).WithName("MobileTelephony_GetAccessoryByIdLegacy");

        group.MapPost("/legacy/accessories", async (
            [FromQuery] int? companyId, [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            [FromBody] SaveMobileTelephonyAccessoryLegacyRequest req, IValidator<SaveMobileTelephonyAccessoryLegacyRequest> validator,
            ITenantContext tenantContext, IMobileTelephonyService service, CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, req.CompanyId, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "El identificador de empresa es obligatorio." });
            var clean = req with { CompanyId = cid, User = EndpointTenantResolver.ResolveActor(req.User, tenantContext) };
            var validationError = await EndpointTenantResolver.ValidateRequestAsync(validator, clean, ct);
            if (validationError is not null) return validationError;
            var res = await service.SaveAccessoryLegacyAsync(clean, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res, false);
        }).WithName("MobileTelephony_SaveAccessoryLegacy");

        group.MapDelete("/legacy/accessories/{id:int}", async (
            int id, [FromQuery] int? companyId, [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext, IMobileTelephonyService service, CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "El identificador de empresa es obligatorio." });
            var res = await service.DeleteAccessoryLegacyAsync(cid, id, EndpointTenantResolver.ResolveActor(null, tenantContext), ct);
            return res.IsSuccess ? Results.Ok(new { message = res.Value }) : EndpointTenantResolver.MapFailure(res);
        }).WithName("MobileTelephony_DeleteAccessoryLegacy");
    }

    private static void MapAssignmentsLegacyEndpoints(RouteGroupBuilder group)
    {
        group.MapGet("/legacy/assignments/{id:int}", async (
            int id, [FromQuery] int? companyId, [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext, IMobileTelephonyService service, CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "El identificador de empresa es obligatorio." });
            var res = await service.GetAssignmentByIdLegacyAsync(cid, id, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).WithName("MobileTelephony_GetAssignmentByIdLegacy");

        group.MapPost("/legacy/assignments", async (
            [FromQuery] int? companyId, [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            [FromBody] SaveMobileTelephonyAssignmentLegacyRequest req, IValidator<SaveMobileTelephonyAssignmentLegacyRequest> validator,
            ITenantContext tenantContext, IMobileTelephonyService service, CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, req.CompanyId, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "El identificador de empresa es obligatorio." });
            var clean = req with { CompanyId = cid, User = EndpointTenantResolver.ResolveActor(req.User, tenantContext) };
            var validationError = await EndpointTenantResolver.ValidateRequestAsync(validator, clean, ct);
            if (validationError is not null) return validationError;
            var res = await service.SaveAssignmentLegacyAsync(clean, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res, false);
        }).WithName("MobileTelephony_SaveAssignmentLegacy");

        group.MapPost("/legacy/assignments/{id:int}/detach-device", async (
            int id, [FromQuery] int? companyId, [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext, IMobileTelephonyService service, CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "El identificador de empresa es obligatorio." });
            var res = await service.DetachDeviceFromAssignmentLegacyAsync(cid, id, EndpointTenantResolver.ResolveActor(null, tenantContext), ct);
            return res.IsSuccess ? Results.Ok(new { message = res.Value }) : EndpointTenantResolver.MapFailure(res);
        }).WithName("MobileTelephony_DetachDeviceLegacy");

        group.MapPost("/legacy/assignments/{id:int}/detach-chip", async (
            int id, [FromQuery] int? companyId, [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext, IMobileTelephonyService service, CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "El identificador de empresa es obligatorio." });
            var res = await service.DetachChipFromAssignmentLegacyAsync(cid, id, EndpointTenantResolver.ResolveActor(null, tenantContext), ct);
            return res.IsSuccess ? Results.Ok(new { message = res.Value }) : EndpointTenantResolver.MapFailure(res);
        }).WithName("MobileTelephony_DetachChipLegacy");

        group.MapDelete("/legacy/assignments/{id:int}", async (
            int id, [FromQuery] int? companyId, [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext, IMobileTelephonyService service, CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "El identificador de empresa es obligatorio." });
            var res = await service.DeleteAssignmentLegacyAsync(cid, id, EndpointTenantResolver.ResolveActor(null, tenantContext), ct);
            return res.IsSuccess ? Results.Ok(new { message = res.Value }) : EndpointTenantResolver.MapFailure(res);
        }).WithName("MobileTelephony_DeleteAssignmentLegacy");

        group.MapGet("/legacy/assignments/{id:int}/accessories", async (
            int id, [FromQuery] int? companyId, [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext, IMobileTelephonyService service, CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "El identificador de empresa es obligatorio." });
            var res = await service.GetAssignmentAccessoriesLegacyAsync(cid, id, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).WithName("MobileTelephony_GetAssignmentAccessoriesLegacy");

        group.MapPost("/legacy/assignments/{id:int}/accessories", async (
            int id, [FromQuery] int? companyId, [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            [FromBody] AddAssignmentAccessoryLegacyRequest req, ITenantContext tenantContext, IMobileTelephonyService service, CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, req.CompanyId, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "El identificador de empresa es obligatorio." });
            var clean = req with { CompanyId = cid, AssignmentId = id, User = EndpointTenantResolver.ResolveActor(req.User, tenantContext) };
            var res = await service.AddAccessoryToAssignmentLegacyAsync(clean, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res, false);
        }).WithName("MobileTelephony_AddAccessoryToAssignmentLegacy");

        group.MapDelete("/legacy/assignments/{id:int}/accessories/{linkId:int}", async (
            int id, int linkId, [FromQuery] int? companyId, [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext, IMobileTelephonyService service, CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "El identificador de empresa es obligatorio." });
            var res = await service.RemoveAccessoryFromAssignmentLegacyAsync(cid, id, linkId, EndpointTenantResolver.ResolveActor(null, tenantContext), ct);
            return res.IsSuccess ? Results.Ok(new { message = res.Value }) : EndpointTenantResolver.MapFailure(res);
        }).WithName("MobileTelephony_RemoveAccessoryFromAssignmentLegacy");

        group.MapGet("/legacy/assignments/{id:int}/documents", async (
            int id, [FromQuery] int? companyId, [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext, IMobileTelephonyService service, CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "El identificador de empresa es obligatorio." });
            var res = await service.GetAssignmentDocumentsLegacyAsync(cid, id, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).WithName("MobileTelephony_GetAssignmentDocumentsLegacy");

        group.MapPost("/legacy/assignments/{id:int}/documents", async (
            int id, [FromQuery] int? companyId, [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            [FromBody] UploadAssignmentDocumentLegacyRequest req, IValidator<UploadAssignmentDocumentLegacyRequest> validator,
            ITenantContext tenantContext, IMobileTelephonyService service, CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, req.CompanyId, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "El identificador de empresa es obligatorio." });
            var clean = req with { CompanyId = cid, AssignmentId = id, User = EndpointTenantResolver.ResolveActor(req.User, tenantContext) };
            var validationError = await EndpointTenantResolver.ValidateRequestAsync(validator, clean, ct);
            if (validationError is not null) return validationError;
            var res = await service.UploadAssignmentDocumentLegacyAsync(clean, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res, false);
        }).WithName("MobileTelephony_UploadAssignmentDocumentLegacy");

        group.MapGet("/legacy/assignments/{id:int}/documents/{documentId:int}/download", async (
            int id, int documentId, [FromQuery] int? companyId, [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext, IMobileTelephonyService service, CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "El identificador de empresa es obligatorio." });
            var res = await service.DownloadAssignmentDocumentLegacyAsync(cid, id, documentId, ct);
            return res.IsSuccess
                ? Results.File(res.Value!.Content, "application/octet-stream", res.Value.FileName)
                : EndpointTenantResolver.MapFailure(res);
        }).WithName("MobileTelephony_DownloadAssignmentDocumentLegacy");

        group.MapDelete("/legacy/assignments/{id:int}/documents/{documentId:int}", async (
            int id, int documentId, [FromQuery] int? companyId, [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext, IMobileTelephonyService service, CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "El identificador de empresa es obligatorio." });
            var res = await service.DeleteAssignmentDocumentLegacyAsync(cid, id, documentId, EndpointTenantResolver.ResolveActor(null, tenantContext), ct);
            return res.IsSuccess ? Results.Ok(new { message = res.Value }) : EndpointTenantResolver.MapFailure(res);
        }).WithName("MobileTelephony_DeleteAssignmentDocumentLegacy");
    }

    private static void MapChipsLegacyEndpoints(RouteGroupBuilder group)
    {
        group.MapGet("/legacy/carriers", async (
            [FromQuery] int? companyId, [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext, IMobileTelephonyService service, CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "El identificador de empresa es obligatorio." });
            var res = await service.GetCarrierCompaniesLegacyAsync(cid, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).WithName("MobileTelephony_GetCarriersLegacy");

        group.MapPost("/legacy/carriers", async (
            [FromQuery] int? companyId, [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            [FromBody] SaveMobileTelephonyCarrierLegacyRequest req, IValidator<SaveMobileTelephonyCarrierLegacyRequest> validator,
            ITenantContext tenantContext, IMobileTelephonyService service, CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, req.CompanyId, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "El identificador de empresa es obligatorio." });
            var clean = req with { CompanyId = cid, User = EndpointTenantResolver.ResolveActor(req.User, tenantContext) };
            var validationError = await EndpointTenantResolver.ValidateRequestAsync(validator, clean, ct);
            if (validationError is not null) return validationError;
            var res = await service.SaveCarrierCompanyLegacyAsync(clean, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res, false);
        }).WithName("MobileTelephony_SaveCarrierLegacy");

        group.MapGet("/legacy/chips/{id:int}", async (
            int id, [FromQuery] int? companyId, [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext, IMobileTelephonyService service, CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "El identificador de empresa es obligatorio." });
            var res = await service.GetChipByIdLegacyAsync(cid, id, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).WithName("MobileTelephony_GetChipByIdLegacy");

        group.MapPost("/legacy/chips", async (
            [FromQuery] int? companyId, [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            [FromBody] SaveMobileTelephonySimChipLegacyRequest req, IValidator<SaveMobileTelephonySimChipLegacyRequest> validator,
            ITenantContext tenantContext, IMobileTelephonyService service, CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, req.CompanyId, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "El identificador de empresa es obligatorio." });
            var clean = req with { CompanyId = cid, User = EndpointTenantResolver.ResolveActor(req.User, tenantContext) };
            var validationError = await EndpointTenantResolver.ValidateRequestAsync(validator, clean, ct);
            if (validationError is not null) return validationError;
            var res = await service.SaveSimChipLegacyAsync(clean, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res, false);
        }).WithName("MobileTelephony_SaveChipLegacy");

        group.MapDelete("/legacy/chips/{id:int}", async (
            int id, [FromQuery] int? companyId, [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext, IMobileTelephonyService service, CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "El identificador de empresa es obligatorio." });
            var res = await service.DeleteSimChipLegacyAsync(cid, id, EndpointTenantResolver.ResolveActor(null, tenantContext), ct);
            return res.IsSuccess ? Results.Ok(new { message = res.Value }) : EndpointTenantResolver.MapFailure(res);
        }).WithName("MobileTelephony_DeleteChipLegacy");
    }
}
