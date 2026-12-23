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

namespace Vortex.Api.Endpoints.Analytics;

public static partial class ExecutiveBiEndpoints
{
    private static void MapD01152CustodyCrmDashboardAndSatDownloadLegacyParity(RouteGroupBuilder group)
    {
        // L794: brwcustodiassatelitales.aspx
        group.MapGet("/satellite-custodies", async (
            string? status,
            string? unitNumber,
            string? custodianCompany,
            int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IExecutiveBiService service,
            CancellationToken ct) =>
        {
            var resolvedCompanyId = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            var result = await service.ListSatelliteCustodiesLegacyAsync(resolvedCompanyId, status, unitNumber, custodianCompany, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : EndpointTenantResolver.MapFailure(result);
        }).RequireAuthorization().WithName("ListSatelliteCustodiesD01152");

        group.MapPost("/satellite-custodies", async (
            UpsertSatellitePatrimonialCustodyLegacyRequest request,
            int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IValidator<UpsertSatellitePatrimonialCustodyLegacyRequest> validator,
            IExecutiveBiService service,
            CancellationToken ct) =>
        {
            var normalized = request with
            {
                CompanyId = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, request.CompanyId, tenantContext),
                User = EndpointTenantResolver.ResolveActor(request.User, tenantContext)
            };
            var validationError = await EndpointTenantResolver.ValidateRequestAsync(validator, normalized, ct);
            if (validationError != null) return validationError;

            var result = await service.UpsertSatelliteCustodyLegacyAsync(normalized, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : EndpointTenantResolver.MapFailure(result);
        }).RequireAuthorization().WithName("UpsertSatelliteCustodyD01152");

        // L796: brwdashboardcrm.aspx
        group.MapGet("/crm-dashboard", async (
            int? year,
            int? month,
            int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IExecutiveBiService service,
            CancellationToken ct) =>
        {
            var resolvedCompanyId = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            var now = DateTime.UtcNow;
            var result = await service.GetCrmExecutiveDashboardLegacyAsync(resolvedCompanyId, year ?? now.Year, month ?? now.Month, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : EndpointTenantResolver.MapFailure(result);
        }).RequireAuthorization().WithName("GetCrmExecutiveDashboardD01152");

        group.MapPost("/crm-dashboard/goals", async (
            SaveCrmExecutiveDashboardGoalLegacyRequest request,
            int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IValidator<SaveCrmExecutiveDashboardGoalLegacyRequest> validator,
            IExecutiveBiService service,
            CancellationToken ct) =>
        {
            var normalized = request with
            {
                CompanyId = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, request.CompanyId, tenantContext),
                User = EndpointTenantResolver.ResolveActor(request.User, tenantContext)
            };
            var validationError = await EndpointTenantResolver.ValidateRequestAsync(validator, normalized, ct);
            if (validationError != null) return validationError;

            var result = await service.SaveCrmExecutiveDashboardGoalLegacyAsync(normalized, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : EndpointTenantResolver.MapFailure(result);
        }).RequireAuthorization().WithName("SaveCrmExecutiveDashboardGoalD01152");

        // L799: brwdescargamasiva_solicitudessat.aspx
        group.MapGet("/sat-bulk-downloads", async (
            string? taxpayerRfc,
            string? status,
            int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IExecutiveBiService service,
            CancellationToken ct) =>
        {
            var resolvedCompanyId = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            var result = await service.ListSatBulkDownloadRequestsLegacyAsync(resolvedCompanyId, taxpayerRfc, status, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : EndpointTenantResolver.MapFailure(result);
        }).RequireAuthorization().WithName("ListSatBulkDownloadRequestsD01152");

        group.MapPost("/sat-bulk-downloads", async (
            SubmitSatBulkDownloadLegacyRequest request,
            int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IValidator<SubmitSatBulkDownloadLegacyRequest> validator,
            IExecutiveBiService service,
            CancellationToken ct) =>
        {
            var normalized = request with
            {
                CompanyId = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, request.CompanyId, tenantContext),
                User = EndpointTenantResolver.ResolveActor(request.User, tenantContext)
            };
            var validationError = await EndpointTenantResolver.ValidateRequestAsync(validator, normalized, ct);
            if (validationError != null) return validationError;

            var result = await service.SubmitSatBulkDownloadLegacyAsync(normalized, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : EndpointTenantResolver.MapFailure(result);
        }).RequireAuthorization().WithName("SubmitSatBulkDownloadD01152");

        group.MapPost("/sat-bulk-downloads/complete", async (
            CompleteSatBulkDownloadLegacyRequest request,
            int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IValidator<CompleteSatBulkDownloadLegacyRequest> validator,
            IExecutiveBiService service,
            CancellationToken ct) =>
        {
            var normalized = request with
            {
                CompanyId = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, request.CompanyId, tenantContext),
                User = EndpointTenantResolver.ResolveActor(request.User, tenantContext)
            };
            var validationError = await EndpointTenantResolver.ValidateRequestAsync(validator, normalized, ct);
            if (validationError != null) return validationError;

            var result = await service.CompleteSatBulkDownloadLegacyAsync(normalized, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : EndpointTenantResolver.MapFailure(result);
        }).RequireAuthorization().WithName("CompleteSatBulkDownloadD01152");
    }
}
