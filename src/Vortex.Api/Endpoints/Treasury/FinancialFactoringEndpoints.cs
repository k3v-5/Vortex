using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Dtos;
using Vortex.Application.Interfaces;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Treasury;

public static partial class FinancialFactoringEndpoints
{
    public static IEndpointRouteBuilder MapFinancialFactoringEndpoints(this IEndpointRouteBuilder app)
    {
        var financialFactoringGroup = app.MapGroup("/api/v1/financial-factoring").WithTags("Financial Factoring & Client Deposits");

        financialFactoringGroup.MapGet("/metrics", async (int? companyId, ITenantContext tenantContext, IFinancialFactoringService service, CancellationToken ct) =>
        {
            var result = await service.GetSummaryMetricsAsync(ResolveCompanyId(companyId, tenantContext), ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("FinancialFactoring_GetMetrics");

        financialFactoringGroup.MapGet("/contracts", async (int? companyId, ITenantContext tenantContext, string? status, string? search, IFinancialFactoringService service, CancellationToken ct) =>
        {
            var result = await service.GetFactoringContractsAsync(ResolveCompanyId(companyId, tenantContext), status, search, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("FinancialFactoring_GetContracts");

        financialFactoringGroup.MapGet("/contracts/{id:int}", async (int id, IFinancialFactoringService service, CancellationToken ct) =>
        {
            var result = await service.GetFactoringContractByIdAsync(id, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound(new { error = result.Error });
        }).WithName("FinancialFactoring_GetContractById");

        financialFactoringGroup.MapPost("/contracts", async (CreateFactoringContractRequest request, int? companyId, string? user, ITenantContext tenantContext, IFinancialFactoringService service, CancellationToken ct) =>
        {
            var currentUser = !string.IsNullOrWhiteSpace(user) ? user : "FactoringAdmin";
            var result = await service.CreateFactoringContractAsync(request, ResolveCompanyId(companyId, tenantContext), currentUser, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/financial-factoring/contracts/{result.Value.Id}", result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("FinancialFactoring_CreateContract");

        financialFactoringGroup.MapPost("/contracts/authorize", async (AuthorizeFactoringContractRequest request, int? companyId, string? user, ITenantContext tenantContext, IFinancialFactoringService service, CancellationToken ct) =>
        {
            var currentUser = !string.IsNullOrWhiteSpace(user) ? user : "CreditManager";
            var result = await service.AuthorizeFactoringContractAsync(request, ResolveCompanyId(companyId, tenantContext), currentUser, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("FinancialFactoring_AuthorizeContract");

        financialFactoringGroup.MapGet("/deposits", async (int? companyId, ITenantContext tenantContext, string? status, int? customerId, string? search, IFinancialFactoringService service, CancellationToken ct) =>
        {
            var result = await service.GetClientBankDepositsAsync(ResolveCompanyId(companyId, tenantContext), status, customerId, search, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("FinancialFactoring_GetDeposits");

        financialFactoringGroup.MapGet("/deposits/{id:int}", async (int id, IFinancialFactoringService service, CancellationToken ct) =>
        {
            var result = await service.GetClientBankDepositByIdAsync(id, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound(new { error = result.Error });
        }).WithName("FinancialFactoring_GetDepositById");

        financialFactoringGroup.MapPost("/deposits", async (CreateClientBankDepositRequest request, int? companyId, string? user, ITenantContext tenantContext, IFinancialFactoringService service, CancellationToken ct) =>
        {
            var currentUser = !string.IsNullOrWhiteSpace(user) ? user : "TreasuryClerk";
            var result = await service.CreateClientBankDepositAsync(request, ResolveCompanyId(companyId, tenantContext), currentUser, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/financial-factoring/deposits/{result.Value.Id}", result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("FinancialFactoring_CreateDeposit");

        financialFactoringGroup.MapPost("/payments/apply", async (ApplyPaymentToInvoicesRequest request, int? companyId, string? user, ITenantContext tenantContext, IFinancialFactoringService service, CancellationToken ct) =>
        {
            var currentUser = !string.IsNullOrWhiteSpace(user) ? user : "CollectionSpecialist";
            var result = await service.ApplyPaymentToInvoicesAsync(request, ResolveCompanyId(companyId, tenantContext), currentUser, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("FinancialFactoring_ApplyPaymentToInvoices");

        financialFactoringGroup.MapPost("/deposits/documents", async (AttachDepositDocumentRequest request, int? companyId, string? user, ITenantContext tenantContext, IFinancialFactoringService service, CancellationToken ct) =>
        {
            var currentUser = !string.IsNullOrWhiteSpace(user) ? user : "DocScanner";
            var result = await service.AttachDepositDocumentAsync(request, ResolveCompanyId(companyId, tenantContext), currentUser, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/financial-factoring/deposits/documents/{result.Value.Id}", result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("FinancialFactoring_AttachDepositDocument");

        financialFactoringGroup.MapGet("/audit-logs", async (int? companyId, ITenantContext tenantContext, int? contractId, int? depositId, IFinancialFactoringService service, CancellationToken ct) =>
        {
            var result = await service.GetAuditLogsAsync(ResolveCompanyId(companyId, tenantContext), contractId, depositId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("FinancialFactoring_GetAuditLogs");

        MapFactoringLegacyParity(financialFactoringGroup);

        return app;
    }

    private static int ResolveCompanyId(int? companyId, ITenantContext ctx) =>
        companyId.HasValue && companyId.Value > 0 ? companyId.Value : (ctx.CurrentCompanyId > 0 ? ctx.CurrentCompanyId : 1);

    private static string ResolveUser(string? user, ITenantContext ctx) =>
        !string.IsNullOrWhiteSpace(user) ? user : (!string.IsNullOrWhiteSpace(ctx.CurrentUser) ? ctx.CurrentUser : "system");
}
