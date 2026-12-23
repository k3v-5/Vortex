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

namespace Vortex.Api.Endpoints.Settlement;

public static partial class DriverSettlementPayrollEndpoints
{
    private static void MapSettlementTreasuryLayoutLegacyParity(RouteGroupBuilder group)
    {
        group.MapGet("/legacy/treasury-layout/bank-accounts", async (
            [FromQuery] int? companyId,
            [FromQuery] string? scope,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IDriverSettlementPayrollService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, companyIdHeader, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var result = await service.GetSettlementBankAccountsLegacyAsync(cid, ResolveScope(scope), ct);
            return result.IsSuccess ? Results.Ok(result.Value) : EndpointTenantResolver.MapFailure(result);
        }).WithName("DriverSettlement_GetTreasuryLayoutBankAccountsLegacy");

        group.MapGet("/legacy/treasury-layout/items", async (
            [FromQuery] int? companyId,
            [FromQuery] string? scope,
            [FromQuery] string? status,
            [FromQuery] string? search,
            [FromQuery] DateTime? startDateUtc,
            [FromQuery] DateTime? endDateUtc,
            [FromQuery] string? referenceFilter,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IDriverSettlementPayrollService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, companyIdHeader, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var filter = new SettlementTreasuryLayoutFilterDto(
                cid,
                ResolveScope(scope),
                string.IsNullOrWhiteSpace(status) ? "PENDIENTE" : status.Trim().ToUpperInvariant(),
                search,
                startDateUtc,
                endDateUtc,
                referenceFilter);
            var result = await service.GetSettlementLayoutItemsLegacyAsync(filter, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : EndpointTenantResolver.MapFailure(result);
        }).WithName("DriverSettlement_GetTreasuryLayoutItemsLegacy");

        group.MapPost("/legacy/treasury-layout/stage", async (
            [FromBody] StageSettlementTreasuryItemRequest request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            IValidator<StageSettlementTreasuryItemRequest> validator,
            ITenantContext tenantContext,
            IDriverSettlementPayrollService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, companyIdHeader, request.CompanyId, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var normalized = request with { CompanyId = cid, User = EndpointTenantResolver.ResolveActor(request.User, tenantContext) };
            var validationError = await EndpointTenantResolver.ValidateRequestAsync(validator, normalized, ct);
            if (validationError is not null) return validationError;
            var result = await service.StageSettlementTreasuryItemLegacyAsync(normalized, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : EndpointTenantResolver.MapFailure(result);
        }).WithName("DriverSettlement_StageTreasuryLayoutItemLegacy");

        group.MapPost("/legacy/treasury-layout/generate", async (
            [FromBody] GenerateSettlementLayoutBatchRequest request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            IValidator<GenerateSettlementLayoutBatchRequest> validator,
            ITenantContext tenantContext,
            IDriverSettlementPayrollService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, companyIdHeader, request.CompanyId, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var normalized = request with { CompanyId = cid, User = EndpointTenantResolver.ResolveActor(request.User, tenantContext) };
            var validationError = await EndpointTenantResolver.ValidateRequestAsync(validator, normalized, ct);
            if (validationError is not null) return validationError;
            var result = await service.GenerateSettlementLayoutBatchLegacyAsync(normalized, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : EndpointTenantResolver.MapFailure(result);
        }).WithName("DriverSettlement_GenerateTreasuryLayoutBatchLegacy");

        group.MapGet("/legacy/treasury-layout/last-check/{bankAccountId:int}", async (
            int bankAccountId,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IDriverSettlementPayrollService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, companyIdHeader, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var result = await service.GetLastCheckNumberLegacyAsync(cid, bankAccountId, ct);
            return result.IsSuccess ? Results.Ok(new { lastCheckNumber = result.Value }) : EndpointTenantResolver.MapFailure(result);
        }).WithName("DriverSettlement_GetTreasuryLastCheckLegacy");

        group.MapPost("/legacy/treasury-layout/save-reference", async (
            [FromBody] SaveSettlementDepositReferenceRequest request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            IValidator<SaveSettlementDepositReferenceRequest> validator,
            ITenantContext tenantContext,
            IDriverSettlementPayrollService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, companyIdHeader, request.CompanyId, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var normalized = request with { CompanyId = cid, User = EndpointTenantResolver.ResolveActor(request.User, tenantContext) };
            var validationError = await EndpointTenantResolver.ValidateRequestAsync(validator, normalized, ct);
            if (validationError is not null) return validationError;
            var result = await service.SaveSettlementDepositReferenceLegacyAsync(normalized, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : EndpointTenantResolver.MapFailure(result);
        }).WithName("DriverSettlement_SaveTreasuryReferenceLegacy");

        group.MapPost("/legacy/treasury-layout/massive-references", async (
            [FromBody] SaveSettlementMassiveReferencesRequest request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            IValidator<SaveSettlementMassiveReferencesRequest> validator,
            ITenantContext tenantContext,
            IDriverSettlementPayrollService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, companyIdHeader, request.CompanyId, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var normalized = request with { CompanyId = cid, User = EndpointTenantResolver.ResolveActor(request.User, tenantContext) };
            var validationError = await EndpointTenantResolver.ValidateRequestAsync(validator, normalized, ct);
            if (validationError is not null) return validationError;
            var result = await service.SaveSettlementMassiveReferencesLegacyAsync(normalized, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : EndpointTenantResolver.MapFailure(result);
        }).WithName("DriverSettlement_SaveTreasuryMassiveReferencesLegacy");

        group.MapPost("/legacy/treasury-layout/policy-without-reference", async (
            [FromBody] GenerateSettlementPolicyWithoutRefRequest request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IDriverSettlementPayrollService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, companyIdHeader, request.CompanyId, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var normalized = request with { CompanyId = cid, User = EndpointTenantResolver.ResolveActor(request.User, tenantContext) };
            var result = await service.GenerateSettlementPolicyWithoutReferenceLegacyAsync(normalized, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : EndpointTenantResolver.MapFailure(result);
        }).WithName("DriverSettlement_GenerateTreasuryPolicyWithoutRefLegacy");

        group.MapDelete("/legacy/treasury-layout/deposits/{depositItemId:int}/evidence", async (
            int depositItemId,
            [FromQuery] int? companyId,
            [FromQuery] string? scope,
            [FromQuery] string? user,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IDriverSettlementPayrollService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, companyIdHeader, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var actor = EndpointTenantResolver.ResolveActor(user, tenantContext);
            var result = await service.RemoveSettlementDepositEvidenceLegacyAsync(cid, ResolveScope(scope), depositItemId, actor, ct);
            return result.IsSuccess ? Results.Ok(new { message = result.Value }) : EndpointTenantResolver.MapFailure(result);
        }).WithName("DriverSettlement_DeleteTreasuryDepositEvidenceLegacy");

        group.MapPost("/legacy/treasury-layout/cancel-reference", async (
            [FromBody] CancelSettlementReferenceOrDepositRequest request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IDriverSettlementPayrollService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, companyIdHeader, request.CompanyId, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var normalized = request with { CompanyId = cid, User = EndpointTenantResolver.ResolveActor(request.User, tenantContext) };
            var result = await service.CancelSettlementReferenceLegacyAsync(normalized, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : EndpointTenantResolver.MapFailure(result);
        }).WithName("DriverSettlement_CancelTreasuryReferenceLegacy");

        group.MapPost("/legacy/treasury-layout/cancel-deposit", async (
            [FromBody] CancelSettlementReferenceOrDepositRequest request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IDriverSettlementPayrollService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, companyIdHeader, request.CompanyId, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var normalized = request with { CompanyId = cid, User = EndpointTenantResolver.ResolveActor(request.User, tenantContext) };
            var result = await service.CancelSettlementDepositLegacyAsync(normalized, ct);
            return result.IsSuccess ? Results.Ok(new { message = result.Value }) : EndpointTenantResolver.MapFailure(result);
        }).WithName("DriverSettlement_CancelTreasuryDepositLegacy");

        group.MapPost("/legacy/treasury-layout/undo-token", async (
            [FromBody] UndoSettlementLayoutTokenRequest request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IDriverSettlementPayrollService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, companyIdHeader, request.CompanyId, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var normalized = request with { CompanyId = cid, User = EndpointTenantResolver.ResolveActor(request.User, tenantContext) };
            var result = await service.UndoSettlementLayoutTokenLegacyAsync(normalized, ct);
            return result.IsSuccess ? Results.Ok(new { restoredCount = result.Value }) : EndpointTenantResolver.MapFailure(result);
        }).WithName("DriverSettlement_UndoTreasuryTokenLegacy");

        group.MapGet("/legacy/treasury-layout/deposits/{depositItemId:int}/timbrado", async (
            int depositItemId,
            [FromQuery] int? companyId,
            [FromQuery] string? scope,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IDriverSettlementPayrollService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, companyIdHeader, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var result = await service.CheckSettlementTimbradoLegacyAsync(cid, ResolveScope(scope), depositItemId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : EndpointTenantResolver.MapFailure(result);
        }).WithName("DriverSettlement_CheckTreasuryTimbradoLegacy");

        group.MapPost("/legacy/treasury-layout/deposits/{depositItemId:int}/print-check-label", async (
            int depositItemId,
            [FromQuery] int? companyId,
            [FromQuery] string? scope,
            [FromQuery] string? user,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IDriverSettlementPayrollService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, companyIdHeader, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var actor = EndpointTenantResolver.ResolveActor(user, tenantContext);
            var result = await service.PrintSettlementCheckLabelLegacyAsync(cid, ResolveScope(scope), depositItemId, actor, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : EndpointTenantResolver.MapFailure(result);
        }).WithName("DriverSettlement_PrintTreasuryCheckLabelLegacy");
    }

    private static string ResolveScope(string? scope) =>
        string.IsNullOrWhiteSpace(scope)
            ? SettlementTreasuryScopes.Fiscal
            : scope.Trim().ToUpperInvariant();
}
