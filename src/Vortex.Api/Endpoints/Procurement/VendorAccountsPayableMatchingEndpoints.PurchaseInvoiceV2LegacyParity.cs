using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Dtos;
using Vortex.Application.Features.VendorAccountsPayableMatching.Services;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Procurement;

public static partial class VendorAccountsPayableMatchingEndpoints
{
    private static void MapPurchaseInvoiceV2LegacyParity(RouteGroupBuilder vendorPayableMatchingGroup)
    {
        vendorPayableMatchingGroup.MapGet("/purchase-invoices/v2/legacy/{id:int}", async (
            int id,
            [FromHeader(Name = "X-Company-Id")] int? companyId,
            [FromQuery] int? queryCompanyId,
            ITenantContext tenantContext,
            IVendorAccountsPayableMatchingService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(queryCompanyId ?? companyId, tenantContext);
            var result = await service.GetPurchaseInvoiceV2LegacyByIdAsync(cid, id, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound(new { error = result.Error });
        }).WithName("VendorPayable_GetPurchaseInvoiceV2LegacyById");

        vendorPayableMatchingGroup.MapPost("/purchase-invoices/v2/legacy", async (
            [FromBody] SavePurchaseInvoiceV2LegacyRequest request,
            IVendorAccountsPayableMatchingService service,
            CancellationToken ct) =>
        {
            var result = await service.SavePurchaseInvoiceV2LegacyAsync(request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("VendorPayable_SavePurchaseInvoiceV2Legacy");

        vendorPayableMatchingGroup.MapPost("/purchase-invoices/v2/legacy/{id:int}/remove-tax", async (
            int id,
            [FromBody] RemovePurchaseInvoiceTaxLegacyRequest request,
            IVendorAccountsPayableMatchingService service,
            CancellationToken ct) =>
        {
            var result = await service.RemovePurchaseInvoiceTaxLegacyAsync(id, request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("VendorPayable_RemovePurchaseInvoiceV2TaxLegacy");

        vendorPayableMatchingGroup.MapPost("/purchase-invoices/v2/legacy/{id:int}/regenerate-detail", async (
            int id,
            [FromBody] RegeneratePayablePolicyLegacyRequest request,
            IVendorAccountsPayableMatchingService service,
            CancellationToken ct) =>
        {
            var result = await service.RegeneratePurchaseInvoicePolicyDetailV2Async(id, request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("VendorPayable_RegeneratePurchaseInvoiceV2DetailLegacy");

        vendorPayableMatchingGroup.MapPost("/purchase-invoices/v2/legacy/{id:int}/apply-policy", async (
            int id,
            [FromBody] PostVendorPayablePolicyRequest request,
            IVendorAccountsPayableMatchingService service,
            CancellationToken ct) =>
        {
            var result = await service.PostPurchaseInvoiceV2PolicyAsync(id, request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("VendorPayable_PostPurchaseInvoiceV2PolicyLegacy");

        vendorPayableMatchingGroup.MapDelete("/purchase-invoices/v2/legacy/{id:int}", async (
            int id,
            [FromHeader(Name = "X-Company-Id")] int? companyId,
            [FromQuery] int? queryCompanyId,
            [FromQuery] string? user,
            ITenantContext tenantContext,
            IVendorAccountsPayableMatchingService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(queryCompanyId ?? companyId, tenantContext);
            var result = await service.DeletePurchaseInvoiceV2LegacyAsync(cid, id, user, ct);
            return result.IsSuccess ? Results.Ok(new { message = result.Value }) : Results.BadRequest(new { error = result.Error });
        }).WithName("VendorPayable_DeletePurchaseInvoiceV2Legacy");
    }
}
