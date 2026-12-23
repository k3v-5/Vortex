// —————————————————————————————————————————————————————————————————————————————
// <copyright file="BillingCfdiEndpoints.D01135CfdiCancellationLegacyParity.cs" company="Vortex">
// Copyright (c) Vortex. All rights reserved.
// </copyright>
// —————————————————————————————————————————————————————————————————————————————

using System.Threading;
using FluentValidation;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Dtos;
using Vortex.Application.Interfaces;

namespace Vortex.Api.Endpoints.Billing;

public static partial class BillingCfdiEndpoints
{
    private static void MapSubLotD01135CfdiCancellationLegacyParity(RouteGroupBuilder group)
    {
        // L694: brwCancelaCFDIEstatusSAT.aspx
        group.MapGet("/cancellation/sat-sync", async (
            [AsParameters] SatCfdiCancellationFilterRequest request,
            IValidator<SatCfdiCancellationFilterRequest> validator,
            IBillingAndCfdiService service,
            CancellationToken ct) =>
        {
            var val = await validator.ValidateAsync(request, ct);
            if (!val.IsValid)
                return Results.ValidationProblem(val.ToDictionary());

            var result = await service.GetSatCfdiCancellationSyncListAsync(request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        })
        .WithName("BillingCfdi_GetSatCfdiCancellationSyncList")
        .RequireAuthorization();

        group.MapPost("/cancellation/sat-sync", async (
            [FromBody] SyncSatCfdiStatusRequest request,
            IValidator<SyncSatCfdiStatusRequest> validator,
            IBillingAndCfdiService service,
            CancellationToken ct) =>
        {
            var val = await validator.ValidateAsync(request, ct);
            if (!val.IsValid)
                return Results.ValidationProblem(val.ToDictionary());

            var result = await service.SyncSatCfdiStatusAsync(request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        })
        .WithName("BillingCfdi_SyncSatCfdiStatus")
        .RequireAuthorization();

        group.MapPost("/cancellation/sat-sync/reactivate", async (
            [FromBody] ReactivateSatCfdiInvoiceRequest request,
            IValidator<ReactivateSatCfdiInvoiceRequest> validator,
            IBillingAndCfdiService service,
            CancellationToken ct) =>
        {
            var val = await validator.ValidateAsync(request, ct);
            if (!val.IsValid)
                return Results.ValidationProblem(val.ToDictionary());

            var result = await service.ReactivateSatCfdiInvoiceAsync(request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        })
        .WithName("BillingCfdi_ReactivateSatCfdiInvoice")
        .RequireAuthorization();

        // L697: brwCancelacionCFDI.aspx
        group.MapGet("/cancellation/workflows", async (
            [AsParameters] InvoiceCancellationWorkflowFilterRequest request,
            IValidator<InvoiceCancellationWorkflowFilterRequest> validator,
            IBillingAndCfdiService service,
            CancellationToken ct) =>
        {
            var val = await validator.ValidateAsync(request, ct);
            if (!val.IsValid)
                return Results.ValidationProblem(val.ToDictionary());

            var result = await service.GetInvoiceCancellationWorkflowsAsync(request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        })
        .WithName("BillingCfdi_GetInvoiceCancellationWorkflows")
        .RequireAuthorization();

        group.MapPost("/cancellation/workflows/process", async (
            [FromBody] ProcessInvoiceCancellationWorkflowRequest request,
            IValidator<ProcessInvoiceCancellationWorkflowRequest> validator,
            IBillingAndCfdiService service,
            CancellationToken ct) =>
        {
            var val = await validator.ValidateAsync(request, ct);
            if (!val.IsValid)
                return Results.ValidationProblem(val.ToDictionary());

            var result = await service.ProcessInvoiceCancellationWorkflowAsync(request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        })
        .WithName("BillingCfdi_ProcessInvoiceCancellationWorkflow")
        .RequireAuthorization();

        group.MapPost("/cancellation/workflows/relink", async (
            [FromBody] RelinkOrderToReplacementInvoiceRequest request,
            IValidator<RelinkOrderToReplacementInvoiceRequest> validator,
            IBillingAndCfdiService service,
            CancellationToken ct) =>
        {
            var val = await validator.ValidateAsync(request, ct);
            if (!val.IsValid)
                return Results.ValidationProblem(val.ToDictionary());

            var result = await service.RelinkOrderToReplacementInvoiceAsync(request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        })
        .WithName("BillingCfdi_RelinkOrderToReplacementInvoice")
        .RequireAuthorization();
    }
}
