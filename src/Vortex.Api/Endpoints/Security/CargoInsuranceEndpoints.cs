using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Dtos;
using Vortex.Application.Interfaces;
using Vortex.Common.Results;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Security;

public static partial class CargoInsuranceEndpoints
{
    public static IEndpointRouteBuilder MapCargoInsuranceEndpoints(this IEndpointRouteBuilder app)
    {
        var insuranceGroup = app.MapGroup("/api/v1/cargo-insurance").WithTags("Cargo Insurance & Siniestros Claims");

        insuranceGroup.MapGet("/dashboard", async (
            int? companyId,
            ITenantContext tenantContext, ICargoInsuranceService service,
            CancellationToken ct) =>
        {
            var compId = ResolveCompanyId(companyId, tenantContext);
            var result = await service.GetDashboardSummaryAsync(compId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result);
        }).WithName("GetCargoInsuranceDashboardSummary");

        insuranceGroup.MapGet("/policies", async (
            int? companyId,
            int? page,
            int? pageSize,
            string? status,
            ITenantContext tenantContext, ICargoInsuranceService service,
            CancellationToken ct) =>
        {
            var compId = ResolveCompanyId(companyId, tenantContext);
            var result = await service.GetPoliciesAsync(compId, page ?? 1, pageSize ?? 20, status, ct);
            return Results.Ok(result);
        }).WithName("GetVehicleCargoInsurancePolicies");

        insuranceGroup.MapGet("/policies/{id:int}", async (
            int id,
            int? companyId,
            ITenantContext tenantContext, ICargoInsuranceService service,
            CancellationToken ct) =>
        {
            var compId = ResolveCompanyId(companyId, tenantContext);
            var result = await service.GetPolicyByIdAsync(id, compId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound(result);
        }).WithName("GetVehicleCargoInsurancePolicyById");

        insuranceGroup.MapPost("/policies", async (
            CreateVehicleCargoInsurancePolicyDto dto,
            int? companyId,
            ITenantContext tenantContext, ICargoInsuranceService service,
            CancellationToken ct) =>
        {
            var compId = ResolveCompanyId(companyId, tenantContext);
            var result = await service.CreatePolicyAsync(dto, compId, "ADMIN_SEGUROS", ct);
            return result.IsSuccess ? Results.Created($"/api/v1/cargo-insurance/policies/{result.Value.Id}", result.Value) : Results.BadRequest(result);
        }).WithName("CreateVehicleCargoInsurancePolicy");

        insuranceGroup.MapGet("/siniestros", async (
            int? companyId,
            int? page,
            int? pageSize,
            string? status,
            ITenantContext tenantContext, ICargoInsuranceService service,
            CancellationToken ct) =>
        {
            var compId = ResolveCompanyId(companyId, tenantContext);
            var result = await service.GetSiniestrosAsync(compId, page ?? 1, pageSize ?? 20, status, ct);
            return Results.Ok(result);
        }).WithName("GetAccidentSiniestroRecords");

        insuranceGroup.MapGet("/siniestros/{id:int}", async (
            int id,
            int? companyId,
            ITenantContext tenantContext, ICargoInsuranceService service,
            CancellationToken ct) =>
        {
            var compId = ResolveCompanyId(companyId, tenantContext);
            var result = await service.GetSiniestroByIdAsync(id, compId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound(result);
        }).WithName("GetAccidentSiniestroRecordById");

        insuranceGroup.MapPost("/siniestros", async (
            CreateAccidentSiniestroRecordDto dto,
            int? companyId,
            ITenantContext tenantContext, ICargoInsuranceService service,
            CancellationToken ct) =>
        {
            var compId = ResolveCompanyId(companyId, tenantContext);
            var result = await service.CreateSiniestroAsync(dto, compId, "CABINA_SINIESTROS", ct);
            return result.IsSuccess ? Results.Created($"/api/v1/cargo-insurance/siniestros/{result.Value.Id}", result.Value) : Results.BadRequest(result);
        }).WithName("CreateAccidentSiniestroRecord");

        insuranceGroup.MapPost("/adjuster-assessments", async (
            RegisterAdjusterAssessmentDto dto,
            int? companyId,
            ITenantContext tenantContext, ICargoInsuranceService service,
            CancellationToken ct) =>
        {
            var compId = ResolveCompanyId(companyId, tenantContext);
            var result = await service.CreateAdjusterAssessmentAsync(dto, compId, "PERITO_SEGUROS", ct);
            return result.IsSuccess ? Results.Created($"/api/v1/cargo-insurance/adjuster-assessments/{result.Value.Id}", result.Value) : Results.BadRequest(result);
        }).WithName("RegisterAdjusterAssessment");

        insuranceGroup.MapGet("/claims", async (
            int? companyId,
            int? page,
            int? pageSize,
            string? status,
            ITenantContext tenantContext, ICargoInsuranceService service,
            CancellationToken ct) =>
        {
            var compId = ResolveCompanyId(companyId, tenantContext);
            var result = await service.GetCargoClaimsAsync(compId, page ?? 1, pageSize ?? 20, status, ct);
            return Results.Ok(result);
        }).WithName("GetCargoDamageClaims");

        insuranceGroup.MapPost("/claims", async (
            CreateCargoDamageClaimRecordDto dto,
            int? companyId,
            ITenantContext tenantContext, ICargoInsuranceService service,
            CancellationToken ct) =>
        {
            var compId = ResolveCompanyId(companyId, tenantContext);
            var result = await service.CreateCargoDamageClaimAsync(dto, compId, "ATENCION_CLIENTES", ct);
            return result.IsSuccess ? Results.Created($"/api/v1/cargo-insurance/claims/{result.Value.Id}", result.Value) : Results.BadRequest(result);
        }).WithName("CreateCargoDamageClaim");

        insuranceGroup.MapPost("/claims/{id:int}/resolve", async (
            int id,
            ResolveCargoDamageClaimRequestDto request,
            int? companyId,
            ITenantContext tenantContext, ICargoInsuranceService service,
            CancellationToken ct) =>
        {
            var compId = ResolveCompanyId(companyId, tenantContext);
            var result = await service.ResolveCargoDamageClaimAsync(id, request.ResolutionType, request.Notes, compId, "JURIDICO_SEGUROS", ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result);
        }).WithName("ResolveCargoDamageClaim");

        insuranceGroup.MapGet("/indemnifications", async (
            int? companyId,
            int? page,
            int? pageSize,
            ITenantContext tenantContext, ICargoInsuranceService service,
            CancellationToken ct) =>
        {
            var compId = ResolveCompanyId(companyId, tenantContext);
            var result = await service.GetIndemnificationsAsync(compId, page ?? 1, pageSize ?? 20, ct);
            return Results.Ok(result);
        }).WithName("GetInsuranceIndemnifications");

        insuranceGroup.MapPost("/indemnifications", async (
            RegisterIndemnificationRecoveryDto dto,
            int? companyId,
            ITenantContext tenantContext, ICargoInsuranceService service,
            CancellationToken ct) =>
        {
            var compId = ResolveCompanyId(companyId, tenantContext);
            var result = await service.CreateIndemnificationRecoveryAsync(dto, compId, "TESORERIA_RECUPERACIONES", ct);
            return result.IsSuccess ? Results.Created($"/api/v1/cargo-insurance/indemnifications/{result.Value.Id}", result.Value) : Results.BadRequest(result);
        }).WithName("RegisterInsuranceIndemnificationRecovery");

        MapReclamacionesLegacyParity(insuranceGroup);
        MapWave03RoadAccidentsLegacyParity(insuranceGroup);

        return app;
    }

    private static int ResolveCompanyId(int? companyId, ITenantContext ctx) =>
        companyId.HasValue && companyId.Value > 0 ? companyId.Value : (ctx.CurrentCompanyId > 0 ? ctx.CurrentCompanyId : 1);
}
