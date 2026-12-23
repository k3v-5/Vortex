using System.Linq;
using System.Threading;
using FluentValidation;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Features.CommercialAgreements.Dtos;
using Vortex.Application.Features.CommercialAgreements.Services;

namespace Vortex.Api.Endpoints.Commercial;

public static partial class FreightCommercialAgreementsEndpoints
{
    public static IEndpointRouteBuilder MapFreightCommercialAgreementsEndpoints(this IEndpointRouteBuilder app)
    {
        var freightCommercialGroup = app.MapGroup("/api/v1/freight-commercial")
            .WithTags("Convenios Comerciales de Venta y Depósitos de Clientes")
            .RequireAuthorization();

        freightCommercialGroup.MapGet("/kpis", async (
            IFreightCommercialService service,
            CancellationToken ct) =>
        {
            var result = await service.GetKpisAsync(ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("FreightCommercial_GetKpis");

        freightCommercialGroup.MapGet("/agreements/{id:int}/products", async (
            int id,
            IFreightCommercialService service,
            CancellationToken ct) =>
        {
            var result = await service.GetAgreementProductsAsync(id, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("FreightCommercial_GetAgreementProducts");

        freightCommercialGroup.MapPost("/agreements/{id:int}/products", async (
            int id,
            [FromBody] CreateCommercialAgreementProductRequest request,
            IValidator<CreateCommercialAgreementProductRequest> validator,
            IFreightCommercialService service,
            CancellationToken ct) =>
        {
            var validation = await validator.ValidateAsync(request, ct);
            if (!validation.IsValid)
                return Results.BadRequest(new { errors = validation.Errors.Select(e => e.ErrorMessage) });

            var result = await service.CreateAgreementProductAsync(request, ct);
            return result.IsSuccess
                ? Results.Created($"/api/v1/freight-commercial/agreements/{id}/products/{result.Value!.Id}", result.Value)
                : Results.BadRequest(new { error = result.Error });
        }).WithName("FreightCommercial_CreateAgreementProduct");

        freightCommercialGroup.MapGet("/agreements/{id:int}/addendums", async (
            int id,
            IFreightCommercialService service,
            CancellationToken ct) =>
        {
            var result = await service.GetAgreementAddendumsAsync(id, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("FreightCommercial_GetAgreementAddendums");

        freightCommercialGroup.MapPost("/agreements/{id:int}/addendums", async (
            int id,
            [FromBody] CreateCommercialAgreementAddendumFolioRequest request,
            IValidator<CreateCommercialAgreementAddendumFolioRequest> validator,
            IFreightCommercialService service,
            CancellationToken ct) =>
        {
            var validation = await validator.ValidateAsync(request, ct);
            if (!validation.IsValid)
                return Results.BadRequest(new { errors = validation.Errors.Select(e => e.ErrorMessage) });

            var result = await service.CreateAgreementAddendumAsync(request, ct);
            return result.IsSuccess
                ? Results.Created($"/api/v1/freight-commercial/agreements/{id}/addendums/{result.Value!.Id}", result.Value)
                : Results.BadRequest(new { error = result.Error });
        }).WithName("FreightCommercial_CreateAgreementAddendum");

        freightCommercialGroup.MapGet("/agreements/approvals", async (
            [FromQuery] int? agreementId,
            IFreightCommercialService service,
            CancellationToken ct) =>
        {
            var result = await service.GetAgreementApprovalLogsAsync(agreementId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("FreightCommercial_GetAgreementApprovals");

        freightCommercialGroup.MapPost("/agreements/approvals/evaluate", async (
            [FromBody] EvaluateAgreementApprovalRequest request,
            IValidator<EvaluateAgreementApprovalRequest> validator,
            IFreightCommercialService service,
            CancellationToken ct) =>
        {
            var validation = await validator.ValidateAsync(request, ct);
            if (!validation.IsValid)
                return Results.BadRequest(new { errors = validation.Errors.Select(e => e.ErrorMessage) });

            var result = await service.EvaluateAgreementApprovalAsync(request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("FreightCommercial_EvaluateAgreementApproval");

        freightCommercialGroup.MapGet("/deposits", async (
            [FromQuery] int? customerId,
            IFreightCommercialService service,
            CancellationToken ct) =>
        {
            var result = await service.GetCustomerDepositsAsync(customerId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("FreightCommercial_GetCustomerDeposits");

        freightCommercialGroup.MapPost("/deposits", async (
            [FromBody] CreateCustomerFreightDepositRequest request,
            IValidator<CreateCustomerFreightDepositRequest> validator,
            IFreightCommercialService service,
            CancellationToken ct) =>
        {
            var validation = await validator.ValidateAsync(request, ct);
            if (!validation.IsValid)
                return Results.BadRequest(new { errors = validation.Errors.Select(e => e.ErrorMessage) });

            var result = await service.CreateCustomerDepositAsync(request, ct);
            return result.IsSuccess
                ? Results.Created($"/api/v1/freight-commercial/deposits/{result.Value!.Id}", result.Value)
                : Results.BadRequest(new { error = result.Error });
        }).WithName("FreightCommercial_CreateCustomerDeposit");

        freightCommercialGroup.MapGet("/deposits/refunds", async (
            [FromQuery] int? depositId,
            IFreightCommercialService service,
            CancellationToken ct) =>
        {
            var result = await service.GetDepositRefundsAsync(depositId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("FreightCommercial_GetDepositRefunds");

        freightCommercialGroup.MapPost("/deposits/refunds", async (
            [FromBody] CreateCustomerFreightDepositRefundRequest request,
            IValidator<CreateCustomerFreightDepositRefundRequest> validator,
            IFreightCommercialService service,
            CancellationToken ct) =>
        {
            var validation = await validator.ValidateAsync(request, ct);
            if (!validation.IsValid)
                return Results.BadRequest(new { errors = validation.Errors.Select(e => e.ErrorMessage) });

            var result = await service.CreateDepositRefundAsync(request, ct);
            return result.IsSuccess
                ? Results.Created($"/api/v1/freight-commercial/deposits/refunds/{result.Value!.Id}", result.Value)
                : Results.BadRequest(new { error = result.Error });
        }).WithName("FreightCommercial_CreateDepositRefund");

        freightCommercialGroup.MapGet("/credit-notes/reasons", async (
            IFreightCommercialService service,
            CancellationToken ct) =>
        {
            var result = await service.GetCreditNoteReasonsAsync(ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("FreightCommercial_GetCreditNoteReasons");

        freightCommercialGroup.MapPost("/credit-notes/reasons", async (
            [FromBody] CreateCommercialCreditNoteReasonRequest request,
            IValidator<CreateCommercialCreditNoteReasonRequest> validator,
            IFreightCommercialService service,
            CancellationToken ct) =>
        {
            var validation = await validator.ValidateAsync(request, ct);
            if (!validation.IsValid)
                return Results.BadRequest(new { errors = validation.Errors.Select(e => e.ErrorMessage) });

            var result = await service.CreateCreditNoteReasonAsync(request, ct);
            return result.IsSuccess
                ? Results.Created($"/api/v1/freight-commercial/credit-notes/reasons/{result.Value!.Id}", result.Value)
                : Results.BadRequest(new { error = result.Error });
        }).WithName("FreightCommercial_CreateCreditNoteReason");

        freightCommercialGroup.MapGet("/credit-notes", async (
            [FromQuery] int? customerId,
            IFreightCommercialService service,
            CancellationToken ct) =>
        {
            var result = await service.GetCreditNotesAsync(customerId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("FreightCommercial_GetCreditNotes");

        freightCommercialGroup.MapPost("/credit-notes", async (
            [FromBody] CreateCommercialFreightCreditNoteRequest request,
            IValidator<CreateCommercialFreightCreditNoteRequest> validator,
            IFreightCommercialService service,
            CancellationToken ct) =>
        {
            var validation = await validator.ValidateAsync(request, ct);
            if (!validation.IsValid)
                return Results.BadRequest(new { errors = validation.Errors.Select(e => e.ErrorMessage) });

            var result = await service.CreateCreditNoteAsync(request, ct);
            return result.IsSuccess
                ? Results.Created($"/api/v1/freight-commercial/credit-notes/{result.Value!.Id}", result.Value)
                : Results.BadRequest(new { error = result.Error });
        }).WithName("FreightCommercial_CreateCreditNote");

        freightCommercialGroup.MapGet("/payment-applications", async (
            [FromQuery] int? customerId,
            IFreightCommercialService service,
            CancellationToken ct) =>
        {
            var result = await service.GetPaymentApplicationsAsync(customerId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("FreightCommercial_GetPaymentApplications");

        freightCommercialGroup.MapPost("/payment-applications", async (
            [FromBody] CreateFreightInvoicePaymentApplicationRequest request,
            IValidator<CreateFreightInvoicePaymentApplicationRequest> validator,
            IFreightCommercialService service,
            CancellationToken ct) =>
        {
            var validation = await validator.ValidateAsync(request, ct);
            if (!validation.IsValid)
                return Results.BadRequest(new { errors = validation.Errors.Select(e => e.ErrorMessage) });

            var result = await service.CreatePaymentApplicationAsync(request, ct);
            return result.IsSuccess
                ? Results.Created($"/api/v1/freight-commercial/payment-applications/{result.Value!.Id}", result.Value)
                : Results.BadRequest(new { error = result.Error });
        }).WithName("FreightCommercial_CreatePaymentApplication");

        MapOrderClassificationsParityEndpoints(freightCommercialGroup);
        MapCustomerTransfersAndCodesParityEndpoints(freightCommercialGroup);
        return app;
    }
}
