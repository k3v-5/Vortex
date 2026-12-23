using System.Threading;
using FluentValidation;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Dtos;
using Vortex.Application.Interfaces;
using Vortex.Application.Tenancy;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Api.Endpoints.Billing;

public static partial class CartaPorteAddendaEndpoints
{
    public static IEndpointRouteBuilder MapCartaPorteAddendaEndpoints(this IEndpointRouteBuilder app)
    {
        var cartaPorteGroup = app.MapGroup("/api/v1/carta-porte-addendas")
            .WithTags("Carta Porte 3.1 & Addendas Corporativas");

        cartaPorteGroup.MapGet("/dashboard", async (
            int? companyId, ITenantContext tenantContext,
            ICartaPorteAddendaService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, tenantContext);
            var result = await service.GetDashboardKpisAsync(cid, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result);
        }).WithName("GetCartaPorteDashboard");

        cartaPorteGroup.MapGet("/documents", async (
            int? companyId, ITenantContext tenantContext,
            int? pageNumber,
            int? pageSize,
            string? search,
            CartaPorteStatus? status,
            CartaPorteCfdiType? cfdiType,
            ICartaPorteAddendaService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, tenantContext);
            var result = await service.GetCartaPorteDocumentsAsync(cid, pageNumber ?? 1, pageSize ?? 20, search, status, cfdiType, ct);
            return Results.Ok(result);
        }).WithName("GetCartaPorteDocuments");

        cartaPorteGroup.MapGet("/documents/{id:int}", async (
            int id,
            ICartaPorteAddendaService service,
            CancellationToken ct) =>
        {
            var result = await service.GetCartaPorteByIdAsync(id, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound(result);
        }).WithName("GetCartaPorteById");

        cartaPorteGroup.MapPost("/documents", async (
            CreateCartaPorteDocumentDto dto,
            IValidator<CreateCartaPorteDocumentDto> validator,
            ICartaPorteAddendaService service,
            CancellationToken ct) =>
        {
            var val = await validator.ValidateAsync(dto, ct);
            if (!val.IsValid) return Results.ValidationProblem(val.ToDictionary());

            var result = await service.CreateCartaPorteAsync(dto, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/carta-porte-addendas/documents/{result.Value.Id}", result.Value) : Results.BadRequest(result);
        }).WithName("CreateCartaPorteDocument");

        cartaPorteGroup.MapPost("/documents/{id:int}/cargo-items", async (
            int id,
            AddCargoItemDto dto,
            IValidator<AddCargoItemDto> validator,
            ICartaPorteAddendaService service,
            CancellationToken ct) =>
        {
            var itemDto = dto with { CartaPorteDocumentId = id };
            var val = await validator.ValidateAsync(itemDto, ct);
            if (!val.IsValid) return Results.ValidationProblem(val.ToDictionary());

            var result = await service.CreateCargoItemAsync(itemDto, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/carta-porte-addendas/documents/{id}/cargo-items/{result.Value.Id}", result.Value) : Results.BadRequest(result);
        }).WithName("AddCartaPorteCargoItem");

        cartaPorteGroup.MapPost("/documents/{id:int}/stops", async (
            int id,
            AddLocationStopDto dto,
            IValidator<AddLocationStopDto> validator,
            ICartaPorteAddendaService service,
            CancellationToken ct) =>
        {
            var stopDto = dto with { CartaPorteDocumentId = id };
            var val = await validator.ValidateAsync(stopDto, ct);
            if (!val.IsValid) return Results.ValidationProblem(val.ToDictionary());

            var result = await service.CreateLocationStopAsync(stopDto, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/carta-porte-addendas/documents/{id}/stops/{result.Value.Id}", result.Value) : Results.BadRequest(result);
        }).WithName("AddCartaPorteLocationStop");

        cartaPorteGroup.MapPost("/documents/{id:int}/addenda", async (
            int id,
            AttachCorporateAddendaDto dto,
            IValidator<AttachCorporateAddendaDto> validator,
            ICartaPorteAddendaService service,
            CancellationToken ct) =>
        {
            var addendaDto = dto with { CartaPorteDocumentId = id };
            var val = await validator.ValidateAsync(addendaDto, ct);
            if (!val.IsValid) return Results.ValidationProblem(val.ToDictionary());

            var result = await service.AttachCorporateAddendaAsync(addendaDto, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result);
        }).WithName("AttachCorporateAddenda");

        cartaPorteGroup.MapPost("/documents/{id:int}/stamp", async (
            int id,
            StampCartaPorteDto dto,
            ICartaPorteAddendaService service,
            CancellationToken ct) =>
        {
            var stampDto = dto with { CartaPorteDocumentId = id };
            var result = await service.StampCartaPorteAsync(stampDto, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result);
        }).WithName("StampCartaPorte");

        cartaPorteGroup.MapPost("/documents/{id:int}/cancel", async (
            int id,
            CancelCartaPorteDto dto,
            IValidator<CancelCartaPorteDto> validator,
            ICartaPorteAddendaService service,
            CancellationToken ct) =>
        {
            var cancelDto = dto with { CartaPorteDocumentId = id };
            var val = await validator.ValidateAsync(cancelDto, ct);
            if (!val.IsValid) return Results.ValidationProblem(val.ToDictionary());

            var result = await service.CancelCartaPorteAsync(cancelDto, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result);
        }).WithName("CancelCartaPorte");

        cartaPorteGroup.MapPost("/third-party-validations", async (
            ValidateThirdPartyCartaPorteDto dto,
            IValidator<ValidateThirdPartyCartaPorteDto> validator,
            ICartaPorteAddendaService service,
            CancellationToken ct) =>
        {
            var val = await validator.ValidateAsync(dto, ct);
            if (!val.IsValid) return Results.ValidationProblem(val.ToDictionary());

            var result = await service.ValidateThirdPartyCartaPorteAsync(dto, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/carta-porte-addendas/third-party-validations/{result.Value.Id}", result.Value) : Results.BadRequest(result);
        }).WithName("ValidateThirdPartyCartaPorte");

        cartaPorteGroup.MapPost("/third-party-validations/{id:int}/approve", async (
            int id,
            ApproveThirdPartyCartaPorteDto dto,
            ICartaPorteAddendaService service,
            CancellationToken ct) =>
        {
            var approveDto = dto with { ValidationId = id };
            var result = await service.ApproveThirdPartyCartaPorteAsync(approveDto, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result);
        }).WithName("ApproveThirdPartyCartaPorte");

        cartaPorteGroup.MapGet("/third-party-validations", async (
            int? companyId, ITenantContext tenantContext,
            int? pageNumber,
            int? pageSize,
            string? search,
            ICartaPorteAddendaService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, tenantContext);
            var result = await service.GetThirdPartyValidationsAsync(cid, pageNumber ?? 1, pageSize ?? 20, search, ct);
            return Results.Ok(result);
        }).WithName("GetThirdPartyValidations");

        cartaPorteGroup.MapPost("/mass-download", async (
            MassDownloadRequestDto dto,
            ICartaPorteAddendaService service,
            CancellationToken ct) =>
        {
            var result = await service.GenerateMassDownloadPackageAsync(dto, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result);
        }).WithName("GenerateMassDownloadPackage");

        cartaPorteGroup.MapGet("/addenda-layouts", async (
            int? companyId, ITenantContext tenantContext,
            ICartaPorteAddendaService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, tenantContext);
            var result = await service.GetAddendaLayoutConfigsAsync(cid, ct);
            return Results.Ok(result);
        }).WithName("GetAddendaLayoutConfigs");

        cartaPorteGroup.MapGet("/download/{downloadId}", (string downloadId) =>
        {
            return Results.Ok(new
            {
                downloadId,
                status = "COMPLETED",
                message = "Archivo ZIP emulado con facturas CFDI 4.0, XML, PDF y acuses de timbrado SAT 3.1 descargado satisfactoriamente."
            });
        }).WithName("DownloadMassPackageZip");

        MapD01121MassiveAddendasLegacyParity(cartaPorteGroup);

        return app;
    }

    private static int ResolveCompanyId(int? companyId, ITenantContext ctx) =>
        companyId.HasValue && companyId.Value > 0 ? companyId.Value : (ctx.CurrentCompanyId > 0 ? ctx.CurrentCompanyId : 1);
}
