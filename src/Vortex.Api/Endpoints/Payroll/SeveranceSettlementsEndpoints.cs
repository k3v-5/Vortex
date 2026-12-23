using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Dtos;
using Vortex.Application.Interfaces;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Payroll;

public static partial class SeveranceSettlementsEndpoints
{
    public static IEndpointRouteBuilder MapSeveranceSettlementsEndpoints(this IEndpointRouteBuilder app)
    {
        var severanceSettlementsGroup = app.MapGroup("/api/v1/severance-settlements")
            .WithTags("Payroll Severance & Settlements");

        severanceSettlementsGroup.MapGet("/kpi-summary", async (int? companyId, ITenantContext tenantContext, ISeveranceSettlementService service) =>
        {
            var result = await service.GetKpiSummaryAsync(ResolveCompanyId(companyId, tenantContext));
            return Results.Ok(result);
        }).WithName("SeveranceSettlements_GetKpiSummary");

        severanceSettlementsGroup.MapGet("/termination-causes", async (int? companyId, ITenantContext tenantContext, ISeveranceSettlementService service) =>
        {
            var result = await service.GetTerminationCausesAsync(ResolveCompanyId(companyId, tenantContext));
            return Results.Ok(result);
        }).WithName("SeveranceSettlements_GetTerminationCauses");

        severanceSettlementsGroup.MapPost("/termination-causes", async (int? companyId, CreateEmployeeTerminationCauseRequest request, ITenantContext tenantContext, ISeveranceSettlementService service) =>
        {
            var result = await service.CreateTerminationCauseAsync(ResolveCompanyId(companyId, tenantContext), request);
            return Results.Created($"/api/v1/severance-settlements/termination-causes/{result.Id}", result);
        }).WithName("SeveranceSettlements_CreateTerminationCause");

        severanceSettlementsGroup.MapGet("/termination-requests", async (int? companyId, ITenantContext tenantContext, ISeveranceSettlementService service) =>
        {
            var result = await service.GetTerminationRequestsAsync(ResolveCompanyId(companyId, tenantContext));
            return Results.Ok(result);
        }).WithName("SeveranceSettlements_GetTerminationRequests");

        severanceSettlementsGroup.MapPost("/termination-requests", async (int? companyId, CreateEmployeeTerminationRequest request, ITenantContext tenantContext, ISeveranceSettlementService service) =>
        {
            var result = await service.CreateTerminationRequestAsync(ResolveCompanyId(companyId, tenantContext), request);
            return Results.Created($"/api/v1/severance-settlements/termination-requests/{result.Id}", result);
        }).WithName("SeveranceSettlements_CreateTerminationRequest");

        severanceSettlementsGroup.MapPost("/termination-requests/{id:int}/authorize", async (int id, int? companyId, AuthorizeEmployeeTerminationRequest request, ITenantContext tenantContext, ISeveranceSettlementService service) =>
        {
            var reqWithId = request.RequestId == id ? request : request with { RequestId = id };
            var result = await service.AuthorizeTerminationRequestAsync(ResolveCompanyId(companyId, tenantContext), reqWithId);
            return Results.Ok(result);
        }).WithName("SeveranceSettlements_AuthorizeTerminationRequest");

        severanceSettlementsGroup.MapGet("/settlements", async (int? companyId, ITenantContext tenantContext, ISeveranceSettlementService service) =>
        {
            var result = await service.GetSettlementsAsync(ResolveCompanyId(companyId, tenantContext));
            return Results.Ok(result);
        }).WithName("SeveranceSettlements_GetSettlements");

        severanceSettlementsGroup.MapPost("/settlements/calculate", async (int? companyId, CalculateEmployeeSeveranceRequest request, ITenantContext tenantContext, ISeveranceSettlementService service) =>
        {
            var result = await service.CalculateSettlementAsync(ResolveCompanyId(companyId, tenantContext), request);
            return Results.Created($"/api/v1/severance-settlements/settlements/{result.Id}", result);
        }).WithName("SeveranceSettlements_CalculateSettlement");

        severanceSettlementsGroup.MapGet("/settlements/{id:int}", async (int id, int? companyId, ITenantContext tenantContext, ISeveranceSettlementService service) =>
        {
            var result = await service.GetSettlementByIdAsync(id, ResolveCompanyId(companyId, tenantContext));
            return result != null ? Results.Ok(result) : Results.NotFound($"No se encontró el finiquito con ID {id}.");
        }).WithName("SeveranceSettlements_GetSettlementById");

        severanceSettlementsGroup.MapPost("/settlements/{id:int}/authorize", async (int id, int? companyId, AuthorizeEmployeeSeveranceRequest request, ITenantContext tenantContext, ISeveranceSettlementService service) =>
        {
            var reqWithId = request.SettlementId == id ? request : request with { SettlementId = id };
            var result = await service.AuthorizeSettlementAsync(ResolveCompanyId(companyId, tenantContext), reqWithId);
            return Results.Ok(result);
        }).WithName("SeveranceSettlements_AuthorizeSettlement");

        severanceSettlementsGroup.MapPost("/settlements/{id:int}/stamp-cfdi", async (int id, int? companyId, StampSeveranceSettlementRequest request, ITenantContext tenantContext, ISeveranceSettlementService service) =>
        {
            var reqWithId = request.SettlementId == id ? request : request with { SettlementId = id };
            var result = await service.StampSettlementCfdiAsync(ResolveCompanyId(companyId, tenantContext), reqWithId);
            return Results.Ok(result);
        }).WithName("SeveranceSettlements_StampCfdi");

        severanceSettlementsGroup.MapGet("/settlements/{id:int}/concepts", async (int id, int? companyId, ITenantContext tenantContext, ISeveranceSettlementService service) =>
        {
            var result = await service.GetSettlementConceptsAsync(id, ResolveCompanyId(companyId, tenantContext));
            return Results.Ok(result);
        }).WithName("SeveranceSettlements_GetSettlementConcepts");

        severanceSettlementsGroup.MapPost("/concepts", async (int? companyId, AddSeveranceConceptItemRequest request, ITenantContext tenantContext, ISeveranceSettlementService service) =>
        {
            var result = await service.AddSettlementConceptAsync(ResolveCompanyId(companyId, tenantContext), request);
            return Results.Created($"/api/v1/severance-settlements/concepts/{result.Id}", result);
        }).WithName("SeveranceSettlements_AddSettlementConcept");

        severanceSettlementsGroup.MapGet("/treasury-disbursements", async (int? companyId, ITenantContext tenantContext, ISeveranceSettlementService service) =>
        {
            var result = await service.GetTreasuryDisbursementsAsync(ResolveCompanyId(companyId, tenantContext));
            return Results.Ok(result);
        }).WithName("SeveranceSettlements_GetTreasuryDisbursements");

        severanceSettlementsGroup.MapPost("/treasury-disbursements", async (int? companyId, CreateSeveranceDisbursementRequest request, ITenantContext tenantContext, ISeveranceSettlementService service) =>
        {
            var result = await service.CreateTreasuryDisbursementAsync(ResolveCompanyId(companyId, tenantContext), request);
            return Results.Created($"/api/v1/severance-settlements/treasury-disbursements/{result.Id}", result);
        }).WithName("SeveranceSettlements_CreateTreasuryDisbursement");

        severanceSettlementsGroup.MapGet("/settlements/{id:int}/employer-obligations", async (int id, int? companyId, ITenantContext tenantContext, ISeveranceSettlementService service) =>
        {
            var result = await service.GetEmployerObligationsAsync(id, ResolveCompanyId(companyId, tenantContext));
            return Results.Ok(result);
        }).WithName("SeveranceSettlements_GetEmployerObligations");

        severanceSettlementsGroup.MapGet("/reports/department-summaries", async (int? companyId, ITenantContext tenantContext, ISeveranceSettlementService service) =>
        {
            var result = await service.GetDepartmentSummariesAsync(ResolveCompanyId(companyId, tenantContext));
            return Results.Ok(result);
        }).WithName("SeveranceSettlements_GetDepartmentSummaries");

        severanceSettlementsGroup.MapGet("/reports/payroll-list", async (int? companyId, ITenantContext tenantContext, ISeveranceSettlementService service) =>
        {
            var result = await service.GetPayrollListReportAsync(ResolveCompanyId(companyId, tenantContext));
            return Results.Ok(result);
        }).WithName("SeveranceSettlements_GetPayrollList");

        MapSeparationRequestLegacyParity(severanceSettlementsGroup);

        return app;
    }

    private static int ResolveCompanyId(int? companyId, ITenantContext ctx) =>
        companyId.HasValue && companyId.Value > 0 ? companyId.Value : (ctx.CurrentCompanyId > 0 ? ctx.CurrentCompanyId : 1);
}
