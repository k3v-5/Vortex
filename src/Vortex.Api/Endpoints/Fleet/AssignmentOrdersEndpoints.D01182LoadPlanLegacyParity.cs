using System;
using System.Collections.Generic;
using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Dtos;
using Vortex.Application.Features.AssignmentOrders.Services;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Fleet;

public static partial class AssignmentOrdersEndpoints
{
    private static void MapD01182LoadPlanLegacyParity(RouteGroupBuilder assignmentOrdersGroup)
    {
        assignmentOrdersGroup.MapGet("/load-plan-orders", async (
            int? companyId,
            string? batchToken,
            string? agreementCode,
            string? originName,
            string? destinationName,
            string? bookingRef,
            string? trailerCode,
            string? unitCode,
            DateTime? startDateUtc,
            DateTime? endDateUtc,
            IAssignmentOrderService service,
            ITenantContext ctx,
            CancellationToken ct) =>
        {
            int cid = companyId is > 0 ? companyId.Value : (ctx.CurrentCompanyId > 0 ? ctx.CurrentCompanyId : 1);
            var res = await service.QueryLoadPlanOrderGenerationLegacyAsync(
                cid, batchToken, agreementCode, originName, destinationName, bookingRef, trailerCode, unitCode, startDateUtc, endDateUtc, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error, code = res.ErrorCode });
        }).WithName("AssignmentOrders_D01182QueryLoadPlanOrders").RequireAuthorization();

