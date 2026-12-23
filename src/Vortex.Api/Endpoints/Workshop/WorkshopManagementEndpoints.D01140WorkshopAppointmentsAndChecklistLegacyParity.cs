using System;
using System.Threading;
using FluentValidation;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Api.Extensions;
using Vortex.Application.Dtos;
using Vortex.Application.Features.Workshop;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Workshop;

public static partial class WorkshopManagementEndpoints
{
    private static void MapD01140WorkshopAppointmentsAndChecklistLegacyParity(RouteGroupBuilder group)
    {
        group.MapGet("/calendar-appointments/month", async (
            int year,
            int month,
            string? workshopFilter,
            string? unitFilter,
            string? statusFilter,
            int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IValidator<WorkshopCalendarFilterLegacyRequest> validator,
            IWorkshopService service,
            CancellationToken ct) =>
        {
            var resolvedCompanyId = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            var req = new WorkshopCalendarFilterLegacyRequest(resolvedCompanyId, year, month, workshopFilter, unitFilter, statusFilter);
            var validationError = await EndpointTenantResolver.ValidateRequestAsync(validator, req, ct);
            if (validationError != null) return validationError;

            var result = await service.GetWorkshopCalendarMonthAsync(req, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : EndpointTenantResolver.MapFailure(result);
        }).RequireAuthorization().WithName("GetWorkshopCalendarMonthD01140");

        group.MapGet("/calendar-appointments", async (
            DateTime? startDateUtc,
            DateTime? endDateUtc,
            string? workshopFilter,
            string? unitFilter,
            string? statusFilter,
            int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IWorkshopService service,
            CancellationToken ct) =>
        {
            var resolvedCompanyId = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            var result = await service.GetWorkshopCalendarAppointmentsListAsync(resolvedCompanyId, startDateUtc, endDateUtc, workshopFilter, unitFilter, statusFilter, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : EndpointTenantResolver.MapFailure(result);
        }).RequireAuthorization().WithName("GetWorkshopCalendarAppointmentsListD01140");

        group.MapGet("/calendar-appointments/{id:int}", async (
            int id,
            int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IWorkshopService service,
            CancellationToken ct) =>
        {
            var resolvedCompanyId = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            var result = await service.GetWorkshopCalendarAppointmentByIdAsync(resolvedCompanyId, id, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : EndpointTenantResolver.MapFailure(result);
        }).RequireAuthorization().WithName("GetWorkshopCalendarAppointmentByIdD01140");

        group.MapPost("/calendar-appointments", async (
            SaveWorkshopCalendarAppointmentLegacyRequest request,
            int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IValidator<SaveWorkshopCalendarAppointmentLegacyRequest> validator,
            IWorkshopService service,
            CancellationToken ct) =>
        {
            var normalized = request with
            {
                CompanyId = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, request.CompanyId, tenantContext),
                User = EndpointTenantResolver.ResolveActor(request.User, tenantContext)
            };
            var validationError = await EndpointTenantResolver.ValidateRequestAsync(validator, normalized, ct);
            if (validationError != null) return validationError;

            var result = await service.SaveOrUpdateWorkshopCalendarAppointmentAsync(normalized, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : EndpointTenantResolver.MapFailure(result);
        }).RequireAuthorization().WithName("SaveWorkshopCalendarAppointmentD01140");

        group.MapPost("/calendar-appointments/delete", async (
            DeleteWorkshopCalendarAppointmentLegacyRequest request,
            int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IValidator<DeleteWorkshopCalendarAppointmentLegacyRequest> validator,
            IWorkshopService service,
            CancellationToken ct) =>
        {
            var normalized = request with
            {
                CompanyId = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, request.CompanyId, tenantContext),
                User = EndpointTenantResolver.ResolveActor(request.User, tenantContext)
            };
            var validationError = await EndpointTenantResolver.ValidateRequestAsync(validator, normalized, ct);
            if (validationError != null) return validationError;

            var result = await service.DeleteWorkshopCalendarAppointmentAsync(normalized, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : EndpointTenantResolver.MapFailure(result);
        }).RequireAuthorization().WithName("DeleteWorkshopCalendarAppointmentD01140");

        group.MapGet("/interactive-checklist/{templateId:int}", async (
            int templateId,
            int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IWorkshopService service,
            CancellationToken ct) =>
        {
            var resolvedCompanyId = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            var result = await service.GetInteractiveChecklistForCompletionAsync(resolvedCompanyId, templateId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : EndpointTenantResolver.MapFailure(result);
        }).RequireAuthorization().WithName("GetInteractiveChecklistFormD01140");

        group.MapPost("/interactive-checklist/draft", async (
            SaveChecklistDraftProgressLegacyRequest request,
            int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IValidator<SaveChecklistDraftProgressLegacyRequest> validator,
            IWorkshopService service,
            CancellationToken ct) =>
        {
            var normalized = request with
            {
                CompanyId = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, request.CompanyId, tenantContext),
                User = EndpointTenantResolver.ResolveActor(request.User, tenantContext)
            };
            var validationError = await EndpointTenantResolver.ValidateRequestAsync(validator, normalized, ct);
            if (validationError != null) return validationError;

            var result = await service.SaveChecklistDraftProgressAsync(normalized, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : EndpointTenantResolver.MapFailure(result);
        }).RequireAuthorization().WithName("SaveChecklistDraftProgressD01140");

        group.MapPost("/interactive-checklist/complete", async (
            CompleteChecklistInteractiveLegacyRequest request,
            int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IValidator<CompleteChecklistInteractiveLegacyRequest> validator,
            IWorkshopService service,
            CancellationToken ct) =>
        {
            var normalized = request with
            {
                CompanyId = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, request.CompanyId, tenantContext),
                User = EndpointTenantResolver.ResolveActor(request.User, tenantContext)
            };
            var validationError = await EndpointTenantResolver.ValidateRequestAsync(validator, normalized, ct);
            if (validationError != null) return validationError;

            var result = await service.CompleteChecklistInteractiveAsync(normalized, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : EndpointTenantResolver.MapFailure(result);
        }).RequireAuthorization().WithName("CompleteChecklistInteractiveD01140");
    }
}
