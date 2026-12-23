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

namespace Vortex.Api.Endpoints.Workshop;

public static partial class WorkshopManagementEndpoints
{
    private static void MapD01115InternalSalesLegacyParity(RouteGroupBuilder workshopGroup)
    {
        workshopGroup.MapGet("/internal-sales/legacy/payment-methods", async (
            [FromQuery] int? companyId,
            [FromQuery] string? kind,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IInternalSparePartsSaleService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });

            var res = await service.ListPaymentMethodsAsync(cid, kind, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).WithName("Workshop_D01115_ListInternalSalePaymentMethods");

        workshopGroup.MapPost("/internal-sales/legacy/payment-methods", async (
            [FromBody] SaveInternalSalePaymentMethodRequest request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IInternalSparePartsSaleService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, request.CompanyId, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });

            var clean = request with { CompanyId = cid, ActorUser = EndpointTenantResolver.ResolveActor(request.ActorUser, tenantContext) };
            var res = await service.SavePaymentMethodAsync(clean, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).WithName("Workshop_D01115_SaveInternalSalePaymentMethod");

        workshopGroup.MapGet("/internal-sales/legacy", async (
            [FromQuery] int? companyId,
            [FromQuery] string? status,
            [FromQuery] int? warehouseId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IInternalSparePartsSaleService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });

            var res = await service.SearchSalesAsync(cid, status, warehouseId, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).WithName("Workshop_D01115_SearchInternalSales");

        workshopGroup.MapGet("/internal-sales/legacy/{id:int}", async (
            int id,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IInternalSparePartsSaleService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });

            var res = await service.GetSaleByIdAsync(cid, id, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res, notFoundOnMissing: false);
        }).WithName("Workshop_D01115_GetInternalSaleById");

        workshopGroup.MapPost("/internal-sales/legacy", async (
            [FromBody] SaveInternalSparePartsSaleRequest request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IValidator<SaveInternalSparePartsSaleRequest> validator,
            IInternalSparePartsSaleService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, request.CompanyId, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });

            var clean = request with { CompanyId = cid, ActorUser = EndpointTenantResolver.ResolveActor(request.ActorUser, tenantContext) };
            var validationError = await EndpointTenantResolver.ValidateRequestAsync(validator, clean, ct);
            if (validationError is not null) return validationError;

            var res = await service.SaveSaleHeaderAsync(clean, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).WithName("Workshop_D01115_SaveInternalSale");

        workshopGroup.MapDelete("/internal-sales/legacy/{id:int}", async (
            int id,
            [FromQuery] int? companyId,
            [FromQuery] string? actorUser,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IInternalSparePartsSaleService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });

            var res = await service.DeleteSaleAsync(cid, id, EndpointTenantResolver.ResolveActor(actorUser, tenantContext), ct);
            return res.IsSuccess ? Results.Ok(new { message = res.Value }) : EndpointTenantResolver.MapFailure(res);
        }).WithName("Workshop_D01115_DeleteInternalSale");

        workshopGroup.MapPost("/internal-sales/legacy/items", async (
            [FromBody] AddInternalSparePartsSaleItemRequest request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IValidator<AddInternalSparePartsSaleItemRequest> validator,
            IInternalSparePartsSaleService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, request.CompanyId, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });

            var clean = request with { CompanyId = cid, ActorUser = EndpointTenantResolver.ResolveActor(request.ActorUser, tenantContext) };
            var validationError = await EndpointTenantResolver.ValidateRequestAsync(validator, clean, ct);
            if (validationError is not null) return validationError;

            var res = await service.AddOrUpdateItemAsync(clean, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).WithName("Workshop_D01115_SaveInternalSaleItem");

        workshopGroup.MapDelete("/internal-sales/legacy/{saleId:int}/items/{detailId:int}", async (
            int saleId,
            int detailId,
            [FromQuery] int? companyId,
            [FromQuery] string? actorUser,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IInternalSparePartsSaleService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });

            var res = await service.DeleteItemAsync(cid, saleId, detailId, EndpointTenantResolver.ResolveActor(actorUser, tenantContext), ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).WithName("Workshop_D01115_DeleteInternalSaleItem");

        workshopGroup.MapPost("/internal-sales/legacy/close", async (
            [FromBody] CloseInternalSparePartsSaleRequest request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IValidator<CloseInternalSparePartsSaleRequest> validator,
            IInternalSparePartsSaleService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, request.CompanyId, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });

            var clean = request with { CompanyId = cid, ActorUser = EndpointTenantResolver.ResolveActor(request.ActorUser, tenantContext) };
            var validationError = await EndpointTenantResolver.ValidateRequestAsync(validator, clean, ct);
            if (validationError is not null) return validationError;

            var res = await service.CloseSaleAsync(clean, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).WithName("Workshop_D01115_CloseInternalSale");
    }
}
