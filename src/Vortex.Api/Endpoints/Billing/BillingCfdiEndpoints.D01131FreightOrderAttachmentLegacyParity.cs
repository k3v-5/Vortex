// —————————————————————————————————————————————————————————————————————————————
// <copyright file="BillingCfdiEndpoints.D01131FreightOrderAttachmentLegacyParity.cs" company="Vortex">
// Copyright (c) Vortex. All rights reserved.
// </copyright>
// —————————————————————————————————————————————————————————————————————————————

using System.Threading;
using FluentValidation;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Dtos;
using Vortex.Application.Interfaces;

namespace Vortex.Api.Endpoints.Billing
{
    public static partial class BillingCfdiEndpoints
    {
        public static void MapD01131FreightOrderAttachmentLegacyParity(RouteGroupBuilder group)
        {
            // L673: brwAñadirQuitarPedidoToFactura.aspx
            group.MapGet("/freight-order-attachments/customer/{invoiceId:int}", async (
                int invoiceId,
                IBillingAndCfdiService service,
                CancellationToken ct) =>
            {
                var result = await service.GetInvoiceCustomerNameAsync(invoiceId, ct);
                return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
            }).WithName("BillingCfdi_GetInvoiceCustomerName");

            group.MapPost("/freight-order-attachments/candidates", async (
                FreightOrderInvoiceCandidateFilterRequestDto request,
                IBillingAndCfdiService service,
                CancellationToken ct) =>
            {
                var result = await service.GetFreightOrderCandidatesAsync(request, ct);
                return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
            }).WithName("BillingCfdi_GetFreightOrderCandidates");

            group.MapPost("/freight-order-attachments/attach", async (
                AttachOrderToInvoiceRequestDto request,
                IValidator<AttachOrderToInvoiceRequestDto> validator,
                IBillingAndCfdiService service,
                CancellationToken ct) =>
            {
                var validation = await validator.ValidateAsync(request, ct);
                if (!validation.IsValid)
                {
                    return Results.BadRequest(new { errors = validation.Errors });
                }

                var result = await service.AttachOrderToInvoiceAsync(request, ct);
                return result.IsSuccess ? Results.Ok(new { message = result.Value }) : Results.BadRequest(new { error = result.Error });
            }).WithName("BillingCfdi_AttachOrderToInvoice");

            group.MapPost("/freight-order-attachments/detach", async (
                DetachOrderFromInvoiceRequestDto request,
                IValidator<DetachOrderFromInvoiceRequestDto> validator,
                IBillingAndCfdiService service,
                CancellationToken ct) =>
            {
                var validation = await validator.ValidateAsync(request, ct);
                if (!validation.IsValid)
                {
                    return Results.BadRequest(new { errors = validation.Errors });
                }

                var result = await service.DetachOrderFromInvoiceAsync(request, ct);
                return result.IsSuccess ? Results.Ok(new { message = result.Value }) : Results.BadRequest(new { error = result.Error });
            }).WithName("BillingCfdi_DetachOrderFromInvoice");
        }
    }
}
