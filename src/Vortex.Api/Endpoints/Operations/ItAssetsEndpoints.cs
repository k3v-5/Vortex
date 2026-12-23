using System.Linq;
using System.Threading;
using FluentValidation;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Features.ItAssets.DTOs;
using Vortex.Application.Features.ItAssets.Services;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Operations;

public static partial class ItAssetsEndpoints
{
    public static IEndpointRouteBuilder MapItAssetsEndpoints(this IEndpointRouteBuilder app)
    {
        var itAssetsGroup = app.MapGroup("/api/v1/it-assets").WithTags("IT Assets Management");

        itAssetsGroup.MapGet("/kpis", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext, IItAssetsService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var result = await service.GetKpisAsync(cid, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("ItAssets_GetKpis");

        itAssetsGroup.MapGet("/computers", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromQuery] string? filter,
            [FromQuery] string? status,
            ITenantContext tenantContext, IItAssetsService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var result = await service.GetComputerAssetsAsync(cid, filter, status, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("ItAssets_GetComputers");

        itAssetsGroup.MapGet("/computers/{id:int}", async (
            [FromRoute] int id,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext, IItAssetsService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var result = await service.GetComputerAssetByIdAsync(id, cid, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound(new { error = result.Error });
        }).WithName("ItAssets_GetComputerById");

        itAssetsGroup.MapPost("/computers", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromBody] CreateComputerAssetRequest request,
            IValidator<CreateComputerAssetRequest> validator,
            ITenantContext tenantContext, IItAssetsService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var validation = await validator.ValidateAsync(request, ct);
            if (!validation.IsValid)
                return Results.BadRequest(new { errors = validation.Errors.Select(e => e.ErrorMessage) });

            var result = await service.CreateComputerAssetAsync(request, cid, ct);
            return result.IsSuccess
                ? Results.Created($"/api/v1/it-assets/computers/{result.Value.Id}", result.Value)
                : Results.BadRequest(new { error = result.Error });
        }).WithName("ItAssets_CreateComputer");

        itAssetsGroup.MapPut("/computers/{id:int}", async (
            [FromRoute] int id,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromBody] UpdateComputerAssetRequest request,
            ITenantContext tenantContext, IItAssetsService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var result = await service.UpdateComputerAssetAsync(id, request, cid, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("ItAssets_UpdateComputer");

        itAssetsGroup.MapGet("/accessories", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromQuery] string? accessoryType,
            [FromQuery] string? status,
            ITenantContext tenantContext, IItAssetsService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var result = await service.GetComputerAccessoriesAsync(cid, accessoryType, status, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("ItAssets_GetAccessories");

        itAssetsGroup.MapPost("/accessories", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromBody] CreateComputerAccessoryRequest request,
            IValidator<CreateComputerAccessoryRequest> validator,
            ITenantContext tenantContext, IItAssetsService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var validation = await validator.ValidateAsync(request, ct);
            if (!validation.IsValid)
                return Results.BadRequest(new { errors = validation.Errors.Select(e => e.ErrorMessage) });

            var result = await service.CreateComputerAccessoryAsync(request, cid, ct);
            return result.IsSuccess
                ? Results.Created($"/api/v1/it-assets/accessories/{result.Value.Id}", result.Value)
                : Results.BadRequest(new { error = result.Error });
        }).WithName("ItAssets_CreateAccessory");

        itAssetsGroup.MapGet("/assignments", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromQuery] int? workerId,
            [FromQuery] string? status,
            ITenantContext tenantContext, IItAssetsService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var result = await service.GetComputerAssignmentsAsync(cid, workerId, status, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("ItAssets_GetAssignments");

        itAssetsGroup.MapPost("/assignments", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromBody] AssignComputerAssetRequest request,
            IValidator<AssignComputerAssetRequest> validator,
            ITenantContext tenantContext, IItAssetsService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var validation = await validator.ValidateAsync(request, ct);
            if (!validation.IsValid)
                return Results.BadRequest(new { errors = validation.Errors.Select(e => e.ErrorMessage) });

            var result = await service.AssignComputerAssetAsync(request, cid, ct);
            return result.IsSuccess
                ? Results.Created($"/api/v1/it-assets/assignments/{result.Value.Id}", result.Value)
                : Results.BadRequest(new { error = result.Error });
        }).WithName("ItAssets_AssignComputer");

        itAssetsGroup.MapPost("/assignments/{id:int}/return", async (
            [FromRoute] int id,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromBody] ReturnComputerAssetRequest request,
            ITenantContext tenantContext, IItAssetsService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var result = await service.ReturnComputerAssetAsync(id, request, cid, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("ItAssets_ReturnComputer");

        itAssetsGroup.MapGet("/types", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext, IItAssetsService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var result = await service.GetComputerTypesAsync(cid, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("ItAssets_GetTypes");

        itAssetsGroup.MapPost("/types", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromBody] CreateComputerTypeRequest request,
            IValidator<CreateComputerTypeRequest> validator,
            ITenantContext tenantContext, IItAssetsService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var validation = await validator.ValidateAsync(request, ct);
            if (!validation.IsValid)
                return Results.BadRequest(new { errors = validation.Errors.Select(e => e.ErrorMessage) });

            var result = await service.CreateComputerTypeAsync(request, cid, ct);
            return result.IsSuccess
                ? Results.Created($"/api/v1/it-assets/types/{result.Value.Id}", result.Value)
                : Results.BadRequest(new { error = result.Error });
        }).WithName("ItAssets_CreateType");

        itAssetsGroup.MapGet("/vehicle-tech", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromQuery] int? unitId,
            ITenantContext tenantContext, IItAssetsService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var result = await service.GetVehicleTechAccessoriesAsync(cid, unitId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("ItAssets_GetVehicleTech");

        itAssetsGroup.MapPost("/vehicle-tech", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromBody] InstallVehicleTechAccessoryRequest request,
            IValidator<InstallVehicleTechAccessoryRequest> validator,
            ITenantContext tenantContext, IItAssetsService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var validation = await validator.ValidateAsync(request, ct);
            if (!validation.IsValid)
                return Results.BadRequest(new { errors = validation.Errors.Select(e => e.ErrorMessage) });

            var result = await service.InstallVehicleTechAccessoryAsync(request, cid, ct);
            return result.IsSuccess
                ? Results.Created($"/api/v1/it-assets/vehicle-tech/{result.Value.Id}", result.Value)
                : Results.BadRequest(new { error = result.Error });
        }).WithName("ItAssets_InstallVehicleTech");

        itAssetsGroup.MapGet("/invoices", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext, IItAssetsService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var result = await service.GetAssetInvoicesAsync(cid, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("ItAssets_GetInvoices");

        itAssetsGroup.MapPost("/invoices", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromBody] CreateAssetInvoiceRecordRequest request,
            IValidator<CreateAssetInvoiceRecordRequest> validator,
            ITenantContext tenantContext, IItAssetsService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var validation = await validator.ValidateAsync(request, ct);
            if (!validation.IsValid)
                return Results.BadRequest(new { errors = validation.Errors.Select(e => e.ErrorMessage) });

            var result = await service.CreateAssetInvoiceAsync(request, cid, ct);
            return result.IsSuccess
                ? Results.Created($"/api/v1/it-assets/invoices/{result.Value.Id}", result.Value)
                : Results.BadRequest(new { error = result.Error });
        }).WithName("ItAssets_CreateInvoice");

        itAssetsGroup.MapGet("/vault-files", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromQuery] string? purpose,
            ITenantContext tenantContext, IItAssetsService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var result = await service.GetVaultFilesAsync(cid, purpose, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("ItAssets_GetVaultFiles");

        itAssetsGroup.MapPost("/vault-files", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromBody] RegisterVaultFileRequest request,
            IValidator<RegisterVaultFileRequest> validator,
            ITenantContext tenantContext, IItAssetsService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var validation = await validator.ValidateAsync(request, ct);
            if (!validation.IsValid)
                return Results.BadRequest(new { errors = validation.Errors.Select(e => e.ErrorMessage) });

            var result = await service.CreateVaultFileAsync(request, cid, ct);
            return result.IsSuccess
                ? Results.Created($"/api/v1/it-assets/vault-files/{result.Value.Id}", result.Value)
                : Results.BadRequest(new { error = result.Error });
        }).WithName("ItAssets_RegisterVaultFile");

        itAssetsGroup.MapPost("/tokens/generate", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromBody] GenerateSecurityTokenRequest request,
            IValidator<GenerateSecurityTokenRequest> validator,
            ITenantContext tenantContext, IItAssetsService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var validation = await validator.ValidateAsync(request, ct);
            if (!validation.IsValid)
                return Results.BadRequest(new { errors = validation.Errors.Select(e => e.ErrorMessage) });

            var result = await service.GenerateSecurityTokenAsync(request, cid, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("ItAssets_GenerateToken");

        itAssetsGroup.MapPost("/tokens/validate", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromBody] ValidateSecurityTokenRequest request,
            ITenantContext tenantContext, IItAssetsService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var result = await service.ValidateSecurityTokenAsync(request, cid, ct);
            return result.IsSuccess ? Results.Ok(new { isValid = result.Value }) : Results.BadRequest(new { error = result.Error });
        }).WithName("ItAssets_ValidateToken");

        itAssetsGroup.MapItAssetsComputerEquipmentLegacyEndpoints();
        itAssetsGroup.MapItAssetsComputerAssignmentsLegacyEndpoints();
        itAssetsGroup.MapItAssetsD01106ComputerTypesLegacyEndpoints();

        MapWave10ItAssetsPickEndpoints(itAssetsGroup);

        return app;
    }

    private static int ResolveCompanyId(int? companyId, int? companyIdHeader, ITenantContext ctx) =>
        companyId ?? companyIdHeader ?? (ctx.CurrentCompanyId > 0 ? ctx.CurrentCompanyId : 1);
}
