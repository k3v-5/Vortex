using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Dtos;
using Vortex.Application.Features.IndustrialFormulasWarehouse.Services;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Operations;

public static partial class IndustrialFormulasWarehouseEndpoints
{
    private static void MapLabelsAndFormulasLegacyParity(RouteGroupBuilder industrialWarehouseGroup)
    {
        industrialWarehouseGroup.MapGet("/label-templates/legacy/{templateId:int}", async (
            int templateId,
            [FromQuery] int? companyId,
            ITenantContext tenantContext,
            IIndustrialFormulasWarehouseService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, tenantContext);
            var result = await service.GetLabelTemplateLegacyByIdAsync(cid, templateId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound(new { error = result.Error });
        }).WithName("IndustrialFormulasWarehouse_GetLabelTemplateLegacyById");

        industrialWarehouseGroup.MapPost("/label-templates/legacy", async (
            [FromBody] SaveLabelTemplateLegacyRequest request,
            [FromQuery] int? companyId,
            ITenantContext tenantContext,
            IIndustrialFormulasWarehouseService service,
            CancellationToken ct) =>
        {
            var effectiveRequest = request.CompanyId > 0 ? request : request with { CompanyId = ResolveCompanyId(companyId, tenantContext) };
            var result = await service.SaveLabelTemplateLegacyAsync(effectiveRequest, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("IndustrialFormulasWarehouse_SaveLabelTemplateLegacy");

        industrialWarehouseGroup.MapPut("/label-templates/legacy/{templateId:int}/fields", async (
            int templateId,
            [FromBody] SaveLabelTemplateFieldsBatchLegacyRequest request,
            [FromQuery] int? companyId,
            ITenantContext tenantContext,
            IIndustrialFormulasWarehouseService service,
            CancellationToken ct) =>
        {
            var effectiveRequest = request.CompanyId > 0 ? request : request with { CompanyId = ResolveCompanyId(companyId, tenantContext) };
            var result = await service.SaveLabelTemplateFieldsBatchLegacyAsync(templateId, effectiveRequest, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("IndustrialFormulasWarehouse_SaveLabelTemplateFieldsBatchLegacy");

        industrialWarehouseGroup.MapGet("/formulas/legacy/{formulaId:int}", async (
            int formulaId,
            [FromQuery] int? companyId,
            ITenantContext tenantContext,
            IIndustrialFormulasWarehouseService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, tenantContext);
            var result = await service.GetFormulaLegacyByIdAsync(cid, formulaId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound(new { error = result.Error });
        }).WithName("IndustrialFormulasWarehouse_GetFormulaLegacyById");

        industrialWarehouseGroup.MapPost("/formulas/legacy", async (
            [FromBody] SaveFormulaHeaderLegacyRequest request,
            [FromQuery] int? companyId,
            ITenantContext tenantContext,
            IIndustrialFormulasWarehouseService service,
            CancellationToken ct) =>
        {
            var effectiveRequest = request.CompanyId > 0 ? request : request with { CompanyId = ResolveCompanyId(companyId, tenantContext) };
            var result = await service.SaveFormulaHeaderLegacyAsync(effectiveRequest, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("IndustrialFormulasWarehouse_SaveFormulaHeaderLegacy");

        industrialWarehouseGroup.MapDelete("/formulas/legacy/{formulaId:int}", async (
            int formulaId,
            [FromQuery] int? companyId,
            [FromQuery] string? user,
            ITenantContext tenantContext,
            IIndustrialFormulasWarehouseService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, tenantContext);
            var result = await service.DeleteFormulaHeaderLegacyAsync(cid, formulaId, user, ct);
            return result.IsSuccess ? Results.Ok(new { message = result.Value }) : Results.BadRequest(new { error = result.Error });
        }).WithName("IndustrialFormulasWarehouse_DeleteFormulaHeaderLegacy");

        industrialWarehouseGroup.MapPost("/formulas/legacy/details", async (
            [FromBody] SaveFormulaDetailLegacyRequest request,
            [FromQuery] int? companyId,
            ITenantContext tenantContext,
            IIndustrialFormulasWarehouseService service,
            CancellationToken ct) =>
        {
            var effectiveRequest = request.CompanyId > 0 ? request : request with { CompanyId = ResolveCompanyId(companyId, tenantContext) };
            var result = await service.SaveFormulaDetailLegacyAsync(effectiveRequest, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("IndustrialFormulasWarehouse_SaveFormulaDetailLegacy");

        industrialWarehouseGroup.MapDelete("/formulas/legacy/{formulaId:int}/details/{detailId:int}", async (
            int formulaId,
            int detailId,
            [FromQuery] int? companyId,
            [FromQuery] string? user,
            ITenantContext tenantContext,
            IIndustrialFormulasWarehouseService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, tenantContext);
            var result = await service.DeleteFormulaDetailLegacyAsync(cid, formulaId, detailId, user, ct);
            return result.IsSuccess ? Results.Ok(new { message = result.Value }) : Results.BadRequest(new { error = result.Error });
        }).WithName("IndustrialFormulasWarehouse_DeleteFormulaDetailLegacy");

        industrialWarehouseGroup.MapGet("/unit-conversions/legacy", async (
            [FromQuery] int? companyId,
            [FromQuery] int? outputUnitId,
            ITenantContext tenantContext,
            IIndustrialFormulasWarehouseService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, tenantContext);
            var result = await service.GetUnitConversionsLegacyAsync(cid, outputUnitId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("IndustrialFormulasWarehouse_GetUnitConversionsLegacy");

        industrialWarehouseGroup.MapPost("/unit-conversions/legacy", async (
            [FromBody] SaveUnitConversionLegacyRequest request,
            [FromQuery] int? companyId,
            ITenantContext tenantContext,
            IIndustrialFormulasWarehouseService service,
            CancellationToken ct) =>
        {
            var effectiveRequest = request.CompanyId > 0 ? request : request with { CompanyId = ResolveCompanyId(companyId, tenantContext) };
            var result = await service.SaveUnitConversionLegacyAsync(effectiveRequest, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("IndustrialFormulasWarehouse_SaveUnitConversionLegacy");
    }
}
