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
    private static void MapD01151SalesAgreementsAndTariffsLegacyParity(RouteGroupBuilder group)
    {
        // L788: brwconvenioventa.aspx
        group.MapGet("/sales-agreements-browse", async (
            string? status,
            bool? showAll,
            string? agreementCode,
            string? clientName,
            string? businessUnit,
            string? originName,
            string? destinationName,
            int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            ICommercialAgreementsPricingService service,
            CancellationToken ct) =>
        {
            var resolvedCompanyId = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            var result = await service.BrowseCommercialSalesAgreementsLegacyAsync(
                resolvedCompanyId, status, showAll ?? false, agreementCode, clientName, businessUnit, originName, destinationName, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : EndpointTenantResolver.MapFailure(result);
        }).RequireAuthorization().WithName("BrowseCommercialSalesAgreementsD01151");

        group.MapPost("/sales-agreements-browse", async (
            SaveCommercialSalesAgreementBrowseLegacyRequest request,
            int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IValidator<SaveCommercialSalesAgreementBrowseLegacyRequest> validator,
            ICommercialAgreementsPricingService service,
            CancellationToken ct) =>
        {
            var normalized = request with
            {
                CompanyId = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, request.CompanyId, tenantContext),
                User = EndpointTenantResolver.ResolveActor(request.User, tenantContext)
            };
            var validationError = await EndpointTenantResolver.ValidateRequestAsync(validator, normalized, ct);
            if (validationError != null) return validationError;

            var result = await service.SaveCommercialSalesAgreementBrowseLegacyAsync(normalized, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : EndpointTenantResolver.MapFailure(result);
        }).RequireAuthorization().WithName("SaveCommercialSalesAgreementBrowseD01151");

        group.MapPost("/sales-agreements-browse/{agreementId:int}/clone", async (
            int agreementId,
            string? user,
            int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            ICommercialAgreementsPricingService service,
            CancellationToken ct) =>
        {
            var resolvedCompanyId = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            var actor = EndpointTenantResolver.ResolveActor(user, tenantContext);
            var result = await service.CloneCommercialSalesAgreementBrowseLegacyAsync(resolvedCompanyId, agreementId, actor, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : EndpointTenantResolver.MapFailure(result);
        }).RequireAuthorization().WithName("CloneCommercialSalesAgreementBrowseD01151");

        group.MapPost("/sales-agreements-browse/delete", async (
            DeleteCommercialSalesAgreementBrowseLegacyRequest request,
            int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IValidator<DeleteCommercialSalesAgreementBrowseLegacyRequest> validator,
            ICommercialAgreementsPricingService service,
            CancellationToken ct) =>
        {
            var normalized = request with
            {
                CompanyId = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, request.CompanyId, tenantContext),
                User = EndpointTenantResolver.ResolveActor(request.User, tenantContext)
            };
            var validationError = await EndpointTenantResolver.ValidateRequestAsync(validator, normalized, ct);
            if (validationError != null) return validationError;

            var result = await service.DeleteCommercialSalesAgreementBrowseLegacyAsync(normalized, ct);
            return result.IsSuccess ? Results.Ok(new { deleted = result.Value }) : EndpointTenantResolver.MapFailure(result);
        }).RequireAuthorization().WithName("DeleteCommercialSalesAgreementBrowseD01151");

        // L789: brwconvenioventavehiculos.aspx
        group.MapGet("/vehicle-route-tariffs", async (
            string? clientName,
            string? vehicleCategory,
            string? corridorName,
            bool? onlyActive,
            int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            ICommercialAgreementsPricingService service,
            CancellationToken ct) =>
        {
            var resolvedCompanyId = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            var result = await service.ListVehicleRouteTariffsLegacyAsync(resolvedCompanyId, clientName, vehicleCategory, corridorName, onlyActive, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : EndpointTenantResolver.MapFailure(result);
        }).RequireAuthorization().WithName("ListVehicleRouteTariffsD01151");

        group.MapPost("/vehicle-route-tariffs", async (
            UpsertVehicleRouteTariffConfigLegacyRequest request,
            int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IValidator<UpsertVehicleRouteTariffConfigLegacyRequest> validator,
            ICommercialAgreementsPricingService service,
            CancellationToken ct) =>
        {
            var normalized = request with
            {
                CompanyId = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, request.CompanyId, tenantContext),
                User = EndpointTenantResolver.ResolveActor(request.User, tenantContext)
            };
            var validationError = await EndpointTenantResolver.ValidateRequestAsync(validator, normalized, ct);
            if (validationError != null) return validationError;

            var result = await service.UpsertVehicleRouteTariffLegacyAsync(normalized, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : EndpointTenantResolver.MapFailure(result);
        }).RequireAuthorization().WithName("UpsertVehicleRouteTariffD01151");

        group.MapPost("/vehicle-route-tariffs/bulk-update", async (
            BulkUpdateVehicleRouteTariffLegacyRequest request,
            int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IValidator<BulkUpdateVehicleRouteTariffLegacyRequest> validator,
            ICommercialAgreementsPricingService service,
            CancellationToken ct) =>
        {
            var normalized = request with
            {
                CompanyId = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, request.CompanyId, tenantContext),
                User = EndpointTenantResolver.ResolveActor(request.User, tenantContext)
            };
            var validationError = await EndpointTenantResolver.ValidateRequestAsync(validator, normalized, ct);
            if (validationError != null) return validationError;

            var result = await service.BulkUpdateVehicleRouteTariffsLegacyAsync(normalized, ct);
            return result.IsSuccess ? Results.Ok(new { updatedCount = result.Value }) : EndpointTenantResolver.MapFailure(result);
        }).RequireAuthorization().WithName("BulkUpdateVehicleRouteTariffsD01151");
    }
}
