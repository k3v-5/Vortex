using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Features.BeneficiaryMaster.Dtos;
using Vortex.Application.Features.BeneficiaryMaster.Services;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Procurement;

public static partial class BeneficiaryMasterEndpoints
{
    private static void MapContactMailPreferencesParity(RouteGroupBuilder beneficiaryMasterGroup)
    {
        beneficiaryMasterGroup.MapGet("/{beneficiaryId:int}/mail-preferences", async (
            int beneficiaryId,
            [FromQuery] int? companyId,
            ITenantContext tenantContext,
            IBeneficiaryMasterService service,
            CancellationToken ct) =>
        {
            var cid = companyId is > 0 ? companyId.Value : tenantContext.CurrentCompanyId;
            var result = await service.GetBeneficiaryMailPreferencesLegacyAsync(cid, beneficiaryId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound(new { error = result.Error });
        }).WithName("BeneficiaryMaster_GetMailPreferencesLegacy");

        beneficiaryMasterGroup.MapPut("/{beneficiaryId:int}/mail-preferences", async (
            int beneficiaryId,
            [FromBody] SaveBeneficiaryMailPreferencesLegacyRequest request,
            [FromQuery] int? companyId,
            ITenantContext tenantContext,
            IBeneficiaryMasterService service,
            CancellationToken ct) =>
        {
            var cid = request.CompanyId > 0 ? request.CompanyId : (companyId is > 0 ? companyId.Value : tenantContext.CurrentCompanyId);
            var result = await service.SaveBeneficiaryMailPreferencesLegacyAsync(
                request with { CompanyId = cid, BeneficiaryId = beneficiaryId }, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("BeneficiaryMaster_SaveMailPreferencesLegacy");
    }
}
