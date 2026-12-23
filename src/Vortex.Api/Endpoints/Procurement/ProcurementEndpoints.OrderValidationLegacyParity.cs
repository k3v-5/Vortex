using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Dtos;
using Vortex.Application.Features.Procurement.Services;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Procurement;

public static partial class ProcurementEndpoints
{
    private static void MapPurchaseOrderValidationLegacyParityEndpoints(RouteGroupBuilder procurementGroup)
    {
        procurementGroup.MapPost("/orders/validate-requisition-date", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            [FromBody] ValidatePurchaseOrderRequisitionDateLegacyRequest request,
            IPurchaseOrderService service,
            CancellationToken ct) =>
        {
            var effectiveCompanyId = request.CompanyId > 0
                ? request.CompanyId
                : (companyId ?? companyIdHeader ?? (tenantContext.CurrentCompanyId != 0 ? tenantContext.CurrentCompanyId : 1));

            var result = await service.ValidateRequisitionDateLegacyAsync(request with { CompanyId = effectiveCompanyId }, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("Procurement_ValidateRequisitionDateLegacy");

        procurementGroup.MapPost("/orders/validate-stock", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            [FromBody] ValidateStockAvailabilityLegacyRequest request,
            IPurchaseOrderService service,
            CancellationToken ct) =>
        {
            var effectiveCompanyId = request.CompanyId > 0
                ? request.CompanyId
                : (companyId ?? companyIdHeader ?? (tenantContext.CurrentCompanyId != 0 ? tenantContext.CurrentCompanyId : 1));

            var result = await service.ValidateStockAvailabilityLegacyAsync(request with { CompanyId = effectiveCompanyId }, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("Procurement_ValidateStockAvailabilityLegacy");
    }
}
