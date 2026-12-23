using System.Threading;
using FluentValidation;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Dtos;
using Vortex.Application.Interfaces;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Operations;

public static class FirstMilePickupEndpoints
{
    public static IEndpointRouteBuilder MapFirstMilePickupEndpoints(this IEndpointRouteBuilder app)
    {
        var firstMilePickupGroup = app.MapGroup("/api/v1/first-mile-pickups").WithTags("FirstMilePickup - Recolecciones y Cross-Docking");

        firstMilePickupGroup.MapGet("/summary", async (
            int? companyId,
            ITenantContext tenantContext, IFirstMilePickupService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, tenantContext);
            var result = await service.GetDashboardSummaryAsync(cid, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result);
        }).WithName("GetFirstMilePickupDashboardSummary");

        firstMilePickupGroup.MapGet("/orders", async (
            int? companyId,
            string? status,
            string? search,
            int? pageNumber,
            int? pageSize,
            ITenantContext tenantContext, IFirstMilePickupService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, tenantContext);
            var result = await service.GetPickupOrdersAsync(cid, status, search, pageNumber ?? 1, pageSize ?? 20, ct);
            return Results.Ok(result);
        }).WithName("GetFirstMilePickupOrdersPaged");

        firstMilePickupGroup.MapGet("/orders/{id:int}", async (
            int id,
            int? companyId,
            ITenantContext tenantContext, IFirstMilePickupService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, tenantContext);
            var result = await service.GetPickupOrderByIdAsync(id, cid, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound(result);
        }).WithName("GetFirstMilePickupOrderById");

        firstMilePickupGroup.MapPost("/orders", async (
            CreateFirstMilePickupOrderDto dto,
            IValidator<CreateFirstMilePickupOrderDto> validator,
            ITenantContext tenantContext, IFirstMilePickupService service,
            CancellationToken ct) =>
        {
            var validationResult = await validator.ValidateAsync(dto, ct);
            if (!validationResult.IsValid)
                return Results.ValidationProblem(validationResult.ToDictionary());

            var result = await service.CreatePickupOrderAsync(dto, ct);
            return result.IsSuccess
                ? Results.Created($"/api/v1/first-mile-pickups/orders/{result.Value!.Id}", result.Value)
                : Results.BadRequest(result);
        }).WithName("CreateFirstMilePickupOrder");

        firstMilePickupGroup.MapPost("/packages/{id:int}/scan", async (
            int id,
            int? companyId,
            string? scannedByUser,
            ITenantContext tenantContext, IFirstMilePickupService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, tenantContext);
            var user = string.IsNullOrWhiteSpace(scannedByUser) ? "OPERADOR_SISTEMA" : scannedByUser;
            var result = await service.ScanPackageAtPickupAsync(id, cid, user, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result);
        }).WithName("ScanPackageAtPickup");

        firstMilePickupGroup.MapPost("/orders/{id:int}/complete", async (
            int id,
            CompletePickupOrderDto dto,
            IValidator<CompletePickupOrderDto> validator,
            int? companyId,
            ITenantContext tenantContext, IFirstMilePickupService service,
            CancellationToken ct) =>
        {
            if (dto.Id != id)
                dto = dto with { Id = id };

            var validationResult = await validator.ValidateAsync(dto, ct);
            if (!validationResult.IsValid)
                return Results.ValidationProblem(validationResult.ToDictionary());

            var cid = ResolveCompanyId(companyId, tenantContext);
            var result = await service.CompletePickupOrderAsync(dto, cid, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result);
        }).WithName("CompleteFirstMilePickupOrder");

        firstMilePickupGroup.MapPost("/orders/{id:int}/cancel", async (
            int id,
            CancelFirstMilePickupDto dto,
            IValidator<CancelFirstMilePickupDto> validator,
            int? companyId,
            ITenantContext tenantContext, IFirstMilePickupService service,
            CancellationToken ct) =>
        {
            var validationResult = await validator.ValidateAsync(dto, ct);
            if (!validationResult.IsValid)
                return Results.ValidationProblem(validationResult.ToDictionary());

            var cid = ResolveCompanyId(companyId, tenantContext);
            var result = await service.CancelPickupOrderAsync(id, cid, dto.CancelledByUser, dto.Reason, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result);
        }).WithName("CancelFirstMilePickupOrder");

        firstMilePickupGroup.MapGet("/cross-dock-manifests", async (
            int? companyId,
            string? status,
            int? pageNumber,
            int? pageSize,
            ITenantContext tenantContext, IFirstMilePickupService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, tenantContext);
            var result = await service.GetCrossDockManifestsAsync(cid, status, pageNumber ?? 1, pageSize ?? 20, ct);
            return Results.Ok(result);
        }).WithName("GetCrossDockManifestsPaged");

        firstMilePickupGroup.MapPost("/cross-dock-manifests", async (
            CreateCrossDockHubConsolidationDto dto,
            IValidator<CreateCrossDockHubConsolidationDto> validator,
            ITenantContext tenantContext, IFirstMilePickupService service,
            CancellationToken ct) =>
        {
            var validationResult = await validator.ValidateAsync(dto, ct);
            if (!validationResult.IsValid)
                return Results.ValidationProblem(validationResult.ToDictionary());

            var result = await service.CreateCrossDockManifestAsync(dto, ct);
            return result.IsSuccess
                ? Results.Created($"/api/v1/first-mile-pickups/cross-dock-manifests/{result.Value!.Id}", result.Value)
                : Results.BadRequest(result);
        }).WithName("CreateCrossDockManifest");

        firstMilePickupGroup.MapPost("/cross-dock-manifests/{id:int}/update-status", async (
            int id,
            UpdateCrossDockStatusDto dto,
            IValidator<UpdateCrossDockStatusDto> validator,
            int? companyId,
            ITenantContext tenantContext, IFirstMilePickupService service,
            CancellationToken ct) =>
        {
            if (dto.Id != id)
                dto = dto with { Id = id };

            var validationResult = await validator.ValidateAsync(dto, ct);
            if (!validationResult.IsValid)
                return Results.ValidationProblem(validationResult.ToDictionary());

            var cid = ResolveCompanyId(companyId, tenantContext);
            var result = await service.UpdateCrossDockStatusAsync(dto, cid, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result);
        }).WithName("UpdateCrossDockManifestStatus");

        firstMilePickupGroup.MapPost("/incidents", async (
            ReportPickupIncidentDto dto,
            IValidator<ReportPickupIncidentDto> validator,
            int? companyId,
            ITenantContext tenantContext, IFirstMilePickupService service,
            CancellationToken ct) =>
        {
            var validationResult = await validator.ValidateAsync(dto, ct);
            if (!validationResult.IsValid)
                return Results.ValidationProblem(validationResult.ToDictionary());

            var cid = ResolveCompanyId(companyId, tenantContext);
            var result = await service.ReportIncidentAsync(dto, cid, ct);
            return result.IsSuccess
                ? Results.Created($"/api/v1/first-mile-pickups/incidents/{result.Value!.Id}", result.Value)
                : Results.BadRequest(result);
        }).WithName("ReportPickupIncident");

        firstMilePickupGroup.MapGet("/tariff-agreements", async (
            int? companyId,
            string? search,
            int? pageNumber,
            int? pageSize,
            ITenantContext tenantContext, IFirstMilePickupService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, tenantContext);
            var result = await service.GetTariffAgreementsAsync(cid, search, pageNumber ?? 1, pageSize ?? 20, ct);
            return Results.Ok(result);
        }).WithName("GetPickupTariffAgreementsPaged");

        firstMilePickupGroup.MapPost("/tariff-agreements", async (
            CreatePickupZoneTariffAgreementDto dto,
            IValidator<CreatePickupZoneTariffAgreementDto> validator,
            ITenantContext tenantContext, IFirstMilePickupService service,
            CancellationToken ct) =>
        {
            var validationResult = await validator.ValidateAsync(dto, ct);
            if (!validationResult.IsValid)
                return Results.ValidationProblem(validationResult.ToDictionary());

            var result = await service.CreateTariffAgreementAsync(dto, ct);
            return result.IsSuccess
                ? Results.Created($"/api/v1/first-mile-pickups/tariff-agreements/{result.Value!.Id}", result.Value)
                : Results.BadRequest(result);
        }).WithName("CreatePickupTariffAgreement");

        return app;
    }

    private static int ResolveCompanyId(int? companyId, ITenantContext ctx) =>
        companyId.HasValue && companyId.Value > 0 ? companyId.Value : (ctx.CurrentCompanyId > 0 ? ctx.CurrentCompanyId : 1);
}
