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
    private static void MapD01158CrmCompaniesLegacyParity(RouteGroupBuilder group)
    {
        group.MapGet("/crm-companies", async (
            [FromQuery] int companyId,
            [FromQuery] string? commercialName,
            [FromQuery] string? taxRfc,
            [FromQuery] string? status,
            ICommercialAgreementsPricingService service,
            CancellationToken ct) =>
        {
            var result = await service.ListCrmCompaniesLegacyAsync(companyId, commercialName, taxRfc, status, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).RequireAuthorization().WithName("Pricing_ListCrmCompaniesLegacy");

        group.MapPost("/crm-companies", async (
            [FromBody] SaveCrmCompanyDirectoryLegacyRequest request,
            IValidator<SaveCrmCompanyDirectoryLegacyRequest> validator,
            ICommercialAgreementsPricingService service,
            CancellationToken ct) =>
        {
            var val = await validator.ValidateAsync(request, ct);
            if (!val.IsValid)
                return Results.BadRequest(new { errors = val.Errors.Select(e => e.ErrorMessage) });

            var result = await service.SaveCrmCompanyLegacyAsync(request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).RequireAuthorization().WithName("Pricing_SaveCrmCompanyLegacy");
    }
}
