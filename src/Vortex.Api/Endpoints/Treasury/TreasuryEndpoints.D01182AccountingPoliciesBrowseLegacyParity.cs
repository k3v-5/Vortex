using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Features.Treasury.Services;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Treasury;

public static partial class TreasuryEndpoints
{
    private static void MapD01182AccountingPoliciesBrowseLegacyParity(RouteGroupBuilder treasuryAccountsGroup)
    {
        treasuryAccountsGroup.MapGet("/accounting-policies-browse", async (
            int? companyId,
            int? fiscalYear,
            int? periodNumber,
            string? voucherType,
            string? status,
            string? sourceModule,
            bool? onlyUnbalanced,
            string? search,
            ITreasuryService service,
            ITenantContext ctx,
            CancellationToken ct) =>
        {
            int cid = companyId is > 0 ? companyId.Value : (ctx.CurrentCompanyId > 0 ? ctx.CurrentCompanyId : 1);
            var res = await service.QueryAccountingPoliciesBrowseLegacyAsync(
                cid, fiscalYear, periodNumber, voucherType, status, sourceModule, onlyUnbalanced ?? false, search, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error, code = res.ErrorCode });
        }).WithName("Treasury_D01182QueryAccountingPoliciesBrowse").RequireAuthorization();
    }
}
