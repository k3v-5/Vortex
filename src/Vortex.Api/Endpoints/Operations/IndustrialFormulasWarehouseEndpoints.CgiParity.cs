using System.Linq;
using System.Security.Claims;
using System.Threading;
using FluentValidation;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Features.IndustrialFormulasWarehouse.Dtos;
using Vortex.Application.Features.IndustrialFormulasWarehouse.Services;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Operations;

public static partial class IndustrialFormulasWarehouseEndpoints
{
    private static void MapCgiLegacyParity(RouteGroupBuilder industrialWarehouseGroup)
    {
        industrialWarehouseGroup.MapGet("/cgi-cards/{id:int}", async (
            int id,
            [FromQuery] int? companyId,
            ITenantContext tenantContext,
            IIndustrialFormulasWarehouseService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, tenantContext);
            var result = await service.GetCgiCardByIdAsync(id, cid, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound(new { error = result.Error });
        }).WithName("IndustrialFormulasWarehouse_GetCgiCardById");

        industrialWarehouseGroup.MapPost("/cgi-cards/legacy-save", async (
            [FromQuery] int? companyId,
            [FromBody] SaveLegacyWarrantyCardCgiRequest request,
            IValidator<SaveLegacyWarrantyCardCgiRequest> validator,
            ITenantContext tenantContext,
            IIndustrialFormulasWarehouseService service,
            ClaimsPrincipal user,
            CancellationToken ct) =>
        {
            var validation = await validator.ValidateAsync(request, ct);
            if (!validation.IsValid)
                return Results.BadRequest(new { errors = validation.Errors.Select(e => e.ErrorMessage) });

            var cid = ResolveCompanyId(companyId, tenantContext);
            var username = user.Identity?.Name ?? tenantContext.CurrentUser ?? "SYSTEM";
            var result = await service.SaveLegacyCgiCardAsync(cid, request, username, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("IndustrialFormulasWarehouse_SaveLegacyCgiCard");

        industrialWarehouseGroup.MapDelete("/cgi-cards/{id:int}", async (
            int id,
            [FromQuery] int? companyId,
            ITenantContext tenantContext,
            IIndustrialFormulasWarehouseService service,
            ClaimsPrincipal user,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, tenantContext);
            var username = user.Identity?.Name ?? tenantContext.CurrentUser ?? "SYSTEM";
            var result = await service.DeleteLegacyCgiCardAsync(cid, id, username, ct);
            return result.IsSuccess ? Results.Ok(new { message = result.Value }) : Results.BadRequest(new { error = result.Error });
        }).WithName("IndustrialFormulasWarehouse_DeleteLegacyCgiCard");
    }
}
