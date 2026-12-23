using System;
using System.Linq;
using System.Threading;
using FluentValidation;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Features.FleetWarrantiesAndDealers.DTOs;
using Vortex.Application.Features.FleetWarrantiesAndDealers.Services;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Fleet;

public static class FleetWarrantiesDealersEndpoints
{
    public static IEndpointRouteBuilder MapFleetWarrantiesDealersEndpoints(this IEndpointRouteBuilder app)
    {
        var fleetWarrantiesGroup = app.MapGroup("/api/v1/fleet-warranties")
            .WithTags("FleetWarrantiesAndDealers - Garantías de Flota OEM, Distribuidores Autorizados y Recuperación de Refacciones");

        fleetWarrantiesGroup.MapGet("/kpis", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext, IFleetWarrantiesAndDealersService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var result = await service.GetKpisAsync(cid, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("FleetWarranties_GetKpis");

        fleetWarrantiesGroup.MapGet("/policies", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromQuery] string? filter,
            ITenantContext tenantContext, IFleetWarrantiesAndDealersService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var result = await service.GetPoliciesAsync(cid, filter, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("FleetWarranties_GetPolicies");

        fleetWarrantiesGroup.MapPost("/policies", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromBody] CreateWarrantyPolicyRequest request,
            IValidator<CreateWarrantyPolicyRequest> validator,
            ITenantContext tenantContext, IFleetWarrantiesAndDealersService service,
            CancellationToken ct) =>
        {
            var cid = companyId ?? companyIdHeader ?? request.CompanyId;
            var req = request with { CompanyId = cid };
            var validation = await validator.ValidateAsync(req, ct);
            if (!validation.IsValid)
                return Results.BadRequest(new { errors = validation.Errors.Select(e => e.ErrorMessage) });

            var result = await service.CreatePolicyAsync(req, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/fleet-warranties/policies/{result.Value.Id}", result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("FleetWarranties_CreatePolicy");

        fleetWarrantiesGroup.MapGet("/claims", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromQuery] string? filter,
            ITenantContext tenantContext, IFleetWarrantiesAndDealersService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var result = await service.GetClaimsAsync(cid, filter, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("FleetWarranties_GetClaims");

        fleetWarrantiesGroup.MapPost("/claims", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromBody] CreateWarrantyClaimRequest request,
            IValidator<CreateWarrantyClaimRequest> validator,
            ITenantContext tenantContext, IFleetWarrantiesAndDealersService service,
            CancellationToken ct) =>
        {
            var cid = companyId ?? companyIdHeader ?? request.CompanyId;
            var req = request with { CompanyId = cid };
            var validation = await validator.ValidateAsync(req, ct);
            if (!validation.IsValid)
                return Results.BadRequest(new { errors = validation.Errors.Select(e => e.ErrorMessage) });

            var result = await service.CreateClaimAsync(req, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/fleet-warranties/claims/{result.Value.Id}", result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("FleetWarranties_CreateClaim");

        fleetWarrantiesGroup.MapPost("/claims/settle", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromBody] SettleWarrantyClaimRequest request,
            IValidator<SettleWarrantyClaimRequest> validator,
            ITenantContext tenantContext, IFleetWarrantiesAndDealersService service,
            CancellationToken ct) =>
        {
            var cid = companyId ?? companyIdHeader ?? request.CompanyId;
            var req = request with { CompanyId = cid };
            var validation = await validator.ValidateAsync(req, ct);
            if (!validation.IsValid)
                return Results.BadRequest(new { errors = validation.Errors.Select(e => e.ErrorMessage) });

            var result = await service.SettleClaimAsync(req, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("FleetWarranties_SettleClaim");

        fleetWarrantiesGroup.MapGet("/dealers", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromQuery] string? filter,
            ITenantContext tenantContext, IFleetWarrantiesAndDealersService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var result = await service.GetDealersAsync(cid, filter, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("FleetWarranties_GetDealers");

        fleetWarrantiesGroup.MapPost("/dealers", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromBody] CreateDealerAgencyRequest request,
            IValidator<CreateDealerAgencyRequest> validator,
            ITenantContext tenantContext, IFleetWarrantiesAndDealersService service,
            CancellationToken ct) =>
        {
            var cid = companyId ?? companyIdHeader ?? request.CompanyId;
            var req = request with { CompanyId = cid };
            var validation = await validator.ValidateAsync(req, ct);
            if (!validation.IsValid)
                return Results.BadRequest(new { errors = validation.Errors.Select(e => e.ErrorMessage) });

            var result = await service.CreateDealerAsync(req, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/fleet-warranties/dealers/{result.Value.Id}", result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("FleetWarranties_CreateDealer");

        fleetWarrantiesGroup.MapGet("/agreements", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromQuery] string? filter,
            ITenantContext tenantContext, IFleetWarrantiesAndDealersService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var result = await service.GetAgreementsAsync(cid, filter, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("FleetWarranties_GetAgreements");

        fleetWarrantiesGroup.MapPost("/agreements", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromBody] CreateServiceAgreementRequest request,
            IValidator<CreateServiceAgreementRequest> validator,
            ITenantContext tenantContext, IFleetWarrantiesAndDealersService service,
            CancellationToken ct) =>
        {
            var cid = companyId ?? companyIdHeader ?? request.CompanyId;
            var req = request with { CompanyId = cid };
            var validation = await validator.ValidateAsync(req, ct);
            if (!validation.IsValid)
                return Results.BadRequest(new { errors = validation.Errors.Select(e => e.ErrorMessage) });

            var result = await service.CreateAgreementAsync(req, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/fleet-warranties/agreements/{result.Value.Id}", result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("FleetWarranties_CreateAgreement");

        fleetWarrantiesGroup.MapGet("/recovered-parts", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromQuery] string? filter,
            ITenantContext tenantContext, IFleetWarrantiesAndDealersService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var result = await service.GetRecoveredPartsAsync(cid, filter, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("FleetWarranties_GetRecoveredParts");

        fleetWarrantiesGroup.MapPost("/recovered-parts", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromBody] CreateRecoveredPartRequest request,
            IValidator<CreateRecoveredPartRequest> validator,
            ITenantContext tenantContext, IFleetWarrantiesAndDealersService service,
            CancellationToken ct) =>
        {
            var cid = companyId ?? companyIdHeader ?? request.CompanyId;
            var req = request with { CompanyId = cid };
            var validation = await validator.ValidateAsync(req, ct);
            if (!validation.IsValid)
                return Results.BadRequest(new { errors = validation.Errors.Select(e => e.ErrorMessage) });

            var result = await service.CreateRecoveredPartAsync(req, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/fleet-warranties/recovered-parts/{result.Value.Id}", result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("FleetWarranties_CreateRecoveredPart");

        fleetWarrantiesGroup.MapPost("/recovered-parts/inspect", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromBody] InspectRecoveredPartRequest request,
            IValidator<InspectRecoveredPartRequest> validator,
            ITenantContext tenantContext, IFleetWarrantiesAndDealersService service,
            CancellationToken ct) =>
        {
            var cid = companyId ?? companyIdHeader ?? request.CompanyId;
            var req = request with { CompanyId = cid };
            var validation = await validator.ValidateAsync(req, ct);
            if (!validation.IsValid)
                return Results.BadRequest(new { errors = validation.Errors.Select(e => e.ErrorMessage) });

            var result = await service.InspectRecoveredPartAsync(req, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("FleetWarranties_InspectRecoveredPart");

        fleetWarrantiesGroup.MapGet("/vin-assignments", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromQuery] string? filter,
            ITenantContext tenantContext, IFleetWarrantiesAndDealersService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var result = await service.GetVinAssignmentsAsync(cid, filter, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("FleetWarranties_GetVinAssignments");

        fleetWarrantiesGroup.MapPost("/vin-assignments", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromBody] CreateVinAssignmentRequest request,
            IValidator<CreateVinAssignmentRequest> validator,
            ITenantContext tenantContext, IFleetWarrantiesAndDealersService service,
            CancellationToken ct) =>
        {
            var cid = companyId ?? companyIdHeader ?? request.CompanyId;
            var req = request with { CompanyId = cid };
            var validation = await validator.ValidateAsync(req, ct);
            if (!validation.IsValid)
                return Results.BadRequest(new { errors = validation.Errors.Select(e => e.ErrorMessage) });

            var result = await service.CreateVinAssignmentAsync(req, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/fleet-warranties/vin-assignments/{result.Value.Id}", result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("FleetWarranties_CreateVinAssignment");

        FleetWarrantiesDealersEndpointsLegacyParity.MapDealersLegacyParity(fleetWarrantiesGroup);
        FleetWarrantiesDealersEndpointsWarrantyParity.MapWarrantyLegacyParity(fleetWarrantiesGroup);

        return app;
    }

    private static int ResolveCompanyId(int? companyId, int? companyIdHeader, ITenantContext ctx) =>
        companyId ?? companyIdHeader ?? (ctx.CurrentCompanyId > 0 ? ctx.CurrentCompanyId : 1);
}
