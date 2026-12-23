using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Dtos;
using Vortex.Application.Interfaces;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Operations;

public static class FuelDieselAuditEndpoints
{
    public static IEndpointRouteBuilder MapFuelDieselAuditEndpoints(this IEndpointRouteBuilder app)
    {
        var fuelAuditGroup = app.MapGroup("/api/v1/fuel-diesel-audit").WithTags("Fuel, Diesel Audit, Vouchers & ECM Telemetry");

        fuelAuditGroup.MapGet("/dashboard-summary", async (int? companyId, IFuelDieselAuditService service, ITenantContext tenantContext, CancellationToken ct) =>
        {
            var cid = companyId.HasValue && companyId.Value > 0 ? companyId.Value : (tenantContext.CurrentCompanyId > 0 ? tenantContext.CurrentCompanyId : 1);
            var result = await service.GetDashboardSummaryAsync(cid, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("FuelDieselAudit_GetDashboardSummary");

        fuelAuditGroup.MapGet("/vouchers", async (int? companyId, string? status, IFuelDieselAuditService service, ITenantContext tenantContext, CancellationToken ct) =>
        {
            var cid = companyId.HasValue && companyId.Value > 0 ? companyId.Value : (tenantContext.CurrentCompanyId > 0 ? tenantContext.CurrentCompanyId : 1);
            var result = await service.GetFuelVouchersAsync(cid, status, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("FuelDieselAudit_GetFuelVouchers");

        fuelAuditGroup.MapGet("/vouchers/{id:int}", async (int id, IFuelDieselAuditService service, CancellationToken ct) =>
        {
            var result = await service.GetFuelVoucherByIdAsync(id, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound(result.Error);
        }).WithName("FuelDieselAudit_GetFuelVoucherById");

        fuelAuditGroup.MapPost("/vouchers", async (CreateFuelVoucherRequest request, IFuelDieselAuditService service, CancellationToken ct) =>
        {
            var result = await service.CreateFuelVoucherAsync(request, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/fuel-diesel-audit/vouchers/{result.Value.Id}", result.Value) : Results.BadRequest(result.Error);
        }).WithName("FuelDieselAudit_CreateFuelVoucher");

        fuelAuditGroup.MapGet("/dispensations", async (int? companyId, string? status, IFuelDieselAuditService service, ITenantContext tenantContext, CancellationToken ct) =>
        {
            var cid = companyId.HasValue && companyId.Value > 0 ? companyId.Value : (tenantContext.CurrentCompanyId > 0 ? tenantContext.CurrentCompanyId : 1);
            var result = await service.GetFuelDispensationsAsync(cid, status, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("FuelDieselAudit_GetFuelDispensations");

        fuelAuditGroup.MapPost("/dispensations", async (RegisterFuelDispensationRequest request, IFuelDieselAuditService service, CancellationToken ct) =>
        {
            var result = await service.CreateFuelDispensationAsync(request, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/fuel-diesel-audit/dispensations/{result.Value.Id}", result.Value) : Results.BadRequest(result.Error);
        }).WithName("FuelDieselAudit_RegisterFuelDispensation");

        fuelAuditGroup.MapGet("/ecm-audits", async (int? companyId, bool? onlyAnomalies, IFuelDieselAuditService service, ITenantContext tenantContext, CancellationToken ct) =>
        {
            var cid = companyId.HasValue && companyId.Value > 0 ? companyId.Value : (tenantContext.CurrentCompanyId > 0 ? tenantContext.CurrentCompanyId : 1);
            var result = await service.GetEcmAuditsAsync(cid, onlyAnomalies, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("FuelDieselAudit_GetEcmAudits");

        fuelAuditGroup.MapPost("/ecm-audits", async (AuditEcmPerformanceRequest request, IFuelDieselAuditService service, CancellationToken ct) =>
        {
            var result = await service.AuditEcmPerformanceAsync(request, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/fuel-diesel-audit/ecm-audits/{result.Value.Id}", result.Value) : Results.BadRequest(result.Error);
        }).WithName("FuelDieselAudit_AuditEcmPerformance");

        fuelAuditGroup.MapPost("/investigate-anomaly", async (InvestigateFuelAnomalyRequest request, IFuelDieselAuditService service, CancellationToken ct) =>
        {
            var result = await service.InvestigateFuelAnomalyAsync(request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("FuelDieselAudit_InvestigateFuelAnomaly");

        fuelAuditGroup.MapPost("/reconcile-invoice", async (ReconcileFuelWithVendorInvoiceRequest request, IFuelDieselAuditService service, CancellationToken ct) =>
        {
            var result = await service.ReconcileFuelWithVendorInvoiceAsync(request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("FuelDieselAudit_ReconcileFuelWithVendorInvoice");

        fuelAuditGroup.MapGet("/external-cards", async (int? companyId, IFuelDieselAuditService service, ITenantContext tenantContext, CancellationToken ct) =>
        {
            var cid = companyId.HasValue && companyId.Value > 0 ? companyId.Value : (tenantContext.CurrentCompanyId > 0 ? tenantContext.CurrentCompanyId : 1);
            var result = await service.GetExternalCardTransactionsAsync(cid, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("FuelDieselAudit_GetExternalCardTransactions");

        fuelAuditGroup.MapPost("/import-external-cards", async (ImportExternalCardBatchRequest request, IFuelDieselAuditService service, CancellationToken ct) =>
        {
            var result = await service.ImportExternalCardBatchAsync(request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("FuelDieselAudit_ImportExternalCardBatch");

        fuelAuditGroup.MapGet("/terminal-pricings", async (int? companyId, IFuelDieselAuditService service, ITenantContext tenantContext, CancellationToken ct) =>
        {
            var cid = companyId.HasValue && companyId.Value > 0 ? companyId.Value : (tenantContext.CurrentCompanyId > 0 ? tenantContext.CurrentCompanyId : 1);
            var result = await service.GetTerminalPricingsAsync(cid, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("FuelDieselAudit_GetTerminalPricings");

        fuelAuditGroup.MapPost("/terminal-pricings", async (UpsertFuelPricingRequest request, IFuelDieselAuditService service, CancellationToken ct) =>
        {
            var result = await service.UpdateTerminalPricingAsync(request, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/fuel-diesel-audit/terminal-pricings/{result.Value.Id}", result.Value) : Results.BadRequest(result.Error);
        }).WithName("FuelDieselAudit_UpsertTerminalPricing");

        return app;
    }
}
