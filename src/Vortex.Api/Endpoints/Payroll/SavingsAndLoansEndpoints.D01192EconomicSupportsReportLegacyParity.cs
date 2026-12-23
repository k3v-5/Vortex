using System;
using System.Threading;
using FluentValidation;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Api.Extensions;
using Vortex.Application.Dtos;
using Vortex.Application.Features.SavingsAndLoans.Services;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Payroll;

public static partial class SavingsAndLoansEndpoints
{
    private static void MapD01192EconomicSupportsReportLegacyParity(RouteGroupBuilder group)
    {
        // L1036 brwReporteApoyos.aspx
        group.MapGet("/legacy/economic-supports-report", async (
            [FromQuery] DateTime? startDateUtc,
            [FromQuery] DateTime? endDateUtc,
            [FromQuery] bool? onlyWithRecoveredAmount,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            ISavingsAndLoansService service,
            CancellationToken ct) =>
        {
            var resolvedCompanyId = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            var res = await service.QueryEconomicSupportsReportLegacyAsync(
                resolvedCompanyId,
                startDateUtc,
                endDateUtc,
                onlyWithRecoveredAmount ?? false,
                ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("SavingsAndLoans_EconomicSupportsReportD01192");

        group.MapPost("/legacy/economic-supports-report/generate-direct-deposits", async (
            [FromBody] GenerateEconomicSupportDirectDepositsLegacyRequest request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IValidator<GenerateEconomicSupportDirectDepositsLegacyRequest> validator,
            ISavingsAndLoansService service,
            CancellationToken ct) =>
        {
            var normalized = request with
            {
                CompanyId = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, request.CompanyId, tenantContext),
                User = EndpointTenantResolver.ResolveActor(request.User, tenantContext)
            };
            var validationError = await EndpointTenantResolver.ValidateRequestAsync(validator, normalized, ct);
            if (validationError != null) return validationError;

            var res = await service.GenerateEconomicSupportDirectDepositsLegacyAsync(normalized, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("SavingsAndLoans_GenerateEconomicSupportDirectDepositsD01192");
    }
}
