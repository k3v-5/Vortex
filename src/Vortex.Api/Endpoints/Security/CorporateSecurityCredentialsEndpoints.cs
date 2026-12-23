using System;
using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using FluentValidation;
using Microsoft.AspNetCore.Routing;
using Vortex.Api.Extensions;
using Vortex.Application.Features.CorporateSecurityAndUserCredentials.DTOs;
using Vortex.Application.Features.CorporateSecurityAndUserCredentials.Services;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Security;

public static partial class CorporateSecurityCredentialsEndpoints
{
    public static IEndpointRouteBuilder MapCorporateSecurityCredentialsEndpoints(this IEndpointRouteBuilder app)
    {
        var corpSecGroup = app.MapGroup("/api/v1/corporate-security")
            .WithTags("CorporateSecurityAndUserCredentials - Seguridad Corporativa, Credenciales, Perfiles y Repositorio");

        corpSecGroup.MapGet("/kpis", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext, ICurrentUserContext userContext, ICorporateSecurityAndUserCredentialsService service,
            CancellationToken ct) =>
        {
            var (err, cid) = await ResolveAuthorizedCompanyAsync(companyId, companyIdHeader, null, tenantContext, userContext, ct);
            if (err != null) return err;
            var result = await service.GetSecurityKpiSummaryAsync(cid, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("CorporateSecurity_GetKpiSummary");

        corpSecGroup.MapPost("/credentials/change-password", async (
            [FromQuery] int? companyId, [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromBody] ChangePasswordRequest request, IValidator<ChangePasswordRequest> validator,
            ITenantContext tenantContext, ICurrentUserContext userContext, ICorporateSecurityAndUserCredentialsService service,
            CancellationToken ct) =>
        {
            var (err, cid) = await ResolveAuthorizedCompanyAsync(companyId, companyIdHeader, request.CompanyId, tenantContext, userContext, ct);
            if (err != null) return err;
            var req = request with { CompanyId = cid };
            if (await EndpointTenantResolver.ValidateRequestAsync(validator, req, ct) is { } verr) return verr;
            var result = await service.ChangeUserPasswordAsync(req, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("CorporateSecurity_ChangePassword");

        corpSecGroup.MapPost("/credentials/admin-reset-password", async (
            [FromQuery] int? companyId, [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromBody] AdminResetPasswordRequest request, IValidator<AdminResetPasswordRequest> validator,
            ITenantContext tenantContext, ICurrentUserContext userContext, ICorporateSecurityAndUserCredentialsService service,
            CancellationToken ct) =>
        {
            var (err, cid) = await ResolveAuthorizedCompanyAsync(companyId, companyIdHeader, request.CompanyId, tenantContext, userContext, ct);
            if (err != null) return err;
            var req = request with { CompanyId = cid };
            if (await EndpointTenantResolver.ValidateRequestAsync(validator, req, ct) is { } verr) return verr;
            var result = await service.AdminResetPasswordAsync(req, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("CorporateSecurity_AdminResetPassword");

        corpSecGroup.MapPost("/credentials/generate-token", async (
            [FromQuery] int? companyId, [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromBody] GenerateSingleUseTokenRequest request, IValidator<GenerateSingleUseTokenRequest> validator,
            ITenantContext tenantContext, ICurrentUserContext userContext, ICorporateSecurityAndUserCredentialsService service,
            CancellationToken ct) =>
        {
            var (err, cid) = await ResolveAuthorizedCompanyAsync(companyId, companyIdHeader, request.CompanyId, tenantContext, userContext, ct);
            if (err != null) return err;
            var req = request with { CompanyId = cid };
            if (await EndpointTenantResolver.ValidateRequestAsync(validator, req, ct) is { } verr) return verr;
            var result = await service.GenerateSingleUseTokenAsync(req, ct);
            return result.IsSuccess ? Results.Ok(new { token = result.Value }) : Results.BadRequest(new { error = result.Error });
        }).WithName("CorporateSecurity_GenerateToken");

        corpSecGroup.MapPost("/credentials/validate-token", async (
            [FromQuery] int? companyId, [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromBody] ValidateSingleUseTokenRequest request, IValidator<ValidateSingleUseTokenRequest> validator,
            ITenantContext tenantContext, ICurrentUserContext userContext, ICorporateSecurityAndUserCredentialsService service,
            CancellationToken ct) =>
        {
            var (err, cid) = await ResolveAuthorizedCompanyAsync(companyId, companyIdHeader, request.CompanyId, tenantContext, userContext, ct);
            if (err != null) return err;
            var req = request with { CompanyId = cid };
            if (await EndpointTenantResolver.ValidateRequestAsync(validator, req, ct) is { } verr) return verr;
            var result = await service.ValidateSingleUseTokenAsync(req, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("CorporateSecurity_ValidateToken");

        corpSecGroup.MapPost("/credentials/confirm-email", async (
            [FromQuery] int? companyId, [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromBody] ConfirmEmailRequest request, IValidator<ConfirmEmailRequest> validator,
            ITenantContext tenantContext, ICurrentUserContext userContext, ICorporateSecurityAndUserCredentialsService service,
            CancellationToken ct) =>
        {
            var (err, cid) = await ResolveAuthorizedCompanyAsync(companyId, companyIdHeader, request.CompanyId, tenantContext, userContext, ct);
            if (err != null) return err;
            var req = request with { CompanyId = cid };
            if (await EndpointTenantResolver.ValidateRequestAsync(validator, req, ct) is { } verr) return verr;
            var result = await service.ConfirmUserEmailAsync(req, ct);
            return result.IsSuccess ? Results.Ok(new { confirmed = result.Value }) : Results.BadRequest(new { error = result.Error });
        }).WithName("CorporateSecurity_ConfirmEmail");

        corpSecGroup.MapPost("/credentials/unlock", async (
            [FromQuery] int? companyId, [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromBody] UnlockAccountRequest request, IValidator<UnlockAccountRequest> validator,
            ITenantContext tenantContext, ICurrentUserContext userContext, ICorporateSecurityAndUserCredentialsService service,
            CancellationToken ct) =>
        {
            var (err, cid) = await ResolveAuthorizedCompanyAsync(companyId, companyIdHeader, request.CompanyId, tenantContext, userContext, ct);
            if (err != null) return err;
            var req = request with { CompanyId = cid };
            if (await EndpointTenantResolver.ValidateRequestAsync(validator, req, ct) is { } verr) return verr;
            var result = await service.UnlockUserAccountAsync(req, ct);
            return result.IsSuccess ? Results.Ok(new { unlocked = result.Value }) : Results.BadRequest(new { error = result.Error });
        }).WithName("CorporateSecurity_UnlockAccount");

        corpSecGroup.MapGet("/profile/{userId:int}", async (
            int userId, [FromQuery] int? companyId, [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext, ICurrentUserContext userContext, ICorporateSecurityAndUserCredentialsService service,
            CancellationToken ct) =>
        {
            var (err, cid) = await ResolveAuthorizedCompanyAsync(companyId, companyIdHeader, null, tenantContext, userContext, ct);
            if (err != null) return err;
            var result = await service.GetUserProfileAsync(userId, cid, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("CorporateSecurity_GetUserProfile");

        corpSecGroup.MapPut("/profile/{userId:int}", async (
            int userId, [FromQuery] int? companyId, [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromBody] UpdateUserProfilePreferenceRequest request, IValidator<UpdateUserProfilePreferenceRequest> validator,
            ITenantContext tenantContext, ICurrentUserContext userContext, ICorporateSecurityAndUserCredentialsService service,
            CancellationToken ct) =>
        {
            var (err, cid) = await ResolveAuthorizedCompanyAsync(companyId, companyIdHeader, request.CompanyId, tenantContext, userContext, ct);
            if (err != null) return err;
            var req = request with { UserId = userId, CompanyId = cid };
            if (await EndpointTenantResolver.ValidateRequestAsync(validator, req, ct) is { } verr) return verr;
            var result = await service.UpdateUserProfileAsync(req, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("CorporateSecurity_UpdateUserProfile");

        corpSecGroup.MapPost("/emails/send", async (
            [FromQuery] int? companyId, [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromBody] SendEmailNotificationRequest request, IValidator<SendEmailNotificationRequest> validator,
            ITenantContext tenantContext, ICurrentUserContext userContext, ICorporateSecurityAndUserCredentialsService service,
            CancellationToken ct) =>
        {
            var (err, cid) = await ResolveAuthorizedCompanyAsync(companyId, companyIdHeader, request.CompanyId, tenantContext, userContext, ct);
            if (err != null) return err;
            var req = request with { CompanyId = cid };
            if (await EndpointTenantResolver.ValidateRequestAsync(validator, req, ct) is { } verr) return verr;
            var result = await service.SendEmailNotificationAsync(req, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("CorporateSecurity_SendEmail");

        corpSecGroup.MapGet("/emails", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromQuery] string? searchText,
            [FromQuery] string? deliveryStatus,
            [FromQuery] DateTime? startDateUtc,
            [FromQuery] DateTime? endDateUtc,
            ITenantContext tenantContext, ICurrentUserContext userContext, ICorporateSecurityAndUserCredentialsService service,
            CancellationToken ct) =>
        {
            var (err, cid) = await ResolveAuthorizedCompanyAsync(companyId, companyIdHeader, null, tenantContext, userContext, ct);
            if (err != null) return err;
            var filter = new EmailNotificationFilterRequest(cid, searchText, deliveryStatus, startDateUtc, endDateUtc);
            var result = await service.GetEmailNotificationsAsync(filter, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("CorporateSecurity_GetEmails");

        corpSecGroup.MapPost("/files/register", async (
            [FromQuery] int? companyId, [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromBody] RegisterFileRepositoryItemRequest request, IValidator<RegisterFileRepositoryItemRequest> validator,
            ITenantContext tenantContext, ICurrentUserContext userContext, ICorporateSecurityAndUserCredentialsService service,
            CancellationToken ct) =>
        {
            var (err, cid) = await ResolveAuthorizedCompanyAsync(companyId, companyIdHeader, request.CompanyId, tenantContext, userContext, ct);
            if (err != null) return err;
            var req = request with { CompanyId = cid };
            if (await EndpointTenantResolver.ValidateRequestAsync(validator, req, ct) is { } verr) return verr;
            var result = await service.CreateFileRepositoryItemAsync(req, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("CorporateSecurity_RegisterFile");

        corpSecGroup.MapGet("/files", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromQuery] string? searchText,
            [FromQuery] string? category,
            [FromQuery] string? destinationEntity,
            [FromQuery] int? destinationEntityId,
            ITenantContext tenantContext, ICurrentUserContext userContext, ICorporateSecurityAndUserCredentialsService service,
            CancellationToken ct) =>
        {
            var (err, cid) = await ResolveAuthorizedCompanyAsync(companyId, companyIdHeader, null, tenantContext, userContext, ct);
            if (err != null) return err;
            var filter = new FileRepositoryFilterRequest(cid, searchText, category, destinationEntity, destinationEntityId);
            var result = await service.GetFileRepositoryItemsAsync(filter, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("CorporateSecurity_GetFiles");

        corpSecGroup.MapPost("/shareholders", async (
            [FromQuery] int? companyId, [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromBody] CreateShareholderRecordRequest request, IValidator<CreateShareholderRecordRequest> validator,
            ITenantContext tenantContext, ICurrentUserContext userContext, ICorporateSecurityAndUserCredentialsService service,
            CancellationToken ct) =>
        {
            var (err, cid) = await ResolveAuthorizedCompanyAsync(companyId, companyIdHeader, request.CompanyId, tenantContext, userContext, ct);
            if (err != null) return err;
            var req = request with { CompanyId = cid };
            if (await EndpointTenantResolver.ValidateRequestAsync(validator, req, ct) is { } verr) return verr;
            var result = await service.CreateShareholderRecordAsync(req, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("CorporateSecurity_CreateShareholder");

        corpSecGroup.MapPut("/shareholders/{id:int}", async (
            int id, [FromQuery] int? companyId, [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromBody] UpdateShareholderRecordRequest request, IValidator<UpdateShareholderRecordRequest> validator,
            ITenantContext tenantContext, ICurrentUserContext userContext, ICorporateSecurityAndUserCredentialsService service,
            CancellationToken ct) =>
        {
            var (err, cid) = await ResolveAuthorizedCompanyAsync(companyId, companyIdHeader, request.CompanyId, tenantContext, userContext, ct);
            if (err != null) return err;
            var req = request with { Id = id, CompanyId = cid };
            if (await EndpointTenantResolver.ValidateRequestAsync(validator, req, ct) is { } verr) return verr;
            var result = await service.UpdateShareholderRecordAsync(req, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("CorporateSecurity_UpdateShareholder");

        corpSecGroup.MapGet("/shareholders", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromQuery] string? filter,
            ITenantContext tenantContext, ICurrentUserContext userContext, ICorporateSecurityAndUserCredentialsService service,
            CancellationToken ct) =>
        {
            var (err, cid) = await ResolveAuthorizedCompanyAsync(companyId, companyIdHeader, null, tenantContext, userContext, ct);
            if (err != null) return err;
            var result = await service.GetShareholdersAsync(cid, filter, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("CorporateSecurity_GetShareholders");

        corpSecGroup.MapDelete("/shareholders/{id:int}", async (
            int id,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext, ICurrentUserContext userContext, ICorporateSecurityAndUserCredentialsService service,
            CancellationToken ct) =>
        {
            var (err, cid) = await ResolveAuthorizedCompanyAsync(companyId, companyIdHeader, null, tenantContext, userContext, ct);
            if (err != null) return err;
            var result = await service.DeleteShareholderRecordAsync(cid, id, ct);
            return result.IsSuccess ? Results.Ok(new { success = true }) : Results.BadRequest(new { error = result.Error });
        }).WithName("CorporateSecurity_DeleteShareholder");

        corpSecGroup.MapPost("/branches", async (
            [FromQuery] int? companyId, [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromBody] CreateCorporateBranchBaseLocationRequest request, IValidator<CreateCorporateBranchBaseLocationRequest> validator,
            ITenantContext tenantContext, ICurrentUserContext userContext, ICorporateSecurityAndUserCredentialsService service,
            CancellationToken ct) =>
        {
            var (err, cid) = await ResolveAuthorizedCompanyAsync(companyId, companyIdHeader, request.CompanyId, tenantContext, userContext, ct);
            if (err != null) return err;
            var req = request with { CompanyId = cid };
            if (await EndpointTenantResolver.ValidateRequestAsync(validator, req, ct) is { } verr) return verr;
            var result = await service.CreateBranchBaseLocationAsync(req, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("CorporateSecurity_CreateBranch");

        corpSecGroup.MapPut("/branches/{id:int}", async (
            int id, [FromQuery] int? companyId, [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromBody] UpdateCorporateBranchBaseLocationRequest request, IValidator<UpdateCorporateBranchBaseLocationRequest> validator,
            ITenantContext tenantContext, ICurrentUserContext userContext, ICorporateSecurityAndUserCredentialsService service,
            CancellationToken ct) =>
        {
            var (err, cid) = await ResolveAuthorizedCompanyAsync(companyId, companyIdHeader, request.CompanyId, tenantContext, userContext, ct);
            if (err != null) return err;
            var req = request with { Id = id, CompanyId = cid };
            if (await EndpointTenantResolver.ValidateRequestAsync(validator, req, ct) is { } verr) return verr;
            var result = await service.UpdateBranchBaseLocationAsync(req, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("CorporateSecurity_UpdateBranch");

        corpSecGroup.MapGet("/branches", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromQuery] string? filter,
            ITenantContext tenantContext, ICurrentUserContext userContext, ICorporateSecurityAndUserCredentialsService service,
            CancellationToken ct) =>
        {
            var (err, cid) = await ResolveAuthorizedCompanyAsync(companyId, companyIdHeader, null, tenantContext, userContext, ct);
            if (err != null) return err;
            var result = await service.GetBranchBaseLocationsAsync(cid, filter, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("CorporateSecurity_GetBranches");

        corpSecGroup.MapGet("/corporate-group", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromQuery] string? filter,
            ITenantContext tenantContext, ICurrentUserContext userContext, ICorporateSecurityAndUserCredentialsService service,
            CancellationToken ct) =>
        {
            var (err, cid) = await ResolveAuthorizedCompanyAsync(companyId, companyIdHeader, null, tenantContext, userContext, ct);
            if (err != null) return err;
            var result = await service.GetCorporateGroupCompaniesAsync(cid, filter, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("CorporateSecurity_GetCorporateGroup");

        corpSecGroup.MapGet("/status-colors", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromQuery] string? filter,
            ITenantContext tenantContext, ICurrentUserContext userContext, ICorporateSecurityAndUserCredentialsService service,
            CancellationToken ct) =>
        {
            var (err, cid) = await ResolveAuthorizedCompanyAsync(companyId, companyIdHeader, null, tenantContext, userContext, ct);
            if (err != null) return err;
            var result = await service.GetStatusColorDefinitionsAsync(cid, filter, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("CorporateSecurity_GetStatusColors");

        MapCompanyLogosParity(corpSecGroup);
        CorporateSecurityCredentialsEndpointsD01116Parity.Map(corpSecGroup);

        return app;
    }

    private static async System.Threading.Tasks.Task<(IResult? Error, int CompanyId)> ResolveAuthorizedCompanyAsync(
        int? companyId,
        int? companyIdHeader,
        int? bodyCompanyId,
        ITenantContext tenantContext,
        ICurrentUserContext userContext,
        CancellationToken ct)
    {
        if (!userContext.IsAuthenticated)
            return (Results.Unauthorized(), 0);

        if (companyIdHeader.HasValue && companyId.HasValue && companyIdHeader.Value != companyId.Value)
            return (Results.Json(new { error = "Conflicting tenant identifiers.", errorCode = "TENANT_MISMATCH" }, statusCode: StatusCodes.Status403Forbidden), 0);

        var authorizedId = userContext.CompanyId ?? (tenantContext.CurrentCompanyId > 0 ? tenantContext.CurrentCompanyId : 0);
        var requested = companyId is > 0 ? companyId : (companyIdHeader is > 0 ? companyIdHeader : null);

        if (requested.HasValue && requested.Value != authorizedId)
        {
            if (!userContext.IsSuperAdmin && !await userContext.HasCompanyAccessAsync(requested.Value, ct))
                return (Results.Json(new { error = "User does not have access to the specified company.", errorCode = "AUTH-403" }, statusCode: StatusCodes.Status403Forbidden), 0);
            authorizedId = requested.Value;
        }

        if (authorizedId <= 0)
            return (Results.Json(new { error = "Missing or invalid tenant company context.", errorCode = "AUTH-403" }, statusCode: StatusCodes.Status403Forbidden), 0);

        if (bodyCompanyId.HasValue && bodyCompanyId.Value > 0 && bodyCompanyId.Value != authorizedId && !userContext.IsSuperAdmin)
            return (Results.Json(new { error = "Request company does not match authorized tenant context.", errorCode = "TENANT_MISMATCH" }, statusCode: StatusCodes.Status403Forbidden), 0);

        var effectiveId = bodyCompanyId.HasValue && bodyCompanyId.Value > 0 && userContext.IsSuperAdmin
            ? bodyCompanyId.Value
            : authorizedId;
        return (null, effectiveId);
    }
}
