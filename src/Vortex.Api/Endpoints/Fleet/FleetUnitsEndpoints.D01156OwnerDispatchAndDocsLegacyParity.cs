using System.Linq;
using System.Threading;
using FluentValidation;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Dtos;
using Vortex.Application.Features.FleetMaster.Services;

namespace Vortex.Api.Endpoints.Fleet;

public static partial class FleetUnitsEndpoints
{
    private static void MapD01156OwnerDispatchAndDocsLegacyParity(RouteGroupBuilder group)
    {
        group.MapGet("/owner-pay-dispatch", async (
            [FromQuery] int companyId,
            [FromQuery] string? status,
            [FromQuery] string? unitNumber,
            IFleetMasterService service,
            CancellationToken ct) =>
        {
            var result = await service.ListOwnerPayDispatchOrdersLegacyAsync(companyId, status, unitNumber, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).RequireAuthorization().WithName("Fleet_ListOwnerPayDispatchOrdersLegacy");

        group.MapPost("/owner-pay-dispatch", async (
            [FromBody] UpsertOwnerPayDispatchOrderLegacyRequest request,
            IValidator<UpsertOwnerPayDispatchOrderLegacyRequest> validator,
            IFleetMasterService service,
            CancellationToken ct) =>
        {
            var val = await validator.ValidateAsync(request, ct);
            if (!val.IsValid)
                return Results.BadRequest(new { errors = val.Errors.Select(e => e.ErrorMessage) });

            var result = await service.UpsertOwnerPayDispatchOrderLegacyAsync(request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).RequireAuthorization().WithName("Fleet_UpsertOwnerPayDispatchOrderLegacy");

        group.MapPost("/owner-pay-dispatch/execute", async (
            [FromBody] ExecuteOwnerPayTripDispatchLegacyRequest request,
            IValidator<ExecuteOwnerPayTripDispatchLegacyRequest> validator,
            IFleetMasterService service,
            CancellationToken ct) =>
        {
            var val = await validator.ValidateAsync(request, ct);
            if (!val.IsValid)
                return Results.BadRequest(new { errors = val.Errors.Select(e => e.ErrorMessage) });

            var result = await service.ExecuteOwnerPayTripDispatchLegacyAsync(request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error, code = result.ErrorCode });
        }).RequireAuthorization().WithName("Fleet_ExecuteOwnerPayTripDispatchLegacy");

        group.MapPost("/owner-pay-dispatch/{orderId:int}/rollback", async (
            int orderId,
            [FromQuery] int companyId,
            [FromQuery] string user,
            IFleetMasterService service,
            CancellationToken ct) =>
        {
            var result = await service.RollbackOwnerDispatchToSchedulingLegacyAsync(companyId, orderId, user, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).RequireAuthorization().WithName("Fleet_RollbackOwnerDispatchToSchedulingLegacy");

        group.MapPost("/owner-pay-dispatch/clear-component", async (
            [FromBody] ClearOwnerDispatchComponentLegacyRequest request,
            IValidator<ClearOwnerDispatchComponentLegacyRequest> validator,
            IFleetMasterService service,
            CancellationToken ct) =>
        {
            var val = await validator.ValidateAsync(request, ct);
            if (!val.IsValid)
                return Results.BadRequest(new { errors = val.Errors.Select(e => e.ErrorMessage) });

            var result = await service.ClearOwnerDispatchComponentLegacyAsync(request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).RequireAuthorization().WithName("Fleet_ClearOwnerDispatchComponentLegacy");

        group.MapGet("/attachment-dossiers", async (
            [FromQuery] int companyId,
            [FromQuery] string? tripFolio,
            [FromQuery] string? attachmentTypeCode,
            [FromQuery] string? employeeSubType,
            [FromQuery] string? status,
            IFleetMasterService service,
            CancellationToken ct) =>
        {
            var result = await service.ListTripAttachmentDossiersLegacyAsync(companyId, tripFolio, attachmentTypeCode, employeeSubType, status, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).RequireAuthorization().WithName("Fleet_ListTripAttachmentDossiersLegacy");

        group.MapPost("/attachment-dossiers", async (
            [FromBody] UpsertTripAttachmentDossierLegacyRequest request,
            IValidator<UpsertTripAttachmentDossierLegacyRequest> validator,
            IFleetMasterService service,
            CancellationToken ct) =>
        {
            var val = await validator.ValidateAsync(request, ct);
            if (!val.IsValid)
                return Results.BadRequest(new { errors = val.Errors.Select(e => e.ErrorMessage) });

            var result = await service.UpsertTripAttachmentDossierLegacyAsync(request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).RequireAuthorization().WithName("Fleet_UpsertTripAttachmentDossierLegacy");

        group.MapGet("/dispatch-document-packets", async (
            [FromQuery] int companyId,
            [FromQuery] string? dispatchFolio,
            [FromQuery] string? documentType,
            [FromQuery] string? clientGroupName,
            IFleetMasterService service,
            CancellationToken ct) =>
        {
            var result = await service.ListTripDispatchDocumentPacketsLegacyAsync(companyId, dispatchFolio, documentType, clientGroupName, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).RequireAuthorization().WithName("Fleet_ListTripDispatchDocumentPacketsLegacy");

        group.MapPost("/dispatch-document-packets", async (
            [FromBody] UpsertTripDispatchDocumentPacketLegacyRequest request,
            IValidator<UpsertTripDispatchDocumentPacketLegacyRequest> validator,
            IFleetMasterService service,
            CancellationToken ct) =>
        {
            var val = await validator.ValidateAsync(request, ct);
            if (!val.IsValid)
                return Results.BadRequest(new { errors = val.Errors.Select(e => e.ErrorMessage) });

            var result = await service.UpsertTripDispatchDocumentPacketLegacyAsync(request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).RequireAuthorization().WithName("Fleet_UpsertTripDispatchDocumentPacketLegacy");

        group.MapPost("/dispatch-document-packets/approve", async (
            [FromBody] ApproveDispatchDocumentPacketLegacyRequest request,
            IValidator<ApproveDispatchDocumentPacketLegacyRequest> validator,
            IFleetMasterService service,
            CancellationToken ct) =>
        {
            var val = await validator.ValidateAsync(request, ct);
            if (!val.IsValid)
                return Results.BadRequest(new { errors = val.Errors.Select(e => e.ErrorMessage) });

            var result = await service.ApproveDispatchDocumentPacketLegacyAsync(request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).RequireAuthorization().WithName("Fleet_ApproveDispatchDocumentPacketLegacy");
    }
}
