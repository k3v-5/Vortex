using System.Threading;
using FluentValidation;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Features.IsoQualityAndCompliance.DTOs;
using Vortex.Application.Features.IsoQualityAndCompliance.Services;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Operations;

public static partial class IsoQualityComplianceEndpoints
{
    public static IEndpointRouteBuilder MapIsoQualityComplianceEndpoints(this IEndpointRouteBuilder app)
    {
        var isoQualityComplianceGroup = app.MapGroup("/api/v1/iso-quality-compliance").WithTags("ISO Quality & Compliance");

        isoQualityComplianceGroup.MapGet("/dashboard-summary", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext, IIsoQualityAndComplianceService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var result = await service.GetIsoQualitySummaryKpiAsync(cid, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("IsoQualityCompliance_GetDashboardSummary");

        isoQualityComplianceGroup.MapGet("/archive-locations", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromQuery] int pageNumber,
            [FromQuery] int pageSize,
            ITenantContext tenantContext, IIsoQualityAndComplianceService service,
            CancellationToken ct) =>
        {
            var cid = companyId ?? companyIdHeader ?? 0;
            var page = pageNumber > 0 ? pageNumber : 1;
            var size = pageSize > 0 ? pageSize : 20;
            var result = await service.GetArchiveLocationsPagedAsync(cid, page, size, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("IsoQualityCompliance_GetArchiveLocationsPaged");

        isoQualityComplianceGroup.MapPost("/archive-locations", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromBody] CreateArchiveLocationRequest request,
            ITenantContext tenantContext, IIsoQualityAndComplianceService service,
            IValidator<CreateArchiveLocationRequest> validator,
            CancellationToken ct) =>
        {
            var cid = companyId ?? companyIdHeader ?? request.CompanyId;
            if (request.CompanyId <= 0)
                request = request with { CompanyId = cid };

            var val = await validator.ValidateAsync(request, ct);
            if (!val.IsValid)
                return Results.BadRequest(new { errors = val.Errors.Select(e => e.ErrorMessage) });

            var result = await service.CreateArchiveLocationAsync(request, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/iso-quality-compliance/archive-locations/{result.Value.Id}", result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("IsoQualityCompliance_CreateArchiveLocation");

        isoQualityComplianceGroup.MapGet("/permissions", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromQuery] int? userId,
            [FromQuery] int pageNumber,
            [FromQuery] int pageSize,
            ITenantContext tenantContext, IIsoQualityAndComplianceService service,
            CancellationToken ct) =>
        {
            var cid = companyId ?? companyIdHeader ?? 0;
            var page = pageNumber > 0 ? pageNumber : 1;
            var size = pageSize > 0 ? pageSize : 20;
            var result = await service.GetDocumentPermissionsPagedAsync(cid, userId, null, page, size, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("IsoQualityCompliance_GetPermissionsPaged");

        isoQualityComplianceGroup.MapPost("/permissions", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromBody] GrantDocumentPermissionRequest request,
            ITenantContext tenantContext, IIsoQualityAndComplianceService service,
            IValidator<GrantDocumentPermissionRequest> validator,
            CancellationToken ct) =>
        {
            var cid = companyId ?? companyIdHeader ?? request.CompanyId;
            if (request.CompanyId <= 0)
                request = request with { CompanyId = cid };

            var val = await validator.ValidateAsync(request, ct);
            if (!val.IsValid)
                return Results.BadRequest(new { errors = val.Errors.Select(e => e.ErrorMessage) });

            var result = await service.GrantDocumentPermissionAsync(request, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/iso-quality-compliance/permissions/{result.Value.Id}", result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("IsoQualityCompliance_GrantPermission");

        isoQualityComplianceGroup.MapGet("/delivery-estimates", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromQuery] int? orderId,
            [FromQuery] int pageNumber,
            [FromQuery] int pageSize,
            ITenantContext tenantContext, IIsoQualityAndComplianceService service,
            CancellationToken ct) =>
        {
            var cid = companyId ?? companyIdHeader ?? 0;
            var page = pageNumber > 0 ? pageNumber : 1;
            var size = pageSize > 0 ? pageSize : 20;
            var result = await service.GetDeliveryEstimatesPagedAsync(cid, orderId, page, size, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("IsoQualityCompliance_GetDeliveryEstimatesPaged");

        isoQualityComplianceGroup.MapPost("/delivery-estimates", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromBody] EstimateDeliveryDateRequest request,
            ITenantContext tenantContext, IIsoQualityAndComplianceService service,
            IValidator<EstimateDeliveryDateRequest> validator,
            CancellationToken ct) =>
        {
            var cid = companyId ?? companyIdHeader ?? request.CompanyId;
            if (request.CompanyId <= 0)
                request = request with { CompanyId = cid };

            var val = await validator.ValidateAsync(request, ct);
            if (!val.IsValid)
                return Results.BadRequest(new { errors = val.Errors.Select(e => e.ErrorMessage) });

            var result = await service.EstimateDeliveryDateAsync(request, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/iso-quality-compliance/delivery-estimates/{result.Value.Id}", result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("IsoQualityCompliance_EstimateDeliveryDate");

        isoQualityComplianceGroup.MapGet("/volumetric-parameters", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromQuery] int pageNumber,
            [FromQuery] int pageSize,
            ITenantContext tenantContext, IIsoQualityAndComplianceService service,
            CancellationToken ct) =>
        {
            var cid = companyId ?? companyIdHeader ?? 0;
            var page = pageNumber > 0 ? pageNumber : 1;
            var size = pageSize > 0 ? pageSize : 20;
            var result = await service.GetVolumetricParametersPagedAsync(cid, page, size, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("IsoQualityCompliance_GetVolumetricParametersPaged");

        isoQualityComplianceGroup.MapPost("/volumetric-parameters", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromBody] CreateVolumetricParameterRequest request,
            ITenantContext tenantContext, IIsoQualityAndComplianceService service,
            IValidator<CreateVolumetricParameterRequest> validator,
            CancellationToken ct) =>
        {
            var cid = companyId ?? companyIdHeader ?? request.CompanyId;
            if (request.CompanyId <= 0)
                request = request with { CompanyId = cid };

            var val = await validator.ValidateAsync(request, ct);
            if (!val.IsValid)
                return Results.BadRequest(new { errors = val.Errors.Select(e => e.ErrorMessage) });

            var result = await service.CreateVolumetricParameterAsync(request, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/iso-quality-compliance/volumetric-parameters/{result.Value.Id}", result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("IsoQualityCompliance_CreateVolumetricParameter");

        isoQualityComplianceGroup.MapGet("/dynamic-configs", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromQuery] int userId,
            [FromQuery] string screenKey,
            ITenantContext tenantContext, IIsoQualityAndComplianceService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var result = await service.GetDynamicControlConfigsAsync(cid, userId, screenKey, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("IsoQualityCompliance_GetDynamicConfigs");

        isoQualityComplianceGroup.MapPost("/dynamic-configs", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromBody] SaveDynamicControlConfigRequest request,
            ITenantContext tenantContext, IIsoQualityAndComplianceService service,
            IValidator<SaveDynamicControlConfigRequest> validator,
            CancellationToken ct) =>
        {
            var cid = companyId ?? companyIdHeader ?? request.CompanyId;
            if (request.CompanyId <= 0)
                request = request with { CompanyId = cid };

            var val = await validator.ValidateAsync(request, ct);
            if (!val.IsValid)
                return Results.BadRequest(new { errors = val.Errors.Select(e => e.ErrorMessage) });

            var result = await service.UpdateDynamicControlConfigAsync(request, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/iso-quality-compliance/dynamic-configs/{result.Value.Id}", result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("IsoQualityCompliance_SaveDynamicConfig");

        isoQualityComplianceGroup.MapGet("/delivery-locations", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromQuery] int pageNumber,
            [FromQuery] int pageSize,
            ITenantContext tenantContext, IIsoQualityAndComplianceService service,
            CancellationToken ct) =>
        {
            var cid = companyId ?? companyIdHeader ?? 0;
            var page = pageNumber > 0 ? pageNumber : 1;
            var size = pageSize > 0 ? pageSize : 20;
            var result = await service.GetDeliveryLocationsQualityPagedAsync(cid, page, size, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("IsoQualityCompliance_GetDeliveryLocationsPaged");

        isoQualityComplianceGroup.MapPost("/delivery-locations", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromBody] CreateDeliveryLocationQualityRequest request,
            ITenantContext tenantContext, IIsoQualityAndComplianceService service,
            IValidator<CreateDeliveryLocationQualityRequest> validator,
            CancellationToken ct) =>
        {
            var cid = companyId ?? companyIdHeader ?? request.CompanyId;
            if (request.CompanyId <= 0)
                request = request with { CompanyId = cid };

            var val = await validator.ValidateAsync(request, ct);
            if (!val.IsValid)
                return Results.BadRequest(new { errors = val.Errors.Select(e => e.ErrorMessage) });

            var result = await service.CreateDeliveryLocationQualityAsync(request, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/iso-quality-compliance/delivery-locations/{result.Value.Id}", result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("IsoQualityCompliance_CreateDeliveryLocation");

        isoQualityComplianceGroup.MapGet("/uncontrolled-copies", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromQuery] int? isoDocumentId,
            [FromQuery] int pageNumber,
            [FromQuery] int pageSize,
            ITenantContext tenantContext, IIsoQualityAndComplianceService service,
            CancellationToken ct) =>
        {
            var cid = companyId ?? companyIdHeader ?? 0;
            var page = pageNumber > 0 ? pageNumber : 1;
            var size = pageSize > 0 ? pageSize : 20;
            var result = await service.GetUncontrolledCopiesPagedAsync(cid, isoDocumentId, page, size, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("IsoQualityCompliance_GetUncontrolledCopiesPaged");

        isoQualityComplianceGroup.MapPost("/uncontrolled-copies", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromBody] IssueUncontrolledPrintedCopyRequest request,
            ITenantContext tenantContext, IIsoQualityAndComplianceService service,
            IValidator<IssueUncontrolledPrintedCopyRequest> validator,
            CancellationToken ct) =>
        {
            var cid = companyId ?? companyIdHeader ?? request.CompanyId;
            if (request.CompanyId <= 0)
                request = request with { CompanyId = cid };

            var val = await validator.ValidateAsync(request, ct);
            if (!val.IsValid)
                return Results.BadRequest(new { errors = val.Errors.Select(e => e.ErrorMessage) });

            var result = await service.IssueUncontrolledCopyAsync(request, "SISTEMA_CALIDAD_VORTEX", ct);
            return result.IsSuccess ? Results.Created($"/api/v1/iso-quality-compliance/uncontrolled-copies/{result.Value.Id}", result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("IsoQualityCompliance_IssueUncontrolledCopy");

        MapWave09IsoPickEndpoints(isoQualityComplianceGroup);
        MapWave10IsoPickEndpoints(isoQualityComplianceGroup);

        return app;
    }

    private static int ResolveCompanyId(int? companyId, int? companyIdHeader, ITenantContext ctx) =>
        companyId ?? companyIdHeader ?? (ctx.CurrentCompanyId > 0 ? ctx.CurrentCompanyId : 1);
}
