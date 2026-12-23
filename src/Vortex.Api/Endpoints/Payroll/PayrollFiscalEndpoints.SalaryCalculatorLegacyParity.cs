using System;
using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Dtos;
using Vortex.Application.Interfaces;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Payroll;

public static partial class PayrollFiscalEndpoints
{
    private static void MapSalaryCalculatorLegacyParity(RouteGroupBuilder group)
    {
        group.MapGet("/legacy/salary-calculator/seniority-info", async (
            DateTime hireDate,
            DateTime? calcDate,
            int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IPayrollFiscalService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictLegacyCompanyId(0, companyId, companyIdHeader, tenantContext);
            if (cid <= 0)
                return Results.BadRequest(new { error = "Empresa requerida." });

            var result = await service.GetSeniorityTableInfoLegacyAsync(
                cid,
                hireDate,
                calcDate ?? DateTime.UtcNow.Date,
                ct);
            return Results.Ok(result);
        }).WithName("PayrollFiscal_Legacy_SalaryCalculator_SeniorityInfo");

        group.MapGet("/legacy/salary-calculator/period-info", async (
            string? periodType,
            DateTime? calcDate,
            int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IPayrollFiscalService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictLegacyCompanyId(0, companyId, companyIdHeader, tenantContext);
            if (cid <= 0)
                return Results.BadRequest(new { error = "Empresa requerida." });

            var result = await service.GetPeriodTypeInfoLegacyAsync(
                cid,
                periodType ?? "Weekly",
                calcDate ?? DateTime.UtcNow.Date,
                ct);
            return Results.Ok(result);
        }).WithName("PayrollFiscal_Legacy_SalaryCalculator_PeriodInfo");

        group.MapPost("/legacy/salary-calculator/simulate", async (
            [FromBody] SalaryCalculatorLegacyRequest request,
            int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IPayrollFiscalService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictLegacyCompanyId(request.CompanyId, companyId, companyIdHeader, tenantContext);
            if (cid <= 0)
                return Results.BadRequest(new { error = "Empresa requerida." });

            var result = await service.SimulateSalaryCalculatorLegacyAsync(
                request with { CompanyId = cid },
                ct);
            return Results.Ok(result);
        }).WithName("PayrollFiscal_Legacy_SalaryCalculator_Simulate");
    }

    private static int ResolveStrictLegacyCompanyId(
        int bodyCompanyId,
        int? queryCompanyId,
        int? headerCompanyId,
        ITenantContext tenantContext)
    {
        if (bodyCompanyId > 0) return bodyCompanyId;
        if (queryCompanyId.HasValue && queryCompanyId.Value > 0) return queryCompanyId.Value;
        if (headerCompanyId.HasValue && headerCompanyId.Value > 0) return headerCompanyId.Value;
        return tenantContext.CurrentCompanyId > 0 ? tenantContext.CurrentCompanyId : 0;
    }
}
