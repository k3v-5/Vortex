using System;
using System.Collections.Generic;
using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Api.Extensions;
using Vortex.Application.Dtos;
using Vortex.Application.Features.Payroll;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Payroll;

public static partial class PayrollEndpoints
{
    private static void MapD01175ProvisionsTimbradoLegacyParity(RouteGroupBuilder payrollGroup)
    {
        payrollGroup.MapGet("/annual-provisions-report", async (
            [FromQuery] int? companyId,
            [FromQuery] string? payrollNumber,
            [FromQuery] string? employeeName,
            [FromQuery] string? rfc,
            [FromQuery] int? payrollCatalogId,
            [FromQuery] int? fiscalScheme,
            [FromQuery] int? fiscalYear,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IPayrollService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var res = await service.QueryPayrollAnnualProvisionsLegacyAsync(cid, payrollNumber, employeeName, rfc, payrollCatalogId, fiscalScheme, fiscalYear, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("Payroll_D01175_QueryAnnualProvisions");

        payrollGroup.MapPost("/annual-provisions-report", async (
            [FromBody] SavePayrollAnnualProvisionReportLegacyRequest request,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IPayrollService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(request.CompanyId, headerCompanyId, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var res = await service.SavePayrollAnnualProvisionLegacyAsync(request with { CompanyId = cid }, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("Payroll_D01175_SaveAnnualProvision");

        payrollGroup.MapGet("/ordinary-stamp-report", async (
            [FromQuery] int? companyId,
            [FromQuery] int? liquidationId,
            [FromQuery] string? employeeName,
            [FromQuery] DateTime? startDateUtc,
            [FromQuery] DateTime? endDateUtc,
            [FromQuery] string? folio,
            [FromQuery] string? serie,
            [FromQuery] string? stampStatus,
            [FromQuery] int? depositBatchId,
            [FromQuery] string? bankReference,
            [FromQuery] string? payrollNumber,
            [FromQuery] int? payrollCatalogId,
            [FromQuery] int? categoryId,
            [FromQuery] int? periodTypeId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IPayrollService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var res = await service.QueryPayrollOrdinaryStampReportLegacyAsync(
                cid, liquidationId, employeeName, startDateUtc, endDateUtc, folio, serie, stampStatus,
                depositBatchId, bankReference, payrollNumber, payrollCatalogId, categoryId, periodTypeId, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("Payroll_D01175_QueryOrdinaryStampReport");

        payrollGroup.MapPost("/ordinary-stamp-report", async (
            [FromBody] SavePayrollOrdinaryStampRecordLegacyRequest request,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IPayrollService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(request.CompanyId, headerCompanyId, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var res = await service.SavePayrollOrdinaryStampRecordLegacyAsync(request with { CompanyId = cid }, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("Payroll_D01175_SaveOrdinaryStampRecord");

        payrollGroup.MapPost("/ordinary-stamp-report/stamp", async (
            [FromBody] BatchStampPayrollReceiptsLegacyRequest request,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IPayrollService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(request.CompanyId, headerCompanyId, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var res = await service.StampOrdinaryPayrollReceiptsLegacyAsync(request with { CompanyId = cid }, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("Payroll_D01175_StampOrdinaryReceipts");

        payrollGroup.MapPost("/ordinary-stamp-report/cancel", async (
            [FromBody] BatchCancelPayrollReceiptsLegacyRequest request,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IPayrollService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(request.CompanyId, headerCompanyId, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var res = await service.CancelOrdinaryPayrollReceiptsLegacyAsync(request with { CompanyId = cid }, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("Payroll_D01175_CancelOrdinaryReceipts");

        payrollGroup.MapPost("/ordinary-stamp-report/documents", async (
            [FromQuery] int? companyId,
            [FromBody] List<int> recordIds,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IPayrollService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var res = await service.GetOrdinaryStampDocumentPacketsLegacyAsync(cid, recordIds, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("Payroll_D01175_GetOrdinaryStampDocs");

        payrollGroup.MapGet("/aguinaldo-stamp-report", async (
            [FromQuery] int? companyId,
            [FromQuery] int? liquidationId,
            [FromQuery] string? employeeName,
            [FromQuery] string? folio,
            [FromQuery] string? serie,
            [FromQuery] string? stampStatus,
            [FromQuery] int? depositBatchId,
            [FromQuery] string? bankReference,
            [FromQuery] string? payrollNumber,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IPayrollService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var res = await service.QueryPayrollAguinaldoStampReportLegacyAsync(
                cid, liquidationId, employeeName, folio, serie, stampStatus, depositBatchId, bankReference, payrollNumber, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("Payroll_D01175_QueryAguinaldoStampReport");

        payrollGroup.MapPost("/aguinaldo-stamp-report", async (
            [FromBody] SavePayrollAguinaldoStampRecordLegacyRequest request,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IPayrollService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(request.CompanyId, headerCompanyId, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var res = await service.SavePayrollAguinaldoStampRecordLegacyAsync(request with { CompanyId = cid }, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("Payroll_D01175_SaveAguinaldoStampRecord");

        payrollGroup.MapPost("/aguinaldo-stamp-report/stamp", async (
            [FromBody] BatchStampPayrollReceiptsLegacyRequest request,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IPayrollService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(request.CompanyId, headerCompanyId, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var res = await service.StampAguinaldoPayrollReceiptsLegacyAsync(request with { CompanyId = cid }, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("Payroll_D01175_StampAguinaldoReceipts");

        payrollGroup.MapPost("/aguinaldo-stamp-report/cancel", async (
            [FromBody] BatchCancelPayrollReceiptsLegacyRequest request,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IPayrollService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(request.CompanyId, headerCompanyId, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var res = await service.CancelAguinaldoPayrollReceiptsLegacyAsync(request with { CompanyId = cid }, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("Payroll_D01175_CancelAguinaldoReceipts");

        payrollGroup.MapPost("/aguinaldo-stamp-report/documents", async (
            [FromQuery] int? companyId,
            [FromBody] List<int> recordIds,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IPayrollService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var res = await service.GetAguinaldoStampDocumentPacketsLegacyAsync(cid, recordIds, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("Payroll_D01175_GetAguinaldoStampDocs");
    }
}
