using System;
using Vortex.Api.Extensions;
using System.Linq;
using System.Threading;
using FluentValidation;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Features.ExtraordinaryExpensesAudit.Dtos;
using Vortex.Application.Features.ExtraordinaryExpensesAudit.Services;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Accounting;

public static partial class ExtraordinaryExpensesAuditEndpoints
{
    public static IEndpointRouteBuilder MapExtraordinaryExpensesAuditEndpoints(this IEndpointRouteBuilder app)
    {
        var expenseAuditGroup = app.MapGroup("/api/v1/extraordinary-expenses-audit")
            .WithTags("Auditoría de Gastos Extraordinarios, Cancelaciones y Reposiciones")
            .RequireAuthorization();

        expenseAuditGroup.MapGet("/kpis", async (
            ITenantContext tenantContext, IExtraordinaryExpenseAuditService service,
            [FromQuery] int? companyId,
            CancellationToken ct) =>
        {
            var compId = ResolveCompanyId(companyId, tenantContext);
            var kpis = await service.GetKpisAsync(compId, ct);
            return Results.Ok(kpis);
        }).WithName("ExtraordinaryExpenseAudit_GetKpis");

        expenseAuditGroup.MapGet("/receipts", async (
            ITenantContext tenantContext, IExtraordinaryExpenseAuditService service,
            [FromQuery] int? companyId,
            [FromQuery] int? driverId,
            CancellationToken ct) =>
        {
            var compId = ResolveCompanyId(companyId, tenantContext);
            var list = await service.GetReceiptsAsync(compId, driverId, ct);
            return Results.Ok(list);
        }).WithName("ExtraordinaryExpenseAudit_GetReceipts");

        expenseAuditGroup.MapGet("/receipts/{id:int}", async (
            int id,
            ITenantContext tenantContext, IExtraordinaryExpenseAuditService service,
            CancellationToken ct) =>
        {
            var entity = await service.GetReceiptByIdAsync(id, ct);
            return entity is null ? Results.NotFound() : Results.Ok(entity);
        }).WithName("ExtraordinaryExpenseAudit_GetReceiptById");

        expenseAuditGroup.MapPost("/receipts", async (
            [FromBody] CreateExtraordinaryExpenseReceiptRequest request,
            IValidator<CreateExtraordinaryExpenseReceiptRequest> validator,
            ITenantContext tenantContext, IExtraordinaryExpenseAuditService service,
            CancellationToken ct) =>
        {
            var validation = await validator.ValidateAsync(request, ct);
            if (!validation.IsValid)
                return Results.BadRequest(new { errors = validation.Errors.Select(e => e.ErrorMessage) });

            try
            {
                var result = await service.CreateReceiptAsync(request, ct);
                return Results.Created($"/api/v1/extraordinary-expenses-audit/receipts/{result.Id}", result);
            }
            catch (Exception ex)
            {
                return EndpointTenantResolver.MapException(ex);
            }
        }).WithName("ExtraordinaryExpenseAudit_CreateReceipt");

        expenseAuditGroup.MapPost("/receipts/{id:int}/authorize", async (
            int id,
            [FromBody] AuthorizeExpenseReceiptRequest request,
            ITenantContext tenantContext, IExtraordinaryExpenseAuditService service,
            CancellationToken ct) =>
        {
            try
            {
                var result = await service.AuthorizeReceiptAsync(request with { ReceiptId = id }, ct);
                return Results.Ok(result);
            }
            catch (Exception ex)
            {
                return EndpointTenantResolver.MapException(ex);
            }
        }).WithName("ExtraordinaryExpenseAudit_AuthorizeReceipt");

        expenseAuditGroup.MapGet("/settlements/audit-logs", async (
            ITenantContext tenantContext, IExtraordinaryExpenseAuditService service,
            [FromQuery] int? companyId,
            [FromQuery] int? tripAssignmentId,
            CancellationToken ct) =>
        {
            var compId = ResolveCompanyId(companyId, tenantContext);
            var list = await service.GetSettlementAuditLogsAsync(compId, tripAssignmentId, ct);
            return Results.Ok(list);
        }).WithName("ExtraordinaryExpenseAudit_GetSettlementAuditLogs");

        expenseAuditGroup.MapPost("/settlements/audit-logs", async (
            [FromBody] CreateTripSettlementAuditLogRequest request,
            IValidator<CreateTripSettlementAuditLogRequest> validator,
            ITenantContext tenantContext, IExtraordinaryExpenseAuditService service,
            CancellationToken ct) =>
        {
            var validation = await validator.ValidateAsync(request, ct);
            if (!validation.IsValid)
                return Results.BadRequest(new { errors = validation.Errors.Select(e => e.ErrorMessage) });

            var result = await service.CreateSettlementAuditLogAsync(request, ct);
            return Results.Created($"/api/v1/extraordinary-expenses-audit/settlements/audit-logs/{result.Id}", result);
        }).WithName("ExtraordinaryExpenseAudit_CreateSettlementAuditLog");

        expenseAuditGroup.MapGet("/settlements/{tripAssignmentId:int}/comments", async (
            int tripAssignmentId,
            ITenantContext tenantContext, IExtraordinaryExpenseAuditService service,
            [FromQuery] int? companyId,
            CancellationToken ct) =>
        {
            var compId = ResolveCompanyId(companyId, tenantContext);
            var list = await service.GetSettlementCommentsAsync(compId, tripAssignmentId, ct);
            return Results.Ok(list);
        }).WithName("ExtraordinaryExpenseAudit_GetSettlementComments");

        expenseAuditGroup.MapPost("/settlements/comments", async (
            [FromBody] CreateTripSettlementCommentRequest request,
            IValidator<CreateTripSettlementCommentRequest> validator,
            ITenantContext tenantContext, IExtraordinaryExpenseAuditService service,
            CancellationToken ct) =>
        {
            var validation = await validator.ValidateAsync(request, ct);
            if (!validation.IsValid)
                return Results.BadRequest(new { errors = validation.Errors.Select(e => e.ErrorMessage) });

            var result = await service.CreateSettlementCommentAsync(request, ct);
            return Results.Created($"/api/v1/extraordinary-expenses-audit/settlements/comments/{result.Id}", result);
        }).WithName("ExtraordinaryExpenseAudit_CreateSettlementComment");

        expenseAuditGroup.MapGet("/cancellation-reasons", async (
            ITenantContext tenantContext, IExtraordinaryExpenseAuditService service,
            [FromQuery] int? companyId,
            [FromQuery] string? moduleCategory,
            CancellationToken ct) =>
        {
            var compId = ResolveCompanyId(companyId, tenantContext);
            var list = await service.GetCancellationReasonsAsync(compId, moduleCategory, ct);
            return Results.Ok(list);
        }).WithName("ExtraordinaryExpenseAudit_GetCancellationReasons");

        expenseAuditGroup.MapPost("/cancellation-reasons", async (
            [FromBody] CreateOperationCancellationReasonRequest request,
            IValidator<CreateOperationCancellationReasonRequest> validator,
            ITenantContext tenantContext, IExtraordinaryExpenseAuditService service,
            CancellationToken ct) =>
        {
            var validation = await validator.ValidateAsync(request, ct);
            if (!validation.IsValid)
                return Results.BadRequest(new { errors = validation.Errors.Select(e => e.ErrorMessage) });

            var result = await service.CreateCancellationReasonAsync(request, ct);
            return Results.Created($"/api/v1/extraordinary-expenses-audit/cancellation-reasons/{result.Id}", result);
        }).WithName("ExtraordinaryExpenseAudit_CreateCancellationReason");

        expenseAuditGroup.MapGet("/reason-mappings", async (
            ITenantContext tenantContext, IExtraordinaryExpenseAuditService service,
            [FromQuery] int? companyId,
            CancellationToken ct) =>
        {
            var compId = ResolveCompanyId(companyId, tenantContext);
            var list = await service.GetReasonMappingsAsync(compId, ct);
            return Results.Ok(list);
        }).WithName("ExtraordinaryExpenseAudit_GetReasonMappings");

        expenseAuditGroup.MapPost("/reason-mappings", async (
            [FromBody] CreateReasonToExpenseConceptMappingRequest request,
            ITenantContext tenantContext, IExtraordinaryExpenseAuditService service,
            CancellationToken ct) =>
        {
            var result = await service.CreateReasonMappingAsync(request, ct);
            return Results.Created($"/api/v1/extraordinary-expenses-audit/reason-mappings/{result.Id}", result);
        }).WithName("ExtraordinaryExpenseAudit_CreateReasonMapping");

        expenseAuditGroup.MapGet("/status-audit-logs", async (
            ITenantContext tenantContext, IExtraordinaryExpenseAuditService service,
            [FromQuery] int? companyId,
            [FromQuery] string? entityType,
            [FromQuery] int? entityId,
            CancellationToken ct) =>
        {
            var compId = ResolveCompanyId(companyId, tenantContext);
            var list = await service.GetStatusAuditLogsAsync(compId, entityType, entityId, ct);
            return Results.Ok(list);
        }).WithName("ExtraordinaryExpenseAudit_GetStatusAuditLogs");

        expenseAuditGroup.MapPost("/status-audit-logs", async (
            [FromBody] CreateOperationalStatusAuditLogRequest request,
            ITenantContext tenantContext, IExtraordinaryExpenseAuditService service,
            CancellationToken ct) =>
        {
            var result = await service.CreateStatusAuditLogAsync(request, ct);
            return Results.Created($"/api/v1/extraordinary-expenses-audit/status-audit-logs/{result.Id}", result);
        }).WithName("ExtraordinaryExpenseAudit_CreateStatusAuditLog");

        expenseAuditGroup.MapGet("/movement-types", async (
            ITenantContext tenantContext, IExtraordinaryExpenseAuditService service,
            [FromQuery] int? companyId,
            CancellationToken ct) =>
        {
            var compId = ResolveCompanyId(companyId, tenantContext);
            var list = await service.GetMovementTypesAsync(compId, ct);
            return Results.Ok(list);
        }).WithName("ExtraordinaryExpenseAudit_GetMovementTypes");

        expenseAuditGroup.MapPost("/movement-types", async (
            [FromBody] CreateOperationalMovementCatalogTypeRequest request,
            ITenantContext tenantContext, IExtraordinaryExpenseAuditService service,
            CancellationToken ct) =>
        {
            var result = await service.CreateMovementTypeAsync(request, ct);
            return Results.Created($"/api/v1/extraordinary-expenses-audit/movement-types/{result.Id}", result);
        }).WithName("ExtraordinaryExpenseAudit_CreateMovementType");

        expenseAuditGroup.MapGet("/account-movements", async (
            ITenantContext tenantContext, IExtraordinaryExpenseAuditService service,
            [FromQuery] int? companyId,
            CancellationToken ct) =>
        {
            var compId = ResolveCompanyId(companyId, tenantContext);
            var list = await service.GetAccountMovementsAsync(compId, ct);
            return Results.Ok(list);
        }).WithName("ExtraordinaryExpenseAudit_GetAccountMovements");

        expenseAuditGroup.MapPost("/account-movements", async (
            [FromBody] CreateOperationalAccountMovementRequest request,
            ITenantContext tenantContext, IExtraordinaryExpenseAuditService service,
            CancellationToken ct) =>
        {
            var result = await service.CreateAccountMovementAsync(request, ct);
            return Results.Created($"/api/v1/extraordinary-expenses-audit/account-movements/{result.Id}", result);
        }).WithName("ExtraordinaryExpenseAudit_CreateAccountMovement");

        expenseAuditGroup.MapGet("/replenishments", async (
            ITenantContext tenantContext, IExtraordinaryExpenseAuditService service,
            [FromQuery] int? companyId,
            CancellationToken ct) =>
        {
            var compId = ResolveCompanyId(companyId, tenantContext);
            var list = await service.GetReplenishmentsAsync(compId, ct);
            return Results.Ok(list);
        }).WithName("ExtraordinaryExpenseAudit_GetReplenishments");

        expenseAuditGroup.MapPost("/replenishments", async (
            [FromBody] CreateAutomaticReplenishmentMovementRequest request,
            IValidator<CreateAutomaticReplenishmentMovementRequest> validator,
            ITenantContext tenantContext, IExtraordinaryExpenseAuditService service,
            CancellationToken ct) =>
        {
            var validation = await validator.ValidateAsync(request, ct);
            if (!validation.IsValid)
                return Results.BadRequest(new { errors = validation.Errors.Select(e => e.ErrorMessage) });

            var result = await service.CreateReplenishmentAsync(request, ct);
            return Results.Created($"/api/v1/extraordinary-expenses-audit/replenishments/{result.Id}", result);
        }).WithName("ExtraordinaryExpenseAudit_CreateReplenishment");

        expenseAuditGroup.MapPost("/replenishments/{id:int}/authorize", async (
            int id,
            [FromQuery] string authorizedByUser,
            [FromQuery] decimal approvedAmount,
            ITenantContext tenantContext, IExtraordinaryExpenseAuditService service,
            CancellationToken ct) =>
        {
            try
            {
                var result = await service.AuthorizeReplenishmentAsync(id, authorizedByUser, approvedAmount, ct);
                return Results.Ok(result);
            }
            catch (Exception ex)
            {
                return EndpointTenantResolver.MapException(ex);
            }
        }).WithName("ExtraordinaryExpenseAudit_AuthorizeReplenishment");

        expenseAuditGroup.MapPost("/replenishments/disapprove", async (
            [FromBody] DisapproveReplenishmentRequest request,
            IValidator<DisapproveReplenishmentRequest> validator,
            ITenantContext tenantContext, IExtraordinaryExpenseAuditService service,
            CancellationToken ct) =>
        {
            var validation = await validator.ValidateAsync(request, ct);
            if (!validation.IsValid)
                return Results.BadRequest(new { errors = validation.Errors.Select(e => e.ErrorMessage) });

            try
            {
                var result = await service.DisapproveReplenishmentAsync(request, ct);
                return Results.Ok(result);
            }
            catch (Exception ex)
            {
                return EndpointTenantResolver.MapException(ex);
            }
        }).WithName("ExtraordinaryExpenseAudit_DisapproveReplenishment");

        MapReceiptLegacyParity(expenseAuditGroup);
        MapD01190ReasonMappingsLegacyParity(expenseAuditGroup);

        return app;
    }

    private static int ResolveCompanyId(int? companyId, ITenantContext ctx) =>
        companyId.HasValue && companyId.Value > 0 ? companyId.Value : (ctx.CurrentCompanyId > 0 ? ctx.CurrentCompanyId : 1);
}
