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
    private static void MapD01159VendorComplianceLegacyParity(RouteGroupBuilder group)
    {
        group.MapGet("/vendor-compliance-documents", async (
            [FromQuery] int companyId,
            [FromQuery] string? filtro,
            [FromQuery] string? documentType,
            [FromQuery] string? verificationStatus,
            [FromQuery] bool? onlyExpiringOrExpired,
            ICorporateGovernanceService service,
            CancellationToken ct) =>
        {
            var result = await service.ListVendorComplianceDocumentsLegacyAsync(
                companyId, filtro, documentType, verificationStatus, onlyExpiringOrExpired ?? false, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).RequireAuthorization().WithName("Governance_ListVendorComplianceDocumentsLegacy");

        group.MapPost("/vendor-compliance-documents", async (
            [FromBody] UpsertVendorComplianceDocumentLegacyRequest request,
            IValidator<UpsertVendorComplianceDocumentLegacyRequest> validator,
            ICorporateGovernanceService service,
            CancellationToken ct) =>
        {
            var val = await validator.ValidateAsync(request, ct);
            if (!val.IsValid)
                return Results.BadRequest(new { error = string.Join("; ", val.Errors.Select(e => e.ErrorMessage)) });

            var result = await service.UpsertVendorComplianceDocumentLegacyAsync(request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).RequireAuthorization().WithName("Governance_UpsertVendorComplianceDocumentLegacy");

        group.MapPost("/vendor-compliance-documents/verify", async (
            [FromBody] VerifyVendorComplianceDocumentLegacyRequest request,
            IValidator<VerifyVendorComplianceDocumentLegacyRequest> validator,
            ICorporateGovernanceService service,
            CancellationToken ct) =>
        {
            var val = await validator.ValidateAsync(request, ct);
            if (!val.IsValid)
                return Results.BadRequest(new { error = string.Join("; ", val.Errors.Select(e => e.ErrorMessage)) });

            var result = await service.VerifyVendorComplianceDocumentLegacyAsync(request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).RequireAuthorization().WithName("Governance_VerifyVendorComplianceDocumentLegacy");
    }
}
