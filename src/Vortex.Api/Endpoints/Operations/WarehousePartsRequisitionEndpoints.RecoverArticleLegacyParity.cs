using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Dtos;
using Vortex.Application.Features.WarehousePartsRequisition;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Operations;

public static partial class WarehousePartsRequisitionEndpoints
{
    private static void MapRecoverArticleLegacyParity(RouteGroupBuilder warehousePartsGroup)
    {
        warehousePartsGroup.MapGet("/legacy/recovered-articles/requisitions", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            IWarehousePartsRequisitionService service,
            ITenantContext tenant,
            CancellationToken ct) =>
        {
            int cid = companyId ?? companyIdHeader ?? (tenant.CurrentCompanyId != 0 ? tenant.CurrentCompanyId : 0);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var res = await service.ListRecoveryRequisitionsLegacyAsync(cid, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("WarehouseParts_Legacy_ListRecoveryRequisitions");

        warehousePartsGroup.MapGet("/legacy/recovered-articles/requisitions/{id:int}", async (
            int id,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            IWarehousePartsRequisitionService service,
            ITenantContext tenant,
            CancellationToken ct) =>
        {
            int cid = companyId ?? companyIdHeader ?? (tenant.CurrentCompanyId != 0 ? tenant.CurrentCompanyId : 0);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var res = await service.GetRecoveryRequisitionLegacyByIdAsync(cid, id, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("WarehouseParts_Legacy_GetRecoveryRequisitionById");

        warehousePartsGroup.MapPost("/legacy/recovered-articles/requisitions", async (
            [FromBody] CreateWorkshopPartRecoveryRequisitionRequest request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            IWarehousePartsRequisitionService service,
            ITenantContext tenant,
            CancellationToken ct) =>
        {
            int cid = request.CompanyId > 0 ? request.CompanyId : (companyId ?? companyIdHeader ?? (tenant.CurrentCompanyId != 0 ? tenant.CurrentCompanyId : 0));
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var res = await service.CreateRecoveryRequisitionLegacyAsync(request with { CompanyId = cid }, tenant.CurrentUser, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("WarehouseParts_Legacy_CreateRecoveryRequisition");

        warehousePartsGroup.MapPost("/legacy/recovered-articles/requisitions/{id:int}/authorize", async (
            int id,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            IWarehousePartsRequisitionService service,
            ITenantContext tenant,
            CancellationToken ct) =>
        {
            int cid = companyId ?? companyIdHeader ?? (tenant.CurrentCompanyId != 0 ? tenant.CurrentCompanyId : 0);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var res = await service.AuthorizeRecoveryRequisitionLegacyAsync(cid, id, tenant.CurrentUser, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("WarehouseParts_Legacy_AuthorizeRecoveryRequisition");

        warehousePartsGroup.MapPost("/legacy/recovered-articles/entries", async (
            [FromBody] SaveWorkshopPartRecoveryEntryRequest request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            IWarehousePartsRequisitionService service,
            ITenantContext tenant,
            CancellationToken ct) =>
        {
            int cid = request.CompanyId > 0 ? request.CompanyId : (companyId ?? companyIdHeader ?? (tenant.CurrentCompanyId != 0 ? tenant.CurrentCompanyId : 0));
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var payload = request with
            {
                CompanyId = cid,
                User = string.IsNullOrWhiteSpace(request.User) || request.User == "SYSTEM" ? tenant.CurrentUser : request.User
            };
            var res = await service.SaveRecoveryEntryLegacyAsync(payload, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("WarehouseParts_Legacy_SaveRecoveryEntry");

        warehousePartsGroup.MapDelete("/legacy/recovered-articles/entries/{entryId:int}", async (
            int entryId,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            IWarehousePartsRequisitionService service,
            ITenantContext tenant,
            CancellationToken ct) =>
        {
            int cid = companyId ?? companyIdHeader ?? (tenant.CurrentCompanyId != 0 ? tenant.CurrentCompanyId : 0);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var res = await service.DeleteRecoveryEntryLegacyAsync(cid, entryId, tenant.CurrentUser, ct);
            return res.IsSuccess ? Results.Ok(new { message = res.Value }) : Results.BadRequest(new { error = res.Error });
        }).WithName("WarehouseParts_Legacy_DeleteRecoveryEntry");
    }
}
