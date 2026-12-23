using System.Threading;
using FluentValidation;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Dtos;
using Vortex.Application.Interfaces;

namespace Vortex.Api.Endpoints.Billing;

public static partial class BillingCfdiEndpoints
{
    private static void MapSubLotD01137TollCfdiReconciliationLegacyParity(RouteGroupBuilder group)
    {
        // L706: brwCasetasCFDI.aspx
        group.MapGet("/tolls/reconciliations", async (
            [FromQuery] int companyId,
            [FromQuery] int? tripLogId,
            [FromQuery] string? fiscalUuid,
            [FromQuery] string? status,
            IBillingAndCfdiService service,
            CancellationToken ct) =>
        {
            var result = await service.GetTollConcessionCfdiReconciliationsAsync(companyId, tripLogId, fiscalUuid, status, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        })
        .WithName("BillingCfdi_GetTollConcessionCfdiReconciliations")
        .RequireAuthorization();

        group.MapPost("/tolls/reconciliations/link", async (
            [FromBody] LinkTollCfdiExpenseLegacyRequest request,
            IValidator<LinkTollCfdiExpenseLegacyRequest> validator,
            IBillingAndCfdiService service,
            CancellationToken ct) =>
        {
            var val = await validator.ValidateAsync(request, ct);
            if (!val.IsValid)
                return Results.ValidationProblem(val.ToDictionary());

            var result = await service.LinkTollCfdiExpenseAsync(request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        })
        .WithName("BillingCfdi_LinkTollCfdiExpense")
        .RequireAuthorization();

        group.MapPost("/tolls/reconciliations/delete", async (
            [FromBody] DeleteTollCfdiRelationLegacyRequest request,
            IValidator<DeleteTollCfdiRelationLegacyRequest> validator,
            IBillingAndCfdiService service,
            CancellationToken ct) =>
        {
            var val = await validator.ValidateAsync(request, ct);
            if (!val.IsValid)
                return Results.ValidationProblem(val.ToDictionary());

            var result = await service.DeleteTollCfdiRelationAsync(request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        })
        .WithName("BillingCfdi_DeleteTollCfdiRelation")
        .RequireAuthorization();

        // L707: brwCasetasCFDIAutorizar.aspx
        group.MapGet("/tolls/authorizations", async (
            [FromQuery] int companyId,
            [FromQuery] string? tripLogFolio,
            [FromQuery] string? authorizationStatus,
            IBillingAndCfdiService service,
            CancellationToken ct) =>
        {
            var result = await service.GetTollCfdiAuthorizationsAsync(companyId, tripLogFolio, authorizationStatus, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        })
        .WithName("BillingCfdi_GetTollCfdiAuthorizations")
        .RequireAuthorization();

        group.MapPost("/tolls/authorizations/batch", async (
            [FromBody] AuthorizeTollCfdiReconciliationBatchLegacyRequest request,
            IValidator<AuthorizeTollCfdiReconciliationBatchLegacyRequest> validator,
            IBillingAndCfdiService service,
            CancellationToken ct) =>
        {
            var val = await validator.ValidateAsync(request, ct);
            if (!val.IsValid)
                return Results.ValidationProblem(val.ToDictionary());

            var result = await service.AuthorizeTollCfdiReconciliationBatchAsync(request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        })
        .WithName("BillingCfdi_AuthorizeTollCfdiReconciliationBatch")
        .RequireAuthorization();

        // L708: brwCasetasCFDIComp.aspx
        group.MapGet("/tolls/complements", async (
            [FromQuery] int companyId,
            [FromQuery] int? reconciliationId,
            [FromQuery] string? validationStatus,
            IBillingAndCfdiService service,
            CancellationToken ct) =>
        {
            var result = await service.GetTollConcessionCfdiComplementsAsync(companyId, reconciliationId, validationStatus, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        })
        .WithName("BillingCfdi_GetTollConcessionCfdiComplements")
        .RequireAuthorization();

        group.MapPost("/tolls/complements/evidence", async (
            [FromBody] UploadTollCfdiEvidenceLegacyRequest request,
            IValidator<UploadTollCfdiEvidenceLegacyRequest> validator,
            IBillingAndCfdiService service,
            CancellationToken ct) =>
        {
            var val = await validator.ValidateAsync(request, ct);
            if (!val.IsValid)
                return Results.ValidationProblem(val.ToDictionary());

            var result = await service.UploadTollCfdiEvidenceAsync(request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        })
        .WithName("BillingCfdi_UploadTollCfdiEvidence")
        .RequireAuthorization();
    }
}
