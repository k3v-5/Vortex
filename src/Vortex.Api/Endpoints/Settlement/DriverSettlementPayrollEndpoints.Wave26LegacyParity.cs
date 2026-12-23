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
    private static void MapWave26DriverSettlementOtherEndpoints(RouteGroupBuilder group)
    {
        group.MapPost("/wave26/settlements-fuel-bonus-trips", async (
            [FromBody] DriverSettlementFuelBonusTripWave26Request request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IValidator<DriverSettlementFuelBonusTripWave26Request> validator,
            IDriverSettlementPayrollService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, request.CompanyId, tenantContext);
            var normalized = request with { CompanyId = cid };
            if (await EndpointTenantResolver.ValidateRequestAsync(validator, normalized, ct) is { } validationError)
                return validationError;

            var res = await service.SaveSettlementOrFuelBonusWave26Async(normalized, ct);
            return res.IsSuccess
                ? Results.Ok(new { recordId = res.Value!.RecordId, message = res.Value.Message })
                : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("DriverSettlement_Wave26SettlementsFuelBonusTrips");
    }
}
