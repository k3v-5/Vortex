using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Dtos;
using Vortex.Application.Features.SavingsAndLoans.Services;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Payroll;

public static partial class SavingsAndLoansEndpoints
{
    private static void MapD0186LegacyParityEndpoints(RouteGroupBuilder group)
    {
        group.MapGet("/legacy/agreement-unit-category-pays", async (
            [FromQuery] int salesAgreementId,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            ISavingsAndLoansService service,
            CancellationToken ct) =>
        {
            var cid = ResolveAgreementCid(companyId, companyIdHeader, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });

            var result = await service.GetAgreementUnitCategoryPaysLegacyAsync(cid, salesAgreementId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("SavingsAndLoans_ListAgreementUnitCategoryPaysLegacy");

        group.MapGet("/legacy/agreement-unit-category-pays/{id:int}", async (
            int id,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            ISavingsAndLoansService service,
            CancellationToken ct) =>
        {
            var cid = ResolveAgreementCid(companyId, companyIdHeader, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });

            var result = await service.GetAgreementUnitCategoryPayByIdLegacyAsync(cid, id, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound(new { error = result.Error });
        }).WithName("SavingsAndLoans_GetAgreementUnitCategoryPayByIdLegacy");

        group.MapPost("/legacy/agreement-unit-category-pays", async (
            [FromBody] SaveAgreementUnitCategoryPayLegacyRequest request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            ISavingsAndLoansService service,
            CancellationToken ct) =>
        {
            var cid = ResolveAgreementCid(request.CompanyId > 0 ? request.CompanyId : companyId, companyIdHeader, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });

            var actor = string.IsNullOrWhiteSpace(request.User) ? ResolveUser(tenantContext) : request.User;
            var result = await service.SaveAgreementUnitCategoryPayLegacyAsync(request with { CompanyId = cid, User = actor }, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("SavingsAndLoans_SaveAgreementUnitCategoryPayLegacy");

        group.MapDelete("/legacy/agreement-unit-category-pays/{id:int}", async (
            int id,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromQuery] string? user,
            ITenantContext tenantContext,
            ISavingsAndLoansService service,
            CancellationToken ct) =>
        {
            var cid = ResolveAgreementCid(companyId, companyIdHeader, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });

            var actor = string.IsNullOrWhiteSpace(user) ? ResolveUser(tenantContext) : user;
            var result = await service.DeleteAgreementUnitCategoryPayLegacyAsync(cid, id, actor, ct);
            return result.IsSuccess ? Results.Ok(new { message = result.Value }) : Results.BadRequest(new { error = result.Error });
        }).WithName("SavingsAndLoans_DeleteAgreementUnitCategoryPayLegacy");

        group.MapGet("/legacy/loan-manual-payments", async (
            [FromQuery] int loanId,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            ISavingsAndLoansService service,
            CancellationToken ct) =>
        {
            var cid = ResolveAgreementCid(companyId, companyIdHeader, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });

            var result = await service.GetSavingsLoanManualPaymentsLegacyAsync(cid, loanId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("SavingsAndLoans_ListLoanManualPaymentsLegacy");

        group.MapGet("/legacy/loan-manual-payments/{id:int}", async (
            int id,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            ISavingsAndLoansService service,
            CancellationToken ct) =>
        {
            var cid = ResolveAgreementCid(companyId, companyIdHeader, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });

            var result = await service.GetSavingsLoanManualPaymentByIdLegacyAsync(cid, id, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound(new { error = result.Error });
        }).WithName("SavingsAndLoans_GetLoanManualPaymentByIdLegacy");

        group.MapPost("/legacy/loan-manual-payments", async (
            [FromBody] SaveSavingsLoanManualPaymentLegacyRequest request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            ISavingsAndLoansService service,
            CancellationToken ct) =>
        {
            var cid = ResolveAgreementCid(request.CompanyId > 0 ? request.CompanyId : companyId, companyIdHeader, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });

            var actor = string.IsNullOrWhiteSpace(request.User) ? ResolveUser(tenantContext) : request.User;
            var result = await service.SaveSavingsLoanManualPaymentLegacyAsync(request with { CompanyId = cid, User = actor }, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("SavingsAndLoans_SaveLoanManualPaymentLegacy");

        group.MapDelete("/legacy/loan-manual-payments/{id:int}", async (
            int id,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromQuery] string? user,
            ITenantContext tenantContext,
            ISavingsAndLoansService service,
            CancellationToken ct) =>
        {
            var cid = ResolveAgreementCid(companyId, companyIdHeader, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });

            var actor = string.IsNullOrWhiteSpace(user) ? ResolveUser(tenantContext) : user;
            var result = await service.DeleteSavingsLoanManualPaymentLegacyAsync(cid, id, actor, ct);
            return result.IsSuccess ? Results.Ok(new { message = result.Value }) : Results.BadRequest(new { error = result.Error });
        }).WithName("SavingsAndLoans_DeleteLoanManualPaymentLegacy");
    }
}
