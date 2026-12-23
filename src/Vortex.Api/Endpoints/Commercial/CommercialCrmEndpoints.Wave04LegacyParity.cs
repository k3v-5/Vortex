using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Api.Extensions;
using Vortex.Application.Features.CommercialCrm.Services;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Commercial;

public static partial class CommercialCrmEndpoints
{
    private static void MapWave04CrmCatalogsEndpoints(RouteGroupBuilder group)
    {
        group.MapGet("/wave04/crm-catalogs", async (
            [FromQuery] string? catalogKey,
            [FromQuery] string? search,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            ICommercialCrmService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            var key = string.IsNullOrWhiteSpace(catalogKey) ? "COMPANY_TYPES" : catalogKey;
            var res = await service.GetCrmCatalogBrowserWave04Async(cid, key, search, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("CommercialCrm_Wave04CrmCatalogs");
    }
}
