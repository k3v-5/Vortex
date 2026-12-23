using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Dtos;
using Vortex.Application.Interfaces;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Treasury;

public static partial class DirectDepositReimbursementsEndpoints
{
    public static RouteGroupBuilder MapAdditionalViaticosParity(this RouteGroupBuilder group)
    {
        group.MapPost("/legacy/additional-viaticos", async (
            [FromBody] SaveAdditionalViaticoDepositLegacyRequest request,
            [FromHeader(Name = "X-Company-Id")] int? companyId,
            ITenantContext tenantContext,
            IDirectDepositReimbursementService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId ?? (request.CompanyId > 0 ? request.CompanyId : null), tenantContext);
            var user = !string.IsNullOrWhiteSpace(request.User) ? request.User : tenantContext.CurrentUser;
            var res = await service.SaveAdditionalViaticoDepositLegacyAsync(request, cid, user, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("DirectDeposits_SaveAdditionalViaticoLegacy");

        group.MapDelete("/legacy/additional-viaticos/{id:int}", async (
            int id,
            [FromQuery] string? user,
            [FromHeader(Name = "X-Company-Id")] int? companyId,
            ITenantContext tenantContext,
            IDirectDepositReimbursementService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, tenantContext);
            var res = await service.CancelAdditionalViaticoDepositLegacyAsync(id, cid, user ?? tenantContext.CurrentUser, ct);
            return res.IsSuccess ? Results.Ok(new { message = res.Value }) : Results.BadRequest(new { error = res.Error });
        }).WithName("DirectDeposits_CancelAdditionalViaticoLegacy");

        group.MapGet("/legacy/additional-viaticos/by-trip/{tripAssignmentId:int}", async (
            int tripAssignmentId,
            [FromHeader(Name = "X-Company-Id")] int? companyId,
            ITenantContext tenantContext,
            IDirectDepositReimbursementService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, tenantContext);
            var res = await service.GetAdditionalViaticosByTripAssignmentAsync(tripAssignmentId, cid, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("DirectDeposits_GetAdditionalViaticosByTrip");

        return group;
    }
}
