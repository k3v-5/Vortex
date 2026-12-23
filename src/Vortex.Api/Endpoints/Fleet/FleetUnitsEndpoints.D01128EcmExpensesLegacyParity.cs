using System.Security.Claims;
using System.Threading;
using FluentValidation;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Dtos;
using Vortex.Application.Features.FleetMaster.Services;

namespace Vortex.Api.Endpoints.Fleet;

public static partial class FleetUnitsEndpoints
{
    public static void MapD01128EcmExpensesLegacyParity(RouteGroupBuilder group)
    {
        // L653: brwAutorizaGastoDescargaECM.aspx
        group.MapPost("/ecm-download-expenses/search", async (
            [FromBody] EcmDownloadExpenseAuthorizationSearchRequest request,
            int? companyId,
            IFleetMasterService service,
            CancellationToken ct) =>
        {
            var req = request with { CompanyId = request.CompanyId > 0 ? request.CompanyId : (companyId ?? 1) };
            var result = await service.SearchEcmDownloadExpensesLegacyAsync(req, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result);
        }).WithName("SearchEcmDownloadExpensesLegacy").RequireAuthorization();

        group.MapPost("/ecm-download-expenses/authorize", async (
            [FromBody] AuthorizeEcmDownloadExpenseRequest request,
            int? companyId,
            IValidator<AuthorizeEcmDownloadExpenseRequest> validator,
            IFleetMasterService service,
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
            var result = await service.AuthorizeEcmDownloadExpenseLegacyAsync(req, username, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result);
        }).WithName("AuthorizeEcmDownloadExpenseLegacy").RequireAuthorization();
    }
}
