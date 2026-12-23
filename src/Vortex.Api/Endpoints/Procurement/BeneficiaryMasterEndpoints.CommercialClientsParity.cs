using System.Linq;
using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Features.BeneficiaryMaster.Dtos;
using Vortex.Application.Features.BeneficiaryMaster.Services;
using Vortex.Application.Features.BeneficiaryMaster.Validators;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Procurement;

public static partial class BeneficiaryMasterEndpoints
{
    private static void MapCommercialClientsParity(RouteGroupBuilder group)
    {
        group.MapGet("/commercial-clients/{id:int}", async (
            int id,
            [FromQuery] int? companyId,
            ITenantContext tenantContext,
            IBeneficiaryMasterService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, tenantContext);
            var result = await service.GetCommercialClientLegacyByIdAsync(id, cid, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound(new { error = result.Error });
        }).WithName("BeneficiaryMaster_GetCommercialClientById");

        group.MapPost("/commercial-clients", async (
            [FromBody] SaveCommercialClientLegacyRequest request,
            [FromQuery] int? companyId,
            ITenantContext tenantContext,
            IBeneficiaryMasterService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, tenantContext);
            var validator = new SaveCommercialClientLegacyRequestValidator();
            var validation = await validator.ValidateAsync(request, ct);
            if (!validation.IsValid)
                return Results.BadRequest(new { errors = validation.Errors.Select(e => e.ErrorMessage) });

            var performer = !string.IsNullOrWhiteSpace(request.User) ? request.User : (tenantContext.CurrentUser ?? "SYSTEM");
            var result = await service.SaveCommercialClientLegacyAsync(request, cid, performer, ct);
            return result.IsSuccess
                ? Results.Ok(result.Value)
                : Results.BadRequest(new { error = result.Error });
        }).WithName("BeneficiaryMaster_SaveCommercialClient");

        group.MapDelete("/commercial-clients/{id:int}", async (
            int id,
            [FromQuery] string? user,
            [FromQuery] int? companyId,
            ITenantContext tenantContext,
            IBeneficiaryMasterService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, tenantContext);
            var performer = !string.IsNullOrWhiteSpace(user) ? user : (tenantContext.CurrentUser ?? "SYSTEM");
            var result = await service.DeleteCommercialClientLegacyAsync(id, cid, performer, ct);
            return result.IsSuccess
                ? Results.Ok(new { message = result.Value })
                : Results.BadRequest(new { error = result.Error });
        }).WithName("BeneficiaryMaster_DeleteCommercialClient");
    }
}
