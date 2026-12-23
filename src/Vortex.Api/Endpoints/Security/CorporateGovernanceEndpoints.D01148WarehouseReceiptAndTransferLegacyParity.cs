using System;
using System.Threading;
using FluentValidation;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Api.Extensions;
using Vortex.Application.Dtos;
using Vortex.Application.Features.Governance.Services;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Security;

public static partial class CorporateGovernanceEndpoints
{
    private static void MapD01148WarehouseReceiptAndTransferLegacyParity(RouteGroupBuilder group)
    {
        // L770: brwConfirmarRecepcion.aspx
        group.MapGet("/warehouse-receipt-confirmations", async (
            string? itemCode,
            string? productName,
            string? warehouseName,
            string? status,
            string? destination,
            string? requesterName,
            int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            ICorporateGovernanceService service,
            CancellationToken ct) =>
        {
            var resolvedCompanyId = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            var result = await service.ListWarehouseItemReceiptsLegacyAsync(resolvedCompanyId, itemCode, productName, warehouseName, status, destination, requesterName, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : EndpointTenantResolver.MapFailure(result);
        }).RequireAuthorization().WithName("ListWarehouseItemReceiptsD01148");

        group.MapPost("/warehouse-receipt-confirmations", async (
            UpsertWarehouseItemReceiptLegacyRequest request,
            int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IValidator<UpsertWarehouseItemReceiptLegacyRequest> validator,
            ICorporateGovernanceService service,
            CancellationToken ct) =>
        {
            var normalized = request with
            {
                CompanyId = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, request.CompanyId, tenantContext),
                User = EndpointTenantResolver.ResolveActor(request.User, tenantContext)
            };
            var validationError = await EndpointTenantResolver.ValidateRequestAsync(validator, normalized, ct);
            if (validationError != null) return validationError;

            var result = await service.UpsertWarehouseItemReceiptLegacyAsync(normalized, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : EndpointTenantResolver.MapFailure(result);
        }).RequireAuthorization().WithName("UpsertWarehouseItemReceiptD01148");

        group.MapPost("/warehouse-receipt-confirmations/authorize", async (
            AuthorizeWarehouseItemReceiptLegacyRequest request,
            int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            ICorporateGovernanceService service,
            CancellationToken ct) =>
        {
            var normalized = request with
            {
                CompanyId = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, request.CompanyId, tenantContext),
                User = EndpointTenantResolver.ResolveActor(request.User, tenantContext)
            };
            var result = await service.AuthorizeWarehouseItemReceiptLegacyAsync(normalized, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : EndpointTenantResolver.MapFailure(result);
        }).RequireAuthorization().WithName("AuthorizeWarehouseItemReceiptD01148");

        group.MapPost("/warehouse-receipt-confirmations/confirm-batch", async (
            ConfirmWarehouseItemReceiptsBatchLegacyRequest request,
            int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IValidator<ConfirmWarehouseItemReceiptsBatchLegacyRequest> validator,
            ICorporateGovernanceService service,
            CancellationToken ct) =>
        {
            var normalized = request with
            {
                CompanyId = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, request.CompanyId, tenantContext),
                User = EndpointTenantResolver.ResolveActor(request.User, tenantContext)
            };
            var validationError = await EndpointTenantResolver.ValidateRequestAsync(validator, normalized, ct);
            if (validationError != null) return validationError;

            var result = await service.ConfirmWarehouseItemReceiptsBatchLegacyAsync(normalized, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : EndpointTenantResolver.MapFailure(result);
        }).RequireAuthorization().WithName("ConfirmWarehouseItemReceiptsBatchD01148");

        group.MapDelete("/warehouse-receipt-confirmations/{receiptId:int}", async (
            int receiptId,
            string? user,
            int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            ICorporateGovernanceService service,
            CancellationToken ct) =>
        {
            var resolvedCompanyId = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            var actor = EndpointTenantResolver.ResolveActor(user, tenantContext);
            var result = await service.CancelWarehouseItemReceiptLegacyAsync(resolvedCompanyId, receiptId, actor, ct);
            return result.IsSuccess ? Results.Ok(new { cancelled = result.Value }) : EndpointTenantResolver.MapFailure(result);
        }).RequireAuthorization().WithName("CancelWarehouseItemReceiptD01148");

        // L773: brwConfirmarTraspasoAlmacen.aspx
        group.MapGet("/warehouse-transfer-confirmations", async (
            int? destinationWarehouseId,
            string? status,
            DateTime? startDateUtc,
            DateTime? endDateUtc,
            int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            ICorporateGovernanceService service,
            CancellationToken ct) =>
        {
            var resolvedCompanyId = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            var result = await service.QueryInterWarehouseTransfersLegacyAsync(resolvedCompanyId, destinationWarehouseId, status, startDateUtc, endDateUtc, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : EndpointTenantResolver.MapFailure(result);
        }).RequireAuthorization().WithName("QueryInterWarehouseTransfersD01148");

        group.MapPost("/warehouse-transfer-confirmations", async (
            UpsertInterWarehouseTransferLegacyRequest request,
            int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IValidator<UpsertInterWarehouseTransferLegacyRequest> validator,
            ICorporateGovernanceService service,
            CancellationToken ct) =>
        {
            var normalized = request with
            {
                CompanyId = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, request.CompanyId, tenantContext),
                User = EndpointTenantResolver.ResolveActor(request.User, tenantContext)
            };
            var validationError = await EndpointTenantResolver.ValidateRequestAsync(validator, normalized, ct);
            if (validationError != null) return validationError;

            var result = await service.UpsertInterWarehouseTransferLegacyAsync(normalized, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : EndpointTenantResolver.MapFailure(result);
        }).RequireAuthorization().WithName("UpsertInterWarehouseTransferD01148");

        group.MapPost("/warehouse-transfer-confirmations/confirm", async (
            ConfirmInterWarehouseTransferLegacyRequest request,
            int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IValidator<ConfirmInterWarehouseTransferLegacyRequest> validator,
            ICorporateGovernanceService service,
            CancellationToken ct) =>
        {
            var normalized = request with
            {
                CompanyId = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, request.CompanyId, tenantContext),
                User = EndpointTenantResolver.ResolveActor(request.User, tenantContext)
            };
            var validationError = await EndpointTenantResolver.ValidateRequestAsync(validator, normalized, ct);
            if (validationError != null) return validationError;

            var result = await service.ConfirmInterWarehouseTransferLegacyAsync(normalized, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : EndpointTenantResolver.MapFailure(result);
        }).RequireAuthorization().WithName("ConfirmInterWarehouseTransferD01148");

        group.MapDelete("/warehouse-transfer-confirmations/{transferId:int}", async (
            int transferId,
            string? user,
            int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            ICorporateGovernanceService service,
            CancellationToken ct) =>
        {
            var resolvedCompanyId = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            var actor = EndpointTenantResolver.ResolveActor(user, tenantContext);
            var result = await service.CancelInterWarehouseTransferLegacyAsync(resolvedCompanyId, transferId, actor, ct);
            return result.IsSuccess ? Results.Ok(new { cancelled = result.Value }) : EndpointTenantResolver.MapFailure(result);
        }).RequireAuthorization().WithName("CancelInterWarehouseTransferD01148");
    }
}
