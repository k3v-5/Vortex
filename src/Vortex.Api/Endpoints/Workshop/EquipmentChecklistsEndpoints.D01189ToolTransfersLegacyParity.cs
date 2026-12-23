using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Api.Extensions;
using Vortex.Application.Dtos;
using Vortex.Application.Features.EquipmentChecklist.Services;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Workshop;

public static partial class EquipmentChecklistsEndpoints
{
    private static void MapD01189ToolTransfersLegacyParity(RouteGroupBuilder eclGroup)
    {
        eclGroup.MapGet("/legacy/tool-transfers/available", async (
            int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            string? warehouseLocation,
            string? filter,
            ITenantContext tenantContext,
            IEquipmentChecklistService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            var res = await service.QueryWarehouseAvailableToolsLegacyAsync(cid, warehouseLocation, filter, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("EquipmentChecklist_D01189AvailableToolsLegacy");

        eclGroup.MapGet("/legacy/tool-transfers/worker", async (
            int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            string workerName,
            ITenantContext tenantContext,
            IEquipmentChecklistService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            var res = await service.ListWorkerAssignedToolsLegacyAsync(cid, workerName, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("EquipmentChecklist_D01189WorkerToolsLegacy");

        eclGroup.MapPost("/legacy/tool-transfers/batch", async (
            [FromBody] BatchToolTransferLegacyRequest request,
            int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IEquipmentChecklistService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, request.CompanyId, tenantContext);
            var req = request with
            {
                CompanyId = cid,
                User = string.IsNullOrWhiteSpace(request.User) ? tenantContext.CurrentUser : request.User
            };
            var res = await service.ExecuteBatchToolTransferLegacyAsync(cid, req, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("EquipmentChecklist_D01189BatchToolTransferLegacy");
    }
}
