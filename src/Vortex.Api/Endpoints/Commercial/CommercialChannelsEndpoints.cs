using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Features.CommercialChannels.Dtos;
using Vortex.Application.Features.CommercialChannels.Services;

namespace Vortex.Api.Endpoints.Commercial;

public static partial class CommercialChannelsEndpoints
{
    public static IEndpointRouteBuilder MapCommercialChannelsEndpoints(this IEndpointRouteBuilder app)
    {
        var commercialChannelsGroup = app.MapGroup("/api/v1/commercial-channels")
            .WithTags("Commercial Channels, Executives, Returns, Remittances & Fleet Cards");

        commercialChannelsGroup.MapGet("/kpi-summary", async (
            ICommercialChannelsExecutiveService service,
            CancellationToken ct) =>
        {
            var result = await service.GetKpiSummaryAsync(ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("CommercialChannels_GetKpis");

        commercialChannelsGroup.MapGet("/channels", async (
            ICommercialChannelsExecutiveService service,
            CancellationToken ct) =>
        {
            var result = await service.GetSalesChannelsAsync(ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("CommercialChannels_GetChannels");

        commercialChannelsGroup.MapPost("/channels", async (
            [FromBody] CreateCommercialSalesChannelRequest request,
            ICommercialChannelsExecutiveService service,
            CancellationToken ct) =>
        {
            var result = await service.CreateSalesChannelAsync(request, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/commercial-channels/channels/{result.Value.Id}", result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("CommercialChannels_CreateChannel");

        commercialChannelsGroup.MapGet("/returns", async (
            ICommercialChannelsExecutiveService service,
            CancellationToken ct) =>
        {
            var result = await service.GetReturnReasonsAsync(ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("CommercialChannels_GetReturnReasons");

        commercialChannelsGroup.MapPost("/returns", async (
            [FromBody] CreateCommercialReturnReasonRequest request,
            ICommercialChannelsExecutiveService service,
            CancellationToken ct) =>
        {
            var result = await service.CreateReturnReasonAsync(request, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/commercial-channels/returns/{result.Value.Id}", result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("CommercialChannels_CreateReturnReason");

        commercialChannelsGroup.MapGet("/executives", async (
            ICommercialChannelsExecutiveService service,
            CancellationToken ct) =>
        {
            var result = await service.GetAccountExecutivesAsync(ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("CommercialChannels_GetExecutives");

        commercialChannelsGroup.MapPost("/executives", async (
            [FromBody] AssignAccountExecutiveRequest request,
            ICommercialChannelsExecutiveService service,
            CancellationToken ct) =>
        {
            var result = await service.AssignAccountExecutiveAsync(request, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/commercial-channels/executives/{result.Value.Id}", result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("CommercialChannels_AssignExecutive");

        commercialChannelsGroup.MapGet("/commission-agents", async (
            ICommercialChannelsExecutiveService service,
            CancellationToken ct) =>
        {
            var result = await service.GetCommissionAgentsAsync(ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("CommercialChannels_GetCommissionAgents");

        commercialChannelsGroup.MapPost("/commission-agents", async (
            [FromBody] RegisterCommissionAgentRequest request,
            ICommercialChannelsExecutiveService service,
            CancellationToken ct) =>
        {
            var result = await service.CreateCommissionAgentAsync(request, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/commercial-channels/commission-agents/{result.Value.Id}", result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("CommercialChannels_RegisterCommissionAgent");

        commercialChannelsGroup.MapGet("/remittances", async (
            ICommercialChannelsExecutiveService service,
            CancellationToken ct) =>
        {
            var result = await service.GetRemittancesAsync(ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("CommercialChannels_GetRemittances");

        commercialChannelsGroup.MapPost("/remittances", async (
            [FromBody] CreateRemittanceRequest request,
            ICommercialChannelsExecutiveService service,
            CancellationToken ct) =>
        {
            var result = await service.CreateRemittanceAsync(request, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/commercial-channels/remittances/{result.Value.Id}", result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("CommercialChannels_CreateRemittance");

        commercialChannelsGroup.MapGet("/fuel-cards", async (
            ICommercialChannelsExecutiveService service,
            CancellationToken ct) =>
        {
            var result = await service.GetFuelCardsAsync(ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("CommercialChannels_GetFuelCards");

        commercialChannelsGroup.MapPost("/fuel-cards", async (
            [FromBody] AssignFuelCardRequest request,
            ICommercialChannelsExecutiveService service,
            CancellationToken ct) =>
        {
            var result = await service.AssignFuelCardAsync(request, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/commercial-channels/fuel-cards/{result.Value.Id}", result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("CommercialChannels_AssignFuelCard");

        commercialChannelsGroup.MapGet("/weekly-kilometers", async (
            ICommercialChannelsExecutiveService service,
            CancellationToken ct) =>
        {
            var result = await service.GetWeeklyKilometersAsync(ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("CommercialChannels_GetWeeklyKilometers");

        commercialChannelsGroup.MapPost("/weekly-kilometers", async (
            [FromBody] LogWeeklyKilometersRequest request,
            ICommercialChannelsExecutiveService service,
            CancellationToken ct) =>
        {
            var result = await service.LogWeeklyKilometersAsync(request, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/commercial-channels/weekly-kilometers/{result.Value.Id}", result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("CommercialChannels_LogWeeklyKilometers");

        commercialChannelsGroup.MapGet("/operator-daily-sales", async (
            ICommercialChannelsExecutiveService service,
            CancellationToken ct) =>
        {
            var result = await service.GetOperatorDailySalesAsync(ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("CommercialChannels_GetOperatorDailySales");

        commercialChannelsGroup.MapGet("/business-units", async (
            ICommercialChannelsExecutiveService service,
            CancellationToken ct) =>
        {
            var result = await service.GetBusinessUnitPerformanceAsync(ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("CommercialChannels_GetBusinessUnits");

        commercialChannelsGroup.MapGet("/trainee-payroll", async (
            ICommercialChannelsExecutiveService service,
            CancellationToken ct) =>
        {
            var result = await service.GetTraineePayrollPeriodsAsync(ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("CommercialChannels_GetTraineePayroll");

        commercialChannelsGroup.MapPost("/trainee-payroll", async (
            [FromBody] CreateTraineePayrollPeriodRequest request,
            ICommercialChannelsExecutiveService service,
            CancellationToken ct) =>
        {
            var result = await service.CreateTraineePayrollPeriodAsync(request, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/commercial-channels/trainee-payroll/{result.Value.Id}", result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("CommercialChannels_CreateTraineePayroll");

        MapWeeklyKilometersLegacyParity(commercialChannelsGroup);
        MapExecutivesLegacyParity(commercialChannelsGroup);
        MapD01107ReturnTypesLegacyParity(commercialChannelsGroup);
        MapD01195CommissionAgentsReportLegacyParity(commercialChannelsGroup);

        return app;
    }
}
