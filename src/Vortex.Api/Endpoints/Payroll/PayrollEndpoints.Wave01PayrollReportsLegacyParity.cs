using System;
using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Api.Extensions;
using Vortex.Application.Features.Payroll.Services;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Payroll;

public static partial class PayrollEndpoints
{
    private static void MapWave01PayrollReportsLegacyParity(RouteGroupBuilder group)
    {
        // L1112 brwReporteListaDeRaya.aspx
        group.MapGet("/legacy/lasher-raya-report", async (
            [FromQuery] DateTime? startDateUtc,
            [FromQuery] DateTime? endDateUtc,
            [FromQuery] int? payrollPeriodId,
            [FromQuery] string? department,
            [FromQuery] string? employeeSearch,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IEmployeeService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            var res = await service.QueryLasherRayaReportLegacyAsync(cid, startDateUtc, endDateUtc, payrollPeriodId, department, employeeSearch, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("Payroll_LasherRayaReportWave01");

        // L1119 brwReporteNominaConceptos.aspx
        group.MapGet("/legacy/payroll-concepts-report", async (
            [FromQuery] DateTime? startDateUtc,
            [FromQuery] DateTime? endDateUtc,
            [FromQuery] int? employeeId,
            [FromQuery] string? conceptCode,
            [FromQuery] string? itemType,
            [FromQuery] bool? fiscalOnly,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IEmployeeService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            var res = await service.QueryPayrollConceptsReportLegacyAsync(cid, startDateUtc, endDateUtc, employeeId, conceptCode, itemType, fiscalOnly, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("Payroll_ConceptsReportWave01");

        // L1120 & L1121 brwReporteNominaConceptosDescuentos.aspx / DescuentosProgramados.aspx
        group.MapGet("/legacy/payroll-scheduled-deductions-report", async (
            [FromQuery] DateTime? startDateUtc,
            [FromQuery] DateTime? endDateUtc,
            [FromQuery] int? employeeId,
            [FromQuery] string? employeeName,
            [FromQuery] string? conceptOrLoanType,
            [FromQuery] string? status,
            [FromQuery] string? payrollNumber,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IEmployeeService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            var res = await service.QueryPayrollScheduledDeductionsReportLegacyAsync(cid, startDateUtc, endDateUtc, employeeId, employeeName, conceptOrLoanType, status, payrollNumber, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("Payroll_ScheduledDeductionsReportWave01");

        // L1122 brwReporteNominaIntegraLiquidaciones.aspx
        group.MapGet("/legacy/payroll-settlement-integration-report", async (
            [FromQuery] int? periodFrom,
            [FromQuery] int? periodTo,
            [FromQuery] string? periodType,
            [FromQuery] int? settlementId,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IEmployeeService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            var res = await service.QueryPayrollSettlementIntegrationReportLegacyAsync(cid, periodFrom, periodTo, periodType, settlementId, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("Payroll_SettlementIntegrationReportWave01");

        // L1125 brwReporteOperadoresPorImpuesto.aspx
        group.MapGet("/legacy/operators-by-tax-type-report", async (
            [FromQuery] string? deductionOrTaxFilter,
            [FromQuery] string? driverSearch,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IEmployeeService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            var res = await service.QueryOperatorsByTaxTypeReportLegacyAsync(cid, deductionOrTaxFilter, driverSearch, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("Payroll_OperatorsByTaxTypeReportWave01");

        // L1126 brwReporteOrigenRecibos.aspx
        group.MapGet("/legacy/receipts-origin-report", async (
            [FromQuery] DateTime? startDateUtc,
            [FromQuery] DateTime? endDateUtc,
            [FromQuery] int? operatorId,
            [FromQuery] string? calculationToken,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IEmployeeService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            var res = await service.QueryReceiptsOriginReportLegacyAsync(cid, startDateUtc, endDateUtc, operatorId, calculationToken, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("Payroll_ReceiptsOriginReportWave01");
    }
}
