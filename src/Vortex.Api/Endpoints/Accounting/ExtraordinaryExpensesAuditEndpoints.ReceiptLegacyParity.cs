using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Dtos;
using Vortex.Application.Features.ExtraordinaryExpensesAudit.Services;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Accounting;

public static partial class ExtraordinaryExpensesAuditEndpoints
{
    private static void MapReceiptLegacyParity(RouteGroupBuilder expenseAuditGroup)
    {
        expenseAuditGroup.MapGet("/legacy/expense-receipts/{id:int}", async (
            int id,
            [FromQuery] string? excludeIds,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            IExtraordinaryExpenseAuditService service,
            ITenantContext tenant,
            CancellationToken ct) =>
        {
            int cid = companyId ?? companyIdHeader ?? (tenant.CurrentCompanyId != 0 ? tenant.CurrentCompanyId : 0);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var parsedExcludes = ParseExcludeIds(excludeIds);
            var res = await service.GetExpenseReceiptLegacyByIdAsync(cid, id, parsedExcludes, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("ExtraordinaryExpenseAudit_Legacy_GetReceiptById");

        expenseAuditGroup.MapGet("/legacy/expense-receipts/operator-pending", async (
            [FromQuery] int driverEmployeeId,
            [FromQuery] int? receiptId,
            [FromQuery] string? excludeIds,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            IExtraordinaryExpenseAuditService service,
            ITenantContext tenant,
            CancellationToken ct) =>
        {
            int cid = companyId ?? companyIdHeader ?? (tenant.CurrentCompanyId != 0 ? tenant.CurrentCompanyId : 0);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var res = await service.GetOperatorPendingExpenseItemsLegacyAsync(cid, driverEmployeeId, receiptId, ParseExcludeIds(excludeIds), ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("ExtraordinaryExpenseAudit_Legacy_GetOperatorPendingExpenses");

        expenseAuditGroup.MapPost("/legacy/expense-receipts/save-pending", async (
            [FromBody] SavePendingExtraordinaryReceiptLegacyRequest request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            IExtraordinaryExpenseAuditService service,
            ITenantContext tenant,
            CancellationToken ct) =>
        {
            int cid = request.CompanyId > 0 ? request.CompanyId : (companyId ?? companyIdHeader ?? (tenant.CurrentCompanyId != 0 ? tenant.CurrentCompanyId : 0));
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var payload = request with
            {
                CompanyId = cid,
                User = string.IsNullOrWhiteSpace(request.User) || request.User == "SYSTEM" ? tenant.CurrentUser : request.User
            };
            var res = await service.SavePendingExpenseReceiptLegacyAsync(payload, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("ExtraordinaryExpenseAudit_Legacy_SavePendingReceipt");

        expenseAuditGroup.MapPost("/legacy/expense-receipts/{id:int}/mark-payment-signature", async (
            int id,
            [FromQuery] bool lockAsPaidOrDeposited,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            IExtraordinaryExpenseAuditService service,
            ITenantContext tenant,
            CancellationToken ct) =>
        {
            int cid = companyId ?? companyIdHeader ?? (tenant.CurrentCompanyId != 0 ? tenant.CurrentCompanyId : 0);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var res = await service.MarkExpenseReceiptForPaymentSignatureAsync(cid, id, tenant.CurrentUser, lockAsPaidOrDeposited, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("ExtraordinaryExpenseAudit_Legacy_MarkForPaymentSignature");

        expenseAuditGroup.MapPost("/legacy/expense-receipts/{id:int}/cancel", async (
            int id,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            IExtraordinaryExpenseAuditService service,
            ITenantContext tenant,
            CancellationToken ct) =>
        {
            int cid = companyId ?? companyIdHeader ?? (tenant.CurrentCompanyId != 0 ? tenant.CurrentCompanyId : 0);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var res = await service.CancelExpenseReceiptLegacyAsync(cid, id, tenant.CurrentUser, ct);
            return res.IsSuccess ? Results.Ok(new { message = res.Value }) : Results.BadRequest(new { error = res.Error });
        }).WithName("ExtraordinaryExpenseAudit_Legacy_CancelReceipt");

        expenseAuditGroup.MapDelete("/legacy/expense-receipts/{id:int}/unlink/{expenseId:int}", async (
            int id,
            int expenseId,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            IExtraordinaryExpenseAuditService service,
            ITenantContext tenant,
            CancellationToken ct) =>
        {
            int cid = companyId ?? companyIdHeader ?? (tenant.CurrentCompanyId != 0 ? tenant.CurrentCompanyId : 0);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var res = await service.UnlinkExpenseFromReceiptLegacyAsync(cid, id, expenseId, tenant.CurrentUser, ct);
            return res.IsSuccess ? Results.Ok(new { message = res.Value }) : Results.BadRequest(new { error = res.Error });
        }).WithName("ExtraordinaryExpenseAudit_Legacy_UnlinkExpense");

        expenseAuditGroup.MapDelete("/legacy/extraordinary-expenses/{expenseId:int}", async (
            int expenseId,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            IExtraordinaryExpenseAuditService service,
            ITenantContext tenant,
            CancellationToken ct) =>
        {
            int cid = companyId ?? companyIdHeader ?? (tenant.CurrentCompanyId != 0 ? tenant.CurrentCompanyId : 0);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var res = await service.DeleteExtraordinaryExpenseItemLegacyAsync(cid, expenseId, tenant.CurrentUser, ct);
            return res.IsSuccess ? Results.Ok(new { message = res.Value }) : Results.BadRequest(new { error = res.Error });
        }).WithName("ExtraordinaryExpenseAudit_Legacy_DeleteExpenseItem");
    }

    private static IReadOnlyList<int> ParseExcludeIds(string? excludeIds) =>
        string.IsNullOrWhiteSpace(excludeIds)
            ? Array.Empty<int>()
            : excludeIds.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                .Select(s => int.TryParse(s, out var v) ? v : 0)
                .Where(v => v > 0)
                .ToList();
}
