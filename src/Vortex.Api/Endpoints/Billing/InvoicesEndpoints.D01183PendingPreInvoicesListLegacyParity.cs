using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Features.Billing.Services;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Billing;

public static partial class InvoicesEndpoints
{
    private static void MapD01183PendingPreInvoicesListLegacyParity(RouteGroupBuilder billingGroup)
    {
        billingGroup.MapGet("/pending-preinvoices", async (
            int? companyId,
            int? preInvoiceId,
            string? customerName,
            string? originCity,
            string? destinationCity,
            string? serie,
            string? folio,
            string? dateFilter,
            decimal? totalAmount,
            string? modifiedBy,
            string? status,
            IInvoiceService service,
            ITenantContext ctx,
            CancellationToken ct) =>
        {
            int cid = companyId is > 0 ? companyId.Value : (ctx.CurrentCompanyId > 0 ? ctx.CurrentCompanyId : 1);
            var res = await service.QueryPendingPreInvoicesListLegacyAsync(
                cid, preInvoiceId, customerName, originCity, destinationCity, serie, folio, dateFilter, totalAmount, modifiedBy, status, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error, code = res.ErrorCode });
        }).WithName("Invoices_D01183QueryPendingPreInvoicesList").RequireAuthorization();

        billingGroup.MapDelete("/pending-preinvoices/{preInvoiceId:int}", async (
            int preInvoiceId,
            int? companyId,
            string? user,
            IInvoiceService service,
            ITenantContext ctx,
            CancellationToken ct) =>
        {
            int cid = companyId is > 0 ? companyId.Value : (ctx.CurrentCompanyId > 0 ? ctx.CurrentCompanyId : 1);
            var res = await service.CancelPendingPreInvoiceLegacyAsync(cid, preInvoiceId, user ?? ctx.CurrentUser, ct);
            return res.IsSuccess ? Results.Ok(new { cancelled = res.Value })
                : res.ErrorCode == "NOT_FOUND" ? Results.NotFound(new { error = res.Error, code = res.ErrorCode })
                : Results.BadRequest(new { error = res.Error, code = res.ErrorCode });
        }).WithName("Invoices_D01183CancelPendingPreInvoice").RequireAuthorization();
    }
}
