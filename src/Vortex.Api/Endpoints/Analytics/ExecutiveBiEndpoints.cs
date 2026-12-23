using System;
using System.Threading;
using FluentValidation;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Dtos;
using Vortex.Application.Features.SupportCopilot;
using Vortex.Application.Interfaces;
using Vortex.Application.Tenancy;
using Vortex.Common.Results;

namespace Vortex.Api.Endpoints.Analytics;

public static partial class ExecutiveBiEndpoints
{
    public static IEndpointRouteBuilder MapExecutiveBiEndpoints(this IEndpointRouteBuilder app)
    {
        var executiveBiGroup = app.MapGroup("/api/v1/executive-bi").WithTags("Executive BI & Control Tower");

        executiveBiGroup.MapGet("/summary", async (
            int? companyId,
            IExecutiveBiService service,
            ITenantContext tenantContext,
            CancellationToken ct) =>
        {
            var effectiveCompanyId = companyId ?? (tenantContext.CurrentCompanyId != 0 ? tenantContext.CurrentCompanyId : 1);
            var result = await service.GetExecutiveSummaryAsync(effectiveCompanyId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result);
        }).WithName("GetExecutiveSummary");

        executiveBiGroup.MapGet("/kpi-targets", async (
            int? companyId,
            int? year,
            IExecutiveBiService service,
            ITenantContext tenantContext,
            CancellationToken ct) =>
        {
            var effectiveCompanyId = companyId ?? (tenantContext.CurrentCompanyId != 0 ? tenantContext.CurrentCompanyId : 1);
            var result = await service.GetKpiTargetsAsync(effectiveCompanyId, year, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result);
        }).WithName("GetKpiTargets");

        executiveBiGroup.MapPost("/kpi-targets", async (
            int? companyId,
            CreateKpiTargetRequest request,
            IValidator<CreateKpiTargetRequest> validator,
            IExecutiveBiService service,
            ITenantContext tenantContext,
            CancellationToken ct) =>
        {
            var effectiveCompanyId = companyId ?? (tenantContext.CurrentCompanyId != 0 ? tenantContext.CurrentCompanyId : 1);
            var val = await validator.ValidateAsync(request, ct);
            if (!val.IsValid)
                return Results.BadRequest(Result<ExecutiveKpiTargetDto>.Failure(string.Join("; ", val.Errors.Select(e => e.ErrorMessage))));

            var result = await service.CreateKpiTargetAsync(effectiveCompanyId, request, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/executive-bi/kpi-targets/{result.Value.Id}", result.Value) : Results.BadRequest(result);
        }).WithName("CreateKpiTarget");

        executiveBiGroup.MapGet("/control-tower/alerts", async (
            int? companyId,
            bool? onlyActive,
            IExecutiveBiService service,
            ITenantContext tenantContext,
            CancellationToken ct) =>
        {
            var effectiveCompanyId = companyId ?? (tenantContext.CurrentCompanyId != 0 ? tenantContext.CurrentCompanyId : 1);
            var result = await service.GetControlTowerAlertsAsync(effectiveCompanyId, onlyActive ?? true, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result);
        }).WithName("GetControlTowerAlerts");

        executiveBiGroup.MapPost("/control-tower/alerts/{id:int}/resolve", async (
            int id,
            int? companyId,
            ResolveControlTowerAlertRequest request,
            IValidator<ResolveControlTowerAlertRequest> validator,
            IExecutiveBiService service,
            ITenantContext tenantContext,
            CancellationToken ct) =>
        {
            var effectiveCompanyId = companyId ?? (tenantContext.CurrentCompanyId != 0 ? tenantContext.CurrentCompanyId : 1);
            var adjustedRequest = request.AlertId == id ? request : request with { AlertId = id };
            var val = await validator.ValidateAsync(adjustedRequest, ct);
            if (!val.IsValid)
                return Results.BadRequest(Result<ControlTowerAlertDto>.Failure(string.Join("; ", val.Errors.Select(e => e.ErrorMessage))));

            var result = await service.ResolveControlTowerAlertAsync(effectiveCompanyId, adjustedRequest, tenantContext.CurrentUser, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result);
        }).WithName("ResolveControlTowerAlert");

        executiveBiGroup.MapGet("/financial-health", async (
            int? companyId,
            int? year,
            int? month,
            IExecutiveBiService service,
            ITenantContext tenantContext,
            CancellationToken ct) =>
        {
            var effectiveCompanyId = companyId ?? (tenantContext.CurrentCompanyId != 0 ? tenantContext.CurrentCompanyId : 1);
            var now = DateTime.UtcNow;
            var result = await service.GetFinancialHealthAsync(effectiveCompanyId, year ?? now.Year, month ?? now.Month, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result);
        }).WithName("GetExecutiveFinancialHealth");

        executiveBiGroup.MapGet("/fleet-utilization", async (
            int? companyId,
            IExecutiveBiService service,
            ITenantContext tenantContext,
            CancellationToken ct) =>
        {
            var effectiveCompanyId = companyId ?? (tenantContext.CurrentCompanyId != 0 ? tenantContext.CurrentCompanyId : 1);
            var result = await service.GetFleetUtilizationAsync(effectiveCompanyId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result);
        }).WithName("GetExecutiveFleetUtilization");

        executiveBiGroup.MapPost("/snapshots/calculate", async (
            int? companyId,
            int? year,
            int? month,
            IExecutiveBiService service,
            ITenantContext tenantContext,
            CancellationToken ct) =>
        {
            var effectiveCompanyId = companyId ?? (tenantContext.CurrentCompanyId != 0 ? tenantContext.CurrentCompanyId : 1);
            var now = DateTime.UtcNow;
            var result = await service.CalculatePeriodSnapshotsAsync(effectiveCompanyId, year ?? now.Year, month ?? now.Month, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result);
        }).WithName("CalculateKpiSnapshots");

        executiveBiGroup.MapGet("/support-copilot/dashboard", async (
            int? companyId,
            ICurrentUserContext userContext,
            IScreenSupportCopilotService copilotService,
            CancellationToken ct) =>
        {
            var effectiveCompanyId = companyId ?? userContext.CompanyId.GetValueOrDefault(1);
            var result = await copilotService.GetGovernanceDashboardMetricsAsync(effectiveCompanyId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result);
        }).WithName("GetSupportGovernanceDashboard");

        executiveBiGroup.MapGet("/support-copilot/settings", async (
            int? companyId,
            ICurrentUserContext userContext,
            IScreenSupportCopilotService copilotService,
            CancellationToken ct) =>
        {
            var effectiveCompanyId = companyId ?? userContext.CompanyId.GetValueOrDefault(1);
            var result = await copilotService.GetTenantCopilotSettingsAsync(effectiveCompanyId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result);
        }).WithName("GetTenantCopilotSettings");

        executiveBiGroup.MapPut("/support-copilot/settings", async (
            TenantCopilotSettingsDto request,
            IValidator<TenantCopilotSettingsDto> validator,
            ICurrentUserContext userContext,
            IScreenSupportCopilotService copilotService,
            CancellationToken ct) =>
        {
            var validation = await validator.ValidateAsync(request, ct);
            if (!validation.IsValid) return Results.ValidationProblem(validation.ToDictionary());

            var effectiveCompanyId = userContext.CompanyId.GetValueOrDefault(request.CompanyId);
            var result = await copilotService.UpdateTenantCopilotSettingsAsync(effectiveCompanyId, request with { CompanyId = effectiveCompanyId }, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result);
        }).WithName("UpdateTenantCopilotSettings");

        executiveBiGroup.MapGet("/goal-concepts/legacy/{id:int}", async (
            int id,
            IExecutiveBiService service,
            ITenantContext tenantContext,
            CancellationToken ct) =>
        {
            var result = await service.GetGoalConceptByIdLegacyAsync(id, tenantContext.CurrentCompanyId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound(new { error = result.Error });
        }).WithName("ExecutiveBi_GetGoalConceptLegacyById");

        executiveBiGroup.MapPost("/goal-concepts/legacy-save", async (
            SaveGoalConceptLegacyRequest request,
            IExecutiveBiService service,
            ITenantContext tenantContext,
            CancellationToken ct) =>
        {
            var result = await service.SaveGoalConceptLegacyAsync(tenantContext.CurrentCompanyId, request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("ExecutiveBi_SaveGoalConceptLegacy");

        executiveBiGroup.MapDelete("/goal-concepts/legacy/{id:int}", async (
            int id,
            string? user,
            IExecutiveBiService service,
            ITenantContext tenantContext,
            CancellationToken ct) =>
        {
            var result = await service.DeleteGoalConceptLegacyAsync(id, tenantContext.CurrentCompanyId, user ?? tenantContext.CurrentUser, ct);
            return result.IsSuccess ? Results.Ok(new { message = result.Value }) : Results.BadRequest(new { error = result.Error });
        }).WithName("ExecutiveBi_DeleteGoalConceptLegacy");

        MapCancellationReasonsLegacyParity(executiveBiGroup);
        MapD01120IdleUnitsWithoutTripsLegacyParity(executiveBiGroup);
        MapD01122AiAgentLegacyParity(executiveBiGroup);
        MapD01126ExecutiveAuditsLegacyParity(executiveBiGroup);
        MapSubLotD01133HoursOfServiceEldLegacyParity(executiveBiGroup);
        MapD01146WebControlManagerLegacyParity(executiveBiGroup);
        MapD01147UserWebControlManagerLegacyParity(executiveBiGroup);
        MapD01152CustodyCrmDashboardAndSatDownloadLegacyParity(executiveBiGroup);
        MapD01154AdjusterClaimDictamensLegacyParity(executiveBiGroup);
        MapD01155UvaAndTripDispersionLegacyParity(executiveBiGroup);
        MapD01160ExpenseReceiptsAndKpiChartsLegacyParity(executiveBiGroup);
        MapD01163InsuranceIndemnitiesAndNom068LegacyParity(executiveBiGroup);
        MapD01164YardUniformsInventoryLegacyParity(executiveBiGroup);
        MapD01167SatArt69BBlacklistLegacyParity(executiveBiGroup);
        MapD01168SatMetadataAndKpiMetricsLegacyParity(executiveBiGroup);
        MapD01169LogisticsTripModificationLegacyParity(executiveBiGroup);
        MapD01172ReplenishmentReleaseLegacyParity(executiveBiGroup);
        MapD01178VolumetricAndEngineCutLogsLegacyParity(executiveBiGroup);
        MapWave15ExecutiveBiOtherEndpoints(executiveBiGroup);
        MapWave17ExecutiveBiOtherEndpoints(executiveBiGroup);

        return app;
    }
}
