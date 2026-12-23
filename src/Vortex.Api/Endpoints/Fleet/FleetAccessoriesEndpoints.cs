using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Dtos;
using Vortex.Application.Interfaces;
using Vortex.Domain.Entities;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Fleet;

public static partial class FleetAccessoriesEndpoints
{
    public static IEndpointRouteBuilder MapFleetAccessoriesEndpoints(this IEndpointRouteBuilder app)
    {
        var fleetAccessoryGroup = app.MapGroup("/api/v1/fleet-accessories").WithTags("Fleet Accessories & Equipment Tracking");

        fleetAccessoryGroup.MapGet("/kpis", async (long? companyId, ITenantContext tenantContext, IFleetAccessoryAndEquipmentService service, CancellationToken ct) =>
        {
            var kpis = await service.GetDashboardKpisAsync(ResolveCompanyId(companyId, tenantContext), ct);
            return Results.Ok(kpis);
        }).WithName("FleetAccessories_GetKpis");

        fleetAccessoryGroup.MapGet("/catalog", async (long? companyId, FleetAccessoryCategory? category, FleetAccessoryStatus? status, string? search, int? page, int? pageSize, ITenantContext tenantContext, IFleetAccessoryAndEquipmentService service, CancellationToken ct) =>
        {
            var paged = await service.GetAccessoriesPagedAsync(ResolveCompanyId(companyId, tenantContext), category, status, search, page ?? 1, pageSize ?? 20, ct);
            return Results.Ok(paged);
        }).WithName("FleetAccessories_GetCatalog");

        fleetAccessoryGroup.MapGet("/catalog/{id:long}", async (long id, long? companyId, ITenantContext tenantContext, IFleetAccessoryAndEquipmentService service, CancellationToken ct) =>
        {
            var result = await service.GetAccessoryByIdAsync(ResolveCompanyId(companyId, tenantContext), id, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound(new { error = result.Error });
        }).WithName("FleetAccessories_GetCatalogById");

        fleetAccessoryGroup.MapPost("/catalog", async (CreateFleetAccessoryRequest request, long? companyId, ITenantContext tenantContext, IFleetAccessoryAndEquipmentService service, CancellationToken ct) =>
        {
            var result = await service.CreateAccessoryAsync(ResolveCompanyId(companyId, tenantContext), request, tenantContext.CurrentUser, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/fleet-accessories/catalog/{result.Value.Id}", result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("FleetAccessories_CreateCatalogItem");

        fleetAccessoryGroup.MapPut("/catalog/{id:long}", async (long id, UpdateFleetAccessoryRequest request, long? companyId, ITenantContext tenantContext, IFleetAccessoryAndEquipmentService service, CancellationToken ct) =>
        {
            var result = await service.UpdateAccessoryAsync(ResolveCompanyId(companyId, tenantContext), id, request, tenantContext.CurrentUser, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("FleetAccessories_UpdateCatalogItem");

        fleetAccessoryGroup.MapDelete("/catalog/{id:long}", async (long id, long? companyId, ITenantContext tenantContext, IFleetAccessoryAndEquipmentService service, CancellationToken ct) =>
        {
            var result = await service.DeleteAccessoryAsync(ResolveCompanyId(companyId, tenantContext), id, tenantContext.CurrentUser, ct);
            return result.IsSuccess ? Results.Ok(new { success = true }) : Results.BadRequest(new { error = result.Error });
        }).WithName("FleetAccessories_DeleteCatalogItem");

        fleetAccessoryGroup.MapGet("/assignments", async (long? companyId, long? unitId, AccessoryAssignmentTargetType? targetType, AccessoryAssignmentStatus? status, string? search, int? page, int? pageSize, ITenantContext tenantContext, IFleetAccessoryAndEquipmentService service, CancellationToken ct) =>
        {
            var paged = await service.GetAssignmentsPagedAsync(ResolveCompanyId(companyId, tenantContext), unitId, targetType, status, search, page ?? 1, pageSize ?? 20, ct);
            return Results.Ok(paged);
        }).WithName("FleetAccessories_GetAssignments");

        fleetAccessoryGroup.MapPost("/assignments", async (AssignAccessoryRequest request, long? companyId, ITenantContext tenantContext, IFleetAccessoryAndEquipmentService service, CancellationToken ct) =>
        {
            var result = await service.AssignAccessoryAsync(ResolveCompanyId(companyId, tenantContext), request, tenantContext.CurrentUser, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/fleet-accessories/assignments/{result.Value.Id}", result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("FleetAccessories_AssignAccessory");

        fleetAccessoryGroup.MapPost("/assignments/transfer", async (TransferAccessoryRequest request, long? companyId, ITenantContext tenantContext, IFleetAccessoryAndEquipmentService service, CancellationToken ct) =>
        {
            var result = await service.TransferAccessoryAsync(ResolveCompanyId(companyId, tenantContext), request, tenantContext.CurrentUser, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("FleetAccessories_TransferAccessory");

        fleetAccessoryGroup.MapPost("/assignments/return", async (ReturnAccessoryRequest request, long? companyId, ITenantContext tenantContext, IFleetAccessoryAndEquipmentService service, CancellationToken ct) =>
        {
            var result = await service.ReturnAccessoryToWarehouseAsync(ResolveCompanyId(companyId, tenantContext), request, tenantContext.CurrentUser, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("FleetAccessories_ReturnAccessory");

        fleetAccessoryGroup.MapGet("/inspections", async (long? companyId, long? unitId, string? status, int? page, int? pageSize, ITenantContext tenantContext, IFleetAccessoryAndEquipmentService service, CancellationToken ct) =>
        {
            var paged = await service.GetInspectionCompliancesPagedAsync(ResolveCompanyId(companyId, tenantContext), unitId, status, page ?? 1, pageSize ?? 20, ct);
            return Results.Ok(paged);
        }).WithName("FleetAccessories_GetInspections");

        fleetAccessoryGroup.MapPost("/inspections", async (RecordInspectionComplianceRequest request, long? companyId, ITenantContext tenantContext, IFleetAccessoryAndEquipmentService service, CancellationToken ct) =>
        {
            var result = await service.CreateInspectionComplianceAsync(ResolveCompanyId(companyId, tenantContext), request, tenantContext.CurrentUser, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/fleet-accessories/inspections/{result.Value.Id}", result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("FleetAccessories_RecordInspection");

        fleetAccessoryGroup.MapGet("/dispatch-check/{unitId:long}", async (long unitId, long? companyId, bool? isRefrigerated, bool? isHazardous, bool? isCrossBorderCtpat, ITenantContext tenantContext, IFleetAccessoryAndEquipmentService service, CancellationToken ct) =>
        {
            var check = await service.ValidateUnitDispatchComplianceAsync(ResolveCompanyId(companyId, tenantContext), unitId, isRefrigerated ?? false, isHazardous ?? false, isCrossBorderCtpat ?? false, ct);
            return Results.Ok(check);
        }).WithName("FleetAccessories_DispatchCheck");

        fleetAccessoryGroup.MapGet("/transfers", async (long? companyId, long? assignmentId, int? page, int? pageSize, ITenantContext tenantContext, IFleetAccessoryAndEquipmentService service, CancellationToken ct) =>
        {
            var paged = await service.GetTransferHistoryPagedAsync(ResolveCompanyId(companyId, tenantContext), assignmentId, page ?? 1, pageSize ?? 20, ct);
            return Results.Ok(paged);
        }).WithName("FleetAccessories_GetTransfers");

        fleetAccessoryGroup.MapGet("/assignments/{assignmentId:long}/configurations", async (
            long assignmentId,
            long? companyId,
            ITenantContext tenantContext,
            IFleetAccessoryAndEquipmentService service,
            CancellationToken ct) =>
        {
            var list = await service.GetEquipmentConfigurationsAsync(ResolveCompanyId(companyId, tenantContext), assignmentId, ct);
            return Results.Ok(list);
        }).WithName("FleetAccessories_GetConfigurationsByAssignment");

        fleetAccessoryGroup.MapGet("/configurations/{id:long}", async (
            long id,
            long? companyId,
            ITenantContext tenantContext,
            IFleetAccessoryAndEquipmentService service,
            CancellationToken ct) =>
        {
            var result = await service.GetEquipmentConfigurationByIdAsync(ResolveCompanyId(companyId, tenantContext), id, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound(new { error = result.Error });
        }).WithName("FleetAccessories_GetConfigurationById");

        fleetAccessoryGroup.MapPost("/configurations", async (
            SaveEquipmentConfigurationRequest request,
            long? companyId,
            ITenantContext tenantContext,
            IFleetAccessoryAndEquipmentService service,
            CancellationToken ct) =>
        {
            var result = await service.SaveEquipmentConfigurationAsync(ResolveCompanyId(companyId, tenantContext), request, tenantContext.CurrentUser ?? "SYSTEM", ct);
            return result.IsSuccess
                ? Results.Created($"/api/v1/fleet-accessories/configurations/{result.Value!.Id}", result.Value)
                : Results.BadRequest(new { error = result.Error });
        }).WithName("FleetAccessories_SaveConfiguration");

        fleetAccessoryGroup.MapDelete("/configurations/{id:long}", async (
            long id,
            long? companyId,
            ITenantContext tenantContext,
            IFleetAccessoryAndEquipmentService service,
            CancellationToken ct) =>
        {
            var result = await service.DeleteEquipmentConfigurationAsync(ResolveCompanyId(companyId, tenantContext), id, tenantContext.CurrentUser ?? "SYSTEM", ct);
            return result.IsSuccess ? Results.Ok(new { success = true }) : Results.BadRequest(new { error = result.Error });
        }).WithName("FleetAccessories_DeleteConfiguration");

        MapAccessoryClassificationsParity(fleetAccessoryGroup);
        MapD01111UnitAccessoriesParity(fleetAccessoryGroup);

        return app;
    }

    private static long ResolveCompanyId(long? companyId, ITenantContext ctx) =>
        companyId.HasValue && companyId.Value > 0 ? companyId.Value : (long)ctx.CurrentCompanyId;
}
