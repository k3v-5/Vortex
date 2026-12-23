using System;
using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Dtos;
using Vortex.Application.Interfaces;
using Vortex.Domain.Entities;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Payroll;

public static partial class EmployeeVacationsEndpoints
{
    public static IEndpointRouteBuilder MapEmployeeVacationsEndpoints(this IEndpointRouteBuilder app)
    {
        var vacationGroup = app.MapGroup("/api/v1/employee-vacations").WithTags("Employee Vacations & Incidents");

        vacationGroup.MapGet("/balances", async (int companyId, string? searchTerm, int? pageNumber, int? pageSize, ITenantContext tenantContext, IEmployeeVacationIncidentService service, CancellationToken ct) =>
        {
            var result = await service.GetBalancesPagedAsync(companyId, searchTerm, pageNumber ?? 1, pageSize ?? 20, ct);
            return Results.Ok(result);
        }).WithName("Vacation_GetBalancesPaged");

        vacationGroup.MapGet("/balances/{employeeId:int}", async (int employeeId, int companyId, ITenantContext tenantContext, IEmployeeVacationIncidentService service, CancellationToken ct) =>
        {
            var result = await service.GetBalanceByEmployeeIdAsync(employeeId, companyId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound(result.Error);
        }).WithName("Vacation_GetBalanceByEmployeeId");

        vacationGroup.MapPost("/balances/calculate", async (CreateOrUpdateVacationLeaveBalanceRequest request, ITenantContext tenantContext, IEmployeeVacationIncidentService service, CancellationToken ct) =>
        {
            var result = await service.CalculateOrUpdateBalanceAsync(request, tenantContext.CurrentUser, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("Vacation_CalculateOrUpdateBalance");

        vacationGroup.MapGet("/requests", async (int companyId, int? employeeId, VacationLeaveStatus? status, DateTime? fromDate, DateTime? toDate, int? pageNumber, int? pageSize, ITenantContext tenantContext, IEmployeeVacationIncidentService service, CancellationToken ct) =>
        {
            var result = await service.GetRequestsPagedAsync(companyId, employeeId, status, fromDate, toDate, pageNumber ?? 1, pageSize ?? 20, ct);
            return Results.Ok(result);
        }).WithName("Vacation_GetRequestsPaged");

        vacationGroup.MapGet("/requests/{id:int}", async (int id, int companyId, ITenantContext tenantContext, IEmployeeVacationIncidentService service, CancellationToken ct) =>
        {
            var result = await service.GetRequestByIdAsync(id, companyId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound(result.Error);
        }).WithName("Vacation_GetRequestById");

        vacationGroup.MapPost("/requests", async (CreateVacationLeaveRequestDto request, ITenantContext tenantContext, IEmployeeVacationIncidentService service, CancellationToken ct) =>
        {
            var result = await service.CreateVacationRequestAsync(request, tenantContext.CurrentUser, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/employee-vacations/requests/{result.Value.Id}", result.Value) : Results.BadRequest(result.Error);
        }).WithName("Vacation_CreateRequest");

        vacationGroup.MapPost("/requests/approve", async (ApproveVacationLeaveRequestDto request, ITenantContext tenantContext, IEmployeeVacationIncidentService service, CancellationToken ct) =>
        {
            var result = await service.ApproveVacationRequestAsync(request, tenantContext.CurrentUser, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("Vacation_ApproveRequest");

        vacationGroup.MapPost("/requests/reject", async (RejectVacationLeaveRequestDto request, ITenantContext tenantContext, IEmployeeVacationIncidentService service, CancellationToken ct) =>
        {
            var result = await service.RejectVacationRequestAsync(request, tenantContext.CurrentUser, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("Vacation_RejectRequest");

        vacationGroup.MapGet("/settlements", async (int companyId, int? pageNumber, int? pageSize, ITenantContext tenantContext, IEmployeeVacationIncidentService service, CancellationToken ct) =>
        {
            var result = await service.GetSettlementsPagedAsync(companyId, pageNumber ?? 1, pageSize ?? 20, ct);
            return Results.Ok(result);
        }).WithName("Vacation_GetSettlementsPaged");

        vacationGroup.MapPost("/settlements", async (CreateVacationNonTakenSettlementRequest request, ITenantContext tenantContext, IEmployeeVacationIncidentService service, CancellationToken ct) =>
        {
            var result = await service.CreateSettlementAsync(request, tenantContext.CurrentUser, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/employee-vacations/settlements/{result.Value.Id}", result.Value) : Results.BadRequest(result.Error);
        }).WithName("Vacation_CreateSettlement");

        vacationGroup.MapGet("/incident-types", async (int companyId, ITenantContext tenantContext, IEmployeeVacationIncidentService service, CancellationToken ct) =>
        {
            var result = await service.GetIncidentTypesAsync(companyId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("Vacation_GetIncidentTypes");

        vacationGroup.MapPost("/incident-types", async (CreateWorkIncidentTypeRequest request, ITenantContext tenantContext, IEmployeeVacationIncidentService service, CancellationToken ct) =>
        {
            var result = await service.CreateIncidentTypeAsync(request, tenantContext.CurrentUser, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/employee-vacations/incident-types/{result.Value.Id}", result.Value) : Results.BadRequest(result.Error);
        }).WithName("Vacation_CreateIncidentType");

        vacationGroup.MapGet("/incidents", async (int companyId, int? employeeId, int? incidentTypeId, DateTime? fromDate, DateTime? toDate, int? pageNumber, int? pageSize, ITenantContext tenantContext, IEmployeeVacationIncidentService service, CancellationToken ct) =>
        {
            var result = await service.GetIncidentsPagedAsync(companyId, employeeId, incidentTypeId, fromDate, toDate, pageNumber ?? 1, pageSize ?? 20, ct);
            return Results.Ok(result);
        }).WithName("Vacation_GetIncidentsPaged");

        vacationGroup.MapPost("/incidents", async (CreateEmployeeWorkIncidentRequest request, ITenantContext tenantContext, IEmployeeVacationIncidentService service, CancellationToken ct) =>
        {
            var result = await service.CreateIncidentAsync(request, tenantContext.CurrentUser, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/employee-vacations/incidents/{result.Value.Id}", result.Value) : Results.BadRequest(result.Error);
        }).WithName("Vacation_CreateIncident");

        vacationGroup.MapPost("/incidents/approve", async (ApproveEmployeeWorkIncidentRequest request, ITenantContext tenantContext, IEmployeeVacationIncidentService service, CancellationToken ct) =>
        {
            var result = await service.ApproveIncidentAsync(request, tenantContext.CurrentUser, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("Vacation_ApproveIncident");

        vacationGroup.MapGet("/holidays", async (int companyId, int? fiscalYear, ITenantContext tenantContext, IEmployeeVacationIncidentService service, CancellationToken ct) =>
        {
            var result = await service.GetHolidaysAsync(companyId, fiscalYear, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("Vacation_GetHolidays");

        vacationGroup.MapPost("/holidays", async (CreateOfficialHolidayRequest request, ITenantContext tenantContext, IEmployeeVacationIncidentService service, CancellationToken ct) =>
        {
            var result = await service.CreateHolidayAsync(request, tenantContext.CurrentUser, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/employee-vacations/holidays/{result.Value.Id}", result.Value) : Results.BadRequest(result.Error);
        }).WithName("Vacation_CreateHoliday");

        vacationGroup.MapGet("/kpis", async (int companyId, ITenantContext tenantContext, IEmployeeVacationIncidentService service, CancellationToken ct) =>
        {
            var result = await service.GetSummaryKpisAsync(companyId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("Vacation_GetSummaryKpis");

        MapD01113VacationsLegacyParity(vacationGroup);
        MapD01114NonTakenLegacyParity(vacationGroup);
        MapD01204IncidentsReportLegacyParity(vacationGroup);
        MapWave02DriverIncidentsSummaryLegacyParity(vacationGroup);
        MapWave04LeaveAuthorizationsEndpoints(vacationGroup);

        return app;
    }
}