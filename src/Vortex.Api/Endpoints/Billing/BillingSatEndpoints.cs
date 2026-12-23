using System.Linq;
using System.Threading;
using FluentValidation;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Features.BillingAndSat.DTOs;
using Vortex.Application.Features.BillingAndSat.Services;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Billing;

public static partial class BillingSatEndpoints
{
    public static IEndpointRouteBuilder MapBillingSatEndpoints(this IEndpointRouteBuilder app)
    {
        var billingSatGroup = app.MapGroup("/api/v1/billing-sat").WithTags("Billing & SAT Payments");

        billingSatGroup.MapGet("/kpis", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader, ITenantContext tenantContext,
            IBillingAndSatPaymentService service,
            CancellationToken ct) =>
        {
            var cid = ResolveRequiredCompanyId(companyId, companyIdHeader, tenantContext);
            var result = await service.GetKpisAsync(cid, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("BillingSat_GetKpis");

        billingSatGroup.MapGet("/credit-debit-notes", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader, ITenantContext tenantContext,
            [FromQuery] string? noteType,
            IBillingAndSatPaymentService service,
            CancellationToken ct) =>
        {
            var cid = ResolveOptionalCompanyId(companyId, companyIdHeader, tenantContext);
            var result = await service.GetCreditDebitNotesAsync(cid, noteType, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("BillingSat_GetCreditDebitNotes");

        billingSatGroup.MapPost("/credit-debit-notes", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader, ITenantContext tenantContext,
            [FromBody] CreateCreditDebitNoteCommand command,
            IValidator<CreateCreditDebitNoteCommand> validator,
            IBillingAndSatPaymentService service,
            CancellationToken ct) =>
        {
            var cid = ResolveRequiredCompanyId(companyId, companyIdHeader, tenantContext);
            var validationResult = await validator.ValidateAsync(command, ct);
            if (!validationResult.IsValid)
                return Results.BadRequest(new { errors = validationResult.Errors.Select(e => e.ErrorMessage) });

            var result = await service.CreateCreditDebitNoteAsync(cid, command, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/billing-sat/credit-debit-notes/{result.Value.Id}", result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("BillingSat_CreateCreditDebitNote");

        billingSatGroup.MapPost("/credit-debit-notes/{id:int}/stamp", async (
            int id,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader, ITenantContext tenantContext,
            IBillingAndSatPaymentService service,
            CancellationToken ct) =>
        {
            var cid = ResolveRequiredCompanyId(companyId, companyIdHeader, tenantContext);
            var result = await service.StampCreditDebitNoteAsync(cid, id, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("BillingSat_StampCreditDebitNote");

        billingSatGroup.MapGet("/billing-concepts", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader, ITenantContext tenantContext,
            IBillingAndSatPaymentService service,
            CancellationToken ct) =>
        {
            var cid = ResolveOptionalCompanyId(companyId, companyIdHeader, tenantContext);
            var result = await service.GetBillingConceptsAsync(cid, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("BillingSat_GetBillingConcepts");

        billingSatGroup.MapPost("/billing-concepts", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader, ITenantContext tenantContext,
            [FromBody] CreateBillingConceptItemCommand command,
            IValidator<CreateBillingConceptItemCommand> validator,
            IBillingAndSatPaymentService service,
            CancellationToken ct) =>
        {
            var cid = ResolveRequiredCompanyId(companyId, companyIdHeader, tenantContext);
            var validationResult = await validator.ValidateAsync(command, ct);
            if (!validationResult.IsValid)
                return Results.BadRequest(new { errors = validationResult.Errors.Select(e => e.ErrorMessage) });

            var result = await service.CreateBillingConceptAsync(cid, command, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/billing-sat/billing-concepts/{result.Value.Id}", result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("BillingSat_CreateBillingConcept");

        billingSatGroup.MapGet("/billing-concepts/legacy/{id:int}", async (
            int id,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader, ITenantContext tenantContext,
            IBillingAndSatPaymentService service,
            CancellationToken ct) =>
        {
            var cid = companyId ?? companyIdHeader ?? tenantContext.CurrentCompanyId;
            var result = await service.GetBillingConceptByIdLegacyAsync(cid, id, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound(new { error = result.Error });
        }).WithName("BillingSat_GetBillingConceptLegacyById");

        billingSatGroup.MapPost("/billing-concepts/legacy-save", async (
            [FromBody] SaveFiscalConceptLegacyCommand command,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader, ITenantContext tenantContext,
            IBillingAndSatPaymentService service,
            CancellationToken ct) =>
        {
            var cid = companyId ?? companyIdHeader ?? tenantContext.CurrentCompanyId;
            var result = await service.SaveBillingConceptLegacyAsync(cid, command, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("BillingSat_SaveBillingConceptLegacy");

        billingSatGroup.MapDelete("/billing-concepts/legacy/{id:int}", async (
            int id,
            [FromQuery] string? user,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader, ITenantContext tenantContext,
            IBillingAndSatPaymentService service,
            CancellationToken ct) =>
        {
            var cid = companyId ?? companyIdHeader ?? tenantContext.CurrentCompanyId;
            var result = await service.DeleteBillingConceptLegacyAsync(cid, id, user ?? tenantContext.CurrentUser, ct);
            return result.IsSuccess ? Results.Ok(new { message = result.Value }) : Results.BadRequest(new { error = result.Error });
        }).WithName("BillingSat_DeleteBillingConceptLegacy");

        billingSatGroup.MapPost("/billing-concepts/external-systems", async (
            [FromBody] AddBillingConceptExternalSystemCommand command,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader, ITenantContext tenantContext,
            IBillingAndSatPaymentService service,
            CancellationToken ct) =>
        {
            var cid = companyId ?? companyIdHeader ?? tenantContext.CurrentCompanyId;
            var result = await service.AddBillingConceptExternalSystemAsync(cid, command, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("BillingSat_AddBillingConceptExternalSystem");

        billingSatGroup.MapDelete("/billing-concepts/external-systems/{mappingId:int}", async (
            int mappingId,
            [FromQuery] string? user,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader, ITenantContext tenantContext,
            IBillingAndSatPaymentService service,
            CancellationToken ct) =>
        {
            var cid = companyId ?? companyIdHeader ?? tenantContext.CurrentCompanyId;
            var result = await service.DeleteBillingConceptExternalSystemAsync(cid, mappingId, user ?? tenantContext.CurrentUser, ct);
            return result.IsSuccess ? Results.Ok(new { message = result.Value }) : Results.BadRequest(new { error = result.Error });
        }).WithName("BillingSat_DeleteBillingConceptExternalSystem");

        billingSatGroup.MapGet("/payment-terms", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader, ITenantContext tenantContext,
            [FromQuery] string? termType,
            IBillingAndSatPaymentService service,
            CancellationToken ct) =>
        {
            var cid = ResolveOptionalCompanyId(companyId, companyIdHeader, tenantContext);
            var result = await service.GetPaymentTermsAsync(cid, termType, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("BillingSat_GetPaymentTerms");

        billingSatGroup.MapPost("/payment-terms", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader, ITenantContext tenantContext,
            [FromBody] CreateSatPaymentMethodTermCommand command,
            IValidator<CreateSatPaymentMethodTermCommand> validator,
            IBillingAndSatPaymentService service,
            CancellationToken ct) =>
        {
            var cid = ResolveRequiredCompanyId(companyId, companyIdHeader, tenantContext);
            var validationResult = await validator.ValidateAsync(command, ct);
            if (!validationResult.IsValid)
                return Results.BadRequest(new { errors = validationResult.Errors.Select(e => e.ErrorMessage) });

            var result = await service.CreatePaymentTermAsync(cid, command, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/billing-sat/payment-terms/{result.Value.Id}", result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("BillingSat_CreatePaymentTerm");

        billingSatGroup.MapGet("/client-policies", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader, ITenantContext tenantContext,
            IBillingAndSatPaymentService service,
            CancellationToken ct) =>
        {
            var cid = ResolveOptionalCompanyId(companyId, companyIdHeader, tenantContext);
            var result = await service.GetClientPoliciesAsync(cid, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("BillingSat_GetClientPolicies");

        billingSatGroup.MapPost("/client-policies", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader, ITenantContext tenantContext,
            [FromBody] CreateClientBillingSchedulePolicyCommand command,
            IBillingAndSatPaymentService service,
            CancellationToken ct) =>
        {
            var cid = ResolveRequiredCompanyId(companyId, companyIdHeader, tenantContext);
            var result = await service.CreateClientPolicyAsync(cid, command, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/billing-sat/client-policies/{result.Value.Id}", result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("BillingSat_CreateClientPolicy");

        billingSatGroup.MapGet("/cancellations", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader, ITenantContext tenantContext,
            IBillingAndSatPaymentService service,
            CancellationToken ct) =>
        {
            var cid = ResolveOptionalCompanyId(companyId, companyIdHeader, tenantContext);
            var result = await service.GetCancellationNoticesAsync(cid, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("BillingSat_GetCancellations");

        billingSatGroup.MapPost("/cancellations", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader, ITenantContext tenantContext,
            [FromBody] CreateFiscalCancellationNoticeCommand command,
            IValidator<CreateFiscalCancellationNoticeCommand> validator,
            IBillingAndSatPaymentService service,
            CancellationToken ct) =>
        {
            var cid = ResolveRequiredCompanyId(companyId, companyIdHeader, tenantContext);
            var validationResult = await validator.ValidateAsync(command, ct);
            if (!validationResult.IsValid)
                return Results.BadRequest(new { errors = validationResult.Errors.Select(e => e.ErrorMessage) });

            var result = await service.CreateCancellationNoticeAsync(cid, command, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/billing-sat/cancellations/{result.Value.Id}", result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("BillingSat_CreateCancellation");

        billingSatGroup.MapGet("/complements", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader, ITenantContext tenantContext,
            IBillingAndSatPaymentService service,
            CancellationToken ct) =>
        {
            var cid = ResolveOptionalCompanyId(companyId, companyIdHeader, tenantContext);
            var result = await service.GetComplementAttachmentsAsync(cid, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("BillingSat_GetComplements");

        billingSatGroup.MapPost("/complements", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader, ITenantContext tenantContext,
            [FromBody] CreateInvoiceComplementAttachmentCommand command,
            IBillingAndSatPaymentService service,
            CancellationToken ct) =>
        {
            var cid = ResolveRequiredCompanyId(companyId, companyIdHeader, tenantContext);
            var result = await service.CreateComplementAttachmentAsync(cid, command, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/billing-sat/complements/{result.Value.Id}", result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("BillingSat_CreateComplement");

        MapConceptCatalogV3LegacyParity(billingSatGroup);
        MapPaymentMethodsLegacyParity(billingSatGroup);
        MapVendorCreditNotesLegacyParity(billingSatGroup);
        MapD01108SatRelationTypesLegacyParity(billingSatGroup);

        return app;
    }

    private static int ResolveRequiredCompanyId(int? companyId, int? companyIdHeader, ITenantContext ctx) =>
        companyId ?? companyIdHeader ?? (ctx.CurrentCompanyId > 0 ? ctx.CurrentCompanyId : 1);

    private static int ResolveOptionalCompanyId(int? companyId, int? companyIdHeader, ITenantContext ctx) =>
        companyId ?? companyIdHeader ?? (ctx.CurrentCompanyId > 0 ? ctx.CurrentCompanyId : 0);
}
