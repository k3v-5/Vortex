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

namespace Vortex.Api.Endpoints.Operations;

public static partial class FreightOrdersEndpoints
{
    private static void MapWave01OrderReportsLegacyParity(RouteGroupBuilder group)
    {
        // L1114 brwReporteModificarImportePedidos.aspx
        group.MapGet("/legacy/order-amount-modifications-report", async (
            [FromQuery] DateTime? startDateUtc,
            [FromQuery] DateTime? endDateUtc,
            [FromQuery] int? orderId,
            [FromQuery] string? customerName,
            [FromQuery] string? bookingReference,
            [FromQuery] string? containerNumber,
            [FromQuery] string? origin,
            [FromQuery] string? destination,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IFreightOrderService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            var res = await service.QueryOrderAmountModificationReportLegacyAsync(cid, startDateUtc, endDateUtc, orderId, customerName, bookingReference, containerNumber, origin, destination, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("FreightOrders_OrderAmountModificationsReportWave01");

        group.MapPost("/legacy/order-amount-modifications-report/modify-amount", async (
            [FromBody] ModifyOrderBillingAmountLegacyRequest request,
            [FromQuery] int? companyId,
            [FromQuery] string? user,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            IValidator<ModifyOrderBillingAmountLegacyRequest> validator,
            ITenantContext tenantContext,
            IFreightOrderService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, request.CompanyId, tenantContext);
            var actor = EndpointTenantResolver.ResolveActor(user ?? request.PerformedBy, tenantContext);
            var normalized = request with { CompanyId = cid, PerformedBy = actor };
            var validationError = await EndpointTenantResolver.ValidateRequestAsync(validator, normalized, ct);
            if (validationError is not null) return validationError;
            var res = await service.ModifyOrderBillingAmountLegacyAsync(normalized, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("FreightOrders_ModifyOrderBillingAmountWave01");

        // L1129 brwReportePedidos.aspx
        group.MapGet("/legacy/operational-orders-report", async (
            [FromQuery] DateTime? startDateUtc,
            [FromQuery] DateTime? endDateUtc,
            [FromQuery] int? orderId,
            [FromQuery] string? customerName,
            [FromQuery] string? origin,
            [FromQuery] string? destination,
            [FromQuery] string? status,
            [FromQuery] string? unitCode,
            [FromQuery] string? trailerCode,
            [FromQuery] string? containerNumber,
            [FromQuery] string? bookingReference,
            [FromQuery] bool? isFullTrip,
            [FromQuery] bool? invoicedOnly,
            [FromQuery] bool? undispatchedOnly,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IFreightOrderService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            var res = await service.QueryFreightOrdersOperationalReportLegacyAsync(cid, startDateUtc, endDateUtc, orderId, customerName, origin, destination, status, unitCode, trailerCode, containerNumber, bookingReference, isFullTrip, invoicedOnly, undispatchedOnly, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("FreightOrders_OperationalOrdersReportWave01");

        group.MapPost("/legacy/operational-orders-report/delay-observation", async (
            [FromBody] SaveOrderDelayObservationLegacyRequest request,
            [FromQuery] int? companyId,
            [FromQuery] string? user,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            IValidator<SaveOrderDelayObservationLegacyRequest> validator,
            ITenantContext tenantContext,
            IFreightOrderService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, request.CompanyId, tenantContext);
            var actor = EndpointTenantResolver.ResolveActor(user ?? request.PerformedBy, tenantContext);
            var normalized = request with { CompanyId = cid, PerformedBy = actor };
            var validationError = await EndpointTenantResolver.ValidateRequestAsync(validator, normalized, ct);
            if (validationError is not null) return validationError;
            var res = await service.SaveOrderDelayObservationLegacyAsync(normalized, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("FreightOrders_SaveDelayObservationWave01");
    }
}
