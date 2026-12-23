using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Dtos;
using Vortex.Application.Features.OperationalExpenseVerification.Services;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Operations;

public static class OperationalExpenseVerificationEndpointsB1AndMassLegacyParity
{
    public static void MapB1AndMassLegacyParity(RouteGroupBuilder expenseVerificationGroup)
    {
        expenseVerificationGroup.MapGet("/legacy/b1/concept-policies", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IOperationalExpenseVerificationService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var result = await service.GetExpenseConceptB1PoliciesLegacyAsync(cid, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("OperationalExpenseVerification_GetB1ConceptPoliciesLegacy");

        expenseVerificationGroup.MapPost("/legacy/b1/concept-policies", async (
            [FromBody] SaveExpenseConceptB1PolicyRequest request,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IOperationalExpenseVerificationService service,
            CancellationToken ct) =>
        {
            var cid = request.CompanyId > 0 ? request.CompanyId : ResolveCompanyId(null, companyIdHeader, tenantContext);
            var result = await service.SaveExpenseConceptB1PolicyLegacyAsync(request with { CompanyId = cid }, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("OperationalExpenseVerification_SaveB1ConceptPolicyLegacy");

        expenseVerificationGroup.MapGet("/legacy/b1/complements", async (
            [FromQuery] int? companyId,
            [FromQuery] int? operatorId,
            [FromQuery] decimal? totalSueldo,
            [FromQuery] decimal? totalDeducciones,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IOperationalExpenseVerificationService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var result = await service.GetExpenseComplementsB1SummaryLegacyAsync(cid, operatorId, totalSueldo ?? 0m, totalDeducciones ?? 0m, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("OperationalExpenseVerification_GetB1ComplementsLegacy");

        expenseVerificationGroup.MapPost("/legacy/b1/complements", async (
            [FromBody] SaveExpenseComplementB1LegacyRequest request,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IOperationalExpenseVerificationService service,
            CancellationToken ct) =>
        {
            var cid = request.CompanyId > 0 ? request.CompanyId : ResolveCompanyId(null, companyIdHeader, tenantContext);
            var result = await service.SaveExpenseComplementB1LegacyAsync(request with { CompanyId = cid }, ct);
            return result.IsSuccess
                ? Results.Ok(new { message = result.Value.Message, data = result.Value.Data })
                : Results.BadRequest(new { error = result.Error });
        }).WithName("OperationalExpenseVerification_SaveB1ComplementLegacy");

        expenseVerificationGroup.MapDelete("/legacy/b1/complements/{id:int}", async (
            int id,
            [FromQuery] int? companyId,
            [FromQuery] string? user,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IOperationalExpenseVerificationService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var result = await service.DeleteExpenseComplementB1LegacyAsync(cid, id, user ?? "SYSTEM", ct);
            return result.IsSuccess ? Results.Ok(new { message = result.Value }) : Results.BadRequest(new { error = result.Error });
        }).WithName("OperationalExpenseVerification_DeleteB1ComplementLegacy");

        expenseVerificationGroup.MapGet("/legacy/mass-upload", async (
            [FromQuery] int? companyId,
            [FromQuery] string? batchToken,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IOperationalExpenseVerificationService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var result = await service.GetExpenseComplementsMassBatchLegacyAsync(cid, batchToken, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("OperationalExpenseVerification_GetMassUploadBatchLegacy");

        expenseVerificationGroup.MapPost("/legacy/mass-upload", async (
            [FromBody] UploadExpenseComplementsMassLegacyRequest request,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IOperationalExpenseVerificationService service,
            CancellationToken ct) =>
        {
            var cid = request.CompanyId > 0 ? request.CompanyId : ResolveCompanyId(null, companyIdHeader, tenantContext);
            var result = await service.UploadExpenseComplementsMassLegacyAsync(request with { CompanyId = cid }, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("OperationalExpenseVerification_UploadMassComplementsLegacy");

        expenseVerificationGroup.MapDelete("/legacy/mass-upload/batch/{batchToken}", async (
            string batchToken,
            [FromQuery] int? companyId,
            [FromQuery] string? user,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IOperationalExpenseVerificationService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var result = await service.CancelExpenseComplementsMassBatchLegacyAsync(cid, batchToken, user ?? "SYSTEM", ct);
            return result.IsSuccess ? Results.Ok(new { message = result.Value }) : Results.BadRequest(new { error = result.Error });
        }).WithName("OperationalExpenseVerification_CancelMassUploadBatchLegacy");

        expenseVerificationGroup.MapDelete("/legacy/mass-upload/item/{id:int}", async (
            int id,
            [FromQuery] int? companyId,
            [FromQuery] string? user,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IOperationalExpenseVerificationService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var result = await service.CancelExpenseComplementMassItemLegacyAsync(cid, id, user ?? "SYSTEM", ct);
            return result.IsSuccess ? Results.Ok(new { message = result.Value }) : Results.BadRequest(new { error = result.Error });
        }).WithName("OperationalExpenseVerification_CancelMassUploadItemLegacy");
    }

    private static int ResolveCompanyId(int? companyId, int? companyIdHeader, ITenantContext ctx) =>
        companyId ?? companyIdHeader ?? (ctx.CurrentCompanyId > 0 ? ctx.CurrentCompanyId : 1);
}
