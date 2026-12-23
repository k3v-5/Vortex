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
    public static IEndpointRouteBuilder MapWorkforceAttendanceEndpoints(this IEndpointRouteBuilder app)
    {
        var wfaGroup = app.MapGroup("/api/v1/workforce-attendance").WithTags("Workforce Attendance & Labor Management");

        wfaGroup.MapGet("/kpis", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext, IWorkforceAttendanceService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var result = await service.GetKpisAsync(cid, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("WorkforceAttendance_GetKpis");

        wfaGroup.MapGet("/overtime", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext, IWorkforceAttendanceService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var result = await service.GetPendingOvertimeAsync(cid, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("WorkforceAttendance_GetPendingOvertime");

        wfaGroup.MapPost("/overtime", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromBody] CreateOvertimeRequest request,
            IValidator<CreateOvertimeRequest> validator,
            ITenantContext tenantContext, IWorkforceAttendanceService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var validation = await validator.ValidateAsync(request, ct);
            if (!validation.IsValid)
                return Results.BadRequest(new { errors = validation.Errors.Select(e => e.ErrorMessage) });

            var result = await service.RequestOvertimeAsync(cid, request, ct);
            return result.IsSuccess
                ? Results.Created($"/api/v1/workforce-attendance/overtime/{result.Value.Id}", result.Value)
                : Results.BadRequest(new { error = result.Error });
        }).WithName("WorkforceAttendance_RequestOvertime");

        wfaGroup.MapPost("/overtime/authorize", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromBody] AuthorizeOvertimeRequest request,
            ITenantContext tenantContext, IWorkforceAttendanceService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var result = await service.AuthorizeOvertimeAsync(cid, request, ct);
            return result.IsSuccess ? Results.Ok(new { success = true }) : Results.BadRequest(new { error = result.Error });
        }).WithName("WorkforceAttendance_AuthorizeOvertime");

        wfaGroup.MapGet("/home-office", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext, IWorkforceAttendanceService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var result = await service.GetPendingHomeOfficeAsync(cid, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("WorkforceAttendance_GetHomeOffice");

        wfaGroup.MapPost("/home-office", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromBody] CreateHomeOfficeRequest request,
            IValidator<CreateHomeOfficeRequest> validator,
            ITenantContext tenantContext, IWorkforceAttendanceService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var validation = await validator.ValidateAsync(request, ct);
            if (!validation.IsValid)
                return Results.BadRequest(new { errors = validation.Errors.Select(e => e.ErrorMessage) });

            var result = await service.RequestHomeOfficeAsync(cid, request, ct);
            return result.IsSuccess
                ? Results.Created($"/api/v1/workforce-attendance/home-office/{result.Value.Id}", result.Value)
                : Results.BadRequest(new { error = result.Error });
        }).WithName("WorkforceAttendance_RequestHomeOffice");

        wfaGroup.MapPost("/home-office/authorize", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromBody] AuthorizeHomeOfficeRequest request,
            ITenantContext tenantContext, IWorkforceAttendanceService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var result = await service.AuthorizeHomeOfficeAsync(cid, request, ct);
            return result.IsSuccess ? Results.Ok(new { success = true }) : Results.BadRequest(new { error = result.Error });
        }).WithName("WorkforceAttendance_AuthorizeHomeOffice");

        wfaGroup.MapGet("/time-off", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext, IWorkforceAttendanceService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var result = await service.GetPendingTimeOffAsync(cid, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("WorkforceAttendance_GetTimeOff");

        wfaGroup.MapPost("/time-off", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromBody] CreateTimeOffRequest request,
            IValidator<CreateTimeOffRequest> validator,
            ITenantContext tenantContext, IWorkforceAttendanceService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var validation = await validator.ValidateAsync(request, ct);
            if (!validation.IsValid)
                return Results.BadRequest(new { errors = validation.Errors.Select(e => e.ErrorMessage) });

            var result = await service.RequestTimeOffAsync(cid, request, ct);
            return result.IsSuccess
                ? Results.Created($"/api/v1/workforce-attendance/time-off/{result.Value.Id}", result.Value)
                : Results.BadRequest(new { error = result.Error });
        }).WithName("WorkforceAttendance_RequestTimeOff");

        wfaGroup.MapPost("/time-off/authorize", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromBody] AuthorizeTimeOffRequest request,
            ITenantContext tenantContext, IWorkforceAttendanceService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var result = await service.AuthorizeTimeOffAsync(cid, request, ct);
            return result.IsSuccess ? Results.Ok(new { success = true }) : Results.BadRequest(new { error = result.Error });
        }).WithName("WorkforceAttendance_AuthorizeTimeOff");

        wfaGroup.MapGet("/biometric-punches", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext, IWorkforceAttendanceService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var result = await service.GetTodayPunchesAsync(cid, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("WorkforceAttendance_GetBiometricPunches");

        wfaGroup.MapPost("/biometric-punches", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromBody] RegisterBiometricPunchRequest request,
            IValidator<RegisterBiometricPunchRequest> validator,
            ITenantContext tenantContext, IWorkforceAttendanceService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var validation = await validator.ValidateAsync(request, ct);
            if (!validation.IsValid)
                return Results.BadRequest(new { errors = validation.Errors.Select(e => e.ErrorMessage) });

            var result = await service.CreateBiometricPunchAsync(cid, request, ct);
            return result.IsSuccess
                ? Results.Created($"/api/v1/workforce-attendance/biometric-punches/{result.Value.Id}", result.Value)
                : Results.BadRequest(new { error = result.Error });
        }).WithName("WorkforceAttendance_RecordBiometricPunch");

        wfaGroup.MapGet("/deductions", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext, IWorkforceAttendanceService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var result = await service.GetDeductionsAsync(cid, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("WorkforceAttendance_GetDeductions");

        wfaGroup.MapPost("/deductions", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromBody] CreateDeductionRequest request,
            IValidator<CreateDeductionRequest> validator,
            ITenantContext tenantContext, IWorkforceAttendanceService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var validation = await validator.ValidateAsync(request, ct);
            if (!validation.IsValid)
                return Results.BadRequest(new { errors = validation.Errors.Select(e => e.ErrorMessage) });

            var result = await service.CreateDeductionAsync(cid, request, ct);
            return result.IsSuccess
                ? Results.Created($"/api/v1/workforce-attendance/deductions/{result.Value.Id}", result.Value)
                : Results.BadRequest(new { error = result.Error });
        }).WithName("WorkforceAttendance_CreateDeduction");

        wfaGroup.MapGet("/group-deduction-rules", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext, IWorkforceAttendanceService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var result = await service.GetGroupDeductionRulesAsync(cid, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("WorkforceAttendance_GetGroupDeductionRules");

        wfaGroup.MapPost("/group-deduction-rules", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromBody] CreateWorkforceGroupDeductionRequest request,
            ITenantContext tenantContext, IWorkforceAttendanceService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var result = await service.CreateGroupDeductionRuleAsync(cid, request, ct);
            return result.IsSuccess
                ? Results.Created($"/api/v1/workforce-attendance/group-deduction-rules/{result.Value.Id}", result.Value)
                : Results.BadRequest(new { error = result.Error });
        }).WithName("WorkforceAttendance_CreateGroupDeductionRule");

        wfaGroup.MapGet("/minimum-wages", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext, IWorkforceAttendanceService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var result = await service.GetMinimumWageTabulatorsAsync(cid, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("WorkforceAttendance_GetMinimumWages");

        wfaGroup.MapPost("/minimum-wages", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromBody] CreateMinimumWageTabulatorRequest request,
            IValidator<CreateMinimumWageTabulatorRequest> validator,
            ITenantContext tenantContext, IWorkforceAttendanceService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var validation = await validator.ValidateAsync(request, ct);
            if (!validation.IsValid)
                return Results.BadRequest(new { errors = validation.Errors.Select(e => e.ErrorMessage) });

            var result = await service.CreateMinimumWageTabulatorAsync(cid, request, ct);
            return result.IsSuccess
                ? Results.Created($"/api/v1/workforce-attendance/minimum-wages/{result.Value.Id}", result.Value)
                : Results.BadRequest(new { error = result.Error });
        }).WithName("WorkforceAttendance_CreateMinimumWage");

        wfaGroup.MapGet("/separation-reasons", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext, IWorkforceAttendanceService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var result = await service.GetSeparationReasonsAsync(cid, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("WorkforceAttendance_GetSeparationReasons");

        wfaGroup.MapPost("/separation-reasons", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromBody] CreateSeparationReasonRequest request,
            ITenantContext tenantContext, IWorkforceAttendanceService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var result = await service.CreateSeparationReasonAsync(cid, request, ct);
            return result.IsSuccess
                ? Results.Created($"/api/v1/workforce-attendance/separation-reasons/{result.Value.Id}", result.Value)
                : Results.BadRequest(new { error = result.Error });
        }).WithName("WorkforceAttendance_CreateSeparationReason");

        wfaGroup.MapGet("/operational-incidents", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext, IWorkforceAttendanceService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var result = await service.GetOperationalIncidentsAsync(cid, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("WorkforceAttendance_GetOperationalIncidents");

        wfaGroup.MapPost("/operational-incidents", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromBody] CreateOperationalIncidentRequest request,
            IValidator<CreateOperationalIncidentRequest> validator,
            ITenantContext tenantContext, IWorkforceAttendanceService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var validation = await validator.ValidateAsync(request, ct);
            if (!validation.IsValid)
                return Results.BadRequest(new { errors = validation.Errors.Select(e => e.ErrorMessage) });

            var result = await service.CreateOperationalIncidentAsync(cid, request, ct);
            return result.IsSuccess
                ? Results.Created($"/api/v1/workforce-attendance/operational-incidents/{result.Value.Id}", result.Value)
                : Results.BadRequest(new { error = result.Error });
        }).WithName("WorkforceAttendance_CreateOperationalIncident");

        MapSeparationReasonsParity(wfaGroup);
        MapHomeOfficeAndOvertimeLegacyParity(wfaGroup);
        MapPayrollWeeksLegacyParity(wfaGroup);
        MapD01105TimeOffLegacyParity(wfaGroup);

        return app;
    }

    private static int ResolveCompanyId(int? companyId, int? companyIdHeader, ITenantContext ctx) =>
        companyId ?? companyIdHeader ?? (ctx.CurrentCompanyId > 0 ? ctx.CurrentCompanyId : 1);
}
