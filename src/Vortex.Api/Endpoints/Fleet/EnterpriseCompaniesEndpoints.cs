using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Features.FleetMaster.DTOs;
using Vortex.Application.Features.FleetMaster.Services;

namespace Vortex.Api.Endpoints.Fleet;

public static class EnterpriseCompaniesEndpoints
{
    public static IEndpointRouteBuilder MapEnterpriseCompaniesEndpoints(this IEndpointRouteBuilder app)
    {
        var enterpriseGroup = app.MapGroup("/api/v1/enterprise/companies").WithTags("Enterprise Companies");

        enterpriseGroup.MapGet("/", async (
            IFleetMasterService service,
            CancellationToken ct) =>
        {
            var result = await service.GetCompaniesAsync(ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result);
        }).WithName("GetEnterpriseCompanies");

        enterpriseGroup.MapGet("/{id:int}", async (
            int id,
            IFleetMasterService service,
            CancellationToken ct) =>
        {
            var result = await service.GetCompanyByIdAsync(id, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound(result);
        }).WithName("GetEnterpriseCompanyById");

        enterpriseGroup.MapPost("/", async (
            CreateCompanyRequest request,
            IFleetMasterService service,
            CancellationToken ct) =>
        {
            var result = await service.CreateCompanyAsync(request, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/enterprise/companies/{result.Value.Id}", result.Value) : Results.BadRequest(result);
        }).WithName("CreateEnterpriseCompany");

        enterpriseGroup.MapPut("/{id:int}", async (
            int id,
            UpdateCompanyRequest request,
            IFleetMasterService service,
            CancellationToken ct) =>
        {
            var result = await service.UpdateCompanyAsync(id, request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result);
        }).WithName("UpdateEnterpriseCompany");

        enterpriseGroup.MapGet("/{id:int}/compliance", async (
            int id,
            IFleetMasterService service,
            CancellationToken ct) =>
        {
            var result = await service.ValidateCompanyComplianceAsync(id, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result);
        }).WithName("ValidateCompanyCompliance");

        enterpriseGroup.MapPost("/validate-csd", async (
            ValidateCompanyCsdRequest request,
            ICompanyProvisioningService provisioningService,
            CancellationToken ct) =>
        {
            var result = await provisioningService.ValidateCsdAsync(request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result);
        }).WithName("ValidateEnterpriseCompanyCsd");

        enterpriseGroup.MapPost("/provision", async (
            ProvisionCompanyRequest request,
            ICompanyProvisioningService provisioningService,
            CancellationToken ct) =>
        {
            var result = await provisioningService.ProvisionCompanyAsync(request, ct);
            return result.IsSuccess
                ? Results.Created($"/api/v1/enterprise/companies/{result.Value!.Company.Id}", result.Value)
                : Results.BadRequest(result);
        }).WithName("ProvisionEnterpriseCompany");

        EnterpriseCompaniesEndpointsLegacyParity.MapCompanyLegacyParity(enterpriseGroup);

        return app;
    }
}
