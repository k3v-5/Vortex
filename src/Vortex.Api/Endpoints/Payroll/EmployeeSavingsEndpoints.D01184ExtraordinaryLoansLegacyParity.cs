using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Dtos;
using Vortex.Application.Interfaces;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Payroll;

public static partial class EmployeeSavingsEndpoints
{
    private static void MapD01184ExtraordinaryLoansLegacyParity(RouteGroupBuilder employeeSavingsGroup)
    {
        employeeSavingsGroup.MapGet("/extraordinary-loans", async (
            int? companyId,
            int? loanId,
            string? employeeName,
            string? classification,
            string? status,
            IEmployeeSavingsService service,
            ITenantContext ctx,
            CancellationToken ct) =>
        {
            int cid = companyId is > 0 ? companyId.Value : (ctx.CurrentCompanyId > 0 ? ctx.CurrentCompanyId : 1);
            var res = await service.QueryExtraordinarySavingsLoansLegacyAsync(cid, loanId, employeeName, classification, status, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error, code = res.ErrorCode });
        }).WithName("EmployeeSavings_D01184QueryExtraordinaryLoans").RequireAuthorization();

        employeeSavingsGroup.MapPost("/extraordinary-loans/decision", async (
            [FromBody] ExtraordinarySavingsLoanDecisionLegacyRequest request,
            IEmployeeSavingsService service,
            ITenantContext ctx,
            CancellationToken ct) =>
        {
            var req = request with
            {
                CompanyId = request.CompanyId > 0 ? request.CompanyId : (ctx.CurrentCompanyId > 0 ? ctx.CurrentCompanyId : 1),
                PerformedBy = string.IsNullOrWhiteSpace(request.PerformedBy) ? ctx.CurrentUser : request.PerformedBy
            };
            var res = await service.DecideExtraordinarySavingsLoanLegacyAsync(req, ct);
            return res.IsSuccess ? Results.Ok(res.Value)
                : res.ErrorCode == "NOT_FOUND" ? Results.NotFound(new { error = res.Error, code = res.ErrorCode })
                : Results.BadRequest(new { error = res.Error, code = res.ErrorCode });
        }).WithName("EmployeeSavings_D01184DecideExtraordinaryLoan").RequireAuthorization();
    }
}
