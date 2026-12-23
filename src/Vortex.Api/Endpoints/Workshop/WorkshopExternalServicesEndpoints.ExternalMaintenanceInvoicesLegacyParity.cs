using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Dtos;
using Vortex.Application.Interfaces;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Workshop;

public static partial class WorkshopExternalServicesEndpoints
{
    private static void MapExternalMaintenanceInvoicesLegacyParity(RouteGroupBuilder workshopExternalServicesGroup)
    {
        workshopExternalServicesGroup.MapGet("/external-maintenance-invoices/legacy/{invoiceId:int}", async (
            int invoiceId,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IWorkshopExternalServicesService service,
            CancellationToken ct) =>
        {
            var cid = companyId ?? companyIdHeader ?? (tenantContext.CurrentCompanyId > 0 ? tenantContext.CurrentCompanyId : 1);
            var result = await service.GetExternalMaintenanceInvoiceLegacyAsync(cid, invoiceId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound(new { error = result.Error });
        }).WithName("WorkshopExternal_GetExternalMaintenanceInvoiceLegacy");

        workshopExternalServicesGroup.MapPost("/external-maintenance-invoices/legacy", async (
            [FromBody] SaveExternalMaintenanceInvoiceLegacyRequest request,
            IWorkshopExternalServicesService service,
            CancellationToken ct) =>
        {
            var result = await service.SaveExternalMaintenanceInvoiceLegacyAsync(request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("WorkshopExternal_SaveExternalMaintenanceInvoiceLegacy");

        workshopExternalServicesGroup.MapPost("/external-maintenance-invoices/legacy/{invoiceId:int}/remove-tax", async (
            int invoiceId,
            [FromBody] RemovePurchaseInvoiceTaxLegacyRequest request,
            IWorkshopExternalServicesService service,
            CancellationToken ct) =>
        {
            var result = await service.RemoveExternalMaintenanceTaxLegacyAsync(invoiceId, request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("WorkshopExternal_RemoveExternalMaintenanceTaxLegacy");

        workshopExternalServicesGroup.MapPost("/external-maintenance-invoices/legacy/policy-lines", async (
            [FromBody] SaveExternalMaintenancePolicyLineRequest request,
            IWorkshopExternalServicesService service,
            CancellationToken ct) =>
        {
            var result = await service.SaveExternalMaintenancePolicyLineLegacyAsync(request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("WorkshopExternal_SaveExternalMaintenancePolicyLineLegacy");

        workshopExternalServicesGroup.MapDelete("/external-maintenance-invoices/legacy/{invoiceId:int}/policy-lines/{lineId:int}", async (
            int invoiceId,
            int lineId,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromQuery] string? user,
            ITenantContext tenantContext,
            IWorkshopExternalServicesService service,
            CancellationToken ct) =>
        {
            var cid = companyId ?? companyIdHeader ?? (tenantContext.CurrentCompanyId > 0 ? tenantContext.CurrentCompanyId : 1);
            var result = await service.DeleteExternalMaintenancePolicyLineLegacyAsync(cid, invoiceId, lineId, user, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("WorkshopExternal_DeleteExternalMaintenancePolicyLineLegacy");

        workshopExternalServicesGroup.MapPost("/external-maintenance-invoices/legacy/{invoiceId:int}/regenerate-detail", async (
            int invoiceId,
            [FromBody] RegeneratePayablePolicyLegacyRequest request,
            IWorkshopExternalServicesService service,
            CancellationToken ct) =>
        {
            var result = await service.RegenerateExternalMaintenancePolicyLegacyAsync(invoiceId, request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("WorkshopExternal_RegenerateExternalMaintenancePolicyLegacy");

        workshopExternalServicesGroup.MapPost("/external-maintenance-invoices/legacy/{invoiceId:int}/apply-policy", async (
            int invoiceId,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromQuery] string? user,
            ITenantContext tenantContext,
            IWorkshopExternalServicesService service,
            CancellationToken ct) =>
        {
            var cid = companyId ?? companyIdHeader ?? (tenantContext.CurrentCompanyId > 0 ? tenantContext.CurrentCompanyId : 1);
            var result = await service.PostAndApplyExternalMaintenancePolicyLegacyAsync(invoiceId, cid, user, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("WorkshopExternal_ApplyExternalMaintenancePolicyLegacy");

        workshopExternalServicesGroup.MapDelete("/external-maintenance-invoices/legacy/{invoiceId:int}", async (
            int invoiceId,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromQuery] string? user,
            ITenantContext tenantContext,
            IWorkshopExternalServicesService service,
            CancellationToken ct) =>
        {
            var cid = companyId ?? companyIdHeader ?? (tenantContext.CurrentCompanyId > 0 ? tenantContext.CurrentCompanyId : 1);
            var result = await service.DeleteExternalMaintenanceInvoiceLegacyAsync(cid, invoiceId, user, ct);
            return result.IsSuccess ? Results.Ok(new { message = result.Value }) : Results.BadRequest(new { error = result.Error });
        }).WithName("WorkshopExternal_DeleteExternalMaintenanceInvoiceLegacy");
    }
}
