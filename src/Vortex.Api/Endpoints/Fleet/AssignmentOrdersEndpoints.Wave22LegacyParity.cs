using System.Threading;
using FluentValidation;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Api.Extensions;
using Vortex.Application.Dtos;
using Vortex.Application.Features.AssignmentOrders.Services;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Fleet;

public static partial class AssignmentOrdersEndpoints
{
    private static void MapWave22AssignmentOrdersOtherEndpoints(RouteGroupBuilder group)
    {
        group.MapPost("/wave22/empty-trip-and-toll-categories", async (
            [FromBody] EmptyTripTollYieldCategoryWave22Request request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IValidator<EmptyTripTollYieldCategoryWave22Request> validator,
            IAssignmentOrderService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, request.CompanyId, tenantContext);
            var normalized = request with { CompanyId = cid };
            if (await EndpointTenantResolver.ValidateRequestAsync(validator, normalized, ct) is { } validationError)
                return validationError;

            var res = await service.SaveEmptyTripOrTollCategoryWave22Async(normalized, ct);
            return res.IsSuccess ? Results.Ok(new { message = res.Value }) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("AssignmentOrders_Wave22EmptyTripAndTollCategories");
    }
}
