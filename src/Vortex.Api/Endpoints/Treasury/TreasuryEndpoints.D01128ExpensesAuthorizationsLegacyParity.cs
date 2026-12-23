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
    public static void MapD01128ExpensesAuthorizationsLegacyParity(RouteGroupBuilder group)
    {
        // L652: brwAutorizaGasto.aspx
        group.MapPost("/trip-complementary-expenses/search", async (
            [FromBody] TripComplementaryExpenseAuthorizationSearchRequest request,
            int? companyId,
            ITreasuryService service,
            CancellationToken ct) =>
        {
            var req = request with { CompanyId = request.CompanyId > 0 ? request.CompanyId : (companyId ?? 1) };
            var result = await service.SearchTripComplementaryExpensesLegacyAsync(req, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result);
        }).WithName("SearchTripComplementaryExpensesLegacy").RequireAuthorization();

        group.MapPost("/trip-complementary-expenses/authorize", async (
            [FromBody] AuthorizeTripComplementaryExpenseRequest request,
            int? companyId,
            IValidator<AuthorizeTripComplementaryExpenseRequest> validator,
            ITreasuryService service,
            ClaimsPrincipal user,
            CancellationToken ct) =>
        {
            var validation = await validator.ValidateAsync(request, ct);
            if (!validation.IsValid)
            {
                return Results.ValidationProblem(validation.ToDictionary());
            }

            var req = request with { CompanyId = request.CompanyId > 0 ? request.CompanyId : (companyId ?? 1) };
            var username = user.Identity?.Name ?? "SYSTEM";
            var result = await service.AuthorizeTripComplementaryExpenseLegacyAsync(req, username, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result);
        }).WithName("AuthorizeTripComplementaryExpenseLegacy").RequireAuthorization();

        // L654: brwAutorizaGastoViaticos.aspx
        group.MapPost("/per-diem-viaticos/search", async (
            [FromBody] PerDiemViaticosAuthorizationSearchRequest request,
            int? companyId,
            ITreasuryService service,
            CancellationToken ct) =>
        {
            var req = request with { CompanyId = request.CompanyId > 0 ? request.CompanyId : (companyId ?? 1) };
            var result = await service.SearchPerDiemViaticosLegacyAsync(req, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result);
        }).WithName("SearchPerDiemViaticosLegacy").RequireAuthorization();

        group.MapPost("/per-diem-viaticos/authorize", async (
            [FromBody] AuthorizePerDiemViaticosRequest request,
            int? companyId,
            IValidator<AuthorizePerDiemViaticosRequest> validator,
            ITreasuryService service,
            ClaimsPrincipal user,
            CancellationToken ct) =>
        {
            var validation = await validator.ValidateAsync(request, ct);
            if (!validation.IsValid)
            {
                return Results.ValidationProblem(validation.ToDictionary());
            }

            var req = request with { CompanyId = request.CompanyId > 0 ? request.CompanyId : (companyId ?? 1) };
            var username = user.Identity?.Name ?? "SYSTEM";
            var result = await service.AuthorizePerDiemViaticosLegacyAsync(req, username, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result);
        }).WithName("AuthorizePerDiemViaticosLegacy").RequireAuthorization();
    }
}
