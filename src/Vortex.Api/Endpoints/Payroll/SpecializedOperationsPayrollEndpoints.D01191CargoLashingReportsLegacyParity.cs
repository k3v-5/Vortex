using System;
using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Api.Extensions;
using Vortex.Application.Dtos;
using Vortex.Application.Interfaces;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Payroll;

public static partial class SpecializedOperationsPayrollEndpoints
{
    private static void MapD01191CargoLashingReportsLegacyParity(RouteGroupBuilder group)
    {
        group.MapGet("/legacy/amarradores-grouped-receipts", async (
            int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            DateTime? startDateUtc,
            DateTime? endDateUtc,
            string? mode,
            string? workerSearch,
            ITenantContext tenantContext,
            ISpecializedOperationsPayrollService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            var res = await service.QueryCargoLashingGroupedReceiptsLegacyAsync(cid, startDateUtc, endDateUtc, mode, workerSearch, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("SpecializedOps_D01191AmarradoresGroupedReceiptsLegacy");

        group.MapPost("/legacy/amarradores-grouped-receipts/stamp", async (
            [FromBody] BatchCargoLashingReceiptIdsLegacyRequest request,
            int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            ISpecializedOperationsPayrollService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, request.CompanyId, tenantContext);
            var req = request with
            {
                CompanyId = cid,
                User = string.IsNullOrWhiteSpace(request.User) ? tenantContext.CurrentUser : request.User
            };
            var res = await service.StampAndGroupCargoLashingReceiptsLegacyAsync(req, ct);
            return res.IsSuccess ? Results.Ok(new { stampedCount = res.Value }) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("SpecializedOps_D01191StampAmarradoresLegacy");

        group.MapPost("/legacy/amarradores-grouped-receipts/mail-status", async (
            [FromBody] UpdateCargoLashingMailStatusLegacyRequest request,
            int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            ISpecializedOperationsPayrollService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, request.CompanyId, tenantContext);
            var res = await service.RecordCargoLashingMailStatusLegacyAsync(request with { CompanyId = cid }, ct);
            return res.IsSuccess ? Results.Ok(new { status = res.Value }) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("SpecializedOps_D01191MailStatusAmarradoresLegacy");

        group.MapGet("/legacy/amarradores-grouped-summary", async (
            int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            DateTime? startDateUtc,
            DateTime? endDateUtc,
            ITenantContext tenantContext,
            ISpecializedOperationsPayrollService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            var res = await service.QueryCargoLashingGroupedPayrollSummaryLegacyAsync(cid, startDateUtc, endDateUtc, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("SpecializedOps_D01191AmarradoresSummaryLegacy");
    }
}
