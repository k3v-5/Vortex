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

namespace Vortex.Api.Endpoints.Procurement;

public static partial class WarehouseInventoryEndpoints
{
    private static void MapD01189InvoiceSparePartsLegacyParity(RouteGroupBuilder warehouseGroup)
    {
        warehouseGroup.MapGet("/legacy/invoice-parts/catalog", async (
            int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            string? code,
            string? partName,
            string? warehouseCode,
            bool? onlyWithStock,
            ITenantContext tenantContext,
            IWarehouseInventoryService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            var res = await service.QueryInvoiceSparePartsCatalogLegacyAsync(cid, code, partName, warehouseCode, onlyWithStock ?? true, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("Warehouse_D01189InvoicePartsCatalogLegacy");

        warehouseGroup.MapGet("/legacy/invoice-parts/{invoiceMasterId:int}", async (
            int invoiceMasterId,
            int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IWarehouseInventoryService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            var res = await service.ListInvoiceAssociatedPartsLegacyAsync(cid, invoiceMasterId, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("Warehouse_D01189ListInvoicePartsLegacy");

        warehouseGroup.MapPost("/legacy/invoice-parts", async (
            [FromBody] AddInvoiceAssociatedPartLegacyRequest request,
            int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IValidator<AddInvoiceAssociatedPartLegacyRequest> validator,
            IWarehouseInventoryService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, request.CompanyId, tenantContext);
            var req = request with
            {
                CompanyId = cid,
                User = string.IsNullOrWhiteSpace(request.User) ? tenantContext.CurrentUser : request.User
            };
            var val = await validator.ValidateAsync(req, ct);
            if (!val.IsValid)
                return Results.ValidationProblem(val.ToDictionary());

            var res = await service.AddPartToInvoiceLegacyAsync(req, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("Warehouse_D01189AddInvoicePartLegacy");

        warehouseGroup.MapPost("/legacy/invoice-parts/remove", async (
            [FromBody] RemoveInvoiceAssociatedPartLegacyRequest request,
            int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IWarehouseInventoryService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, request.CompanyId, tenantContext);
            var req = request with
            {
                CompanyId = cid,
                User = string.IsNullOrWhiteSpace(request.User) ? tenantContext.CurrentUser : request.User
            };
            var res = await service.RemovePartFromInvoiceLegacyAsync(req, ct);
            return res.IsSuccess ? Results.Ok(new { message = res.Value }) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("Warehouse_D01189RemoveInvoicePartLegacy");
    }
}