        assignmentOrdersGroup.MapPost("/load-plan-orders/generate", async (
            [FromBody] GenerateLoadPlanOrdersLegacyRequest request,
            IAssignmentOrderService service,
            ITenantContext ctx,
            CancellationToken ct) =>
        {
            var req = request with
            {
                CompanyId = request.CompanyId > 0 ? request.CompanyId : (ctx.CurrentCompanyId > 0 ? ctx.CurrentCompanyId : 1),
                PerformedBy = string.IsNullOrWhiteSpace(request.PerformedBy) ? ctx.CurrentUser : request.PerformedBy
            };
            var res = await service.GenerateLoadPlanOrdersLegacyAsync(req, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error, code = res.ErrorCode });
        }).WithName("AssignmentOrders_D01182GenerateLoadPlanOrders").RequireAuthorization();

        assignmentOrdersGroup.MapPut("/load-plan-orders/inline", async (
            [FromBody] SaveLoadPlanOrderInlineLegacyRequest request,
            IAssignmentOrderService service,
            ITenantContext ctx,
            CancellationToken ct) =>
        {
            var req = request with
            {
                CompanyId = request.CompanyId > 0 ? request.CompanyId : (ctx.CurrentCompanyId > 0 ? ctx.CurrentCompanyId : 1),
                PerformedBy = string.IsNullOrWhiteSpace(request.PerformedBy) ? ctx.CurrentUser : request.PerformedBy
            };
            var res = await service.SaveLoadPlanOrderInlineLegacyAsync(req, ct);
            return res.IsSuccess ? Results.Ok(res.Value)
                : res.ErrorCode == "NOT_FOUND" ? Results.NotFound(new { error = res.Error, code = res.ErrorCode })
                : Results.BadRequest(new { error = res.Error, code = res.ErrorCode });
        }).WithName("AssignmentOrders_D01182SaveLoadPlanOrderInline").RequireAuthorization();

        assignmentOrdersGroup.MapPut("/load-plan-orders/batch", async (
            [FromBody] SaveLoadPlanOrdersBatchLegacyRequest request,
            IAssignmentOrderService service,
            ITenantContext ctx,
            CancellationToken ct) =>
        {
            var req = request with
            {
                CompanyId = request.CompanyId > 0 ? request.CompanyId : (ctx.CurrentCompanyId > 0 ? ctx.CurrentCompanyId : 1),
                PerformedBy = string.IsNullOrWhiteSpace(request.PerformedBy) ? ctx.CurrentUser : request.PerformedBy
            };
            var res = await service.SaveLoadPlanOrdersBatchLegacyAsync(req, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error, code = res.ErrorCode });
        }).WithName("AssignmentOrders_D01182SaveLoadPlanOrdersBatch").RequireAuthorization();

        assignmentOrdersGroup.MapPost("/load-plan-orders/delete", async (
            int? companyId,
            [FromBody] IReadOnlyList<int> ids,
            string? performedBy,
            IAssignmentOrderService service,
            ITenantContext ctx,
            CancellationToken ct) =>
        {
            int cid = companyId is > 0 ? companyId.Value : (ctx.CurrentCompanyId > 0 ? ctx.CurrentCompanyId : 1);
            var res = await service.DeleteLoadPlanOrdersLegacyAsync(cid, ids, performedBy ?? ctx.CurrentUser, ct);
            return res.IsSuccess ? Results.Ok(new { deletedCount = res.Value }) : Results.BadRequest(new { error = res.Error, code = res.ErrorCode });
        }).WithName("AssignmentOrders_D01182DeleteLoadPlanOrders").RequireAuthorization();

        assignmentOrdersGroup.MapGet("/load-plan-calendar/summary", async (
            int? companyId,
            DateTime? monthAnchorDateUtc,
            IAssignmentOrderService service,
            ITenantContext ctx,
            CancellationToken ct) =>
        {
            int cid = companyId is > 0 ? companyId.Value : (ctx.CurrentCompanyId > 0 ? ctx.CurrentCompanyId : 1);
            var res = await service.QueryLoadPlanCalendarSummaryLegacyAsync(cid, monthAnchorDateUtc ?? DateTime.UtcNow, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error, code = res.ErrorCode });
        }).WithName("AssignmentOrders_D01182QueryLoadPlanCalendarSummary").RequireAuthorization();

        assignmentOrdersGroup.MapGet("/load-plan-calendar/grid", async (
            int? companyId,
            DateTime? dateUtc,
            string? tripType,
            string? clientName,
            string? businessLine,
            string? subBusinessLine,
            string? originName,
            string? destinationName,
            string? trailerCode,
            string? loadConfirmation,
            string? pickUpNumber,
            string? tractorCode,
            string? operatorName,
            string? status,
            IAssignmentOrderService service,
            ITenantContext ctx,
            CancellationToken ct) =>
        {
            int cid = companyId is > 0 ? companyId.Value : (ctx.CurrentCompanyId > 0 ? ctx.CurrentCompanyId : 1);
            var res = await service.QueryLoadPlanCalendarGridLegacyAsync(
                cid, dateUtc ?? DateTime.UtcNow.Date, tripType, clientName, businessLine, subBusinessLine,
                originName, destinationName, trailerCode, loadConfirmation, pickUpNumber, tractorCode, operatorName, status, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error, code = res.ErrorCode });
        }).WithName("AssignmentOrders_D01182QueryLoadPlanCalendarGrid").RequireAuthorization();

        assignmentOrdersGroup.MapPost("/load-plan-calendar", async (
            [FromBody] SaveLoadPlanCalendarEntryLegacyRequest request,
            IAssignmentOrderService service,
            ITenantContext ctx,
            CancellationToken ct) =>
        {
            var req = request with
            {
                CompanyId = request.CompanyId > 0 ? request.CompanyId : (ctx.CurrentCompanyId > 0 ? ctx.CurrentCompanyId : 1),
                PerformedBy = string.IsNullOrWhiteSpace(request.PerformedBy) ? ctx.CurrentUser : request.PerformedBy
            };
            var res = await service.SaveLoadPlanCalendarEntryLegacyAsync(req, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error, code = res.ErrorCode });
        }).WithName("AssignmentOrders_D01182SaveLoadPlanCalendarEntry").RequireAuthorization();
    }
}
