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

public static partial class TreasuryReconciliationEndpoints
{
    private static void MapTreasuryLayoutD01103LegacyParity(RouteGroupBuilder group)
    {
        group.MapGet("/legacy/treasury-layout/selection", async (
            int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            string? depositKind,
            string? status,
            int? bankId,
            int? employeeId,
            string? businessUnit,
            DateTime? fromDate,
            DateTime? toDate,
            string? search,
            ITenantContext tenantContext,
            ITreasuryReconciliationService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "CompanyId requerido." });

            var res = await service.GetTreasuryAdvanceExpenseSelectionLegacyAsync(
                cid, depositKind, status, bankId, employeeId, businessUnit, fromDate, toDate, search, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        });

        group.MapGet("/legacy/treasury-layout/bank-accounts", async (
            int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            string? treasuryType,
            ITenantContext tenantContext,
            ITreasuryReconciliationService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "CompanyId requerido." });

            var res = await service.GetTreasuryWithdrawalBankAccountsLegacyAsync(cid, treasuryType, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        });

        group.MapGet("/legacy/treasury-layout/business-units", async (
            int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            ITreasuryReconciliationService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "CompanyId requerido." });

            var res = await service.GetTreasuryBusinessUnitsLegacyAsync(cid, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        });

        group.MapPost("/legacy/treasury-layout/items", async (
            StageTreasuryLayoutDepositItemRequest req,
            int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IValidator<StageTreasuryLayoutDepositItemRequest> validator,
            ITreasuryReconciliationService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, req.CompanyId, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "CompanyId requerido." });

            var clean = req with { CompanyId = cid, User = EndpointTenantResolver.ResolveActor(req.User, tenantContext) };
            var validationError = await EndpointTenantResolver.ValidateRequestAsync(validator, clean, ct);
            if (validationError != null) return validationError;

            var res = await service.StageTreasuryAdvanceExpenseItemLegacyAsync(clean, cid, clean.User!, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        });

        group.MapPost("/legacy/treasury-layout/validate", async (
            ValidateTreasuryLayoutRequest req,
            int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IValidator<ValidateTreasuryLayoutRequest> validator,
            ITreasuryReconciliationService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, req.CompanyId, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "CompanyId requerido." });

            var clean = req with { CompanyId = cid };
            var validationError = await EndpointTenantResolver.ValidateRequestAsync(validator, clean, ct);
            if (validationError != null) return validationError;

            var res = await service.ValidateTreasuryLayoutSelectionLegacyAsync(cid, clean, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        });

        group.MapPost("/legacy/treasury-layout/generate", async (
            GenerateTreasuryLayoutBatchLegacyRequest req,
            int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IValidator<GenerateTreasuryLayoutBatchLegacyRequest> validator,
            ITreasuryReconciliationService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, req.CompanyId, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "CompanyId requerido." });

            var clean = req with { CompanyId = cid, User = EndpointTenantResolver.ResolveActor(req.User, tenantContext) };
            var validationError = await EndpointTenantResolver.ValidateRequestAsync(validator, clean, ct);
            if (validationError != null) return validationError;

            var res = await service.GenerateTreasuryAdvanceExpenseLayoutLegacyAsync(cid, clean, clean.User!, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        });

        group.MapGet("/legacy/treasury-layout/last-check/{bankAccountId:int}", async (
            int bankAccountId,
            int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            ITreasuryReconciliationService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "CompanyId requerido." });

            var res = await service.GetLastCheckNumberForBankAccountLegacyAsync(cid, bankAccountId, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        });

        group.MapPost("/legacy/treasury-layout/save-references", async (
            SaveTreasuryDepositReferencesLegacyRequest req,
            int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IValidator<SaveTreasuryDepositReferencesLegacyRequest> validator,
            ITreasuryReconciliationService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, req.CompanyId, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "CompanyId requerido." });

            var clean = req with { CompanyId = cid, User = EndpointTenantResolver.ResolveActor(req.User, tenantContext) };
            var validationError = await EndpointTenantResolver.ValidateRequestAsync(validator, clean, ct);
            if (validationError != null) return validationError;

            var res = await service.SaveTreasuryDepositReferencesLegacyAsync(cid, clean, clean.User!, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        });

        group.MapPost("/legacy/treasury-layout/policy-without-reference", async (
            GenerateTreasuryPolicyWithoutReferenceRequest req,
            int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IValidator<GenerateTreasuryPolicyWithoutReferenceRequest> validator,
            ITreasuryReconciliationService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, req.CompanyId, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "CompanyId requerido." });

            var clean = req with { CompanyId = cid, User = EndpointTenantResolver.ResolveActor(req.User, tenantContext) };
            var validationError = await EndpointTenantResolver.ValidateRequestAsync(validator, clean, ct);
            if (validationError != null) return validationError;

            var res = await service.GenerateTreasuryPolicyWithoutReferenceLegacyAsync(cid, clean, clean.User!, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        });

        group.MapPost("/legacy/treasury-layout/cancel-reference", async (
            CancelTreasuryDepositReferenceRequest req,
            int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IValidator<CancelTreasuryDepositReferenceRequest> validator,
            ITreasuryReconciliationService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, req.CompanyId, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "CompanyId requerido." });

            var clean = req with { CompanyId = cid, User = EndpointTenantResolver.ResolveActor(req.User, tenantContext) };
            var validationError = await EndpointTenantResolver.ValidateRequestAsync(validator, clean, ct);
            if (validationError != null) return validationError;

            var res = await service.CancelTreasuryDepositReferenceLegacyAsync(cid, clean, clean.User!, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        });

        group.MapPost("/legacy/treasury-layout/cancel-deposit", async (
            CancelTreasuryLayoutDepositRequest req,
            int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IValidator<CancelTreasuryLayoutDepositRequest> validator,
            ITreasuryReconciliationService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, req.CompanyId, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "CompanyId requerido." });

            var clean = req with { CompanyId = cid, User = EndpointTenantResolver.ResolveActor(req.User, tenantContext) };
            var validationError = await EndpointTenantResolver.ValidateRequestAsync(validator, clean, ct);
            if (validationError != null) return validationError;

            var res = await service.CancelTreasuryLayoutDepositLegacyAsync(cid, clean, clean.User!, ct);
            return res.IsSuccess ? Results.Ok(new { message = res.Value }) : EndpointTenantResolver.MapFailure(res);
        });

        group.MapPost("/legacy/treasury-layout/undo-token", async (
            UndoTreasuryLayoutByTokenRequest req,
            int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IValidator<UndoTreasuryLayoutByTokenRequest> validator,
            ITreasuryReconciliationService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, req.CompanyId, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "CompanyId requerido." });

            var clean = req with { CompanyId = cid, User = EndpointTenantResolver.ResolveActor(req.User, tenantContext) };
            var validationError = await EndpointTenantResolver.ValidateRequestAsync(validator, clean, ct);
            if (validationError != null) return validationError;

            var res = await service.UndoTreasuryLayoutByTokenLegacyAsync(cid, clean, clean.User!, ct);
            return res.IsSuccess ? Results.Ok(new { restoredCount = res.Value }) : EndpointTenantResolver.MapFailure(res);
        });

        group.MapGet("/legacy/treasury-layout/export", async (
            int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            string? batchToken,
            DateTime? fromDate,
            DateTime? toDate,
            ITenantContext tenantContext,
            ITreasuryReconciliationService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "CompanyId requerido." });

            var res = await service.ExportTreasuryLayoutReferencesLegacyAsync(cid, batchToken, fromDate, toDate, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        });
    }
}
