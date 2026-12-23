using System.Linq;
using System.Threading;
using FluentValidation;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Common.Documents;
using Vortex.Application.Features.Billing.DTOs;
using Vortex.Application.Features.Billing.Services;
using Vortex.Application.Features.Billing.Validators;
using Vortex.Application.Features.FleetMaster.Services;
using Vortex.Application.Tenancy;
using Vortex.Common.Results;

namespace Vortex.Api.Endpoints.Billing;

public static partial class InvoicesEndpoints
{
    public static IEndpointRouteBuilder MapInvoicesEndpoints(this IEndpointRouteBuilder app)
    {
        var billingGroup = app.MapGroup("/api/v1/billing/invoices").WithTags("Billing & Carta Porte");

        billingGroup.MapGet("/", async (
            string? status,
            string? clientRfc,
            string? search,
            int? page,
            int? pageSize,
            IInvoiceService service,
            CancellationToken ct) =>
        {
            var filter = new InvoiceFilterDto(status, clientRfc, search, page.GetValueOrDefault(1), pageSize.GetValueOrDefault(10));
            var result = await service.GetInvoicesAsync(filter, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result);
        }).WithName("ListInvoices");

        billingGroup.MapGet("/{id:int}", async (
            int id,
            IInvoiceService service,
            CancellationToken ct) =>
        {
            var result = await service.GetInvoiceByIdAsync(id, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound(result);
        }).WithName("GetInvoiceById");

        billingGroup.MapPost("/", async (
            CreateInvoiceDto dto,
            IValidator<CreateInvoiceDto> validator,
            IInvoiceService service,
            ITenantContext tenantContext,
            ICurrentUserContext userContext,
            CancellationToken ct) =>
        {
            if (!userContext.IsAuthenticated)
                return Results.Unauthorized();

            var validation = await validator.ValidateAsync(dto, ct);
            if (!validation.IsValid)
            {
                var errors = string.Join("; ", validation.Errors.Select(e => e.ErrorMessage));
                return Results.BadRequest(Result<InvoiceDetailsDto>.Failure(errors, "VALIDATION_FAILED"));
            }

            var authorizedCompanyId = userContext.CompanyId ?? (tenantContext.CurrentCompanyId > 0 ? tenantContext.CurrentCompanyId : 0);
            if (authorizedCompanyId <= 0)
            {
                if (!userContext.IsSuperAdmin || dto.CompanyId <= 0)
                {
                    return Results.Json(
                        new { error = "Missing or invalid tenant company context.", errorCode = "AUTH-403" },
                        statusCode: StatusCodes.Status403Forbidden);
                }
            }
            else if (dto.CompanyId <= 0)
            {
                dto = dto with { CompanyId = authorizedCompanyId };
            }
            else if (dto.CompanyId != authorizedCompanyId && !userContext.IsSuperAdmin)
            {
                return Results.Json(
                    new { error = "User does not have access to the specified company.", errorCode = "AUTH-403" },
                    statusCode: StatusCodes.Status403Forbidden);
            }

            var result = await service.CreateInvoiceAsync(dto, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/billing/invoices/{result.Value.Id}", result.Value) : Results.BadRequest(result);
        }).WithName("CreateInvoice");

        billingGroup.MapPost("/{id:int}/items", async (
            int id,
            AddInvoiceItemDto dto,
            IValidator<AddInvoiceItemDto> validator,
            IInvoiceService service,
            CancellationToken ct) =>
        {
            var validation = await validator.ValidateAsync(dto, ct);
            if (!validation.IsValid)
            {
                var errors = string.Join("; ", validation.Errors.Select(e => e.ErrorMessage));
                return Results.BadRequest(Result<InvoiceDetailsDto>.Failure(errors, "VALIDATION_FAILED"));
            }

            var result = await service.CreateItemAsync(id, dto, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result);
        }).WithName("AddInvoiceItem");

        billingGroup.MapPost("/{id:int}/stamp", async (
            int id,
            IInvoiceService service,
            CancellationToken ct) =>
        {
            var result = await service.StampAsync(id, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result);
        }).WithName("StampInvoice");

        billingGroup.MapPost("/{id:int}/cancel", async (
            int id,
            CancelInvoiceRequestDto dto,
            IValidator<CancelInvoiceRequestDto> validator,
            IInvoiceService service,
            CancellationToken ct) =>
        {
            var validation = await validator.ValidateAsync(dto, ct);
            if (!validation.IsValid)
            {
                var errors = string.Join("; ", validation.Errors.Select(e => e.ErrorMessage));
                return Results.BadRequest(Result<InvoiceDetailsDto>.Failure(errors, "VALIDATION_FAILED"));
            }

            var result = await service.CancelAsync(id, dto, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result);
        }).WithName("CancelInvoice");

        billingGroup.MapGet("/{id:int}/xml", async (
            int id,
            IInvoiceService service,
            CancellationToken ct) =>
        {
            var result = await service.GetXmlAsync(id, ct);
            return result.IsSuccess ? Results.Text(result.Value, "application/xml") : Results.NotFound(result);
        }).WithName("GetInvoiceXml");

        billingGroup.MapGet("/{id:int}/acuse", async (
            int id,
            IInvoiceService service,
            CancellationToken ct) =>
        {
            var result = await service.GetCancellationAcuseAsync(id, ct);
            return result.IsSuccess ? Results.Text(result.Value, "application/xml") : Results.NotFound(result);
        }).WithName("GetInvoiceCancellationAcuse");

        billingGroup.MapGet("/{id:int}/pdf", async (
            int id,
            IInvoiceService service,
            IFleetMasterService fleetMaster,
            IPdfDocumentService pdfService,
            CancellationToken ct) =>
        {
            var invRes = await service.GetInvoiceByIdAsync(id, ct);
            if (invRes.IsFailure || invRes.Value == null)
                return Results.NotFound(invRes);

            var inv = invRes.Value;
            var companyRes = await fleetMaster.GetCompanyByIdAsync(inv.CompanyId, ct);
            string emitterRfc = companyRes.IsSuccess && companyRes.Value != null ? companyRes.Value.Rfc : "XAXX010101000";
            string emitterName = companyRes.IsSuccess && companyRes.Value != null ? companyRes.Value.BusinessName : "Vortex ERP";
            string emitterRegime = companyRes.IsSuccess && companyRes.Value?.TaxProfile != null ? companyRes.Value.TaxProfile.TaxRegime : "601";

            var items = inv.Items.Select(i => new CfdiPdfLineItem(
                i.ProductServiceCode, i.Quantity, i.UnitCode, i.Description, i.UnitPrice, i.Subtotal)).ToList();

            var pdfReq = new CfdiPdfDocumentRequest(
                inv.Folio, inv.Serie, inv.IssueDateUtc, emitterRfc, emitterName, emitterRegime, inv.ExpeditionPlace,
                inv.ClientRfc, inv.ClientBusinessName, inv.ClientTaxRegime, inv.CfdiUse, inv.PaymentForm, inv.PaymentMethod,
                inv.Currency, inv.Totals.Subtotal, inv.Totals.TaxIvaAmount, inv.Totals.RetentionIvaAmount, inv.Totals.Total,
                items, inv.Timbre?.Uuid, inv.Timbre?.StampedAtUtc, inv.Timbre?.SatCertificateNumber,
                inv.Timbre?.CfdiDigitalStamp, inv.Timbre?.SatDigitalStamp, inv.Timbre?.SatOriginalString, inv.Timbre?.QrCode);

            var pdfRes = pdfService.GenerateCfdiInvoicePdf(pdfReq);
            if (pdfRes.IsFailure || pdfRes.Value == null)
                return Results.BadRequest(pdfRes);

            return Results.File(pdfRes.Value, "application/pdf", $"CFDI-{inv.Serie}{inv.Folio}.pdf");
        }).WithName("DownloadInvoicePdf");

        MapD01109PaymentTypesLegacyParity(billingGroup);
        MapD01120MassiveWorkerSalaryLegacyParity(billingGroup);
        MapD01123OrderAttachmentsLegacyParity(billingGroup);
        MapD01140PaymentComplementMonitorLegacyParity(billingGroup);
        MapD01141MonthlyTollPayableReconciliationLegacyParity(billingGroup);
        MapD01143TollTicketInvoiceLegacyParity(billingGroup);
        MapD01152TransitDamageLogLegacyParity(billingGroup);
        MapD01159PendingBillingAndStampingLegacyParity(billingGroup);
        MapD01165InvoiceStartDateReleaseLegacyParity(billingGroup);
        MapD01169CfdiStampingMonitorLegacyParity(billingGroup);
        MapD01170PendingDocsMonitorLegacyParity(billingGroup);
        MapD01183PendingPreInvoicesListLegacyParity(billingGroup);
        MapWave08CfdiCancelPickEndpoints(billingGroup);
        MapWave09CfdiVouchersPickEndpoints(billingGroup);
        MapWave11InvoicesPickEndpoints(billingGroup);
        MapWave14InvoicesPickEndpoints(billingGroup);
        MapWave17InvoicesOtherEndpoints(billingGroup);
        MapWave19InvoicesOtherEndpoints(billingGroup);
        MapWave20InvoicesOtherEndpoints(billingGroup);
        MapWave21InvoicesOtherEndpoints(billingGroup);
        MapWave23InvoicesOtherEndpoints(billingGroup);
        MapWave24InvoicesOtherEndpoints(billingGroup);
        MapWave25InvoicesOtherEndpoints(billingGroup);
        MapWave26InvoicesOtherEndpoints(billingGroup);

        return app;
    }
}
