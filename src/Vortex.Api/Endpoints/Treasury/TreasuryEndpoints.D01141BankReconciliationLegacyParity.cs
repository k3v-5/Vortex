using System;
using System.Threading;
using FluentValidation;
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
    private static void MapSubLotD01141BankReconciliationLegacyParity(RouteGroupBuilder group)
    {
        group.MapGet("/legacy-bank-reconciliations/accounts", async (
            int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            ITreasuryService service,
            CancellationToken ct) =>
        {
            var resolvedCompanyId = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            var result = await service.GetReconciliationBankAccountsAsync(resolvedCompanyId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : EndpointTenantResolver.MapFailure(result);
        }).RequireAuthorization().WithName("GetReconciliationBankAccountsD01141");

        group.MapPost("/legacy-bank-reconciliations", async (
            UpsertLegacyBankReconciliationHeaderRequest request,
            int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IValidator<UpsertLegacyBankReconciliationHeaderRequest> validator,
            ITreasuryService service,
            CancellationToken ct) =>
        {
            var normalized = request with
            {
                CompanyId = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, request.CompanyId, tenantContext),
                User = EndpointTenantResolver.ResolveActor(request.User, tenantContext)
            };
            var validationError = await EndpointTenantResolver.ValidateRequestAsync(validator, normalized, ct);
            if (validationError != null) return validationError;

            var result = await service.UpsertLegacyBankReconciliationHeaderAsync(normalized, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : EndpointTenantResolver.MapFailure(result);
        }).RequireAuthorization().WithName("UpsertLegacyBankReconciliationHeaderD01141");

        group.MapGet("/legacy-bank-reconciliations/{id:int}", async (
            int id,
            int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            ITreasuryService service,
            CancellationToken ct) =>
        {
            var resolvedCompanyId = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            var result = await service.GetLegacyBankReconciliationStateAsync(resolvedCompanyId, id, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : EndpointTenantResolver.MapFailure(result);
        }).RequireAuthorization().WithName("GetLegacyBankReconciliationStateD01141");

        group.MapPost("/legacy-bank-reconciliations/dossier-documents", async (
            AttachBankReconciliationDossierDocRequest request,
            int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IValidator<AttachBankReconciliationDossierDocRequest> validator,
            ITreasuryService service,
            CancellationToken ct) =>
        {
            var normalized = request with
            {
                CompanyId = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, request.CompanyId, tenantContext),
                User = EndpointTenantResolver.ResolveActor(request.User, tenantContext)
            };
            var validationError = await EndpointTenantResolver.ValidateRequestAsync(validator, normalized, ct);
            if (validationError != null) return validationError;

            var result = await service.AttachBankReconciliationDossierDocAsync(normalized, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : EndpointTenantResolver.MapFailure(result);
        }).RequireAuthorization().WithName("AttachBankReconciliationDossierDocD01141");

        group.MapPost("/legacy-bank-reconciliations/close", async (
            BankReconciliationActionByIdRequest request,
            int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IValidator<BankReconciliationActionByIdRequest> validator,
            ITreasuryService service,
            CancellationToken ct) =>
        {
            var normalized = NormalizeActionRequest(request, companyId, headerCompanyId, tenantContext);
            var validationError = await EndpointTenantResolver.ValidateRequestAsync(validator, normalized, ct);
            if (validationError != null) return validationError;

            var result = await service.CloseLegacyBankReconciliationAsync(normalized, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : EndpointTenantResolver.MapFailure(result);
        }).RequireAuthorization().WithName("CloseLegacyBankReconciliationD01141");

        group.MapPost("/legacy-bank-reconciliations/reopen", async (
            BankReconciliationActionByIdRequest request,
            int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IValidator<BankReconciliationActionByIdRequest> validator,
            ITreasuryService service,
            CancellationToken ct) =>
        {
            var normalized = NormalizeActionRequest(request, companyId, headerCompanyId, tenantContext);
            var validationError = await EndpointTenantResolver.ValidateRequestAsync(validator, normalized, ct);
            if (validationError != null) return validationError;

            var result = await service.ReopenLegacyBankReconciliationAsync(normalized, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : EndpointTenantResolver.MapFailure(result);
        }).RequireAuthorization().WithName("ReopenLegacyBankReconciliationD01141");

        group.MapPost("/legacy-bank-reconciliations/clear", async (
            BankReconciliationActionByIdRequest request,
            int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IValidator<BankReconciliationActionByIdRequest> validator,
            ITreasuryService service,
            CancellationToken ct) =>
        {
            var normalized = NormalizeActionRequest(request, companyId, headerCompanyId, tenantContext);
            var validationError = await EndpointTenantResolver.ValidateRequestAsync(validator, normalized, ct);
            if (validationError != null) return validationError;

            var result = await service.ClearLegacyBankReconciliationMatchesAsync(normalized, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : EndpointTenantResolver.MapFailure(result);
        }).RequireAuthorization().WithName("ClearLegacyBankReconciliationMatchesD01141");

        group.MapPost("/legacy-bank-reconciliations/delete", async (
            BankReconciliationActionByIdRequest request,
            int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IValidator<BankReconciliationActionByIdRequest> validator,
            ITreasuryService service,
            CancellationToken ct) =>
        {
            var normalized = NormalizeActionRequest(request, companyId, headerCompanyId, tenantContext);
            var validationError = await EndpointTenantResolver.ValidateRequestAsync(validator, normalized, ct);
            if (validationError != null) return validationError;

            var result = await service.DeleteLegacyBankReconciliationAsync(normalized, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : EndpointTenantResolver.MapFailure(result);
        }).RequireAuthorization().WithName("DeleteLegacyBankReconciliationD01141");

        group.MapPost("/legacy-bank-reconciliations/unreconcile", async (
            UnreconcileBankMatchLegacyRequest request,
            int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IValidator<UnreconcileBankMatchLegacyRequest> validator,
            ITreasuryService service,
            CancellationToken ct) =>
        {
            var normalized = request with
            {
                CompanyId = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, request.CompanyId, tenantContext),
                User = EndpointTenantResolver.ResolveActor(request.User, tenantContext)
            };
            var validationError = await EndpointTenantResolver.ValidateRequestAsync(validator, normalized, ct);
            if (validationError != null) return validationError;

            var result = await service.UnreconcileLegacyBankMatchAsync(normalized, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : EndpointTenantResolver.MapFailure(result);
        }).RequireAuthorization().WithName("UnreconcileLegacyBankMatchD01141");

        group.MapPost("/legacy-bank-reconciliations/delete-day", async (
            DeleteBankReconciliationStatementDayRequest request,
            int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IValidator<DeleteBankReconciliationStatementDayRequest> validator,
            ITreasuryService service,
            CancellationToken ct) =>
        {
            var normalized = request with
            {
                CompanyId = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, request.CompanyId, tenantContext),
                User = EndpointTenantResolver.ResolveActor(request.User, tenantContext)
            };
            var validationError = await EndpointTenantResolver.ValidateRequestAsync(validator, normalized, ct);
            if (validationError != null) return validationError;

            var result = await service.DeleteLegacyBankReconciliationDayAsync(normalized, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : EndpointTenantResolver.MapFailure(result);
        }).RequireAuthorization().WithName("DeleteLegacyBankReconciliationDayD01141");

        group.MapPost("/legacy-bank-reconciliations/auto-match", async (
            BankReconciliationActionByIdRequest request,
            int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IValidator<BankReconciliationActionByIdRequest> validator,
            ITreasuryService service,
            CancellationToken ct) =>
        {
            var normalized = NormalizeActionRequest(request, companyId, headerCompanyId, tenantContext);
            var validationError = await EndpointTenantResolver.ValidateRequestAsync(validator, normalized, ct);
            if (validationError != null) return validationError;

            var result = await service.AutoMatchLegacyBankReconciliationAsync(normalized, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : EndpointTenantResolver.MapFailure(result);
        }).RequireAuthorization().WithName("AutoMatchLegacyBankReconciliationD01141");

        group.MapGet("/legacy-bank-reconciliations/statements", async (
            int? bankReconciliationRecordId,
            int? bankAccountId,
            string? reference,
            DateTime? startDateUtc,
            DateTime? endDateUtc,
            bool? pendingOnly,
            string? movementType,
            decimal? amount,
            int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IValidator<LegacyBankReconciliationFilterRequest> validator,
            ITreasuryService service,
            CancellationToken ct) =>
        {
            var resolvedCompanyId = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            var req = new LegacyBankReconciliationFilterRequest(
                resolvedCompanyId, bankReconciliationRecordId, bankAccountId, reference, startDateUtc, endDateUtc, pendingOnly ?? false, movementType, amount);
            var validationError = await EndpointTenantResolver.ValidateRequestAsync(validator, req, ct);
            if (validationError != null) return validationError;

            var result = await service.QueryLegacyBankReconciliationStatementsAsync(req, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : EndpointTenantResolver.MapFailure(result);
        }).RequireAuthorization().WithName("QueryLegacyBankReconciliationStatementsD01141");

        group.MapGet("/legacy-bank-reconciliations/{id:int}/summary", async (
            int id,
            int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            ITreasuryService service,
            CancellationToken ct) =>
        {
            var resolvedCompanyId = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            var result = await service.GetLegacyBankReconciliationMovementsSummaryAsync(resolvedCompanyId, id, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : EndpointTenantResolver.MapFailure(result);
        }).RequireAuthorization().WithName("GetLegacyBankReconciliationSummaryD01141");
    }

    private static BankReconciliationActionByIdRequest NormalizeActionRequest(
        BankReconciliationActionByIdRequest request,
        int? queryCompanyId,
        int? headerCompanyId,
        ITenantContext tenantContext)
        => request with
        {
            CompanyId = EndpointTenantResolver.ResolveStrictCompanyId(queryCompanyId, headerCompanyId, request.CompanyId, tenantContext),
            User = EndpointTenantResolver.ResolveActor(request.User, tenantContext)
        };
}
