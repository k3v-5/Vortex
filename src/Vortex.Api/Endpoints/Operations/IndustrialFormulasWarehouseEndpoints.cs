using System;
using Vortex.Api.Extensions;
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
    public static IEndpointRouteBuilder MapIndustrialFormulasWarehouseEndpoints(this IEndpointRouteBuilder app)
    {
        var industrialWarehouseGroup = app.MapGroup("/api/v1/industrial-formulas-warehouse")
            .WithTags("Fórmulas Industriales, Revolturas y Reabastecimiento de Almacén")
            .RequireAuthorization();

        industrialWarehouseGroup.MapIndustrialFormulasCoreEndpoints();
        industrialWarehouseGroup.MapIndustrialWarehouseSuppliesEndpoints();

        return app;
    }

    public static RouteGroupBuilder MapIndustrialFormulasCoreEndpoints(this RouteGroupBuilder industrialWarehouseGroup)
    {
        industrialWarehouseGroup.MapGet("/kpis", async (
            ITenantContext tenantContext, IIndustrialFormulasWarehouseService service,
            [FromQuery] int? companyId,
            CancellationToken ct) =>
        {
            var compId = ResolveCompanyId(companyId, tenantContext);
            var kpis = await service.GetKpisAsync(compId, ct);
            return Results.Ok(kpis);
        }).WithName("IndustrialFormulasWarehouse_GetKpis");

        industrialWarehouseGroup.MapGet("/formulas", async (
            ITenantContext tenantContext, IIndustrialFormulasWarehouseService service,
            [FromQuery] int? companyId,
            [FromQuery] string? search,
            [FromQuery] string? status,
            CancellationToken ct) =>
        {
            var compId = ResolveCompanyId(companyId, tenantContext);
            var list = await service.GetFormulasAsync(compId, search, status, ct);
            return Results.Ok(list);
        }).WithName("IndustrialFormulasWarehouse_GetFormulas");

        industrialWarehouseGroup.MapGet("/formulas/{id:int}", async (
            int id,
            ITenantContext tenantContext, IIndustrialFormulasWarehouseService service,
            CancellationToken ct) =>
        {
            var formula = await service.GetFormulaByIdAsync(id, ct);
            return formula is not null ? Results.Ok(formula) : Results.NotFound();
        }).WithName("IndustrialFormulasWarehouse_GetFormulaById");

        industrialWarehouseGroup.MapPost("/formulas", async (
            [FromBody] CreateIndustrialFormulaRequest request,
            IValidator<CreateIndustrialFormulaRequest> validator,
            ITenantContext tenantContext, IIndustrialFormulasWarehouseService service,
            ClaimsPrincipal user,
            [FromQuery] int? companyId,
            CancellationToken ct) =>
        {
            var validation = await validator.ValidateAsync(request, ct);
            if (!validation.IsValid)
                return Results.BadRequest(new { errors = validation.Errors.Select(e => e.ErrorMessage) });

            var compId = ResolveCompanyId(companyId, tenantContext);
            var username = user.Identity?.Name ?? tenantContext.CurrentUser;
            try
            {
                var result = await service.CreateFormulaAsync(compId, request, username, ct);
                return Results.Created($"/api/v1/industrial-formulas-warehouse/formulas/{result.Id}", result);
            }
            catch (Exception ex)
            {
                return EndpointTenantResolver.MapException(ex);
            }
        }).WithName("IndustrialFormulasWarehouse_CreateFormula");

        industrialWarehouseGroup.MapPut("/formulas/{id:int}", async (
            int id,
            [FromBody] UpdateIndustrialFormulaRequest request,
            ITenantContext tenantContext, IIndustrialFormulasWarehouseService service,
            ClaimsPrincipal user,
            CancellationToken ct) =>
        {
            var username = user.Identity?.Name ?? tenantContext.CurrentUser;
            try
            {
                var result = await service.UpdateFormulaAsync(id, request, username, ct);
                return Results.Ok(result);
            }
            catch (Exception ex)
            {
                return EndpointTenantResolver.MapException(ex);
            }
        }).WithName("IndustrialFormulasWarehouse_UpdateFormula");

        industrialWarehouseGroup.MapDelete("/formulas/{id:int}", async (
            int id,
            ITenantContext tenantContext, IIndustrialFormulasWarehouseService service,
            ClaimsPrincipal user,
            CancellationToken ct) =>
        {
            var username = user.Identity?.Name ?? tenantContext.CurrentUser;
            var deleted = await service.DeleteFormulaAsync(id, username, ct);
            return deleted ? Results.NoContent() : Results.NotFound();
        }).WithName("IndustrialFormulasWarehouse_DeleteFormula");

        industrialWarehouseGroup.MapPost("/formulas/{formulaId:int}/details", async (
            int formulaId,
            [FromBody] AddFormulaDetailRequest request,
            ITenantContext tenantContext, IIndustrialFormulasWarehouseService service,
            ClaimsPrincipal user,
            CancellationToken ct) =>
        {
            var username = user.Identity?.Name ?? tenantContext.CurrentUser;
            try
            {
                var result = await service.AddFormulaDetailAsync(formulaId, request, username, ct);
                return Results.Created($"/api/v1/industrial-formulas-warehouse/formulas/{formulaId}/details/{result.Id}", result);
            }
            catch (Exception ex)
            {
                return EndpointTenantResolver.MapException(ex);
            }
        }).WithName("IndustrialFormulasWarehouse_AddFormulaDetail");

        industrialWarehouseGroup.MapDelete("/formulas/{formulaId:int}/details/{detailId:int}", async (
            int formulaId,
            int detailId,
            ITenantContext tenantContext, IIndustrialFormulasWarehouseService service,
            CancellationToken ct) =>
        {
            var deleted = await service.RemoveFormulaDetailAsync(formulaId, detailId, ct);
            return deleted ? Results.NoContent() : Results.NotFound();
        }).WithName("IndustrialFormulasWarehouse_RemoveFormulaDetail");

        industrialWarehouseGroup.MapGet("/batch-mixes", async (
            ITenantContext tenantContext, IIndustrialFormulasWarehouseService service,
            [FromQuery] int? companyId,
            [FromQuery] int? warehouseId,
            [FromQuery] string? status,
            CancellationToken ct) =>
        {
            var compId = ResolveCompanyId(companyId, tenantContext);
            var list = await service.GetBatchMixesAsync(compId, warehouseId, status, ct);
            return Results.Ok(list);
        }).WithName("IndustrialFormulasWarehouse_GetBatchMixes");

        industrialWarehouseGroup.MapGet("/batch-mixes/{id:int}", async (
            int id,
            ITenantContext tenantContext, IIndustrialFormulasWarehouseService service,
            CancellationToken ct) =>
        {
            var mix = await service.GetBatchMixByIdAsync(id, ct);
            return mix is not null ? Results.Ok(mix) : Results.NotFound();
        }).WithName("IndustrialFormulasWarehouse_GetBatchMixById");

        industrialWarehouseGroup.MapPost("/batch-mixes", async (
            [FromBody] CreateProductionBatchMixRequest request,
            IValidator<CreateProductionBatchMixRequest> validator,
            ITenantContext tenantContext, IIndustrialFormulasWarehouseService service,
            ClaimsPrincipal user,
            [FromQuery] int? companyId,
            CancellationToken ct) =>
        {
            var validation = await validator.ValidateAsync(request, ct);
            if (!validation.IsValid)
                return Results.BadRequest(new { errors = validation.Errors.Select(e => e.ErrorMessage) });

            var compId = ResolveCompanyId(companyId, tenantContext);
            var username = user.Identity?.Name ?? tenantContext.CurrentUser;
            try
            {
                var result = await service.CreateBatchMixAsync(compId, request, username, ct);
                return Results.Created($"/api/v1/industrial-formulas-warehouse/batch-mixes/{result.Id}", result);
            }
            catch (Exception ex)
            {
                return EndpointTenantResolver.MapException(ex);
            }
        }).WithName("IndustrialFormulasWarehouse_CreateBatchMix");

        industrialWarehouseGroup.MapPost("/batch-mixes/{id:int}/confirm", async (
            int id,
            [FromBody] ConfirmMixPreparationRequest request,
            IValidator<ConfirmMixPreparationRequest> validator,
            ITenantContext tenantContext, IIndustrialFormulasWarehouseService service,
            ClaimsPrincipal user,
            CancellationToken ct) =>
        {
            var validation = await validator.ValidateAsync(request, ct);
            if (!validation.IsValid)
                return Results.BadRequest(new { errors = validation.Errors.Select(e => e.ErrorMessage) });

            var username = user.Identity?.Name ?? tenantContext.CurrentUser;
            try
            {
                var result = await service.ConfirmBatchMixAsync(id, request, username, ct);
                return Results.Ok(result);
            }
            catch (Exception ex)
            {
                return EndpointTenantResolver.MapException(ex);
            }
        }).WithName("IndustrialFormulasWarehouse_ConfirmBatchMix");

        industrialWarehouseGroup.MapGet("/kits", async (
            ITenantContext tenantContext, IIndustrialFormulasWarehouseService service,
            [FromQuery] int? companyId,
            [FromQuery] string? search,
            CancellationToken ct) =>
        {
            var compId = ResolveCompanyId(companyId, tenantContext);
            var list = await service.GetKitsAsync(compId, search, ct);
            return Results.Ok(list);
        }).WithName("IndustrialFormulasWarehouse_GetKits");

        industrialWarehouseGroup.MapGet("/kits/{id:int}", async (
            int id,
            ITenantContext tenantContext, IIndustrialFormulasWarehouseService service,
            CancellationToken ct) =>
        {
            var kit = await service.GetKitByIdAsync(id, ct);
            return kit is not null ? Results.Ok(kit) : Results.NotFound();
        }).WithName("IndustrialFormulasWarehouse_GetKitById");

        industrialWarehouseGroup.MapPost("/kits", async (
            [FromBody] CreateProductKitMasterRequest request,
            IValidator<CreateProductKitMasterRequest> validator,
            ITenantContext tenantContext, IIndustrialFormulasWarehouseService service,
            ClaimsPrincipal user,
            [FromQuery] int? companyId,
            CancellationToken ct) =>
        {
            var validation = await validator.ValidateAsync(request, ct);
            if (!validation.IsValid)
                return Results.BadRequest(new { errors = validation.Errors.Select(e => e.ErrorMessage) });

            var compId = ResolveCompanyId(companyId, tenantContext);
            var username = user.Identity?.Name ?? tenantContext.CurrentUser;
            try
            {
                var result = await service.CreateKitAsync(compId, request, username, ct);
                return Results.Created($"/api/v1/industrial-formulas-warehouse/kits/{result.Id}", result);
            }
            catch (Exception ex)
            {
                return EndpointTenantResolver.MapException(ex);
            }
        }).WithName("IndustrialFormulasWarehouse_CreateKit");

        industrialWarehouseGroup.MapPost("/kits/{kitId:int}/items", async (
            int kitId,
            [FromBody] AddKitItemRequest request,
            ITenantContext tenantContext, IIndustrialFormulasWarehouseService service,
            ClaimsPrincipal user,
            CancellationToken ct) =>
        {
            var username = user.Identity?.Name ?? tenantContext.CurrentUser;
            try
            {
                var result = await service.AddKitItemAsync(kitId, request, username, ct);
                return Results.Created($"/api/v1/industrial-formulas-warehouse/kits/{kitId}/items/{result.Id}", result);
            }
            catch (Exception ex)
            {
                return EndpointTenantResolver.MapException(ex);
            }
        }).WithName("IndustrialFormulasWarehouse_AddKitItem");

        industrialWarehouseGroup.MapDelete("/kits/{kitId:int}/items/{itemId:int}", async (
            int kitId,
            int itemId,
            ITenantContext tenantContext, IIndustrialFormulasWarehouseService service,
            CancellationToken ct) =>
        {
            var deleted = await service.RemoveKitItemAsync(kitId, itemId, ct);
            return deleted ? Results.NoContent() : Results.NotFound();
        }).WithName("IndustrialFormulasWarehouse_RemoveKitItem");

        MapCgiLegacyParity(industrialWarehouseGroup);
        MapLabelsAndFormulasLegacyParity(industrialWarehouseGroup);
        MapKitsLegacyParity(industrialWarehouseGroup);
        IndustrialFormulasWarehouseEndpointsD0191BatchPrepLegacyParity.MapD0191BatchPrepLegacyParity(industrialWarehouseGroup);
        MapWave02RevolturasReportLegacyParity(industrialWarehouseGroup);

        return industrialWarehouseGroup;
    }

    private static int ResolveCompanyId(int? companyId, ITenantContext ctx) =>
        companyId.HasValue && companyId.Value > 0 ? companyId.Value : (ctx.CurrentCompanyId > 0 ? ctx.CurrentCompanyId : 1);
}
