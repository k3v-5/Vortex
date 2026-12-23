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
    private static void MapPurchaseInvoiceLegacyParity(RouteGroupBuilder vendorPayableMatchingGroup)
    {
        vendorPayableMatchingGroup.MapGet("/purchase-invoices/legacy/{id:int}", async (
            int id,
            [FromHeader(Name = "X-Company-Id")] int? companyId,
            [FromQuery] int? queryCompanyId,
            ITenantContext tenantContext,
            IVendorAccountsPayableMatchingService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(queryCompanyId ?? companyId, tenantContext);
            var result = await service.GetPurchaseInvoiceLegacyByIdAsync(cid, id, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound(new { error = result.Error });
        }).WithName("VendorPayable_GetPurchaseInvoiceLegacyById");

        vendorPayableMatchingGroup.MapPost("/purchase-invoices/legacy", async (
            [FromBody] SaveVendorPurchaseInvoiceLegacyRequest request,
            IVendorAccountsPayableMatchingService service,
            CancellationToken ct) =>
        {
            var result = await service.SavePurchaseInvoiceLegacyAsync(request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("VendorPayable_SavePurchaseInvoiceLegacy");

        vendorPayableMatchingGroup.MapPost("/purchase-invoices/legacy/cost-centers", async (
            [FromBody] SaveVendorPayableCostCenterRequest request,
            IVendorAccountsPayableMatchingService service,
            CancellationToken ct) =>
        {
            var result = await service.SavePurchaseInvoiceCostCenterLegacyAsync(request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("VendorPayable_SavePurchaseInvoiceCostCenterLegacy");

        vendorPayableMatchingGroup.MapPost("/purchase-invoices/legacy/{id:int}/deferred", async (
            int id,
            [FromBody] ToggleVendorPayableFlagRequest request,
            IVendorAccountsPayableMatchingService service,
            CancellationToken ct) =>
        {
            var result = await service.TogglePurchaseInvoiceDeferredLegacyAsync(id, request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("VendorPayable_TogglePurchaseInvoiceDeferredLegacy");

        vendorPayableMatchingGroup.MapPost("/purchase-invoices/legacy/{id:int}/non-creditable", async (
            int id,
            [FromBody] ToggleVendorPayableFlagRequest request,
            IVendorAccountsPayableMatchingService service,
            CancellationToken ct) =>
        {
            var result = await service.TogglePurchaseInvoiceNonCreditableLegacyAsync(id, request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("VendorPayable_TogglePurchaseInvoiceNonCreditableLegacy");

        vendorPayableMatchingGroup.MapPost("/purchase-invoices/legacy/{id:int}/post-or-authorize", async (
            int id,
            [FromBody] PostVendorPayablePolicyRequest request,
            IVendorAccountsPayableMatchingService service,
            CancellationToken ct) =>
        {
            var result = await service.PostOrAuthorizePurchaseInvoiceLegacyAsync(id, request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("VendorPayable_PostOrAuthorizePurchaseInvoiceLegacy");

        vendorPayableMatchingGroup.MapDelete("/purchase-invoices/legacy/{id:int}", async (
            int id,
            [FromHeader(Name = "X-Company-Id")] int? companyId,
            [FromQuery] int? queryCompanyId,
            [FromQuery] string? user,
            ITenantContext tenantContext,
            IVendorAccountsPayableMatchingService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(queryCompanyId ?? companyId, tenantContext);
            var result = await service.DeletePurchaseInvoiceLegacyAsync(cid, id, user, ct);
            return result.IsSuccess ? Results.Ok(new { message = result.Value }) : Results.BadRequest(new { error = result.Error });
        }).WithName("VendorPayable_DeletePurchaseInvoiceLegacy");
    }
}
