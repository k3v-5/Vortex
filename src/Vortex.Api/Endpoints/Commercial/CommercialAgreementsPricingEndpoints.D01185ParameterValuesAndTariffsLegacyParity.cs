using System.Threading;
using FluentValidation;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Api.Extensions;
using Vortex.Application.Dtos;
using Vortex.Application.Features.CommercialAgreementsPricing.Services;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Commercial;

public static partial class CommercialAgreementsPricingEndpoints
{
    private static void MapD01185ParameterValuesAndTariffsLegacyParity(RouteGroupBuilder group)
    {
        group.MapGet("/legacy/pricing-parameter-values", async (
            [FromQuery] int? parameterId,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            ICommercialAgreementsPricingService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, companyIdHeader, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var res = await service.ListPricingSystemParameterValuesLegacyAsync(cid, parameterId, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res, false);
        }).RequireAuthorization().WithName("CommercialPricing_D01185ListParameterValues");

        group.MapGet("/legacy/pricing-parameter-values/{parameterId:int}/history", async (
            int parameterId,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            ICommercialAgreementsPricingService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, companyIdHeader, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var res = await service.GetPricingSystemParameterValueHistoryLegacyAsync(cid, parameterId, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res, false);
        }).RequireAuthorization().WithName("CommercialPricing_D01185GetParameterValueHistory");

        group.MapPost("/legacy/pricing-parameter-values", async (
            [FromBody] SavePricingSystemParameterValueLegacyRequest request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IValidator<SavePricingSystemParameterValueLegacyRequest> validator,
            ICommercialAgreementsPricingService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, companyIdHeader, request.CompanyId, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var actor = EndpointTenantResolver.ResolveActor(request.User, tenantContext);
            var normalized = request with { CompanyId = cid, User = actor };
            var validationError = await EndpointTenantResolver.ValidateRequestAsync(validator, normalized, ct);
            if (validationError != null) return validationError;
            var res = await service.SavePricingSystemParameterValueLegacyAsync(normalized, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("CommercialPricing_D01185SaveParameterValue");

        group.MapDelete("/legacy/pricing-parameter-values/{id:int}", async (
            int id,
            [FromQuery] string? user,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            ICommercialAgreementsPricingService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, companyIdHeader, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var actor = EndpointTenantResolver.ResolveActor(user, tenantContext);
            var res = await service.DeletePricingSystemParameterValueLegacyAsync(cid, id, actor, ct);
            return res.IsSuccess ? Results.Ok(new { message = res.Value }) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("CommercialPricing_D01185DeleteParameterValue");

        group.MapGet("/legacy/pricing-tariff-km/catalogs", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            ICommercialAgreementsPricingService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, companyIdHeader, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var res = await service.GetPricingTariffPerKmCatalogsLegacyAsync(cid, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res, false);
        }).RequireAuthorization().WithName("CommercialPricing_D01185GetTariffKmCatalogs");

        group.MapGet("/legacy/pricing-tariff-km", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            ICommercialAgreementsPricingService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, companyIdHeader, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var res = await service.ListPricingTariffsPerKmLegacyAsync(cid, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res, false);
        }).RequireAuthorization().WithName("CommercialPricing_D01185ListTariffKm");

        group.MapPost("/legacy/pricing-tariff-km", async (
            [FromBody] SavePricingTariffPerKmLegacyRequest request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IValidator<SavePricingTariffPerKmLegacyRequest> validator,
            ICommercialAgreementsPricingService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, companyIdHeader, request.CompanyId, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var actor = EndpointTenantResolver.ResolveActor(request.User, tenantContext);
            var normalized = request with { CompanyId = cid, User = actor };
            var validationError = await EndpointTenantResolver.ValidateRequestAsync(validator, normalized, ct);
            if (validationError != null) return validationError;
            var res = await service.SavePricingTariffPerKmLegacyAsync(normalized, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("CommercialPricing_D01185SaveTariffKm");

        group.MapDelete("/legacy/pricing-tariff-km/{id:int}", async (
            int id,
            [FromQuery] string? user,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            ICommercialAgreementsPricingService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, companyIdHeader, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var actor = EndpointTenantResolver.ResolveActor(user, tenantContext);
            var res = await service.DeletePricingTariffPerKmLegacyAsync(cid, id, actor, ct);
            return res.IsSuccess ? Results.Ok(new { message = res.Value }) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("CommercialPricing_D01185DeleteTariffKm");
    }
}
