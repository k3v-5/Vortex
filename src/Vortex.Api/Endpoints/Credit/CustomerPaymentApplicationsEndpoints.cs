using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Dtos;
using Vortex.Application.Services;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Credit;

public static partial class CustomerPaymentApplicationsEndpoints
{
    public static IEndpointRouteBuilder MapCustomerPaymentApplicationsEndpoints(this IEndpointRouteBuilder app)
    {
        var customerPaymentsGroup = app.MapGroup("/api/v1/customer-payment-applications").WithTags("Customer Payment Applications, Bank Deposits & CFDI 4.0 REP 2.0");

        customerPaymentsGroup.MapGet("/kpis", async (int? companyId, ICustomerPaymentApplicationService service) =>
        {
            var res = await service.GetKpisAsync(companyId);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("CustomerPayment_GetKpis");

        customerPaymentsGroup.MapGet("/deposits", async (int? companyId, int? beneficiarioId, string? estatus, string? search, ICustomerPaymentApplicationService service) =>
        {
            var res = await service.GetDepositsAsync(companyId, beneficiarioId, estatus, search);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("CustomerPayment_GetDeposits");

        customerPaymentsGroup.MapGet("/deposits/{id:int}", async (int id, ICustomerPaymentApplicationService service) =>
        {
            var res = await service.GetDepositByIdAsync(id);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.NotFound(new { error = res.Error });
        }).WithName("CustomerPayment_GetDepositById");

        customerPaymentsGroup.MapPost("/deposits", async (RegisterCustomerBankDepositRequest request, int companyId, string? user, ICustomerPaymentApplicationService service) =>
        {
            var res = await service.CreateDepositAsync(request, companyId, user ?? "TESORERIA");
            return res.IsSuccess ? Results.Created($"/api/v1/customer-payment-applications/deposits/{res.Value!.Id}", res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("CustomerPayment_CreateDeposit");

        customerPaymentsGroup.MapPost("/deposits/reconcile-spei", async (ReconcileDepositSpeiRequest request, int companyId, string? user, ICustomerPaymentApplicationService service) =>
        {
            var res = await service.ReconcileDepositSpeiAsync(request, companyId, user ?? "AUDITOR_SPEI");
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("CustomerPayment_ReconcileSpei");

        customerPaymentsGroup.MapGet("/applications", async (int? companyId, int? depositoId, int? beneficiarioId, string? estatus, ICustomerPaymentApplicationService service) =>
        {
            var res = await service.GetApplicationsAsync(companyId, depositoId, beneficiarioId, estatus);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("CustomerPayment_GetApplications");

        customerPaymentsGroup.MapGet("/applications/{id:int}", async (int id, ICustomerPaymentApplicationService service) =>
        {
            var res = await service.GetApplicationByIdAsync(id);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.NotFound(new { error = res.Error });
        }).WithName("CustomerPayment_GetApplicationById");

        customerPaymentsGroup.MapPost("/applications", async (CreateCustomerPaymentApplicationRequest request, int companyId, string? user, ICustomerPaymentApplicationService service) =>
        {
            var res = await service.CreateApplicationAsync(request, companyId, user ?? "COBRANZA");
            return res.IsSuccess ? Results.Created($"/api/v1/customer-payment-applications/applications/{res.Value!.Id}", res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("CustomerPayment_CreateApplication");

        customerPaymentsGroup.MapPost("/applications/cancel", async (CancelPaymentApplicationRequest request, int companyId, string? user, ICustomerPaymentApplicationService service) =>
        {
            var res = await service.CancelApplicationAsync(request, companyId, user ?? "SUPERVISOR_COBRANZA");
            return res.IsSuccess ? Results.Ok(new { success = res.Value }) : Results.BadRequest(new { error = res.Error });
        }).WithName("CustomerPayment_CancelApplication");

        customerPaymentsGroup.MapGet("/pending-invoices", async (int beneficiarioId, int companyId, ICustomerPaymentApplicationService service) =>
        {
            var res = await service.GetPendingInvoicesAsync(beneficiarioId, companyId);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("CustomerPayment_GetPendingInvoices");

        customerPaymentsGroup.MapGet("/complements", async (int? companyId, string? estatus, string? search, ICustomerPaymentApplicationService service) =>
        {
            var res = await service.GetPaymentComplementsAsync(companyId, estatus, search);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("CustomerPayment_GetComplements");

        customerPaymentsGroup.MapGet("/complements/{id:int}", async (int id, ICustomerPaymentApplicationService service) =>
        {
            var res = await service.GetPaymentComplementByIdAsync(id);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.NotFound(new { error = res.Error });
        }).WithName("CustomerPayment_GetComplementById");

        customerPaymentsGroup.MapPost("/complements/generate", async (GeneratePaymentComplementRepRequest request, int companyId, string? user, ICustomerPaymentApplicationService service) =>
        {
            var res = await service.GeneratePaymentComplementAsync(request, companyId, user ?? "TIMBRADOR_CFDI");
            return res.IsSuccess ? Results.Created($"/api/v1/customer-payment-applications/complements/{res.Value!.Id}", res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("CustomerPayment_GenerateComplement");

        customerPaymentsGroup.MapPost("/complements/cancel", async (CancelPaymentComplementRepRequest request, int companyId, string? user, ICustomerPaymentApplicationService service) =>
        {
            var res = await service.CancelPaymentComplementAsync(request, companyId, user ?? "FISCAL");
            return res.IsSuccess ? Results.Ok(new { success = res.Value }) : Results.BadRequest(new { error = res.Error });
        }).WithName("CustomerPayment_CancelComplement");

        customerPaymentsGroup.MapPost("/complements/legacy-save", async (
            [FromBody] SavePaymentComplementLegacyRequest request,
            [FromHeader(Name = "X-Company-Id")] int? companyId,
            ITenantContext tenantContext,
            ICustomerPaymentApplicationService service,
            CancellationToken ct) =>
        {
            var cid = companyId is > 0 ? companyId.Value : tenantContext.CurrentCompanyId;
            var res = await service.SavePaymentComplementLegacyAsync(request, cid, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("CustomerPayment_SaveComplementLegacy");

        customerPaymentsGroup.MapDelete("/complements/legacy/{id:int}", async (
            int id,
            [FromQuery] string? user,
            [FromHeader(Name = "X-Company-Id")] int? companyId,
            ITenantContext tenantContext,
            ICustomerPaymentApplicationService service,
            CancellationToken ct) =>
        {
            var cid = companyId is > 0 ? companyId.Value : tenantContext.CurrentCompanyId;
            var res = await service.DeletePaymentComplementLegacyAsync(id, cid, user ?? tenantContext.CurrentUser, ct);
            return res.IsSuccess ? Results.Ok(new { message = res.Value }) : Results.BadRequest(new { error = res.Error });
        }).WithName("CustomerPayment_DeleteComplementLegacy");

        customerPaymentsGroup.MapGet("/deposits/{id:int}/documents", async (int id, int companyId, ICustomerPaymentApplicationService service) =>
        {
            var res = await service.GetDepositDocumentsAsync(id, companyId);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("CustomerPayment_GetDepositDocuments");

        customerPaymentsGroup.MapPost("/deposits/documents", async (AttachDepositAttachmentRequest request, int companyId, string? user, ICustomerPaymentApplicationService service) =>
        {
            var res = await service.AttachDepositDocumentAsync(request, companyId, user ?? "EXPEDIENTE_DIGITAL");
            return res.IsSuccess ? Results.Created($"/api/v1/customer-payment-applications/deposits/documents/{res.Value!.Id}", res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("CustomerPayment_AttachDepositDocument");

        customerPaymentsGroup.MapCustomerDepositsParity();
        customerPaymentsGroup.MapSubLotD01192PaymentReportsLegacyParity();
        customerPaymentsGroup.MapSubLotD01195CollectionCutoffReportsLegacyParity();
        customerPaymentsGroup.MapSubLotD01203PaidInvoicesAndClientPaymentsLegacyParity();
        customerPaymentsGroup.MapWave01ClientPaymentsStampingReportLegacyParity();

        return app;
    }
}
