using System.Threading;
using FluentValidation;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Api.Extensions;
using Vortex.Application.Dtos;
using Vortex.Application.Features.Workshop;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Workshop;

public static partial class WorkshopManagementEndpoints
{
    private static void MapD01148WorkshopReceiptConfirmationLegacyParity(RouteGroupBuilder group)
    {
        group.MapGet("/receipt-confirmations", async (
            string? itemCode,
            string? productName,
            string? warehouseName,
            bool? onlyPending,
            int? maintenanceOrderId,
            int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IWorkshopService service,
            CancellationToken ct) =>
        {
            var resolvedCompanyId = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            var result = await service.ListWorkshopPartReceiptsLegacyAsync(resolvedCompanyId, itemCode, productName, warehouseName, onlyPending, maintenanceOrderId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : EndpointTenantResolver.MapFailure(result);
        }).RequireAuthorization().WithName("ListWorkshopPartReceiptsD01148");

        group.MapGet("/receipt-confirmations/assigned-worker", async (
            int maintenanceDetailId,
            int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IWorkshopService service,
            CancellationToken ct) =>
        {
            var resolvedCompanyId = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            var result = await service.GetAssignedWorkerForMaintenanceDetailLegacyAsync(resolvedCompanyId, maintenanceDetailId, ct);
            return result.IsSuccess ? Results.Ok(new { assignedWorkerId = result.Value }) : EndpointTenantResolver.MapFailure(result);
        }).RequireAuthorization().WithName("GetAssignedWorkerForMaintenanceDetailD01148");

        group.MapPost("/receipt-confirmations", async (
            UpsertWorkshopPartReceiptLegacyRequest request,
            int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IValidator<UpsertWorkshopPartReceiptLegacyRequest> validator,
            IWorkshopService service,
            CancellationToken ct) =>
        {
            var normalized = request with
            {
                CompanyId = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, request.CompanyId, tenantContext),
                User = EndpointTenantResolver.ResolveActor(request.User, tenantContext)
            };
            var validationError = await EndpointTenantResolver.ValidateRequestAsync(validator, normalized, ct);
            if (validationError != null) return validationError;

            var result = await service.UpsertWorkshopPartReceiptLegacyAsync(normalized, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : EndpointTenantResolver.MapFailure(result);
        }).RequireAuthorization().WithName("UpsertWorkshopPartReceiptD01148");

        group.MapPost("/receipt-confirmations/confirm-batch", async (
            ConfirmWorkshopPartReceiptsBatchLegacyRequest request,
            int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IValidator<ConfirmWorkshopPartReceiptsBatchLegacyRequest> validator,
            IWorkshopService service,
            CancellationToken ct) =>
        {
            var normalized = request with
            {
                CompanyId = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, request.CompanyId, tenantContext),
                User = EndpointTenantResolver.ResolveActor(request.User, tenantContext)
            };
            var validationError = await EndpointTenantResolver.ValidateRequestAsync(validator, normalized, ct);
            if (validationError != null) return validationError;

            var result = await service.ConfirmWorkshopPartReceiptsBatchLegacyAsync(normalized, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : EndpointTenantResolver.MapFailure(result);
        }).RequireAuthorization().WithName("ConfirmWorkshopPartReceiptsBatchD01148");

        group.MapDelete("/receipt-confirmations/{receiptId:int}", async (
            int receiptId,
            string? user,
            int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IWorkshopService service,
            CancellationToken ct) =>
        {
            var resolvedCompanyId = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            var actor = EndpointTenantResolver.ResolveActor(user, tenantContext);
            var result = await service.CancelWorkshopPartReceiptLegacyAsync(resolvedCompanyId, receiptId, actor, ct);
            return result.IsSuccess ? Results.Ok(new { cancelled = result.Value }) : EndpointTenantResolver.MapFailure(result);
        }).RequireAuthorization().WithName("CancelWorkshopPartReceiptD01148");
    }
}
