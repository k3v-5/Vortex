using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Dtos;
using Vortex.Application.Features.Workshop;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Workshop;

public static partial class WorkshopManagementEndpoints
{
    public static void MapWorkOrderValidationLegacyParity(RouteGroupBuilder group)
    {
        group.MapPost("/legacy/odometer/validate", async (
            [FromHeader(Name = "X-Company-Id")] int? companyId,
            [FromBody] ValidateOdometerKmRequest request,
            IWorkshopService service,
            ITenantContext tenant,
            CancellationToken ct) =>
        {
            var cid = ResolveEffectiveCompanyId(companyId, tenant);
            if (cid <= 0) return Results.BadRequest("Empresa requerida.");

            var result = await service.ValidatePreviousMaintenanceOdometerKmLegacyAsync(cid, request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("Workshop_ValidatePreviousMaintenanceOdometerKmLegacy");

        group.MapPost("/legacy/orders/reopen", async (
            [FromHeader(Name = "X-Company-Id")] int? companyId,
            [FromBody] ReopenMaintenanceOrderRequest request,
            IWorkshopService service,
            ITenantContext tenant,
            CancellationToken ct) =>
        {
            var cid = ResolveEffectiveCompanyId(companyId, tenant);
            if (cid <= 0) return Results.BadRequest("Empresa requerida.");

            var user = tenant.CurrentUser ?? "SYSTEM";
            var result = await service.ReopenMaintenanceOrderLegacyAsync(cid, request, user, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("Workshop_ReopenMaintenanceOrderLegacy");

        group.MapPost("/legacy/base-orders", async (
            [FromHeader(Name = "X-Company-Id")] int? companyId,
            [FromBody] SaveBaseMaintenanceOrderLegacyRequest request,
            IWorkshopService service,
            ITenantContext tenant,
            CancellationToken ct) =>
        {
            var cid = ResolveEffectiveCompanyId(companyId, tenant);
            if (cid <= 0) return Results.BadRequest("Empresa requerida.");

            var user = tenant.CurrentUser ?? "SYSTEM";
            var result = await service.SaveBaseMaintenanceOrderLegacyAsync(cid, request, user, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/workshop/legacy/base-orders/{result.Value.Id}", result.Value) : Results.BadRequest(result.Error);
        }).WithName("Workshop_SaveBaseMaintenanceOrderLegacy");

        group.MapGet("/legacy/base-orders/{id:int}", async (
            int id,
            [FromHeader(Name = "X-Company-Id")] int? companyId,
            IWorkshopService service,
            ITenantContext tenant,
            CancellationToken ct) =>
        {
            var cid = ResolveEffectiveCompanyId(companyId, tenant);
            if (cid <= 0) return Results.BadRequest("Empresa requerida.");

            var result = await service.GetBaseMaintenanceOrderByIdLegacyAsync(cid, id, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound(result.Error);
        }).WithName("Workshop_GetBaseMaintenanceOrderByIdLegacy");

        group.MapPost("/legacy/appointments/convert-to-order", async (
            [FromHeader(Name = "X-Company-Id")] int? companyId,
            [FromBody] CreateOrderFromAppointmentLegacyRequest request,
            IWorkshopService service,
            ITenantContext tenant,
            CancellationToken ct) =>
        {
            var cid = ResolveEffectiveCompanyId(companyId, tenant);
            if (cid <= 0) return Results.BadRequest("Empresa requerida.");

            var user = tenant.CurrentUser ?? "SYSTEM";
            var result = await service.CreateMaintenanceOrderFromAppointmentLegacyAsync(cid, request, user, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/workshop/legacy/appointments/links/{result.Value.Id}", result.Value) : Results.BadRequest(result.Error);
        }).WithName("Workshop_CreateMaintenanceOrderFromAppointmentLegacy");

        group.MapGet("/legacy/appointments/links/{id:int}", async (
            int id,
            [FromHeader(Name = "X-Company-Id")] int? companyId,
            IWorkshopService service,
            ITenantContext tenant,
            CancellationToken ct) =>
        {
            var cid = ResolveEffectiveCompanyId(companyId, tenant);
            if (cid <= 0) return Results.BadRequest("Empresa requerida.");

            var result = await service.GetAppointmentWorkOrderLinkByIdLegacyAsync(cid, id, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound(result.Error);
        }).WithName("Workshop_GetAppointmentWorkOrderLinkByIdLegacy");
    }
}
