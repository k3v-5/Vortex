namespace Vortex.Api.Endpoints.Operations;

using Microsoft.AspNetCore.Mvc;
using Vortex.Application.Features.Telecom.DTOs;
using Vortex.Application.Features.Telecom.Services;
using Vortex.Application.Tenancy;

public static partial class TelecomEndpoints
{
    public static IEndpointRouteBuilder MapTelecomEndpoints(this IEndpointRouteBuilder app)
    {
        var telecomGroup = app.MapGroup("/api/v1/telecom").WithTags("Telecom & Mobile Device Management");

        telecomGroup.MapGet("/summary", async (
            ITenantContext tenantContext, ITelecomMobileDeviceService service,
            CancellationToken ct) =>
        {
            var result = await service.GetSummaryAsync(ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("Telecom_GetSummary");

        telecomGroup.MapGet("/accounts", async (
            ITenantContext tenantContext, ITelecomMobileDeviceService service,
            CancellationToken ct) =>
        {
            var result = await service.GetAccountsAsync(ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("Telecom_GetAccounts");

        telecomGroup.MapPost("/accounts", async (
            CreateOrUpdateTelecomAccountPayload payload,
            ITenantContext tenantContext, ITelecomMobileDeviceService service,
            CancellationToken ct) =>
        {
            var result = await service.CreateOrUpdateAccountAsync(payload, tenantContext.CurrentUser, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("Telecom_SaveAccount");

        telecomGroup.MapGet("/plans", async (
            [FromQuery] int? accountId,
            ITenantContext tenantContext, ITelecomMobileDeviceService service,
            CancellationToken ct) =>
        {
            var result = await service.GetDataPlansAsync(accountId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("Telecom_GetPlans");

        telecomGroup.MapPost("/plans", async (
            CreateOrUpdateTelecomDataPlanPayload payload,
            ITenantContext tenantContext, ITelecomMobileDeviceService service,
            CancellationToken ct) =>
        {
            var result = await service.CreateOrUpdateDataPlanAsync(payload, tenantContext.CurrentUser, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("Telecom_SavePlan");

        telecomGroup.MapGet("/devices", async (
            [FromQuery] string? status,
            [FromQuery] string? search,
            ITenantContext tenantContext, ITelecomMobileDeviceService service,
            CancellationToken ct) =>
        {
            var result = await service.GetDevicesAsync(status, search, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("Telecom_GetDevices");

        telecomGroup.MapGet("/devices/{id:int}", async (
            int id,
            ITenantContext tenantContext, ITelecomMobileDeviceService service,
            CancellationToken ct) =>
        {
            var result = await service.GetDeviceByIdAsync(id, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound(new { error = result.Error });
        }).WithName("Telecom_GetDeviceById");

        telecomGroup.MapPost("/devices", async (
            CreateOrUpdateTelecomMobileDevicePayload payload,
            ITenantContext tenantContext, ITelecomMobileDeviceService service,
            CancellationToken ct) =>
        {
            var result = await service.CreateOrUpdateDeviceAsync(payload, tenantContext.CurrentUser, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("Telecom_SaveDevice");

        telecomGroup.MapGet("/sims", async (
            [FromQuery] string? status,
            [FromQuery] string? search,
            ITenantContext tenantContext, ITelecomMobileDeviceService service,
            CancellationToken ct) =>
        {
            var result = await service.GetSimCardsAsync(status, search, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("Telecom_GetSims");

        telecomGroup.MapPost("/sims", async (
            CreateOrUpdateTelecomSimCardPayload payload,
            ITenantContext tenantContext, ITelecomMobileDeviceService service,
            CancellationToken ct) =>
        {
            var result = await service.CreateOrUpdateSimCardAsync(payload, tenantContext.CurrentUser, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("Telecom_SaveSim");

        telecomGroup.MapGet("/accessories", async (
            ITenantContext tenantContext, ITelecomMobileDeviceService service,
            CancellationToken ct) =>
        {
            var result = await service.GetAccessoriesAsync(ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("Telecom_GetAccessories");

        telecomGroup.MapPost("/accessories", async (
            CreateOrUpdateTelecomAccessoryPayload payload,
            ITenantContext tenantContext, ITelecomMobileDeviceService service,
            CancellationToken ct) =>
        {
            var result = await service.CreateOrUpdateAccessoryAsync(payload, tenantContext.CurrentUser, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("Telecom_SaveAccessory");

        telecomGroup.MapGet("/assignments", async (
            [FromQuery] string? status,
            [FromQuery] string? search,
            ITenantContext tenantContext, ITelecomMobileDeviceService service,
            CancellationToken ct) =>
        {
            var result = await service.GetAssignmentsAsync(status, search, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("Telecom_GetAssignments");

        telecomGroup.MapPost("/assignments/assign", async (
            AssignTelecomTerminalPayload payload,
            ITenantContext tenantContext, ITelecomMobileDeviceService service,
            CancellationToken ct) =>
        {
            var result = await service.AssignTerminalAsync(payload, tenantContext.CurrentUser, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("Telecom_AssignTerminal");

        telecomGroup.MapPost("/assignments/return", async (
            ReturnTelecomTerminalPayload payload,
            ITenantContext tenantContext, ITelecomMobileDeviceService service,
            CancellationToken ct) =>
        {
            var result = await service.ReturnTerminalAsync(payload, tenantContext.CurrentUser, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("Telecom_ReturnTerminal");

        telecomGroup.MapGet("/business-lines", async (
            ITenantContext tenantContext, ITelecomMobileDeviceService service,
            CancellationToken ct) =>
        {
            var result = await service.GetBusinessLinesAsync(ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("Telecom_GetBusinessLines");

        telecomGroup.MapPost("/business-lines", async (
            CreateOrUpdateTelecomBusinessLinePayload payload,
            ITenantContext tenantContext, ITelecomMobileDeviceService service,
            CancellationToken ct) =>
        {
            var result = await service.CreateOrUpdateBusinessLineAsync(payload, tenantContext.CurrentUser, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("Telecom_SaveBusinessLine");

        telecomGroup.MapGet("/app-access", async (
            ITenantContext tenantContext, ITelecomMobileDeviceService service,
            CancellationToken ct) =>
        {
            var result = await service.GetAppAccessesAsync(ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("Telecom_GetAppAccess");

        telecomGroup.MapPost("/app-access", async (
            ConfigureTelecomMobileAppAccessPayload payload,
            ITenantContext tenantContext, ITelecomMobileDeviceService service,
            CancellationToken ct) =>
        {
            var result = await service.ConfigureAppAccessAsync(payload, tenantContext.CurrentUser, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("Telecom_ConfigureAppAccess");

        telecomGroup.MapPost("/app-access/validate-login", async (
            [FromQuery] string username,
            [FromQuery] string incomingImei,
            ITenantContext tenantContext, ITelecomMobileDeviceService service,
            CancellationToken ct) =>
        {
            var result = await service.ValidateAppLoginAsync(username, incomingImei, ct);
            return result.IsSuccess ? Results.Ok(new { valid = result.Value }) : Results.BadRequest(new { error = result.Error });
        }).WithName("Telecom_ValidateAppLogin");

        MapBusinessLinesLegacyParityEndpoints(telecomGroup);
        MapBusinessSubLinesLegacyParityEndpoints(telecomGroup);
        TelecomEndpointsD01116MovilAccesoParity.Map(telecomGroup);

        return app;
    }
}