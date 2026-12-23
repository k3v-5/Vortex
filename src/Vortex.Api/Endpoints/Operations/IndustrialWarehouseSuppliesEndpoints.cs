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

public static class IndustrialWarehouseSuppliesEndpoints
{
    public static RouteGroupBuilder MapIndustrialWarehouseSuppliesEndpoints(this RouteGroupBuilder industrialWarehouseGroup)
    {
        industrialWarehouseGroup.MapGet("/cgi-cards", async (
            ITenantContext tenantContext, IIndustrialFormulasWarehouseService service,
            [FromQuery] int? companyId,
            [FromQuery] string? search,
            [FromQuery] string? status,
            CancellationToken ct) =>
        {
            var compId = ResolveCompanyId(companyId, tenantContext);
            var list = await service.GetCgiCardsAsync(compId, search, status, ct);
            return Results.Ok(list);
        }).WithName("IndustrialFormulasWarehouse_GetCgiCards");

        industrialWarehouseGroup.MapPost("/cgi-cards", async (
            [FromBody] CreateWarrantyCardCgiRequest request,
            IValidator<CreateWarrantyCardCgiRequest> validator,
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
                var result = await service.CreateCgiCardAsync(compId, request, username, ct);
                return Results.Created($"/api/v1/industrial-formulas-warehouse/cgi-cards/{result.Id}", result);
            }
            catch (Exception ex)
            {
                return EndpointTenantResolver.MapException(ex);
            }
        }).WithName("IndustrialFormulasWarehouse_CreateCgiCard");

        industrialWarehouseGroup.MapPatch("/cgi-cards/{id:int}/status", async (
            int id,
            [FromBody] UpdateWarrantyCardCgiStatusRequest request,
            ITenantContext tenantContext, IIndustrialFormulasWarehouseService service,
            ClaimsPrincipal user,
            CancellationToken ct) =>
        {
            var username = user.Identity?.Name ?? tenantContext.CurrentUser;
            try
            {
                var result = await service.UpdateCgiCardStatusAsync(id, request, username, ct);
                return Results.Ok(result);
            }
            catch (Exception ex)
            {
                return EndpointTenantResolver.MapException(ex);
            }
        }).WithName("IndustrialFormulasWarehouse_UpdateCgiCardStatus");

        industrialWarehouseGroup.MapGet("/label-templates", async (
            ITenantContext tenantContext, IIndustrialFormulasWarehouseService service,
            [FromQuery] int? companyId,
            [FromQuery] string? search,
            CancellationToken ct) =>
        {
            var compId = ResolveCompanyId(companyId, tenantContext);
            var list = await service.GetLabelTemplatesAsync(compId, search, ct);
            return Results.Ok(list);
        }).WithName("IndustrialFormulasWarehouse_GetLabelTemplates");

        industrialWarehouseGroup.MapGet("/label-templates/{id:int}", async (
            int id,
            ITenantContext tenantContext, IIndustrialFormulasWarehouseService service,
            CancellationToken ct) =>
        {
            var template = await service.GetLabelTemplateByIdAsync(id, ct);
            return template is not null ? Results.Ok(template) : Results.NotFound();
        }).WithName("IndustrialFormulasWarehouse_GetLabelTemplateById");

        industrialWarehouseGroup.MapPost("/label-templates", async (
            [FromBody] CreateLabelThermalTemplateRequest request,
            IValidator<CreateLabelThermalTemplateRequest> validator,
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
                var result = await service.CreateLabelTemplateAsync(compId, request, username, ct);
                return Results.Created($"/api/v1/industrial-formulas-warehouse/label-templates/{result.Id}", result);
            }
            catch (Exception ex)
            {
                return EndpointTenantResolver.MapException(ex);
            }
        }).WithName("IndustrialFormulasWarehouse_CreateLabelTemplate");

        industrialWarehouseGroup.MapPost("/label-templates/{templateId:int}/fields", async (
            int templateId,
            [FromBody] AddLabelThermalFieldRequest request,
            ITenantContext tenantContext, IIndustrialFormulasWarehouseService service,
            ClaimsPrincipal user,
            CancellationToken ct) =>
        {
            var username = user.Identity?.Name ?? tenantContext.CurrentUser;
            try
            {
                var result = await service.AddLabelFieldAsync(templateId, request, username, ct);
                return Results.Created($"/api/v1/industrial-formulas-warehouse/label-templates/{templateId}/fields/{result.Id}", result);
            }
            catch (Exception ex)
            {
                return EndpointTenantResolver.MapException(ex);
            }
        }).WithName("IndustrialFormulasWarehouse_AddLabelField");

        industrialWarehouseGroup.MapDelete("/label-templates/{templateId:int}/fields/{fieldId:int}", async (
            int templateId,
            int fieldId,
            ITenantContext tenantContext, IIndustrialFormulasWarehouseService service,
            CancellationToken ct) =>
        {
            var deleted = await service.RemoveLabelFieldAsync(templateId, fieldId, ct);
            return deleted ? Results.NoContent() : Results.NotFound();
        }).WithName("IndustrialFormulasWarehouse_RemoveLabelField");

        industrialWarehouseGroup.MapGet("/reorders", async (
            ITenantContext tenantContext, IIndustrialFormulasWarehouseService service,
            [FromQuery] int? companyId,
            [FromQuery] int? warehouseId,
            [FromQuery] string? status,
            CancellationToken ct) =>
        {
            var compId = ResolveCompanyId(companyId, tenantContext);
            var list = await service.GetReorderReplenishmentsAsync(compId, warehouseId, status, ct);
            return Results.Ok(list);
        }).WithName("IndustrialFormulasWarehouse_GetReorders");

        industrialWarehouseGroup.MapPut("/reorders/{id:int}/parameters", async (
            int id,
            [FromBody] UpdateReorderParametersRequest request,
            IValidator<UpdateReorderParametersRequest> validator,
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
                var result = await service.UpdateReorderParametersAsync(id, request, username, ct);
                return Results.Ok(result);
            }
            catch (Exception ex)
            {
                return EndpointTenantResolver.MapException(ex);
            }
        }).WithName("IndustrialFormulasWarehouse_UpdateReorderParameters");

        industrialWarehouseGroup.MapPost("/reorders/generate-requisitions", async (
            [FromBody] GenerateReorderRequisitionsRequest request,
            ITenantContext tenantContext, IIndustrialFormulasWarehouseService service,
            ClaimsPrincipal user,
            [FromQuery] int? companyId,
            CancellationToken ct) =>
        {
            var compId = ResolveCompanyId(companyId, tenantContext);
            var username = user.Identity?.Name ?? tenantContext.CurrentUser;
            try
            {
                var result = await service.GenerateReorderRequisitionsAsync(compId, request, username, ct);
                return Results.Ok(result);
            }
            catch (Exception ex)
            {
                return EndpointTenantResolver.MapException(ex);
            }
        }).WithName("IndustrialFormulasWarehouse_GenerateReorderRequisitions");

        return industrialWarehouseGroup;
    }

    private static int ResolveCompanyId(int? companyId, ITenantContext ctx) =>
        companyId.HasValue && companyId.Value > 0 ? companyId.Value : (ctx.CurrentCompanyId > 0 ? ctx.CurrentCompanyId : 1);
}
