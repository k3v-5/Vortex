using System.Linq;
using System.Threading;
using FluentValidation;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Features.CostAccountingAndBudget.DTOs;
using Vortex.Application.Features.CostAccountingAndBudget.Services;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Accounting;

public static partial class CostAccountingBudgetEndpoints
{
    private static void MapCostCentersLegacyParity(RouteGroupBuilder costAccountingGroup)
    {
        costAccountingGroup.MapPost("/cost-centers/legacy-typed", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromBody] SaveLegacyCostCenterRequest request,
            IValidator<SaveLegacyCostCenterRequest> validator,
            ITenantContext tenantContext,
            ICostAccountingAndBudgetService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var validation = await validator.ValidateAsync(request, ct);
            if (!validation.IsValid)
                return Results.BadRequest(new { errors = validation.Errors.Select(e => e.ErrorMessage) });

            var user = tenantContext.CurrentUser ?? request.User ?? "SYSTEM";
            var result = await service.SaveLegacyCostCenterAsync(cid, request, user, ct);
            return result.IsSuccess
                ? Results.Ok(result.Value)
                : Results.BadRequest(new { error = result.Error, code = result.ErrorCode });
        }).WithName("CostAccounting_SaveLegacyTypedCostCenter");

        costAccountingGroup.MapDelete("/cost-centers/{id:int}/legacy-typed", async (
            int id,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            ICostAccountingAndBudgetService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var result = await service.DeleteLegacyCostCenterAsync(cid, id, tenantContext.CurrentUser ?? "SYSTEM", ct);
            return result.IsSuccess
                ? Results.Ok(new { message = result.Value })
                : Results.BadRequest(new { error = result.Error, code = result.ErrorCode });
        }).WithName("CostAccounting_DeleteLegacyTypedCostCenter");

        costAccountingGroup.MapPost("/cost-centers/legacy-simple", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromBody] SaveLegacySimpleCostCenterRequest request,
            IValidator<SaveLegacySimpleCostCenterRequest> validator,
            ITenantContext tenantContext,
            ICostAccountingAndBudgetService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var validation = await validator.ValidateAsync(request, ct);
            if (!validation.IsValid)
                return Results.BadRequest(new { errors = validation.Errors.Select(e => e.ErrorMessage) });

            var user = tenantContext.CurrentUser ?? request.User ?? "SYSTEM";
            var result = await service.SaveSimpleCostCenterAsync(cid, request, user, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("CostAccounting_SaveSimpleCostCenter");

        costAccountingGroup.MapDelete("/cost-centers/{id:int}/legacy-simple", async (
            int id,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            ICostAccountingAndBudgetService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var result = await service.DeleteSimpleCostCenterAsync(cid, id, tenantContext.CurrentUser ?? "SYSTEM", ct);
            return result.IsSuccess ? Results.Ok(new { message = result.Value }) : Results.BadRequest(new { error = result.Error });
        }).WithName("CostAccounting_DeleteSimpleCostCenter");
    }
}
