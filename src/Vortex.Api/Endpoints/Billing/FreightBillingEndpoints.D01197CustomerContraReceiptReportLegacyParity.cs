using System;
using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Api.Extensions;
using Vortex.Application.Features.FreightBilling.Interfaces;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Billing;

public static partial class FreightBillingEndpoints
{
    private static void MapD01197CustomerContraReceiptReportLegacyParity(RouteGroupBuilder group)
    {
        // L1069 brwReporteContraReciboCliente.aspx
        group.MapGet("/legacy/customer-contra-receipts/customers", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IFreightBillingService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            var res = await service.GetCustomerContraReceiptCustomerOptionsLegacyAsync(cid, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("FreightBilling_CustomerContraReceiptCustomersD01197");

        group.MapGet("/legacy/customer-contra-receipts-report", async (
            [FromQuery] int? contraReceiptId,
            [FromQuery] int? customerId,
            [FromQuery] DateTime? startDateUtc,
            [FromQuery] DateTime? endDateUtc,
            [FromQuery] decimal? totalContraReceipt,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IFreightBillingService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            var res = await service.QueryCustomerContraReceiptsReportLegacyAsync(
                cid,
                contraReceiptId,
                customerId,
                startDateUtc,
                endDateUtc,
                totalContraReceipt,
                ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("FreightBilling_CustomerContraReceiptsReportD01197");

        group.MapDelete("/legacy/customer-contra-receipts-report/{contraReceiptId:int}", async (
            int contraReceiptId,
            [FromQuery] string? user,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IFreightBillingService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            var actor = EndpointTenantResolver.ResolveActor(user, tenantContext);
            var res = await service.DeleteCustomerContraReceiptReportLegacyAsync(cid, contraReceiptId, actor, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("FreightBilling_DeleteCustomerContraReceiptReportD01197");
    }
}
