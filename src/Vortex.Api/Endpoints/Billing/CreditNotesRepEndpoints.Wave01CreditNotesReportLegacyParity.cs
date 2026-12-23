using System;
using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Api.Extensions;
using Vortex.Application.Features.CreditNotesAndRep.Interfaces;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Billing;

public static partial class CreditNotesRepEndpoints
{
    private static void MapWave01CreditNotesReportLegacyParity(RouteGroupBuilder group)
    {
        // L1124 brwReporteNotasDeCredito.aspx
        group.MapGet("/legacy/credit-notes-report", async (
            [FromQuery] DateTime? startDateUtc,
            [FromQuery] DateTime? endDateUtc,
            [FromQuery] string? customerName,
            [FromQuery] string? serie,
            [FromQuery] string? folio,
            [FromQuery] string? status,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            ICreditNoteAndRepService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            var res = await service.QueryCreditNotesReportLegacyAsync(cid, startDateUtc, endDateUtc, customerName, serie, folio, status, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("CreditNotesRep_CreditNotesReportWave01");

        group.MapPost("/legacy/credit-notes-report/{creditNoteId:int}/rebuild-pdf", async (
            int creditNoteId,
            [FromQuery] int? companyId,
            [FromQuery] string? user,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            ICreditNoteAndRepService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            var actor = EndpointTenantResolver.ResolveActor(user, tenantContext);
            var res = await service.RebuildCreditNotePdfManifestLegacyAsync(cid, creditNoteId, actor, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("CreditNotesRep_RebuildCreditNotePdfWave01");
    }
}
