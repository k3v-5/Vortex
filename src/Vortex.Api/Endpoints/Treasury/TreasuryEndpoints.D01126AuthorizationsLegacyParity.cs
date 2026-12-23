using System.Threading;
using FluentValidation;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Dtos;
using Vortex.Application.Features.Treasury.Services;
using Vortex.Application.Tenancy;
using Vortex.Common.Results;

namespace Vortex.Api.Endpoints.Treasury;

public static partial class TreasuryEndpoints
{
    public static void MapD01126AuthorizationsLegacyParity(RouteGroupBuilder group)
    {
        // 5. Vendor Advance Authorization (brwAutorizaAnticipoProveedor.aspx)
        group.MapGet("/vendor-advances", async (
            [AsParameters] VendorAdvanceAuthorizationFilterDto filter,
            ITreasuryService service,
            ITenantContext tenant,
            CancellationToken ct) =>
        {
            var companyId = tenant.CurrentCompanyId != 0 ? tenant.CurrentCompanyId : 1;
            var result = await service.ListVendorAdvanceAuthorizationsLegacyAsync(companyId, filter, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result);
        })
        .WithName("Treasury_ListVendorAdvanceAuthorizationsLegacy")
        .RequireAuthorization();

        group.MapGet("/vendor-advances/{id:long}", async (
            long id,
            ITreasuryService service,
            ITenantContext tenant,
            CancellationToken ct) =>
        {
            var companyId = tenant.CurrentCompanyId != 0 ? tenant.CurrentCompanyId : 1;
            var result = await service.GetVendorAdvanceAuthorizationByIdLegacyAsync(id, companyId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound(result);
        })
        .WithName("Treasury_GetVendorAdvanceAuthorizationByIdLegacy")
        .RequireAuthorization();

        group.MapPost("/vendor-advances/{id:long}/authorize", async (
            long id,
            [FromBody] AuthorizeVendorAdvanceLegacyRequest request,
            IValidator<AuthorizeVendorAdvanceLegacyRequest> validator,
            ITreasuryService service,
            ITenantContext tenant,
            CancellationToken ct) =>
        {
            var validation = await validator.ValidateAsync(request, ct);
            if (!validation.IsValid)
            {
                return Results.BadRequest(Result<VendorAdvanceAuthorizationDto>.Failure(
                    string.Join("; ", validation.Errors.Select(e => e.ErrorMessage))));
            }

            var companyId = tenant.CurrentCompanyId != 0 ? tenant.CurrentCompanyId : 1;
            var result = await service.AuthorizeVendorAdvanceLegacyAsync(id, companyId, request, tenant.CurrentUser, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result);
        })
        .WithName("Treasury_AuthorizeVendorAdvanceLegacy")
        .RequireAuthorization();

        group.MapPost("/vendor-advances/{id:long}/reject", async (
            long id,
            [FromBody] RejectVendorAdvanceLegacyRequest request,
            IValidator<RejectVendorAdvanceLegacyRequest> validator,
            ITreasuryService service,
            ITenantContext tenant,
            CancellationToken ct) =>
        {
            var validation = await validator.ValidateAsync(request, ct);
            if (!validation.IsValid)
            {
                return Results.BadRequest(Result<VendorAdvanceAuthorizationDto>.Failure(
                    string.Join("; ", validation.Errors.Select(e => e.ErrorMessage))));
            }

            var companyId = tenant.CurrentCompanyId != 0 ? tenant.CurrentCompanyId : 1;
            var result = await service.RejectVendorAdvanceLegacyAsync(id, companyId, request, tenant.CurrentUser, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result);
        })
        .WithName("Treasury_RejectVendorAdvanceLegacy")
        .RequireAuthorization();

        // 6. Petty Cash Expense Authorization (brwAutorizaCajaChica.aspx)
        group.MapGet("/petty-cash-expenses", async (
            [AsParameters] PettyCashAuthorizationFilterDto filter,
            ITreasuryService service,
            ITenantContext tenant,
            CancellationToken ct) =>
        {
            var companyId = tenant.CurrentCompanyId != 0 ? tenant.CurrentCompanyId : 1;
            var result = await service.ListPettyCashAuthorizationsLegacyAsync(companyId, filter, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result);
        })
        .WithName("Treasury_ListPettyCashAuthorizationsLegacy")
        .RequireAuthorization();

        group.MapGet("/petty-cash-expenses/{id:long}", async (
            long id,
            ITreasuryService service,
            ITenantContext tenant,
            CancellationToken ct) =>
        {
            var companyId = tenant.CurrentCompanyId != 0 ? tenant.CurrentCompanyId : 1;
            var result = await service.GetPettyCashAuthorizationByIdLegacyAsync(id, companyId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound(result);
        })
        .WithName("Treasury_GetPettyCashAuthorizationByIdLegacy")
        .RequireAuthorization();

        group.MapPost("/petty-cash-expenses/{id:long}/process", async (
            long id,
            [FromBody] AuthorizePettyCashExpenseRequest request,
            IValidator<AuthorizePettyCashExpenseRequest> validator,
            ITreasuryService service,
            ITenantContext tenant,
            CancellationToken ct) =>
        {
            var validation = await validator.ValidateAsync(request, ct);
            if (!validation.IsValid)
            {
                return Results.BadRequest(Result<PettyCashAuthorizationDto>.Failure(
                    string.Join("; ", validation.Errors.Select(e => e.ErrorMessage))));
            }

            var companyId = tenant.CurrentCompanyId != 0 ? tenant.CurrentCompanyId : 1;
            var result = await service.ProcessPettyCashAuthorizationLegacyAsync(id, companyId, request, tenant.CurrentUser, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result);
        })
        .WithName("Treasury_ProcessPettyCashAuthorizationLegacy")
        .RequireAuthorization();
    }
}
