using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Dtos;
using Vortex.Application.Interfaces;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Commercial;

public static class CustomerAgreementsEndpoints
{
    public static IEndpointRouteBuilder MapCustomerAgreementsEndpoints(this IEndpointRouteBuilder app)
    {
        var customerAgreementsGroup = app.MapGroup("/api/v1/customer-agreements")
            .WithTags("Commercial Agreements, Dynamic Route Tariffs & B1 Settlements");

        customerAgreementsGroup.MapGet("/dashboard", async (ITenantContext tenantContext, ICustomerAgreementService service, CancellationToken ct) =>
        {
            var result = await service.GetDashboardSummaryAsync(ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("CustomerAgreements_GetDashboard");

        customerAgreementsGroup.MapGet("/", async (string? status, string? search, ITenantContext tenantContext, ICustomerAgreementService service, CancellationToken ct) =>
        {
            var result = await service.GetAgreementsAsync(status, search, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("CustomerAgreements_GetAgreements");

        customerAgreementsGroup.MapGet("/{id:int}", async (int id, ITenantContext tenantContext, ICustomerAgreementService service, CancellationToken ct) =>
        {
            var result = await service.GetAgreementByIdAsync(id, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound(result.Error);
        }).WithName("CustomerAgreements_GetAgreementById");

        customerAgreementsGroup.MapPost("/", async (CreateCustomerCommercialAgreementDto request, ITenantContext tenantContext, ICustomerAgreementService service, CancellationToken ct) =>
        {
            var result = await service.CreateAgreementAsync(request, tenantContext.CurrentUser, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/customer-agreements/{result.Value.Id}", result.Value) : Results.BadRequest(result.Error);
        }).WithName("CustomerAgreements_CreateAgreement");

        customerAgreementsGroup.MapPost("/authorize", async (AuthorizeCustomerCommercialAgreementDto request, ITenantContext tenantContext, ICustomerAgreementService service, CancellationToken ct) =>
        {
            var result = await service.AuthorizeAgreementAsync(request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("CustomerAgreements_AuthorizeAgreement");

        customerAgreementsGroup.MapGet("/tariffs", async (int? agreementId, ITenantContext tenantContext, ICustomerAgreementService service, CancellationToken ct) =>
        {
            var result = await service.GetRouteTariffsAsync(agreementId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("CustomerAgreements_GetRouteTariffs");

        customerAgreementsGroup.MapPost("/tariffs", async (CreateAgreementRouteTariffDto request, ITenantContext tenantContext, ICustomerAgreementService service, CancellationToken ct) =>
        {
            var result = await service.CreateRouteTariffAsync(request, tenantContext.CurrentUser, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/customer-agreements/tariffs/{result.Value.Id}", result.Value) : Results.BadRequest(result.Error);
        }).WithName("CustomerAgreements_CreateRouteTariff");

        customerAgreementsGroup.MapGet("/partners", async (string? status, ITenantContext tenantContext, ICustomerAgreementService service, CancellationToken ct) =>
        {
            var result = await service.GetPartnerCarrierAgreementsAsync(status, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("CustomerAgreements_GetPartners");

        customerAgreementsGroup.MapPost("/partners", async (CreatePartnerCarrierAgreementDto request, ITenantContext tenantContext, ICustomerAgreementService service, CancellationToken ct) =>
        {
            var result = await service.CreatePartnerCarrierAgreementAsync(request, tenantContext.CurrentUser, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/customer-agreements/partners/{result.Value.Id}", result.Value) : Results.BadRequest(result.Error);
        }).WithName("CustomerAgreements_CreatePartner");

        customerAgreementsGroup.MapGet("/differentials", async (int? agreementId, ITenantContext tenantContext, ICustomerAgreementService service, CancellationToken ct) =>
        {
            var result = await service.GetDifferentialRateTariffsAsync(agreementId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("CustomerAgreements_GetDifferentials");

        customerAgreementsGroup.MapPost("/differentials", async (CreateDifferentialRateTariffDto request, ITenantContext tenantContext, ICustomerAgreementService service, CancellationToken ct) =>
        {
            var result = await service.CreateDifferentialRateTariffAsync(request, tenantContext.CurrentUser, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/customer-agreements/differentials/{result.Value.Id}", result.Value) : Results.BadRequest(result.Error);
        }).WithName("CustomerAgreements_CreateDifferential");

        customerAgreementsGroup.MapGet("/settlements", async (string? status, ITenantContext tenantContext, ICustomerAgreementService service, CancellationToken ct) =>
        {
            var result = await service.GetB1SettlementsAsync(status, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("CustomerAgreements_GetSettlements");

        customerAgreementsGroup.MapPost("/settlements", async (CreateB1FreightSettlementDto request, ITenantContext tenantContext, ICustomerAgreementService service, CancellationToken ct) =>
        {
            var result = await service.CreateB1SettlementAsync(request, tenantContext.CurrentUser, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/customer-agreements/settlements/{result.Value.Id}", result.Value) : Results.BadRequest(result.Error);
        }).WithName("CustomerAgreements_CreateSettlement");

        customerAgreementsGroup.MapPost("/settlements/authorize", async (AuthorizeB1SettlementDto request, ITenantContext tenantContext, ICustomerAgreementService service, CancellationToken ct) =>
        {
            var result = await service.AuthorizeB1SettlementAsync(request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("CustomerAgreements_AuthorizeSettlement");

        customerAgreementsGroup.MapGet("/{id:int}/audit", async (int id, ITenantContext tenantContext, ICustomerAgreementService service, CancellationToken ct) =>
        {
            var result = await service.GetAgreementAuditLogAsync(id, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("CustomerAgreements_GetAuditLog");

        customerAgreementsGroup.MapGet("/ally-payment-configs/legacy", async (int? companyId, string? convenio, string? aliado, ICustomerAgreementService service, CancellationToken ct) =>
        {
            var result = await service.SearchAllyPaymentConfigsLegacyAsync(companyId, convenio, aliado, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("CustomerAgreements_SearchAllyPaymentConfigsLegacy");

        customerAgreementsGroup.MapPost("/ally-payment-configs/legacy-save", async (SaveAllyAgreementPaymentConfigLegacyRequest request, ICustomerAgreementService service, CancellationToken ct) =>
        {
            var result = await service.SaveAllyPaymentConfigLegacyAsync(request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("CustomerAgreements_SaveAllyPaymentConfigLegacy");

        customerAgreementsGroup.MapDelete("/ally-payment-configs/legacy/{id:int}", async (int id, int? companyId, string? user, ICustomerAgreementService service, CancellationToken ct) =>
        {
            var result = await service.DeleteAllyPaymentConfigLegacyAsync(id, companyId, user, ct);
            return result.IsSuccess ? Results.Ok(new { message = result.Value }) : Results.BadRequest(new { error = result.Error });
        }).WithName("CustomerAgreements_DeleteAllyPaymentConfigLegacy");

        CustomerAgreementsEndpointsCustomerDocumentsParity.MapCustomerDocumentsParity(customerAgreementsGroup);

        return app;
    }
}