using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Dtos;
using Vortex.Application.Interfaces;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Operations;

public static class PreTripInspectionsEndpoints
{
    public static IEndpointRouteBuilder MapPreTripInspectionsEndpoints(this IEndpointRouteBuilder app)
    {
        var preTripGroup = app.MapGroup("/api/v1/pre-trip-inspections")
            .WithTags("Pre-Trip Inspection & Safety Checklist");

        preTripGroup.MapGet("/summary", async (
            int? companyId,
            ITenantContext tenantContext, IPreTripInspectionService service,
            CancellationToken ct) =>
        {
            var effectiveCompanyId = ResolveCompanyId(companyId, tenantContext);
            var result = await service.GetDashboardSummaryAsync(effectiveCompanyId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("PreTrip_GetSummary");

        preTripGroup.MapGet("/inspections", async (
            int? companyId,
            string? unit,
            string? status,
            int? page,
            int? pageSize,
            ITenantContext tenantContext, IPreTripInspectionService service,
            CancellationToken ct) =>
        {
            var effectiveCompanyId = ResolveCompanyId(companyId, tenantContext);
            var p = page ?? 1;
            var ps = pageSize ?? 20;
            var result = await service.GetPreTripInspectionsAsync(effectiveCompanyId, unit, status, p, ps, ct);
            return Results.Ok(result);
        }).WithName("PreTrip_GetInspections");

        preTripGroup.MapGet("/inspections/{id:int}", async (
            int id,
            ITenantContext tenantContext, IPreTripInspectionService service,
            CancellationToken ct) =>
        {
            var result = await service.GetPreTripInspectionByIdAsync(id, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound(result.Error);
        }).WithName("PreTrip_GetInspectionById");

        preTripGroup.MapPost("/inspections", async (
            RegisterPreTripInspectionDto dto,
            ITenantContext tenantContext, IPreTripInspectionService service,
            CancellationToken ct) =>
        {
            var result = await service.CreatePreTripInspectionAsync(dto, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/pre-trip-inspections/inspections/{result.Value.Id}", result.Value) : Results.BadRequest(result.Error);
        }).WithName("PreTrip_RegisterInspection");

        preTripGroup.MapGet("/inspections/validate-dispatch/{unitId:int}", async (
            int unitId,
            int? companyId,
            ITenantContext tenantContext, IPreTripInspectionService service,
            CancellationToken ct) =>
        {
            var effectiveCompanyId = ResolveCompanyId(companyId, tenantContext);
            var result = await service.ValidatePreTripInspectionValidityForDispatchAsync(unitId, effectiveCompanyId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("PreTrip_ValidateDispatch");

        preTripGroup.MapGet("/ctpat-inspections", async (
            int? companyId,
            string? trailer,
            int? page,
            int? pageSize,
            ITenantContext tenantContext, IPreTripInspectionService service,
            CancellationToken ct) =>
        {
            var effectiveCompanyId = ResolveCompanyId(companyId, tenantContext);
            var p = page ?? 1;
            var ps = pageSize ?? 20;
            var result = await service.GetSecurity17PointInspectionsAsync(effectiveCompanyId, trailer, p, ps, ct);
            return Results.Ok(result);
        }).WithName("PreTrip_GetSecurity17PointInspections");

        preTripGroup.MapPost("/ctpat-inspections", async (
            RegisterSecurity17PointInspectionDto dto,
            ITenantContext tenantContext, IPreTripInspectionService service,
            CancellationToken ct) =>
        {
            var result = await service.CreateSecurity17PointInspectionAsync(dto, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/pre-trip-inspections/ctpat-inspections/{result.Value.Id}", result.Value) : Results.BadRequest(result.Error);
        }).WithName("PreTrip_RegisterSecurity17PointInspection");

        preTripGroup.MapGet("/checklist-templates", async (
            int? companyId,
            string? vehicleType,
            ITenantContext tenantContext, IPreTripInspectionService service,
            CancellationToken ct) =>
        {
            var effectiveCompanyId = ResolveCompanyId(companyId, tenantContext);
            var result = await service.GetSafetyChecklistTemplatesAsync(effectiveCompanyId, vehicleType, ct);
            return Results.Ok(result);
        }).WithName("PreTrip_GetChecklistTemplates");

        preTripGroup.MapPost("/checklist-templates", async (
            CreateSafetyChecklistTemplateDto dto,
            ITenantContext tenantContext, IPreTripInspectionService service,
            CancellationToken ct) =>
        {
            var result = await service.CreateSafetyChecklistTemplateAsync(dto, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/pre-trip-inspections/checklist-templates/{result.Value.Id}", result.Value) : Results.BadRequest(result.Error);
        }).WithName("PreTrip_CreateChecklistTemplate");

        preTripGroup.MapGet("/checklists", async (
            int? companyId,
            string? unit,
            int? page,
            int? pageSize,
            ITenantContext tenantContext, IPreTripInspectionService service,
            CancellationToken ct) =>
        {
            var effectiveCompanyId = ResolveCompanyId(companyId, tenantContext);
            var p = page ?? 1;
            var ps = pageSize ?? 20;
            var result = await service.GetOperationalSafetyChecklistsAsync(effectiveCompanyId, unit, p, ps, ct);
            return Results.Ok(result);
        }).WithName("PreTrip_GetOperationalChecklists");

        preTripGroup.MapPost("/checklists", async (
            ExecuteOperationalSafetyChecklistDto dto,
            ITenantContext tenantContext, IPreTripInspectionService service,
            CancellationToken ct) =>
        {
            var result = await service.ProcessOperationalSafetyChecklistAsync(dto, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/pre-trip-inspections/checklists/{result.Value.Id}", result.Value) : Results.BadRequest(result.Error);
        }).WithName("PreTrip_ExecuteOperationalChecklist");

        preTripGroup.MapGet("/safety-equipment", async (
            int? companyId,
            string? category,
            ITenantContext tenantContext, IPreTripInspectionService service,
            CancellationToken ct) =>
        {
            var effectiveCompanyId = ResolveCompanyId(companyId, tenantContext);
            var result = await service.GetVehicleSafetyEquipmentAsync(effectiveCompanyId, category, ct);
            return Results.Ok(result);
        }).WithName("PreTrip_GetSafetyEquipment");

        preTripGroup.MapPost("/safety-equipment", async (
            CreateVehicleSafetyEquipmentDto dto,
            ITenantContext tenantContext, IPreTripInspectionService service,
            CancellationToken ct) =>
        {
            var result = await service.CreateVehicleSafetyEquipmentAsync(dto, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/pre-trip-inspections/safety-equipment/{result.Value.Id}", result.Value) : Results.BadRequest(result.Error);
        }).WithName("PreTrip_CreateSafetyEquipment");

        return app;
    }

    private static int ResolveCompanyId(int? companyId, ITenantContext ctx) =>
        companyId.HasValue && companyId.Value > 0 ? companyId.Value : (ctx.CurrentCompanyId > 0 ? ctx.CurrentCompanyId : 1);
}
