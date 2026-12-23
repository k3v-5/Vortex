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
    private static void MapD01173SalaryCalcAndCostCenterLegacyParity(RouteGroupBuilder group)
    {
        group.MapGet("/salary-simulator", async (
            string? workerName,
            int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IPayrollService service,
            CancellationToken ct) =>
        {
            var resolvedCompanyId = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            var result = await service.QueryPayrollSalarySimulationsLegacyAsync(resolvedCompanyId, workerName, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : EndpointTenantResolver.MapFailure(result);
        }).RequireAuthorization().WithName("QueryPayrollSalarySimulationsD01173");

        group.MapPost("/salary-simulator/calculate", async (
            [FromBody] CalculatePayrollSalarySimulationLegacyRequest request,
            int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IPayrollService service,
            CancellationToken ct) =>
        {
            var resolvedCompanyId = EndpointTenantResolver.ResolveStrictCompanyId(request.CompanyId > 0 ? request.CompanyId : companyId, headerCompanyId, null, tenantContext);
            var result = await service.CalculatePayrollSalarySimulationLegacyAsync(request with { CompanyId = resolvedCompanyId }, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : EndpointTenantResolver.MapFailure(result);
        }).RequireAuthorization().WithName("CalculatePayrollSalarySimulationD01173");

        group.MapGet("/receipt-cost-centers", async (
            string? operatorName,
            string? payrollNumber,
            int? receiptId,
            int? payrollCatalogId,
            int? periodId,
            bool? onlyUnassigned,
            int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IPayrollService service,
            CancellationToken ct) =>
        {
            var resolvedCompanyId = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            var result = await service.QueryPayrollReceiptCostCentersLegacyAsync(
                resolvedCompanyId, operatorName, payrollNumber, receiptId, payrollCatalogId, periodId, onlyUnassigned, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : EndpointTenantResolver.MapFailure(result);
        }).RequireAuthorization().WithName("QueryPayrollReceiptCostCentersD01173");

        group.MapPost("/receipt-cost-centers", async (
            [FromBody] SavePayrollReceiptCostCenterLegacyRequest request,
            int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IPayrollService service,
            CancellationToken ct) =>
        {
            var resolvedCompanyId = EndpointTenantResolver.ResolveStrictCompanyId(request.CompanyId > 0 ? request.CompanyId : companyId, headerCompanyId, null, tenantContext);
            var result = await service.SavePayrollReceiptCostCenterLegacyAsync(request with { CompanyId = resolvedCompanyId }, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : EndpointTenantResolver.MapFailure(result);
        }).RequireAuthorization().WithName("SavePayrollReceiptCostCenterD01173");

        group.MapPost("/receipt-cost-centers/batch-assign", async (
            [FromBody] BatchAssignReceiptCostCenterLegacyRequest request,
            int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IPayrollService service,
            CancellationToken ct) =>
        {
            var resolvedCompanyId = EndpointTenantResolver.ResolveStrictCompanyId(request.CompanyId > 0 ? request.CompanyId : companyId, headerCompanyId, null, tenantContext);
            var result = await service.BatchAssignReceiptCostCenterLegacyAsync(request with { CompanyId = resolvedCompanyId }, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : EndpointTenantResolver.MapFailure(result);
        }).RequireAuthorization().WithName("BatchAssignReceiptCostCenterD01173");

        group.MapPost("/receipt-cost-centers/{recordId:int}/clear", async (
            int recordId,
            string? user,
            int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IPayrollService service,
            CancellationToken ct) =>
        {
            var resolvedCompanyId = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            var result = await service.ClearPayrollReceiptCostCenterLegacyAsync(resolvedCompanyId, recordId, user ?? tenantContext.CurrentUser, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : EndpointTenantResolver.MapFailure(result);
        }).RequireAuthorization().WithName("ClearPayrollReceiptCostCenterD01173");
    }
}
