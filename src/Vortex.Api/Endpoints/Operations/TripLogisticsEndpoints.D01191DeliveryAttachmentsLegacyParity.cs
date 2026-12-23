using System;
using System.Threading;
using FluentValidation;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Api.Extensions;
using Vortex.Application.Dtos;
using Vortex.Application.Features.TripLogistics.Services;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Operations;

public static partial class TripLogisticsEndpoints
{
    private static void MapD01191DeliveryAttachmentsLegacyParity(RouteGroupBuilder tripLogisticsGroup)
    {
        tripLogisticsGroup.MapGet("/legacy/delivery-attachments-report", async (
            int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            string? folio,
            string? unitSearch,
            string? operatorSearch,
            bool? hasDocuments,
            bool? releasedOnly,
            DateTime? startDateUtc,
            DateTime? endDateUtc,
            ITenantContext tenantContext,
            ITripLogisticsService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            var res = await service.QueryDeliveryAttachmentsReportLegacyAsync(
                cid, folio, unitSearch, operatorSearch, hasDocuments, releasedOnly, startDateUtc, endDateUtc, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("TripLogistics_D01191DeliveryAttachmentsReportLegacy");

        tripLogisticsGroup.MapPost("/legacy/delivery-attachments-report/liberation", async (
            [FromBody] SaveTripLiberationCheckLegacyRequest request,
            int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IValidator<SaveTripLiberationCheckLegacyRequest> validator,
            ITripLogisticsService service,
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

            var res = await service.SaveTripLiberationCheckLegacyAsync(req, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("TripLogistics_D01191SaveLiberationLegacy");

        tripLogisticsGroup.MapPost("/legacy/delivery-attachments-report/batch-liberate", async (
            [FromBody] BatchLiberateTripsLegacyRequest request,
            int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            ITripLogisticsService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, request.CompanyId, tenantContext);
            var req = request with
            {
                CompanyId = cid,
                User = string.IsNullOrWhiteSpace(request.User) ? tenantContext.CurrentUser : request.User
            };
            var res = await service.BatchLiberateTripsLegacyAsync(req, ct);
            return res.IsSuccess ? Results.Ok(new { message = res.Value }) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("TripLogistics_D01191BatchLiberateLegacy");
    }
}
