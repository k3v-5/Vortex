using System;
using System.Threading;
using FluentValidation;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Api.Extensions;
using Vortex.Application.Dtos;
using Vortex.Application.Features.GeneralLedger;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Accounting;

public static partial class GeneralLedgerEndpoints
{
    private static void MapD01204PoliciesAndDailyLedgerLegacyParity(RouteGroupBuilder group)
    {
        // L1106 brwReporteImprimirPolizasEnProceso.aspx
        group.MapGet("/legacy/in-process-policies-report", async (
            [FromQuery] bool? fiscalAccountingMode,
            [FromQuery] string? bankAccount,
            [FromQuery] DateTime? startDateUtc,
            [FromQuery] DateTime? endDateUtc,
            [FromQuery] string? entryNumber,
            [FromQuery] int? fiscalMonth,
            [FromQuery] int? fiscalYear,
            [FromQuery] string? concept,
            [FromQuery] string? folio,
            [FromQuery] string? originSource,
            [FromQuery] string? sourceSystem,
            [FromQuery] string? beneficiary,
            [FromQuery] string? status,
            [FromQuery] string? entryType,
            [FromQuery] int? maxRows,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IGeneralLedgerService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            var res = await service.QueryInProcessPoliciesReportLegacyAsync(
                cid,
                fiscalAccountingMode ?? false,
                bankAccount,
                startDateUtc,
                endDateUtc,
                entryNumber,
                fiscalMonth,
                fiscalYear,
                concept,
                folio,
                originSource,
                sourceSystem,
                beneficiary,
                status,
                entryType,
                maxRows ?? 500,
                ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("GeneralLedger_InProcessPoliciesReportD01204");

        group.MapPost("/legacy/in-process-policies-report/print", async (
            [FromBody] BatchPrintPoliciesLegacyRequest request,
            [FromQuery] int? companyId,
            [FromQuery] string? user,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            IValidator<BatchPrintPoliciesLegacyRequest> validator,
            ITenantContext tenantContext,
            IGeneralLedgerService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, request.CompanyId, tenantContext);
            var actor = EndpointTenantResolver.ResolveActor(user ?? request.PerformedBy, tenantContext);
            var normalized = request with { CompanyId = cid, PerformedBy = actor };
            var validationError = await EndpointTenantResolver.ValidateRequestAsync(validator, normalized, ct);
            if (validationError is not null) return validationError;
            var res = await service.BatchPrintInProcessPoliciesLegacyAsync(normalized, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("GeneralLedger_PrintInProcessPoliciesD01204");

        // L1109 brwreportelibrodediario.aspx
        group.MapGet("/legacy/daily-journal-book-report", async (
            [FromQuery] string? entryType,
            [FromQuery] string? fromNumber,
            [FromQuery] string? toNumber,
            [FromQuery] bool? allEntries,
            [FromQuery] bool? filterByDate,
            [FromQuery] DateTime? startDateUtc,
            [FromQuery] DateTime? endDateUtc,
            [FromQuery] string? accountCode,
            [FromQuery] string? costCenter,
            [FromQuery] string? originSource,
            [FromQuery] string? beneficiary,
            [FromQuery] string? reference,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IGeneralLedgerService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            var res = await service.QueryDailyJournalBookReportLegacyAsync(
                cid,
                entryType,
                fromNumber,
                toNumber,
                allEntries ?? false,
                filterByDate ?? true,
                startDateUtc,
                endDateUtc,
                accountCode,
                costCenter,
                originSource,
                beneficiary,
                reference,
                ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("GeneralLedger_DailyJournalBookReportD01204");
    }
}
