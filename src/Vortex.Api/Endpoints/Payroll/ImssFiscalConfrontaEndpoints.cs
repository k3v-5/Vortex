using System.Linq;
using FluentValidation;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Features.FiscalAudit.DTOs;
using Vortex.Application.Features.FiscalAudit.Services;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Payroll;

public static partial class ImssFiscalConfrontaEndpoints
{
    public static IEndpointRouteBuilder MapImssFiscalConfrontaEndpoints(this IEndpointRouteBuilder app)
    {
        var fiscalConfrontaGroup = app.MapGroup("/api/v1/fiscal-confronta").WithTags("Auditoría Fiscal y Confronta IMSS-SUA");

        fiscalConfrontaGroup.MapGet("/kpis", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext, IImssFiscalConfrontaService service) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var result = await service.GetKpisAsync(cid);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("FiscalConfronta_GetKpis");

        fiscalConfrontaGroup.MapGet("/batches", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext, IImssFiscalConfrontaService service) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var result = await service.GetBatchesAsync(cid);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("FiscalConfronta_GetBatches");

        fiscalConfrontaGroup.MapPost("/batches", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromBody] CreateImssConfrontaBatchRequest request,
            IValidator<CreateImssConfrontaBatchRequest> validator,
            ITenantContext tenantContext, IImssFiscalConfrontaService service) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var validation = await validator.ValidateAsync(request);
            if (!validation.IsValid)
                return Results.BadRequest(new { errors = validation.Errors.Select(e => e.ErrorMessage) });

            var result = await service.CreateBatchAsync(request, cid);
            return result.IsSuccess ? Results.Created($"/api/v1/fiscal-confronta/batches/{result.Value.Id}", result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("FiscalConfronta_CreateBatch");

        fiscalConfrontaGroup.MapGet("/discrepancies", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromQuery] int? batchId,
            ITenantContext tenantContext, IImssFiscalConfrontaService service) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var result = await service.GetDiscrepanciesAsync(cid, batchId);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("FiscalConfronta_GetDiscrepancies");

