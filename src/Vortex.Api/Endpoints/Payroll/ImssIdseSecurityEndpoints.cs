using System;
using System.Linq;
using System.Threading;
using FluentValidation;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Features.ImssIdse.DTOs;
using Vortex.Application.Features.ImssIdse.Services;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Payroll;

public static class ImssIdseSecurityEndpoints
{
    public static IEndpointRouteBuilder MapImssIdseSecurityEndpoints(this IEndpointRouteBuilder app)
    {
        var imssIdseGroup = app.MapGroup("/api/v1/imss-idse-security").WithTags("IMSS IDSE & Security");

        imssIdseGroup.MapGet("/dashboard-summary", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext, IImssIdseAndUserSecurityService service,
            CancellationToken ct) =>
        {
            var cid = ResolveRequiredCompanyId(companyId, companyIdHeader, tenantContext);
            var result = await service.GetImssIdseSummaryKpiAsync(cid, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("ImssIdse_GetDashboardSummary");

        imssIdseGroup.MapGet("/afiliatory-movements", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromQuery] string? movementType,
            [FromQuery] string? status,
            [FromQuery] int pageNumber,
            [FromQuery] int pageSize,
            ITenantContext tenantContext, IImssIdseAndUserSecurityService service,
            CancellationToken ct) =>
        {
            var cid = ResolveOptionalCompanyId(companyId, companyIdHeader, tenantContext);
            var page = pageNumber > 0 ? pageNumber : 1;
            var size = pageSize > 0 ? pageSize : 20;
            var result = await service.GetAfiliatoryMovementsPagedAsync(cid, movementType, status, page, size, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("ImssIdse_GetAfiliatoryMovementsPaged");

        imssIdseGroup.MapPost("/afiliatory-movements", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromBody] RegisterAfiliatoryMovementRequest request,
            ITenantContext tenantContext, IImssIdseAndUserSecurityService service,
            IValidator<RegisterAfiliatoryMovementRequest> validator,
            CancellationToken ct) =>
        {
            var cid = ResolveRequestCompanyId(companyId, companyIdHeader, request.CompanyId, tenantContext);
            if (request.CompanyId <= 0)
                request = request with { CompanyId = cid };

            var val = await validator.ValidateAsync(request, ct);
            if (!val.IsValid)
                return Results.BadRequest(new { errors = val.Errors.Select(e => e.ErrorMessage) });

            var result = await service.CreateAfiliatoryMovementAsync(request, "SISTEMA_NOMINA_IMSS", ct);
            return result.IsSuccess ? Results.Created($"/api/v1/imss-idse-security/afiliatory-movements/{result.Value.Id}", result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("ImssIdse_RegisterAfiliatoryMovement");

        imssIdseGroup.MapPost("/dispmag-batches", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromBody] GenerateDispmagBatchRequest request,
            ITenantContext tenantContext, IImssIdseAndUserSecurityService service,
            IValidator<GenerateDispmagBatchRequest> validator,
            CancellationToken ct) =>
        {
            var cid = ResolveRequestCompanyId(companyId, companyIdHeader, request.CompanyId, tenantContext);
            if (request.CompanyId <= 0)
                request = request with { CompanyId = cid };

            var val = await validator.ValidateAsync(request, ct);
            if (!val.IsValid)
                return Results.BadRequest(new { errors = val.Errors.Select(e => e.ErrorMessage) });

            var result = await service.GenerateDispmagBatchAsync(request, "DISPMAG_EXPORT_ENGINE", ct);
            return result.IsSuccess ? Results.Created($"/api/v1/imss-idse-security/dispmag-batches/{result.Value.Id}", result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("ImssIdse_GenerateDispmagBatch");

        imssIdseGroup.MapGet("/dispmag-batches", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromQuery] int pageNumber,
            [FromQuery] int pageSize,
            ITenantContext tenantContext, IImssIdseAndUserSecurityService service,
            CancellationToken ct) =>
        {
            var cid = ResolveOptionalCompanyId(companyId, companyIdHeader, tenantContext);
            var page = pageNumber > 0 ? pageNumber : 1;
            var size = pageSize > 0 ? pageSize : 20;
            var result = await service.GetBatchHeadersPagedAsync(cid, page, size, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("ImssIdse_GetDispmagBatchesPaged");

        imssIdseGroup.MapGet("/dispmag-batches/{id:int}", async (
            int id,
            ITenantContext tenantContext, IImssIdseAndUserSecurityService service,
            CancellationToken ct) =>
        {
            var result = await service.GetBatchByIdAsync(id, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound(new { error = result.Error });
        }).WithName("ImssIdse_GetDispmagBatchById");

        imssIdseGroup.MapGet("/users", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromQuery] string? role,
            [FromQuery] string? search,
            [FromQuery] int pageNumber,
            [FromQuery] int pageSize,
            ITenantContext tenantContext, IImssIdseAndUserSecurityService service,
            CancellationToken ct) =>
        {
            var cid = ResolveOptionalCompanyId(companyId, companyIdHeader, tenantContext);
            var page = pageNumber > 0 ? pageNumber : 1;
            var size = pageSize > 0 ? pageSize : 20;
            var result = await service.GetAppUsersPagedAsync(cid, role, search, page, size, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("ImssIdse_GetAppUsersPaged");

        imssIdseGroup.MapGet("/users/{id:int}", async (
            int id,
            ITenantContext tenantContext, IImssIdseAndUserSecurityService service,
            CancellationToken ct) =>
        {
            var result = await service.GetAppUserByIdAsync(id, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound(new { error = result.Error });
        }).WithName("ImssIdse_GetAppUserById");

        imssIdseGroup.MapPost("/users", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromBody] CreateOrUpdateAppUserRequest request,
            ITenantContext tenantContext, IImssIdseAndUserSecurityService service,
            IValidator<CreateOrUpdateAppUserRequest> validator,
            CancellationToken ct) =>
        {
            var cid = ResolveRequestCompanyId(companyId, companyIdHeader, request.CompanyId, tenantContext);
            if (request.CompanyId <= 0)
                request = request with { CompanyId = cid };

            var val = await validator.ValidateAsync(request, ct);
            if (!val.IsValid)
                return Results.BadRequest(new { errors = val.Errors.Select(e => e.ErrorMessage) });

            var result = await service.CreateOrUpdateAppUserAsync(request, "SISTEMA_SEGURIDAD", ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("ImssIdse_CreateOrUpdateAppUser");

        imssIdseGroup.MapPut("/users/{id:int}/toggle-status", async (
            int id,
            ITenantContext tenantContext, IImssIdseAndUserSecurityService service,
            CancellationToken ct) =>
        {
            var result = await service.ToggleUserActiveStatusAsync(id, "SISTEMA_SEGURIDAD", ct);
            return result.IsSuccess ? Results.Ok(new { isActive = result.Value }) : Results.BadRequest(new { error = result.Error });
        }).WithName("ImssIdse_ToggleUserActiveStatus");

        imssIdseGroup.MapGet("/report-schedules", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromQuery] int? userId,
            [FromQuery] int pageNumber,
            [FromQuery] int pageSize,
            ITenantContext tenantContext, IImssIdseAndUserSecurityService service,
            CancellationToken ct) =>
        {
            var cid = ResolveOptionalCompanyId(companyId, companyIdHeader, tenantContext);
            var page = pageNumber > 0 ? pageNumber : 1;
            var size = pageSize > 0 ? pageSize : 20;
            var result = await service.GetUserReportSchedulesPagedAsync(cid, userId, page, size, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("ImssIdse_GetUserReportSchedulesPaged");

        imssIdseGroup.MapPost("/report-schedules", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromBody] CreateReportScheduleRequest request,
            ITenantContext tenantContext, IImssIdseAndUserSecurityService service,
            IValidator<CreateReportScheduleRequest> validator,
            CancellationToken ct) =>
        {
            var cid = ResolveRequestCompanyId(companyId, companyIdHeader, request.CompanyId, tenantContext);
            if (request.CompanyId <= 0)
                request = request with { CompanyId = cid };

            var val = await validator.ValidateAsync(request, ct);
            if (!val.IsValid)
                return Results.BadRequest(new { errors = val.Errors.Select(e => e.ErrorMessage) });

            var result = await service.CreateReportScheduleAsync(request, "CRON_DISPATCHER", ct);
            return result.IsSuccess ? Results.Created($"/api/v1/imss-idse-security/report-schedules/{result.Value.Id}", result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("ImssIdse_CreateReportSchedule");

        imssIdseGroup.MapGet("/user-kpis", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromQuery] string? period,
            ITenantContext tenantContext, IImssIdseAndUserSecurityService service,
            CancellationToken ct) =>
        {
            var cid = ResolveRequiredCompanyId(companyId, companyIdHeader, tenantContext);
            var per = !string.IsNullOrWhiteSpace(period) ? period : DateTime.UtcNow.ToString("yyyy-MM");
            var result = await service.GetUserOperationalKpisAsync(cid, per, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("ImssIdse_GetUserOperationalKpis");

        imssIdseGroup.MapGet("/monthly-collection-cutoff", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromQuery] string? period,
            ITenantContext tenantContext, IImssIdseAndUserSecurityService service,
            CancellationToken ct) =>
        {
            var cid = ResolveRequiredCompanyId(companyId, companyIdHeader, tenantContext);
            var per = !string.IsNullOrWhiteSpace(period) ? period : DateTime.UtcNow.ToString("yyyy-MM");
            var result = await service.GetMonthlyCollectionCutoffAsync(cid, per, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("ImssIdse_GetMonthlyCollectionCutoff");

        imssIdseGroup.MapGet("/generic-report-logs", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromQuery] string? reportKey,
            [FromQuery] int pageNumber,
            [FromQuery] int pageSize,
            ITenantContext tenantContext, IImssIdseAndUserSecurityService service,
            CancellationToken ct) =>
        {
            var cid = ResolveOptionalCompanyId(companyId, companyIdHeader, tenantContext);
            var page = pageNumber > 0 ? pageNumber : 1;
            var size = pageSize > 0 ? pageSize : 20;
            var result = await service.GetGenericReportExecutionsPagedAsync(cid, reportKey, page, size, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("ImssIdse_GetGenericReportLogsPaged");

        imssIdseGroup.MapPost("/generic-report-logs", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromQuery] string reportKey,
            [FromQuery] string reportName,
            [FromQuery] string format,
            ITenantContext tenantContext, IImssIdseAndUserSecurityService service,
            CancellationToken ct) =>
        {
            var cid = ResolveRequiredCompanyId(companyId, companyIdHeader, tenantContext);
            var result = await service.LogGenericReportExecutionAsync(cid, reportKey, reportName, "SISTEMA_REPORTES", format ?? "PDF", ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("ImssIdse_LogGenericReportExecution");

        return app;
    }

    private static int ResolveRequiredCompanyId(int? companyId, int? companyIdHeader, ITenantContext ctx) =>
        companyId ?? companyIdHeader ?? (ctx.CurrentCompanyId > 0 ? ctx.CurrentCompanyId : 1);

    private static int ResolveOptionalCompanyId(int? companyId, int? companyIdHeader, ITenantContext ctx) =>
        companyId ?? companyIdHeader ?? (ctx.CurrentCompanyId > 0 ? ctx.CurrentCompanyId : 0);

    private static int ResolveRequestCompanyId(int? companyId, int? companyIdHeader, int reqCid, ITenantContext ctx) =>
        companyId ?? companyIdHeader ?? (reqCid > 0 ? reqCid : (ctx.CurrentCompanyId > 0 ? ctx.CurrentCompanyId : 1));
}
