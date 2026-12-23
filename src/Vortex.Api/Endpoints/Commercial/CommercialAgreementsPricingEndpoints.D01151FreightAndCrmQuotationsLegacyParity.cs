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
    private static void MapD01151FreightAndCrmQuotationsLegacyParity(RouteGroupBuilder group)
    {
        // L790: brwCotizador.aspx
        group.MapGet("/freight-cost-quotations/{quotationId:int}", async (
            int quotationId,
            int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            ICommercialAgreementsPricingService service,
            CancellationToken ct) =>
        {
            var resolvedCompanyId = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            var result = await service.GetFreightCostQuotationByIdLegacyAsync(resolvedCompanyId, quotationId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : EndpointTenantResolver.MapFailure(result);
        }).RequireAuthorization().WithName("GetFreightCostQuotationByIdD01151");

        group.MapPost("/freight-cost-quotations", async (
            SaveFreightCostQuotationLegacyRequest request,
            int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IValidator<SaveFreightCostQuotationLegacyRequest> validator,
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

            var result = await service.SaveFreightCostQuotationLegacyAsync(normalized, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : EndpointTenantResolver.MapFailure(result);
        }).RequireAuthorization().WithName("SaveFreightCostQuotationD01151");

        group.MapDelete("/freight-cost-quotations/{quotationId:int}", async (
            int quotationId,
            string? user,
            int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            ICommercialAgreementsPricingService service,
            CancellationToken ct) =>
        {
            var resolvedCompanyId = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            var actor = EndpointTenantResolver.ResolveActor(user, tenantContext);
            var result = await service.DeleteFreightCostQuotationLegacyAsync(resolvedCompanyId, quotationId, actor, ct);
            return result.IsSuccess ? Results.Ok(new { deleted = result.Value }) : EndpointTenantResolver.MapFailure(result);
        }).RequireAuthorization().WithName("DeleteFreightCostQuotationD01151");

        group.MapPost("/freight-cost-quotations/segments", async (
            AddFreightCostQuotationSegmentLegacyRequest request,
            int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IValidator<AddFreightCostQuotationSegmentLegacyRequest> validator,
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

            var result = await service.AddFreightCostQuotationSegmentLegacyAsync(normalized, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : EndpointTenantResolver.MapFailure(result);
        }).RequireAuthorization().WithName("AddFreightCostQuotationSegmentD01151");

        group.MapDelete("/freight-cost-quotations/segments/{segmentId:int}", async (
            int segmentId,
            string? user,
            int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            ICommercialAgreementsPricingService service,
            CancellationToken ct) =>
        {
            var resolvedCompanyId = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            var actor = EndpointTenantResolver.ResolveActor(user, tenantContext);
            var result = await service.DeleteFreightCostQuotationSegmentLegacyAsync(resolvedCompanyId, segmentId, actor, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : EndpointTenantResolver.MapFailure(result);
        }).RequireAuthorization().WithName("DeleteFreightCostQuotationSegmentD01151");

        // L791: brwcotizadorcrm.aspx
        group.MapGet("/crm-quotations", async (
            string? clientFilter,
            string? rfcFilter,
            int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            ICommercialAgreementsPricingService service,
            CancellationToken ct) =>
        {
            var resolvedCompanyId = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            var result = await service.ListCrmSalesQuotationsLegacyAsync(resolvedCompanyId, clientFilter, rfcFilter, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : EndpointTenantResolver.MapFailure(result);
        }).RequireAuthorization().WithName("ListCrmSalesQuotationsD01151");

        group.MapGet("/crm-quotations/{quotationId:int}", async (
            int quotationId,
            int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            ICommercialAgreementsPricingService service,
            CancellationToken ct) =>
        {
            var resolvedCompanyId = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            var result = await service.GetCrmSalesQuotationByIdLegacyAsync(resolvedCompanyId, quotationId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : EndpointTenantResolver.MapFailure(result);
        }).RequireAuthorization().WithName("GetCrmSalesQuotationByIdD01151");

        group.MapPost("/crm-quotations", async (
            SaveCrmSalesQuotationLegacyRequest request,
            int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IValidator<SaveCrmSalesQuotationLegacyRequest> validator,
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

            var result = await service.SaveCrmSalesQuotationLegacyAsync(normalized, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : EndpointTenantResolver.MapFailure(result);
        }).RequireAuthorization().WithName("SaveCrmSalesQuotationD01151");

        group.MapDelete("/crm-quotations/{quotationId:int}", async (
            int quotationId,
            string? user,
            int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            ICommercialAgreementsPricingService service,
            CancellationToken ct) =>
        {
            var resolvedCompanyId = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            var actor = EndpointTenantResolver.ResolveActor(user, tenantContext);
            var result = await service.DeleteCrmSalesQuotationLegacyAsync(resolvedCompanyId, quotationId, actor, ct);
            return result.IsSuccess ? Results.Ok(new { deleted = result.Value }) : EndpointTenantResolver.MapFailure(result);
        }).RequireAuthorization().WithName("DeleteCrmSalesQuotationD01151");

        group.MapPost("/crm-quotations/lines", async (
            AddCrmSalesQuotationLineLegacyRequest request,
            int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IValidator<AddCrmSalesQuotationLineLegacyRequest> validator,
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

            var result = await service.AddCrmSalesQuotationLineLegacyAsync(normalized, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : EndpointTenantResolver.MapFailure(result);
        }).RequireAuthorization().WithName("AddCrmSalesQuotationLineD01151");

        group.MapDelete("/crm-quotations/lines/{lineId:int}", async (
            int lineId,
            string? user,
            int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            ICommercialAgreementsPricingService service,
            CancellationToken ct) =>
        {
            var resolvedCompanyId = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            var actor = EndpointTenantResolver.ResolveActor(user, tenantContext);
            var result = await service.DeleteCrmSalesQuotationLineLegacyAsync(resolvedCompanyId, lineId, actor, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : EndpointTenantResolver.MapFailure(result);
        }).RequireAuthorization().WithName("DeleteCrmSalesQuotationLineD01151");
    }
}
