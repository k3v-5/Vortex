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
    private static void MapD01154WarehouseAndUniformReturnsLegacyParity(RouteGroupBuilder group)
    {
        group.MapGet("/warehouse-returns/eligible-entries", async (
            [FromQuery] int companyId,
            [FromQuery] string? supplierRfc,
            [FromQuery] string? supplierName,
            [FromQuery] int? entryFolio,
            [FromQuery] string? productCode,
            ICorporateGovernanceService service,
            CancellationToken ct) =>
        {
            var result = await service.ListEligibleWarehouseEntriesForReturnLegacyAsync(companyId, supplierRfc, supplierName, entryFolio, productCode, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("CorporateGovernance_ListEligibleWarehouseEntriesForReturnLegacy");

        group.MapPost("/warehouse-returns/eligible-entries", async (
            [FromBody] UpsertWarehouseEntryPendingReturnLegacyRequest request,
            IValidator<UpsertWarehouseEntryPendingReturnLegacyRequest> validator,
            ICorporateGovernanceService service,
            CancellationToken ct) =>
        {
            var val = await validator.ValidateAsync(request, ct);
            if (!val.IsValid)
                return Results.BadRequest(new { errors = val.Errors.Select(e => e.ErrorMessage) });

            var result = await service.UpsertWarehouseEntryPendingReturnLegacyAsync(request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("CorporateGovernance_UpsertWarehouseEntryPendingReturnLegacy");

        group.MapGet("/warehouse-returns", async (
            [FromQuery] int companyId,
            [FromQuery] int creditNoteId,
            [FromQuery] decimal initialCreditNoteBalance,
            ICorporateGovernanceService service,
            CancellationToken ct) =>
        {
            var result = await service.QueryWarehouseSupplierReturnsLegacyAsync(companyId, creditNoteId, initialCreditNoteBalance, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("CorporateGovernance_QueryWarehouseSupplierReturnsLegacy");

        group.MapPost("/warehouse-returns", async (
            [FromBody] SubmitWarehouseSupplierReturnLegacyRequest request,
            IValidator<SubmitWarehouseSupplierReturnLegacyRequest> validator,
            ICorporateGovernanceService service,
            CancellationToken ct) =>
        {
            var val = await validator.ValidateAsync(request, ct);
            if (!val.IsValid)
                return Results.BadRequest(new { errors = val.Errors.Select(e => e.ErrorMessage) });

            var result = await service.SubmitWarehouseSupplierReturnLegacyAsync(request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("CorporateGovernance_SubmitWarehouseSupplierReturnLegacy");

        group.MapDelete("/warehouse-returns/{returnId:int}", async (
            int returnId,
            [FromQuery] int companyId,
            [FromQuery] string? user,
            ICorporateGovernanceService service,
            CancellationToken ct) =>
        {
            var result = await service.DeleteWarehouseSupplierReturnLegacyAsync(companyId, returnId, user ?? "SYSTEM", ct);
            return result.IsSuccess ? Results.Ok(new { deleted = result.Value }) : Results.BadRequest(new { error = result.Error });
        }).WithName("CorporateGovernance_DeleteWarehouseSupplierReturnLegacy");

        group.MapGet("/termination-uniform-returns", async (
            [FromQuery] int companyId,
            [FromQuery] string? employeeNumber,
            [FromQuery] string? employeeName,
            [FromQuery] string? returnStatus,
            ICorporateGovernanceService service,
            CancellationToken ct) =>
        {
            var result = await service.ListEmployeeUniformTerminationReturnsLegacyAsync(companyId, employeeNumber, employeeName, returnStatus, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("CorporateGovernance_ListEmployeeUniformTerminationReturnsLegacy");

        group.MapPost("/termination-uniform-returns", async (
            [FromBody] UpsertEmployeeUniformTerminationReturnLegacyRequest request,
            IValidator<UpsertEmployeeUniformTerminationReturnLegacyRequest> validator,
            ICorporateGovernanceService service,
            CancellationToken ct) =>
        {
            var val = await validator.ValidateAsync(request, ct);
            if (!val.IsValid)
                return Results.BadRequest(new { errors = val.Errors.Select(e => e.ErrorMessage) });

            var result = await service.UpsertEmployeeUniformTerminationReturnLegacyAsync(request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("CorporateGovernance_UpsertEmployeeUniformTerminationReturnLegacy");
    }
}
