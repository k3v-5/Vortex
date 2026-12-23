using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using FluentValidation;
using Vortex.Api.Extensions;
using Vortex.Application.Dtos;
using Vortex.Application.Interfaces;
using Vortex.Application.Tenancy;
using Vortex.Infrastructure.Tenancy;

namespace Vortex.Api.Endpoints.Fleet;

public static partial class AdvancedTiresEndpoints
{
    public static IEndpointRouteBuilder MapAdvancedTiresEndpoints(this IEndpointRouteBuilder app)
    {
        var advancedTiresGroup = app.MapGroup("/api/v1/advanced-tires").WithTags("AdvancedTiresRfid");

        advancedTiresGroup.MapGet("/dashboard-summary", async (
            int? companyId,
            ITenantContext tenantContext,
            ICurrentUserContext userContext,
            IAdvancedTireRfidService service,
            CancellationToken ct) =>
        {
            if (await ApplyAuthorizedTenantAsync(companyId, tenantContext, userContext, ct) is { } err) return err;
            var result = await service.GetDashboardSummaryAsync(ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result);
        }).WithName("GetAdvancedTiresDashboardSummary");

        advancedTiresGroup.MapGet("/rfid-pairings", async (
            int? companyId,
            ITenantContext tenantContext,
            ICurrentUserContext userContext,
            IAdvancedTireRfidService service,
            CancellationToken ct) =>
        {
            if (await ApplyAuthorizedTenantAsync(companyId, tenantContext, userContext, ct) is { } err) return err;
            var result = await service.GetRfidPairingsAsync(ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result);
        }).WithName("GetAdvancedTireRfidPairings");

        advancedTiresGroup.MapPost("/rfid-pairings", async (
            int? companyId,
            CreateTireRfidPairingDto dto,
            IValidator<CreateTireRfidPairingDto> validator,
            ITenantContext tenantContext,
            ICurrentUserContext userContext,
            IAdvancedTireRfidService service,
            CancellationToken ct) =>
        {
            if (await ApplyAuthorizedTenantAsync(companyId, tenantContext, userContext, ct) is { } err) return err;
            if (await EndpointTenantResolver.ValidateRequestAsync(validator, dto, ct) is { } verr) return verr;
            var result = await service.PairRfidTagAsync(dto, ct);
            return result.IsSuccess
                ? Results.Created($"/api/v1/advanced-tires/rfid-pairings/{result.Value.Id}", result.Value)
                : Results.BadRequest(result);
        }).WithName("PairTireRfidTag");

        advancedTiresGroup.MapPost("/rfid-pairings/scan", async (
            int? companyId,
            RecordRfidScanDto dto,
            IValidator<RecordRfidScanDto> validator,
            ITenantContext tenantContext,
            ICurrentUserContext userContext,
            IAdvancedTireRfidService service,
            CancellationToken ct) =>
        {
            if (await ApplyAuthorizedTenantAsync(companyId, tenantContext, userContext, ct) is { } err) return err;
            if (await EndpointTenantResolver.ValidateRequestAsync(validator, dto, ct) is { } verr) return verr;
            var result = await service.CreateRfidGateScanAsync(dto, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result);
        }).WithName("RecordTireRfidGateScan");

        advancedTiresGroup.MapGet("/dismounts", async (
            int? companyId,
            ITenantContext tenantContext,
            ICurrentUserContext userContext,
            IAdvancedTireRfidService service,
            CancellationToken ct) =>
        {
            if (await ApplyAuthorizedTenantAsync(companyId, tenantContext, userContext, ct) is { } err) return err;
            var result = await service.GetDismountRecordsAsync(ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result);
        }).WithName("GetTireDismountRecords");

        advancedTiresGroup.MapPost("/dismounts", async (
            int? companyId,
            CreateTireDismountRecordDto dto,
            IValidator<CreateTireDismountRecordDto> validator,
            ITenantContext tenantContext,
            ICurrentUserContext userContext,
            IAdvancedTireRfidService service,
            CancellationToken ct) =>
        {
            if (await ApplyAuthorizedTenantAsync(companyId, tenantContext, userContext, ct) is { } err) return err;
            if (await EndpointTenantResolver.ValidateRequestAsync(validator, dto, ct) is { } verr) return verr;
            var result = await service.CreateDismountRecordAsync(dto, ct);
            return result.IsSuccess
                ? Results.Created($"/api/v1/advanced-tires/dismounts/{result.Value.Id}", result.Value)
                : Results.BadRequest(result);
        }).WithName("RegisterTireDismountRecord");

        advancedTiresGroup.MapGet("/axle-wear", async (
            int? companyId,
            ITenantContext tenantContext,
            ICurrentUserContext userContext,
            IAdvancedTireRfidService service,
            CancellationToken ct) =>
        {
            if (await ApplyAuthorizedTenantAsync(companyId, tenantContext, userContext, ct) is { } err) return err;
            var result = await service.GetAxleWearAnalysesAsync(ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result);
        }).WithName("GetTireAxleWearAnalyses");

        advancedTiresGroup.MapPost("/axle-wear", async (
            int? companyId,
            CreateTireAxleWearAnalysisDto dto,
            IValidator<CreateTireAxleWearAnalysisDto> validator,
            ITenantContext tenantContext,
            ICurrentUserContext userContext,
            IAdvancedTireRfidService service,
            CancellationToken ct) =>
        {
            if (await ApplyAuthorizedTenantAsync(companyId, tenantContext, userContext, ct) is { } err) return err;
            if (await EndpointTenantResolver.ValidateRequestAsync(validator, dto, ct) is { } verr) return verr;
            var result = await service.PerformAxleWearAnalysisAsync(dto, ct);
            return result.IsSuccess
                ? Results.Created($"/api/v1/advanced-tires/axle-wear/{result.Value.Id}", result.Value)
                : Results.BadRequest(result);
        }).WithName("PerformTireAxleWearAnalysis");

        advancedTiresGroup.MapGet("/casing-evaluations", async (
            int? companyId,
            ITenantContext tenantContext,
            ICurrentUserContext userContext,
            IAdvancedTireRfidService service,
            CancellationToken ct) =>
        {
            if (await ApplyAuthorizedTenantAsync(companyId, tenantContext, userContext, ct) is { } err) return err;
            var result = await service.GetCasingEvaluationsAsync(ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result);
        }).WithName("GetTireCasingEvaluations");

        advancedTiresGroup.MapPost("/casing-evaluations", async (
            int? companyId,
            CreateTireCasingRetreadEvaluationDto dto,
            IValidator<CreateTireCasingRetreadEvaluationDto> validator,
            ITenantContext tenantContext,
            ICurrentUserContext userContext,
            IAdvancedTireRfidService service,
            CancellationToken ct) =>
        {
            if (await ApplyAuthorizedTenantAsync(companyId, tenantContext, userContext, ct) is { } err) return err;
            if (await EndpointTenantResolver.ValidateRequestAsync(validator, dto, ct) is { } verr) return verr;
            var result = await service.EvaluateCasingAsync(dto, ct);
            return result.IsSuccess
                ? Results.Created($"/api/v1/advanced-tires/casing-evaluations/{result.Value.Id}", result.Value)
                : Results.BadRequest(result);
        }).WithName("EvaluateTireCasing");

        advancedTiresGroup.MapGet("/catalogs/conditions", async (
            int? companyId,
            ITenantContext tenantContext,
            ICurrentUserContext userContext,
            IAdvancedTireRfidService service,
            CancellationToken ct) =>
        {
            if (await ApplyAuthorizedTenantAsync(companyId, tenantContext, userContext, ct) is { } err) return err;
            var result = await service.GetConditionsCatalogAsync(ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result);
        }).WithName("GetTireConditionsCatalog");

        advancedTiresGroup.MapPost("/catalogs/conditions", async (
            int? companyId,
            CreateTireConditionCatalogDto dto,
            IValidator<CreateTireConditionCatalogDto> validator,
            ITenantContext tenantContext,
            ICurrentUserContext userContext,
            IAdvancedTireRfidService service,
            CancellationToken ct) =>
        {
            if (await ApplyAuthorizedTenantAsync(companyId, tenantContext, userContext, ct) is { } err) return err;
            if (await EndpointTenantResolver.ValidateRequestAsync(validator, dto, ct) is { } verr) return verr;
            var result = await service.CreateConditionCatalogAsync(dto, ct);
            return result.IsSuccess
                ? Results.Created($"/api/v1/advanced-tires/catalogs/conditions/{result.Value.Id}", result.Value)
                : Results.BadRequest(result);
        }).WithName("CreateTireConditionCatalog");

        advancedTiresGroup.MapGet("/catalogs/entry-conditions/legacy/{id:int}", async (
            int id,
            int? companyId,
            ITenantContext tenantContext,
            ICurrentUserContext userContext,
            IAdvancedTireRfidService service,
            CancellationToken ct) =>
        {
            if (await ApplyAuthorizedTenantAsync(companyId, tenantContext, userContext, ct) is { } err) return err;
            var result = await service.GetEntryConditionByIdLegacyAsync(id, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound(new { error = result.Error });
        }).WithName("AdvancedTires_GetEntryConditionLegacyById");

        advancedTiresGroup.MapPost("/catalogs/entry-conditions/legacy-save", async (
            SaveTireEntryConditionLegacyDto dto,
            IValidator<SaveTireEntryConditionLegacyDto> validator,
            int? companyId,
            ITenantContext tenantContext,
            ICurrentUserContext userContext,
            IAdvancedTireRfidService service,
            CancellationToken ct) =>
        {
            if (await ApplyAuthorizedTenantAsync(companyId, tenantContext, userContext, ct) is { } err) return err;
            if (await EndpointTenantResolver.ValidateRequestAsync(validator, dto, ct) is { } verr) return verr;
            var result = await service.SaveEntryConditionLegacyAsync(dto, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("AdvancedTires_SaveEntryConditionLegacy");

        advancedTiresGroup.MapDelete("/catalogs/entry-conditions/legacy/{id:int}", async (
            int id,
            int? companyId,
            ITenantContext tenantContext,
            ICurrentUserContext userContext,
            IAdvancedTireRfidService service,
            CancellationToken ct) =>
        {
            if (await ApplyAuthorizedTenantAsync(companyId, tenantContext, userContext, ct) is { } err) return err;
            var actor = !string.IsNullOrWhiteSpace(userContext.Username) ? userContext.Username.Trim() : tenantContext.CurrentUser;
            var result = await service.DeleteEntryConditionLegacyAsync(id, actor, ct);
            return result.IsSuccess ? Results.Ok(new { message = result.Value }) : Results.BadRequest(new { error = result.Error });
        }).WithName("AdvancedTires_DeleteEntryConditionLegacy");

        advancedTiresGroup.MapGet("/catalogs/sizes", async (
            int? companyId,
            ITenantContext tenantContext,
            ICurrentUserContext userContext,
            IAdvancedTireRfidService service,
            CancellationToken ct) =>
        {
            if (await ApplyAuthorizedTenantAsync(companyId, tenantContext, userContext, ct) is { } err) return err;
            var result = await service.GetSizesCatalogAsync(ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result);
        }).WithName("GetTireSizesCatalog");

        advancedTiresGroup.MapPost("/catalogs/sizes", async (
            int? companyId,
            CreateTireSizeSpecificationCatalogDto dto,
            IValidator<CreateTireSizeSpecificationCatalogDto> validator,
            ITenantContext tenantContext,
            ICurrentUserContext userContext,
            IAdvancedTireRfidService service,
            CancellationToken ct) =>
        {
            if (await ApplyAuthorizedTenantAsync(companyId, tenantContext, userContext, ct) is { } err) return err;
            if (await EndpointTenantResolver.ValidateRequestAsync(validator, dto, ct) is { } verr) return verr;
            var result = await service.CreateSizeCatalogAsync(dto, ct);
            return result.IsSuccess
                ? Results.Created($"/api/v1/advanced-tires/catalogs/sizes/{result.Value.Id}", result.Value)
                : Results.BadRequest(result);
        }).WithName("CreateTireSizeCatalog");

        advancedTiresGroup.MapGet("/catalogs/damage-types", async (
            int? companyId,
            ITenantContext tenantContext,
            ICurrentUserContext userContext,
            IAdvancedTireRfidService service,
            CancellationToken ct) =>
        {
            if (await ApplyAuthorizedTenantAsync(companyId, tenantContext, userContext, ct) is { } err) return err;
            var result = await service.GetDamageTypesCatalogAsync(ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result);
        }).WithName("GetTireDamageTypesCatalog");

        advancedTiresGroup.MapPost("/catalogs/damage-types", async (
            int? companyId,
            CreateTireDamageTypeCatalogDto dto,
            IValidator<CreateTireDamageTypeCatalogDto> validator,
            ITenantContext tenantContext,
            ICurrentUserContext userContext,
            IAdvancedTireRfidService service,
            CancellationToken ct) =>
        {
            if (await ApplyAuthorizedTenantAsync(companyId, tenantContext, userContext, ct) is { } err) return err;
            if (await EndpointTenantResolver.ValidateRequestAsync(validator, dto, ct) is { } verr) return verr;
            var result = await service.CreateDamageTypeCatalogAsync(dto, ct);
            return result.IsSuccess
                ? Results.Created($"/api/v1/advanced-tires/catalogs/damage-types/{result.Value.Id}", result.Value)
                : Results.BadRequest(result);
        }).WithName("CreateTireDamageTypeCatalog");

        advancedTiresGroup.MapGet("/catalogs/brands", async (
            int? companyId,
            ITenantContext tenantContext,
            ICurrentUserContext userContext,
            IAdvancedTireRfidService service,
            CancellationToken ct) =>
        {
            if (await ApplyAuthorizedTenantAsync(companyId, tenantContext, userContext, ct) is { } err) return err;
            var result = await service.GetBrandsCatalogAsync(ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result);
        }).WithName("GetTireBrandsCatalog");

        advancedTiresGroup.MapPost("/catalogs/brands", async (
            int? companyId,
            CreateTireBrandModelCatalogDto dto,
            IValidator<CreateTireBrandModelCatalogDto> validator,
            ITenantContext tenantContext,
            ICurrentUserContext userContext,
            IAdvancedTireRfidService service,
            CancellationToken ct) =>
        {
            if (await ApplyAuthorizedTenantAsync(companyId, tenantContext, userContext, ct) is { } err) return err;
            if (await EndpointTenantResolver.ValidateRequestAsync(validator, dto, ct) is { } verr) return verr;
            var result = await service.CreateBrandCatalogAsync(dto, ct);
            return result.IsSuccess
                ? Results.Created($"/api/v1/advanced-tires/catalogs/brands/{result.Value.Id}", result.Value)
                : Results.BadRequest(result);
        }).WithName("CreateTireBrandCatalog");

        MapConditionsParity(advancedTiresGroup);

        return app;
    }

    private static async System.Threading.Tasks.Task<IResult?> ApplyAuthorizedTenantAsync(
        int? requestedCompanyId,
        ITenantContext tenantContext,
        ICurrentUserContext userContext,
        CancellationToken ct)
    {
        if (!userContext.IsAuthenticated)
            return Results.Unauthorized();

        var effectiveCompanyId = userContext.CompanyId ?? (tenantContext.CurrentCompanyId > 0 ? tenantContext.CurrentCompanyId : 0);
        if (requestedCompanyId.HasValue && requestedCompanyId.Value > 0 && requestedCompanyId.Value != effectiveCompanyId)
        {
            if (!userContext.IsSuperAdmin && !await userContext.HasCompanyAccessAsync(requestedCompanyId.Value, ct))
                return Results.Json(new { error = "User does not have access to the specified company.", errorCode = "AUTH-403" }, statusCode: StatusCodes.Status403Forbidden);
            effectiveCompanyId = requestedCompanyId.Value;
        }

        if (effectiveCompanyId <= 0)
            return Results.Json(new { error = "Missing or invalid tenant company context.", errorCode = "AUTH-403" }, statusCode: StatusCodes.Status403Forbidden);

        var actor = !string.IsNullOrWhiteSpace(userContext.Username)
            ? userContext.Username.Trim()
            : (!string.IsNullOrWhiteSpace(tenantContext.CurrentUser) ? tenantContext.CurrentUser : "SYSTEM");
        tenantContext.SetTenant(effectiveCompanyId, actor);
        return null;
    }
}
