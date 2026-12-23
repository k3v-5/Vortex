using System.Threading;
using FluentValidation;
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
    private static void MapWave26PayrollOtherEndpoints(RouteGroupBuilder group)
    {
        group.MapPost("/wave26/ptu-overtime-homeoffice-amarradores", async (
            [FromBody] PayrollPtuOvertimeHomeOfficeWave26Request request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IValidator<PayrollPtuOvertimeHomeOfficeWave26Request> validator,
            IPayrollService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, request.CompanyId, tenantContext);
            var normalized = request with { CompanyId = cid };
            if (await EndpointTenantResolver.ValidateRequestAsync(validator, normalized, ct) is { } validationError)
                return validationError;

            var res = await service.SavePtuOvertimeHomeOfficeOrAmarradoresWave26Async(normalized, ct);
            return res.IsSuccess
                ? Results.Ok(new { recordId = res.Value!.RecordId, message = res.Value.Message })
                : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("Payroll_Wave26PtuOvertimeHomeOfficeAmarradores");
    }
}
