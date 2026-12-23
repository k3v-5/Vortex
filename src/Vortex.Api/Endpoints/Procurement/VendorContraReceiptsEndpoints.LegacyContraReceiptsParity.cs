using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Dtos;
using Vortex.Application.Interfaces;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Procurement;

public static partial class VendorContraReceiptsEndpoints
{
    private static void MapLegacyContraReceiptsParity(RouteGroupBuilder contraReceiptsGroup)
    {
        contraReceiptsGroup.MapGet("/legacy/pending-invoices", async (
            [FromQuery] int? companyId,
            [FromQuery] int vendorId,
            ITenantContext tenantContext,
            IVendorContraReceiptService service,
            CancellationToken ct) =>
        {
            var cid = companyId is > 0 ? companyId.Value : tenantContext.CurrentCompanyId;
            var result = await service.SearchPendingInvoicesForVendorLegacyAsync(cid, vendorId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("VendorContraReceipts_PendingInvoicesLegacy");

        contraReceiptsGroup.MapPost("/legacy/header", async (
            [FromBody] SaveVendorContraReceiptHeaderLegacyRequest request,
            [FromQuery] int? companyId,
            ITenantContext tenantContext,
            IVendorContraReceiptService service,
            CancellationToken ct) =>
        {
            var cid = request.CompanyId > 0 ? request.CompanyId : (companyId is > 0 ? companyId.Value : tenantContext.CurrentCompanyId);
            var result = await service.SaveVendorContraReceiptHeaderLegacyAsync(request with { CompanyId = cid }, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("VendorContraReceipts_SaveHeaderLegacy");

        contraReceiptsGroup.MapPost("/legacy/link-invoices", async (
            [FromBody] BatchInvoicesToContraReceiptLegacyRequest request,
            [FromQuery] int? companyId,
            ITenantContext tenantContext,
            IVendorContraReceiptService service,
            CancellationToken ct) =>
        {
            var cid = request.CompanyId > 0 ? request.CompanyId : (companyId is > 0 ? companyId.Value : tenantContext.CurrentCompanyId);
            var result = await service.LinkInvoicesToContraReceiptLegacyAsync(request with { CompanyId = cid }, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("VendorContraReceipts_LinkInvoicesLegacy");

        contraReceiptsGroup.MapPost("/legacy/unlink-invoices", async (
            [FromBody] BatchInvoicesToContraReceiptLegacyRequest request,
            [FromQuery] int? companyId,
            ITenantContext tenantContext,
            IVendorContraReceiptService service,
            CancellationToken ct) =>
        {
            var cid = request.CompanyId > 0 ? request.CompanyId : (companyId is > 0 ? companyId.Value : tenantContext.CurrentCompanyId);
            var result = await service.UnlinkInvoicesFromContraReceiptLegacyAsync(request with { CompanyId = cid }, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("VendorContraReceipts_UnlinkInvoicesLegacy");

        contraReceiptsGroup.MapGet("/legacy/{id:int}/dual-currency-totals", async (
            int id,
            [FromQuery] int? companyId,
            ITenantContext tenantContext,
            IVendorContraReceiptService service,
            CancellationToken ct) =>
        {
            var cid = companyId is > 0 ? companyId.Value : tenantContext.CurrentCompanyId;
            var result = await service.GetDualCurrencyTotalsLegacyAsync(cid, id, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound(new { error = result.Error });
        }).WithName("VendorContraReceipts_DualCurrencyTotalsLegacy");

        contraReceiptsGroup.MapPut("/legacy/{id:int}/conditional-date", async (
            int id,
            [FromBody] UpdateContraReceiptDateLegacyRequest request,
            [FromQuery] int? companyId,
            ITenantContext tenantContext,
            IVendorContraReceiptService service,
            CancellationToken ct) =>
        {
            var cid = request.CompanyId > 0 ? request.CompanyId : (companyId is > 0 ? companyId.Value : tenantContext.CurrentCompanyId);
            var result = await service.UpdateContraReceiptDateIfEnabledLegacyAsync(request with { CompanyId = cid, ContraReceiptId = id }, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("VendorContraReceipts_ConditionalDateUpdateLegacy");

        contraReceiptsGroup.MapDelete("/legacy/{id:int}", async (
            int id,
            [FromQuery] int? companyId,
            [FromQuery] string? user,
            ITenantContext tenantContext,
            IVendorContraReceiptService service,
            CancellationToken ct) =>
        {
            var cid = companyId is > 0 ? companyId.Value : tenantContext.CurrentCompanyId;
            var result = await service.CancelContraReceiptLegacyAsync(cid, id, user ?? "SYSTEM", ct);
            return result.IsSuccess ? Results.Ok(new { message = result.Value }) : Results.BadRequest(new { error = result.Error });
        }).WithName("VendorContraReceipts_CancelLegacy");
    }
}
