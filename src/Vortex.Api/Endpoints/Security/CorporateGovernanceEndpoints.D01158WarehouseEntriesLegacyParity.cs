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
    private static void MapD01158WarehouseEntriesLegacyParity(RouteGroupBuilder group)
    {
        group.MapGet("/warehouse-purchase-entries", async (
            [FromQuery] int companyId,
            [FromQuery] string? purchaseOrderFolio,
            [FromQuery] string? supplierName,
            [FromQuery] string? productCode,
            [FromQuery] string? destinationUnit,
            [FromQuery] string? partDescription,
            [FromQuery] int? warehouseId,
            [FromQuery] bool? onlyPending,
            [FromQuery] string? invoiceFolio,
            ICorporateGovernanceService service,
            CancellationToken ct) =>
        {
            var result = await service.QueryWarehousePurchaseEntriesLegacyAsync(
                companyId, purchaseOrderFolio, supplierName, productCode, destinationUnit,
                partDescription, warehouseId, onlyPending ?? false, invoiceFolio, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).RequireAuthorization().WithName("Governance_QueryWarehousePurchaseEntriesLegacy");

        group.MapPost("/warehouse-purchase-entries", async (
            [FromBody] UpsertWarehousePurchaseEntryLegacyRequest request,
            IValidator<UpsertWarehousePurchaseEntryLegacyRequest> validator,
            ICorporateGovernanceService service,
            CancellationToken ct) =>
        {
            var val = await validator.ValidateAsync(request, ct);
            if (!val.IsValid)
                return Results.BadRequest(new { errors = val.Errors.Select(e => e.ErrorMessage) });

            var result = await service.UpsertWarehousePurchaseEntryLegacyAsync(request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).RequireAuthorization().WithName("Governance_UpsertWarehousePurchaseEntryLegacy");

        group.MapPost("/warehouse-purchase-entries/{entryId:int}/return-to-pending", async (
            int entryId,
            [FromQuery] int companyId,
            [FromQuery] string user,
            ICorporateGovernanceService service,
            CancellationToken ct) =>
        {
            var result = await service.ReturnWarehouseEntryToPendingLegacyAsync(companyId, entryId, user, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error, code = result.ErrorCode });
        }).RequireAuthorization().WithName("Governance_ReturnWarehouseEntryToPendingLegacy");
    }
}
