using System.Linq;
using System.Threading;
using FluentValidation;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Dtos;
using Vortex.Application.Interfaces;
using Vortex.Application.Tenancy;
using Vortex.Domain.Entities;

namespace Vortex.Api.Endpoints.Payroll;

public static class EmployeeSocialSecurityEndpoints
{
    public static IEndpointRouteBuilder MapEmployeeSocialSecurityEndpoints(this IEndpointRouteBuilder app)
    {
        var socialSecurityGroup = app.MapGroup("/api/v1/employee-social-security").WithTags("Employee Social Security IMSS & SUA");

        socialSecurityGroup.MapGet("/metrics", async (int? companyId, IEmployeeSocialSecurityService service, ITenantContext tenantContext, CancellationToken ct) =>
        {
            var effectiveCompanyId = companyId ?? (tenantContext.CurrentCompanyId != 0 ? tenantContext.CurrentCompanyId : 1);
            var result = await service.GetMetricsSummaryAsync(effectiveCompanyId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("SocialSecurity_GetMetrics");

        socialSecurityGroup.MapGet("/profiles", async (SocialSecurityEmployeeStatus? status, int? companyId, IEmployeeSocialSecurityService service, ITenantContext tenantContext, CancellationToken ct) =>
        {
            var effectiveCompanyId = companyId ?? (tenantContext.CurrentCompanyId != 0 ? tenantContext.CurrentCompanyId : 1);
            var result = await service.GetProfilesAsync(effectiveCompanyId, status, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("SocialSecurity_GetProfiles");

        socialSecurityGroup.MapGet("/profiles/{employeeId:int}", async (int employeeId, int? companyId, IEmployeeSocialSecurityService service, ITenantContext tenantContext, CancellationToken ct) =>
        {
            var effectiveCompanyId = companyId ?? (tenantContext.CurrentCompanyId != 0 ? tenantContext.CurrentCompanyId : 1);
            var result = await service.GetProfileByEmployeeIdAsync(employeeId, effectiveCompanyId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("SocialSecurity_GetProfileByEmployeeId");

        socialSecurityGroup.MapPost("/profiles", async (CreateEmployeeSocialSecurityProfileRequest request, IValidator<CreateEmployeeSocialSecurityProfileRequest> validator, IEmployeeSocialSecurityService service, CancellationToken ct) =>
        {
            var val = await validator.ValidateAsync(request, ct);
            if (!val.IsValid)
                return Results.BadRequest(string.Join("; ", val.Errors.Select(e => e.ErrorMessage)));

            var result = await service.CreateProfileAsync(request, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/employee-social-security/profiles/{result.Value.Id}", result.Value) : Results.BadRequest(result.Error);
        }).WithName("SocialSecurity_CreateProfile");

        socialSecurityGroup.MapPut("/profiles/{id:int}", async (int id, UpdateEmployeeSocialSecurityProfileRequest request, int? companyId, IEmployeeSocialSecurityService service, ITenantContext tenantContext, CancellationToken ct) =>
        {
            var effectiveCompanyId = companyId ?? (tenantContext.CurrentCompanyId != 0 ? tenantContext.CurrentCompanyId : 1);
            var updateReq = request with { Id = id };
            var result = await service.UpdateProfileAsync(updateReq, effectiveCompanyId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("SocialSecurity_UpdateProfile");

        socialSecurityGroup.MapGet("/movements", async (SocialSecurityMovementTransmissionStatus? status, int? companyId, IEmployeeSocialSecurityService service, ITenantContext tenantContext, CancellationToken ct) =>
        {
            var effectiveCompanyId = companyId ?? (tenantContext.CurrentCompanyId != 0 ? tenantContext.CurrentCompanyId : 1);
            var result = await service.GetMovementsAsync(effectiveCompanyId, status, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("SocialSecurity_GetMovements");

        socialSecurityGroup.MapPost("/movements", async (CreateSocialSecurityMovementRequest request, IValidator<CreateSocialSecurityMovementRequest> validator, IEmployeeSocialSecurityService service, CancellationToken ct) =>
        {
            var val = await validator.ValidateAsync(request, ct);
            if (!val.IsValid)
                return Results.BadRequest(string.Join("; ", val.Errors.Select(e => e.ErrorMessage)));

            var result = await service.CreateMovementAsync(request, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/employee-social-security/movements/{result.Value.Id}", result.Value) : Results.BadRequest(result.Error);
        }).WithName("SocialSecurity_RegisterMovement");

        socialSecurityGroup.MapPost("/movements/{id:int}/transmit-idse", async (int id, TransmitMovementIdseRequest request, int? companyId, IEmployeeSocialSecurityService service, ITenantContext tenantContext, CancellationToken ct) =>
        {
            var effectiveCompanyId = companyId ?? (tenantContext.CurrentCompanyId != 0 ? tenantContext.CurrentCompanyId : 1);
            var transmitReq = request with { MovementId = id };
            var result = await service.TransmitMovementIdseAsync(transmitReq, effectiveCompanyId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("SocialSecurity_TransmitMovementIdse");

        socialSecurityGroup.MapGet("/disabilities", async (int? employeeId, int? companyId, IEmployeeSocialSecurityService service, ITenantContext tenantContext, CancellationToken ct) =>
        {
            var effectiveCompanyId = companyId ?? (tenantContext.CurrentCompanyId != 0 ? tenantContext.CurrentCompanyId : 1);
            var result = await service.GetDisabilitiesAsync(effectiveCompanyId, employeeId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("SocialSecurity_GetDisabilities");

        socialSecurityGroup.MapPost("/disabilities", async (CreateImssMedicalDisabilityRequest request, IValidator<CreateImssMedicalDisabilityRequest> validator, IEmployeeSocialSecurityService service, CancellationToken ct) =>
        {
            var val = await validator.ValidateAsync(request, ct);
            if (!val.IsValid)
                return Results.BadRequest(string.Join("; ", val.Errors.Select(e => e.ErrorMessage)));

            var result = await service.CreateDisabilityAsync(request, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/employee-social-security/disabilities/{result.Value.Id}", result.Value) : Results.BadRequest(result.Error);
        }).WithName("SocialSecurity_RegisterDisability");

        socialSecurityGroup.MapGet("/infonavit", async (int? employeeId, int? companyId, IEmployeeSocialSecurityService service, ITenantContext tenantContext, CancellationToken ct) =>
        {
            var effectiveCompanyId = companyId ?? (tenantContext.CurrentCompanyId != 0 ? tenantContext.CurrentCompanyId : 1);
            var result = await service.GetInfonavitRetentionsAsync(effectiveCompanyId, employeeId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("SocialSecurity_GetInfonavitRetentions");

        socialSecurityGroup.MapPost("/infonavit", async (CreateInfonavitLoanRetentionRequest request, IValidator<CreateInfonavitLoanRetentionRequest> validator, IEmployeeSocialSecurityService service, CancellationToken ct) =>
        {
            var val = await validator.ValidateAsync(request, ct);
            if (!val.IsValid)
                return Results.BadRequest(string.Join("; ", val.Errors.Select(e => e.ErrorMessage)));

            var result = await service.CreateInfonavitRetentionAsync(request, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/employee-social-security/infonavit/{result.Value.Id}", result.Value) : Results.BadRequest(result.Error);
        }).WithName("SocialSecurity_RegisterInfonavit");

        socialSecurityGroup.MapGet("/fonacot", async (int? employeeId, int? companyId, IEmployeeSocialSecurityService service, ITenantContext tenantContext, CancellationToken ct) =>
        {
            var effectiveCompanyId = companyId ?? (tenantContext.CurrentCompanyId != 0 ? tenantContext.CurrentCompanyId : 1);
            var result = await service.GetFonacotCreditsAsync(effectiveCompanyId, employeeId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("SocialSecurity_GetFonacotCredits");

        socialSecurityGroup.MapPost("/fonacot", async (CreateFonacotRetentionCreditRequest request, IValidator<CreateFonacotRetentionCreditRequest> validator, IEmployeeSocialSecurityService service, CancellationToken ct) =>
        {
            var val = await validator.ValidateAsync(request, ct);
            if (!val.IsValid)
                return Results.BadRequest(string.Join("; ", val.Errors.Select(e => e.ErrorMessage)));

            var result = await service.CreateFonacotCreditAsync(request, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/employee-social-security/fonacot/{result.Value.Id}", result.Value) : Results.BadRequest(result.Error);
        }).WithName("SocialSecurity_RegisterFonacot");

        socialSecurityGroup.MapGet("/tax-reports", async (int? fiscalYear, int? companyId, IEmployeeSocialSecurityService service, ITenantContext tenantContext, CancellationToken ct) =>
        {
            var effectiveCompanyId = companyId ?? (tenantContext.CurrentCompanyId != 0 ? tenantContext.CurrentCompanyId : 1);
            var result = await service.GetTaxReportsAsync(effectiveCompanyId, fiscalYear, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("SocialSecurity_GetTaxReports");

        socialSecurityGroup.MapPost("/tax-reports", async (GenerateSocialSecurityTaxReportRequest request, IValidator<GenerateSocialSecurityTaxReportRequest> validator, IEmployeeSocialSecurityService service, CancellationToken ct) =>
        {
            var val = await validator.ValidateAsync(request, ct);
            if (!val.IsValid)
                return Results.BadRequest(string.Join("; ", val.Errors.Select(e => e.ErrorMessage)));

            var result = await service.GenerateTaxReportAsync(request, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/employee-social-security/tax-reports/{result.Value.Id}", result.Value) : Results.BadRequest(result.Error);
        }).WithName("SocialSecurity_GenerateTaxReport");

        return app;
    }
}