        fiscalConfrontaGroup.MapPost("/discrepancies/resolve", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromBody] ResolveDiscrepancyRequest request,
            IValidator<ResolveDiscrepancyRequest> validator,
            ITenantContext tenantContext, IImssFiscalConfrontaService service) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var validation = await validator.ValidateAsync(request);
            if (!validation.IsValid)
                return Results.BadRequest(new { errors = validation.Errors.Select(e => e.ErrorMessage) });

            var result = await service.ResolveDiscrepancyAsync(request, cid);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("FiscalConfronta_ResolveDiscrepancy");

        fiscalConfrontaGroup.MapGet("/cedulas", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext, IImssFiscalConfrontaService service) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var result = await service.GetCedulasAsync(cid);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("FiscalConfronta_GetCedulas");

        fiscalConfrontaGroup.MapPost("/cedulas", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromBody] CreateImssDeterminationCedulaRequest request,
            IValidator<CreateImssDeterminationCedulaRequest> validator,
            ITenantContext tenantContext, IImssFiscalConfrontaService service) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var validation = await validator.ValidateAsync(request);
            if (!validation.IsValid)
                return Results.BadRequest(new { errors = validation.Errors.Select(e => e.ErrorMessage) });

            var result = await service.CreateCedulaAsync(request, cid);
            return result.IsSuccess ? Results.Created($"/api/v1/fiscal-confronta/cedulas/{result.Value.Id}", result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("FiscalConfronta_CreateCedula");

        fiscalConfrontaGroup.MapPost("/cedulas/pay", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromBody] RegisterCedulaPaymentRequest request,
            IValidator<RegisterCedulaPaymentRequest> validator,
            ITenantContext tenantContext, IImssFiscalConfrontaService service) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var validation = await validator.ValidateAsync(request);
            if (!validation.IsValid)
                return Results.BadRequest(new { errors = validation.Errors.Select(e => e.ErrorMessage) });

            var result = await service.CreateCedulaPaymentAsync(request, cid);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("FiscalConfronta_RegisterCedulaPayment");

        fiscalConfrontaGroup.MapGet("/annual-adjustments", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromQuery] int? fiscalYear,
            ITenantContext tenantContext, IImssFiscalConfrontaService service) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var result = await service.GetAnnualTaxAdjustmentsAsync(cid, fiscalYear);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("FiscalConfronta_GetAnnualAdjustments");

        fiscalConfrontaGroup.MapPost("/annual-adjustments", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromBody] CreateAnnualTaxAdjustmentRequest request,
            IValidator<CreateAnnualTaxAdjustmentRequest> validator,
            ITenantContext tenantContext, IImssFiscalConfrontaService service) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var validation = await validator.ValidateAsync(request);
            if (!validation.IsValid)
                return Results.BadRequest(new { errors = validation.Errors.Select(e => e.ErrorMessage) });

            var result = await service.CreateAnnualTaxAdjustmentAsync(request, cid);
            return result.IsSuccess ? Results.Created($"/api/v1/fiscal-confronta/annual-adjustments/{result.Value.Id}", result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("FiscalConfronta_CreateAnnualAdjustment");

        fiscalConfrontaGroup.MapGet("/layouts", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext, IImssFiscalConfrontaService service) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var result = await service.GetLayoutMastersAsync(cid);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("FiscalConfronta_GetLayouts");

        fiscalConfrontaGroup.MapPost("/layouts", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromBody] CreateGenericLayoutMasterRequest request,
            IValidator<CreateGenericLayoutMasterRequest> validator,
            ITenantContext tenantContext, IImssFiscalConfrontaService service) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var validation = await validator.ValidateAsync(request);
            if (!validation.IsValid)
                return Results.BadRequest(new { errors = validation.Errors.Select(e => e.ErrorMessage) });

            var result = await service.CreateLayoutMasterAsync(request, cid);
            return result.IsSuccess ? Results.Created($"/api/v1/fiscal-confronta/layouts/{result.Value.Id}", result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("FiscalConfronta_CreateLayout");

        fiscalConfrontaGroup.MapGet("/layouts/{layoutMasterId:int}/mappings", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            int layoutMasterId,
            ITenantContext tenantContext, IImssFiscalConfrontaService service) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var result = await service.GetLayoutFieldMappingsAsync(cid, layoutMasterId);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("FiscalConfronta_GetLayoutMappings");

        fiscalConfrontaGroup.MapPost("/layouts/mappings", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromBody] CreateGenericLayoutFieldMappingRequest request,
            IValidator<CreateGenericLayoutFieldMappingRequest> validator,
            ITenantContext tenantContext, IImssFiscalConfrontaService service) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var validation = await validator.ValidateAsync(request);
            if (!validation.IsValid)
                return Results.BadRequest(new { errors = validation.Errors.Select(e => e.ErrorMessage) });

            var result = await service.CreateLayoutFieldMappingAsync(request, cid);
            return result.IsSuccess ? Results.Created($"/api/v1/fiscal-confronta/layouts/mappings/{result.Value.Id}", result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("FiscalConfronta_CreateLayoutMapping");

        fiscalConfrontaGroup.MapGet("/voucher-concepts", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext, IImssFiscalConfrontaService service) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var result = await service.GetVoucherConceptsAsync(cid);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("FiscalConfronta_GetVoucherConcepts");

        fiscalConfrontaGroup.MapPost("/voucher-concepts", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromBody] CreateFiscalVoucherConceptRequest request,
            IValidator<CreateFiscalVoucherConceptRequest> validator,
            ITenantContext tenantContext, IImssFiscalConfrontaService service) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var validation = await validator.ValidateAsync(request);
            if (!validation.IsValid)
                return Results.BadRequest(new { errors = validation.Errors.Select(e => e.ErrorMessage) });

            var result = await service.CreateVoucherConceptAsync(request, cid);
            return result.IsSuccess ? Results.Created($"/api/v1/fiscal-confronta/voucher-concepts/{result.Value.Id}", result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("FiscalConfronta_CreateVoucherConcept");

        fiscalConfrontaGroup.MapGet("/xml-cfdi-audits", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext, IImssFiscalConfrontaService service) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var result = await service.GetXmlCfdiAuditsAsync(cid);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("FiscalConfronta_GetXmlCfdiAudits");

        fiscalConfrontaGroup.MapPost("/xml-cfdi-audits/ingest", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromBody] IngestXmlCfdiAuditRequest request,
            IValidator<IngestXmlCfdiAuditRequest> validator,
            ITenantContext tenantContext, IImssFiscalConfrontaService service) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var validation = await validator.ValidateAsync(request);
            if (!validation.IsValid)
                return Results.BadRequest(new { errors = validation.Errors.Select(e => e.ErrorMessage) });

            var result = await service.IngestXmlCfdiAuditAsync(request, cid);
            return result.IsSuccess ? Results.Created($"/api/v1/fiscal-confronta/xml-cfdi-audits/{result.Value.Id}", result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("FiscalConfronta_IngestXmlCfdiAudit");

        fiscalConfrontaGroup.MapPost("/xml-cfdi-audits/reconcile-cancellation", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromBody] ReconcileSatCancellationRequest request,
            IValidator<ReconcileSatCancellationRequest> validator,
            ITenantContext tenantContext, IImssFiscalConfrontaService service) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var validation = await validator.ValidateAsync(request);
            if (!validation.IsValid)
                return Results.BadRequest(new { errors = validation.Errors.Select(e => e.ErrorMessage) });

            var result = await service.ReconcileSatCancellationAsync(request, cid);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("FiscalConfronta_ReconcileSatCancellation");

        fiscalConfrontaGroup.MapGet("/taxes", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext, IImssFiscalConfrontaService service) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var result = await service.GetFiscalTaxesAsync(cid);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("FiscalConfronta_GetTaxes");

        fiscalConfrontaGroup.MapPost("/taxes", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromBody] CreateFiscalTaxMasterRequest request,
            IValidator<CreateFiscalTaxMasterRequest> validator,
            ITenantContext tenantContext, IImssFiscalConfrontaService service) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var validation = await validator.ValidateAsync(request);
            if (!validation.IsValid)
                return Results.BadRequest(new { errors = validation.Errors.Select(e => e.ErrorMessage) });

            var result = await service.CreateFiscalTaxAsync(request, cid);
            return result.IsSuccess ? Results.Created($"/api/v1/fiscal-confronta/taxes/{result.Value.Id}", result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("FiscalConfronta_CreateTax");

        fiscalConfrontaGroup.MapPost("/confronta-excel/stage", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromBody] StageImssConfrontaExcelRequest request,
            IValidator<StageImssConfrontaExcelRequest> validator,
            ITenantContext tenantContext, IImssFiscalConfrontaService service) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var validation = await validator.ValidateAsync(request);
            if (!validation.IsValid)
                return Results.BadRequest(new { errors = validation.Errors.Select(e => e.ErrorMessage) });

            var adjusted = request with { UploadedBy = tenantContext.CurrentUser ?? request.UploadedBy };
            var result = await service.StageImssConfrontaExcelAsync(adjusted, cid);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("FiscalConfronta_StageExcel");

        fiscalConfrontaGroup.MapGet("/confronta-excel/preview", async (
            [FromQuery] string token,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext, IImssFiscalConfrontaService service) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var result = await service.GetStagedImssConfrontaPreviewAsync(token, cid);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("FiscalConfronta_PreviewStagedExcel");

        fiscalConfrontaGroup.MapPost("/confronta-excel/confirm", async (
            [FromQuery] string token,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext, IImssFiscalConfrontaService service) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var result = await service.ConfirmStagedImssConfrontaAsync(token, cid, tenantContext.CurrentUser ?? "SYSTEM");
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("FiscalConfronta_ConfirmStagedExcel");

        fiscalConfrontaGroup.MapDelete("/confronta-excel/{token}", async (
            string token,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext, IImssFiscalConfrontaService service) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var result = await service.DeleteStagedImssConfrontaAsync(token, cid, tenantContext.CurrentUser ?? "SYSTEM");
            return result.IsSuccess ? Results.Ok(new { message = result.Value }) : Results.BadRequest(new { error = result.Error });
        }).WithName("FiscalConfronta_DeleteStagedExcel");

        fiscalConfrontaGroup.MapPost("/generic-layouts/execute", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromBody] ExecuteGenericLayoutUploadRequest request,
            ITenantContext tenantContext, IImssFiscalConfrontaService service) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var adjusted = request with { UploadedBy = tenantContext.CurrentUser ?? request.UploadedBy };
            var result = await service.ExecuteGenericLayoutUploadAsync(adjusted, cid);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("FiscalConfronta_ExecuteGenericLayoutUpload");

        MapCatalogLayoutsParity(fiscalConfrontaGroup);
        MapD01193TaxCalculationReportLegacyParity(fiscalConfrontaGroup);
        MapD01196ConfrontaReportsLegacyParity(fiscalConfrontaGroup);
        MapD01197DomainConfrontaReportsLegacyParity(fiscalConfrontaGroup);

        return app;
    }

    private static int ResolveCompanyId(int? companyId, int? companyIdHeader, ITenantContext ctx) =>
        companyId ?? companyIdHeader ?? (ctx.CurrentCompanyId > 0 ? ctx.CurrentCompanyId : 1);
}
