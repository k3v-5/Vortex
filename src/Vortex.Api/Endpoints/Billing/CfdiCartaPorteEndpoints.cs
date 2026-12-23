using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Features.BillingCartaPorte.Dtos;
using Vortex.Application.Features.BillingCartaPorte.Services;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Billing;

public static partial class CfdiCartaPorteEndpoints
{
    public static IEndpointRouteBuilder MapCfdiCartaPorteEndpoints(this IEndpointRouteBuilder app)
    {
        var cfdiCartaPorteGroup = app.MapGroup("/api/v1/billing-logistics/carta-porte")
            .WithTags("CfdiCartaPorte");

        cfdiCartaPorteGroup.MapGet("/documents", async (
            int? companyId, ITenantContext tenantContext,
            string? searchTerm,
            string? status,
            int? pageNumber,
            int? pageSize,
            ICfdiCartaPorteService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, tenantContext);
            var result = await service.GetCartaPorteDocumentsAsync(cid, searchTerm, status, pageNumber ?? 1, pageSize ?? 10, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("CfdiCartaPorte_GetDocuments");

        cfdiCartaPorteGroup.MapGet("/documents/{id:int}", async (
            int id, int? companyId, ITenantContext tenantContext, ICfdiCartaPorteService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, tenantContext);
            var result = await service.GetCartaPorteDocumentByIdAsync(cid, id, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound(result.Error);
        }).WithName("CfdiCartaPorte_GetDocumentById");

        cfdiCartaPorteGroup.MapPost("/documents", async (
            CreateCfdiCartaPorteRequest request,
            ICfdiCartaPorteService service,
            CancellationToken ct) =>
        {
            var result = await service.CreateCartaPorteDocumentAsync(request, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/billing-logistics/carta-porte/documents/{result.Value!.Id}", result.Value) : Results.BadRequest(result.Error);
        }).WithName("CfdiCartaPorte_CreateDocument");

        cfdiCartaPorteGroup.MapPost("/documents/{id:int}/stamp", async (
            int id, int? companyId, ITenantContext tenantContext, ICfdiCartaPorteService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, tenantContext);
            var result = await service.StampCartaPorteFiscalAsync(cid, id, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("CfdiCartaPorte_StampDocument");

        cfdiCartaPorteGroup.MapPost("/cancel", async (
            CancelCartaPorteFiscalRequest request,
            ICfdiCartaPorteService service,
            CancellationToken ct) =>
        {
            var result = await service.CancelCartaPorteFiscalAsync(request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("CfdiCartaPorte_CancelDocument");

        cfdiCartaPorteGroup.MapGet("/documents/{id:int}/print", async (
            int id, int? companyId, ITenantContext tenantContext, ICfdiCartaPorteService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, tenantContext);
            var result = await service.GetPrintableRepresentationAsync(cid, id, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound(result.Error);
        }).WithName("CfdiCartaPorte_GetPrintableRepresentation");

        cfdiCartaPorteGroup.MapGet("/instruction-letters", async (
            int? companyId, ITenantContext tenantContext,
            string? searchTerm,
            int? pageNumber,
            int? pageSize,
            ICfdiCartaPorteService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, tenantContext);
            var result = await service.GetInstructionLettersAsync(cid, searchTerm, pageNumber ?? 1, pageSize ?? 10, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("CfdiCartaPorte_GetInstructionLetters");

        cfdiCartaPorteGroup.MapPost("/instruction-letters", async (
            CreateInstructionLetterRequest request,
            ICfdiCartaPorteService service,
            CancellationToken ct) =>
        {
            var result = await service.CreateInstructionLetterAsync(request, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/billing-logistics/carta-porte/instruction-letters/{result.Value!.Id}", result.Value) : Results.BadRequest(result.Error);
        }).WithName("CfdiCartaPorte_CreateInstructionLetter");

        cfdiCartaPorteGroup.MapGet("/damage-records", async (
            int? companyId, ITenantContext tenantContext,
            string? searchTerm,
            int? pageNumber,
            int? pageSize,
            ICfdiCartaPorteService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, tenantContext);
            var result = await service.GetTransitDamageRecordsAsync(cid, searchTerm, pageNumber ?? 1, pageSize ?? 10, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("CfdiCartaPorte_GetDamageRecords");

        cfdiCartaPorteGroup.MapPost("/damage-records", async (
            CreateTransitDamageRecordRequest request,
            ICfdiCartaPorteService service,
            CancellationToken ct) =>
        {
            var result = await service.CreateTransitDamageRecordAsync(request, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/billing-logistics/carta-porte/damage-records/{result.Value!.Id}", result.Value) : Results.BadRequest(result.Error);
        }).WithName("CfdiCartaPorte_CreateDamageRecord");

        cfdiCartaPorteGroup.MapGet("/damage-codes", async (
            ICfdiCartaPorteService service,
            CancellationToken ct) =>
        {
            var result = await service.GetDamageCatalogCodesAsync(ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("CfdiCartaPorte_GetDamageCodes");

        MapD01194CartaPorteReportsLegacyParity(cfdiCartaPorteGroup);
        MapWave15CartaPorteOtherEndpoints(cfdiCartaPorteGroup);
        MapWave16CartaPorteOtherEndpoints(cfdiCartaPorteGroup);

        return app;
    }

    private static int ResolveCompanyId(int? companyId, ITenantContext ctx) =>
        companyId.HasValue && companyId.Value > 0 ? companyId.Value : (ctx.CurrentCompanyId > 0 ? ctx.CurrentCompanyId : 1);
}
