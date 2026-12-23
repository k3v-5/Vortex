using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Dtos;
using Vortex.Application.Features.CommercialAgreementsPricing.Services;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Commercial;

public static partial class CommercialAgreementsPricingEndpoints
{
    internal static void MapModifyConvenioLegacyParityEndpoints(RouteGroupBuilder group)
    {
        group.MapPost("/legacy/modify-convenio-amount", async (
            [FromBody] ModifyConvenioAmountRequest request,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromQuery] int? companyId,
            ICommercialAgreementsPricingService service,
            ITenantContext tenantContext,
            CancellationToken ct) =>
        {
            var cid = companyId ?? companyIdHeader ?? tenantContext.CurrentCompanyId;
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });

            var user = request.User ?? tenantContext.CurrentUser;
            var result = await service.ModifyConvenioAmountLegacyAsync(cid, request, user, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("CommercialAgreementsPricing_ModifyConvenioAmountLegacy");
    }
}
