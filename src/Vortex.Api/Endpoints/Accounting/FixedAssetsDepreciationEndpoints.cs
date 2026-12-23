using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Dtos;
using Vortex.Application.Interfaces;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Accounting;

public static partial class FixedAssetsDepreciationEndpoints
{
    public static IEndpointRouteBuilder MapFixedAssetsDepreciationEndpoints(this IEndpointRouteBuilder app)
    {
        var fixedAssetsAndDepreciationGroup = app.MapGroup("/api/v1/fixed-assets-and-depreciation")
            .WithTags("Fixed Assets & Depreciation");

        fixedAssetsAndDepreciationGroup.MapGet("/kpi-summary", async (int? companyId, ITenantContext tenantContext, IFixedAssetManagementService service, CancellationToken ct) =>
        {
            var res = await service.GetKpiSummaryAsync(ResolveCompanyId(companyId, tenantContext), ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("FixedAssets_GetKpiSummary");

        fixedAssetsAndDepreciationGroup.MapGet("/asset-types", async (int? companyId, ITenantContext tenantContext, IFixedAssetManagementService service, CancellationToken ct) =>
        {
            var res = await service.GetFixedAssetTypesAsync(ResolveCompanyId(companyId, tenantContext), ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("FixedAssets_GetAssetTypes");

        fixedAssetsAndDepreciationGroup.MapPost("/asset-types", async (int? companyId, CreateFixedAssetTypeRequest request, string? user, ITenantContext tenantContext, IFixedAssetManagementService service, CancellationToken ct) =>
        {
            var res = await service.CreateFixedAssetTypeAsync(ResolveCompanyId(companyId, tenantContext), request, user ?? "USER", ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("FixedAssets_CreateAssetType");

        fixedAssetsAndDepreciationGroup.MapGet("/invoice-concepts", async (int? companyId, ITenantContext tenantContext, IFixedAssetManagementService service, CancellationToken ct) =>
        {
            var res = await service.GetFixedAssetInvoiceConceptsAsync(ResolveCompanyId(companyId, tenantContext), ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("FixedAssets_GetInvoiceConcepts");

        fixedAssetsAndDepreciationGroup.MapPost("/invoice-concepts", async (int? companyId, CreateFixedAssetInvoiceConceptRequest request, string? user, ITenantContext tenantContext, IFixedAssetManagementService service, CancellationToken ct) =>
        {
            var res = await service.CreateFixedAssetInvoiceConceptAsync(ResolveCompanyId(companyId, tenantContext), request, user ?? "USER", ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("FixedAssets_CreateInvoiceConcept");

        fixedAssetsAndDepreciationGroup.MapGet("/disposal-invoices", async (int? companyId, ITenantContext tenantContext, IFixedAssetManagementService service, CancellationToken ct) =>
        {
            var res = await service.GetDisposalInvoicesAsync(ResolveCompanyId(companyId, tenantContext), ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("FixedAssets_GetDisposalInvoices");

        fixedAssetsAndDepreciationGroup.MapGet("/disposal-invoices/{id:int}", async (int id, int? companyId, ITenantContext tenantContext, IFixedAssetManagementService service, CancellationToken ct) =>
        {
            var res = await service.GetDisposalInvoiceByIdAsync(ResolveCompanyId(companyId, tenantContext), id, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.NotFound(new { error = res.Error });
        }).WithName("FixedAssets_GetDisposalInvoiceById");

        fixedAssetsAndDepreciationGroup.MapPost("/disposal-invoices", async (int? companyId, CreateFixedAssetDisposalInvoiceRequest request, string? user, ITenantContext tenantContext, IFixedAssetManagementService service, CancellationToken ct) =>
        {
            var res = await service.CreateDisposalInvoiceAsync(ResolveCompanyId(companyId, tenantContext), request, user ?? "USER", ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("FixedAssets_CreateDisposalInvoice");

        fixedAssetsAndDepreciationGroup.MapPost("/disposal-invoices/{id:int}/stamp", async (int id, int? companyId, string? user, ITenantContext tenantContext, IFixedAssetManagementService service, CancellationToken ct) =>
        {
            var res = await service.StampDisposalInvoiceAsync(ResolveCompanyId(companyId, tenantContext), id, user ?? "USER", ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("FixedAssets_StampDisposalInvoice");

        fixedAssetsAndDepreciationGroup.MapPost("/disposal-invoices/cancel", async (int? companyId, CancelFixedAssetDisposalInvoiceRequest request, string? user, ITenantContext tenantContext, IFixedAssetManagementService service, CancellationToken ct) =>
        {
            var res = await service.CancelDisposalInvoiceAsync(ResolveCompanyId(companyId, tenantContext), request, user ?? "USER", ct);
            return res.IsSuccess ? Results.Ok(new { canceled = res.Value }) : Results.BadRequest(new { error = res.Error });
        }).WithName("FixedAssets_CancelDisposalInvoice");

        fixedAssetsAndDepreciationGroup.MapGet("/acquisition-invoices", async (int? companyId, ITenantContext tenantContext, IFixedAssetManagementService service, CancellationToken ct) =>
        {
            var res = await service.GetAcquisitionInvoicesAsync(ResolveCompanyId(companyId, tenantContext), ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("FixedAssets_GetAcquisitionInvoices");

        fixedAssetsAndDepreciationGroup.MapPost("/acquisition-invoices", async (int? companyId, RegisterFixedAssetAcquisitionInvoiceRequest request, string? user, ITenantContext tenantContext, IFixedAssetManagementService service, CancellationToken ct) =>
        {
            var res = await service.CreateAcquisitionInvoiceAsync(ResolveCompanyId(companyId, tenantContext), request, user ?? "USER", ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("FixedAssets_RegisterAcquisitionInvoice");

        fixedAssetsAndDepreciationGroup.MapGet("/depreciation-ledger", async (int? companyId, int? year, int? month, int? assetId, ITenantContext tenantContext, IFixedAssetManagementService service, CancellationToken ct) =>
        {
            var res = await service.GetDepreciationLedgerAsync(ResolveCompanyId(companyId, tenantContext), year, month, assetId, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("FixedAssets_GetDepreciationLedger");

        fixedAssetsAndDepreciationGroup.MapPost("/depreciation-ledger/generate", async (int? companyId, GenerateMonthlyDepreciationRequest request, string? user, ITenantContext tenantContext, IFixedAssetManagementService service, CancellationToken ct) =>
        {
            var res = await service.GenerateMonthlyDepreciationAsync(ResolveCompanyId(companyId, tenantContext), request, user ?? "USER", ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("FixedAssets_GenerateMonthlyDepreciation");

        fixedAssetsAndDepreciationGroup.MapPost("/depreciation-ledger/cancel", async (int? companyId, CancelMonthlyDepreciationPolicyRequest request, string? user, ITenantContext tenantContext, IFixedAssetManagementService service, CancellationToken ct) =>
        {
            var res = await service.CancelDepreciationPolicyAsync(ResolveCompanyId(companyId, tenantContext), request, user ?? "USER", ct);
            return res.IsSuccess ? Results.Ok(new { canceled = res.Value }) : Results.BadRequest(new { error = res.Error });
        }).WithName("FixedAssets_CancelDepreciationPolicy");

        fixedAssetsAndDepreciationGroup.MapGet("/telemetry", async (int? companyId, ITenantContext tenantContext, IFixedAssetManagementService service, CancellationToken ct) =>
        {
            var res = await service.GetTelemetryPositionsAsync(ResolveCompanyId(companyId, tenantContext), ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("FixedAssets_GetTelemetry");

        fixedAssetsAndDepreciationGroup.MapPost("/telemetry/update", async (int? companyId, UpdateAssetTelemetryRequest request, string? user, ITenantContext tenantContext, IFixedAssetManagementService service, CancellationToken ct) =>
        {
            var res = await service.UpdateTelemetryPositionAsync(ResolveCompanyId(companyId, tenantContext), request, user ?? "TELEMETRY_ENGINE", ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("FixedAssets_UpdateTelemetry");

        fixedAssetsAndDepreciationGroup.MapGet("/idle-units", async (int? companyId, ITenantContext tenantContext, IFixedAssetManagementService service, CancellationToken ct) =>
        {
            var res = await service.GetIdleUnitMonitoringListAsync(ResolveCompanyId(companyId, tenantContext), ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("FixedAssets_GetIdleUnits");

        fixedAssetsAndDepreciationGroup.MapPost("/idle-units/authorize-dispatch", async (int? companyId, AuthorizeIdleUnitDispatchDto request, string? user, ITenantContext tenantContext, IFixedAssetManagementService service, CancellationToken ct) =>
        {
            var res = await service.AuthorizeIdleUnitDispatchAsync(ResolveCompanyId(companyId, tenantContext), request, user ?? "TRAFFIC_SUPERVISOR", ct);
            return res.IsSuccess ? Results.Ok(new { authorized = res.Value }) : Results.BadRequest(new { error = res.Error });
        }).WithName("FixedAssets_AuthorizeIdleUnitDispatch");

        MapD01199UnitDepreciationReportLegacyParity(fixedAssetsAndDepreciationGroup);

        return app;
    }

    private static int ResolveCompanyId(int? companyId, ITenantContext ctx) =>
        companyId.HasValue && companyId.Value > 0 ? companyId.Value : (ctx.CurrentCompanyId > 0 ? ctx.CurrentCompanyId : 1);
}
