using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Dtos;
using Vortex.Application.Interfaces;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Treasury;

public static partial class FinancialFactoringEndpoints
{
    private static void MapFactoringLegacyParity(RouteGroupBuilder financialFactoringGroup)
    {
        financialFactoringGroup.MapGet("/contracts/legacy", async (
            int? companyId,
            string? search,
            ITenantContext tenantContext,
            IFinancialFactoringService service,
            CancellationToken ct) =>
        {
            var result = await service.GetFactoringContractsLegacyAsync(ResolveCompanyId(companyId, tenantContext), search, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("FinancialFactoring_GetContractsLegacy");

        financialFactoringGroup.MapPost("/contracts/legacy", async (
            SaveFactoringContractLegacyRequest request,
            int? companyId,
            ITenantContext tenantContext,
            IFinancialFactoringService service,
            CancellationToken ct) =>
        {
            var cid = request.CompanyId > 0 ? request.CompanyId : ResolveCompanyId(companyId, tenantContext);
            var result = await service.SaveFactoringContractLegacyAsync(request with { CompanyId = cid }, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("FinancialFactoring_SaveContractLegacy");

        financialFactoringGroup.MapPut("/contracts/legacy/{id:int}/assignments", async (
            int id,
            UpdateFactoringInvoicesLegacyRequest request,
            int? companyId,
            ITenantContext tenantContext,
            IFinancialFactoringService service,
            CancellationToken ct) =>
        {
            var result = await service.UpdateFactoringInvoicesLegacyAsync(ResolveCompanyId(companyId, tenantContext), id, request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("FinancialFactoring_UpdateAssignmentsLegacy");

        financialFactoringGroup.MapPost("/contracts/legacy/{id:int}/generate", async (
            int id,
            GenerateFactoringDepositsLegacyRequest request,
            int? companyId,
            ITenantContext tenantContext,
            IFinancialFactoringService service,
            CancellationToken ct) =>
        {
            var result = await service.GenerateFactoringDepositsLegacyAsync(ResolveCompanyId(companyId, tenantContext), id, request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("FinancialFactoring_GenerateDepositsLegacy");

        financialFactoringGroup.MapDelete("/contracts/legacy/{id:int}", async (
            int id,
            int? companyId,
            [FromQuery] string? user,
            ITenantContext tenantContext,
            IFinancialFactoringService service,
            CancellationToken ct) =>
        {
            var result = await service.DeleteFactoringContractLegacyAsync(ResolveCompanyId(companyId, tenantContext), id, ResolveUser(user, tenantContext), ct);
            return result.IsSuccess ? Results.Ok(new { message = result.Value }) : Results.BadRequest(new { error = result.Error });
        }).WithName("FinancialFactoring_DeleteContractLegacy");
    }
}
