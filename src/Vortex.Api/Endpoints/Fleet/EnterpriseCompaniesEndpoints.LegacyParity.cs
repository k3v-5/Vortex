using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Dtos;
using Vortex.Application.Features.FleetMaster.Services;

namespace Vortex.Api.Endpoints.Fleet;

public static class EnterpriseCompaniesEndpointsLegacyParity
{
    public static void MapCompanyLegacyParity(RouteGroupBuilder enterpriseGroup)
    {
        enterpriseGroup.MapPost("/legacy-save", async (
            [FromBody] SaveEnterpriseCompanyLegacyRequest request,
            IFleetMasterService service,
            CancellationToken ct) =>
        {
            var result = await service.SaveCompanyLegacyAsync(request, ct);
            return result.IsSuccess
                ? Results.Ok(new { message = "Empresa registrada correctamente", data = result.Value })
                : Results.BadRequest(new { error = result.Error });
        }).WithName("Enterprise_SaveCompanyLegacy");

        enterpriseGroup.MapDelete("/legacy-delete/{id:int}", async (
            int id,
            [FromQuery] string? user,
            IFleetMasterService service,
            CancellationToken ct) =>
        {
            var result = await service.DeleteCompanyLegacyAsync(id, user ?? "SYSTEM", ct);
            return result.IsSuccess
                ? Results.Ok(new { message = result.Value })
                : Results.BadRequest(new { error = result.Error });
        }).WithName("Enterprise_DeleteCompanyLegacy");

        EnterpriseCompaniesEndpointsD0187LegacyParity.MapCompanyParametersLegacyParity(enterpriseGroup);
        EnterpriseCompaniesEndpointsD0188LegacyParity.MapCompanyPayrollRiskLegacyParity(enterpriseGroup);
    }
}
