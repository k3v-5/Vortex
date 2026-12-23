using System;
using System.Threading;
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
    private static void MapD01179RequisitionLinesLegacyParity(RouteGroupBuilder group)
    {
        group.MapGet("/requisition-line-items-report", async (
            [FromQuery] int? companyId,
            [FromQuery] int? requisitionNumber,
            [FromQuery] DateTime? startDateUtc,
            [FromQuery] DateTime? endDateUtc,
            [FromQuery] string? requesterName,
            [FromQuery] string? destinationName,
            [FromQuery] string? productCode,
            [FromQuery] string? productName,
            [FromQuery] int? statusCode,
            [FromQuery] int? warehouseId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            ICorporateGovernanceService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var res = await service.QueryRequisitionLineReportLegacyAsync(
                cid, requisitionNumber, startDateUtc, endDateUtc, requesterName, destinationName, productCode, productName, statusCode, warehouseId, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("Governance_D01179_QueryRequisitionLineReport");

        group.MapGet("/requisition-line-items-report/export", async (
            [FromQuery] int? companyId,
            [FromQuery] int? requisitionNumber,
            [FromQuery] DateTime? startDateUtc,
            [FromQuery] DateTime? endDateUtc,
            [FromQuery] string? requesterName,
            [FromQuery] string? destinationName,
            [FromQuery] string? productCode,
            [FromQuery] string? productName,
            [FromQuery] int? statusCode,
            [FromQuery] int? warehouseId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            ICorporateGovernanceService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var res = await service.ExportRequisitionLineReportLegacyAsync(
                cid, requisitionNumber, startDateUtc, endDateUtc, requesterName, destinationName, productCode, productName, statusCode, warehouseId, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("Governance_D01179_ExportRequisitionLineReport");

        group.MapPost("/requisition-line-items-report", async (
            [FromBody] SaveRequisitionLineReportLegacyRequest request,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            ICorporateGovernanceService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(request.CompanyId, headerCompanyId, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var res = await service.SaveRequisitionLineReportLegacyAsync(request with { CompanyId = cid }, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("Governance_D01179_SaveRequisitionLineReport");
    }
}
