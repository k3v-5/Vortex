using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Dtos;
using Vortex.Application.Features.BillingAndSat.Services;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Billing;

public static partial class BillingSatEndpoints
{
    private static void MapVendorCreditNotesLegacyParity(RouteGroupBuilder billingSatGroup)
    {
        billingSatGroup.MapGet("/credit-notes/automatic-concept", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IBillingAndSatPaymentService service,
            CancellationToken ct) =>
        {
            var cid = ResolveRequiredCompanyId(companyId, companyIdHeader, tenantContext);
            var result = await service.GetCreditNoteAutomaticConceptLegacyAsync(cid, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("BillingSat_GetCreditNoteAutomaticConceptLegacy");

        billingSatGroup.MapGet("/vendor-credit-notes/legacy", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IBillingAndSatPaymentService service,
            CancellationToken ct) =>
        {
            var cid = ResolveRequiredCompanyId(companyId, companyIdHeader, tenantContext);
            var result = await service.ListVendorCreditNotesLegacyAsync(cid, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("BillingSat_ListVendorCreditNotesLegacy");

        billingSatGroup.MapGet("/vendor-credit-notes/legacy/{id:int}", async (
            int id,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IBillingAndSatPaymentService service,
            CancellationToken ct) =>
        {
            var cid = ResolveRequiredCompanyId(companyId, companyIdHeader, tenantContext);
            var result = await service.GetVendorCreditNoteByIdLegacyAsync(cid, id, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound(new { error = result.Error });
        }).WithName("BillingSat_GetVendorCreditNoteByIdLegacy");

        billingSatGroup.MapPost("/vendor-credit-notes/legacy", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            [FromBody] SaveVendorCreditNoteLegacyRequest request,
            IBillingAndSatPaymentService service,
            CancellationToken ct) =>
        {
            var effectiveRequest = request.CompanyId > 0
                ? request
                : request with { CompanyId = ResolveRequiredCompanyId(companyId, companyIdHeader, tenantContext) };
            var result = await service.SaveVendorCreditNoteLegacyAsync(effectiveRequest, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error, errorCode = result.ErrorCode });
        }).WithName("BillingSat_SaveVendorCreditNoteLegacy");

        billingSatGroup.MapDelete("/vendor-credit-notes/legacy/{id:int}", async (
            int id,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromQuery] string? user,
            ITenantContext tenantContext,
            IBillingAndSatPaymentService service,
            CancellationToken ct) =>
        {
            var cid = ResolveRequiredCompanyId(companyId, companyIdHeader, tenantContext);
            var result = await service.DeleteVendorCreditNoteLegacyAsync(cid, id, user, ct);
            return result.IsSuccess ? Results.Ok(new { message = result.Value }) : Results.BadRequest(new { error = result.Error });
        }).WithName("BillingSat_DeleteVendorCreditNoteLegacy");
    }
}
