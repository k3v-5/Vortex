using System.Collections.Generic;
using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Dtos;
using Vortex.Application.Interfaces;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Treasury;

public static partial class DirectDepositReimbursementsEndpoints
{
    public static IEndpointRouteBuilder MapDirectDepositReimbursementsEndpoints(this IEndpointRouteBuilder app)
    {
        var directDepositGroup = app.MapGroup("/api/v1/direct-deposit-reimbursements").WithTags("Direct Deposits & Route Reimbursements");

        directDepositGroup.MapGet("/metrics", async (int? companyId, ITenantContext tenantContext, IDirectDepositReimbursementService service, CancellationToken ct) =>
        {
            var result = await service.GetSummaryMetricsAsync(ResolveCompanyId(companyId, tenantContext), ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("DirectDeposits_GetMetrics");

        directDepositGroup.MapGet("/deposits", async (int? companyId, string? status, int? beneficiaryId, string? search, ITenantContext tenantContext, IDirectDepositReimbursementService service, CancellationToken ct) =>
        {
            var result = await service.GetDirectDepositsAsync(ResolveCompanyId(companyId, tenantContext), status, beneficiaryId, search, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("DirectDeposits_GetList");

        directDepositGroup.MapGet("/deposits/{id:int}", async (int id, ITenantContext tenantContext, IDirectDepositReimbursementService service, CancellationToken ct) =>
        {
            var result = await service.GetDirectDepositByIdAsync(id, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound(new { error = result.Error });
        }).WithName("DirectDeposits_GetById");

        directDepositGroup.MapPost("/deposits", async (CreateDirectDepositRequestDto request, int? companyId, string? user, ITenantContext tenantContext, IDirectDepositReimbursementService service, CancellationToken ct) =>
        {
            var currentUser = !string.IsNullOrWhiteSpace(user) ? user : "DispatcherUser";
            var result = await service.CreateDirectDepositRequestAsync(request, ResolveCompanyId(companyId, tenantContext), currentUser, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/direct-deposit-reimbursements/deposits/{result.Value.Id}", result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("DirectDeposits_Create");

        directDepositGroup.MapPost("/deposits/authorize", async (AuthorizeDirectDepositRequestDto request, int? companyId, string? user, ITenantContext tenantContext, IDirectDepositReimbursementService service, CancellationToken ct) =>
        {
            var currentUser = !string.IsNullOrWhiteSpace(user) ? user : "TreasuryManager";
            var result = await service.AuthorizeDirectDepositRequestAsync(request, ResolveCompanyId(companyId, tenantContext), currentUser, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("DirectDeposits_Authorize");

        directDepositGroup.MapPost("/deposits/disperse", async (DisperseDirectDepositRequestDto request, int? companyId, string? user, ITenantContext tenantContext, IDirectDepositReimbursementService service, CancellationToken ct) =>
        {
            var currentUser = !string.IsNullOrWhiteSpace(user) ? user : "BankOperator";
            var result = await service.DisperseDirectDepositRequestAsync(request, ResolveCompanyId(companyId, tenantContext), currentUser, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("DirectDeposits_Disperse");

        directDepositGroup.MapGet("/reimbursements", async (int? companyId, string? status, int? operatorId, string? search, ITenantContext tenantContext, IDirectDepositReimbursementService service, CancellationToken ct) =>
        {
            var result = await service.GetRouteExpenseReimbursementsAsync(ResolveCompanyId(companyId, tenantContext), status, operatorId, search, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("RouteReimbursements_GetList");

        directDepositGroup.MapPost("/reimbursements", async (CreateRouteExpenseReimbursementDto request, int? companyId, string? user, ITenantContext tenantContext, IDirectDepositReimbursementService service, CancellationToken ct) =>
        {
            var currentUser = !string.IsNullOrWhiteSpace(user) ? user : "DriverOperator";
            var result = await service.CreateRouteExpenseReimbursementAsync(request, ResolveCompanyId(companyId, tenantContext), currentUser, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/direct-deposit-reimbursements/reimbursements/{result.Value.Id}", result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("RouteReimbursements_Create");

        directDepositGroup.MapPost("/reimbursements/review", async (ReviewRouteExpenseReimbursementDto request, int? companyId, string? user, ITenantContext tenantContext, IDirectDepositReimbursementService service, CancellationToken ct) =>
        {
            var currentUser = !string.IsNullOrWhiteSpace(user) ? user : "ExpenseAuditor";
            var result = await service.ReviewRouteExpenseReimbursementAsync(request, ResolveCompanyId(companyId, tenantContext), currentUser, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("RouteReimbursements_Review");

        directDepositGroup.MapPost("/reimbursements/purge-unfunded", async (List<int> reimbursementIds, int? companyId, string? user, ITenantContext tenantContext, IDirectDepositReimbursementService service, CancellationToken ct) =>
        {
            var currentUser = !string.IsNullOrWhiteSpace(user) ? user : "AuditSupervisor";
            var result = await service.DeleteUnfundedExpensesAsync(reimbursementIds, ResolveCompanyId(companyId, tenantContext), currentUser, ct);
            return result.IsSuccess ? Results.Ok(new { purgedCount = result.Value }) : Results.BadRequest(new { error = result.Error });
        }).WithName("RouteReimbursements_PurgeUnfunded");

        directDepositGroup.MapGet("/returns", async (int? companyId, string? status, string? entityType, ITenantContext tenantContext, IDirectDepositReimbursementService service, CancellationToken ct) =>
        {
            var result = await service.GetDepositReturnsAsync(ResolveCompanyId(companyId, tenantContext), status, entityType, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("DepositReturns_GetList");

        directDepositGroup.MapPost("/returns", async (CreateDepositReturnRecordDto request, int? companyId, string? user, ITenantContext tenantContext, IDirectDepositReimbursementService service, CancellationToken ct) =>
        {
            var currentUser = !string.IsNullOrWhiteSpace(user) ? user : "TreasuryOfficer";
            var result = await service.CreateDepositReturnRecordAsync(request, ResolveCompanyId(companyId, tenantContext), currentUser, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/direct-deposit-reimbursements/returns/{result.Value.Id}", result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("DepositReturns_Create");

        directDepositGroup.MapGet("/additional-viaticos", async (int? companyId, string? status, int? operatorId, ITenantContext tenantContext, IDirectDepositReimbursementService service, CancellationToken ct) =>
        {
            var result = await service.GetAdditionalViaticosAsync(ResolveCompanyId(companyId, tenantContext), status, operatorId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("AdditionalViaticos_GetList");

        directDepositGroup.MapPost("/additional-viaticos", async (CreateAdditionalViaticoDepositDto request, int? companyId, string? user, ITenantContext tenantContext, IDirectDepositReimbursementService service, CancellationToken ct) =>
        {
            var currentUser = !string.IsNullOrWhiteSpace(user) ? user : "TrafficCoordinator";
            var result = await service.CreateAdditionalViaticoDepositAsync(request, ResolveCompanyId(companyId, tenantContext), currentUser, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/direct-deposit-reimbursements/additional-viaticos/{result.Value.Id}", result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("AdditionalViaticos_Create");

        directDepositGroup.MapPost("/additional-viaticos/authorize", async (AuthorizeAdditionalViaticoDepositDto request, int? companyId, string? user, ITenantContext tenantContext, IDirectDepositReimbursementService service, CancellationToken ct) =>
        {
            var currentUser = !string.IsNullOrWhiteSpace(user) ? user : "OperationsDirector";
            var result = await service.AuthorizeAdditionalViaticoDepositAsync(request, ResolveCompanyId(companyId, tenantContext), currentUser, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("AdditionalViaticos_Authorize");

        directDepositGroup.MapGet("/petty-cash", async (int? companyId, string? status, ITenantContext tenantContext, IDirectDepositReimbursementService service, CancellationToken ct) =>
        {
            var result = await service.GetPettyCashDisbursementsAsync(ResolveCompanyId(companyId, tenantContext), status, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("PettyCash_GetList");

        directDepositGroup.MapPost("/petty-cash", async (CreatePettyCashTreasuryDisbursementDto request, int? companyId, string? user, ITenantContext tenantContext, IDirectDepositReimbursementService service, CancellationToken ct) =>
        {
            var currentUser = !string.IsNullOrWhiteSpace(user) ? user : "CashBoxCustodian";
            var result = await service.CreatePettyCashTreasuryDisbursementAsync(request, ResolveCompanyId(companyId, tenantContext), currentUser, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/direct-deposit-reimbursements/petty-cash/{result.Value.Id}", result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("PettyCash_Create");

        directDepositGroup.MapPost("/petty-cash/layout", async (GeneratePettyCashLayoutDto request, int? companyId, string? user, ITenantContext tenantContext, IDirectDepositReimbursementService service, CancellationToken ct) =>
        {
            var currentUser = !string.IsNullOrWhiteSpace(user) ? user : "TreasurySpecialist";
            var result = await service.GeneratePettyCashLayoutAsync(request, ResolveCompanyId(companyId, tenantContext), currentUser, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("PettyCash_GenerateLayout");

        directDepositGroup.MapGet("/agreements", async (int? companyId, bool? onlyActive, ITenantContext tenantContext, IDirectDepositReimbursementService service, CancellationToken ct) =>
        {
            var result = await service.GetBankDepositAgreementsAsync(ResolveCompanyId(companyId, tenantContext), onlyActive ?? true, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("BankAgreements_GetList");

        directDepositGroup.MapPost("/agreements", async (CreateBankDepositAgreementDto request, int? companyId, string? user, ITenantContext tenantContext, IDirectDepositReimbursementService service, CancellationToken ct) =>
        {
            var currentUser = !string.IsNullOrWhiteSpace(user) ? user : "BankingAdmin";
            var result = await service.CreateBankDepositAgreementAsync(request, ResolveCompanyId(companyId, tenantContext), currentUser, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/direct-deposit-reimbursements/agreements/{result.Value.Id}", result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("BankAgreements_Create");

        directDepositGroup.MapGet("/audit-logs", async (int? companyId, string? entityType, int? entityId, ITenantContext tenantContext, IDirectDepositReimbursementService service, CancellationToken ct) =>
        {
            var result = await service.GetAuditLogsAsync(ResolveCompanyId(companyId, tenantContext), entityType, entityId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("DirectDeposits_GetAuditLogs");

        directDepositGroup.MapAdditionalViaticosParity();
        directDepositGroup.MapDirectDepositD0199LegacyParity();
        MapPettyCashLayoutD01103LegacyParity(directDepositGroup);

        return app;
    }

    private static int ResolveCompanyId(int? companyId, ITenantContext ctx) =>
        companyId.HasValue && companyId.Value > 0 ? companyId.Value : (ctx.CurrentCompanyId > 0 ? ctx.CurrentCompanyId : 1);
}
