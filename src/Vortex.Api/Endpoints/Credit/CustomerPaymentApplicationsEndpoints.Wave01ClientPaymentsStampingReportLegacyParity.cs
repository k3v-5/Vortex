using System;
using System.Threading;
using FluentValidation;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Api.Extensions;
using Vortex.Application.Dtos;
using Vortex.Application.Services;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Credit;

public static partial class CustomerPaymentApplicationsEndpoints
{
    public static RouteGroupBuilder MapWave01ClientPaymentsStampingReportLegacyParity(this RouteGroupBuilder group)
    {
        // L1127 brwReportePagosCliente.aspx
        group.MapGet("/legacy/client-payments-stamping-report", async (
            [FromQuery] DateTime? startDateUtc,
            [FromQuery] DateTime? endDateUtc,
            [FromQuery] string? status,
            [FromQuery] string? customerName,
            [FromQuery] string? reference,
            [FromQuery] string? fiscalUuid,
            [FromQuery] int? depositId,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            ICustomerPaymentApplicationService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            var res = await service.QueryClientPaymentsStampingReportLegacyAsync(cid, startDateUtc, endDateUtc, status, customerName, reference, fiscalUuid, depositId, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("CustomerPayment_ClientPaymentsStampingReportWave01");

        group.MapPost("/legacy/client-payments-stamping-report/batch-action", async (
            [FromBody] BatchClientPaymentRepActionLegacyRequest request,
            [FromQuery] int? companyId,
            [FromQuery] string? user,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            IValidator<BatchClientPaymentRepActionLegacyRequest> validator,
            ITenantContext tenantContext,
            ICustomerPaymentApplicationService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, request.CompanyId, tenantContext);
            var actor = EndpointTenantResolver.ResolveActor(user ?? request.PerformedBy, tenantContext);
            var normalized = request with { CompanyId = cid, PerformedBy = actor };
            var validationError = await EndpointTenantResolver.ValidateRequestAsync(validator, normalized, ct);
            if (validationError is not null) return validationError;
            var res = await service.ExecuteBatchClientPaymentRepActionLegacyAsync(normalized, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("CustomerPayment_ClientPaymentsStampingBatchActionWave01");

        return group;
    }
}
