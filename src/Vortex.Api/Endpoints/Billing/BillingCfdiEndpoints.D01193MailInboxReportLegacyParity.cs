using System;
using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Api.Extensions;
using Vortex.Application.Interfaces;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Billing;

public static partial class BillingCfdiEndpoints
{
    private static void MapD01193MailInboxReportLegacyParity(RouteGroupBuilder group)
    {
        // L1040 brwReporteBandejaCorreo.aspx
        group.MapGet("/legacy/mail-inbox-report", async (
            [FromQuery] DateTime? startDateUtc,
            [FromQuery] DateTime? endDateUtc,
            [FromQuery] string? senderEmail,
            [FromQuery] string? recipientEmail,
            [FromQuery] string? subject,
            [FromQuery] string? body,
            [FromQuery] string? statusCode,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IBillingAndCfdiService service,
            CancellationToken ct) =>
        {
            var resolvedCompanyId = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            var res = await service.QueryMailInboxReportLegacyAsync(
                resolvedCompanyId,
                startDateUtc,
                endDateUtc,
                senderEmail,
                recipientEmail,
                subject,
                body,
                statusCode,
                ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("BillingCfdi_MailInboxReportD01193");

        group.MapPost("/legacy/mail-inbox-report/{emailId:int}/mark-read", async (
            int emailId,
            [FromQuery] string? user,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IBillingAndCfdiService service,
            CancellationToken ct) =>
        {
            var resolvedCompanyId = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            var actor = EndpointTenantResolver.ResolveActor(user, tenantContext);
            var res = await service.MarkMailInboxReportReadLegacyAsync(resolvedCompanyId, emailId, actor, ct);
            return res.IsSuccess ? Results.Ok(new { markedAsRead = res.Value }) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("BillingCfdi_MarkMailInboxReportReadD01193");

        group.MapPost("/legacy/mail-inbox-report/{emailId:int}/send-attachments", async (
            int emailId,
            [FromQuery] string? user,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IBillingAndCfdiService service,
            CancellationToken ct) =>
        {
            var resolvedCompanyId = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            var actor = EndpointTenantResolver.ResolveActor(user, tenantContext);
            var res = await service.SendMailInboxAttachmentsLegacyAsync(resolvedCompanyId, emailId, actor, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("BillingCfdi_SendMailInboxAttachmentsD01193");
    }
}
