using System;
using System.Threading;
using FluentValidation;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Api.Extensions;
using Vortex.Application.Dtos;
using Vortex.Application.Features.Billing.Services;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Billing;

public static partial class InvoicesEndpoints
{
    private static void MapD01123OrderAttachmentsLegacyParity(RouteGroupBuilder billingGroup)
    {
        billingGroup.MapGet("/legacy/order-attachments/{invoiceId:int}/client", async (
            int invoiceId,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IInvoiceService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });

            var res = await service.GetInvoiceClientForOrderAttachLegacyAsync(cid, invoiceId, ct);
            return res.IsSuccess ? Results.Ok(new { clientName = res.Value }) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("Billing_D01123_GetInvoiceClientForOrderAttach");

        billingGroup.MapGet("/legacy/order-attachments/{invoiceId:int}/available-orders", async (
            int invoiceId,
            [FromQuery] int? companyId,
            [FromQuery] int? orderId,
            [FromQuery] DateTime? startDate,
            [FromQuery] DateTime? endDate,
            [FromQuery] string? customerName,
            [FromQuery] string? bookingReference,
            [FromQuery] string? agreementName,
            [FromQuery] bool? isFullTrip,
            [FromQuery] string? operatorName,
            [FromQuery] string? purchaseOrder,
            [FromQuery] string? status,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IInvoiceService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });

            var filter = new AvailableOrderForInvoiceFilterRequest(
                cid, invoiceId, orderId, startDate, endDate, customerName, bookingReference,
                agreementName, isFullTrip, operatorName, purchaseOrder, status);

            var res = await service.ListAvailableOrdersForInvoiceLegacyAsync(filter, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("Billing_D01123_ListAvailableOrdersForInvoice");

        billingGroup.MapGet("/legacy/order-attachments/{invoiceId:int}/attached-orders", async (
            int invoiceId,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IInvoiceService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });

            var res = await service.ListAttachedOrdersForInvoiceLegacyAsync(cid, invoiceId, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("Billing_D01123_ListAttachedOrdersForInvoice");

        billingGroup.MapPost("/legacy/order-attachments/attach", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            [FromBody] AttachOrderToInvoiceRequest request,
            IValidator<AttachOrderToInvoiceRequest> validator,
            ITenantContext tenantContext,
            IInvoiceService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, request.CompanyId, tenantContext);
            var normalized = request with { CompanyId = cid };
            var validationError = await EndpointTenantResolver.ValidateRequestAsync(validator, normalized, ct);
            if (validationError is not null) return validationError;

            var actor = EndpointTenantResolver.ResolveActor(request.User, tenantContext);
            var res = await service.AttachOrderToInvoiceLegacyAsync(cid, normalized, actor, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("Billing_D01123_AttachOrderToInvoice");

        billingGroup.MapPost("/legacy/order-attachments/detach", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            [FromBody] DetachOrderFromInvoiceRequest request,
            IValidator<DetachOrderFromInvoiceRequest> validator,
            ITenantContext tenantContext,
            IInvoiceService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, request.CompanyId, tenantContext);
            var normalized = request with { CompanyId = cid };
            var validationError = await EndpointTenantResolver.ValidateRequestAsync(validator, normalized, ct);
            if (validationError is not null) return validationError;

            var actor = EndpointTenantResolver.ResolveActor(request.User, tenantContext);
            var res = await service.DetachOrderFromInvoiceLegacyAsync(cid, normalized, actor, ct);
            return res.IsSuccess ? Results.Ok(new { message = res.Value }) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("Billing_D01123_DetachOrderFromInvoice");
    }
}
