using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Api.Extensions;
using Vortex.Application.Dtos;
using Vortex.Application.Features.CommercialAgreementsPricing.Services;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Commercial;

public static partial class CommercialAgreementsPricingEndpoints
{
    private static void MapWave16CommercialOtherEndpoints(RouteGroupBuilder group)
    {
        group.MapPost("/wave16/agreement-schedule-docs", async (
            [FromBody] CustomerAgreementDocFlagWave16Request request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            ICommercialAgreementsPricingService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            var res = await service.ManageAgreementScheduleOrDocsWave16Async(cid, request, tenantContext.CurrentUser ?? "system", ct);
            return res.IsSuccess ? Results.Ok(new { message = res.Value }) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("Commercial_Wave16AgreementScheduleDocs");
    }
}
