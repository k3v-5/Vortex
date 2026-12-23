using System;
using System.Linq;
using System.Threading;
using FluentValidation;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Dtos;
using Vortex.Application.Features.Governance.Services;

namespace Vortex.Api.Endpoints.Security;

public static partial class CorporateGovernanceEndpoints
{
    private static void MapD01160WarehouseRecoveryAndDynamicChartsLegacyParity(RouteGroupBuilder group)
    {
        group.MapGet("/warehouse-recovery-entries", async (
            [FromQuery] int companyId,
            [FromQuery] int? warehouseId,
            [FromQuery] string? articleQuery,
            [FromQuery] DateTime? startDateUtc,
            [FromQuery] DateTime? endDateUtc,
            ICorporateGovernanceService service,
            CancellationToken ct) =>
        {
            var result = await service.ListWarehouseRecoveryEntriesLegacyAsync(companyId, warehouseId, articleQuery, startDateUtc, endDateUtc, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).RequireAuthorization().WithName("Governance_ListWarehouseRecoveryEntriesLegacy");

        group.MapPost("/warehouse-recovery-entries", async (
            [FromBody] UpsertWarehouseRecoveryEntryLegacyRequest request,
            IValidator<UpsertWarehouseRecoveryEntryLegacyRequest> validator,
            ICorporateGovernanceService service,
            CancellationToken ct) =>
        {
            var val = await validator.ValidateAsync(request, ct);
            if (!val.IsValid)
                return Results.BadRequest(new { error = string.Join("; ", val.Errors.Select(e => e.ErrorMessage)) });

            var result = await service.UpsertWarehouseRecoveryEntryLegacyAsync(request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).RequireAuthorization().WithName("Governance_UpsertWarehouseRecoveryEntryLegacy");

        group.MapPost("/warehouse-recovery-entries/authorize", async (
            [FromBody] AuthorizeWarehouseRecoveryEntryLegacyRequest request,
            ICorporateGovernanceService service,
            CancellationToken ct) =>
        {
            var result = await service.AuthorizeWarehouseRecoveryEntryLegacyAsync(request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error, code = result.ErrorCode });
        }).RequireAuthorization().WithName("Governance_AuthorizeWarehouseRecoveryEntryLegacy");

        group.MapGet("/dynamic-report-charts", async (
            [FromQuery] int companyId,
            [FromQuery] int? reportGeneratorId,
            ICorporateGovernanceService service,
            CancellationToken ct) =>
        {
            var result = await service.ListDynamicReportChartConfigsLegacyAsync(companyId, reportGeneratorId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).RequireAuthorization().WithName("Governance_ListDynamicReportChartConfigsLegacy");

        group.MapPost("/dynamic-report-charts", async (
            [FromBody] SaveDynamicReportChartConfigLegacyRequest request,
            IValidator<SaveDynamicReportChartConfigLegacyRequest> validator,
            ICorporateGovernanceService service,
            CancellationToken ct) =>
        {
            var val = await validator.ValidateAsync(request, ct);
            if (!val.IsValid)
                return Results.BadRequest(new { error = string.Join("; ", val.Errors.Select(e => e.ErrorMessage)) });

            var result = await service.SaveDynamicReportChartConfigLegacyAsync(request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).RequireAuthorization().WithName("Governance_SaveDynamicReportChartConfigLegacy");

        group.MapDelete("/dynamic-report-charts/{id:int}", async (
            int id,
            [FromQuery] int companyId,
            [FromQuery] int? ownerUserId,
            ICorporateGovernanceService service,
            CancellationToken ct) =>
        {
            var result = await service.DeleteDynamicReportChartConfigLegacyAsync(companyId, id, ownerUserId ?? 0, ct);
            return result.IsSuccess ? Results.Ok(new { deleted = result.Value }) : Results.BadRequest(new { error = result.Error });
        }).RequireAuthorization().WithName("Governance_DeleteDynamicReportChartConfigLegacy");
    }
}
