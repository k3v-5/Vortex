using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Dtos;
using Vortex.Application.Interfaces;

namespace Vortex.Api.Endpoints.Payroll;

public static class EmployeeDiningEndpoints
{
    public static IEndpointRouteBuilder MapEmployeeDiningEndpoints(this IEndpointRouteBuilder app)
    {
        var diningGroup = app.MapGroup("/api/v1/employee-dining").WithTags("EmployeeDining");

        diningGroup.MapGet("/dashboard", async (int? companyId, IEmployeeDiningService service, CancellationToken ct) =>
        {
            var result = await service.GetDashboardSummaryAsync(companyId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("Dining_GetDashboardSummary");

        diningGroup.MapGet("/facilities", async (int? companyId, IEmployeeDiningService service, CancellationToken ct) =>
        {
            var result = await service.GetFacilitiesAsync(companyId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("Dining_GetFacilities");

        diningGroup.MapGet("/facilities/{id:int}", async (int id, int? companyId, IEmployeeDiningService service, CancellationToken ct) =>
        {
            var result = await service.GetFacilityByIdAsync(id, companyId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound(result.Error);
        }).WithName("Dining_GetFacilityById");

        diningGroup.MapPost("/facilities", async (CreateIndustrialDiningFacilityDto dto, IEmployeeDiningService service, CancellationToken ct) =>
        {
            var result = await service.CreateFacilityAsync(dto, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/employee-dining/facilities/{result.Value.Id}", result.Value) : Results.BadRequest(result.Error);
        }).WithName("Dining_CreateFacility");

        diningGroup.MapGet("/facilities/{id:int}/shifts", async (int id, int? companyId, IEmployeeDiningService service, CancellationToken ct) =>
        {
            var result = await service.GetShiftsByFacilityAsync(id, companyId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("Dining_GetShiftsByFacility");

        diningGroup.MapPost("/shifts", async (CreateMealServiceShiftDto dto, int? companyId, IEmployeeDiningService service, CancellationToken ct) =>
        {
            var result = await service.CreateShiftAsync(dto, companyId, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/employee-dining/shifts/{result.Value.Id}", result.Value) : Results.BadRequest(result.Error);
        }).WithName("Dining_CreateShift");

        diningGroup.MapPost("/vouchers/issue", async (IssueMealVoucherDto dto, IEmployeeDiningService service, CancellationToken ct) =>
        {
            var result = await service.IssueVoucherAsync(dto, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/employee-dining/vouchers/{result.Value.Id}", result.Value) : Results.BadRequest(result.Error);
        }).WithName("Dining_IssueVoucher");

        diningGroup.MapPost("/vouchers/redeem", async (RedeemMealVoucherDto dto, int? companyId, IEmployeeDiningService service, CancellationToken ct) =>
        {
            var result = await service.RedeemVoucherAsync(dto, companyId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("Dining_RedeemVoucher");

        diningGroup.MapGet("/vouchers/employee/{employeeId:int}", async (int employeeId, int? companyId, IEmployeeDiningService service, CancellationToken ct) =>
        {
            var result = await service.GetVouchersByEmployeeAsync(employeeId, companyId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("Dining_GetVouchersByEmployee");

        diningGroup.MapGet("/vouchers/active", async (int? companyId, IEmployeeDiningService service, CancellationToken ct) =>
        {
            var result = await service.GetActiveVouchersAsync(companyId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("Dining_GetActiveVouchers");

        diningGroup.MapPost("/consumptions", async (RegisterMealConsumptionDto dto, IEmployeeDiningService service, CancellationToken ct) =>
        {
            var result = await service.CreateConsumptionAsync(dto, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/employee-dining/consumptions/{result.Value.Id}", result.Value) : Results.BadRequest(result.Error);
        }).WithName("Dining_RegisterConsumption");

        diningGroup.MapGet("/consumptions", async ([AsParameters] MealConsumptionFilterDto filter, IEmployeeDiningService service, CancellationToken ct) =>
        {
            var result = await service.GetConsumptionsPagedAsync(filter, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("Dining_GetConsumptionsPaged");

        diningGroup.MapGet("/fraud-alerts", async (int? companyId, IEmployeeDiningService service, CancellationToken ct) =>
        {
            var result = await service.GetSuspectedFraudRecordsAsync(companyId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("Dining_GetSuspectedFraudRecords");

        diningGroup.MapPost("/settlements/generate", async (GenerateCateringSettlementDto dto, IEmployeeDiningService service, CancellationToken ct) =>
        {
            var result = await service.GenerateCateringSettlementAsync(dto, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/employee-dining/settlements/{result.Value.Id}", result.Value) : Results.BadRequest(result.Error);
        }).WithName("Dining_GenerateCateringSettlement");

        diningGroup.MapPut("/settlements/{id:int}/approve", async (int id, ApproveCateringSettlementDto dto, int? companyId, IEmployeeDiningService service, CancellationToken ct) =>
        {
            var approveDto = dto with { SettlementId = id };
            var result = await service.ApproveCateringSettlementAsync(approveDto, companyId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("Dining_ApproveCateringSettlement");

        diningGroup.MapGet("/settlements", async (int? companyId, int? year, IEmployeeDiningService service, CancellationToken ct) =>
        {
            var result = await service.GetSettlementsAsync(companyId, year, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("Dining_GetSettlements");

        return app;
    }
}
