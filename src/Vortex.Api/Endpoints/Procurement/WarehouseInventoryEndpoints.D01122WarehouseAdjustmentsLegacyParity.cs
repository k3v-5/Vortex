using System;
using System.Threading;
using System.Threading.Tasks;
using FluentValidation;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Api.Extensions;
using Vortex.Application.Dtos;
using Vortex.Application.Interfaces;
using Vortex.Application.Tenancy;
using Vortex.Common.Results;

namespace Vortex.Api.Endpoints.Procurement;

public static partial class WarehouseInventoryEndpoints
{
    private static void MapD01122WarehouseAdjustmentsLegacyParity(RouteGroupBuilder warehouseGroup)
    {
        warehouseGroup.MapGet("/legacy/warehouse-adjustments", async (
            [FromQuery] int? companyId,
            [FromQuery] string? code,
            [FromQuery] string? name,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IWarehouseInventoryService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });

            var res = await service.ListWarehouseAdjustmentProductsLegacyAsync(cid, code, name, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("Warehouse_D01122_ListAdjustmentProducts");

        warehouseGroup.MapPost("/legacy/warehouse-adjustments/{productId:int}/authorize", (
            int productId,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            [FromBody] WarehouseProductAuthorizationRequest request,
            IValidator<WarehouseProductAuthorizationRequest> validator,
            ITenantContext tenantContext,
            IWarehouseInventoryService service,
            CancellationToken ct) =>
            ExecuteProductAuthAsync(companyId, headerCompanyId, request, validator, tenantContext,
                (cid, actor, token) => service.AuthorizeWarehouseAdjustmentProductLegacyAsync(cid, productId, actor, token), ct))
            .RequireAuthorization().WithName("Warehouse_D01122_AuthorizeAdjustmentProduct");

        warehouseGroup.MapPost("/legacy/warehouse-adjustments/{productId:int}/reject", (
            int productId,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            [FromBody] WarehouseProductAuthorizationRequest request,
            IValidator<WarehouseProductAuthorizationRequest> validator,
            ITenantContext tenantContext,
            IWarehouseInventoryService service,
            CancellationToken ct) =>
            ExecuteProductAuthAsync(companyId, headerCompanyId, request, validator, tenantContext,
                (cid, actor, token) => service.RejectWarehouseAdjustmentProductLegacyAsync(cid, productId, actor, token), ct))
            .RequireAuthorization().WithName("Warehouse_D01122_RejectAdjustmentProduct");
    }

    private static async Task<IResult> ExecuteProductAuthAsync(
        int? companyId,
        int? headerCompanyId,
        WarehouseProductAuthorizationRequest request,
        IValidator<WarehouseProductAuthorizationRequest> validator,
        ITenantContext tenantContext,
        Func<int, string, CancellationToken, Task<Result<WarehouseProductAuthorizationResultDto>>> action,
        CancellationToken ct)
    {
        var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, request.CompanyId, tenantContext);
        var normalized = request with { CompanyId = cid };
        var validationError = await EndpointTenantResolver.ValidateRequestAsync(validator, normalized, ct);
        if (validationError is not null) return validationError;

        var actor = EndpointTenantResolver.ResolveActor(request.User, tenantContext);
        var res = await action(cid, actor, ct);
        return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
    }
}
