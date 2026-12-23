using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Dtos;
using Vortex.Application.Interfaces;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Billing;

public static partial class BillingCfdiEndpoints
{
    public static IEndpointRouteBuilder MapBillingCfdiEndpoints(this IEndpointRouteBuilder app)
    {
        var billingCfdiGroup = app.MapGroup("/api/v1/billing-cfdi").WithTags("Billing CFDI 4.0 and Carta Porte 3.1");

        billingCfdiGroup.MapGet("/kpis", async (long? companyId, ITenantContext tenantContext, IBillingAndCfdiService service) =>
        {
            var result = await service.GetBillingKpisAsync(ResolveCompanyId(companyId, tenantContext));
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("BillingCfdi_GetKpis");

        billingCfdiGroup.MapGet("/documents", async (long? companyId, string? tipoComprobante, string? estadoTimbrado, string? searchTerm, int? page, int? pageSize, ITenantContext tenantContext, IBillingAndCfdiService service) =>
        {
            var result = await service.GetCfdiDocumentsAsync(ResolveCompanyId(companyId, tenantContext), tipoComprobante, estadoTimbrado, searchTerm, page ?? 1, pageSize ?? 20);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("BillingCfdi_GetDocuments");

        billingCfdiGroup.MapGet("/documents/{id:long}", async (long id, IBillingAndCfdiService service) =>
        {
            var result = await service.GetCfdiDocumentByIdAsync(id);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound(new { error = result.Error });
        }).WithName("BillingCfdi_GetDocumentById");

        billingCfdiGroup.MapPost("/documents", async (CreateCfdiDocumentRequest request, IBillingAndCfdiService service) =>
        {
            var result = await service.CreateCfdiDocumentAsync(request);
            return result.IsSuccess ? Results.Created($"/api/v1/billing-cfdi/documents/{result.Value.Id}", result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("BillingCfdi_CreateDocument");

        billingCfdiGroup.MapPost("/documents/{id:long}/stamp", async (long id, string? performedBy, ITenantContext tenantContext, IBillingAndCfdiService service) =>
        {
            var result = await service.StampCfdiDocumentAsync(id, ResolveUser(performedBy, tenantContext));
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("BillingCfdi_StampDocument");

        billingCfdiGroup.MapGet("/carta-porte", async (long? companyId, string? searchTerm, int? page, int? pageSize, ITenantContext tenantContext, IBillingAndCfdiService service) =>
        {
            var result = await service.GetCartaPorteSupplementsAsync(ResolveCompanyId(companyId, tenantContext), searchTerm, page ?? 1, pageSize ?? 20);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("BillingCfdi_GetCartaPorteSupplements");

        billingCfdiGroup.MapGet("/carta-porte/{id:long}", async (long id, IBillingAndCfdiService service) =>
        {
            var result = await service.GetCartaPorteByIdAsync(id);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound(new { error = result.Error });
        }).WithName("BillingCfdi_GetCartaPorteById");

        billingCfdiGroup.MapPost("/carta-porte", async (CreateCartaPorteRequest request, IBillingAndCfdiService service) =>
        {
            var result = await service.CreateCartaPorteAsync(request);
            return result.IsSuccess ? Results.Created($"/api/v1/billing-cfdi/carta-porte/{result.Value.Id}", result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("BillingCfdi_CreateCartaPorte");

        billingCfdiGroup.MapPost("/carta-porte/{id:long}/stamp", async (long id, string? performedBy, ITenantContext tenantContext, IBillingAndCfdiService service) =>
        {
            var result = await service.StampCartaPorteAsync(id, ResolveUser(performedBy, tenantContext));
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("BillingCfdi_StampCartaPorte");

        billingCfdiGroup.MapGet("/retentions", async (long? companyId, int? ejercicio, string? cveRetenc, int? page, int? pageSize, ITenantContext tenantContext, IBillingAndCfdiService service) =>
        {
            var result = await service.GetRetentionPaymentsAsync(ResolveCompanyId(companyId, tenantContext), ejercicio, cveRetenc, page ?? 1, pageSize ?? 20);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("BillingCfdi_GetRetentions");

        billingCfdiGroup.MapGet("/retentions/{id:long}", async (long id, IBillingAndCfdiService service) =>
        {
            var result = await service.GetRetentionPaymentByIdAsync(id);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound(new { error = result.Error });
        }).WithName("BillingCfdi_GetRetentionById");

        billingCfdiGroup.MapPost("/retentions", async (CreateRetentionPaymentRequest request, IBillingAndCfdiService service) =>
        {
            var result = await service.CreateRetentionPaymentAsync(request);
            return result.IsSuccess ? Results.Created($"/api/v1/billing-cfdi/retentions/{result.Value.Id}", result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("BillingCfdi_CreateRetention");

        billingCfdiGroup.MapPost("/retentions/{id:long}/stamp", async (long id, string? performedBy, ITenantContext tenantContext, IBillingAndCfdiService service) =>
        {
            var result = await service.StampRetentionPaymentAsync(id, ResolveUser(performedBy, tenantContext));
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("BillingCfdi_StampRetention");

        billingCfdiGroup.MapGet("/cancellations", async (long? companyId, string? estatus, int? page, int? pageSize, ITenantContext tenantContext, IBillingAndCfdiService service) =>
        {
            var result = await service.GetCancellationRequestsAsync(ResolveCompanyId(companyId, tenantContext), estatus, page ?? 1, pageSize ?? 20);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("BillingCfdi_GetCancellations");

        billingCfdiGroup.MapPost("/cancellations", async (CreateCancellationRequest request, IBillingAndCfdiService service) =>
        {
            var result = await service.CreateCancellationRequestAsync(request);
            return result.IsSuccess ? Results.Created($"/api/v1/billing-cfdi/cancellations/{result.Value.Id}", result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("BillingCfdi_CreateCancellation");

        billingCfdiGroup.MapPost("/cancellations/{id:long}/process-sat", async (long id, string estatusSat, string? acuseXml, string? rejectReason, IBillingAndCfdiService service) =>
        {
            var result = await service.ProcessSatCancellationResponseAsync(id, estatusSat, acuseXml, rejectReason);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("BillingCfdi_ProcessSatCancellation");

        billingCfdiGroup.MapGet("/uso-cfdi", async (IBillingAndCfdiService service) =>
        {
            var result = await service.GetUsoCfdiCatalogAsync();
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("BillingCfdi_GetUsoCfdiCatalog");

        billingCfdiGroup.MapGet("/uso-cfdi/{id:long}", async (long id, IBillingAndCfdiService service) =>
        {
            var result = await service.GetUsoCfdiByIdAsync(id);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound(new { error = result.Error });
        }).WithName("BillingCfdi_GetUsoCfdiById");

        MapRetentionsLegacyParity(billingCfdiGroup);
        MapDocumentSeriesLegacyParity(billingCfdiGroup);
        MapD01113UsoCfdiLegacyParity(billingCfdiGroup);
        MapD01130VendorInvoiceLegacyParity(billingCfdiGroup);
        MapD01131FreightOrderAttachmentLegacyParity(billingCfdiGroup);
        MapSubLotD01133EmailOutboxLegacyParity(billingCfdiGroup);
        MapSubLotD01135CfdiCancellationLegacyParity(billingCfdiGroup);
        MapSubLotD01136CfdiAndCartaPorteLegacyParity(billingCfdiGroup);
        MapSubLotD01137TollCfdiReconciliationLegacyParity(billingCfdiGroup);
        MapSubLotD01139IssuedCfdiReportLegacyParity(billingCfdiGroup);
        MapD01179PendingBillingOrdersLegacyParity(billingCfdiGroup);
        MapD01181PendingOrdersInvoicingLegacyParity(billingCfdiGroup);
        MapD01181PendingB1UsaInvoicingLegacyParity(billingCfdiGroup);
        MapD01193MailInboxReportLegacyParity(billingCfdiGroup);
        MapD01194CancellationResetLegacyParity(billingCfdiGroup);
        MapD01195StampedCfdisReportLegacyParity(billingCfdiGroup);
        MapD01201AssetsBillingReportLegacyParity(billingCfdiGroup);
        MapD01202MasterInvoicesReportLegacyParity(billingCfdiGroup);
        MapWave01DebitNotesReportLegacyParity(billingCfdiGroup);
        MapWave02StampedBillingReportsLegacyParity(billingCfdiGroup);
        MapWave03PacFollowupLegacyParity(billingCfdiGroup);
        MapWave04ExternalCfdiUploadsEndpoints(billingCfdiGroup);

        return app;
    }

    private static long ResolveCompanyId(long? companyId, ITenantContext ctx) =>
        companyId.HasValue && companyId.Value > 0 ? companyId.Value : (ctx.CurrentCompanyId > 0 ? ctx.CurrentCompanyId : 1);

    private static string ResolveUser(string? performedBy, ITenantContext ctx) =>
        !string.IsNullOrWhiteSpace(performedBy) ? performedBy : (!string.IsNullOrWhiteSpace(ctx.CurrentUser) ? ctx.CurrentUser : "system");
}
