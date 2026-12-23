using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Features.TravelExpenseAudit.DTOs;
using Vortex.Application.Features.TravelExpenseAudit.Services;

namespace Vortex.Api.Endpoints.Treasury;

public static class TravelExpenseAuditEndpoints
{
    public static IEndpointRouteBuilder MapTravelExpenseAuditEndpoints(this IEndpointRouteBuilder app)
    {
        var travelExpenseAuditGroup = app.MapGroup("/api/v1/travel-expense-audit").WithTags("TravelExpenseAudit");

        travelExpenseAuditGroup.MapGet("/kpis", async (
            ITravelExpenseAuditService service,
            CancellationToken ct) =>
        {
            var kpis = await service.GetSummaryKpisAsync(ct);
            return Results.Ok(kpis);
        }).WithName("ExpenseAudit_GetKpis");

        travelExpenseAuditGroup.MapGet("/headers", async (
            [FromQuery] string? status,
            [FromQuery] int? employeeId,
            ITravelExpenseAuditService service,
            CancellationToken ct) =>
        {
            var headers = await service.GetExpenseHeadersAsync(status, employeeId, ct);
            return Results.Ok(headers);
        }).WithName("ExpenseAudit_GetHeaders");

        travelExpenseAuditGroup.MapGet("/headers/{id:int}", async (
            int id,
            ITravelExpenseAuditService service,
            CancellationToken ct) =>
        {
            var header = await service.GetExpenseHeaderByIdAsync(id, ct);
            return header != null ? Results.Ok(header) : Results.NotFound();
        }).WithName("ExpenseAudit_GetHeaderById");

        travelExpenseAuditGroup.MapPost("/headers", async (
            [FromBody] CreateExpenseVoucherRequest request,
            ITravelExpenseAuditService service,
            CancellationToken ct) =>
        {
            var result = await service.CreateExpenseVoucherAsync(request, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/travel-expense-audit/headers/{result.Value.Id}", result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("ExpenseAudit_CreateHeader");

        travelExpenseAuditGroup.MapPut("/headers/{id:int}/authorize", async (
            int id,
            [FromQuery] int authorizedById,
            [FromQuery] string authorizedByName,
            [FromQuery] decimal disbursedAmount,
            ITravelExpenseAuditService service,
            CancellationToken ct) =>
        {
            var result = await service.AuthorizeExpenseVoucherAsync(id, authorizedById, authorizedByName, disbursedAmount, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("ExpenseAudit_AuthorizeHeader");

        travelExpenseAuditGroup.MapPost("/details", async (
            [FromBody] AddExpenseVoucherDetailRequest request,
            ITravelExpenseAuditService service,
            CancellationToken ct) =>
        {
            var result = await service.CreateVoucherDetailAsync(request, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/travel-expense-audit/details/{result.Value.Id}", result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("ExpenseAudit_AddDetail");

        travelExpenseAuditGroup.MapPut("/details/{id:int}/audit", async (
            int id,
            [FromBody] AuditExpenseVoucherDetailRequest request,
            ITravelExpenseAuditService service,
            CancellationToken ct) =>
        {
            var result = await service.AuditVoucherDetailAsync(id, request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("ExpenseAudit_AuditDetail");

        travelExpenseAuditGroup.MapPost("/headers/finalize", async (
            [FromBody] FinalizeExpenseVerificationRequest request,
            ITravelExpenseAuditService service,
            CancellationToken ct) =>
        {
            var result = await service.FinalizeVerificationAsync(request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("ExpenseAudit_FinalizeVerification");

        travelExpenseAuditGroup.MapPost("/attachments", async (
            [FromBody] UploadDigitalAttachmentRequest request,
            ITravelExpenseAuditService service,
            CancellationToken ct) =>
        {
            var result = await service.UploadAttachmentAsync(request, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/travel-expense-audit/attachments/{result.Value.Id}", result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("ExpenseAudit_UploadAttachment");

        travelExpenseAuditGroup.MapGet("/headers/{id:int}/attachments", async (
            int id,
            ITravelExpenseAuditService service,
            CancellationToken ct) =>
        {
            var attachments = await service.GetAttachmentsByHeaderIdAsync(id, ct);
            return Results.Ok(attachments);
        }).WithName("ExpenseAudit_GetAttachments");

        travelExpenseAuditGroup.MapPost("/batches/consolidate", async (
            [FromBody] ConsolidateExpenseRequestsPayload payload,
            ITravelExpenseAuditService service,
            CancellationToken ct) =>
        {
            var result = await service.ConsolidateExpenseRequestsAsync(payload, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/travel-expense-audit/batches/{result.Value.Id}", result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("ExpenseAudit_ConsolidateRequests");

        travelExpenseAuditGroup.MapGet("/batches", async (
            ITravelExpenseAuditService service,
            CancellationToken ct) =>
        {
            var batches = await service.GetConsolidatedBatchesAsync(ct);
            return Results.Ok(batches);
        }).WithName("ExpenseAudit_GetBatches");

        travelExpenseAuditGroup.MapPost("/extraordinary", async (
            [FromBody] CreateExtraordinaryExpenseRequest request,
            ITravelExpenseAuditService service,
            CancellationToken ct) =>
        {
            var result = await service.CreateExtraordinaryExpenseAsync(request, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/travel-expense-audit/extraordinary/{result.Value.Id}", result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("ExpenseAudit_CreateExtraordinary");

        travelExpenseAuditGroup.MapPut("/extraordinary/{id:int}/authorize", async (
            int id,
            [FromBody] AuthorizeExtraordinaryExpenseRequest request,
            ITravelExpenseAuditService service,
            CancellationToken ct) =>
        {
            var result = await service.AuthorizeExtraordinaryExpenseAsync(id, request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("ExpenseAudit_AuthorizeExtraordinary");

        travelExpenseAuditGroup.MapGet("/extraordinary", async (
            [FromQuery] string? approvalStatus,
            ITravelExpenseAuditService service,
            CancellationToken ct) =>
        {
            var list = await service.GetExtraordinaryExpensesAsync(approvalStatus, ct);
            return Results.Ok(list);
        }).WithName("ExpenseAudit_GetExtraordinary");

        return app;
    }
}
