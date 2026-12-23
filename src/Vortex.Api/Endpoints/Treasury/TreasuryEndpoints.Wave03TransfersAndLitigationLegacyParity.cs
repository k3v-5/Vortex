using System;
using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Api.Extensions;
using Vortex.Application.Features.Treasury.Services;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Treasury;

public static partial class TreasuryEndpoints
{
    private static void MapWave03TransfersAndLitigationLegacyParity(RouteGroupBuilder group)
    {
        group.MapGet("/legacy/account-transfers-report", async (
            [FromQuery] DateTime? startDateUtc,
            [FromQuery] DateTime? endDateUtc,
            [FromQuery] string? referenceSearch,
            [FromQuery] string? status,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            ITreasuryService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            var res = await service.QueryAccountTransfersReportWave03Async(cid, startDateUtc, endDateUtc, referenceSearch, status, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("Treasury_AccountTransfersReportWave03");

        group.MapPost("/legacy/account-transfers-report/{movementId:int}/cancel", async (
            int movementId,
            [FromQuery] int? companyId,
            [FromQuery] string? user,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            ITreasuryService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            var actor = EndpointTenantResolver.ResolveActor(user, tenantContext);
            var res = await service.CancelAccountTransferWave03Async(cid, movementId, actor, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("Treasury_CancelAccountTransferWave03");

        group.MapGet("/legacy/invoice-balances-litigation-report", async (
            [FromQuery] string? customerSearch,
            [FromQuery] string? folio,
            [FromQuery] bool? onlyPending,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            ITreasuryService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            var res = await service.QueryInvoiceLitigationBalancesWave03Async(cid, customerSearch, folio, onlyPending, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("Treasury_InvoiceBalancesLitigationReportWave03");
    }
}
