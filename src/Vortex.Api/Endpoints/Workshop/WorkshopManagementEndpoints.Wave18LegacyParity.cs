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
    private static void MapWave18WorkshopOtherEndpoints(RouteGroupBuilder group)
    {
        group.MapPost("/wave18/kiosk-task-kit", async (
            [FromBody] WorkshopKioskTaskKitWave18Request request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IValidator<WorkshopKioskTaskKitWave18Request> validator,
            IWorkshopService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, request.CompanyId, tenantContext);
            var normalized = request with { CompanyId = cid };
            if (await EndpointTenantResolver.ValidateRequestAsync(validator, normalized, ct) is { } validationError)
                return validationError;

            var res = await service.AddWorkshopKioskTaskOrKitWave18Async(normalized, ct);
            return res.IsSuccess ? Results.Ok(new { taskId = res.Value }) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("Workshop_Wave18KioskTaskKit");

        group.MapPost("/wave18/reconcile-invoice-cxp", async (
            [FromBody] WorkshopInvoiceCxpReconcileWave18Request request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IValidator<WorkshopInvoiceCxpReconcileWave18Request> validator,
            IWorkshopService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, request.CompanyId, tenantContext);
            var normalized = request with { CompanyId = cid };
            if (await EndpointTenantResolver.ValidateRequestAsync(validator, normalized, ct) is { } validationError)
                return validationError;

            var res = await service.ReconcileWorkshopInvoiceOrCxpWave18Async(normalized, ct);
            return res.IsSuccess ? Results.Ok(new { summary = res.Value }) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("Workshop_Wave18ReconcileInvoiceCxp");

        group.MapPost("/wave18/purchase-order-dispatch", async (
            [FromQuery] int purchaseOrderId,
            [FromQuery] string? actionKind,
            [FromQuery] string? recipientEmail,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IWorkshopService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            var res = await service.RegisterWorkshopPurchaseOrderDispatchWave18Async(
                cid,
                purchaseOrderId,
                actionKind ?? "QR_PRINT",
                recipientEmail ?? string.Empty,
                ct);
            return res.IsSuccess ? Results.Ok(new { message = res.Value }) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("Workshop_Wave18PurchaseOrderDispatch");
    }
}
