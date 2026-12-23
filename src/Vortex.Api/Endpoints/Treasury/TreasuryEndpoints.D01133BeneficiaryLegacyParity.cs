using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Dtos;
using Vortex.Application.Features.Treasury.Services;

namespace Vortex.Api.Endpoints.Treasury;

public static partial class TreasuryEndpoints
{
    public static void MapSubLotD01133BeneficiaryLegacyParity(RouteGroupBuilder group)
    {
        group.MapGet("/beneficiaries/portfolio", async (
            int companyId,
            string? beneficiaryType,
            string? search,
            string? status,
            ITreasuryService service,
            CancellationToken ct) =>
        {
            var req = new BeneficiaryPortfolioFilterRequest(companyId, beneficiaryType, search, status);
            var result = await service.GetBeneficiaryCustomerPortfolioAsync(req, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).RequireAuthorization();

        group.MapPut("/beneficiaries/credit-terms", async (
            UpdateBeneficiaryCreditTermsRequest request,
            ITreasuryService service,
            CancellationToken ct) =>
        {
            var result = await service.UpdateBeneficiaryCreditTermsAsync(request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).RequireAuthorization();

        group.MapGet("/beneficiaries/attachments", async (
            int companyId,
            int? beneficiaryId,
            string? documentType,
            bool? isVerified,
            ITreasuryService service,
            CancellationToken ct) =>
        {
            var req = new BeneficiaryAttachmentFilterRequest(companyId, beneficiaryId, documentType, isVerified);
            var result = await service.GetBeneficiaryAttachmentsAsync(req, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).RequireAuthorization();

        group.MapPost("/beneficiaries/attachments", async (
            UploadBeneficiaryAttachmentRequest request,
            ITreasuryService service,
            CancellationToken ct) =>
        {
            var result = await service.UploadBeneficiaryAttachmentAsync(request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).RequireAuthorization();

        group.MapPost("/beneficiaries/attachments/verify", async (
            VerifyBeneficiaryAttachmentRequest request,
            ITreasuryService service,
            CancellationToken ct) =>
        {
            var result = await service.VerifyBeneficiaryAttachmentAsync(request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).RequireAuthorization();
    }
}
