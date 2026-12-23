using System.Threading;
using FluentValidation;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Dtos;
using Vortex.Application.Interfaces;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Procurement;

public static partial class VendorContraReceiptsEndpoints
{
    public static IEndpointRouteBuilder MapVendorContraReceiptsEndpoints(this IEndpointRouteBuilder app)
    {
        var contraReceiptsGroup = app.MapGroup("/api/v1/vendor-contra-receipts")
            .WithTags("Vendor Contra-Receipts & DIOT SAT");

        contraReceiptsGroup.MapGet("/summary", async (
            int? companyId,
            ITenantContext tenantContext, IVendorContraReceiptService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, tenantContext);
            var result = await service.GetDashboardSummaryAsync(cid, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result);
        }).WithName("GetVendorContraReceiptsSummary");

        contraReceiptsGroup.MapGet("/contra-receipts", async (
            int? companyId,
            string? status,
            string? search,
            int? pageNumber,
            int? pageSize,
            ITenantContext tenantContext, IVendorContraReceiptService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, tenantContext);
            var result = await service.GetContraReceiptsAsync(cid, status, search, pageNumber ?? 1, pageSize ?? 20, ct);
            return Results.Ok(result);
        }).WithName("GetContraReceiptsList");

        contraReceiptsGroup.MapGet("/contra-receipts/{id:int}", async (
            int id,
            int? companyId,
            ITenantContext tenantContext, IVendorContraReceiptService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, tenantContext);
            var result = await service.GetContraReceiptByIdAsync(id, cid, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound(result);
        }).WithName("GetContraReceiptDetailById");

        contraReceiptsGroup.MapPost("/contra-receipts", async (
            CreateVendorContraReceiptDto dto,
            IValidator<CreateVendorContraReceiptDto> validator,
            ITenantContext tenantContext, IVendorContraReceiptService service,
            CancellationToken ct) =>
        {
            var validationResult = await validator.ValidateAsync(dto, ct);
            if (!validationResult.IsValid)
                return Results.ValidationProblem(validationResult.ToDictionary());

            var result = await service.CreateContraReceiptAsync(dto, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/vendor-contra-receipts/contra-receipts/{result.Value!.Id}", result.Value) : Results.BadRequest(result);
        }).WithName("CreateContraReceiptDocument");

        contraReceiptsGroup.MapPost("/contra-receipts/{id:int}/approve", async (
            int id,
            string approvedBy,
            int? companyId,
            ITenantContext tenantContext, IVendorContraReceiptService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, tenantContext);
            var result = await service.ApproveContraReceiptAsync(id, cid, approvedBy, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result);
        }).WithName("ApproveContraReceiptDocument");

        contraReceiptsGroup.MapPost("/contra-receipts/{id:int}/cancel", async (
            int id,
            string cancelledBy,
            string cancellationReason,
            int? companyId,
            ITenantContext tenantContext, IVendorContraReceiptService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, tenantContext);
            var result = await service.CancelContraReceiptAsync(id, cid, cancelledBy, cancellationReason, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result);
        }).WithName("CancelContraReceiptDocument");

        contraReceiptsGroup.MapGet("/tax-invoices", async (
            int? companyId,
            string? search,
            bool? onlyUnassigned,
            int? pageNumber,
            int? pageSize,
            ITenantContext tenantContext, IVendorContraReceiptService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, tenantContext);
            var result = await service.GetTaxInvoicesAsync(cid, search, onlyUnassigned, pageNumber ?? 1, pageSize ?? 20, ct);
            return Results.Ok(result);
        }).WithName("GetVendorTaxInvoicesList");

        contraReceiptsGroup.MapPost("/tax-invoices", async (
            RegisterVendorTaxInvoiceDto dto,
            IValidator<RegisterVendorTaxInvoiceDto> validator,
            ITenantContext tenantContext, IVendorContraReceiptService service,
            CancellationToken ct) =>
        {
            var validationResult = await validator.ValidateAsync(dto, ct);
            if (!validationResult.IsValid)
                return Results.ValidationProblem(validationResult.ToDictionary());

            var result = await service.CreateTaxInvoiceAsync(dto, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/vendor-contra-receipts/tax-invoices/{result.Value!.Id}", result.Value) : Results.BadRequest(result);
        }).WithName("RegisterVendorTaxInvoiceDocument");

        contraReceiptsGroup.MapPost("/tax-invoices/{id:int}/validate", async (
            int id,
            int? companyId,
            ITenantContext tenantContext, IVendorContraReceiptService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, tenantContext);
            var result = await service.ValidateInvoiceAgainstSatAndEfosAsync(id, cid, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result);
        }).WithName("ValidateTaxInvoiceSatEfos");

        contraReceiptsGroup.MapGet("/beneficiaries", async (
            int? companyId,
            string? search,
            int? pageNumber,
            int? pageSize,
            ITenantContext tenantContext, IVendorContraReceiptService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, tenantContext);
            var result = await service.GetBeneficiariesAsync(cid, search, pageNumber ?? 1, pageSize ?? 20, ct);
            return Results.Ok(result);
        }).WithName("GetDisbursementBeneficiariesList");

        contraReceiptsGroup.MapPost("/beneficiaries", async (
            CreateDisbursementPaymentBeneficiaryDto dto,
            IValidator<CreateDisbursementPaymentBeneficiaryDto> validator,
            ITenantContext tenantContext, IVendorContraReceiptService service,
            CancellationToken ct) =>
        {
            var validationResult = await validator.ValidateAsync(dto, ct);
            if (!validationResult.IsValid)
                return Results.ValidationProblem(validationResult.ToDictionary());

            var result = await service.CreateBeneficiaryAsync(dto, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/vendor-contra-receipts/beneficiaries/{result.Value!.Id}", result.Value) : Results.BadRequest(result);
        }).WithName("CreateDisbursementBeneficiary");

        contraReceiptsGroup.MapGet("/diot-records", async (
            int? companyId,
            int? year,
            int? month,
            int? pageNumber,
            int? pageSize,
            ITenantContext tenantContext, IVendorContraReceiptService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, tenantContext);
            var result = await service.GetDiotRecordsAsync(cid, year, month, pageNumber ?? 1, pageSize ?? 50, ct);
            return Results.Ok(result);
        }).WithName("GetDiotTaxRecordsList");

        contraReceiptsGroup.MapPost("/diot-records/generate-batch", async (
            GenerateDiotBatchFileDto dto,
            IValidator<GenerateDiotBatchFileDto> validator,
            ITenantContext tenantContext, IVendorContraReceiptService service,
            CancellationToken ct) =>
        {
            var validationResult = await validator.ValidateAsync(dto, ct);
            if (!validationResult.IsValid)
                return Results.ValidationProblem(validationResult.ToDictionary());

            var result = await service.GenerateDiotBatchFileAsync(dto, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result);
        }).WithName("GenerateDiotBatchTxtFile");

        MapLegacyContraReceiptsParity(contraReceiptsGroup);

        return app;
    }

    private static int ResolveCompanyId(int? companyId, ITenantContext ctx) =>
        companyId.HasValue && companyId.Value > 0 ? companyId.Value : (ctx.CurrentCompanyId > 0 ? ctx.CurrentCompanyId : 1);
}
