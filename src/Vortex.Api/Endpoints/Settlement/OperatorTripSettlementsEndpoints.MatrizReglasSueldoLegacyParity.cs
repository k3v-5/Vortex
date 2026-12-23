using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Dtos;
using Vortex.Application.Features.OperatorTripSettlements.Services;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Settlement;

public static partial class OperatorTripSettlementsEndpoints
{
    private static void MapMatrizReglasSueldoLegacyParity(RouteGroupBuilder operatorSettlementGroup)
    {
        operatorSettlementGroup.MapGet("/legacy/salary-matrix/beneficiaries/{beneficiaryId:int}", async (
            int beneficiaryId,
            [FromQuery] int? companyId,
            IOperatorTripSettlementService service,
            ITenantContext tenantContext,
            CancellationToken ct) =>
        {
            int cid = companyId ?? (tenantContext.CurrentCompanyId != 0 ? tenantContext.CurrentCompanyId : 0);
            if (cid <= 0)
            {
                return Results.BadRequest(new { error = "Empresa requerida." });
            }

            var result = await service.GetSalaryMatrixBeneficiaryInfoLegacyAsync(cid, beneficiaryId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("OperatorSettlements_GetSalaryMatrixBeneficiaryInfoLegacy");

        operatorSettlementGroup.MapGet("/legacy/salary-matrix/rules", async (
            [FromQuery] int beneficiaryId,
            [FromQuery] int? companyId,
            IOperatorTripSettlementService service,
            ITenantContext tenantContext,
            CancellationToken ct) =>
        {
            int cid = companyId ?? (tenantContext.CurrentCompanyId != 0 ? tenantContext.CurrentCompanyId : 0);
            if (cid <= 0)
            {
                return Results.BadRequest(new { error = "Empresa requerida." });
            }

            var result = await service.ListSalaryMatrixRulesLegacyAsync(cid, beneficiaryId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("OperatorSettlements_ListSalaryMatrixRulesLegacy");

        operatorSettlementGroup.MapPost("/legacy/salary-matrix/rules", async (
            [FromBody] SaveOperatorSalaryMatrixRuleRequest request,
            [FromQuery] int? companyId,
            IOperatorTripSettlementService service,
            ITenantContext tenantContext,
            CancellationToken ct) =>
        {
            int cid = companyId ?? (tenantContext.CurrentCompanyId != 0 ? tenantContext.CurrentCompanyId : 0);
            if (cid <= 0)
            {
                return Results.BadRequest(new { error = "Empresa requerida." });
            }

            var result = await service.SaveSalaryMatrixRuleLegacyAsync(cid, request, tenantContext.CurrentUser, ct);
            return result.IsSuccess
                ? Results.Created($"/api/v1/operator-trip-settlements/legacy/salary-matrix/rules/{result.Value!.Id}", result.Value)
                : Results.BadRequest(new { error = result.Error });
        }).WithName("OperatorSettlements_SaveSalaryMatrixRuleLegacy");

        operatorSettlementGroup.MapDelete("/legacy/salary-matrix/rules/{id:int}", async (
            int id,
            [FromQuery] int? companyId,
            IOperatorTripSettlementService service,
            ITenantContext tenantContext,
            CancellationToken ct) =>
        {
            int cid = companyId ?? (tenantContext.CurrentCompanyId != 0 ? tenantContext.CurrentCompanyId : 0);
            if (cid <= 0)
            {
                return Results.BadRequest(new { error = "Empresa requerida." });
            }

            var result = await service.DeleteSalaryMatrixRuleLegacyAsync(cid, id, tenantContext.CurrentUser, ct);
            return result.IsSuccess ? Results.Ok(new { message = result.Value }) : Results.BadRequest(new { error = result.Error });
        }).WithName("OperatorSettlements_DeleteSalaryMatrixRuleLegacy");
    }
}
