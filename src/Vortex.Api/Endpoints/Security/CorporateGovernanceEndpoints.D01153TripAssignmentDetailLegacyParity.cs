using System.Linq;
using System.Threading;
using FluentValidation;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Dtos;
using Vortex.Application.Features.Governance.Services;

namespace Vortex.Api.Endpoints.Security;

public static partial class CorporateGovernanceEndpoints
{
    private static void MapD01153TripAssignmentDetailLegacyParity(RouteGroupBuilder group)
    {
        group.MapGet("/assignment-details", async (
            [FromQuery] int companyId,
            [FromQuery] string? tripNumber,
            ICorporateGovernanceService service,
            CancellationToken ct) =>
        {
            var result = await service.ListTripAssignmentDetailsLegacyAsync(companyId, tripNumber, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("CorporateGovernance_ListTripAssignmentDetailsLegacy");

        group.MapGet("/assignment-details/{headerId:int}", async (
            int headerId,
            [FromQuery] int companyId,
            ICorporateGovernanceService service,
            CancellationToken ct) =>
        {
            var result = await service.GetTripAssignmentDetailByIdLegacyAsync(companyId, headerId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound(new { error = result.Error });
        }).WithName("CorporateGovernance_GetTripAssignmentDetailByIdLegacy");

        group.MapPost("/assignment-details", async (
            [FromBody] UpsertTripAssignmentDetailLegacyRequest request,
            IValidator<UpsertTripAssignmentDetailLegacyRequest> validator,
            ICorporateGovernanceService service,
            CancellationToken ct) =>
        {
            var val = await validator.ValidateAsync(request, ct);
            if (!val.IsValid)
                return Results.BadRequest(new { errors = val.Errors.Select(e => e.ErrorMessage) });

            var result = await service.UpsertTripAssignmentDetailLegacyAsync(request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("CorporateGovernance_UpsertTripAssignmentDetailLegacy");

        group.MapGet("/assignment-details/container-sizes", async (
            [FromQuery] int companyId,
            ICorporateGovernanceService service,
            CancellationToken ct) =>
        {
            var result = await service.ListContainerSizesLegacyAsync(companyId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("CorporateGovernance_ListContainerSizesLegacy");

        group.MapPost("/assignment-details/container-sizes", async (
            [FromBody] UpsertContainerSizeCatalogLegacyRequest request,
            IValidator<UpsertContainerSizeCatalogLegacyRequest> validator,
            ICorporateGovernanceService service,
            CancellationToken ct) =>
        {
            var val = await validator.ValidateAsync(request, ct);
            if (!val.IsValid)
                return Results.BadRequest(new { errors = val.Errors.Select(e => e.ErrorMessage) });

            var result = await service.UpsertContainerSizeLegacyAsync(request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("CorporateGovernance_UpsertContainerSizeLegacy");
    }
}
