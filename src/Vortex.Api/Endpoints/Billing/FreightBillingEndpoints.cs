using System.Linq;
using System.Threading;
using FluentValidation;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Features.FreightBilling.Dtos;
using Vortex.Application.Features.FreightBilling.Interfaces;
using Vortex.Domain.Entities;

namespace Vortex.Api.Endpoints.Billing;

public static partial class FreightBillingEndpoints
{
    public static IEndpointRouteBuilder MapFreightBillingEndpoints(this IEndpointRouteBuilder app)
    {
        var freightBillingGroup = app.MapGroup("/api/v1/freight-billing").WithTags("FreightBilling");

        freightBillingGroup.MapGet("/invoices", async (int companyId, int? page, int? pageSize, string? search, FreightInvoiceStatus? status, IFreightBillingService service, CancellationToken ct) =>
        {
            var result = await service.GetInvoicesPagedAsync(companyId, page ?? 1, pageSize ?? 10, search, status, ct);
            return Results.Ok(result);
        }).WithName("FreightBilling_GetInvoices");

        freightBillingGroup.MapGet("/invoices/{id:int}", async (int id, IFreightBillingService service, CancellationToken ct) =>
        {
            var result = await service.GetInvoiceByIdAsync(id, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound(result.Error);
        }).WithName("FreightBilling_GetInvoiceById");

        freightBillingGroup.MapGet("/pending-trips", async (int companyId, IFreightBillingService service, CancellationToken ct) =>
        {
            var list = await service.GetPendingTripsToBillAsync(companyId, ct);
            return Results.Ok(list);
        }).WithName("FreightBilling_GetPendingTrips");

        freightBillingGroup.MapPost("/invoices", async (CreateFreightInvoiceCommand cmd, IValidator<CreateFreightInvoiceCommand> validator, IFreightBillingService service, CancellationToken ct) =>
        {
            var valRes = await validator.ValidateAsync(cmd, ct);
            if (!valRes.IsValid)
            {
                return Results.BadRequest(new { errors = valRes.Errors.Select(e => e.ErrorMessage) });
            }
            var result = await service.CreateInvoiceFromTripsAsync(cmd, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/freight-billing/invoices/{result.Value.Id}", result.Value) : Results.BadRequest(result.Error);
        }).WithName("FreightBilling_CreateInvoice");

        freightBillingGroup.MapPost("/invoices/{id:int}/stamp", async (int id, StampFreightInvoiceCommand cmd, IValidator<StampFreightInvoiceCommand> validator, IFreightBillingService service, CancellationToken ct) =>
        {
            if (id != cmd.InvoiceId)
            {
                cmd = cmd with { InvoiceId = id };
            }
            var valRes = await validator.ValidateAsync(cmd, ct);
            if (!valRes.IsValid)
            {
                return Results.BadRequest(new { errors = valRes.Errors.Select(e => e.ErrorMessage) });
            }
            var result = await service.StampInvoiceAsync(cmd, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("FreightBilling_StampInvoice");

        freightBillingGroup.MapPost("/invoices/{id:int}/cancel", async (int id, CancelFreightInvoiceCommand cmd, IValidator<CancelFreightInvoiceCommand> validator, IFreightBillingService service, CancellationToken ct) =>
        {
            if (id != cmd.InvoiceId)
            {
                cmd = cmd with { InvoiceId = id };
            }
            var valRes = await validator.ValidateAsync(cmd, ct);
            if (!valRes.IsValid)
            {
                return Results.BadRequest(new { errors = valRes.Errors.Select(e => e.ErrorMessage) });
            }
            var result = await service.CancelInvoiceAsync(cmd, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("FreightBilling_CancelInvoice");

        freightBillingGroup.MapPost("/invoices/{id:int}/addenda", async (int id, InjectAddendaCommand cmd, IValidator<InjectAddendaCommand> validator, IFreightBillingService service, CancellationToken ct) =>
        {
            if (id != cmd.InvoiceId)
            {
                cmd = cmd with { InvoiceId = id };
            }
            var valRes = await validator.ValidateAsync(cmd, ct);
            if (!valRes.IsValid)
            {
                return Results.BadRequest(new { errors = valRes.Errors.Select(e => e.ErrorMessage) });
            }
            var result = await service.InjectAddendaAsync(cmd, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("FreightBilling_InjectAddenda");

        freightBillingGroup.MapGet("/addenda-definitions", async (int companyId, IFreightBillingService service, CancellationToken ct) =>
        {
            var list = await service.GetAddendaDefinitionsAsync(companyId, ct);
            return Results.Ok(list);
        }).WithName("FreightBilling_GetAddendaDefinitions");

        freightBillingGroup.MapGet("/config", async (int companyId, IFreightBillingService service, CancellationToken ct) =>
        {
            var config = await service.GetBillingConfigAsync(companyId, ct);
            return Results.Ok(config);
        }).WithName("FreightBilling_GetConfig");

        freightBillingGroup.MapPut("/config", async (UpdateFreightBillingConfigCommand cmd, IValidator<UpdateFreightBillingConfigCommand> validator, IFreightBillingService service, CancellationToken ct) =>
        {
            var valRes = await validator.ValidateAsync(cmd, ct);
            if (!valRes.IsValid)
            {
                return Results.BadRequest(new { errors = valRes.Errors.Select(e => e.ErrorMessage) });
            }
            var result = await service.UpdateBillingConfigAsync(cmd, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("FreightBilling_UpdateConfig");

        freightBillingGroup.MapGet("/stats", async (int companyId, IFreightBillingService service, CancellationToken ct) =>
        {
            var stats = await service.GetStatsAsync(companyId, ct);
            return Results.Ok(stats);
        }).WithName("FreightBilling_GetStats");

        MapCustomerInvoiceConfigParity(freightBillingGroup);
        MapCustomerContraReceiptsParity(freightBillingGroup);
        MapActiveInvoicesLegacyParity(freightBillingGroup);
        MapUsaInvoicesLegacyParity(freightBillingGroup);
        MapD01197CustomerContraReceiptReportLegacyParity(freightBillingGroup);
        MapD01198ContraReceiptInvoiceReportLegacyParity(freightBillingGroup);
        MapD01200CustomerStatementReportLegacyParity(freightBillingGroup);
        MapD01201CanceledAndOperationsLegacyParity(freightBillingGroup);

        return app;
    }
}
