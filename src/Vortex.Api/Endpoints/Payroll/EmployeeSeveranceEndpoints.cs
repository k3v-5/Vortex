using System;
using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Dtos;
using Vortex.Application.Interfaces;

namespace Vortex.Api.Endpoints.Payroll;

public static partial class EmployeeSeveranceEndpoints
{
    public static IEndpointRouteBuilder MapEmployeeSeveranceEndpoints(this IEndpointRouteBuilder app)
    {
        var severanceGroup = app.MapGroup("/api/v1/employee-severance").WithTags("Employee Severance & Settlements LFT");

        severanceGroup.MapGet("/summary", async (
            int? companyId,
            IEmployeeSeveranceService service,
            CancellationToken ct) =>
        {
            var result = await service.GetDashboardSummaryAsync(companyId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("Severance_GetDashboardSummary");

        severanceGroup.MapGet("/settlements", async (
            int? companyId,
            int? employeeId,
            string? department,
            int? terminationType,
            int? status,
            DateTime? startDateUtc,
            DateTime? endDateUtc,
            int? page,
            int? pageSize,
            IEmployeeSeveranceService service,
            CancellationToken ct) =>
        {
            var filter = new SeveranceSettlementFilterDto(
                companyId,
                employeeId,
                department,
                terminationType,
                status,
                startDateUtc,
                endDateUtc,
                page ?? 1,
                pageSize ?? 20
            );
            var result = await service.GetSettlementsAsync(filter, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("Severance_GetSettlements");

        severanceGroup.MapGet("/settlements/{id:int}", async (
            int id,
            int? companyId,
            IEmployeeSeveranceService service,
            CancellationToken ct) =>
        {
            var result = await service.GetSettlementByIdAsync(id, companyId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound(result.Error);
        }).WithName("Severance_GetSettlementById");

        severanceGroup.MapPost("/settlements/calculate", async (
            CalculateSeveranceSettlementDto dto,
            IEmployeeSeveranceService service,
            CancellationToken ct) =>
        {
            var result = await service.CalculateSeveranceSettlementAsync(dto, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/employee-severance/settlements/{result.Value.Id}", result.Value) : Results.BadRequest(result.Error);
        }).WithName("Severance_CalculateSettlement");

        severanceGroup.MapPost("/settlements/simulate", async (
            CalculateSeveranceSettlementDto dto,
            IEmployeeSeveranceService service,
            CancellationToken ct) =>
        {
            var result = await service.CalculateSeveranceCalculationAsync(dto, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("Severance_SimulateSettlement");

        severanceGroup.MapPost("/settlements/{id:int}/approve", async (
            int id,
            ApproveSeveranceSettlementDto dto,
            int? companyId,
            IEmployeeSeveranceService service,
            CancellationToken ct) =>
        {
            var approveDto = dto with { SettlementId = id };
            var result = await service.ApproveSeveranceSettlementAsync(approveDto, companyId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("Severance_ApproveSettlement");

        severanceGroup.MapPost("/settlements/{id:int}/disburse", async (
            int id,
            DisburseSeveranceSettlementDto dto,
            int? companyId,
            IEmployeeSeveranceService service,
            CancellationToken ct) =>
        {
            var disburseDto = dto with { SettlementId = id };
            var result = await service.DisburseSeveranceSettlementAsync(disburseDto, companyId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("Severance_DisburseSettlement");

        severanceGroup.MapPost("/settlements/{id:int}/deductions", async (
            int id,
            AddSeveranceDeductionDto dto,
            int? companyId,
            IEmployeeSeveranceService service,
            CancellationToken ct) =>
        {
            var addDto = dto with { SettlementId = id };
            var result = await service.CreateDeductionItemAsync(addDto, companyId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("Severance_AddDeductionItem");

        severanceGroup.MapDelete("/settlements/{id:int}/deductions/{deductionId:int}", async (
            int id,
            int deductionId,
            int? companyId,
            IEmployeeSeveranceService service,
            CancellationToken ct) =>
        {
            var result = await service.DeleteDeductionItemAsync(id, deductionId, companyId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("Severance_RemoveDeductionItem");

        severanceGroup.MapPost("/agreements/schedule", async (
            ScheduleCfcrlAgreementDto dto,
            int? companyId,
            IEmployeeSeveranceService service,
            CancellationToken ct) =>
        {
            var result = await service.ScheduleCfcrlAgreementAsync(dto, companyId, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/employee-severance/agreements/{result.Value.Id}", result.Value) : Results.BadRequest(result.Error);
        }).WithName("Severance_ScheduleCfcrlAgreement");

        severanceGroup.MapPut("/agreements/{id:int}/status", async (
            int id,
            UpdateCfcrlAgreementStatusDto dto,
            int? companyId,
            IEmployeeSeveranceService service,
            CancellationToken ct) =>
        {
            var updateDto = dto with { AgreementId = id };
            var result = await service.UpdateCfcrlAgreementStatusAsync(updateDto, companyId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("Severance_UpdateCfcrlAgreementStatus");

        severanceGroup.MapGet("/separation-causes", async (
            int? companyId,
            IEmployeeSeveranceService service,
            CancellationToken ct) =>
        {
            var result = await service.GetSeparationCausesAsync(companyId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("Severance_GetSeparationCauses");

        MapFiniquitoLegacyParity(severanceGroup);
        MapFiniquitoNoFiscalLegacyParity(severanceGroup);
        MapWave08SeverancePickEndpoints(severanceGroup);
        MapWave11SeverancePickEndpoints(severanceGroup);
        MapWave17EmployeeSeveranceOtherEndpoints(severanceGroup);

        return app;
    }
}
