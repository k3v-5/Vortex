using System.Linq;
using System.Threading;
using FluentValidation;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Features.WorkforceAttendance.DTOs;
using Vortex.Application.Features.WorkforceAttendance.Services;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Payroll;

public static partial class WorkforceAttendanceEndpoints
{
    private static void MapSeparationReasonsParity(RouteGroupBuilder wfaGroup)
    {
        wfaGroup.MapGet("/separation-reasons/{id:int}", async (
            int id,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IWorkforceAttendanceService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var result = await service.GetSeparationReasonByIdAsync(cid, id, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound(new { error = result.Error });
        }).WithName("WorkforceAttendance_GetSeparationReasonById");

        wfaGroup.MapPost("/separation-reasons/legacy-save", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromBody] SaveLegacySeparationReasonRequest request,
            IValidator<SaveLegacySeparationReasonRequest> validator,
            ITenantContext tenantContext,
            IWorkforceAttendanceService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var validation = await validator.ValidateAsync(request, ct);
            if (!validation.IsValid)
                return Results.BadRequest(new { errors = validation.Errors.Select(e => e.ErrorMessage) });

            var adjusted = request with { User = tenantContext.CurrentUser ?? request.User };
            var result = await service.SaveLegacySeparationReasonAsync(cid, adjusted, ct);
            return result.IsSuccess
                ? Results.Ok(result.Value)
                : Results.BadRequest(new { error = result.Error, code = result.ErrorCode });
        }).WithName("WorkforceAttendance_SaveLegacySeparationReason");

        wfaGroup.MapDelete("/separation-reasons/{id:int}/legacy-delete", async (
            int id,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IWorkforceAttendanceService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var result = await service.DeleteLegacySeparationReasonAsync(cid, id, tenantContext.CurrentUser, ct);
            return result.IsSuccess ? Results.Ok(new { message = result.Value }) : Results.BadRequest(new { error = result.Error });
        }).WithName("WorkforceAttendance_DeleteLegacySeparationReason");
    }
}
