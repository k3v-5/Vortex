using System.Threading;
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
    public static IEndpointRouteBuilder MapBeneficiaryMasterEndpoints(this IEndpointRouteBuilder app)
    {
        var beneficiaryMasterGroup = app.MapGroup("/api/v1/accounts-payable/beneficiaries")
            .WithTags("BeneficiaryMaster");

        beneficiaryMasterGroup.MapGet("/", async (
            [FromQuery] string? search,
            [FromQuery] string? status,
            [FromQuery] int? companyId,
            [FromQuery] int? page,
            [FromQuery] int? pageSize,
            ITenantContext tenantContext, IBeneficiaryMasterService service,
            CancellationToken ct) =>
        {
            var result = await service.GetBeneficiariesAsync(ResolveCompanyId(companyId, tenantContext), search, status, page ?? 1, pageSize ?? 20, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("BeneficiaryMaster_GetBeneficiaries");

        beneficiaryMasterGroup.MapGet("/{id:int}", async (
            int id,
            [FromQuery] int? companyId,
            ITenantContext tenantContext, IBeneficiaryMasterService service,
            CancellationToken ct) =>
        {
            var result = await service.GetBeneficiaryByIdAsync(id, ResolveCompanyId(companyId, tenantContext), ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound(result.Error);
        }).WithName("BeneficiaryMaster_GetById");

        beneficiaryMasterGroup.MapGet("/rfc/{taxId}", async (
            string taxId,
            [FromQuery] int? companyId,
            ITenantContext tenantContext, IBeneficiaryMasterService service,
            CancellationToken ct) =>
        {
            var result = await service.GetBeneficiaryByTaxIdAsync(taxId, ResolveCompanyId(companyId, tenantContext), ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound(result.Error);
        }).WithName("BeneficiaryMaster_GetByTaxId");

        beneficiaryMasterGroup.MapPost("/", async (
            CreateBeneficiaryMasterRequest request,
            ITenantContext tenantContext, IBeneficiaryMasterService service,
            CancellationToken ct) =>
        {
            var result = await service.CreateBeneficiaryAsync(request, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/accounts-payable/beneficiaries/{result.Value!.Id}", result.Value) : Results.BadRequest(result.Error);
        }).WithName("BeneficiaryMaster_Create");

        beneficiaryMasterGroup.MapPut("/{id:int}", async (
            int id,
            UpdateBeneficiaryMasterRequest request,
            ITenantContext tenantContext, IBeneficiaryMasterService service,
            CancellationToken ct) =>
        {
            if (id != request.Id)
                return Results.BadRequest("El ID de la ruta no coincide con el ID de la solicitud.");

            var result = await service.UpdateBeneficiaryAsync(request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("BeneficiaryMaster_Update");

        beneficiaryMasterGroup.MapDelete("/{id:int}", async (
            int id,
            [FromQuery] int? companyId,
            ITenantContext tenantContext, IBeneficiaryMasterService service,
            CancellationToken ct) =>
        {
            var result = await service.DeleteBeneficiaryAsync(id, ResolveCompanyId(companyId, tenantContext), ct);
            return result.IsSuccess ? Results.Ok(new { message = "Beneficiario eliminado exitosamente." }) : Results.BadRequest(result.Error);
        }).WithName("BeneficiaryMaster_Delete");

        beneficiaryMasterGroup.MapPost("/bank-accounts", async (
            CreateBeneficiaryBankAccountRequest request,
            ITenantContext tenantContext, IBeneficiaryMasterService service,
            CancellationToken ct) =>
        {
            var result = await service.CreateBankAccountAsync(request, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/accounts-payable/beneficiaries/bank-accounts/{result.Value!.Id}", result.Value) : Results.BadRequest(result.Error);
        }).WithName("BeneficiaryMaster_AddBankAccount");

        beneficiaryMasterGroup.MapPost("/bank-accounts/verify", async (
            VerifyBeneficiaryBankAccountRequest request,
            ITenantContext tenantContext, IBeneficiaryMasterService service,
            CancellationToken ct) =>
        {
            var result = await service.VerifyBankAccountAsync(request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("BeneficiaryMaster_VerifyBankAccount");

        beneficiaryMasterGroup.MapPost("/contacts", async (
            CreateBeneficiaryContactRequest request,
            ITenantContext tenantContext, IBeneficiaryMasterService service,
            CancellationToken ct) =>
        {
            var result = await service.CreateContactAsync(request, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/accounts-payable/beneficiaries/contacts/{result.Value!.Id}", result.Value) : Results.BadRequest(result.Error);
        }).WithName("BeneficiaryMaster_AddContact");

        beneficiaryMasterGroup.MapPost("/documents", async (
            CreateBeneficiaryDocumentRequest request,
            ITenantContext tenantContext, IBeneficiaryMasterService service,
            CancellationToken ct) =>
        {
            var result = await service.CreateDocumentAsync(request, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/accounts-payable/beneficiaries/documents/{result.Value!.Id}", result.Value) : Results.BadRequest(result.Error);
        }).WithName("BeneficiaryMaster_AddDocument");

        beneficiaryMasterGroup.MapPost("/tax-status", async (
            ValidateBeneficiaryTaxStatusRequest request,
            ITenantContext tenantContext, IBeneficiaryMasterService service,
            CancellationToken ct) =>
        {
            var result = await service.ValidateTaxStatusAsync(request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("BeneficiaryMaster_ValidateTaxStatus");

        beneficiaryMasterGroup.MapGet("/{beneficiaryId:int}/route-rates", async (
            int beneficiaryId,
            [FromQuery] int? companyId,
            ITenantContext tenantContext, IBeneficiaryMasterService service,
            CancellationToken ct) =>
        {
            var result = await service.GetRouteRatesAsync(beneficiaryId, ResolveCompanyId(companyId, tenantContext), ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("BeneficiaryMaster_GetRouteRates");

        beneficiaryMasterGroup.MapPost("/route-rates", async (
            CreateBeneficiaryRouteRateRequest request,
            ITenantContext tenantContext, IBeneficiaryMasterService service,
            CancellationToken ct) =>
        {
            var result = await service.CreateRouteRateAsync(request, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/accounts-payable/beneficiaries/{request.BeneficiaryId}/route-rates/{result.Value!.Id}", result.Value) : Results.BadRequest(result.Error);
        }).WithName("BeneficiaryMaster_CreateRouteRate");

        beneficiaryMasterGroup.MapDelete("/{beneficiaryId:int}/route-rates/{id:int}", async (
            int beneficiaryId,
            int id,
            [FromQuery] int? companyId,
            ITenantContext tenantContext, IBeneficiaryMasterService service,
            CancellationToken ct) =>
        {
            var result = await service.DeleteRouteRateAsync(id, beneficiaryId, ResolveCompanyId(companyId, tenantContext), ct);
            return result.IsSuccess ? Results.Ok(new { message = "Tramo/tarifa eliminado exitosamente." }) : Results.BadRequest(result.Error);
        }).WithName("BeneficiaryMaster_DeleteRouteRate");

        MapContactClassificationsParity(beneficiaryMasterGroup);
        MapCommercialClientsParity(beneficiaryMasterGroup);
        MapContactMailPreferencesParity(beneficiaryMasterGroup);
        MapBankAccountsParity(beneficiaryMasterGroup);
        MapBranchesLegacyParity(beneficiaryMasterGroup);
        MapD01108SupplierTypesLegacyParity(beneficiaryMasterGroup);
        MapWave08BeneficiariesPickEndpoints(beneficiaryMasterGroup);

        return app;
    }

    private static int ResolveCompanyId(int? companyId, ITenantContext ctx) =>
        companyId.HasValue && companyId.Value > 0 ? companyId.Value : (ctx.CurrentCompanyId > 0 ? ctx.CurrentCompanyId : 1);
}
