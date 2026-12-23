using System.Linq;
using System.Threading;
using FluentValidation;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Features.FleetEquipmentTaxonomy.DTOs;
using Vortex.Application.Features.FleetEquipmentTaxonomy.Services;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Fleet;

public static partial class FleetEquipmentTaxonomyEndpoints
{
    private static void MapPerformanceCategoriesParity(RouteGroupBuilder fleetTaxonomyGroup)
    {
        fleetTaxonomyGroup.MapGet("/performance-categories", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IFleetEquipmentTaxonomyService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var list = await service.GetFuelPerformanceCategoriesAsync(cid, ct);
            return Results.Ok(list);
        }).WithName("FleetTaxonomy_GetPerformanceCategories");

        fleetTaxonomyGroup.MapGet("/performance-categories/{id:int}", async (
            int id,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IFleetEquipmentTaxonomyService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var item = await service.GetFuelPerformanceCategoryByIdAsync(id, cid, ct);
            return item is not null ? Results.Ok(item) : Results.NotFound();
        }).WithName("FleetTaxonomy_GetPerformanceCategoryById");

        fleetTaxonomyGroup.MapPost("/performance-categories", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromBody] SaveFuelPerformanceCategoryRequest request,
            IValidator<SaveFuelPerformanceCategoryRequest> validator,
            ITenantContext tenantContext,
            IFleetEquipmentTaxonomyService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var req = request with { CompanyId = cid, User = tenantContext.CurrentUser ?? request.User };
            var validation = await validator.ValidateAsync(req, ct);
            if (!validation.IsValid)
                return Results.BadRequest(new { errors = validation.Errors.Select(e => e.ErrorMessage) });

            var result = await service.SaveFuelPerformanceCategoryAsync(req, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("FleetTaxonomy_SavePerformanceCategory");

        fleetTaxonomyGroup.MapDelete("/performance-categories/{id:int}", async (
            int id,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IFleetEquipmentTaxonomyService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var result = await service.DeleteFuelPerformanceCategoryAsync(id, cid, tenantContext.CurrentUser ?? "SYSTEM", ct);
            return result.IsSuccess ? Results.Ok(new { message = result.Value }) : Results.BadRequest(new { error = result.Error });
        }).WithName("FleetTaxonomy_DeletePerformanceCategory");
    }
}
