using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Dtos;
using Vortex.Application.Interfaces;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Treasury;

public static partial class DirectDepositReimbursementsEndpoints
{
    public static RouteGroupBuilder MapDirectDepositD0199LegacyParity(this RouteGroupBuilder group)
    {
        group.MapPost("/legacy/simple-deposits", async (
            [FromBody] SaveSimpleDirectDepositLegacyRequest request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IDirectDepositReimbursementService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictDirectDepositTenantId(companyId, companyIdHeader, request.CompanyId, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var user = string.IsNullOrWhiteSpace(request.User) ? tenantContext.CurrentUser : request.User;
            var res = await service.SaveSimpleDirectDepositLegacyAsync(request, cid, user, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("DirectDeposits_SaveSimpleLegacy");

        group.MapGet("/legacy/simple-deposits/{id:int}", async (
            int id,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IDirectDepositReimbursementService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictDirectDepositTenantId(companyId, companyIdHeader, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var res = await service.GetSimpleDirectDepositByIdLegacyAsync(id, cid, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.NotFound(new { error = res.Error });
        }).WithName("DirectDeposits_GetSimpleLegacyById");

        group.MapDelete("/legacy/simple-deposits/{id:int}", async (
            int id,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromQuery] string? user,
            ITenantContext tenantContext,
            IDirectDepositReimbursementService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictDirectDepositTenantId(companyId, companyIdHeader, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var actor = string.IsNullOrWhiteSpace(user) ? tenantContext.CurrentUser : user;
            var res = await service.DeleteSimpleDirectDepositLegacyAsync(id, cid, actor, ct);
            return res.IsSuccess ? Results.Ok(new { message = res.Value }) : Results.BadRequest(new { error = res.Error });
        }).WithName("DirectDeposits_DeleteSimpleLegacy");

        group.MapGet("/legacy/bank-accounts", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IDirectDepositReimbursementService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictDirectDepositTenantId(companyId, companyIdHeader, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var res = await service.ListTreasuryBankAccountsLegacyAsync(cid, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("DirectDeposits_ListTreasuryBankAccountsLegacy");

        group.MapGet("/legacy/cxp-expense-concepts", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IDirectDepositReimbursementService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictDirectDepositTenantId(companyId, companyIdHeader, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var res = await service.ListCxpExpenseConceptsLegacyAsync(cid, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("DirectDeposits_ListCxpExpenseConceptsLegacy");

        group.MapGet("/legacy/bank-accounts/{bankAccountId:int}/next-check", async (
            int bankAccountId,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IDirectDepositReimbursementService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictDirectDepositTenantId(companyId, companyIdHeader, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var res = await service.GetNextCheckNumberForBankAccountLegacyAsync(bankAccountId, cid, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("DirectDeposits_GetNextCheckNumberLegacy");

        group.MapGet("/legacy/bank-accounts/{bankAccountId:int}/skip-policy", async (
            int bankAccountId,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IDirectDepositReimbursementService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictDirectDepositTenantId(companyId, companyIdHeader, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var res = await service.GetSkipPolicyFlagForBankAccountLegacyAsync(bankAccountId, cid, ct);
            return res.IsSuccess ? Results.Ok(new { skipPolicy = res.Value }) : Results.BadRequest(new { error = res.Error });
        }).WithName("DirectDeposits_GetSkipPolicyByBankAccountLegacy");

        group.MapPost("/legacy/complete-deposits", async (
            [FromBody] SaveCompleteDirectDepositLegacyRequest request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IDirectDepositReimbursementService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictDirectDepositTenantId(companyId, companyIdHeader, request.CompanyId, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var actor = string.IsNullOrWhiteSpace(request.User) ? tenantContext.CurrentUser : request.User;
            var res = await service.SaveCompleteDirectDepositLegacyAsync(request, cid, actor, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("DirectDeposits_SaveCompleteLegacy");

        group.MapGet("/legacy/complete-deposits/{id:int}", async (
            int id,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IDirectDepositReimbursementService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictDirectDepositTenantId(companyId, companyIdHeader, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var res = await service.GetCompleteDirectDepositByIdLegacyAsync(id, cid, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.NotFound(new { error = res.Error });
        }).WithName("DirectDeposits_GetCompleteLegacyById");

        group.MapDelete("/legacy/complete-deposits/{id:int}", async (
            int id,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromQuery] string? user,
            ITenantContext tenantContext,
            IDirectDepositReimbursementService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictDirectDepositTenantId(companyId, companyIdHeader, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var actor = string.IsNullOrWhiteSpace(user) ? tenantContext.CurrentUser : user;
            var res = await service.DeleteCompleteDirectDepositLegacyAsync(id, cid, actor, ct);
            return res.IsSuccess ? Results.Ok(new { message = res.Value }) : Results.BadRequest(new { error = res.Error });
        }).WithName("DirectDeposits_DeleteCompleteLegacy");

        group.MapGet("/legacy/complete-deposits/{id:int}/evidences", async (
            int id,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IDirectDepositReimbursementService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictDirectDepositTenantId(companyId, companyIdHeader, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var res = await service.ListDirectDepositEvidencesLegacyAsync(id, cid, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("DirectDeposits_ListEvidencesLegacy");

        group.MapPost("/legacy/complete-deposits/evidences", async (
            [FromBody] UploadDirectDepositEvidenceLegacyRequest request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IDirectDepositReimbursementService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictDirectDepositTenantId(companyId, companyIdHeader, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var actor = string.IsNullOrWhiteSpace(request.User) ? tenantContext.CurrentUser : request.User;
            var res = await service.UploadDirectDepositEvidenceLegacyAsync(request, cid, actor, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("DirectDeposits_UploadEvidenceLegacy");

        group.MapDelete("/legacy/complete-deposits/evidences/{evidenceId:int}", async (
            int evidenceId,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromQuery] string? user,
            ITenantContext tenantContext,
            IDirectDepositReimbursementService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictDirectDepositTenantId(companyId, companyIdHeader, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var actor = string.IsNullOrWhiteSpace(user) ? tenantContext.CurrentUser : user;
            var res = await service.DeleteDirectDepositEvidenceLegacyAsync(evidenceId, cid, actor, ct);
            return res.IsSuccess ? Results.Ok(new { message = res.Value }) : Results.BadRequest(new { error = res.Error });
        }).WithName("DirectDeposits_DeleteEvidenceLegacy");

        group.MapGet("/legacy/complete-deposits/{id:int}/label-prints", async (
            int id,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IDirectDepositReimbursementService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictDirectDepositTenantId(companyId, companyIdHeader, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var res = await service.ListDirectDepositLabelPrintHistoryLegacyAsync(id, cid, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("DirectDeposits_ListLabelPrintsLegacy");

        group.MapPost("/legacy/complete-deposits/label-prints", async (
            [FromBody] RecordDirectDepositLabelPrintRequest request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IDirectDepositReimbursementService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictDirectDepositTenantId(companyId, companyIdHeader, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var actor = string.IsNullOrWhiteSpace(request.User) ? tenantContext.CurrentUser : request.User;
            var res = await service.RecordDirectDepositLabelPrintLegacyAsync(request, cid, actor, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("DirectDeposits_RecordLabelPrintLegacy");

        group.MapPost("/legacy/reimbursement-requests", async (
            [FromBody] SaveReimbursementDepositRequestLegacy request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IDirectDepositReimbursementService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictDirectDepositTenantId(companyId, companyIdHeader, request.CompanyId, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var actor = string.IsNullOrWhiteSpace(request.User) ? tenantContext.CurrentUser : request.User;
            var res = await service.SaveReimbursementDepositRequestLegacyAsync(request, cid, actor, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("DirectDeposits_SaveReimbursementRequestLegacy");

        group.MapGet("/legacy/reimbursement-requests/{id:int}", async (
            int id,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IDirectDepositReimbursementService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictDirectDepositTenantId(companyId, companyIdHeader, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var res = await service.GetReimbursementDepositRequestByIdLegacyAsync(id, cid, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.NotFound(new { error = res.Error });
        }).WithName("DirectDeposits_GetReimbursementRequestLegacyById");

        group.MapPost("/legacy/reimbursement-requests/{id:int}/submit", async (
            int id,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromQuery] string? user,
            ITenantContext tenantContext,
            IDirectDepositReimbursementService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictDirectDepositTenantId(companyId, companyIdHeader, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var actor = string.IsNullOrWhiteSpace(user) ? tenantContext.CurrentUser : user;
            var res = await service.SubmitReimbursementDepositRequestLegacyAsync(id, cid, actor, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("DirectDeposits_SubmitReimbursementRequestLegacy");

        group.MapGet("/legacy/reimbursement-requests/pick", async (
            [FromQuery] string? filter,
            [FromQuery] string? user,
            [FromQuery] bool? showAll,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IDirectDepositReimbursementService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictDirectDepositTenantId(companyId, companyIdHeader, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var res = await service.PickReimbursementDepositRequestsLegacyAsync(cid, filter, user, showAll ?? false, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("DirectDeposits_PickReimbursementRequestsLegacy");

        return group;
    }

    private static int ResolveStrictDirectDepositTenantId(
        int? queryCompanyId,
        int? headerCompanyId,
        int? bodyCompanyId,
        ITenantContext ctx)
    {
        if (queryCompanyId.HasValue && queryCompanyId.Value <= 0) return 0;
        if (headerCompanyId.HasValue && headerCompanyId.Value <= 0) return 0;
        if (bodyCompanyId.HasValue && bodyCompanyId.Value <= 0) return 0;
        if (queryCompanyId is > 0) return queryCompanyId.Value;
        if (headerCompanyId is > 0) return headerCompanyId.Value;
        if (bodyCompanyId is > 0) return bodyCompanyId.Value;
        return ctx.CurrentCompanyId > 0 ? ctx.CurrentCompanyId : 0;
    }
}
