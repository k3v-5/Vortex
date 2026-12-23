using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Dtos;
using Vortex.Application.Services;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Payroll;

public static partial class SavingsCafeteriaEndpoints
{
    private static void MapDiningMenuLegacyParity(RouteGroupBuilder savingsCafeteriaGroup)
    {
        savingsCafeteriaGroup.MapGet("/cafeteria/dining-menu/legacy", async (
            [FromQuery] int? companyId,
            IEmployeeSavingsAndCafeteriaService service,
            ITenantContext tenant,
            CancellationToken ct) =>
        {
            int cid = companyId ?? (tenant.CurrentCompanyId != 0 ? tenant.CurrentCompanyId : 0);
            if (cid <= 0)
            {
                return Results.BadRequest(new { error = "Empresa requerida." });
            }

            var result = await service.ListDiningMenuItemsLegacyAsync(cid, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("SavingsCafeteria_ListDiningMenuItemsLegacy");

        savingsCafeteriaGroup.MapGet("/cafeteria/dining-menu/legacy/{id:int}", async (
            int id,
            [FromQuery] int? companyId,
            IEmployeeSavingsAndCafeteriaService service,
            ITenantContext tenant,
            CancellationToken ct) =>
        {
            int cid = companyId ?? (tenant.CurrentCompanyId != 0 ? tenant.CurrentCompanyId : 0);
            if (cid <= 0)
            {
                return Results.BadRequest(new { error = "Empresa requerida." });
            }

            var result = await service.GetDiningMenuItemLegacyByIdAsync(id, cid, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound(new { error = result.Error });
        }).WithName("SavingsCafeteria_GetDiningMenuItemLegacyById");

        savingsCafeteriaGroup.MapPost("/cafeteria/dining-menu/legacy", async (
            [FromBody] SaveCafeteriaDiningMenuItemRequest request,
            [FromQuery] int? companyId,
            IEmployeeSavingsAndCafeteriaService service,
            ITenantContext tenant,
            CancellationToken ct) =>
        {
            int cid = companyId ?? (tenant.CurrentCompanyId != 0 ? tenant.CurrentCompanyId : 0);
            if (cid <= 0)
            {
                return Results.BadRequest(new { error = "Empresa requerida." });
            }

            var result = await service.SaveDiningMenuItemLegacyAsync(request, tenant.CurrentUser, cid, ct);
            return result.IsSuccess
                ? Results.Created($"/api/v1/savings-and-cafeteria/cafeteria/dining-menu/legacy/{result.Value!.Id}", result.Value)
                : Results.BadRequest(new { error = result.Error });
        }).WithName("SavingsCafeteria_SaveDiningMenuItemLegacy");

        savingsCafeteriaGroup.MapDelete("/cafeteria/dining-menu/legacy/{id:int}", async (
            int id,
            [FromQuery] int? companyId,
            IEmployeeSavingsAndCafeteriaService service,
            ITenantContext tenant,
            CancellationToken ct) =>
        {
            int cid = companyId ?? (tenant.CurrentCompanyId != 0 ? tenant.CurrentCompanyId : 0);
            if (cid <= 0)
            {
                return Results.BadRequest(new { error = "Empresa requerida." });
            }

            var result = await service.DeleteDiningMenuItemLegacyAsync(id, tenant.CurrentUser, cid, ct);
            return result.IsSuccess ? Results.Ok(new { message = result.Value }) : Results.BadRequest(new { error = result.Error });
        }).WithName("SavingsCafeteria_DeleteDiningMenuItemLegacy");

        savingsCafeteriaGroup.MapPost("/cafeteria/dining-menu/legacy/{id:int}/clear-photo", async (
            int id,
            [FromQuery] int? companyId,
            IEmployeeSavingsAndCafeteriaService service,
            ITenantContext tenant,
            CancellationToken ct) =>
        {
            int cid = companyId ?? (tenant.CurrentCompanyId != 0 ? tenant.CurrentCompanyId : 0);
            if (cid <= 0)
            {
                return Results.BadRequest(new { error = "Empresa requerida." });
            }

            var result = await service.ClearDiningMenuItemPhotoLegacyAsync(id, tenant.CurrentUser, cid, ct);
            return result.IsSuccess ? Results.Ok(new { message = result.Value }) : Results.BadRequest(new { error = result.Error });
        }).WithName("SavingsCafeteria_ClearDiningMenuItemPhotoLegacy");
    }
}
