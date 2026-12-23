using System;
using System.Security.Claims;
using System.Threading;
using FluentValidation;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Dtos;
using Vortex.Application.Features.Payroll;

namespace Vortex.Api.Endpoints.Payroll;

public static partial class PayrollEndpoints
{
    public static void MapD01127PersonnelRequisitionAuthorizationLegacyParity(RouteGroupBuilder group)
    {
        // brwAutorizacionRequisicionPersonal.aspx
        group.MapGet("/requisitions/authorizations", async (
            int? companyId,
            string? status,
            DateTime? startDate,
            DateTime? endDate,
            string? profileRole,
            IPayrollService service,
            CancellationToken ct) =>
        {
            var result = await service.ListPersonnelRequisitionAuthorizationsLegacyAsync(companyId ?? 0, status, startDate, endDate, profileRole, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result);
        }).WithName("ListPersonnelRequisitionAuthorizationsLegacy").RequireAuthorization();

        group.MapGet("/requisitions/authorizations/{id:long}", async (
            long id,
            int? companyId,
            IPayrollService service,
            CancellationToken ct) =>
        {
            var result = await service.GetPersonnelRequisitionAuthorizationByIdLegacyAsync(companyId ?? 0, id, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound(result);
        }).WithName("GetPersonnelRequisitionAuthorizationByIdLegacy").RequireAuthorization();

        group.MapPost("/requisitions/authorizations", async (
            [FromBody] CreatePersonnelRequisitionAuthorizationRequest request,
            int? companyId,
            IValidator<CreatePersonnelRequisitionAuthorizationRequest> validator,
            IPayrollService service,
            ClaimsPrincipal user,
            CancellationToken ct) =>
        {
            var valResult = await validator.ValidateAsync(request, ct);
            if (!valResult.IsValid)
                return Results.BadRequest(valResult.Errors);

            var username = user.Identity?.Name ?? "SYSTEM";
            var result = await service.CreatePersonnelRequisitionAuthorizationLegacyAsync(companyId ?? 0, request, username, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/payroll/requisitions/authorizations/{result.Value.Id}", result.Value) : Results.BadRequest(result);
        }).WithName("CreatePersonnelRequisitionAuthorizationLegacy").RequireAuthorization();

        group.MapPost("/requisitions/authorizations/batch-authorize", async (
            [FromBody] AuthorizePersonnelRequisitionsBatchRequest request,
            int? companyId,
            IValidator<AuthorizePersonnelRequisitionsBatchRequest> validator,
            IPayrollService service,
            ClaimsPrincipal user,
            CancellationToken ct) =>
        {
            var valResult = await validator.ValidateAsync(request, ct);
            if (!valResult.IsValid)
                return Results.BadRequest(valResult.Errors);

            var username = user.Identity?.Name ?? "ADMIN";
            var result = await service.AuthorizePersonnelRequisitionsBatchLegacyAsync(companyId ?? 0, request, username, ct);
            return result.IsSuccess ? Results.Ok(new { authorizedCount = result.Value }) : Results.BadRequest(result);
        }).WithName("AuthorizePersonnelRequisitionsBatchLegacy").RequireAuthorization();

        group.MapGet("/requisitions/authorizations/summary", async (
            int? companyId,
            IPayrollService service,
            CancellationToken ct) =>
        {
            var result = await service.GetPersonnelRequisitionsSummaryLegacyAsync(companyId ?? 0, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result);
        }).WithName("GetPersonnelRequisitionsSummaryLegacy").RequireAuthorization();
    }
}
