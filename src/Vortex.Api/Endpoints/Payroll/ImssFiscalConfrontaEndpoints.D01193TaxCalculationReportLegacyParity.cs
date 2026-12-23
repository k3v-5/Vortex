using System.Threading;
using FluentValidation;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Api.Extensions;
using Vortex.Application.Dtos;
using Vortex.Application.Features.FiscalAudit.Services;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Payroll;

public static partial class ImssFiscalConfrontaEndpoints
{
    private static void MapD01193TaxCalculationReportLegacyParity(RouteGroupBuilder group)
    {
        // L1045 brwReporteCalculo2021.aspx
        group.MapGet("/legacy/operator-annual-tax-calculations", async (
            [FromQuery] int? fiscalYear,
            [FromQuery] string? operatorSearch,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IImssFiscalConfrontaService service,
            CancellationToken ct) =>
        {
            var resolvedCompanyId = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            var res = await service.QueryOperatorAnnualTaxCalculationReportLegacyAsync(resolvedCompanyId, fiscalYear, operatorSearch, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("FiscalConfronta_OperatorAnnualTaxCalculationsD01193");

        group.MapPost("/legacy/operator-annual-tax-calculations/save", async (
            [FromBody] SaveOperatorAnnualTaxCalculationsLegacyRequest request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IValidator<SaveOperatorAnnualTaxCalculationsLegacyRequest> validator,
            IImssFiscalConfrontaService service,
            CancellationToken ct) =>
        {
            var normalized = request with
            {
                CompanyId = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, request.CompanyId, tenantContext),
                User = EndpointTenantResolver.ResolveActor(request.User, tenantContext)
            };
            var validationError = await EndpointTenantResolver.ValidateRequestAsync(validator, normalized, ct);
            if (validationError != null) return validationError;

            var res = await service.SaveOperatorAnnualTaxCalculationsLegacyAsync(normalized, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("FiscalConfronta_SaveOperatorAnnualTaxCalculationsD01193");
    }
}
