using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Features.CommercialAgreementsPricing.Dtos;
using Vortex.Application.Features.CommercialAgreementsPricing.Services;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Commercial;

public static partial class CommercialAgreementsPricingEndpoints
{
    private static void MapCommercialAgreementB1ParityEndpoints(RouteGroupBuilder group)
    {
        group.MapGet("/agreements/b1/{id:int}", async (
            int id,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            ICommercialAgreementsPricingService service,
            CancellationToken ct) =>
        {
            var cid = ResolveB1Cid(companyId, companyIdHeader, tenantContext);
            var result = await service.GetCommercialAgreementB1ByIdLegacyAsync(cid, id, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound(new { error = result.Error });
        }).WithName("CommercialAgreementsPricing_GetAgreementB1ById");

        group.MapPost("/agreements/b1", async (
            [FromBody] SaveCommercialAgreementB1LegacyRequest request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            ICommercialAgreementsPricingService service,
            CancellationToken ct) =>
        {
            var cid = ResolveB1Cid(request.CompanyId ?? companyId, companyIdHeader, tenantContext);
            var result = await service.SaveCommercialAgreementB1LegacyAsync(cid, request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("CommercialAgreementsPricing_SaveAgreementB1");

        group.MapPost("/agreements/b1/{id:int}/clone", async (
            int id,
            [FromBody] CloneCommercialAgreementB1Request request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            ICommercialAgreementsPricingService service,
            CancellationToken ct) =>
        {
            var cid = ResolveB1Cid(companyId, companyIdHeader, tenantContext);
            var result = await service.CloneCommercialAgreementB1LegacyAsync(cid, request with { SourceAgreementId = id }, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("CommercialAgreementsPricing_CloneAgreementB1");

        group.MapPost("/agreements/b1/{id:int}/recalculate-diesel", async (
            int id,
            [FromBody] RecalculateAgreementDieselB1Request request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            ICommercialAgreementsPricingService service,
            CancellationToken ct) =>
        {
            var cid = ResolveB1Cid(request.CompanyId ?? companyId, companyIdHeader, tenantContext);
            var result = await service.RecalculateDieselB1LegacyAsync(cid, request with { AgreementId = id }, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("CommercialAgreementsPricing_RecalculateDieselB1");

        group.MapDelete("/agreements/b1/{id:int}", async (
            int id,
            [FromQuery] string comment,
            [FromQuery] string? user,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            ICommercialAgreementsPricingService service,
            CancellationToken ct) =>
        {
            var cid = ResolveB1Cid(companyId, companyIdHeader, tenantContext);
            var actor = !string.IsNullOrWhiteSpace(user) ? user : ResolveUser(user, tenantContext);
            var result = await service.DeleteCommercialAgreementB1LegacyAsync(cid, new DeleteCommercialAgreementB1Request(id, comment, actor, cid), ct);
            return result.IsSuccess ? Results.Ok(new { message = result.Value }) : Results.BadRequest(new { error = result.Error });
        }).WithName("CommercialAgreementsPricing_DeleteAgreementB1");
    }

    private static int ResolveB1Cid(int? companyId, int? companyIdHeader, ITenantContext tenantContext) =>
        companyId is > 0 ? companyId.Value
        : (companyIdHeader is > 0 ? companyIdHeader.Value
        : (tenantContext.CurrentCompanyId > 0 ? tenantContext.CurrentCompanyId : 0));
}
