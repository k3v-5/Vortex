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
    public static void MapD01128PurchaseOrdersLegacyParity(RouteGroupBuilder group)
    {
        // L655: brwAutorizaOrdendeCompra.aspx
        group.MapPost("/purchase-orders/authorizations/search", async (
            [FromBody] ProcurementPurchaseOrderAuthorizationSearchRequest request,
            int? companyId,
            ICorporateGovernanceService service,
            CancellationToken ct) =>
        {
            var req = request with { CompanyId = request.CompanyId > 0 ? request.CompanyId : (companyId ?? 1) };
            var result = await service.SearchProcurementPurchaseOrdersLegacyAsync(req, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result);
        }).WithName("SearchProcurementPurchaseOrdersLegacy").RequireAuthorization();

        group.MapPost("/purchase-orders/authorizations/authorize", async (
            [FromBody] AuthorizeProcurementPurchaseOrderRequest request,
            int? companyId,
            IValidator<AuthorizeProcurementPurchaseOrderRequest> validator,
            ICorporateGovernanceService service,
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
            var result = await service.AuthorizeProcurementPurchaseOrderLegacyAsync(req, username, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result);
        }).WithName("AuthorizeProcurementPurchaseOrderLegacy").RequireAuthorization();
    }
}
