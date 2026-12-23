using System.Linq;
using System.Threading;
using FluentValidation;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Features.PayrollRuns.DTOs;
using Vortex.Application.Features.PayrollRuns.Services;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Payroll;

public static partial class PayrollRunsEndpoints
{
    private static void MapOperatorSalaryClassificationParity(RouteGroupBuilder payrollRunGroup)
    {
        payrollRunGroup.MapGet("/operator-classification-tiers", async (
            [FromQuery] int? companyId,
            [FromQuery] int? tabulatorId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IPayrollRunService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var result = await service.GetOperatorSalaryClassificationTiersAsync(cid, tabulatorId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("PayrollRuns_GetOperatorClassificationTiers");

        payrollRunGroup.MapPost("/operator-classification-tiers", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromBody] CreateOperatorSalaryClassificationTierRequest request,
            IValidator<CreateOperatorSalaryClassificationTierRequest> validator,
            ITenantContext tenantContext,
            IPayrollRunService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var validation = await validator.ValidateAsync(request, ct);
            if (!validation.IsValid)
                return Results.BadRequest(new { errors = validation.Errors.Select(e => e.ErrorMessage) });

            var adjusted = request with { User = tenantContext.CurrentUser ?? request.User };
            var result = await service.CreateOperatorSalaryClassificationTierAsync(cid, adjusted, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("PayrollRuns_CreateOperatorClassificationTier");

        payrollRunGroup.MapDelete("/operator-classification-tiers/{id:int}", async (
            int id,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IPayrollRunService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var result = await service.DeleteOperatorSalaryClassificationTierAsync(cid, id, tenantContext.CurrentUser, ct);
            return result.IsSuccess ? Results.Ok(new { message = result.Value }) : Results.BadRequest(new { error = result.Error });
        }).WithName("PayrollRuns_DeleteOperatorClassificationTier");
    }
}
