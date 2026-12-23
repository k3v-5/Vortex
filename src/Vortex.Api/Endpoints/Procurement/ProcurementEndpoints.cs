using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Tenancy;
using ProcurementMgmt = Vortex.Application.Features.Procurement;

namespace Vortex.Api.Endpoints.Procurement;

public static partial class ProcurementEndpoints
{
    public static IEndpointRouteBuilder MapProcurementEndpoints(this IEndpointRouteBuilder app)
    {
        var procurementGroup = app.MapGroup("/api/v1/procurement").WithTags("Procurement");

        procurementGroup.MapGet("/requisitions", async (int? companyId, int? status, ProcurementMgmt.IProcurementService service, ITenantContext tenant, CancellationToken ct) =>
        {
            int effectiveCompanyId = companyId ?? (tenant.CurrentCompanyId != 0 ? tenant.CurrentCompanyId : 1);
            var result = await service.GetRequisitionsAsync(effectiveCompanyId, status, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("Procurement_GetRequisitions");

        procurementGroup.MapPost("/requisitions", async (ProcurementMgmt.CreatePurchaseRequisitionRequest request, int? companyId, ProcurementMgmt.IProcurementService service, ITenantContext tenant, CancellationToken ct) =>
        {
            int effectiveCompanyId = companyId ?? (tenant.CurrentCompanyId != 0 ? tenant.CurrentCompanyId : 1);
            var reqWithCompany = request with { CompanyId = effectiveCompanyId };
            var result = await service.CreateRequisitionAsync(reqWithCompany, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/procurement/requisitions/{result.Value.Id}", result.Value) : Results.BadRequest(result.Error);
        }).WithName("Procurement_CreateRequisition");

        procurementGroup.MapGet("/requisitions/{id:int}", async (int id, ProcurementMgmt.IProcurementService service, CancellationToken ct) =>
        {
            var result = await service.GetRequisitionByIdAsync(id, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound(result.Error);
        }).WithName("Procurement_GetRequisitionById");

        procurementGroup.MapPost("/quotations", async (ProcurementMgmt.CreateVendorQuotationRequest request, int? companyId, ProcurementMgmt.IProcurementService service, ITenantContext tenant, CancellationToken ct) =>
        {
            int effectiveCompanyId = companyId ?? (tenant.CurrentCompanyId != 0 ? tenant.CurrentCompanyId : 1);
            var reqWithCompany = request with { CompanyId = effectiveCompanyId };
            var result = await service.CreateQuotationAsync(reqWithCompany, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/procurement/quotations/{result.Value.Id}", result.Value) : Results.BadRequest(result.Error);
        }).WithName("Procurement_CreateQuotation");

        procurementGroup.MapGet("/quotations/by-requisition/{requisitionId:int}", async (int requisitionId, ProcurementMgmt.IProcurementService service, CancellationToken ct) =>
        {
            var result = await service.GetQuotationsByRequisitionAsync(requisitionId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("Procurement_GetQuotationsByRequisition");

        procurementGroup.MapPost("/quotations/select", async (ProcurementMgmt.SelectVendorQuotationRequest request, ProcurementMgmt.IProcurementService service, CancellationToken ct) =>
        {
            var result = await service.SelectQuotationAsync(request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("Procurement_SelectQuotation");

        procurementGroup.MapGet("/orders", async (int? companyId, int? status, ProcurementMgmt.IProcurementService service, ITenantContext tenant, CancellationToken ct) =>
        {
            int effectiveCompanyId = companyId ?? (tenant.CurrentCompanyId != 0 ? tenant.CurrentCompanyId : 1);
            var result = await service.GetPurchaseOrdersAsync(effectiveCompanyId, status, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("Procurement_GetOrders");

        procurementGroup.MapPost("/orders", async (ProcurementMgmt.CreateProcurementOrderRequest request, int? companyId, ProcurementMgmt.IProcurementService service, ITenantContext tenant, CancellationToken ct) =>
        {
            int effectiveCompanyId = companyId ?? (tenant.CurrentCompanyId != 0 ? tenant.CurrentCompanyId : 1);
            var reqWithCompany = request with { CompanyId = effectiveCompanyId };
            var result = await service.CreatePurchaseOrderAsync(reqWithCompany, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/procurement/orders/{result.Value.Id}", result.Value) : Results.BadRequest(result.Error);
        }).WithName("Procurement_CreateOrder");

        procurementGroup.MapGet("/orders/{id:int}", async (int id, ProcurementMgmt.IProcurementService service, CancellationToken ct) =>
        {
            var result = await service.GetPurchaseOrderByIdAsync(id, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound(result.Error);
        }).WithName("Procurement_GetOrderById");

        procurementGroup.MapPost("/orders/convert-requisition", async (ProcurementMgmt.ConvertRequisitionToOrderRequest request, ProcurementMgmt.IProcurementService service, CancellationToken ct) =>
        {
            var result = await service.ConvertRequisitionToOrderAsync(request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("Procurement_ConvertRequisition");

        procurementGroup.MapPost("/orders/approve", async (ProcurementMgmt.ApproveProcurementOrderRequest request, ProcurementMgmt.IProcurementService service, CancellationToken ct) =>
        {
            var result = await service.ApprovePurchaseOrderAsync(request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("Procurement_ApproveOrder");

        procurementGroup.MapPost("/requisitions/fulfill", async (ProcurementMgmt.FulfillRequisitionItemsRequest request, ProcurementMgmt.IProcurementService service, CancellationToken ct) =>
        {
            var result = await service.FulfillRequisitionItemsAsync(request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("Procurement_FulfillRequisition");

        procurementGroup.MapGet("/dashboard-summary", async (int? companyId, ProcurementMgmt.IProcurementService service, ITenantContext tenant, CancellationToken ct) =>
        {
            int effectiveCompanyId = companyId ?? (tenant.CurrentCompanyId != 0 ? tenant.CurrentCompanyId : 1);
            var result = await service.GetDashboardSummaryAsync(effectiveCompanyId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("Procurement_GetDashboardSummary");

        MapVendorQuotationParityEndpoints(procurementGroup);
        MapPurchaseOrderValidationLegacyParityEndpoints(procurementGroup);

        return app;
    }
}
