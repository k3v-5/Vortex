using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Api.Extensions;
using Vortex.Application.Dtos;
using Vortex.Application.Interfaces;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Operations;

public static partial class FreightOrdersEndpoints
{
    private static void MapWave18FreightOrdersOtherEndpoints(RouteGroupBuilder group)
    {
        group.MapPost("/wave18/attachments-manage", async (
            [FromBody] FreightOrderAttachmentManageWave18Request request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IFreightOrderService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, request.CompanyId, tenantContext);
            var res = await service.ManageFreightOrderAttachmentWave18Async(request with { CompanyId = cid }, ct);
            return res.IsSuccess ? Results.Ok(new { attachmentId = res.Value }) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("FreightOrders_Wave18AttachmentsManage");
    }
}
