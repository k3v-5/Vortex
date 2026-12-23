using System;
using System.Threading;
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
    private static void MapD01173MasterBitacoraAndOpenOrdersLegacyParity(RouteGroupBuilder group)
    {
        group.MapGet("/master-bitacora-report", async (
            DateTime? startDateUtc,
            DateTime? endDateUtc,
            string? timeInterval,
            string? groupByField,
            string? includeWorkshop,
            string? excludeWorkshop,
            string? includeUnit,
            string? excludeUnit,
            string? includeTask,
            string? excludeTask,
            string? includeMaintType,
            string? excludeMaintType,
            string? reportMode,
            int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IWorkshopService service,
            CancellationToken ct) =>
        {
            var resolvedCompanyId = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            var result = await service.QueryWorkshopMasterBitacoraReportLegacyAsync(
                resolvedCompanyId, startDateUtc, endDateUtc, timeInterval, groupByField,
                includeWorkshop, excludeWorkshop, includeUnit, excludeUnit,
                includeTask, excludeTask, includeMaintType, excludeMaintType, reportMode, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : EndpointTenantResolver.MapFailure(result);
        }).RequireAuthorization().WithName("QueryWorkshopMasterBitacoraReportD01173");

        group.MapPost("/master-bitacora-report", async (
            [FromBody] SaveWorkshopMasterBitacoraRecordLegacyRequest request,
            int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IWorkshopService service,
            CancellationToken ct) =>
        {
            var resolvedCompanyId = EndpointTenantResolver.ResolveStrictCompanyId(request.CompanyId > 0 ? request.CompanyId : companyId, headerCompanyId, null, tenantContext);
            var result = await service.SaveWorkshopMasterBitacoraRecordLegacyAsync(request with { CompanyId = resolvedCompanyId }, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : EndpointTenantResolver.MapFailure(result);
        }).RequireAuthorization().WithName("SaveWorkshopMasterBitacoraRecordD01173");

        group.MapGet("/open-orders-monitor", async (
            int? workOrderId,
            string? economicNumber,
            string? workshopName,
            DateTime? startDateUtc,
            DateTime? endDateUtc,
            int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IWorkshopService service,
            CancellationToken ct) =>
        {
            var resolvedCompanyId = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            var result = await service.QueryOpenMaintenanceOrdersMonitorLegacyAsync(
                resolvedCompanyId, workOrderId, economicNumber, workshopName, startDateUtc, endDateUtc, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : EndpointTenantResolver.MapFailure(result);
        }).RequireAuthorization().WithName("QueryOpenMaintenanceOrdersMonitorD01173");

        group.MapPost("/open-orders-monitor", async (
            [FromBody] SaveOpenMaintenanceOrderMonitorLegacyRequest request,
            int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IWorkshopService service,
            CancellationToken ct) =>
        {
            var resolvedCompanyId = EndpointTenantResolver.ResolveStrictCompanyId(request.CompanyId > 0 ? request.CompanyId : companyId, headerCompanyId, null, tenantContext);
            var result = await service.SaveOpenMaintenanceOrderMonitorLegacyAsync(request with { CompanyId = resolvedCompanyId }, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : EndpointTenantResolver.MapFailure(result);
        }).RequireAuthorization().WithName("SaveOpenMaintenanceOrderMonitorD01173");
    }
}
