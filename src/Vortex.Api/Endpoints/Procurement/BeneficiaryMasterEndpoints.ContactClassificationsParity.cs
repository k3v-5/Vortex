using System.Linq;
using System.Threading;
using FluentValidation;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Features.BeneficiaryMaster.Dtos;
using Vortex.Application.Features.BeneficiaryMaster.Services;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Procurement;

public static partial class BeneficiaryMasterEndpoints
{
    private static void MapContactClassificationsParity(RouteGroupBuilder beneficiaryMasterGroup)
    {
        beneficiaryMasterGroup.MapGet("/contact-classifications", async (
            [FromQuery] int? companyId,
            ITenantContext tenantContext,
            IBeneficiaryMasterService service,
            CancellationToken ct) =>
        {
            var result = await service.GetContactClassificationsAsync(ResolveCompanyId(companyId, tenantContext), ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("BeneficiaryMaster_GetContactClassifications");

        beneficiaryMasterGroup.MapGet("/contact-classifications/{id:int}", async (
            int id,
            [FromQuery] int? companyId,
            ITenantContext tenantContext,
            IBeneficiaryMasterService service,
            CancellationToken ct) =>
        {
            var result = await service.GetContactClassificationByIdAsync(id, ResolveCompanyId(companyId, tenantContext), ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound(new { error = result.Error });
        }).WithName("BeneficiaryMaster_GetContactClassificationById");

        beneficiaryMasterGroup.MapPost("/contact-classifications", async (
            [FromBody] SaveContactClassificationRequest request,
            [FromQuery] int? companyId,
            IValidator<SaveContactClassificationRequest> validator,
            ITenantContext tenantContext,
            IBeneficiaryMasterService service,
            CancellationToken ct) =>
        {
            var validation = await validator.ValidateAsync(request, ct);
            if (!validation.IsValid)
                return Results.BadRequest(new { errors = validation.Errors.Select(e => e.ErrorMessage) });

            var cid = ResolveCompanyId(companyId ?? request.CompanyId, tenantContext);
            var user = tenantContext.CurrentUser ?? request.User ?? "SYSTEM";
            var result = await service.SaveContactClassificationAsync(cid, request, user, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("BeneficiaryMaster_SaveContactClassification");

        beneficiaryMasterGroup.MapDelete("/contact-classifications/{id:int}", async (
            int id,
            [FromQuery] int? companyId,
            ITenantContext tenantContext,
            IBeneficiaryMasterService service,
            CancellationToken ct) =>
        {
            var result = await service.DeleteContactClassificationAsync(
                id,
                ResolveCompanyId(companyId, tenantContext),
                tenantContext.CurrentUser ?? "SYSTEM",
                ct);
            return result.IsSuccess ? Results.Ok(new { message = result.Value }) : Results.BadRequest(new { error = result.Error });
        }).WithName("BeneficiaryMaster_DeleteContactClassification");
    }
}
