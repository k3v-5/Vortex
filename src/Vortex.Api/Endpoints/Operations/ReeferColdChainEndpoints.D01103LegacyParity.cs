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

public static partial class ReeferColdChainEndpoints
{
    private static void MapReeferD01103LegacyParityEndpoints(RouteGroupBuilder group)
    {
        group.MapPut("/legacy/assets/{id:int}", async (
            int id,
            UpdateReeferUnitAssetLegacyRequest req,
            int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IValidator<UpdateReeferUnitAssetLegacyRequest> validator,
            IReeferColdChainService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, req.CompanyId, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "CompanyId requerido." });

            var clean = req with { Id = id, CompanyId = cid, User = EndpointTenantResolver.ResolveActor(req.User, tenantContext) };
            var validationError = await EndpointTenantResolver.ValidateRequestAsync(validator, clean, ct);
            if (validationError != null) return validationError;

            var res = await service.UpdateReeferUnitAssetLegacyAsync(clean, cid, clean.User!, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        });

        group.MapDelete("/legacy/assets/{id:int}", async (
            int id,
            int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            string? user,
            ITenantContext tenantContext,
            IReeferColdChainService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "CompanyId requerido." });

            var res = await service.DeleteReeferUnitAssetLegacyAsync(id, cid, EndpointTenantResolver.ResolveActor(user, tenantContext), ct);
            return res.IsSuccess ? Results.Ok(new { message = res.Value }) : EndpointTenantResolver.MapFailure(res);
        });

        group.MapGet("/legacy/subtype-classes", async (
            int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IReeferColdChainService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "CompanyId requerido." });

            var res = await service.GetUnitSubTypeClassesLegacyAsync(cid, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        });

        group.MapPost("/legacy/subtype-classes", async (
            SaveFleetUnitSubTypeClassLegacyRequest req,
            int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IValidator<SaveFleetUnitSubTypeClassLegacyRequest> validator,
            IReeferColdChainService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, req.CompanyId, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "CompanyId requerido." });

            var clean = req with { CompanyId = cid, User = EndpointTenantResolver.ResolveActor(req.User, tenantContext) };
            var validationError = await EndpointTenantResolver.ValidateRequestAsync(validator, clean, ct);
            if (validationError != null) return validationError;

            var res = await service.SaveUnitSubTypeClassLegacyAsync(clean, cid, clean.User!, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res, notFoundOnMissing: req.Id > 0);
        });

        group.MapDelete("/legacy/subtype-classes/{id:int}", async (
            int id,
            int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            string? user,
            ITenantContext tenantContext,
            IReeferColdChainService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "CompanyId requerido." });

            var res = await service.DeleteUnitSubTypeClassLegacyAsync(id, cid, EndpointTenantResolver.ResolveActor(user, tenantContext), ct);
            return res.IsSuccess ? Results.Ok(new { message = res.Value }) : EndpointTenantResolver.MapFailure(res);
        });

        group.MapGet("/legacy/subtypes", async (
            int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            bool? onlyRefrigerated,
            ITenantContext tenantContext,
            IReeferColdChainService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "CompanyId requerido." });

            var res = await service.GetReeferUnitSubTypesLegacyAsync(cid, onlyRefrigerated ?? true, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        });

        group.MapPost("/legacy/subtypes", async (
            SaveReeferUnitSubTypeLegacyRequest req,
            int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IValidator<SaveReeferUnitSubTypeLegacyRequest> validator,
            IReeferColdChainService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, req.CompanyId, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "CompanyId requerido." });

            var clean = req with { CompanyId = cid, User = EndpointTenantResolver.ResolveActor(req.User, tenantContext) };
            var validationError = await EndpointTenantResolver.ValidateRequestAsync(validator, clean, ct);
            if (validationError != null) return validationError;

            var res = await service.SaveReeferUnitSubTypeLegacyAsync(clean, cid, clean.User!, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res, notFoundOnMissing: req.Id > 0);
        });

        group.MapDelete("/legacy/subtypes/{id:int}", async (
            int id,
            int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            string? user,
            ITenantContext tenantContext,
            IReeferColdChainService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "CompanyId requerido." });

            var res = await service.DeleteReeferUnitSubTypeLegacyAsync(id, cid, EndpointTenantResolver.ResolveActor(user, tenantContext), ct);
            return res.IsSuccess ? Results.Ok(new { message = res.Value }) : EndpointTenantResolver.MapFailure(res);
        });
    }
}
