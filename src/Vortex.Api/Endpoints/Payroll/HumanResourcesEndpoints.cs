using System;
using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Dtos;
using Vortex.Application.Interfaces;

namespace Vortex.Api.Endpoints.Payroll;

public static class HumanResourcesEndpoints
{
    public static IEndpointRouteBuilder MapHumanResourcesEndpoints(this IEndpointRouteBuilder app)
    {
        var hrGroup = app.MapGroup("/api/v1/human-resources").WithTags("HumanResources");

        hrGroup.MapGet("/summary", async (
            int? companyId,
            IHumanResourcesService service,
            CancellationToken ct) =>
        {
            var result = await service.GetDashboardSummaryAsync(companyId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("HR_GetSummary");

        hrGroup.MapGet("/vacation-balances", async (
            int? companyId,
            int? page,
            int? pageSize,
            IHumanResourcesService service,
            CancellationToken ct) =>
        {
            var result = await service.GetVacationBalancesAsync(companyId, page ?? 1, pageSize ?? 50, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("HR_GetVacationBalances");

        hrGroup.MapGet("/vacation-balances/{id:int}", async (
            int id,
            int? companyId,
            IHumanResourcesService service,
            CancellationToken ct) =>
        {
            var result = await service.GetVacationBalanceByIdAsync(id, companyId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound(result.Error);
        }).WithName("HR_GetVacationBalanceById");

        hrGroup.MapPost("/vacation-balances", async (
            CreateEmployeeVacationBalanceDto dto,
            IHumanResourcesService service,
            CancellationToken ct) =>
        {
            var result = await service.CreateOrUpdateVacationBalanceAsync(dto, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/human-resources/vacation-balances/{result.Value.Id}", result.Value) : Results.BadRequest(result.Error);
        }).WithName("HR_CreateVacationBalance");

        hrGroup.MapGet("/vacation-requests", async (
            int? companyId,
            int? employeeId,
            string? status,
            string? searchTerm,
            int? page,
            int? pageSize,
            IHumanResourcesService service,
            CancellationToken ct) =>
        {
            var filter = new VacationRequestFilterDto(companyId, employeeId, status, searchTerm, page, pageSize);
            var result = await service.GetVacationRequestsAsync(filter, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("HR_GetVacationRequests");

        hrGroup.MapPost("/vacation-requests", async (
            SubmitVacationRequestDto dto,
            IHumanResourcesService service,
            CancellationToken ct) =>
        {
            var result = await service.SubmitVacationRequestAsync(dto, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/human-resources/vacation-requests/{result.Value.Id}", result.Value) : Results.BadRequest(result.Error);
        }).WithName("HR_SubmitVacationRequest");

        hrGroup.MapPost("/vacation-requests/{id:int}/approve", async (
            int id,
            ApproveVacationRequestDto dto,
            int? companyId,
            IHumanResourcesService service,
            CancellationToken ct) =>
        {
            var approveDto = dto with { RequestId = id };
            var result = await service.ApproveOrRejectVacationRequestAsync(approveDto, companyId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("HR_ApproveVacationRequest");

        hrGroup.MapGet("/labor-incidents", async (
            int? companyId,
            int? employeeId,
            string? incidentType,
            string? status,
            string? searchTerm,
            int? page,
            int? pageSize,
            IHumanResourcesService service,
            CancellationToken ct) =>
        {
            var filter = new LaborIncidentFilterDto(companyId, employeeId, incidentType, status, searchTerm, null, null, page, pageSize);
            var result = await service.GetLaborIncidentsAsync(filter, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("HR_GetLaborIncidents");

        hrGroup.MapPost("/labor-incidents", async (
            RegisterLaborIncidentDto dto,
            IHumanResourcesService service,
            CancellationToken ct) =>
        {
            var result = await service.CreateLaborIncidentAsync(dto, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/human-resources/labor-incidents/{result.Value.Id}", result.Value) : Results.BadRequest(result.Error);
        }).WithName("HR_RegisterLaborIncident");

        hrGroup.MapPost("/labor-incidents/{id:int}/authorize", async (
            int id,
            AuthorizeLaborIncidentDto dto,
            int? companyId,
            IHumanResourcesService service,
            CancellationToken ct) =>
        {
            var authDto = dto with { IncidentId = id };
            var result = await service.AuthorizeLaborIncidentAsync(authDto, companyId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("HR_AuthorizeLaborIncident");

        hrGroup.MapGet("/medical-disabilities", async (
            int? companyId,
            int? page,
            int? pageSize,
            IHumanResourcesService service,
            CancellationToken ct) =>
        {
            var result = await service.GetMedicalDisabilitiesAsync(companyId, page ?? 1, pageSize ?? 50, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("HR_GetMedicalDisabilities");

        hrGroup.MapPost("/medical-disabilities", async (
            RegisterMedicalDisabilityDto dto,
            IHumanResourcesService service,
            CancellationToken ct) =>
        {
            var result = await service.CreateMedicalDisabilityAsync(dto, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/human-resources/medical-disabilities/{result.Value.Id}", result.Value) : Results.BadRequest(result.Error);
        }).WithName("HR_RegisterMedicalDisability");

        hrGroup.MapPost("/medical-disabilities/{id:int}/validate", async (
            int id,
            ValidateMedicalDisabilityDto dto,
            int? companyId,
            IHumanResourcesService service,
            CancellationToken ct) =>
        {
            var valDto = dto with { DisabilityId = id };
            var result = await service.ValidateMedicalDisabilityAsync(valDto, companyId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("HR_ValidateMedicalDisability");

        hrGroup.MapGet("/annual-bonuses", async (
            int? companyId,
            int? fiscalYear,
            IHumanResourcesService service,
            CancellationToken ct) =>
        {
            int year = fiscalYear ?? DateTime.UtcNow.Year;
            var result = await service.GetAnnualBonusesAsync(companyId, year, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("HR_GetAnnualBonuses");

        hrGroup.MapPost("/annual-bonuses/calculate", async (
            CalculateAnnualBonusDto dto,
            IHumanResourcesService service,
            CancellationToken ct) =>
        {
            var result = await service.CalculateAnnualBonusAsync(dto, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("HR_CalculateAnnualBonus");

        hrGroup.MapPost("/annual-bonuses/{id:int}/disburse", async (
            int id,
            DisburseAnnualBonusDto dto,
            int? companyId,
            IHumanResourcesService service,
            CancellationToken ct) =>
        {
            var disbDto = dto with { BonusId = id };
            var result = await service.DisburseAnnualBonusAsync(disbDto, companyId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("HR_DisburseAnnualBonus");

        hrGroup.MapGet("/profit-sharing", async (
            int? companyId,
            int? fiscalYear,
            IHumanResourcesService service,
            CancellationToken ct) =>
        {
            int year = fiscalYear ?? DateTime.UtcNow.Year;
            var result = await service.GetProfitSharingDistributionsAsync(companyId, year, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("HR_GetProfitSharing");

        hrGroup.MapPost("/profit-sharing/calculate", async (
            CalculateProfitSharingDto dto,
            IHumanResourcesService service,
            CancellationToken ct) =>
        {
            var result = await service.CalculateProfitSharingAsync(dto, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("HR_CalculateProfitSharing");

        hrGroup.MapPost("/profit-sharing/{id:int}/disburse", async (
            int id,
            DisburseProfitSharingDto dto,
            int? companyId,
            IHumanResourcesService service,
            CancellationToken ct) =>
        {
            var disbDto = dto with { PtuId = id };
            var result = await service.DisburseProfitSharingAsync(disbDto, companyId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("HR_DisburseProfitSharing");

        return app;
    }
}
