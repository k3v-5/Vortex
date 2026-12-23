using System;
using System.Security.Claims;
using System.Threading;
using FluentValidation;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Dtos;
using Vortex.Application.Features.Governance.Services;

namespace Vortex.Api.Endpoints.Security;

public static partial class CorporateGovernanceEndpoints
{
    public static void MapD01127AuthorizationsLegacyParity(RouteGroupBuilder group)
    {
        // 1. brwAutorizacionFacturaProveedor.aspx
        group.MapGet("/vendor-invoices/approvals", async (
            int? companyId,
            DateTime? startDate,
            DateTime? endDate,
            string? vendor,
            string? status,
            ICorporateGovernanceService service,
            CancellationToken ct) =>
        {
            var result = await service.ListVendorTaxInvoiceApprovalsLegacyAsync(companyId ?? 0, startDate, endDate, vendor, status, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result);
        }).WithName("ListVendorTaxInvoiceApprovalsLegacy").RequireAuthorization();

        group.MapGet("/vendor-invoices/approvals/{id:long}", async (
            long id,
            int? companyId,
            ICorporateGovernanceService service,
            CancellationToken ct) =>
        {
            var result = await service.GetVendorTaxInvoiceApprovalByIdLegacyAsync(companyId ?? 0, id, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound(result);
        }).WithName("GetVendorTaxInvoiceApprovalByIdLegacy").RequireAuthorization();

        group.MapPost("/vendor-invoices/approvals", async (
            [FromBody] CreateVendorTaxInvoiceApprovalRequest request,
            int? companyId,
            IValidator<CreateVendorTaxInvoiceApprovalRequest> validator,
            ICorporateGovernanceService service,
            ClaimsPrincipal user,
            CancellationToken ct) =>
        {
            var valResult = await validator.ValidateAsync(request, ct);
            if (!valResult.IsValid)
                return Results.BadRequest(valResult.Errors);

            var username = user.Identity?.Name ?? "SYSTEM";
            var result = await service.CreateVendorTaxInvoiceApprovalLegacyAsync(companyId ?? 0, request, username, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/corporate-governance/vendor-invoices/approvals/{result.Value.Id}", result.Value) : Results.BadRequest(result);
        }).WithName("CreateVendorTaxInvoiceApprovalLegacy").RequireAuthorization();

        group.MapPost("/vendor-invoices/approvals/{id:long}/process", async (
            long id,
            [FromBody] ProcessVendorTaxInvoiceApprovalRequest request,
            int? companyId,
            IValidator<ProcessVendorTaxInvoiceApprovalRequest> validator,
            ICorporateGovernanceService service,
            ClaimsPrincipal user,
            CancellationToken ct) =>
        {
            var valResult = await validator.ValidateAsync(request, ct);
            if (!valResult.IsValid)
                return Results.BadRequest(valResult.Errors);

            var username = user.Identity?.Name ?? "ADMIN";
            var result = await service.ProcessVendorTaxInvoiceApprovalLegacyAsync(companyId ?? 0, id, request, username, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result);
        }).WithName("ProcessVendorTaxInvoiceApprovalLegacy").RequireAuthorization();

        group.MapPost("/vendor-invoices/approvals/release-instruction-letter", async (
            [FromBody] ReleaseInstructionLetterRequest request,
            int? companyId,
            ICorporateGovernanceService service,
            ClaimsPrincipal user,
            CancellationToken ct) =>
        {
            var username = user.Identity?.Name ?? "ADMIN";
            var result = await service.ReleaseInstructionLetterLegacyAsync(companyId ?? 0, request, username, ct);
            return result.IsSuccess ? Results.Ok(new { message = result.Value }) : Results.BadRequest(result);
        }).WithName("ReleaseInstructionLetterLegacy").RequireAuthorization();

        // 2. brwautorizaciongenerica.aspx
        group.MapPost("/generic-tokens", async (
            [FromBody] CreateGenericTokenAuthorizationRequest request,
            int? companyId,
            IValidator<CreateGenericTokenAuthorizationRequest> validator,
            ICorporateGovernanceService service,
            ClaimsPrincipal user,
            CancellationToken ct) =>
        {
            var valResult = await validator.ValidateAsync(request, ct);
            if (!valResult.IsValid)
                return Results.BadRequest(valResult.Errors);

            var username = user.Identity?.Name ?? "SYSTEM";
            var result = await service.CreateGenericTokenAuthorizationLegacyAsync(companyId ?? 0, request, username, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/corporate-governance/generic-tokens/{result.Value.Id}", result.Value) : Results.BadRequest(result);
        }).WithName("CreateGenericTokenAuthorizationLegacy").RequireAuthorization();

        group.MapPost("/generic-tokens/redeem", async (
            [FromBody] RedeemGenericTokenAuthorizationRequest request,
            int? companyId,
            IValidator<RedeemGenericTokenAuthorizationRequest> validator,
            ICorporateGovernanceService service,
            ClaimsPrincipal user,
            CancellationToken ct) =>
        {
            var valResult = await validator.ValidateAsync(request, ct);
            if (!valResult.IsValid)
                return Results.BadRequest(valResult.Errors);

            var username = user.Identity?.Name ?? "TOKEN_USER";
            var result = await service.RedeemGenericTokenAuthorizationLegacyAsync(companyId ?? 0, request, username, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result);
        }).WithName("RedeemGenericTokenAuthorizationLegacy").RequireAuthorization();

        group.MapGet("/generic-tokens", async (
            int? companyId,
            string? targetModule,
            bool? isUsed,
            ICorporateGovernanceService service,
            CancellationToken ct) =>
        {
            var result = await service.ListGenericTokenAuthorizationsLegacyAsync(companyId ?? 0, targetModule, isUsed, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result);
        }).WithName("ListGenericTokenAuthorizationsLegacy").RequireAuthorization();
    }
}
