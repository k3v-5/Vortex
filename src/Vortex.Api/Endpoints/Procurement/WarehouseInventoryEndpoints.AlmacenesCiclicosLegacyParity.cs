using System.Collections.Generic;
using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Api.Extensions;
using Vortex.Application.Dtos;
using Vortex.Application.Interfaces;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Procurement;

public static class WarehouseInventoryEndpointsAlmacenesCiclicosLegacyParity
{
    public static void MapAlmacenesCiclicosLegacyEndpoints(this RouteGroupBuilder group)
    {
        group.MapGet("/legacy/cyclic-audits", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IWarehouseInventoryService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, companyIdHeader, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var res = await service.GetCyclicAuditSessionsLegacyAsync(cid, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("Warehouse_D01117_ListCyclicAuditSessions");

        group.MapPost("/legacy/cyclic-audits/start-count", async (
            [FromBody] StartCyclicAuditCountLegacyRequest request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IWarehouseInventoryService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, companyIdHeader, request.CompanyId, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var payload = request with { CompanyId = cid, User = EndpointTenantResolver.ResolveActor(request.User, tenantContext) };
            var res = await service.StartCyclicAuditCountLegacyAsync(payload, ct);
            return res.IsSuccess ? Results.Ok(new { message = res.Value }) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("Warehouse_D01117_StartCyclicAuditCount");

        group.MapGet("/legacy/cyclic-audits/{auditId:long}/detail", async (
            long auditId,
            [FromQuery] int? companyId,
            [FromQuery] bool? onlyPending,
            [FromQuery] bool? onlyDifferences,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IWarehouseInventoryService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, companyIdHeader, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var res = await service.GetCyclicAuditDetailLegacyAsync(cid, auditId, onlyPending ?? false, onlyDifferences ?? false, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("Warehouse_D01117_GetCyclicAuditDetail");

        group.MapPut("/legacy/cyclic-audits/{auditId:long}/lines/{lineId:long}", async (
            long auditId,
            long lineId,
            [FromBody] UpdateCyclicAuditSingleLineLegacyRequest request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IWarehouseInventoryService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, companyIdHeader, request.CompanyId, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var payload = request with
            {
                CompanyId = cid,
                AuditId = auditId,
                LineId = lineId,
                User = EndpointTenantResolver.ResolveActor(request.User, tenantContext)
            };
            var res = await service.UpdateCyclicAuditSingleLineLegacyAsync(payload, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("Warehouse_D01117_UpdateCyclicAuditLine");

        group.MapPost("/legacy/cyclic-audits/{auditId:long}/bulk-counts", async (
            long auditId,
            [FromBody] BulkImportCyclicAuditCountsLegacyRequest request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IWarehouseInventoryService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, companyIdHeader, request.CompanyId, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var payload = request with
            {
                CompanyId = cid,
                AuditId = auditId,
                User = EndpointTenantResolver.ResolveActor(request.User, tenantContext)
            };
            var res = await service.BulkImportCyclicAuditCountsLegacyAsync(payload, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("Warehouse_D01117_BulkImportCyclicAuditCounts");

        group.MapPost("/legacy/cyclic-audits/{auditId:long}/close", async (
            long auditId,
            [FromBody] CloseCyclicAuditLegacyRequest request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IWarehouseInventoryService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, companyIdHeader, request.CompanyId, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var payload = request with
            {
                CompanyId = cid,
                AuditId = auditId,
                User = EndpointTenantResolver.ResolveActor(request.User, tenantContext)
            };
            var res = await service.CloseCyclicAuditLegacyAsync(payload, ct);
            return res.IsSuccess ? Results.Ok(new { message = res.Value }) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("Warehouse_D01117_CloseCyclicAudit");

        group.MapPost("/legacy/cyclic-audits/{auditId:long}/product-cards-pdf", async (
            long auditId,
            [FromBody] IReadOnlyList<long>? lineIds,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IWarehouseInventoryService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, companyIdHeader, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var res = await service.GenerateCyclicAuditProductCardsPdfLegacyAsync(cid, auditId, lineIds, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("Warehouse_D01117_GenerateCyclicAuditProductCardsPdf");
    }
}
