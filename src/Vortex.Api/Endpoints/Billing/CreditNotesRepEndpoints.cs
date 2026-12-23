using System.Threading;
using FluentValidation;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Dtos;
using Vortex.Application.Features.CreditNotesAndRep.Dtos;
using Vortex.Application.Features.CreditNotesAndRep.Interfaces;
using Vortex.Application.Interfaces;
using Vortex.Application.Tenancy;
using Vortex.Domain.Entities;

namespace Vortex.Api.Endpoints.Billing;

public static partial class CreditNotesRepEndpoints
{
    public static IEndpointRouteBuilder MapCreditNotesRepEndpoints(this IEndpointRouteBuilder app)
    {
        var creditNotesRepGroup = app.MapGroup("/api/v1/credit-notes-rep").WithTags("Credit Notes & REP Complements");

        creditNotesRepGroup.MapGet("/credit-notes", async (int companyId, int? page, int? pageSize, string? search, CreditNoteStatus? status, ICreditNoteAndRepService service, CancellationToken ct) =>
        {
            var result = await service.GetCreditNotesAsync(companyId, page ?? 1, pageSize ?? 10, search, status, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("CreditNotesRep_GetCreditNotes");

        creditNotesRepGroup.MapGet("/credit-notes/{id:int}", async (int id, ICreditNoteAndRepService service, CancellationToken ct) =>
        {
            var result = await service.GetCreditNoteByIdAsync(id, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound(result.Error);
        }).WithName("CreditNotesRep_GetCreditNoteById");

        creditNotesRepGroup.MapPost("/credit-notes", async (CreateCreditNoteCommand cmd, IValidator<CreateCreditNoteCommand> validator, ICreditNoteAndRepService service, CancellationToken ct) =>
        {
            var valRes = await validator.ValidateAsync(cmd, ct);
            if (!valRes.IsValid)
            {
                return Results.BadRequest(new { errors = valRes.Errors.Select(e => e.ErrorMessage) });
            }
            var result = await service.CreateCreditNoteAsync(cmd, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/credit-notes-rep/credit-notes/{result.Value.Id}", result.Value) : Results.BadRequest(result.Error);
        }).WithName("CreditNotesRep_CreateCreditNote");

        creditNotesRepGroup.MapPost("/credit-notes/{id:int}/authorize", async (int id, AuthorizeCreditNoteCommand cmd, IValidator<AuthorizeCreditNoteCommand> validator, ICreditNoteAndRepService service, CancellationToken ct) =>
        {
            if (id != cmd.CreditNoteId) cmd = cmd with { CreditNoteId = id };
            var valRes = await validator.ValidateAsync(cmd, ct);
            if (!valRes.IsValid)
            {
                return Results.BadRequest(new { errors = valRes.Errors.Select(e => e.ErrorMessage) });
            }
            var result = await service.AuthorizeCreditNoteAsync(cmd, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("CreditNotesRep_AuthorizeCreditNote");

        creditNotesRepGroup.MapPost("/credit-notes/{id:int}/stamp", async (int id, StampCreditNoteCommand cmd, IValidator<StampCreditNoteCommand> validator, ICreditNoteAndRepService service, CancellationToken ct) =>
        {
            if (id != cmd.CreditNoteId) cmd = cmd with { CreditNoteId = id };
            var valRes = await validator.ValidateAsync(cmd, ct);
            if (!valRes.IsValid)
            {
                return Results.BadRequest(new { errors = valRes.Errors.Select(e => e.ErrorMessage) });
            }
            var result = await service.StampCreditNoteAsync(cmd, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("CreditNotesRep_StampCreditNote");

        creditNotesRepGroup.MapPost("/credit-notes/apply", async (ApplyCreditNoteToInvoiceCommand cmd, IValidator<ApplyCreditNoteToInvoiceCommand> validator, ICreditNoteAndRepService service, CancellationToken ct) =>
        {
            var valRes = await validator.ValidateAsync(cmd, ct);
            if (!valRes.IsValid)
            {
                return Results.BadRequest(new { errors = valRes.Errors.Select(e => e.ErrorMessage) });
            }
            var result = await service.ApplyCreditNoteToInvoiceAsync(cmd, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("CreditNotesRep_ApplyCreditNote");

        creditNotesRepGroup.MapDelete("/credit-notes/applications/{id:int}", async (int id, ITenantContext tenantContext, ICreditNoteAndRepService service, CancellationToken ct) =>
        {
            var result = await service.CancelCreditNoteApplicationAsync(id, tenantContext.CurrentUser, ct);
            return result.IsSuccess ? Results.Ok(new { success = true }) : Results.BadRequest(result.Error);
        }).WithName("CreditNotesRep_CancelCreditNoteApplication");

        creditNotesRepGroup.MapGet("/payment-receipts", async (int companyId, int? page, int? pageSize, string? search, PaymentReceiptStatus? status, ICreditNoteAndRepService service, CancellationToken ct) =>
        {
            var result = await service.GetPaymentReceiptsAsync(companyId, page ?? 1, pageSize ?? 10, search, status, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("CreditNotesRep_GetPaymentReceipts");

        creditNotesRepGroup.MapGet("/payment-receipts/{id:int}", async (int id, ICreditNoteAndRepService service, CancellationToken ct) =>
        {
            var result = await service.GetPaymentReceiptByIdAsync(id, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound(result.Error);
        }).WithName("CreditNotesRep_GetPaymentReceiptById");

        creditNotesRepGroup.MapPost("/payment-receipts", async (CreatePaymentReceiptCommand cmd, IValidator<CreatePaymentReceiptCommand> validator, ICreditNoteAndRepService service, CancellationToken ct) =>
        {
            var valRes = await validator.ValidateAsync(cmd, ct);
            if (!valRes.IsValid)
            {
                return Results.BadRequest(new { errors = valRes.Errors.Select(e => e.ErrorMessage) });
            }
            var result = await service.CreatePaymentReceiptAsync(cmd, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/credit-notes-rep/payment-receipts/{result.Value.Id}", result.Value) : Results.BadRequest(result.Error);
        }).WithName("CreditNotesRep_CreatePaymentReceipt");

        creditNotesRepGroup.MapPost("/payment-receipts/{id:int}/stamp", async (int id, StampPaymentReceiptCommand cmd, IValidator<StampPaymentReceiptCommand> validator, ICreditNoteAndRepService service, CancellationToken ct) =>
        {
            if (id != cmd.PaymentReceiptId) cmd = cmd with { PaymentReceiptId = id };
            var valRes = await validator.ValidateAsync(cmd, ct);
            if (!valRes.IsValid)
            {
                return Results.BadRequest(new { errors = valRes.Errors.Select(e => e.ErrorMessage) });
            }
            var result = await service.StampPaymentReceiptAsync(cmd, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("CreditNotesRep_StampPaymentReceipt");

        creditNotesRepGroup.MapDelete("/payment-receipts/documents/{id:int}", async (int id, ITenantContext tenantContext, ICreditNoteAndRepService service, CancellationToken ct) =>
        {
            var result = await service.CancelPaymentReceiptApplicationAsync(id, tenantContext.CurrentUser, ct);
            return result.IsSuccess ? Results.Ok(new { success = true }) : Results.BadRequest(result.Error);
        }).WithName("CreditNotesRep_CancelPaymentReceiptApplication");

        creditNotesRepGroup.MapDelete("/payment-receipts/{id:int}", async (int id, ITenantContext tenantContext, ICreditNoteAndRepService service, CancellationToken ct) =>
        {
            var result = await service.CancelPaymentReceiptAsync(id, tenantContext.CurrentUser, ct);
            return result.IsSuccess ? Results.Ok(new { success = true }) : Results.BadRequest(result.Error);
        }).WithName("CreditNotesRep_CancelPaymentReceipt");

        creditNotesRepGroup.MapGet("/collection-forecast", async (int companyId, int? page, int? pageSize, string? search, CollectionForecastRiskLevel? riskLevel, ICreditNoteAndRepService service, CancellationToken ct) =>
        {
            var result = await service.GetCollectionForecastAsync(companyId, page ?? 1, pageSize ?? 10, search, riskLevel, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("CreditNotesRep_GetCollectionForecast");

        creditNotesRepGroup.MapGet("/stats", async (int companyId, ICreditNoteAndRepService service, CancellationToken ct) =>
        {
            var result = await service.GetStatsAsync(companyId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("CreditNotesRep_GetStats");

        MapWave01CreditNotesReportLegacyParity(creditNotesRepGroup);
        MapWave08CreditNoteCancelPickEndpoints(creditNotesRepGroup);

        return app;
    }
}
