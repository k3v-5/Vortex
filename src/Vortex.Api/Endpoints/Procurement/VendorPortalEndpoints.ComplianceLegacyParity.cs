using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Dtos;
using Vortex.Application.Interfaces;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Procurement;

public static partial class VendorPortalEndpoints
{
    private static void MapComplianceLegacyParity(RouteGroupBuilder vendorPortalGroup)
    {
        vendorPortalGroup.MapPost("/compliance-documents/legacy", async (
            [FromBody] LegacyVendorComplianceDocumentSaveRequest request,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IVendorPortalService service,
            CancellationToken ct) =>
        {
            var cid = request.CompanyId > 0 ? request.CompanyId : ResolveCompanyId(null, tenantContext);
            var adjustedRequest = request with { CompanyId = cid };
            var result = await service.SaveLegacyComplianceDocumentAsync(adjustedRequest, ct);
            return result.IsSuccess
                ? Results.Ok(result.Value)
                : Results.BadRequest(new { error = result.Error });
        }).WithName("VendorPortal_SaveLegacyComplianceDocument");

        vendorPortalGroup.MapDelete("/compliance-documents/legacy/{id:int}", async (
            int id,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromQuery] string? user,
            ITenantContext tenantContext,
            IVendorPortalService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, tenantContext);
            var result = await service.DeleteLegacyComplianceDocumentAsync(cid, id, user ?? "LEGACY_USER", ct);
            return result.IsSuccess
                ? Results.Ok(new { success = true, message = result.Value })
                : Results.BadRequest(new { error = result.Error });
        }).WithName("VendorPortal_DeleteLegacyComplianceDocument");

        vendorPortalGroup.MapGet("/compliance-documents/legacy/{id:int}", async (
            int id,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IVendorPortalService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, tenantContext);
            var result = await service.GetLegacyComplianceDocumentByIdAsync(cid, id, ct);
            return result.IsSuccess
                ? Results.Ok(result.Value)
                : Results.BadRequest(new { error = result.Error });
        }).WithName("VendorPortal_GetLegacyComplianceDocumentById");
    }
}
