using System.Threading;
using FluentValidation;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Api.Extensions;
using Vortex.Application.Dtos;
using Vortex.Application.Features.CorporateSecurityAndUserCredentials.Services;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Security;

internal static class CorporateSecurityCredentialsEndpointsD01116Parity
{
    internal static void Map(RouteGroupBuilder group)
    {
        group.MapGet("/legacy/password-update/context/{userId:int}", async (
            int userId,
            [FromQuery] int? companyId,
            [FromQuery] bool? isActorAdmin,
            [FromQuery] bool? isActorAdminVortex,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            ICorporateSecurityAndUserCredentialsService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });

            var res = await service.GetUserPasswordUpdateContextLegacyAsync(
                cid, userId, isActorAdmin ?? false, isActorAdminVortex ?? false, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).WithName("CorporateSecurity_D01116_GetPasswordUpdateContext");

        group.MapPost("/legacy/password-update", async (
            [FromBody] UpdatePasswordLegacyRequest request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IValidator<UpdatePasswordLegacyRequest> validator,
            ICorporateSecurityAndUserCredentialsService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, request.CompanyId, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });

            var clean = request with { CompanyId = cid, User = EndpointTenantResolver.ResolveActor(request.User, tenantContext) };
            var validationError = await EndpointTenantResolver.ValidateRequestAsync(validator, clean, ct);
            if (validationError is not null) return validationError;

            var res = await service.UpdatePasswordLegacyAsync(clean, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).WithName("CorporateSecurity_D01116_UpdatePassword");

        group.MapPost("/legacy/password-update/send-email-confirmation", async (
            [FromBody] SendEmailDomainConfirmationRequest request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IValidator<SendEmailDomainConfirmationRequest> validator,
            ICorporateSecurityAndUserCredentialsService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, request.CompanyId, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });

            var clean = request with { CompanyId = cid, User = EndpointTenantResolver.ResolveActor(request.User, tenantContext) };
            var validationError = await EndpointTenantResolver.ValidateRequestAsync(validator, clean, ct);
            if (validationError is not null) return validationError;

            var res = await service.SendEmailConfirmationTokenLegacyAsync(clean, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).WithName("CorporateSecurity_D01116_SendEmailConfirmation");

        group.MapPost("/legacy/password-update/confirm-email", async (
            [FromBody] ConfirmEmailByTokenRequest request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IValidator<ConfirmEmailByTokenRequest> validator,
            ICorporateSecurityAndUserCredentialsService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, request.CompanyId, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });

            var clean = request with { CompanyId = cid };
            var validationError = await EndpointTenantResolver.ValidateRequestAsync(validator, clean, ct);
            if (validationError is not null) return validationError;

            var res = await service.ConfirmEmailByTokenLegacyAsync(clean, ct);
            return res.IsSuccess ? Results.Ok(new { confirmed = res.Value }) : EndpointTenantResolver.MapFailure(res);
        }).WithName("CorporateSecurity_D01116_ConfirmEmailByToken");
    }
}
