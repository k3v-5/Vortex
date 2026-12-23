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

namespace Vortex.Api.Endpoints.Accounting;

public static partial class FixedAssetsDepreciationEndpoints
{
    private static void MapD01199UnitDepreciationReportLegacyParity(RouteGroupBuilder group)
    {
        // L1079 brwReporteDepreciacionUnidad.aspx
        group.MapGet("/legacy/unit-depreciation-report", async (
            [FromQuery] int? fiscalYear,
            [FromQuery] int? fiscalPeriodMonth,
            [FromQuery] string? policyStatus,
            [FromQuery] int? accountingPolicyId,
            [FromQuery] string? assetIdentifier,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IFixedAssetManagementService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            var res = await service.QueryUnitDepreciationReportLegacyAsync(
                cid,
                fiscalYear,
                fiscalPeriodMonth,
                policyStatus,
                accountingPolicyId,
                assetIdentifier,
                ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("FixedAssets_UnitDepreciationReportD01199");

        group.MapPost("/legacy/unit-depreciation-report/generate", async (
            [FromBody] GenerateUnitDepreciationPolicyLegacyRequest request,
            [FromQuery] int? companyId,
            [FromQuery] string? user,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            IValidator<GenerateUnitDepreciationPolicyLegacyRequest> validator,
            ITenantContext tenantContext,
            IFixedAssetManagementService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, request.CompanyId, tenantContext);
            var actor = EndpointTenantResolver.ResolveActor(user ?? request.PerformedBy, tenantContext);
            var normalized = request with { CompanyId = cid, PerformedBy = actor };
            var validationError = await EndpointTenantResolver.ValidateRequestAsync(validator, normalized, ct);
            if (validationError is not null) return validationError;
            var res = await service.GenerateUnitDepreciationPolicyLegacyAsync(normalized, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("FixedAssets_GenerateUnitDepreciationPolicyD01199");

        group.MapPost("/legacy/unit-depreciation-report/{ledgerRecordId:int}/cancel", async (
            int ledgerRecordId,
            [FromQuery] string? user,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IFixedAssetManagementService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            var actor = EndpointTenantResolver.ResolveActor(user, tenantContext);
            var res = await service.CancelUnitDepreciationPolicyLegacyAsync(cid, ledgerRecordId, actor, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("FixedAssets_CancelUnitDepreciationPolicyD01199");
    }
}
