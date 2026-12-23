using System;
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
    private static void MapD01157EdiOrdersAndCompaniesLegacyParity(RouteGroupBuilder group)
    {
        group.MapGet("/edi-received-orders", async (
            [FromQuery] int companyId,
            [FromQuery] DateTime? startDateUtc,
            [FromQuery] DateTime? endDateUtc,
            [FromQuery] string? status,
            [FromQuery] string? clientName,
            [FromQuery] string? ediReference,
            [FromQuery] string? originCity,
            ICorporateGovernanceService service,
            CancellationToken ct) =>
        {
            var result = await service.QueryReceivedEdiOrdersLegacyAsync(
                companyId, startDateUtc, endDateUtc, status, clientName, ediReference, originCity, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).RequireAuthorization().WithName("Governance_QueryReceivedEdiOrdersLegacy");

        group.MapPost("/edi-received-orders", async (
            [FromBody] UpsertExternalEdiOrderLegacyRequest request,
            IValidator<UpsertExternalEdiOrderLegacyRequest> validator,
            ICorporateGovernanceService service,
            CancellationToken ct) =>
        {
            var val = await validator.ValidateAsync(request, ct);
            if (!val.IsValid)
                return Results.BadRequest(new { errors = val.Errors.Select(e => e.ErrorMessage) });

            var result = await service.UpsertReceivedEdiOrderLegacyAsync(request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).RequireAuthorization().WithName("Governance_UpsertReceivedEdiOrderLegacy");

        group.MapPost("/edi-received-orders/authorize", async (
            [FromBody] AuthorizeExternalEdiOrderLegacyRequest request,
            IValidator<AuthorizeExternalEdiOrderLegacyRequest> validator,
            ICorporateGovernanceService service,
            CancellationToken ct) =>
        {
            var val = await validator.ValidateAsync(request, ct);
            if (!val.IsValid)
                return Results.BadRequest(new { errors = val.Errors.Select(e => e.ErrorMessage) });

            var result = await service.AuthorizeReceivedEdiOrderLegacyAsync(request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error, code = result.ErrorCode });
        }).RequireAuthorization().WithName("Governance_AuthorizeReceivedEdiOrderLegacy");

        group.MapPost("/edi-received-orders/reject", async (
            [FromBody] RejectExternalEdiOrderLegacyRequest request,
            IValidator<RejectExternalEdiOrderLegacyRequest> validator,
            ICorporateGovernanceService service,
            CancellationToken ct) =>
        {
            var val = await validator.ValidateAsync(request, ct);
            if (!val.IsValid)
                return Results.BadRequest(new { errors = val.Errors.Select(e => e.ErrorMessage) });

            var result = await service.RejectReceivedEdiOrderLegacyAsync(request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).RequireAuthorization().WithName("Governance_RejectReceivedEdiOrderLegacy");

        group.MapGet("/pending-orders-mass-delete", async (
            [FromQuery] int companyId,
            [FromQuery] DateTime? startDateUtc,
            [FromQuery] DateTime? endDateUtc,
            [FromQuery] int? orderId,
            [FromQuery] string? clientName,
            [FromQuery] string? agreementName,
            [FromQuery] int? agreementId,
            ICorporateGovernanceService service,
            CancellationToken ct) =>
        {
            var result = await service.ListPendingOrdersForMassDeleteLegacyAsync(
                companyId, startDateUtc, endDateUtc, orderId, clientName, agreementName, agreementId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).RequireAuthorization().WithName("Governance_ListPendingOrdersForMassDeleteLegacy");

        group.MapPost("/pending-orders-mass-delete", async (
            [FromBody] UpsertPendingOrderForMassDeleteLegacyRequest request,
            IValidator<UpsertPendingOrderForMassDeleteLegacyRequest> validator,
            ICorporateGovernanceService service,
            CancellationToken ct) =>
        {
            var val = await validator.ValidateAsync(request, ct);
            if (!val.IsValid)
                return Results.BadRequest(new { errors = val.Errors.Select(e => e.ErrorMessage) });

            var result = await service.UpsertPendingOrderForMassDeleteLegacyAsync(request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).RequireAuthorization().WithName("Governance_UpsertPendingOrderForMassDeleteLegacy");

        group.MapPost("/pending-orders-mass-delete/execute", async (
            [FromBody] MassDeletePendingOrdersLegacyRequest request,
            IValidator<MassDeletePendingOrdersLegacyRequest> validator,
            ICorporateGovernanceService service,
            CancellationToken ct) =>
        {
            var val = await validator.ValidateAsync(request, ct);
            if (!val.IsValid)
                return Results.BadRequest(new { errors = val.Errors.Select(e => e.ErrorMessage) });

            var result = await service.MassDeletePendingOrdersLegacyAsync(request, ct);
            return result.IsSuccess ? Results.Ok(new { deletedCount = result.Value }) : Results.BadRequest(new { error = result.Error });
        }).RequireAuthorization().WithName("Governance_MassDeletePendingOrdersLegacy");

        group.MapGet("/company-fiscal-profiles", async (
            [FromQuery] int companyId,
            [FromQuery] string? taxRfc,
            [FromQuery] string? status,
            ICorporateGovernanceService service,
            CancellationToken ct) =>
        {
            var result = await service.ListCompanyFiscalProfilesLegacyAsync(companyId, taxRfc, status, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).RequireAuthorization().WithName("Governance_ListCompanyFiscalProfilesLegacy");

        group.MapPost("/company-fiscal-profiles", async (
            [FromBody] UpsertCompanyFiscalProfileLegacyRequest request,
            IValidator<UpsertCompanyFiscalProfileLegacyRequest> validator,
            ICorporateGovernanceService service,
            CancellationToken ct) =>
        {
            var val = await validator.ValidateAsync(request, ct);
            if (!val.IsValid)
                return Results.BadRequest(new { errors = val.Errors.Select(e => e.ErrorMessage) });

            var result = await service.UpsertCompanyFiscalProfileLegacyAsync(request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).RequireAuthorization().WithName("Governance_UpsertCompanyFiscalProfileLegacy");
    }
}
