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
    private static void MapD01136FileMetadataVaultLegacyParity(RouteGroupBuilder group)
    {
        // L699: brwcargadearchivosmetadata.aspx
        group.MapGet("/vault/files", async (
            [FromQuery] int companyId,
            [FromQuery] string? category,
            [FromQuery] string? status,
            ICorporateGovernanceService service,
            CancellationToken ct) =>
        {
            var result = await service.GetFileMetadataVaultListAsync(companyId, category, status, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        })
        .WithName("CorporateGovernance_GetFileMetadataVaultList")
        .RequireAuthorization();

        group.MapPost("/vault/files", async (
            [FromBody] UploadFileMetadataVaultLegacyRequest request,
            IValidator<UploadFileMetadataVaultLegacyRequest> validator,
            ICorporateGovernanceService service,
            CancellationToken ct) =>
        {
            var val = await validator.ValidateAsync(request, ct);
            if (!val.IsValid)
                return Results.ValidationProblem(val.ToDictionary());

            var result = await service.UploadFileMetadataVaultAsync(request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        })
        .WithName("CorporateGovernance_UploadFileMetadataVault")
        .RequireAuthorization();

        group.MapPost("/vault/files/delete", async (
            [FromBody] DeleteFileMetadataVaultLegacyRequest request,
            IValidator<DeleteFileMetadataVaultLegacyRequest> validator,
            ICorporateGovernanceService service,
            CancellationToken ct) =>
        {
            var val = await validator.ValidateAsync(request, ct);
            if (!val.IsValid)
                return Results.ValidationProblem(val.ToDictionary());

            var result = await service.DeleteFileMetadataVaultAsync(request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        })
        .WithName("CorporateGovernance_DeleteFileMetadataVault")
        .RequireAuthorization();
    }
}
