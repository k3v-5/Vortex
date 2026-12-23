using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Features.AutomatedReportsBi.Dtos;
using Vortex.Application.Features.AutomatedReportsBi.Services;

namespace Vortex.Api.Endpoints.Analytics;

public static partial class AutomatedReportsBiEndpoints
{
    public static IEndpointRouteBuilder MapAutomatedReportsBiEndpoints(this IEndpointRouteBuilder app)
    {
        var automatedReportsBiPhase194Group = app.MapGroup("/api/v1/automated-reports-bi")
            .WithTags("Reportes Automáticos, BI, Gráficas y Notificaciones");

        automatedReportsBiPhase194Group.MapGet("/kpis", async (
            IAutomatedReportsBiService service,
            CancellationToken ct) =>
        {
            var result = await service.GetKpisAsync(ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("AutomatedReportsBi_GetKpis");

        automatedReportsBiPhase194Group.MapGet("/schedules", async (
            IAutomatedReportsBiService service,
            CancellationToken ct) =>
        {
            var result = await service.GetActiveSchedulesAsync(ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("AutomatedReportsBi_GetSchedules");

        automatedReportsBiPhase194Group.MapPost("/schedules", async (
            [FromBody] CreateAutomatedReportScheduleRequest request,
            IAutomatedReportsBiService service,
            CancellationToken ct) =>
        {
            var result = await service.CreateScheduleAsync(request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("AutomatedReportsBi_CreateSchedule");

        automatedReportsBiPhase194Group.MapPut("/schedules", async (
            [FromBody] UpdateAutomatedReportScheduleRequest request,
            IAutomatedReportsBiService service,
            CancellationToken ct) =>
        {
            var result = await service.UpdateScheduleAsync(request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("AutomatedReportsBi_UpdateSchedule");

        automatedReportsBiPhase194Group.MapGet("/schedules/{id:int}", async (
            int id,
            IAutomatedReportsBiService service,
            CancellationToken ct) =>
        {
            var result = await service.GetScheduleByIdAsync(id, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("AutomatedReportsBi_GetScheduleById");

        automatedReportsBiPhase194Group.MapPost("/schedules/{id:int}/trigger", async (
            int id,
            IAutomatedReportsBiService service,
            CancellationToken ct) =>
        {
            var result = await service.TriggerScheduleExecutionAsync(id, ct);
            return result.IsSuccess ? Results.Ok(new { success = result.Value }) : Results.BadRequest(new { error = result.Error });
        }).WithName("AutomatedReportsBi_TriggerSchedule");

        automatedReportsBiPhase194Group.MapDelete("/schedules/{id:int}", async (
            int id,
            IAutomatedReportsBiService service,
            CancellationToken ct) =>
        {
            var result = await service.DeleteScheduleAsync(id, ct);
            return result.IsSuccess ? Results.Ok(new { success = result.Value }) : Results.BadRequest(new { error = result.Error });
        }).WithName("AutomatedReportsBi_DeleteSchedule");

        automatedReportsBiPhase194Group.MapPost("/async-reports/enqueue", async (
            [FromBody] EnqueueAsyncReportRequest request,
            IAutomatedReportsBiService service,
            CancellationToken ct) =>
        {
            var result = await service.EnqueueAsyncReportAsync(request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("AutomatedReportsBi_EnqueueAsync");

        automatedReportsBiPhase194Group.MapGet("/async-reports", async (
            IAutomatedReportsBiService service,
            CancellationToken ct) =>
        {
            var result = await service.GetAsyncReportQueueAsync(ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("AutomatedReportsBi_GetAsyncQueue");

        automatedReportsBiPhase194Group.MapGet("/async-reports/{id:int}", async (
            int id,
            IAutomatedReportsBiService service,
            CancellationToken ct) =>
        {
            var result = await service.GetAsyncReportStatusAsync(id, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("AutomatedReportsBi_GetAsyncStatus");

        automatedReportsBiPhase194Group.MapPost("/async-reports/{id:int}/cancel", async (
            int id,
            IAutomatedReportsBiService service,
            CancellationToken ct) =>
        {
            var result = await service.CancelAsyncReportAsync(id, ct);
            return result.IsSuccess ? Results.Ok(new { success = result.Value }) : Results.BadRequest(new { error = result.Error });
        }).WithName("AutomatedReportsBi_CancelAsync");

        automatedReportsBiPhase194Group.MapGet("/dashboard-groups", async (
            IAutomatedReportsBiService service,
            CancellationToken ct) =>
        {
            var result = await service.GetDashboardGroupsAsync(ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("AutomatedReportsBi_GetDashboardGroups");

        automatedReportsBiPhase194Group.MapPost("/dashboard-groups", async (
            [FromBody] CreateGraphicDashboardGroupRequest request,
            IAutomatedReportsBiService service,
            CancellationToken ct) =>
        {
            var result = await service.CreateDashboardGroupAsync(request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("AutomatedReportsBi_CreateDashboardGroup");

        automatedReportsBiPhase194Group.MapPost("/dashboard-items", async (
            [FromBody] CreateGraphicDashboardItemRequest request,
            IAutomatedReportsBiService service,
            CancellationToken ct) =>
        {
            var result = await service.CreateDashboardItemAsync(request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("AutomatedReportsBi_AddDashboardItem");

        automatedReportsBiPhase194Group.MapGet("/dashboard-items/group/{groupId:int}", async (
            int groupId,
            IAutomatedReportsBiService service,
            CancellationToken ct) =>
        {
            var result = await service.GetDashboardItemsByGroupAsync(groupId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("AutomatedReportsBi_GetDashboardItemsByGroup");

        automatedReportsBiPhase194Group.MapGet("/metrics", async (
            IAutomatedReportsBiService service,
            CancellationToken ct) =>
        {
            var result = await service.GetMetricsAsync(ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("AutomatedReportsBi_GetMetrics");

        automatedReportsBiPhase194Group.MapPost("/metrics", async (
            [FromBody] CreateAnalyticsMetricRequest request,
            IAutomatedReportsBiService service,
            CancellationToken ct) =>
        {
            var result = await service.CreateMetricAsync(request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("AutomatedReportsBi_CreateMetric");

        automatedReportsBiPhase194Group.MapPut("/metrics", async (
            [FromBody] UpdateAnalyticsMetricRequest request,
            IAutomatedReportsBiService service,
            CancellationToken ct) =>
        {
            var result = await service.UpdateMetricAsync(request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("AutomatedReportsBi_UpdateMetric");

        automatedReportsBiPhase194Group.MapGet("/metrics/legacy/{id:int}", async (
            int id,
            IAutomatedReportsBiService service,
            CancellationToken ct) =>
        {
            var result = await service.GetKpiMetricConceptByIdLegacyAsync(id, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound(new { error = result.Error });
        }).WithName("AutomatedReportsBi_GetMetricLegacyById");

        automatedReportsBiPhase194Group.MapPost("/metrics/legacy-save", async (
            [FromBody] SaveKpiMetricConceptLegacyRequest request,
            IAutomatedReportsBiService service,
            CancellationToken ct) =>
        {
            var result = await service.SaveKpiMetricConceptLegacyAsync(request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("AutomatedReportsBi_SaveMetricLegacy");

        automatedReportsBiPhase194Group.MapDelete("/metrics/legacy/{id:int}", async (
            int id,
            [FromQuery] string? user,
            IAutomatedReportsBiService service,
            CancellationToken ct) =>
        {
            var result = await service.DeleteKpiMetricConceptLegacyAsync(id, user, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("AutomatedReportsBi_DeleteMetricLegacy");

        automatedReportsBiPhase194Group.MapPost("/outbox", async (
            [FromBody] QueueNotificationMessageRequest request,
            IAutomatedReportsBiService service,
            CancellationToken ct) =>
        {
            var result = await service.QueueNotificationAsync(request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("AutomatedReportsBi_QueueNotification");

        automatedReportsBiPhase194Group.MapGet("/outbox", async (
            string? status,
            IAutomatedReportsBiService service,
            CancellationToken ct) =>
        {
            var result = await service.GetOutboxMessagesAsync(status, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("AutomatedReportsBi_GetOutboxMessages");

        automatedReportsBiPhase194Group.MapPost("/outbox/{id:int}/retry", async (
            int id,
            IAutomatedReportsBiService service,
            CancellationToken ct) =>
        {
            var result = await service.RetryFailedNotificationAsync(id, ct);
            return result.IsSuccess ? Results.Ok(new { success = result.Value }) : Results.BadRequest(new { error = result.Error });
        }).WithName("AutomatedReportsBi_RetryNotification");

        automatedReportsBiPhase194Group.MapPost("/bi/query", async (
            [FromBody] ExecuteBiInsightQueryRequest request,
            IAutomatedReportsBiService service,
            CancellationToken ct) =>
        {
            var result = await service.ProcessBiQueryAsync(request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("AutomatedReportsBi_ExecuteBiQuery");

        automatedReportsBiPhase194Group.MapGet("/bi/recent", async (
            IAutomatedReportsBiService service,
            CancellationToken ct) =>
        {
            var result = await service.GetRecentBiQueriesAsync(ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("AutomatedReportsBi_GetRecentBiQueries");

        MapGenericReportBuilderParity(automatedReportsBiPhase194Group);
        MapAutomaticReportsLegacyParity(automatedReportsBiPhase194Group);
        MapD01121GraphicGroupsLegacyParity(automatedReportsBiPhase194Group);
        MapWave02GenericAndAiReportsLegacyParity(automatedReportsBiPhase194Group);
        MapWave04AsyncReportsEndpoints(automatedReportsBiPhase194Group);
        MapWave13ReportsPickEndpoints(automatedReportsBiPhase194Group);

        return app;
    }
}
