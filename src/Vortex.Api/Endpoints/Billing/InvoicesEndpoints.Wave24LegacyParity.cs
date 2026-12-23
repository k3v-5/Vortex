using System.Threading;
using FluentValidation;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Api.Extensions;
using Vortex.Application.Dtos;
using Vortex.Application.Features.Billing.Services;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Billing;

public static partial class InvoicesEndpoints
{
    private static void MapWave24InvoicesOtherEndpoints(RouteGroupBuilder group)
    {
        group.MapPost("/wave24/factoring-netting-cxp-credit-note", async (
            [FromBody] InvoiceFactoringNettingCxpCreditNoteWave24Request request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IValidator<InvoiceFactoringNettingCxpCreditNoteWave24Request> validator,
            IInvoiceService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, request.CompanyId, tenantContext);
            var normalized = request with { CompanyId = cid };
            if (await EndpointTenantResolver.ValidateRequestAsync(validator, normalized, ct) is { } validationError)
                return validationError;

            var res = await service.SaveInvoiceFactoringOrCxpDocumentWave24Async(normalized, ct);
            return res.IsSuccess ? Results.Ok(new { documentId = res.Value }) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("Invoices_Wave24FactoringNettingCxpCreditNote");
    }
}
