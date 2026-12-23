using System;
using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Features.Workforce.Dtos;
using Vortex.Application.Features.Workforce.Services;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Payroll;

public static class WorkforceEndpoints
{
    public static IEndpointRouteBuilder MapWorkforceEndpoints(this IEndpointRouteBuilder app)
    {
        var workforceGroup = app.MapGroup("/api/v1/workforce").WithTags("WorkforceManagement");

        workforceGroup.MapGet("/kpis", async (
            int? companyId,
            IWorkforceService service,
            ITenantContext tenantContext,
            CancellationToken ct) =>
        {
            var cid = companyId ?? (tenantContext.CurrentCompanyId > 0 ? tenantContext.CurrentCompanyId : 1);
            var result = await service.GetDashboardKpisAsync(cid, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("Workforce_GetKpis");

        workforceGroup.MapGet("/employees", async (
            int? companyId,
            string? workerType,
            string? status,
            string? searchTerm,
            IWorkforceService service,
            ITenantContext tenantContext,
            CancellationToken ct) =>
        {
            var cid = companyId ?? (tenantContext.CurrentCompanyId > 0 ? tenantContext.CurrentCompanyId : 1);
            var result = await service.GetEmployeesAsync(cid, workerType, status, searchTerm, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("Workforce_GetEmployees");

        workforceGroup.MapGet("/employees/{id:int}", async (
            int id,
            int? companyId,
            IWorkforceService service,
            ITenantContext tenantContext,
            CancellationToken ct) =>
        {
            var cid = companyId ?? (tenantContext.CurrentCompanyId > 0 ? tenantContext.CurrentCompanyId : 1);
            var result = await service.GetEmployeeByIdAsync(cid, id, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound(new { error = result.Error });
        }).WithName("Workforce_GetEmployeeById");

        workforceGroup.MapPost("/employees", async (
            CreateEmployeeMasterRequest request,
            IWorkforceService service,
            CancellationToken ct) =>
        {
            var result = await service.CreateEmployeeAsync(request, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/workforce/employees/{result.Value!.Id}", result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("Workforce_CreateEmployee");

        workforceGroup.MapPost("/employees/{id:int}/terminate", async (
            int id,
            TerminateEmployeeRequest request,
            IWorkforceService service,
            ITenantContext tenantContext,
            CancellationToken ct) =>
        {
            var cid = request.CompanyId > 0 ? request.CompanyId : (tenantContext.CurrentCompanyId > 0 ? tenantContext.CurrentCompanyId : 1);
            var result = await service.TerminateEmployeeAsync(cid, id, request.Reason, request.TerminationDate, request.AuthorizedBy, ct);
            return result.IsSuccess ? Results.Ok(new { success = true }) : Results.BadRequest(new { error = result.Error });
        }).WithName("Workforce_TerminateEmployee");

        workforceGroup.MapPut("/address", async (
            UpdateEmployeeAddressRequest request,
            IWorkforceService service,
            CancellationToken ct) =>
        {
            var result = await service.UpdateEmployeeAddressAsync(request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("Workforce_UpdateAddress");

        workforceGroup.MapPut("/employment-record", async (
            UpdateEmployeeEmploymentRecordRequest request,
            IWorkforceService service,
            CancellationToken ct) =>
        {
            var result = await service.UpdateEmploymentRecordAsync(request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("Workforce_UpdateEmploymentRecord");

        workforceGroup.MapPut("/social-security", async (
            UpdateEmployeeSocialSecurityRequest request,
            IWorkforceService service,
            CancellationToken ct) =>
        {
            var result = await service.UpdateSocialSecurityAsync(request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("Workforce_UpdateSocialSecurity");

        workforceGroup.MapPost("/driver-licenses", async (
            RegisterDriverLicenseRequest request,
            IWorkforceService service,
            CancellationToken ct) =>
        {
            var result = await service.CreateDriverLicenseAsync(request, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/workforce/driver-licenses/{result.Value!.Id}", result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("Workforce_RegisterDriverLicense");

        workforceGroup.MapPost("/bank-accounts", async (
            RegisterEmployeeBankAccountRequest request,
            IWorkforceService service,
            CancellationToken ct) =>
        {
            var result = await service.CreateBankAccountAsync(request, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/workforce/bank-accounts/{result.Value!.Id}", result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("Workforce_RegisterBankAccount");

        workforceGroup.MapGet("/kardex/{employeeId:int}", async (
            int employeeId,
            int? companyId,
            IWorkforceService service,
            ITenantContext tenantContext,
            CancellationToken ct) =>
        {
            var cid = companyId ?? (tenantContext.CurrentCompanyId > 0 ? tenantContext.CurrentCompanyId : 1);
            var result = await service.GetEmployeeKardexHistoryAsync(cid, employeeId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("Workforce_GetKardex");

        workforceGroup.MapGet("/confronta-imss", async (
            int? companyId,
            IWorkforceService service,
            ITenantContext tenantContext,
            CancellationToken ct) =>
        {
            var cid = companyId ?? (tenantContext.CurrentCompanyId > 0 ? tenantContext.CurrentCompanyId : 1);
            var result = await service.GetImssConfrontaReportAsync(cid, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("Workforce_GetImssConfronta");

        workforceGroup.MapGet("/requisitions", async (
            int? companyId,
            string? status,
            IWorkforceService service,
            ITenantContext tenantContext,
            CancellationToken ct) =>
        {
            var cid = companyId ?? (tenantContext.CurrentCompanyId > 0 ? tenantContext.CurrentCompanyId : 1);
            var result = await service.GetStaffRequisitionsAsync(cid, status, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("Workforce_GetRequisitions");

        workforceGroup.MapGet("/requisitions/{id:int}", async (
            int id,
            int? companyId,
            IWorkforceService service,
            ITenantContext tenantContext,
            CancellationToken ct) =>
        {
            var cid = companyId ?? (tenantContext.CurrentCompanyId > 0 ? tenantContext.CurrentCompanyId : 1);
            var result = await service.GetStaffRequisitionByIdAsync(cid, id, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound(new { error = result.Error });
        }).WithName("Workforce_GetRequisitionById");

        workforceGroup.MapPost("/requisitions", async (
            CreateStaffRequisitionRequest request,
            IWorkforceService service,
            CancellationToken ct) =>
        {
            var result = await service.CreateStaffRequisitionAsync(request, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/workforce/requisitions/{result.Value!.Id}", result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("Workforce_CreateRequisition");

        workforceGroup.MapPost("/requisitions/approve", async (
            ApproveStaffRequisitionRequest request,
            IWorkforceService service,
            CancellationToken ct) =>
        {
            var result = await service.ApproveStaffRequisitionAsync(request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("Workforce_ApproveRequisition");

        workforceGroup.MapPost("/requisitions/candidates", async (
            RegisterCandidateRequest request,
            IWorkforceService service,
            CancellationToken ct) =>
        {
            var result = await service.CreateCandidateAsync(request, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/workforce/candidates/{result.Value!.Id}", result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("Workforce_RegisterCandidate");

        workforceGroup.MapPost("/requisitions/hire", async (
            HireCandidateRequest request,
            IWorkforceService service,
            CancellationToken ct) =>
        {
            var result = await service.HireCandidateAsync(request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("Workforce_HireCandidate");

        workforceGroup.MapWorkforceD01110ExternalAndProfileParity();
        workforceGroup.MapWorkforceD01110SubTabsParity();
        workforceGroup.MapWorkforceD01118AutorizarSolicitudBajaLegacyParity();

        return app;
    }
}
