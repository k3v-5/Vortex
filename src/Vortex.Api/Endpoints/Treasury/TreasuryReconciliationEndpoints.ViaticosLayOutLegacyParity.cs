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

internal static class TreasuryReconciliationEndpointsD01116ViaticosParity
{
    internal static void Map(RouteGroupBuilder group)
    {
        group.MapGet("/legacy/viaticos-layout/deposits", async (
            [FromQuery] int? companyId,
            [FromQuery] string? status,
            [FromQuery] int? bankId,
            [FromQuery] int? employeeId,
            [FromQuery] DateTime? fromDate,
            [FromQuery] DateTime? toDate,
            [FromQuery] string? search,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            ITreasuryReconciliationService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });

            var res = await service.GetViaticosTreasurySelectionLegacyAsync(
                cid, status, bankId, employeeId, fromDate, toDate, search, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).WithName("TreasuryReconciliation_D01116_GetViaticosSelection");

        group.MapPost("/legacy/viaticos-layout/deposits/stage", async (
            [FromBody] StageViaticosDepositFromAdvanceRequest request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IValidator<StageViaticosDepositFromAdvanceRequest> validator,
            ITreasuryReconciliationService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, request.CompanyId, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });

            var clean = request with { CompanyId = cid, User = EndpointTenantResolver.ResolveActor(request.User, tenantContext) };
            var validationError = await EndpointTenantResolver.ValidateRequestAsync(validator, clean, ct);
            if (validationError is not null) return validationError;

            var res = await service.StageViaticosDepositFromAdvanceLegacyAsync(clean, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).WithName("TreasuryReconciliation_D01116_StageViaticosDeposit");

        group.MapPost("/legacy/viaticos-layout/generate", async (
            [FromBody] GenerateViaticosLayoutBatchLegacyRequest request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IValidator<GenerateViaticosLayoutBatchLegacyRequest> validator,
            ITreasuryReconciliationService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, request.CompanyId, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });

            var clean = request with { CompanyId = cid, User = EndpointTenantResolver.ResolveActor(request.User, tenantContext) };
            var validationError = await EndpointTenantResolver.ValidateRequestAsync(validator, clean, ct);
            if (validationError is not null) return validationError;

            var res = await service.GenerateViaticosTreasuryLayoutBatchLegacyAsync(clean, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).WithName("TreasuryReconciliation_D01116_GenerateViaticosBatch");

        group.MapDelete("/legacy/viaticos-layout/deposits/{depositItemId:int}", async (
            int depositItemId,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            ITreasuryReconciliationService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });

            var actor = EndpointTenantResolver.ResolveActor(null, tenantContext);
            var res = await service.DeleteUnpaidViaticoDepositLegacyAsync(cid, depositItemId, actor, ct);
            return res.IsSuccess ? Results.Ok(new { message = res.Value }) : EndpointTenantResolver.MapFailure(res);
        }).WithName("TreasuryReconciliation_D01116_DeleteUnpaidViaticoDeposit");

        group.MapPost("/legacy/viaticos-layout/references", async (
            [FromBody] SaveTreasuryDepositReferencesLegacyRequest request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            ITreasuryReconciliationService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });

            var actor = EndpointTenantResolver.ResolveActor(null, tenantContext);
            var res = await service.SaveViaticosDepositReferencesLegacyAsync(cid, request, actor, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).WithName("TreasuryReconciliation_D01116_SaveViaticosReferences");

        group.MapPost("/legacy/viaticos-layout/policy-without-reference", async (
            [FromBody] GenerateTreasuryPolicyWithoutReferenceRequest request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            ITreasuryReconciliationService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });

            var actor = EndpointTenantResolver.ResolveActor(null, tenantContext);
            var res = await service.GenerateViaticosPolicyWithoutReferenceLegacyAsync(cid, request, actor, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).WithName("TreasuryReconciliation_D01116_GenerateViaticosPolicyWithoutReference");

        group.MapPost("/legacy/viaticos-layout/cancel", async (
            [FromBody] CancelTreasuryLayoutDepositRequest request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            ITreasuryReconciliationService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });

            var actor = EndpointTenantResolver.ResolveActor(null, tenantContext);
            var res = await service.CancelViaticosDepositLegacyAsync(cid, request, actor, ct);
            return res.IsSuccess ? Results.Ok(new { message = res.Value }) : EndpointTenantResolver.MapFailure(res);
        }).WithName("TreasuryReconciliation_D01116_CancelViaticosDeposit");

        group.MapPost("/legacy/viaticos-layout/undo", async (
            [FromBody] UndoTreasuryLayoutByTokenRequest request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            ITreasuryReconciliationService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });

            var actor = EndpointTenantResolver.ResolveActor(null, tenantContext);
            var res = await service.UndoViaticosLayoutByTokenLegacyAsync(cid, request, actor, ct);
            return res.IsSuccess ? Results.Ok(new { affectedCount = res.Value }) : EndpointTenantResolver.MapFailure(res);
        }).WithName("TreasuryReconciliation_D01116_UndoViaticosLayout");

        group.MapGet("/legacy/viaticos-layout/policy-print-summary", async (
            [FromQuery] int[] ids,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            ITreasuryReconciliationService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });

            var res = await service.GetViaticosPolicyPrintSummaryLegacyAsync(cid, ids, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).WithName("TreasuryReconciliation_D01116_GetViaticosPolicyPrintSummary");
    }
}
