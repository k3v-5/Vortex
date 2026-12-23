using System.Linq;
using System.Threading;
using FluentValidation;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Features.AdvancedFreightOrders.DTOs;
using Vortex.Application.Features.AdvancedFreightOrders.Services;
using Vortex.Domain.Entities;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Operations;

public static class AdvancedFreightOrdersEndpoints
{
    public static IEndpointRouteBuilder MapAdvancedFreightOrdersEndpoints(this IEndpointRouteBuilder app)
    {
        var advancedFreightOrdersGroup = app.MapGroup("/api/v1/advanced-freight-orders").WithTags("AdvancedFreightOrders");

        advancedFreightOrdersGroup.MapGet("/kpis", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader, ITenantContext tenantContext,
            IAdvancedFreightOrderService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var result = await service.GetKpisAsync(cid, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("AdvancedFreightOrders_GetKpis");

        advancedFreightOrdersGroup.MapGet("/edi/batches", async (
            [FromQuery] int? companyId,
            [FromQuery] EdiTransactionType? transactionType,
            [FromQuery] EdiBatchStatus? status,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader, ITenantContext tenantContext,
            IAdvancedFreightOrderService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var result = await service.GetEdiBatchesAsync(cid, transactionType, status, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("AdvancedFreightOrders_GetEdiBatches");

        advancedFreightOrdersGroup.MapPost("/edi/batches", async (
            [FromBody] UploadEdiBatchRequest request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader, ITenantContext tenantContext,
            IValidator<UploadEdiBatchRequest> validator,
            IAdvancedFreightOrderService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var valResult = await validator.ValidateAsync(request, ct);
            if (!valResult.IsValid)
                return Results.BadRequest(new { errors = valResult.Errors.Select(e => e.ErrorMessage) });

            var result = await service.UploadEdiBatchAsync(request, cid, "ApiUser", ct);
            return result.IsSuccess ? Results.Created($"/api/v1/advanced-freight-orders/edi/batches/{result.Value.Id}", result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("AdvancedFreightOrders_UploadEdiBatch");

        advancedFreightOrdersGroup.MapGet("/edi/errors", async (
            [FromQuery] int? batchId,
            [FromQuery] bool? isResolved,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader, ITenantContext tenantContext,
            IAdvancedFreightOrderService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var result = await service.GetEdiErrorsAsync(batchId, isResolved, cid, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("AdvancedFreightOrders_GetEdiErrors");

        advancedFreightOrdersGroup.MapPost("/edi/errors/{errorId:int}/resolve", async (
            int errorId,
            [FromBody] ResolveEdiErrorRequest request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader, ITenantContext tenantContext,
            IAdvancedFreightOrderService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var result = await service.ResolveEdiErrorAsync(errorId, request, cid, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("AdvancedFreightOrders_ResolveEdiError");

        advancedFreightOrdersGroup.MapGet("/plans", async (
            [FromQuery] int? companyId,
            [FromQuery] FreightOrderPlanStatus? status,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader, ITenantContext tenantContext,
            IAdvancedFreightOrderService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var result = await service.GetFreightOrderPlansAsync(cid, status, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("AdvancedFreightOrders_GetPlans");

        advancedFreightOrdersGroup.MapPost("/plans", async (
            [FromBody] CreateFreightOrderPlanRequest request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader, ITenantContext tenantContext,
            IValidator<CreateFreightOrderPlanRequest> validator,
            IAdvancedFreightOrderService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var valResult = await validator.ValidateAsync(request, ct);
            if (!valResult.IsValid)
                return Results.BadRequest(new { errors = valResult.Errors.Select(e => e.ErrorMessage) });

            var result = await service.CreateFreightOrderPlanAsync(request, cid, "ApiUser", ct);
            return result.IsSuccess ? Results.Created($"/api/v1/advanced-freight-orders/plans/{result.Value.Id}", result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("AdvancedFreightOrders_CreatePlan");

        advancedFreightOrdersGroup.MapPost("/plans/{planId:int}/execute", async (
            int planId,
            [FromBody] ExecuteFreightOrderPlanRequest request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader, ITenantContext tenantContext,
            IAdvancedFreightOrderService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var result = await service.ProcessFreightOrderPlanAsync(request with { PlanHeaderId = planId }, cid, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("AdvancedFreightOrders_ExecutePlan");

        advancedFreightOrdersGroup.MapGet("/additional-charges", async (
            [FromQuery] int? companyId,
            [FromQuery] AdditionalChargeStatus? status,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader, ITenantContext tenantContext,
            IAdvancedFreightOrderService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var result = await service.GetAdditionalChargeRequestsAsync(cid, status, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("AdvancedFreightOrders_GetAdditionalCharges");

        advancedFreightOrdersGroup.MapPost("/additional-charges", async (
            [FromBody] CreateAdditionalChargeRequest request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader, ITenantContext tenantContext,
            IValidator<CreateAdditionalChargeRequest> validator,
            IAdvancedFreightOrderService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var valResult = await validator.ValidateAsync(request, ct);
            if (!valResult.IsValid)
                return Results.BadRequest(new { errors = valResult.Errors.Select(e => e.ErrorMessage) });

            var result = await service.CreateAdditionalChargeRequestAsync(request, cid, "ApiUser", ct);
            return result.IsSuccess ? Results.Created($"/api/v1/advanced-freight-orders/additional-charges/{result.Value.Id}", result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("AdvancedFreightOrders_CreateAdditionalCharge");

        advancedFreightOrdersGroup.MapPost("/additional-charges/{id:int}/evaluate", async (
            int id,
            [FromBody] EvaluateAdditionalChargeDecisionRequest request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader, ITenantContext tenantContext,
            IAdvancedFreightOrderService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var result = await service.EvaluateAdditionalChargeAsync(id, request, cid, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("AdvancedFreightOrders_EvaluateAdditionalCharge");

        advancedFreightOrdersGroup.MapGet("/dispatch-audit", async (
            [FromQuery] int? companyId,
            [FromQuery] string? category,
            [FromQuery] bool? isRegularized,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader, ITenantContext tenantContext,
            IAdvancedFreightOrderService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var result = await service.GetDispatchAuditItemsAsync(cid, category, isRegularized, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("AdvancedFreightOrders_GetDispatchAudit");

        advancedFreightOrdersGroup.MapPost("/dispatch-audit", async (
            [FromBody] RegisterDispatchAuditItemRequest request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader, ITenantContext tenantContext,
            IValidator<RegisterDispatchAuditItemRequest> validator,
            IAdvancedFreightOrderService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var valResult = await validator.ValidateAsync(request, ct);
            if (!valResult.IsValid)
                return Results.BadRequest(new { errors = valResult.Errors.Select(e => e.ErrorMessage) });

            var result = await service.CreateDispatchAuditItemAsync(request, cid, "ApiUser", ct);
            return result.IsSuccess ? Results.Created($"/api/v1/advanced-freight-orders/dispatch-audit/{result.Value.Id}", result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("AdvancedFreightOrders_RegisterDispatchAudit");

        advancedFreightOrdersGroup.MapPost("/dispatch-audit/{id:int}/regularize", async (
            int id,
            [FromBody] RegularizeDispatchAuditItemRequest request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader, ITenantContext tenantContext,
            IAdvancedFreightOrderService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var result = await service.RegularizeDispatchAuditItemAsync(id, request, cid, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("AdvancedFreightOrders_RegularizeDispatchAudit");

        AdvancedFreightOrdersEndpointsD0191PreOrderLegacyParity.MapD0191PreOrderLegacyParity(advancedFreightOrdersGroup);

        return app;
    }

    private static int ResolveCompanyId(int? companyId, int? companyIdHeader, ITenantContext ctx) =>
        companyId ?? companyIdHeader ?? (ctx.CurrentCompanyId > 0 ? ctx.CurrentCompanyId : 1);
}
