using System;
using System.Linq;
using System.Threading;
using FluentValidation;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Dtos;
using Vortex.Application.Features.FleetMaster.Services;

namespace Vortex.Api.Endpoints.Fleet;

public static partial class FleetUnitsEndpoints
{
    private static void MapD01157PettyCashAndExpensesLegacyParity(RouteGroupBuilder group)
    {
        group.MapGet("/petty-cash-statement", async (
            [FromQuery] int companyId,
            [FromQuery] int pettyCashBoxId,
            [FromQuery] DateTime startDateUtc,
            [FromQuery] DateTime endDateUtc,
            [FromQuery] string? status,
            IFleetMasterService service,
            CancellationToken ct) =>
        {
            var result = await service.QueryPettyCashAccountStatementLegacyAsync(
                companyId, pettyCashBoxId, startDateUtc, endDateUtc, status, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).RequireAuthorization().WithName("Fleet_QueryPettyCashAccountStatementLegacy");

        group.MapPost("/petty-cash-statement", async (
            [FromBody] RecordPettyCashStatementMovementLegacyRequest request,
            IValidator<RecordPettyCashStatementMovementLegacyRequest> validator,
            IFleetMasterService service,
            CancellationToken ct) =>
        {
            var val = await validator.ValidateAsync(request, ct);
            if (!val.IsValid)
                return Results.BadRequest(new { errors = val.Errors.Select(e => e.ErrorMessage) });

            var result = await service.RecordPettyCashStatementMovementLegacyAsync(request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).RequireAuthorization().WithName("Fleet_RecordPettyCashStatementMovementLegacy");

        group.MapGet("/unlinked-audited-expenses", async (
            [FromQuery] int companyId,
            [FromQuery] string? operatorName,
            IFleetMasterService service,
            CancellationToken ct) =>
        {
            var result = await service.ListUnlinkedAuditedExpensesLegacyAsync(companyId, operatorName, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).RequireAuthorization().WithName("Fleet_ListUnlinkedAuditedExpensesLegacy");

        group.MapPost("/unlinked-audited-expenses", async (
            [FromBody] RecordUnlinkedAuditedExpenseLegacyRequest request,
            IValidator<RecordUnlinkedAuditedExpenseLegacyRequest> validator,
            IFleetMasterService service,
            CancellationToken ct) =>
        {
            var val = await validator.ValidateAsync(request, ct);
            if (!val.IsValid)
                return Results.BadRequest(new { errors = val.Errors.Select(e => e.ErrorMessage) });

            var result = await service.RecordUnlinkedAuditedExpenseLegacyAsync(request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).RequireAuthorization().WithName("Fleet_RecordUnlinkedAuditedExpenseLegacy");

        group.MapDelete("/unlinked-audited-expenses/{expenseId:int}", async (
            int expenseId,
            [FromQuery] int companyId,
            [FromQuery] string user,
            IFleetMasterService service,
            CancellationToken ct) =>
        {
            var result = await service.DeleteUnlinkedAuditedExpenseLegacyAsync(companyId, expenseId, user, ct);
            return result.IsSuccess ? Results.Ok(new { deleted = result.Value }) : Results.BadRequest(new { error = result.Error, code = result.ErrorCode });
        }).RequireAuthorization().WithName("Fleet_DeleteUnlinkedAuditedExpenseLegacy");
    }
}
