using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Dtos;
using Vortex.Application.Interfaces;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Payroll;

public static class EmployeeUniformsEndpoints
{
    public static IEndpointRouteBuilder MapEmployeeUniformsEndpoints(this IEndpointRouteBuilder app)
    {
        var uniformGroup = app.MapGroup("/api/v1/employee-uniforms").WithTags("EmployeeUniforms");

        uniformGroup.MapGet("/metrics", async (int? companyId, ITenantContext tenantContext, IEmployeeUniformService service, CancellationToken ct) =>
        {
            var result = await service.GetMetricsSummaryAsync(ResolveCompanyId(companyId, tenantContext), ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("Uniform_GetMetricsSummary");

        uniformGroup.MapGet("/items", async (int? companyId, ITenantContext tenantContext, IEmployeeUniformService service, CancellationToken ct) =>
        {
            var result = await service.GetCatalogItemsAsync(ResolveCompanyId(companyId, tenantContext), ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("Uniform_GetCatalogItems");

        uniformGroup.MapGet("/items/{id:int}", async (int id, int? companyId, ITenantContext tenantContext, IEmployeeUniformService service, CancellationToken ct) =>
        {
            var result = await service.GetCatalogItemByIdAsync(id, ResolveCompanyId(companyId, tenantContext), ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound(result.Error);
        }).WithName("Uniform_GetCatalogItemById");

        uniformGroup.MapPost("/items", async (CreateUniformPpeItemRequest request, ITenantContext tenantContext, IEmployeeUniformService service, CancellationToken ct) =>
        {
            var result = await service.CreateCatalogItemAsync(request, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/employee-uniforms/items/{result.Value.Id}", result.Value) : Results.BadRequest(result.Error);
        }).WithName("Uniform_CreateCatalogItem");

        uniformGroup.MapPut("/items/{id:int}", async (int id, UpdateUniformPpeItemRequest request, int? companyId, ITenantContext tenantContext, IEmployeeUniformService service, CancellationToken ct) =>
        {
            var updateReq = request with { Id = id };
            var result = await service.UpdateCatalogItemAsync(updateReq, ResolveCompanyId(companyId, tenantContext), ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("Uniform_UpdateCatalogItem");

        uniformGroup.MapDelete("/items/{id:int}", async (int id, int? companyId, ITenantContext tenantContext, IEmployeeUniformService service, CancellationToken ct) =>
        {
            var result = await service.DeleteCatalogItemAsync(id, ResolveCompanyId(companyId, tenantContext), ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("Uniform_DeleteCatalogItem");

        uniformGroup.MapGet("/profiles", async (int? companyId, ITenantContext tenantContext, IEmployeeUniformService service, CancellationToken ct) =>
        {
            var result = await service.GetEmployeeProfilesAsync(ResolveCompanyId(companyId, tenantContext), ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("Uniform_GetEmployeeProfiles");

        uniformGroup.MapGet("/profiles/employee/{employeeId:int}", async (int employeeId, int? companyId, ITenantContext tenantContext, IEmployeeUniformService service, CancellationToken ct) =>
        {
            var result = await service.GetEmployeeProfileByEmployeeIdAsync(employeeId, ResolveCompanyId(companyId, tenantContext), ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound(result.Error);
        }).WithName("Uniform_GetEmployeeProfileByEmployeeId");

        uniformGroup.MapPost("/profiles", async (SaveEmployeeUniformProfileRequest request, ITenantContext tenantContext, IEmployeeUniformService service, CancellationToken ct) =>
        {
            var result = await service.UpdateEmployeeProfileAsync(request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("Uniform_SaveEmployeeProfile");

        uniformGroup.MapGet("/orders", async (int? companyId, ITenantContext tenantContext, IEmployeeUniformService service, CancellationToken ct) =>
        {
            var result = await service.GetIssuanceOrdersAsync(ResolveCompanyId(companyId, tenantContext), ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("Uniform_GetIssuanceOrders");

        uniformGroup.MapGet("/orders/{id:int}", async (int id, int? companyId, ITenantContext tenantContext, IEmployeeUniformService service, CancellationToken ct) =>
        {
            var result = await service.GetIssuanceOrderByIdAsync(id, ResolveCompanyId(companyId, tenantContext), ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound(result.Error);
        }).WithName("Uniform_GetIssuanceOrderById");

        uniformGroup.MapPost("/orders", async (CreateUniformIssuanceOrderRequest request, ITenantContext tenantContext, IEmployeeUniformService service, CancellationToken ct) =>
        {
            var result = await service.CreateIssuanceOrderAsync(request, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/employee-uniforms/orders/{result.Value.Id}", result.Value) : Results.BadRequest(result.Error);
        }).WithName("Uniform_CreateIssuanceOrder");

        uniformGroup.MapGet("/returns", async (int? companyId, ITenantContext tenantContext, IEmployeeUniformService service, CancellationToken ct) =>
        {
            var result = await service.GetReturnRecordsAsync(ResolveCompanyId(companyId, tenantContext), ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("Uniform_GetReturnRecords");

        uniformGroup.MapPost("/returns", async (CreateUniformReturnRecordRequest request, ITenantContext tenantContext, IEmployeeUniformService service, CancellationToken ct) =>
        {
            var result = await service.CreateReturnRecordAsync(request, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/employee-uniforms/returns/{result.Value.Id}", result.Value) : Results.BadRequest(result.Error);
        }).WithName("Uniform_CreateReturnRecord");

        uniformGroup.MapGet("/inventory", async (int? companyId, ITenantContext tenantContext, IEmployeeUniformService service, CancellationToken ct) =>
        {
            var result = await service.GetYardInventoryAsync(ResolveCompanyId(companyId, tenantContext), ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("Uniform_GetYardInventory");

        uniformGroup.MapGet("/payroll-charges", async (int? companyId, ITenantContext tenantContext, IEmployeeUniformService service, CancellationToken ct) =>
        {
            var result = await service.GetPayrollChargesReportAsync(ResolveCompanyId(companyId, tenantContext), ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("Uniform_GetPayrollChargesReport");

        EmployeeUniformsEndpointsIssuanceLegacyParity.MapIssuanceLegacyParity(uniformGroup);
        EmployeeUniformsEndpointsD01112SizeConfigParity.MapSizeConfigParity(uniformGroup);
        EmployeeUniformsEndpointsD01156OperatorEndowmentsParity.MapOperatorEndowmentsParity(uniformGroup);

        return app;
    }

    private static int ResolveCompanyId(int? companyId, ITenantContext ctx) =>
        companyId.HasValue && companyId.Value > 0 ? companyId.Value : (ctx.CurrentCompanyId > 0 ? ctx.CurrentCompanyId : 1);
}
