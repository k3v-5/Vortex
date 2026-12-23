using System;
using System.Threading;
using FluentValidation;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Api.Extensions;
using Vortex.Application.Dtos;
using Vortex.Application.Interfaces;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Treasury;

public static partial class DirectDepositReimbursementsEndpoints
{
    private static void MapPettyCashLayoutD01103LegacyParity(RouteGroupBuilder group)
    {
        group.MapGet("/legacy/petty-cash-layout/templates", async (
            int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IDirectDepositReimbursementService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "CompanyId requerido." });

            var res = await service.GetPettyCashLayoutTemplatesLegacyAsync(cid, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        });

        group.MapPost("/legacy/petty-cash-layout/templates", async (
            SaveTreasuryLayoutTemplateLegacyRequest req,
            int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IValidator<SaveTreasuryLayoutTemplateLegacyRequest> validator,
            IDirectDepositReimbursementService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, req.CompanyId, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "CompanyId requerido." });

            var clean = req with { CompanyId = cid, User = EndpointTenantResolver.ResolveActor(req.User, tenantContext) };
            var validationError = await EndpointTenantResolver.ValidateRequestAsync(validator, clean, ct);
            if (validationError != null) return validationError;

            var res = await service.SavePettyCashLayoutTemplateLegacyAsync(clean, cid, clean.User!, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res, notFoundOnMissing: req.Id > 0);
        });

        group.MapGet("/legacy/petty-cash-layout/bank-accounts", async (
            int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IDirectDepositReimbursementService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "CompanyId requerido." });

            var res = await service.GetPettyCashLayoutBankAccountsLegacyAsync(cid, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        });

        group.MapGet("/legacy/petty-cash-layout/items", async (
            int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            string? status,
            DateTime? fromDate,
            DateTime? toDate,
            string? search,
            ITenantContext tenantContext,
            IDirectDepositReimbursementService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "CompanyId requerido." });

            var res = await service.GetPettyCashLayoutItemsLegacyAsync(cid, status, fromDate, toDate, search, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        });

        group.MapPost("/legacy/petty-cash-layout/items", async (
            StageTreasuryLayoutDepositItemRequest req,
            int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IValidator<StageTreasuryLayoutDepositItemRequest> validator,
            IDirectDepositReimbursementService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, req.CompanyId, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "CompanyId requerido." });

            var clean = req with { CompanyId = cid, User = EndpointTenantResolver.ResolveActor(req.User, tenantContext) };
            var validationError = await EndpointTenantResolver.ValidateRequestAsync(validator, clean, ct);
            if (validationError != null) return validationError;

            var res = await service.StagePettyCashLayoutItemLegacyAsync(clean, cid, clean.User!, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        });

        group.MapPost("/legacy/petty-cash-layout/generate", async (
            GenerateTreasuryLayoutBatchLegacyRequest req,
            int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IValidator<GenerateTreasuryLayoutBatchLegacyRequest> validator,
            IDirectDepositReimbursementService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, req.CompanyId, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "CompanyId requerido." });

            var clean = req with { CompanyId = cid, User = EndpointTenantResolver.ResolveActor(req.User, tenantContext) };
            var validationError = await EndpointTenantResolver.ValidateRequestAsync(validator, clean, ct);
            if (validationError != null) return validationError;

            var res = await service.GeneratePettyCashBatchLayoutLegacyAsync(clean, cid, clean.User!, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        });

        group.MapGet("/legacy/petty-cash-layout/history", async (
            int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            string? batchToken,
            ITenantContext tenantContext,
            IDirectDepositReimbursementService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "CompanyId requerido." });

            var res = await service.GetPettyCashLayoutHistoryLegacyAsync(cid, batchToken, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        });

        group.MapPost("/legacy/petty-cash-layout/save-references", async (
            SaveTreasuryDepositReferencesLegacyRequest req,
            int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IValidator<SaveTreasuryDepositReferencesLegacyRequest> validator,
            IDirectDepositReimbursementService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, req.CompanyId, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "CompanyId requerido." });

            var clean = req with { CompanyId = cid, User = EndpointTenantResolver.ResolveActor(req.User, tenantContext) };
            var validationError = await EndpointTenantResolver.ValidateRequestAsync(validator, clean, ct);
            if (validationError != null) return validationError;

            var res = await service.SavePettyCashDepositReferenceLegacyAsync(clean, cid, clean.User!, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        });

        group.MapPost("/legacy/petty-cash-layout/policy-without-reference", async (
            GenerateTreasuryPolicyWithoutReferenceRequest req,
            int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IValidator<GenerateTreasuryPolicyWithoutReferenceRequest> validator,
            IDirectDepositReimbursementService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, req.CompanyId, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "CompanyId requerido." });

            var clean = req with { CompanyId = cid, User = EndpointTenantResolver.ResolveActor(req.User, tenantContext) };
            var validationError = await EndpointTenantResolver.ValidateRequestAsync(validator, clean, ct);
            if (validationError != null) return validationError;

            var res = await service.GeneratePettyCashPolicyWithoutReferenceLegacyAsync(clean, cid, clean.User!, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        });

        group.MapPost("/legacy/petty-cash-layout/cancel-reference", async (
            CancelTreasuryDepositReferenceRequest req,
            int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IValidator<CancelTreasuryDepositReferenceRequest> validator,
            IDirectDepositReimbursementService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, req.CompanyId, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "CompanyId requerido." });

            var clean = req with { CompanyId = cid, User = EndpointTenantResolver.ResolveActor(req.User, tenantContext) };
            var validationError = await EndpointTenantResolver.ValidateRequestAsync(validator, clean, ct);
            if (validationError != null) return validationError;

            var res = await service.CancelPettyCashDepositReferenceLegacyAsync(clean, cid, clean.User!, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        });

        group.MapPost("/legacy/petty-cash-layout/cancel-deposit", async (
            CancelTreasuryLayoutDepositRequest req,
            int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IValidator<CancelTreasuryLayoutDepositRequest> validator,
            IDirectDepositReimbursementService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, req.CompanyId, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "CompanyId requerido." });

            var clean = req with { CompanyId = cid, User = EndpointTenantResolver.ResolveActor(req.User, tenantContext) };
            var validationError = await EndpointTenantResolver.ValidateRequestAsync(validator, clean, ct);
            if (validationError != null) return validationError;

            var res = await service.CancelPettyCashLayoutDepositLegacyAsync(clean, cid, clean.User!, ct);
            return res.IsSuccess ? Results.Ok(new { message = res.Value }) : EndpointTenantResolver.MapFailure(res);
        });

        group.MapPost("/legacy/petty-cash-layout/undo-token", async (
            UndoTreasuryLayoutByTokenRequest req,
            int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IValidator<UndoTreasuryLayoutByTokenRequest> validator,
            IDirectDepositReimbursementService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, req.CompanyId, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "CompanyId requerido." });

            var clean = req with { CompanyId = cid, User = EndpointTenantResolver.ResolveActor(req.User, tenantContext) };
            var validationError = await EndpointTenantResolver.ValidateRequestAsync(validator, clean, ct);
            if (validationError != null) return validationError;

            var res = await service.UndoPettyCashLayoutByTokenLegacyAsync(clean, cid, clean.User!, ct);
            return res.IsSuccess ? Results.Ok(new { restoredCount = res.Value }) : EndpointTenantResolver.MapFailure(res);
        });
    }
}
