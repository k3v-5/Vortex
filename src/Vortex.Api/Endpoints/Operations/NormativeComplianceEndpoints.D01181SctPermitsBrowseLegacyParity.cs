using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Interfaces;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Operations;

public static partial class NormativeComplianceEndpoints
{
    private static void MapD01181SctPermitsBrowseLegacyParity(RouteGroupBuilder normativeGroup)
    {
        normativeGroup.MapGet("/permits/legacy-browse", async (
            int? companyId,
            string? permitType,
            string? status,
            string? economicNumber,
            string? permitFolio,
            bool? onlyExpired,
            INormativeComplianceService service,
            ITenantContext ctx,
            CancellationToken ct) =>
        {
            int cid = companyId is > 0 ? companyId.Value : (ctx.CurrentCompanyId > 0 ? ctx.CurrentCompanyId : 1);
            var res = await service.GetSctPermitsLegacyBrowseAsync(
                cid, permitType, status, economicNumber, permitFolio, onlyExpired ?? false, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error, code = res.ErrorCode });
        }).WithName("NormativeCompliance_D01181SctPermitsBrowse").RequireAuthorization();
    }
}
