using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Dtos;
using Vortex.Application.Interfaces;
using Vortex.Domain.Entities;

namespace Vortex.Api.Endpoints.Procurement;

public static partial class VendorInvoicingEndpoints
{
    public static IEndpointRouteBuilder MapVendorInvoicingEndpoints(this IEndpointRouteBuilder app)
    {
        var vendorInvoicingGroup = app.MapGroup("/api/v1/vendor-invoicing").WithTags("Vendor Invoicing & Accounts Payable (CXP)");

        vendorInvoicingGroup.MapGet("/invoices", async (int? vendorId, VendorInvoiceApprovalStatus? status, VendorExpenseCategory? category, IVendorInvoicingService service, CancellationToken ct) =>
        {
            var result = await service.GetInvoicesAsync(vendorId, status, category, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("VendorInvoicing_GetInvoices");

        vendorInvoicingGroup.MapGet("/invoices/{id:int}", async (int id, IVendorInvoicingService service, CancellationToken ct) =>
        {
            var result = await service.GetInvoiceByIdAsync(id, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound(result.Error);
        }).WithName("VendorInvoicing_GetInvoiceById");

        vendorInvoicingGroup.MapGet("/invoices/uuid/{uuid}", async (string uuid, IVendorInvoicingService service, CancellationToken ct) =>
        {
            var result = await service.GetInvoiceByUuidAsync(uuid, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound(result.Error);
        }).WithName("VendorInvoicing_GetInvoiceByUuid");

        vendorInvoicingGroup.MapPost("/invoices", async (RegisterVendorInvoiceRequest request, IVendorInvoicingService service, CancellationToken ct) =>
        {
            var result = await service.CreateVendorInvoiceAsync(request, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/vendor-invoicing/invoices/{result.Value.Id}", result.Value) : Results.BadRequest(result.Error);
        }).WithName("VendorInvoicing_RegisterInvoice");

        vendorInvoicingGroup.MapPost("/invoices/validate-sat", async (ValidateVendorInvoiceSatRequest request, IVendorInvoicingService service, CancellationToken ct) =>
        {
            var result = await service.ValidateSatAndBlacklistAsync(request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("VendorInvoicing_ValidateSat");

        vendorInvoicingGroup.MapPost("/invoices/authorize", async (AuthorizeVendorInvoiceRequest request, IVendorInvoicingService service, CancellationToken ct) =>
        {
            var result = await service.AuthorizeVendorInvoiceAsync(request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("VendorInvoicing_AuthorizeInvoice");

        vendorInvoicingGroup.MapPost("/invoices/batch-post", async (BatchPostVendorInvoicesRequest request, IVendorInvoicingService service, CancellationToken ct) =>
        {
            var result = await service.ProcessPostToAccountingAsync(request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("VendorInvoicing_BatchPost");

        vendorInvoicingGroup.MapPost("/invoices/carrier-complement", async (AttachVendorCarrierComplementRequest request, IVendorInvoicingService service, CancellationToken ct) =>
        {
            var result = await service.AttachCarrierComplementAsync(request, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/vendor-invoicing/invoices/{request.InvoiceId}/carrier-complement", result.Value) : Results.BadRequest(result.Error);
        }).WithName("VendorInvoicing_AttachCarrierComplement");

        vendorInvoicingGroup.MapPost("/invoices/cancel", async (RecordVendorInvoiceCancellationRequest request, IVendorInvoicingService service, CancellationToken ct) =>
        {
            var result = await service.CreateCancellationAsync(request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("VendorInvoicing_RecordCancellation");

        vendorInvoicingGroup.MapGet("/dashboard-summary", async (IVendorInvoicingService service, CancellationToken ct) =>
        {
            var result = await service.GetDashboardSummaryAsync(ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("VendorInvoicing_GetDashboardSummary");

        MapActiveVendorInvoicesLegacyParity(vendorInvoicingGroup);
        MapD01185ProcessVendorInvoicesLegacyParity(vendorInvoicingGroup);

        return app;
    }
}
