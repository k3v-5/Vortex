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

public static partial class ExtraordinaryExpensesEndpoints
{
    public static void MapD01203ExtraordinaryReportsLegacyParity(RouteGroupBuilder group)
    {
        // L1103 brwReporteGastosEsxtraordinariosTimbres.aspx
        group.MapGet("/legacy/extraordinary-receipts-stamping-report", async (
            [FromQuery] int? receiptId,
            [FromQuery] string? employeeName,
            [FromQuery] DateTime? startDateUtc,
            [FromQuery] DateTime? endDateUtc,
            [FromQuery] string? folio,
            [FromQuery] string? stampingStatus,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IExtraordinaryExpenseService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            var res = await service.QueryExtraordinaryReceiptsStampingReportLegacyAsync(
                cid,
                receiptId,
                employeeName,
                startDateUtc,
                endDateUtc,
                folio,
                stampingStatus,
                ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("ExtraordinaryExpenses_ReceiptsStampingReportD01203");

        group.MapPost("/legacy/extraordinary-receipts-stamping-report/stamp-or-cancel", async (
            [FromBody] StampOrCancelExtraordinaryReceiptLegacyRequest request,
            [FromQuery] int? companyId,
            [FromQuery] string? user,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            IValidator<StampOrCancelExtraordinaryReceiptLegacyRequest> validator,
            ITenantContext tenantContext,
            IExtraordinaryExpenseService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, request.CompanyId, tenantContext);
            var actor = EndpointTenantResolver.ResolveActor(user ?? request.PerformedBy, tenantContext);
            var normalized = request with { CompanyId = cid, PerformedBy = actor };
            var validationError = await EndpointTenantResolver.ValidateRequestAsync(validator, normalized, ct);
            if (validationError is not null) return validationError;
            var res = await service.StampOrCancelExtraordinaryPayrollReceiptLegacyAsync(normalized, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("ExtraordinaryExpenses_StampOrCancelReceiptD01203");

        // L1104 brwReporteGastosExtraordinarios.aspx
        group.MapGet("/legacy/extraordinary-expenses-report", async (
            [FromQuery] string? driverName,
            [FromQuery] string? createdByUser,
            [FromQuery] DateTime? startDateUtc,
            [FromQuery] DateTime? endDateUtc,
            [FromQuery] string? status,
            [FromQuery] int? receiptMasterId,
            [FromQuery] string? tripOrUnitFilter,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IExtraordinaryExpenseService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            var res = await service.QueryExtraordinaryExpensesReportLegacyAsync(
                cid,
                driverName,
                createdByUser,
                startDateUtc,
                endDateUtc,
                status,
                receiptMasterId,
                tripOrUnitFilter,
                ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("ExtraordinaryExpenses_ReportD01203");

        group.MapPost("/legacy/extraordinary-expenses-report/{receiptMasterId:int}/sign", async (
            int receiptMasterId,
            [FromQuery] int? companyId,
            [FromQuery] string? user,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IExtraordinaryExpenseService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            var actor = EndpointTenantResolver.ResolveActor(user, tenantContext);
            var res = await service.SignExtraordinaryExpenseReceiptLegacyAsync(cid, receiptMasterId, actor, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("ExtraordinaryExpenses_SignReceiptD01203");
    }
}
