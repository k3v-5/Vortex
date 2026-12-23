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

namespace Vortex.Api.Endpoints.Billing;

public static partial class BillingCfdiEndpoints
{
    private static void MapWave01DebitNotesReportLegacyParity(RouteGroupBuilder group)
    {
        // L1123 brwReporteNotasCargo.aspx
        group.MapGet("/legacy/debit-notes-report", async (
            [FromQuery] long? documentId,
            [FromQuery] string? customerNameOrRfc,
            [FromQuery] string? serie,
            [FromQuery] string? folio,
            [FromQuery] DateTime? startDateUtc,
            [FromQuery] DateTime? endDateUtc,
            [FromQuery] bool? includeMxn,
            [FromQuery] bool? includeUsd,
            [FromQuery] string? statusFilter,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IBillingAndCfdiService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            var res = await service.QueryDebitNotesReportLegacyAsync(
                cid,
                documentId,
                customerNameOrRfc,
                serie,
                folio,
                startDateUtc,
                endDateUtc,
                includeMxn ?? true,
                includeUsd ?? true,
                statusFilter,
                ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("BillingCfdi_DebitNotesReportWave01");

        group.MapPost("/legacy/debit-notes-report/recover-policy", async (
            [FromBody] RecoverCancelledDebitNotePolicyLegacyRequest request,
            [FromQuery] int? companyId,
            [FromQuery] string? user,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            IValidator<RecoverCancelledDebitNotePolicyLegacyRequest> validator,
            ITenantContext tenantContext,
            IBillingAndCfdiService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, request.CompanyId, tenantContext);
            var actor = EndpointTenantResolver.ResolveActor(user ?? request.PerformedBy, tenantContext);
            var normalized = request with { CompanyId = cid, PerformedBy = actor };
            var validationError = await EndpointTenantResolver.ValidateRequestAsync(validator, normalized, ct);
            if (validationError is not null) return validationError;
            var res = await service.RecoverCancelledDebitNotePolicyLegacyAsync(normalized, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("BillingCfdi_RecoverDebitNotePolicyWave01");
    }
}
