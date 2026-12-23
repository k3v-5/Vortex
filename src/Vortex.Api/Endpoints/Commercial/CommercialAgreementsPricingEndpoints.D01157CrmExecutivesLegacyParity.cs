using System.Linq;
using System.Threading;
using FluentValidation;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Dtos;
using Vortex.Application.Features.CommercialAgreementsPricing.Services;

namespace Vortex.Api.Endpoints.Commercial;

public static partial class CommercialAgreementsPricingEndpoints
{
    private static void MapD01157CrmExecutivesLegacyParity(RouteGroupBuilder group)
    {
        group.MapGet("/crm-executives", async (
            [FromQuery] int companyId,
            [FromQuery] string? nameFilter,
            ICommercialAgreementsPricingService service,
            CancellationToken ct) =>
        {
            var result = await service.ListCrmExecutivesLegacyAsync(companyId, nameFilter, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).RequireAuthorization().WithName("Pricing_ListCrmExecutivesLegacy");

        group.MapPost("/crm-executives", async (
            [FromBody] SaveCrmExecutiveLegacyRequest request,
            IValidator<SaveCrmExecutiveLegacyRequest> validator,
            ICommercialAgreementsPricingService service,
            CancellationToken ct) =>
        {
            var val = await validator.ValidateAsync(request, ct);
            if (!val.IsValid)
                return Results.BadRequest(new { errors = val.Errors.Select(e => e.ErrorMessage) });

            var result = await service.SaveCrmExecutiveLegacyAsync(request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).RequireAuthorization().WithName("Pricing_SaveCrmExecutiveLegacy");

        group.MapDelete("/crm-executives/{executiveId:int}", async (
            int executiveId,
            [FromQuery] int companyId,
            [FromQuery] string user,
            ICommercialAgreementsPricingService service,
            CancellationToken ct) =>
        {
            var result = await service.DeleteCrmExecutiveLegacyAsync(companyId, executiveId, user, ct);
            return result.IsSuccess ? Results.Ok(new { deleted = result.Value }) : Results.BadRequest(new { error = result.Error, code = result.ErrorCode });
        }).RequireAuthorization().WithName("Pricing_DeleteCrmExecutiveLegacy");

        group.MapGet("/crm-executives/{executiveId:int}/companies", async (
            int executiveId,
            [FromQuery] int companyId,
            ICommercialAgreementsPricingService service,
            CancellationToken ct) =>
        {
            var result = await service.ListExecutiveAssignedCompaniesLegacyAsync(companyId, executiveId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).RequireAuthorization().WithName("Pricing_ListExecutiveAssignedCompaniesLegacy");

        group.MapPost("/crm-executives/companies", async (
            [FromBody] AssignCompanyToCrmExecutiveLegacyRequest request,
            IValidator<AssignCompanyToCrmExecutiveLegacyRequest> validator,
            ICommercialAgreementsPricingService service,
            CancellationToken ct) =>
        {
            var val = await validator.ValidateAsync(request, ct);
            if (!val.IsValid)
                return Results.BadRequest(new { errors = val.Errors.Select(e => e.ErrorMessage) });

            var result = await service.AssignCompanyToCrmExecutiveLegacyAsync(request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).RequireAuthorization().WithName("Pricing_AssignCompanyToCrmExecutiveLegacy");

        group.MapDelete("/crm-executives/companies/{linkId:int}", async (
            int linkId,
            [FromQuery] int companyId,
            [FromQuery] string user,
            ICommercialAgreementsPricingService service,
            CancellationToken ct) =>
        {
            var result = await service.UnlinkCompanyFromCrmExecutiveLegacyAsync(companyId, linkId, user, ct);
            return result.IsSuccess ? Results.Ok(new { unlinked = result.Value }) : Results.BadRequest(new { error = result.Error });
        }).RequireAuthorization().WithName("Pricing_UnlinkCompanyFromCrmExecutiveLegacy");
    }
}
