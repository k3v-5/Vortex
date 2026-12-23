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

public static partial class TripCashAdvancesEndpoints
{
    private static void MapD01192VendorAdvanceAuthorizationsLegacyParity(RouteGroupBuilder group)
    {
        // L1037 brwReporteAutorizacionAnticipoProveedor.aspx
        group.MapGet("/legacy/vendor-authorizations-report", async (
            [FromQuery] int? advanceId,
            [FromQuery] string? vendorFilter,
            [FromQuery] string? status,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            ITripCashAdvanceService service,
            CancellationToken ct) =>
        {
            var resolvedCompanyId = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            var res = await service.QueryVendorAdvanceAuthorizationsReportLegacyAsync(resolvedCompanyId, advanceId, vendorFilter, status, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("TripAdvances_VendorAuthorizationsReportD01192");

        group.MapPost("/legacy/vendor-authorizations-report/authorize", async (
            [FromBody] BatchAuthorizeVendorAdvancesLegacyRequest request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IValidator<BatchAuthorizeVendorAdvancesLegacyRequest> validator,
            ITripCashAdvanceService service,
            CancellationToken ct) =>
        {
            var normalized = request with
            {
                CompanyId = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, request.CompanyId, tenantContext),
                User = EndpointTenantResolver.ResolveActor(request.User, tenantContext)
            };
            var validationError = await EndpointTenantResolver.ValidateRequestAsync(validator, normalized, ct);
            if (validationError != null) return validationError;

            var res = await service.BatchAuthorizeVendorAdvancesLegacyAsync(normalized, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("TripAdvances_BatchAuthorizeVendorAdvancesD01192");
    }
}
