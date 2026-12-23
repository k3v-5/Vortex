using System.Collections.Generic;
using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Dtos;
using Vortex.Application.Interfaces;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Credit;

public static class LegalDebtCollectionEndpoints
{
    public static IEndpointRouteBuilder MapLegalDebtCollectionEndpoints(this IEndpointRouteBuilder app)
    {
        var legalCollectionGroup = app.MapGroup("/api/v1/legal-collection").WithTags("LegalDebtCollection");

        legalCollectionGroup.MapGet("/kpis", async (int? companyId, ITenantContext tenantContext, ILegalDebtCollectionService service, CancellationToken ct) =>
        {
            var result = await service.GetKpisAsync(ResolveCompanyId(companyId, tenantContext), ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("LegalCollection_GetKpis");

        legalCollectionGroup.MapGet("/litigation-cases", async (int? companyId, int? page, int? pageSize, string? search, string? stage, ITenantContext tenantContext, ILegalDebtCollectionService service, CancellationToken ct) =>
        {
            var paged = await service.GetLitigationCasesAsync(ResolveCompanyId(companyId, tenantContext), page ?? 1, pageSize ?? 20, search, stage, ct);
            return Results.Ok(paged);
        }).WithName("LegalCollection_GetLitigationCases");

        legalCollectionGroup.MapGet("/litigation-cases/{id:int}", async (int id, ITenantContext tenantContext, ILegalDebtCollectionService service, CancellationToken ct) =>
        {
            var result = await service.GetLitigationCaseByIdAsync(id, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound(new { error = result.Error });
        }).WithName("LegalCollection_GetLitigationCaseById");

        legalCollectionGroup.MapPost("/litigation-cases", async (int? companyId, CreateLitigationCaseRequest request, ITenantContext tenantContext, ILegalDebtCollectionService service, CancellationToken ct) =>
        {
            var result = await service.CreateLitigationCaseAsync(ResolveCompanyId(companyId, tenantContext), request, ct);
            return result.IsSuccess 
                ? Results.Created($"/api/v1/legal-collection/litigation-cases/{result.Value!.Id}", result.Value) 
                : Results.BadRequest(new { error = result.Error });
        }).WithName("LegalCollection_CreateLitigationCase");

        legalCollectionGroup.MapPost("/litigation-cases/{id:int}/update-stage", async (int id, UpdateLitigationStageRequest request, ITenantContext tenantContext, ILegalDebtCollectionService service, CancellationToken ct) =>
        {
            var result = await service.UpdateLitigationStageAsync(id, request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("LegalCollection_UpdateLitigationStage");

        legalCollectionGroup.MapPost("/litigation-cases/{id:int}/attach-invoices", async (int id, List<AttachInvoiceItemDto> invoices, ITenantContext tenantContext, ILegalDebtCollectionService service, CancellationToken ct) =>
        {
            var result = await service.AttachInvoicesToLitigationAsync(id, invoices, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("LegalCollection_AttachInvoices");

        legalCollectionGroup.MapGet("/embargoes", async (int? companyId, int? page, int? pageSize, string? status, ITenantContext tenantContext, ILegalDebtCollectionService service, CancellationToken ct) =>
        {
            var paged = await service.GetEmbargoAssetsAsync(ResolveCompanyId(companyId, tenantContext), page ?? 1, pageSize ?? 20, status, ct);
            return Results.Ok(paged);
        }).WithName("LegalCollection_GetEmbargoes");

        legalCollectionGroup.MapPost("/litigation-cases/{id:int}/embargoes", async (int id, RegisterPrecautionaryEmbargoRequest request, ITenantContext tenantContext, ILegalDebtCollectionService service, CancellationToken ct) =>
        {
            var result = await service.CreatePrecautionaryEmbargoAsync(id, request, ct);
            return result.IsSuccess 
                ? Results.Created($"/api/v1/legal-collection/embargoes/{result.Value!.Id}", result.Value) 
                : Results.BadRequest(new { error = result.Error });
        }).WithName("LegalCollection_RegisterEmbargo");

        legalCollectionGroup.MapPost("/embargoes/{id:int}/release", async (int id, ReleasePrecautionaryEmbargoRequest request, ITenantContext tenantContext, ILegalDebtCollectionService service, CancellationToken ct) =>
        {
            var result = await service.ReleasePrecautionaryEmbargoAsync(id, request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("LegalCollection_ReleaseEmbargo");

        legalCollectionGroup.MapGet("/debt-agreements", async (int? companyId, int? page, int? pageSize, string? status, ITenantContext tenantContext, ILegalDebtCollectionService service, CancellationToken ct) =>
        {
            var paged = await service.GetDebtAgreementsAsync(ResolveCompanyId(companyId, tenantContext), page ?? 1, pageSize ?? 20, status, ct);
            return Results.Ok(paged);
        }).WithName("LegalCollection_GetDebtAgreements");

        legalCollectionGroup.MapGet("/debt-agreements/{id:int}", async (int id, ITenantContext tenantContext, ILegalDebtCollectionService service, CancellationToken ct) =>
        {
            var result = await service.GetDebtAgreementByIdAsync(id, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound(new { error = result.Error });
        }).WithName("LegalCollection_GetDebtAgreementById");

        legalCollectionGroup.MapPost("/debt-agreements", async (int? companyId, CreateRestructuredDebtAgreementRequest request, ITenantContext tenantContext, ILegalDebtCollectionService service, CancellationToken ct) =>
        {
            var result = await service.CreateDebtAgreementAsync(ResolveCompanyId(companyId, tenantContext), request, ct);
            return result.IsSuccess 
                ? Results.Created($"/api/v1/legal-collection/debt-agreements/{result.Value!.Id}", result.Value) 
                : Results.BadRequest(new { error = result.Error });
        }).WithName("LegalCollection_CreateDebtAgreement");

        legalCollectionGroup.MapPost("/debt-agreements/{id:int}/suspend", async (int id, SuspendAgreementRequest request, ITenantContext tenantContext, ILegalDebtCollectionService service, CancellationToken ct) =>
        {
            var result = await service.SuspendDebtAgreementAsync(id, request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("LegalCollection_SuspendDebtAgreement");

        legalCollectionGroup.MapGet("/debt-agreements/{id:int}/installments", async (int id, int? page, int? pageSize, ITenantContext tenantContext, ILegalDebtCollectionService service, CancellationToken ct) =>
        {
            var paged = await service.GetAgreementInstallmentsAsync(id, page ?? 1, pageSize ?? 20, ct);
            return Results.Ok(paged);
        }).WithName("LegalCollection_GetAgreementInstallments");

        legalCollectionGroup.MapPost("/installments/record-payment", async (RecordPromissoryNotePaymentRequest request, ITenantContext tenantContext, ILegalDebtCollectionService service, CancellationToken ct) =>
        {
            var result = await service.CreateInstallmentPaymentAsync(request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("LegalCollection_RecordInstallmentPayment");

        legalCollectionGroup.MapGet("/debt-write-offs", async (int? companyId, int? page, int? pageSize, ITenantContext tenantContext, ILegalDebtCollectionService service, CancellationToken ct) =>
        {
            var paged = await service.GetDebtWriteOffsAsync(ResolveCompanyId(companyId, tenantContext), page ?? 1, pageSize ?? 20, ct);
            return Results.Ok(paged);
        }).WithName("LegalCollection_GetDebtWriteOffs");

        legalCollectionGroup.MapPost("/debt-write-offs", async (int? companyId, AuthorizeDebtWriteOffRequest request, ITenantContext tenantContext, ILegalDebtCollectionService service, CancellationToken ct) =>
        {
            var result = await service.AuthorizeDebtWriteOffAsync(ResolveCompanyId(companyId, tenantContext), request, ct);
            return result.IsSuccess 
                ? Results.Created($"/api/v1/legal-collection/debt-write-offs/{result.Value!.Id}", result.Value) 
                : Results.BadRequest(new { error = result.Error });
        }).WithName("LegalCollection_AuthorizeDebtWriteOff");

        return app;
    }

    private static int ResolveCompanyId(int? companyId, ITenantContext ctx) =>
        companyId.HasValue && companyId.Value > 0 ? companyId.Value : (ctx.CurrentCompanyId > 0 ? ctx.CurrentCompanyId : 1);
}
