using System;
using System.Security.Claims;
using System.Threading;
using FluentValidation;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Dtos;
using Vortex.Application.Features.Treasury.Services;

namespace Vortex.Api.Endpoints.Treasury;

public static partial class TreasuryEndpoints
{
    public static void MapD01127VendorCxpAuthorizationLegacyParity(RouteGroupBuilder group)
    {
        // brwAutorizacionCXP.aspx
        group.MapGet("/vendor-cxp/authorizations", async (
            int? companyId,
            DateTime? startDate,
            DateTime? endDate,
            string? status,
            string? folio,
            string? vendor,
            string? user,
            ITreasuryService service,
            CancellationToken ct) =>
        {
            var result = await service.ListVendorAccountsPayableAuthLegacyAsync(companyId ?? 0, startDate, endDate, status, folio, vendor, user, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result);
        }).WithName("ListVendorAccountsPayableAuthLegacy").RequireAuthorization();

        group.MapGet("/vendor-cxp/authorizations/{id:long}", async (
            long id,
            int? companyId,
            ITreasuryService service,
            CancellationToken ct) =>
        {
            var result = await service.GetVendorAccountsPayableAuthByIdLegacyAsync(companyId ?? 0, id, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound(result);
        }).WithName("GetVendorAccountsPayableAuthByIdLegacy").RequireAuthorization();

        group.MapPost("/vendor-cxp/authorizations", async (
            [FromBody] CreateVendorAccountsPayableAuthRequest request,
            int? companyId,
            IValidator<CreateVendorAccountsPayableAuthRequest> validator,
            ITreasuryService service,
            ClaimsPrincipal user,
            CancellationToken ct) =>
        {
            var valResult = await validator.ValidateAsync(request, ct);
            if (!valResult.IsValid)
                return Results.BadRequest(valResult.Errors);

            var username = user.Identity?.Name ?? "SYSTEM";
            var result = await service.CreateVendorAccountsPayableAuthLegacyAsync(companyId ?? 0, request, username, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/treasury/accounts/vendor-cxp/authorizations/{result.Value.Id}", result.Value) : Results.BadRequest(result);
        }).WithName("CreateVendorAccountsPayableAuthLegacy").RequireAuthorization();

        group.MapPost("/vendor-cxp/authorizations/{id:long}/authorize", async (
            long id,
            int? companyId,
            ITreasuryService service,
            ClaimsPrincipal user,
            CancellationToken ct) =>
        {
            var username = user.Identity?.Name ?? "ADMIN";
            var result = await service.AuthorizeVendorAccountsPayableLegacyAsync(companyId ?? 0, id, username, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result);
        }).WithName("AuthorizeVendorAccountsPayableLegacy").RequireAuthorization();

        group.MapPost("/vendor-cxp/authorizations/{id:long}/reject", async (
            long id,
            [FromBody] RejectVendorCxpRequest request,
            int? companyId,
            ITreasuryService service,
            ClaimsPrincipal user,
            CancellationToken ct) =>
        {
            var username = user.Identity?.Name ?? "ADMIN";
            var result = await service.RejectVendorAccountsPayableLegacyAsync(companyId ?? 0, id, request, username, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result);
        }).WithName("RejectVendorAccountsPayableLegacy").RequireAuthorization();

        group.MapGet("/vendor-cxp/authorizations/summary", async (
            int? companyId,
            ITreasuryService service,
            CancellationToken ct) =>
        {
            var result = await service.GetVendorAccountsPayableSummaryLegacyAsync(companyId ?? 0, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result);
        }).WithName("GetVendorAccountsPayableSummaryLegacy").RequireAuthorization();
    }
}
