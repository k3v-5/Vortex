using System;
using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Features.ProfitSharing.Dtos;
using Vortex.Application.Features.ProfitSharing.Services;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Payroll;

public static partial class ProfitSharingEndpoints
{
    public static IEndpointRouteBuilder MapProfitSharingEndpoints(this IEndpointRouteBuilder app)
    {
        var profitSharingGroup = app.MapGroup("/api/v1/profit-sharing")
            .WithTags("ProfitSharing")
            .RequireRateLimiting("fixed-by-ip");

        profitSharingGroup.MapGet("/kpis", async (
            int? companyId,
            int? fiscalYear,
            IProfitSharingService service,
            ITenantContext tenantContext,
            CancellationToken ct) =>
        {
            var cid = companyId ?? (tenantContext.CurrentCompanyId > 0 ? tenantContext.CurrentCompanyId : 1);
            var year = fiscalYear ?? DateTime.UtcNow.Year;
            var result = await service.GetDashboardKpisAsync(cid, year, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("ProfitSharing_GetKpis");

        profitSharingGroup.MapPost("/calculate-preview", async (
            CalculatePtuPreviewRequest request,
            IProfitSharingService service,
            CancellationToken ct) =>
        {
            var result = await service.CalculatePtuPreviewAsync(request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("ProfitSharing_CalculatePreview");

        profitSharingGroup.MapGet("/receipts", async (
            int? companyId,
            int? fiscalYear,
            string? status,
            IProfitSharingService service,
            ITenantContext tenantContext,
            CancellationToken ct) =>
        {
            var cid = companyId ?? (tenantContext.CurrentCompanyId > 0 ? tenantContext.CurrentCompanyId : 1);
            var year = fiscalYear ?? DateTime.UtcNow.Year;
            var result = await service.GetReceiptsAsync(cid, year, status, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("ProfitSharing_GetReceipts");

        profitSharingGroup.MapGet("/receipts/{id:int}", async (
            int id,
            IProfitSharingService service,
            CancellationToken ct) =>
        {
            var result = await service.GetReceiptByIdAsync(id, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound(new { error = result.Error });
        }).WithName("ProfitSharing_GetReceiptById");

        profitSharingGroup.MapPost("/receipts", async (
            CreateProfitSharingReceiptRequest request,
            IProfitSharingService service,
            CancellationToken ct) =>
        {
            var result = await service.CreateReceiptAsync(request, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/profit-sharing/receipts/{result.Value!.Id}", result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("ProfitSharing_CreateReceipt");

        profitSharingGroup.MapPost("/receipts/{id:int}/authorize", async (
            int id,
            AuthorizePtuReceiptRequest request,
            IProfitSharingService service,
            CancellationToken ct) =>
        {
            if (request.ReceiptId != id) request = request with { ReceiptId = id };
            var result = await service.AuthorizeReceiptAsync(request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("ProfitSharing_AuthorizeReceipt");

        profitSharingGroup.MapPut("/receipts/{id:int}/concepts", async (
            int id,
            EditPtuConceptRequest request,
            IProfitSharingService service,
            CancellationToken ct) =>
        {
            if (request.ReceiptId != id) request = request with { ReceiptId = id };
            var result = await service.EditReceiptConceptAsync(request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("ProfitSharing_EditReceiptConcept");

        profitSharingGroup.MapPost("/receipts/{id:int}/cancel", async (
            int id,
            string cancelledBy,
            string cancelReason,
            IProfitSharingService service,
            CancellationToken ct) =>
        {
            var result = await service.CancelReceiptAsync(id, cancelledBy, cancelReason, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("ProfitSharing_CancelReceipt");

        profitSharingGroup.MapPost("/receipts/{id:int}/stamp", async (
            int id,
            IProfitSharingService service,
            CancellationToken ct) =>
        {
            var result = await service.StampFiscalReceiptAsync(id, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("ProfitSharing_StampFiscalReceipt");

        profitSharingGroup.MapGet("/marbetes", async (
            int? companyId,
            int? fiscalYear,
            IProfitSharingService service,
            ITenantContext tenantContext,
            CancellationToken ct) =>
        {
            var cid = companyId ?? (tenantContext.CurrentCompanyId > 0 ? tenantContext.CurrentCompanyId : 1);
            var year = fiscalYear ?? DateTime.UtcNow.Year;
            var result = await service.GetMarbetesAsync(cid, year, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("ProfitSharing_GetMarbetes");

        profitSharingGroup.MapPost("/marbetes", async (
            RegisterMarbeteCaptureRequest request,
            IProfitSharingService service,
            CancellationToken ct) =>
        {
            var result = await service.CreateMarbeteAsync(request, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/profit-sharing/marbetes/{result.Value!.Id}", result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("ProfitSharing_RegisterMarbete");

        profitSharingGroup.MapGet("/provisions", async (
            int? companyId,
            IProfitSharingService service,
            ITenantContext tenantContext,
            CancellationToken ct) =>
        {
            var cid = companyId ?? (tenantContext.CurrentCompanyId > 0 ? tenantContext.CurrentCompanyId : 1);
            var result = await service.GetProvisionsCatalogAsync(cid, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("ProfitSharing_GetProvisions");

        profitSharingGroup.MapPost("/provisions", async (
            CreatePayrollProvisionRequest request,
            IProfitSharingService service,
            CancellationToken ct) =>
        {
            var result = await service.CreateProvisionAsync(request, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/profit-sharing/provisions/{result.Value!.Id}", result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("ProfitSharing_CreateProvision");

        profitSharingGroup.MapGet("/provision-entries", async (
            int? companyId,
            int? fiscalYear,
            int? month,
            IProfitSharingService service,
            ITenantContext tenantContext,
            CancellationToken ct) =>
        {
            var cid = companyId ?? (tenantContext.CurrentCompanyId > 0 ? tenantContext.CurrentCompanyId : 1);
            var year = fiscalYear ?? DateTime.UtcNow.Year;
            var result = await service.GetProvisionEntriesAsync(cid, year, month, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("ProfitSharing_GetProvisionEntries");

        profitSharingGroup.MapPost("/provision-entries/post-batch", async (
            PostProvisionMonthlyBatchRequest request,
            IProfitSharingService service,
            CancellationToken ct) =>
        {
            var result = await service.PostProvisionMonthlyBatchAsync(request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("ProfitSharing_PostProvisionBatch");

        profitSharingGroup.MapGet("/employer-liabilities", async (
            int? companyId,
            IProfitSharingService service,
            ITenantContext tenantContext,
            CancellationToken ct) =>
        {
            var cid = companyId ?? (tenantContext.CurrentCompanyId > 0 ? tenantContext.CurrentCompanyId : 1);
            var result = await service.GetEmployerLiabilitiesAsync(cid, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("ProfitSharing_GetEmployerLiabilities");

        profitSharingGroup.MapPost("/employer-liabilities", async (
            UpsertEmployerLiabilityRequest request,
            IProfitSharingService service,
            CancellationToken ct) =>
        {
            var result = await service.UpdateEmployerLiabilityAsync(request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("ProfitSharing_UpsertEmployerLiability");

        profitSharingGroup.MapPost("/disperse-layout", async (
            DispersePtuTreasuryLayoutRequest request,
            IProfitSharingService service,
            CancellationToken ct) =>
        {
            var result = await service.DispersePtuTreasuryLayoutAsync(request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("ProfitSharing_DisperseTreasuryLayout");

        MapD01188PtuStampedReportLegacyParity(profitSharingGroup);

        return app;
    }
}
