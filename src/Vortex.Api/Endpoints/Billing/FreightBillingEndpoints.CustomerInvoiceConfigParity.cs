using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Features.FreightBilling.Dtos;
using Vortex.Application.Features.FreightBilling.Interfaces;

namespace Vortex.Api.Endpoints.Billing;

public static partial class FreightBillingEndpoints
{
    private static void MapCustomerInvoiceConfigParity(RouteGroupBuilder freightBillingGroup)
    {
        freightBillingGroup.MapGet("/customer-configs/legacy/{id:int}", async (
            int id,
            int companyId,
            IFreightBillingService service,
            CancellationToken ct) =>
        {
            var result = await service.GetCustomerInvoiceConfigLegacyAsync(companyId, id, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound(new { error = result.Error });
        }).WithName("FreightBilling_GetCustomerInvoiceConfigLegacy");

        freightBillingGroup.MapPost("/customer-configs/legacy-save", async (
            SaveCustomerInvoiceConfigLegacyRequest request,
            IFreightBillingService service,
            CancellationToken ct) =>
        {
            var result = await service.SaveCustomerInvoiceConfigLegacyAsync(request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("FreightBilling_SaveCustomerInvoiceConfigLegacy");

        freightBillingGroup.MapDelete("/customer-configs/legacy/{id:int}", async (
            int id,
            int companyId,
            string? user,
            IFreightBillingService service,
            CancellationToken ct) =>
        {
            var result = await service.DeleteCustomerInvoiceConfigLegacyAsync(companyId, id, user, ct);
            return result.IsSuccess ? Results.Ok(new { message = result.Value }) : Results.BadRequest(new { error = result.Error });
        }).WithName("FreightBilling_DeleteCustomerInvoiceConfigLegacy");

        freightBillingGroup.MapPost("/customer-configs/legacy/dynamic-concepts", async (
            SaveInvoiceDynamicConceptLegacyRequest request,
            IFreightBillingService service,
            CancellationToken ct) =>
        {
            var result = await service.SaveDynamicConceptLegacyAsync(request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("FreightBilling_SaveDynamicConceptLegacy");

        freightBillingGroup.MapDelete("/customer-configs/legacy/{invoiceConfigId:int}/dynamic-concepts/{conceptId:int}", async (
            int invoiceConfigId,
            int conceptId,
            int companyId,
            string? user,
            IFreightBillingService service,
            CancellationToken ct) =>
        {
            var result = await service.DeleteDynamicConceptLegacyAsync(companyId, invoiceConfigId, conceptId, user, ct);
            return result.IsSuccess ? Results.Ok(new { message = result.Value }) : Results.BadRequest(new { error = result.Error });
        }).WithName("FreightBilling_DeleteDynamicConceptLegacy");

        freightBillingGroup.MapPut("/customer-configs/legacy/{id:int}/income-concept/{conceptId:int}", async (
            int id,
            int conceptId,
            int companyId,
            string? user,
            IFreightBillingService service,
            CancellationToken ct) =>
        {
            var result = await service.UpdateFiscalIncomeConceptOnlyAsync(companyId, id, conceptId, user, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("FreightBilling_UpdateFiscalIncomeConceptLegacy");
    }
}
