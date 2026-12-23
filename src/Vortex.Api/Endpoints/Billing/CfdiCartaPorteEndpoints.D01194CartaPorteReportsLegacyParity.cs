using System;
using System.Threading;
using FluentValidation;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Api.Extensions;
using Vortex.Application.Dtos;
using Vortex.Application.Features.BillingCartaPorte.Services;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Billing;

public static partial class CfdiCartaPorteEndpoints
{
    private static void MapD01194CartaPorteReportsLegacyParity(RouteGroupBuilder group)
    {
        // L1049 brwReporteCartaPorteFacturaCanceladaSinTimbrar.aspx
        group.MapGet("/legacy/cancelled-pending-report", async (
            [FromQuery] string? clientName,
            [FromQuery] DateTime? startDateUtc,
            [FromQuery] DateTime? endDateUtc,
            [FromQuery] string? sortMode,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            ICfdiCartaPorteService service,
            CancellationToken ct) =>
        {
            var resolvedCompanyId = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            var res = await service.QueryCancelledPendingCartaPorteLegacyAsync(resolvedCompanyId, clientName, startDateUtc, endDateUtc, sortMode, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("CfdiCartaPorte_CancelledPendingReportD01194");

        group.MapPost("/legacy/{cartaPorteId:int}/release-from-invoice", async (
            int cartaPorteId,
            [FromQuery] string? user,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            ICfdiCartaPorteService service,
            CancellationToken ct) =>
        {
            var resolvedCompanyId = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            var actor = EndpointTenantResolver.ResolveActor(user, tenantContext);
            var res = await service.ReleaseCartaPorteFromInvoiceLegacyAsync(resolvedCompanyId, cartaPorteId, actor, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("CfdiCartaPorte_ReleaseFromInvoiceD01194");

        // L1050 brwReporteCartaPorteTrasladoCanceladaSinTimbrar.aspx
        group.MapGet("/legacy/orders-without-carta-porte", async (
            [FromQuery] bool? rebillingMode,
            [FromQuery] int? orderId,
            [FromQuery] string? assignmentFolio,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            ICfdiCartaPorteService service,
            CancellationToken ct) =>
        {
            var resolvedCompanyId = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            var res = await service.QueryOrdersWithoutCartaPorteLegacyAsync(resolvedCompanyId, rebillingMode ?? false, orderId, assignmentFolio, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("CfdiCartaPorte_OrdersWithoutCartaPorteD01194");

        group.MapPost("/legacy/orders/generate-carta-porte", async (
            [FromBody] GenerateCartaPorteForOrderLegacyRequest request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IValidator<GenerateCartaPorteForOrderLegacyRequest> validator,
            ICfdiCartaPorteService service,
            CancellationToken ct) =>
        {
            var normalized = request with
            {
                CompanyId = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, request.CompanyId, tenantContext),
                User = EndpointTenantResolver.ResolveActor(request.User, tenantContext)
            };
            var validationError = await EndpointTenantResolver.ValidateRequestAsync(validator, normalized, ct);
            if (validationError != null) return validationError;

            var res = await service.GenerateCartaPorteForOrderLegacyAsync(normalized, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("CfdiCartaPorte_GenerateForOrderD01194");

        // L1051 BrwReporteCartasPorte.aspx
        group.MapGet("/legacy/consolidated-report", async (
            [FromQuery] DateTime? startDateUtc,
            [FromQuery] DateTime? endDateUtc,
            [FromQuery] string? cartaPorteFolio,
            [FromQuery] string? clientName,
            [FromQuery] string? economicNumber,
            [FromQuery] string? operatorName,
            [FromQuery] string? status,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            ICfdiCartaPorteService service,
            CancellationToken ct) =>
        {
            var resolvedCompanyId = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            var res = await service.QueryConsolidatedCartaPorteReportLegacyAsync(
                resolvedCompanyId,
                startDateUtc,
                endDateUtc,
                cartaPorteFolio,
                clientName,
                economicNumber,
                operatorName,
                status,
                ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("CfdiCartaPorte_ConsolidatedReportD01194");
    }
}
