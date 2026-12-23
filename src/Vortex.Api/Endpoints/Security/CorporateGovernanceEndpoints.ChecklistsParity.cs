using System.Linq;
using System.Threading;
using FluentValidation;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Features.Governance.Dtos;
using Vortex.Application.Features.Governance.Services;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Security;

public static partial class CorporateGovernanceEndpoints
{
    private static void MapChecklistsLegacyParity(RouteGroupBuilder corporateGovernanceGroup)
    {
        corporateGovernanceGroup.MapGet("/requisitions/{id:int}/documentation-checklist", async (
            int id,
            ICorporateGovernanceService service,
            CancellationToken ct) =>
        {
            var result = await service.GetRequisitionDocumentationChecklistAsync(id, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound(new { error = result.Error });
        }).WithName("CorporateGovernance_GetRequisitionDocumentationChecklist");

        corporateGovernanceGroup.MapPost("/requisitions/{id:int}/documentation-checklist", async (
            int id,
            [FromBody] SaveRequisitionDocumentationChecklistRequest request,
            IValidator<SaveRequisitionDocumentationChecklistRequest> validator,
            ITenantContext tenantContext,
            ICorporateGovernanceService service,
            CancellationToken ct) =>
        {
            var effective = request with { RequisitionId = id > 0 ? id : request.RequisitionId };
            var validation = await validator.ValidateAsync(effective, ct);
            if (!validation.IsValid)
                return Results.BadRequest(new { errors = validation.Errors.Select(e => e.ErrorMessage) });

            var result = await service.SaveRequisitionDocumentationChecklistAsync(
                effective, tenantContext.CurrentUser ?? "SYSTEM", ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("CorporateGovernance_SaveRequisitionDocumentationChecklist");

        corporateGovernanceGroup.MapDelete("/requisitions/{id:int}/documentation-checklist", async (
            int id,
            ITenantContext tenantContext,
            ICorporateGovernanceService service,
            CancellationToken ct) =>
        {
            var result = await service.DeleteRequisitionDocumentationChecklistAsync(
                id, tenantContext.CurrentUser ?? "SYSTEM", ct);
            return result.IsSuccess ? Results.Ok(new { message = result.Value }) : Results.BadRequest(new { error = result.Error });
        }).WithName("CorporateGovernance_DeleteRequisitionDocumentationChecklist");
    }
}
