using System;
using System.Threading;
using FluentValidation;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Api.Extensions;
using Vortex.Application.Dtos;
using Vortex.Application.Interfaces;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Settlement;

public static partial class DriverSettlementPayrollEndpoints
{
    private static void MapD01204SettlementReportsLegacyParity(RouteGroupBuilder group)
    {
        // L1110 brwReporteliquidacion.aspx
        group.MapGet("/legacy/driver-settlements-report", async (
            [FromQuery] int? settlementId,
            [FromQuery] string? driverName,
            [FromQuery] int? driverEmployeeId,
            [FromQuery] DateTime? startDateUtc,
            [FromQuery] DateTime? endDateUtc,
            [FromQuery] string? folio,
            [FromQuery] string? statusMode,
            [FromQuery] DateTime? stampStartDateUtc,
            [FromQuery] DateTime? stampEndDateUtc,
            [FromQuery] string? bankReference,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IDriverSettlementPayrollService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            var res = await service.QueryDriverSettlementsReportLegacyAsync(
                cid,
                settlementId,
                driverName,
                driverEmployeeId,
                startDateUtc,
                endDateUtc,
                folio,
                statusMode,
                stampStartDateUtc,
                stampEndDateUtc,
                bankReference,
                ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("DriverSettlement_ReportD01204");

        group.MapPost("/legacy/driver-settlements-report/batch-action", async (
            [FromBody] BatchSettlementOperationLegacyRequest request,
            [FromQuery] int? companyId,
            [FromQuery] string? user,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            IValidator<BatchSettlementOperationLegacyRequest> validator,
            ITenantContext tenantContext,
            IDriverSettlementPayrollService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, request.CompanyId, tenantContext);
            var actor = EndpointTenantResolver.ResolveActor(user ?? request.PerformedBy, tenantContext);
            var normalized = request with { CompanyId = cid, PerformedBy = actor };
            var validationError = await EndpointTenantResolver.ValidateRequestAsync(validator, normalized, ct);
            if (validationError is not null) return validationError;
            var res = await service.ExecuteBatchSettlementOperationLegacyAsync(normalized, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("DriverSettlement_BatchActionD01204");

        // L1111 brwReporteLiquidacionesTimbradas.aspx
        group.MapGet("/legacy/stamped-or-negative-settlements-report", async (
            [FromQuery] string? operatorName,
            [FromQuery] DateTime? startDateUtc,
            [FromQuery] DateTime? endDateUtc,
            [FromQuery] string? mode,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IDriverSettlementPayrollService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            var res = await service.QueryStampedOrNegativeSettlementsReportLegacyAsync(
                cid,
                operatorName,
                startDateUtc,
                endDateUtc,
                mode,
                ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("DriverSettlement_StampedOrNegativeReportD01204");

        group.MapPost("/legacy/stamped-or-negative-settlements-report/batch-stamp", async (
            [FromBody] BatchStampPositiveNegativeLegacyRequest request,
            [FromQuery] int? companyId,
            [FromQuery] string? user,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            IValidator<BatchStampPositiveNegativeLegacyRequest> validator,
            ITenantContext tenantContext,
            IDriverSettlementPayrollService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, request.CompanyId, tenantContext);
            var actor = EndpointTenantResolver.ResolveActor(user ?? request.PerformedBy, tenantContext);
            var normalized = request with { CompanyId = cid, PerformedBy = actor };
            var validationError = await EndpointTenantResolver.ValidateRequestAsync(validator, normalized, ct);
            if (validationError is not null) return validationError;
            var res = await service.BatchStampPositiveNegativeSettlementsLegacyAsync(normalized, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("DriverSettlement_BatchStampPositiveNegativeD01204");
    }
}
