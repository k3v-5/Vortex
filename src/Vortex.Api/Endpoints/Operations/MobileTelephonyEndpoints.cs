using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Dtos;
using Vortex.Application.Interfaces;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Operations;

public static partial class MobileTelephonyEndpoints
{
    public static IEndpointRouteBuilder MapMobileTelephonyEndpoints(this IEndpointRouteBuilder app)
    {
        var mobileTelephonyGroup = app.MapGroup("/api/v1/mobile-telephony").WithTags("MobileTelephony");

        mobileTelephonyGroup.MapGet("/dashboard-summary", async (
            int? companyId,
            ITenantContext tenantContext,
            IMobileTelephonyService service,
            CancellationToken ct) =>
        {
            if (companyId.HasValue && companyId.Value > 0)
                tenantContext.SetTenant(companyId.Value);

            var result = await service.GetDashboardSummaryAsync(ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result);
        }).WithName("GetMobileTelephonyDashboardSummary");

        mobileTelephonyGroup.MapGet("/devices", async (
            string? status,
            string? deviceType,
            int? companyId,
            ITenantContext tenantContext,
            IMobileTelephonyService service,
            CancellationToken ct) =>
        {
            if (companyId.HasValue && companyId.Value > 0)
                tenantContext.SetTenant(companyId.Value);

            var result = await service.GetDevicesAsync(status, deviceType, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result);
        }).WithName("GetMobileTelephonyDevices");

        mobileTelephonyGroup.MapGet("/devices/{id:int}", async (
            int id,
            int? companyId,
            ITenantContext tenantContext,
            IMobileTelephonyService service,
            CancellationToken ct) =>
        {
            if (companyId.HasValue && companyId.Value > 0)
                tenantContext.SetTenant(companyId.Value);

            var result = await service.GetDeviceByIdAsync(id, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound(result);
        }).WithName("GetMobileTelephonyDeviceById");

        mobileTelephonyGroup.MapPost("/devices", async (
            int? companyId,
            CreateMobileTelephonyDeviceDto dto,
            ITenantContext tenantContext,
            IMobileTelephonyService service,
            CancellationToken ct) =>
        {
            if (companyId.HasValue && companyId.Value > 0)
                tenantContext.SetTenant(companyId.Value);

            var result = await service.CreateDeviceAsync(dto, ct);
            return result.IsSuccess
                ? Results.Created($"/api/v1/mobile-telephony/devices/{result.Value.Id}", result.Value)
                : Results.BadRequest(result);
        }).WithName("CreateMobileTelephonyDevice");

        mobileTelephonyGroup.MapPut("/devices/{id:int}", async (
            int id,
            int? companyId,
            UpdateMobileTelephonyDeviceDto dto,
            ITenantContext tenantContext,
            IMobileTelephonyService service,
            CancellationToken ct) =>
        {
            if (companyId.HasValue && companyId.Value > 0)
                tenantContext.SetTenant(companyId.Value);

            var result = await service.UpdateDeviceAsync(id, dto, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result);
        }).WithName("UpdateMobileTelephonyDevice");

        mobileTelephonyGroup.MapDelete("/devices/{id:int}", async (
            int id,
            int? companyId,
            ITenantContext tenantContext,
            IMobileTelephonyService service,
            CancellationToken ct) =>
        {
            if (companyId.HasValue && companyId.Value > 0)
                tenantContext.SetTenant(companyId.Value);

            var result = await service.DeleteDeviceAsync(id, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result);
        }).WithName("DeleteMobileTelephonyDevice");

        mobileTelephonyGroup.MapGet("/chips", async (
            string? status,
            string? carrier,
            int? companyId,
            ITenantContext tenantContext,
            IMobileTelephonyService service,
            CancellationToken ct) =>
        {
            if (companyId.HasValue && companyId.Value > 0)
                tenantContext.SetTenant(companyId.Value);

            var result = await service.GetChipsAsync(status, carrier, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result);
        }).WithName("GetMobileTelephonyChips");

        mobileTelephonyGroup.MapGet("/chips/{id:int}", async (
            int id,
            int? companyId,
            ITenantContext tenantContext,
            IMobileTelephonyService service,
            CancellationToken ct) =>
        {
            if (companyId.HasValue && companyId.Value > 0)
                tenantContext.SetTenant(companyId.Value);

            var result = await service.GetChipByIdAsync(id, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound(result);
        }).WithName("GetMobileTelephonyChipById");

        mobileTelephonyGroup.MapPost("/chips", async (
            int? companyId,
            CreateMobileTelephonySimChipDto dto,
            ITenantContext tenantContext,
            IMobileTelephonyService service,
            CancellationToken ct) =>
        {
            if (companyId.HasValue && companyId.Value > 0)
                tenantContext.SetTenant(companyId.Value);

            var result = await service.CreateChipAsync(dto, ct);
            return result.IsSuccess
                ? Results.Created($"/api/v1/mobile-telephony/chips/{result.Value.Id}", result.Value)
                : Results.BadRequest(result);
        }).WithName("CreateMobileTelephonyChip");

        mobileTelephonyGroup.MapPut("/chips/{id:int}", async (
            int id,
            int? companyId,
            UpdateMobileTelephonySimChipDto dto,
            ITenantContext tenantContext,
            IMobileTelephonyService service,
            CancellationToken ct) =>
        {
            if (companyId.HasValue && companyId.Value > 0)
                tenantContext.SetTenant(companyId.Value);

            var result = await service.UpdateChipAsync(id, dto, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result);
        }).WithName("UpdateMobileTelephonyChip");

        mobileTelephonyGroup.MapDelete("/chips/{id:int}", async (
            int id,
            int? companyId,
            ITenantContext tenantContext,
            IMobileTelephonyService service,
            CancellationToken ct) =>
        {
            if (companyId.HasValue && companyId.Value > 0)
                tenantContext.SetTenant(companyId.Value);

            var result = await service.DeleteChipAsync(id, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result);
        }).WithName("DeleteMobileTelephonyChip");

        mobileTelephonyGroup.MapGet("/plans", async (
            string? status,
            int? companyId,
            ITenantContext tenantContext,
            IMobileTelephonyService service,
            CancellationToken ct) =>
        {
            if (companyId.HasValue && companyId.Value > 0)
                tenantContext.SetTenant(companyId.Value);

            var result = await service.GetPlansAsync(status, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result);
        }).WithName("GetMobileTelephonyPlans");

        mobileTelephonyGroup.MapPost("/plans", async (
            int? companyId,
            CreateMobileTelephonyDataPlanDto dto,
            ITenantContext tenantContext,
            IMobileTelephonyService service,
            CancellationToken ct) =>
        {
            if (companyId.HasValue && companyId.Value > 0)
                tenantContext.SetTenant(companyId.Value);

            var result = await service.CreatePlanAsync(dto, ct);
            return result.IsSuccess
                ? Results.Created($"/api/v1/mobile-telephony/plans/{result.Value.Id}", result.Value)
                : Results.BadRequest(result);
        }).WithName("CreateMobileTelephonyPlan");

        mobileTelephonyGroup.MapGet("/corporate-accounts", async (
            int? companyId,
            ITenantContext tenantContext,
            IMobileTelephonyService service,
            CancellationToken ct) =>
        {
            if (companyId.HasValue && companyId.Value > 0)
                tenantContext.SetTenant(companyId.Value);

            var result = await service.GetAccountsAsync(ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result);
        }).WithName("GetMobileTelephonyCorporateAccounts");

        mobileTelephonyGroup.MapPost("/corporate-accounts", async (
            int? companyId,
            CreateMobileTelephonyCorporateAccountDto dto,
            ITenantContext tenantContext,
            IMobileTelephonyService service,
            CancellationToken ct) =>
        {
            if (companyId.HasValue && companyId.Value > 0)
                tenantContext.SetTenant(companyId.Value);

            var result = await service.CreateAccountAsync(dto, ct);
            return result.IsSuccess
                ? Results.Created($"/api/v1/mobile-telephony/corporate-accounts/{result.Value.Id}", result.Value)
                : Results.BadRequest(result);
        }).WithName("CreateMobileTelephonyCorporateAccount");

        mobileTelephonyGroup.MapGet("/assignments", async (
            string? status,
            int? employeeId,
            int? companyId,
            ITenantContext tenantContext,
            IMobileTelephonyService service,
            CancellationToken ct) =>
        {
            if (companyId.HasValue && companyId.Value > 0)
                tenantContext.SetTenant(companyId.Value);

            var result = await service.GetAssignmentsAsync(status, employeeId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result);
        }).WithName("GetMobileTelephonyAssignments");

        mobileTelephonyGroup.MapGet("/assignments/{id:int}", async (
            int id,
            int? companyId,
            ITenantContext tenantContext,
            IMobileTelephonyService service,
            CancellationToken ct) =>
        {
            if (companyId.HasValue && companyId.Value > 0)
                tenantContext.SetTenant(companyId.Value);

            var result = await service.GetAssignmentByIdAsync(id, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound(result);
        }).WithName("GetMobileTelephonyAssignmentById");

        mobileTelephonyGroup.MapPost("/assignments", async (
            int? companyId,
            CreateMobileTelephonyAssignmentDto dto,
            ITenantContext tenantContext,
            IMobileTelephonyService service,
            CancellationToken ct) =>
        {
            if (companyId.HasValue && companyId.Value > 0)
                tenantContext.SetTenant(companyId.Value);

            var result = await service.CreateAssignmentAsync(dto, ct);
            return result.IsSuccess
                ? Results.Created($"/api/v1/mobile-telephony/assignments/{result.Value.Id}", result.Value)
                : Results.BadRequest(result);
        }).WithName("CreateMobileTelephonyAssignment");

        mobileTelephonyGroup.MapPost("/assignments/{id:int}/return", async (
            int id,
            int? companyId,
            ProcessAssignmentReturnDto dto,
            ITenantContext tenantContext,
            IMobileTelephonyService service,
            CancellationToken ct) =>
        {
            if (companyId.HasValue && companyId.Value > 0)
                tenantContext.SetTenant(companyId.Value);

            var result = await service.ProcessReturnAsync(id, dto, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result);
        }).WithName("ProcessMobileTelephonyAssignmentReturn");

        mobileTelephonyGroup.MapPost("/assignments/{id:int}/report-loss-damage", async (
            int id,
            int? companyId,
            ReportLossOrDamageDto dto,
            ITenantContext tenantContext,
            IMobileTelephonyService service,
            CancellationToken ct) =>
        {
            if (companyId.HasValue && companyId.Value > 0)
                tenantContext.SetTenant(companyId.Value);

            var result = await service.ReportLossOrDamageAsync(id, dto, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result);
        }).WithName("ReportMobileTelephonyLossOrDamage");

        mobileTelephonyGroup.MapGet("/accessories", async (
            string? status,
            int? companyId,
            ITenantContext tenantContext,
            IMobileTelephonyService service,
            CancellationToken ct) =>
        {
            if (companyId.HasValue && companyId.Value > 0)
                tenantContext.SetTenant(companyId.Value);

            var result = await service.GetAccessoriesAsync(status, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result);
        }).WithName("GetMobileTelephonyAccessories");

        mobileTelephonyGroup.MapPost("/accessories", async (
            int? companyId,
            CreateMobileTelephonyAccessoryDto dto,
            ITenantContext tenantContext,
            IMobileTelephonyService service,
            CancellationToken ct) =>
        {
            if (companyId.HasValue && companyId.Value > 0)
                tenantContext.SetTenant(companyId.Value);

            var result = await service.CreateAccessoryAsync(dto, ct);
            return result.IsSuccess
                ? Results.Created($"/api/v1/mobile-telephony/accessories/{result.Value.Id}", result.Value)
                : Results.BadRequest(result);
        }).WithName("CreateMobileTelephonyAccessory");

        MapD01102LegacyParityEndpoints(mobileTelephonyGroup);
        MapD01103LegacyParityEndpoints(mobileTelephonyGroup);
        MapWave02TelephonyReportLegacyParity(mobileTelephonyGroup);

        MapWave11MobileTelephonyPickEndpoints(mobileTelephonyGroup);
        MapWave13MobileTelephonyPickEndpoints(mobileTelephonyGroup);

        return app;
    }
}
