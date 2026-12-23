using System;
using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Api.Extensions;
using Vortex.Application.Dtos;
using Vortex.Application.Features.Treasury.Services;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Treasury;

public static partial class TreasuryEndpoints
{
    private static void MapD01172BankMovementsLegacyParity(RouteGroupBuilder group)
    {
        group.MapGet("/bank-movements", async (
            string accountCode,
            DateTime? startDateUtc,
            DateTime? endDateUtc,
            string? counterpartyAccount,
            string? movementType,
            string? beneficiary,
            string? reference,
            string? policyStatus,
            int? depositId,
            int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            ITreasuryService service,
            CancellationToken ct) =>
        {
            var resolvedCompanyId = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            var result = await service.QueryBankMovementsLegacyAsync(
                resolvedCompanyId, accountCode, startDateUtc, endDateUtc, counterpartyAccount, movementType, beneficiary, reference, policyStatus, depositId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : EndpointTenantResolver.MapFailure(result);
        }).RequireAuthorization().WithName("QueryBankMovementsD01172");

        group.MapPost("/bank-movements", async (
            [FromBody] SaveBankLedgerMovementLegacyRequest request,
            int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            ITreasuryService service,
            CancellationToken ct) =>
        {
            var resolvedCompanyId = EndpointTenantResolver.ResolveStrictCompanyId(request.CompanyId > 0 ? request.CompanyId : companyId, headerCompanyId, null, tenantContext);
            var result = await service.SaveBankMovementLegacyAsync(request with { CompanyId = resolvedCompanyId }, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : EndpointTenantResolver.MapFailure(result);
        }).RequireAuthorization().WithName("SaveBankMovementD01172");

        group.MapPut("/bank-movements-edit/{recordId:int}", async (
            int recordId,
            [FromBody] SaveBankLedgerMovementLegacyRequest request,
            int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            ITreasuryService service,
            CancellationToken ct) =>
        {
            var resolvedCompanyId = EndpointTenantResolver.ResolveStrictCompanyId(request.CompanyId > 0 ? request.CompanyId : companyId, headerCompanyId, null, tenantContext);
            var result = await service.UpdateBankMovementEditableLegacyAsync(resolvedCompanyId, recordId, request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : EndpointTenantResolver.MapFailure(result);
        }).RequireAuthorization().WithName("UpdateBankMovementEditableD01172");

        group.MapPost("/bank-movements/statement-pdf", async (
            [FromBody] AttachBankStatementPdfLegacyRequest request,
            int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            ITreasuryService service,
            CancellationToken ct) =>
        {
            var resolvedCompanyId = EndpointTenantResolver.ResolveStrictCompanyId(request.CompanyId > 0 ? request.CompanyId : companyId, headerCompanyId, null, tenantContext);
            var result = await service.AttachBankStatementPdfLegacyAsync(request with { CompanyId = resolvedCompanyId }, ct);
            return result.IsSuccess ? Results.Ok(new { fileName = result.Value }) : EndpointTenantResolver.MapFailure(result);
        }).RequireAuthorization().WithName("AttachBankStatementPdfD01172");

        group.MapDelete("/bank-movements/statement-pdf", async (
            string accountCode,
            string? user,
            int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            ITreasuryService service,
            CancellationToken ct) =>
        {
            var resolvedCompanyId = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            var result = await service.DeleteBankStatementPdfLegacyAsync(resolvedCompanyId, accountCode, user ?? tenantContext.CurrentUser, ct);
            return result.IsSuccess ? Results.Ok(new { deleted = result.Value }) : EndpointTenantResolver.MapFailure(result);
        }).RequireAuthorization().WithName("DeleteBankStatementPdfD01172");
    }
}
