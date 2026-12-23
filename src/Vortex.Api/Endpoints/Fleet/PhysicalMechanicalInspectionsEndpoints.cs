using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Tenancy;
using PhysInsp = Vortex.Application.Features.PhysicalInspection;

namespace Vortex.Api.Endpoints.Fleet;

public static partial class PhysicalMechanicalInspectionsEndpoints
{
    public static IEndpointRouteBuilder MapPhysicalMechanicalInspectionsEndpoints(this IEndpointRouteBuilder app)
    {
        var physInspGroup = app.MapGroup("/api/v1/physical-mechanical-inspections").WithTags("PhysicalMechanicalInspections");

        physInspGroup.MapGet("/formats", async (int? companyId, PhysInsp.IPhysicalInspectionService service, ITenantContext tenant, CancellationToken ct) =>
        {
            int effectiveCompanyId = ResolveEffectiveCompanyId(companyId, tenant);
            var result = await service.GetFormatsAsync(effectiveCompanyId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("PhysicalInspection_GetFormats");

        physInspGroup.MapPost("/formats", async (PhysInsp.CreatePhysicalInspectionFormatCommand command, int? companyId, PhysInsp.IPhysicalInspectionService service, ITenantContext tenant, CancellationToken ct) =>
        {
            int effectiveCompanyId = ResolveEffectiveCompanyId(companyId, tenant);
            var result = await service.CreateFormatAsync(effectiveCompanyId, command, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/physical-mechanical-inspections/formats/{result.Value.Id}", result.Value) : Results.BadRequest(result.Error);
        }).WithName("PhysicalInspection_CreateFormat");

        physInspGroup.MapGet("/inspections", async (int? companyId, int? page, int? pageSize, string? searchTerm, PhysInsp.IPhysicalInspectionService service, ITenantContext tenant, CancellationToken ct) =>
        {
            int effectiveCompanyId = ResolveEffectiveCompanyId(companyId, tenant);
            var result = await service.GetInspectionsPagedAsync(effectiveCompanyId, page ?? 1, pageSize ?? 10, searchTerm, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("PhysicalInspection_GetInspections");

        physInspGroup.MapGet("/inspections/{id:int}", async (int id, int? companyId, PhysInsp.IPhysicalInspectionService service, ITenantContext tenant, CancellationToken ct) =>
        {
            int effectiveCompanyId = ResolveEffectiveCompanyId(companyId, tenant);
            var result = await service.GetInspectionByIdAsync(id, effectiveCompanyId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound(result.Error);
        }).WithName("PhysicalInspection_GetInspectionById");

        physInspGroup.MapPost("/inspections", async (PhysInsp.CreatePhysicalMechanicalInspectionCommand command, int? companyId, PhysInsp.IPhysicalInspectionService service, ITenantContext tenant, CancellationToken ct) =>
        {
            int effectiveCompanyId = ResolveEffectiveCompanyId(companyId, tenant);
            var result = await service.CreateInspectionAsync(effectiveCompanyId, command, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/physical-mechanical-inspections/inspections/{result.Value.Id}", result.Value) : Results.BadRequest(result.Error);
        }).WithName("PhysicalInspection_CreateInspection");

        physInspGroup.MapGet("/pre-trips", async (int? companyId, int? page, int? pageSize, string? searchTerm, PhysInsp.IPhysicalInspectionService service, ITenantContext tenant, CancellationToken ct) =>
        {
            int effectiveCompanyId = ResolveEffectiveCompanyId(companyId, tenant);
            var result = await service.GetPreTripsPagedAsync(effectiveCompanyId, page ?? 1, pageSize ?? 10, searchTerm, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("PhysicalInspection_GetPreTrips");

        physInspGroup.MapGet("/pre-trips/{id:int}", async (int id, int? companyId, PhysInsp.IPhysicalInspectionService service, ITenantContext tenant, CancellationToken ct) =>
        {
            int effectiveCompanyId = ResolveEffectiveCompanyId(companyId, tenant);
            var result = await service.GetPreTripByIdAsync(id, effectiveCompanyId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound(result.Error);
        }).WithName("PhysicalInspection_GetPreTripById");

        physInspGroup.MapPost("/pre-trips", async (PhysInsp.CreatePreTripInspectionRecordCommand command, int? companyId, PhysInsp.IPhysicalInspectionService service, ITenantContext tenant, CancellationToken ct) =>
        {
            int effectiveCompanyId = ResolveEffectiveCompanyId(companyId, tenant);
            var result = await service.CreatePreTripAsync(effectiveCompanyId, command, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/physical-mechanical-inspections/pre-trips/{result.Value.Id}", result.Value) : Results.BadRequest(result.Error);
        }).WithName("PhysicalInspection_CreatePreTrip");

        physInspGroup.MapPost("/inspections/{id:int}/evidences", async (int id, PhysInsp.CreateInspectionDamageEvidenceCommand command, int? companyId, PhysInsp.IPhysicalInspectionService service, ITenantContext tenant, CancellationToken ct) =>
        {
            int effectiveCompanyId = ResolveEffectiveCompanyId(companyId, tenant);
            var result = await service.CreateDamageEvidenceAsync(effectiveCompanyId, id, command, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/physical-mechanical-inspections/inspections/{id}/evidences/{result.Value.Id}", result.Value) : Results.BadRequest(result.Error);
        }).WithName("PhysicalInspection_AddEvidence");

        physInspGroup.MapGet("/inspections/{id:int}/evidences", async (int id, int? companyId, PhysInsp.IPhysicalInspectionService service, ITenantContext tenant, CancellationToken ct) =>
        {
            int effectiveCompanyId = ResolveEffectiveCompanyId(companyId, tenant);
            var result = await service.GetDamageEvidencesByInspectionAsync(id, effectiveCompanyId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("PhysicalInspection_GetEvidences");

        physInspGroup.MapPost("/verify-tire-pressure", async (PhysInsp.VerifyTirePressureCommand command, int? companyId, PhysInsp.IPhysicalInspectionService service, ITenantContext tenant, CancellationToken ct) =>
        {
            int effectiveCompanyId = ResolveEffectiveCompanyId(companyId, tenant);
            var result = await service.VerifyTirePressureAsync(effectiveCompanyId, command, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("PhysicalInspection_VerifyTirePressure");

        physInspGroup.MapGet("/dashboard-summary", async (int? companyId, PhysInsp.IPhysicalInspectionService service, ITenantContext tenant, CancellationToken ct) =>
        {
            int effectiveCompanyId = ResolveEffectiveCompanyId(companyId, tenant);
            var result = await service.GetDashboardSummaryAsync(effectiveCompanyId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("PhysicalInspection_GetDashboardSummary");

        MapUnitControlParityEndpoints(physInspGroup);
        MapPreTripLegacyParityEndpoints(physInspGroup);

        return app;
    }
    private static int ResolveEffectiveCompanyId(int? companyId, ITenantContext tenant) =>
        companyId ?? (tenant.CurrentCompanyId != 0 ? tenant.CurrentCompanyId : 0);
}
