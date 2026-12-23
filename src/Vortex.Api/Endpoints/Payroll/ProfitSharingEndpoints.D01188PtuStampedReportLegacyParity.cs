using System;
using System.Threading;
using FluentValidation;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Api.Extensions;
using Vortex.Application.Dtos;
using Vortex.Application.Features.ProfitSharing.Services;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Payroll;

public static partial class ProfitSharingEndpoints
{
    private static void MapD01188PtuStampedReportLegacyParity(RouteGroupBuilder profitSharingGroup)
    {
        profitSharingGroup.MapGet("/legacy/stamped-report", async (
            int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            int? receiptId,
            string? employeeSearch,
            DateTime? startDateUtc,
            DateTime? endDateUtc,
            int? folio,
            string? series,
            string? stampType,
            string? bankReference,
            ITenantContext tenantContext,
            IProfitSharingService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            var res = await service.QueryPtuStampedReportLegacyAsync(
                cid, receiptId, employeeSearch, startDateUtc, endDateUtc, folio, series, stampType, bankReference, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("ProfitSharing_D01188StampedReportLegacy");

        profitSharingGroup.MapPost("/legacy/stamped-report/error", async (
            [FromBody] RecordPtuStampErrorLegacyRequest request,
            int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IValidator<RecordPtuStampErrorLegacyRequest> validator,
            IProfitSharingService service,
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

            var res = await service.RecordPtuStampErrorLegacyAsync(req, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("ProfitSharing_D01188RecordStampErrorLegacy");

        profitSharingGroup.MapPost("/legacy/stamped-report/batch-action", async (
            [FromBody] BatchPtuReceiptActionLegacyRequest request,
            int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IValidator<BatchPtuReceiptActionLegacyRequest> validator,
            IProfitSharingService service,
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

            var res = await service.ExecutePtuBatchActionLegacyAsync(req, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("ProfitSharing_D01188BatchActionLegacy");
    }
}
