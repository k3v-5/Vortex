using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Dtos;
using Vortex.Application.Interfaces;
using Vortex.Application.Tenancy;
using Vortex.Domain.Entities;

namespace Vortex.Api.Endpoints.Settlement;

public static partial class ExtraordinaryExpensesEndpoints
{
    public static IEndpointRouteBuilder MapExtraordinaryExpensesEndpoints(this IEndpointRouteBuilder app)
    {
        var extraordinaryExpensesGroup = app.MapGroup("/api/v1/extraordinary-expenses").WithTags("ExtraordinaryExpenses");

        extraordinaryExpensesGroup.MapGet("/summary", async (int? companyId, ITenantContext tenantContext, IExtraordinaryExpenseService service, CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, tenantContext);
            var result = await service.GetSummaryAsync(cid, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("ExtraordinaryExpenses_GetSummary");

        extraordinaryExpensesGroup.MapGet("/expenses", async (int? companyId, ITenantContext tenantContext, ExtraordinaryExpenseStatus? status, int? driverId, IExtraordinaryExpenseService service, CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, tenantContext);
            var result = await service.GetExpensesAsync(cid, status, driverId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("ExtraordinaryExpenses_GetExpenses");

        extraordinaryExpensesGroup.MapGet("/expenses/{id:int}", async (int id, IExtraordinaryExpenseService service, CancellationToken ct) =>
        {
            var result = await service.GetExpenseByIdAsync(id, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound(result.Error);
        }).WithName("ExtraordinaryExpenses_GetExpenseById");

        extraordinaryExpensesGroup.MapPost("/expenses", async (CreateExtraordinaryExpenseDto request, IExtraordinaryExpenseService service, CancellationToken ct) =>
        {
            var result = await service.CreateExpenseAsync(request, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/extraordinary-expenses/expenses/{result.Value.Id}", result.Value) : Results.BadRequest(result.Error);
        }).WithName("ExtraordinaryExpenses_CreateExpense");

        extraordinaryExpensesGroup.MapPost("/expenses/authorize", async (AuthorizeExtraordinaryExpenseDto request, IExtraordinaryExpenseService service, CancellationToken ct) =>
        {
            var result = await service.AuthorizeExpenseAsync(request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("ExtraordinaryExpenses_AuthorizeExpense");

        extraordinaryExpensesGroup.MapPost("/expenses/batch-authorize", async (BatchAuthorizeExpensesDto request, IExtraordinaryExpenseService service, CancellationToken ct) =>
        {
            var result = await service.ProcessAuthorizeExpensesAsync(request, ct);
            return result.IsSuccess ? Results.Ok(new { authorizedCount = result.Value }) : Results.BadRequest(result.Error);
        }).WithName("ExtraordinaryExpenses_BatchAuthorize");

        extraordinaryExpensesGroup.MapDelete("/expenses/{id:int}", async (int id, string? user, IExtraordinaryExpenseService service, CancellationToken ct) =>
        {
            var result = await service.DeleteExpenseAsync(id, user ?? "admin", ct);
            return result.IsSuccess ? Results.Ok(new { deleted = true }) : Results.BadRequest(result.Error);
        }).WithName("ExtraordinaryExpenses_DeleteExpense");

        extraordinaryExpensesGroup.MapGet("/maneuver-vouchers", async (int? companyId, ITenantContext tenantContext, ExtraordinaryManeuverVoucherStatus? status, int? vendorId, IExtraordinaryExpenseService service, CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, tenantContext);
            var result = await service.GetManeuverVouchersAsync(cid, status, vendorId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("ExtraordinaryExpenses_GetManeuverVouchers");

        extraordinaryExpensesGroup.MapGet("/maneuver-vouchers/{id:int}", async (int id, IExtraordinaryExpenseService service, CancellationToken ct) =>
        {
            var result = await service.GetManeuverVoucherByIdAsync(id, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound(result.Error);
        }).WithName("ExtraordinaryExpenses_GetManeuverVoucherById");

        extraordinaryExpensesGroup.MapPost("/maneuver-vouchers", async (CreateManeuverVoucherDto request, IExtraordinaryExpenseService service, CancellationToken ct) =>
        {
            var result = await service.CreateManeuverVoucherAsync(request, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/extraordinary-expenses/maneuver-vouchers/{result.Value.Id}", result.Value) : Results.BadRequest(result.Error);
        }).WithName("ExtraordinaryExpenses_CreateManeuverVoucher");

        extraordinaryExpensesGroup.MapPost("/maneuver-vouchers/authorize", async (AuthorizeExtraordinaryManeuverVoucherDto request, IExtraordinaryExpenseService service, CancellationToken ct) =>
        {
            var result = await service.AuthorizeManeuverVoucherAsync(request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("ExtraordinaryExpenses_AuthorizeManeuverVoucher");

        extraordinaryExpensesGroup.MapPost("/maneuver-vouchers/{id:int}/cancel", async (int id, string? reason, string? user, IExtraordinaryExpenseService service, CancellationToken ct) =>
        {
            var result = await service.CancelManeuverVoucherAsync(id, reason ?? "Cancelado por supervisión", user ?? "admin", ct);
            return result.IsSuccess ? Results.Ok(new { cancelled = true }) : Results.BadRequest(result.Error);
        }).WithName("ExtraordinaryExpenses_CancelManeuverVoucher");

        extraordinaryExpensesGroup.MapPost("/receipts/generate", async (GenerateExpenseReceiptDto request, IExtraordinaryExpenseService service, CancellationToken ct) =>
        {
            var result = await service.GenerateExpenseReceiptAsync(request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("ExtraordinaryExpenses_GenerateReceipt");

        extraordinaryExpensesGroup.MapGet("/receipts", async (int? companyId, ITenantContext tenantContext, int? driverId, IExtraordinaryExpenseService service, CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, tenantContext);
            var result = await service.GetExpenseReceiptsAsync(cid, driverId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("ExtraordinaryExpenses_GetReceipts");

        extraordinaryExpensesGroup.MapGet("/reconciliations", async (int? companyId, ITenantContext tenantContext, int? invoiceId, IExtraordinaryExpenseService service, CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, tenantContext);
            var result = await service.GetReconciliationsAsync(cid, invoiceId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("ExtraordinaryExpenses_GetReconciliations");

        extraordinaryExpensesGroup.MapPost("/reconciliations", async (CreateManeuverReconciliationDto request, IExtraordinaryExpenseService service, CancellationToken ct) =>
        {
            var result = await service.ReconcileManeuverWithInvoiceAsync(request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("ExtraordinaryExpenses_ReconcileManeuver");

        extraordinaryExpensesGroup.MapGet("/concepts", async (int? companyId, ITenantContext tenantContext, IExtraordinaryExpenseService service, CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, tenantContext);
            var result = await service.GetExpenseConceptsAsync(cid, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("ExtraordinaryExpenses_GetConcepts");

        extraordinaryExpensesGroup.MapPost("/concepts", async (SaveExpenseConceptCatalogDto request, IExtraordinaryExpenseService service, CancellationToken ct) =>
        {
            var result = await service.UpdateExpenseConceptAsync(request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("ExtraordinaryExpenses_SaveConcept");

        ExtraordinaryExpensesEndpointsMassUploadParity.MapExtraordinaryMassUploadLegacyParity(extraordinaryExpensesGroup);
        MapD01114ManeuversLegacyParity(extraordinaryExpensesGroup);
        MapD01203ExtraordinaryReportsLegacyParity(extraordinaryExpensesGroup);

        return app;
    }

    private static int ResolveCompanyId(int? companyId, ITenantContext ctx) =>
        companyId.HasValue && companyId.Value > 0 ? companyId.Value : (ctx.CurrentCompanyId > 0 ? ctx.CurrentCompanyId : 1);
}
