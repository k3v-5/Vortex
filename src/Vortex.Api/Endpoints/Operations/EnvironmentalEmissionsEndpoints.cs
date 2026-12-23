using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Dtos;
using Vortex.Application.Interfaces;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Operations;

public static class EnvironmentalEmissionsEndpoints
{
    public static IEndpointRouteBuilder MapEnvironmentalEmissionsEndpoints(this IEndpointRouteBuilder app)
    {
        var emissionsGroup = app.MapGroup("/api/v1/environmental-emissions").WithTags("Environmental Emissions & Carbon Footprint");

        emissionsGroup.MapGet("/dashboard-summary", async (
            int? companyId,
            ITenantContext tenantContext, IEnvironmentalEmissionsService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, tenantContext);
            var result = await service.GetDashboardSummaryAsync(cid, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result);
        }).WithName("GetEnvironmentalEmissionsDashboardSummary");

        emissionsGroup.MapGet("/verifications", async (
            int? companyId,
            int? vehicleId,
            string? period,
            ITenantContext tenantContext, IEnvironmentalEmissionsService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, tenantContext);
            var result = await service.GetVerificationsAsync(cid, vehicleId, period, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result);
        }).WithName("GetVehicleEnvironmentalVerifications");

        emissionsGroup.MapPost("/verifications", async (
            int? companyId,
            CreateEnvironmentalVerificationDto dto,
            ITenantContext tenantContext, IEnvironmentalEmissionsService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, tenantContext);
            var result = await service.CreateVerificationAsync(cid, dto, ct);
            return result.IsSuccess
                ? Results.Created($"/api/v1/environmental-emissions/verifications/{result.Value.Id}", result.Value)
                : Results.BadRequest(result);
        }).WithName("RegisterVehicleEnvironmentalVerification");

        emissionsGroup.MapGet("/smartway-assessments", async (
            int? companyId,
            int? year,
            ITenantContext tenantContext, IEnvironmentalEmissionsService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, tenantContext);
            var result = await service.GetSmartWayAssessmentsAsync(cid, year, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result);
        }).WithName("GetEficienciaAssessments");

        emissionsGroup.MapPost("/smartway-assessments", async (
            int? companyId,
            CreateSmartWayAssessmentDto dto,
            ITenantContext tenantContext, IEnvironmentalEmissionsService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, tenantContext);
            var result = await service.CreateSmartWayAssessmentAsync(cid, dto, ct);
            return result.IsSuccess
                ? Results.Created($"/api/v1/environmental-emissions/smartway-assessments/{result.Value.Id}", result.Value)
                : Results.BadRequest(result);
        }).WithName("RegisterEficienciaAssessment");

        emissionsGroup.MapGet("/carbon-footprint", async (
            int? companyId,
            int? vehicleId,
            ITenantContext tenantContext, IEnvironmentalEmissionsService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, tenantContext);
            var result = await service.GetTripCarbonFootprintAsync(cid, vehicleId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result);
        }).WithName("GetTripCarbonFootprintEmissions");

        emissionsGroup.MapPost("/carbon-footprint/calculate", async (
            int? companyId,
            CalculateTripCarbonFootprintDto dto,
            ITenantContext tenantContext, IEnvironmentalEmissionsService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, tenantContext);
            var result = await service.CalculateTripCarbonFootprintAsync(cid, dto, ct);
            return result.IsSuccess
                ? Results.Created($"/api/v1/environmental-emissions/carbon-footprint/{result.Value.Id}", result.Value)
                : Results.BadRequest(result);
        }).WithName("CalculateTripCarbonFootprint");

        emissionsGroup.MapGet("/insurance-offsets", async (
            int? companyId,
            ITenantContext tenantContext, IEnvironmentalEmissionsService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, tenantContext);
            var result = await service.GetInsuranceAndOffsetsAsync(cid, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result);
        }).WithName("GetEnvironmentalInsuranceAndOffsets");

        emissionsGroup.MapPost("/insurance-offsets", async (
            int? companyId,
            CreateEnvironmentalInsuranceOffsetDto dto,
            ITenantContext tenantContext, IEnvironmentalEmissionsService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, tenantContext);
            var result = await service.CreateInsuranceAndOffsetAsync(cid, dto, ct);
            return result.IsSuccess
                ? Results.Created($"/api/v1/environmental-emissions/insurance-offsets/{result.Value.Id}", result.Value)
                : Results.BadRequest(result);
        }).WithName("RegisterEnvironmentalInsuranceAndOffset");

        return app;
    }

    private static int ResolveCompanyId(int? companyId, ITenantContext ctx) =>
        companyId.HasValue && companyId.Value > 0 ? companyId.Value : (ctx.CurrentCompanyId > 0 ? ctx.CurrentCompanyId : 1);
}
