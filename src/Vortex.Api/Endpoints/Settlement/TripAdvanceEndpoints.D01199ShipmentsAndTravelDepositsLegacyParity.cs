using System;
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

namespace Vortex.Api.Endpoints.Settlement;

public static partial class TripAdvanceEndpoints
{
    private static void MapD01199ShipmentsAndTravelDepositsLegacyParity(RouteGroupBuilder group)
    {
        // L1077 brwReporteDeEnvios.aspx
        group.MapGet("/legacy/dispatch-shipments-report", async (
            [FromQuery] DateTime? startDateUtc,
            [FromQuery] DateTime? endDateUtc,
            [FromQuery] int? advanceId,
            [FromQuery] string? unitNumber,
            [FromQuery] string? operatorName,
            [FromQuery] decimal? minAmount,
            [FromQuery] string? bitacoraFolio,
            [FromQuery] string? statusFilter,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            ITripAdvanceService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            var res = await service.QueryDispatchShipmentsReportLegacyAsync(
                cid,
                startDateUtc,
                endDateUtc,
                advanceId,
                unitNumber,
                operatorName,
                minAmount,
                bitacoraFolio,
                statusFilter,
                ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("TripAdvance_DispatchShipmentsReportD01199");

        group.MapPost("/legacy/dispatch-shipments-report/change-date", async (
            [FromBody] ChangeDispatchShipmentDateLegacyRequest request,
            [FromQuery] int? companyId,
            [FromQuery] string? user,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            IValidator<ChangeDispatchShipmentDateLegacyRequest> validator,
            ITenantContext tenantContext,
            ITripAdvanceService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, request.CompanyId, tenantContext);
            var actor = EndpointTenantResolver.ResolveActor(user ?? request.PerformedBy, tenantContext);
            var normalized = request with { CompanyId = cid, PerformedBy = actor };
            var validationError = await EndpointTenantResolver.ValidateRequestAsync(validator, normalized, ct);
            if (validationError is not null) return validationError;
            var res = await service.ChangeDispatchShipmentDateLegacyAsync(normalized, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("TripAdvance_ChangeDispatchShipmentDateD01199");

        // L1078 brwreportedepositosviaticos.aspx
        group.MapGet("/legacy/travel-expense-deposits-report", async (
            [FromQuery] DateTime? startDateUtc,
            [FromQuery] DateTime? endDateUtc,
            [FromQuery] string? operatorName,
            [FromQuery] string? unitNumber,
            [FromQuery] string? bankDepositReference,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            ITripAdvanceService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            var res = await service.QueryTravelExpenseDepositsReportLegacyAsync(
                cid,
                startDateUtc,
                endDateUtc,
                operatorName,
                unitNumber,
                bankDepositReference,
                ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("TripAdvance_TravelExpenseDepositsReportD01199");
    }
}
