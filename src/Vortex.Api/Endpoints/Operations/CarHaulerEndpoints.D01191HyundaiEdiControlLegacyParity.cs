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

namespace Vortex.Api.Endpoints.Operations;

public static partial class CarHaulerEndpoints
{
    private static void MapD01191HyundaiEdiControlLegacyParity(RouteGroupBuilder carHaulerGroup)
    {
        carHaulerGroup.MapGet("/legacy/edi-control-report", async (
            int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            string? vin,
            int? assignmentId,
            string? driverSearch,
            string? unitSearch,
            ITenantContext tenantContext,
            ICarHaulerService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            var res = await service.QueryHyundaiEdiControlLegacyAsync(cid, vin, assignmentId, driverSearch, unitSearch, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("CarHauler_D01191EdiControlReportLegacy");

        carHaulerGroup.MapPost("/legacy/edi-control-report/mark-reported", async (
            [FromBody] BatchMarkHyundaiEdiReportedLegacyRequest request,
            int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IValidator<BatchMarkHyundaiEdiReportedLegacyRequest> validator,
            ICarHaulerService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, request.CompanyId, tenantContext);
            var req = request with
            {
                CompanyId = cid,
                User = string.IsNullOrWhiteSpace(request.User) ? tenantContext.CurrentUser : request.User
            };
            var val = await validator.ValidateAsync(req, ct);
            if (!val.IsValid)
                return Results.ValidationProblem(val.ToDictionary());

            var res = await service.BatchMarkHyundaiEdiReportedLegacyAsync(req, ct);
            return res.IsSuccess ? Results.Ok(new { reportedCount = res.Value }) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("CarHauler_D01191MarkEdiReportedLegacy");
    }
}
