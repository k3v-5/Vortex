using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Features.AutomatedReportsBi.Dtos;
using Vortex.Common.Results;

namespace Vortex.Application.Features.AutomatedReportsBi.Services;

public partial interface IAutomatedReportsBiService
{

    Task<Result<AutomatedReportScheduleDto>> CreateScheduleAsync(CreateAutomatedReportScheduleRequest request, CancellationToken ct = default);
    Task<Result<AutomatedReportScheduleDto>> UpdateScheduleAsync(UpdateAutomatedReportScheduleRequest request, CancellationToken ct = default);
    Task<Result<AutomatedReportScheduleDto>> GetScheduleByIdAsync(int id, CancellationToken ct = default);
    Task<Result<IReadOnlyList<AutomatedReportScheduleDto>>> GetActiveSchedulesAsync(CancellationToken ct = default);
    Task<Result<bool>> TriggerScheduleExecutionAsync(int id, CancellationToken ct = default);
    Task<Result<bool>> DeleteScheduleAsync(int id, CancellationToken ct = default);

    Task<Result<AsyncReportExecutionRequestDto>> EnqueueAsyncReportAsync(EnqueueAsyncReportRequest request, CancellationToken ct = default);
    Task<Result<AsyncReportExecutionRequestDto>> GetAsyncReportStatusAsync(int id, CancellationToken ct = default);
    Task<Result<IReadOnlyList<AsyncReportExecutionRequestDto>>> GetAsyncReportQueueAsync(CancellationToken ct = default);
    Task<Result<bool>> CancelAsyncReportAsync(int id, CancellationToken ct = default);

    Task<Result<GraphicDashboardGroupDto>> CreateDashboardGroupAsync(CreateGraphicDashboardGroupRequest request, CancellationToken ct = default);
    Task<Result<IReadOnlyList<GraphicDashboardGroupDto>>> GetDashboardGroupsAsync(CancellationToken ct = default);
    Task<Result<GraphicDashboardItemDto>> CreateDashboardItemAsync(CreateGraphicDashboardItemRequest request, CancellationToken ct = default);
    Task<Result<IReadOnlyList<GraphicDashboardItemDto>>> GetDashboardItemsByGroupAsync(int groupId, CancellationToken ct = default);

    Task<Result<AnalyticsMetricDefinitionDto>> CreateMetricAsync(CreateAnalyticsMetricRequest request, CancellationToken ct = default);
    Task<Result<AnalyticsMetricDefinitionDto>> UpdateMetricAsync(UpdateAnalyticsMetricRequest request, CancellationToken ct = default);
    Task<Result<IReadOnlyList<AnalyticsMetricDefinitionDto>>> GetMetricsAsync(CancellationToken ct = default);

    Task<Result<NotificationOutboxMessageDto>> QueueNotificationAsync(QueueNotificationMessageRequest request, CancellationToken ct = default);
    Task<Result<IReadOnlyList<NotificationOutboxMessageDto>>> GetOutboxMessagesAsync(string? status = null, CancellationToken ct = default);
    Task<Result<bool>> RetryFailedNotificationAsync(int id, CancellationToken ct = default);

    Task<Result<BusinessIntelligenceInsightQueryDto>> ProcessBiQueryAsync(ExecuteBiInsightQueryRequest request, CancellationToken ct = default);
    Task<Result<IReadOnlyList<BusinessIntelligenceInsightQueryDto>>> GetRecentBiQueriesAsync(CancellationToken ct = default);

    Task<Result<AutomatedReportsBiKpisDto>> GetKpisAsync(CancellationToken ct = default);
    Task<Result<KpiMetricConceptLegacyDto>> GetKpiMetricConceptByIdLegacyAsync(int id, CancellationToken ct = default);
    Task<Result<KpiMetricConceptLegacyDto>> SaveKpiMetricConceptLegacyAsync(SaveKpiMetricConceptLegacyRequest request, CancellationToken ct = default);
    Task<Result<KpiMetricConceptLegacyDto>> DeleteKpiMetricConceptLegacyAsync(int id, string? user, CancellationToken ct = default);

    Task<Result<IReadOnlyList<Vortex.Application.Dtos.GenericReportDefinitionDto>>> ListGenericReportsLegacyAsync(int companyId, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.GenericReportDefinitionDto>> GetGenericReportByIdLegacyAsync(int companyId, int id, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.ProcedureMetadataPreviewDto>> InspectProcedureSignatureSafeAsync(int companyId, string procedureName, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.GenericReportDefinitionDto>> SaveGenericReportLegacyAsync(int companyId, Vortex.Application.Dtos.SaveGenericReportLegacyRequest request, string user, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.GenericReportDefinitionDto>> UpdateGenericReportParamsLegacyAsync(int companyId, int id, Vortex.Application.Dtos.UpdateGenericReportParamsRequest request, string user, CancellationToken ct = default);
    Task<Result<string>> DeleteGenericReportLegacyAsync(int companyId, int id, string user, CancellationToken ct = default);

    Task<Result<Vortex.Application.Dtos.AutomaticReportScheduleLegacyDto>> GetAutomaticReportV1LegacyByIdAsync(int companyId, int id, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.AutomaticReportScheduleLegacyDto>> SaveAutomaticReportV1LegacyAsync(int companyId, Vortex.Application.Dtos.SaveAutomaticReportV1Request request, string user, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.AutomaticReportRelationDto>> AddAutomaticReportRelationLegacyAsync(int companyId, Vortex.Application.Dtos.AddAutomaticReportRelationRequest request, string user, CancellationToken ct = default);
    Task<Result<string>> RemoveAutomaticReportRelationLegacyAsync(int companyId, int relationId, string user, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.AutomaticReportScheduleSlotDto>> AddAutomaticReportSlotLegacyAsync(int companyId, Vortex.Application.Dtos.AddAutomaticReportSlotRequest request, string user, CancellationToken ct = default);
    Task<Result<string>> RemoveAutomaticReportSlotLegacyAsync(int companyId, int slotId, string user, CancellationToken ct = default);
    Task<Result<string>> DeleteAutomaticReportLegacyAsync(int companyId, int id, string user, CancellationToken ct = default);

    Task<Result<Vortex.Application.Dtos.AutomaticReportV2CatalogsDto>> GetAutomaticReportV2CatalogsLegacyAsync(int companyId, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.AutomaticReportScheduleLegacyDto>> GetAutomaticReportV2LegacyByIdAsync(int companyId, int id, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.AutomaticReportScheduleLegacyDto>> SaveAutomaticReportV2LegacyAsync(int companyId, Vortex.Application.Dtos.SaveAutomaticReportV2Request request, string user, CancellationToken ct = default);
    Task<Result<IReadOnlyList<Vortex.Application.Dtos.AutomaticReportColumnSettingDto>>> ListAutomaticReportColumnsLegacyAsync(int companyId, int scheduleId, string reportType, CancellationToken ct = default);
    Task<Result<IReadOnlyList<Vortex.Application.Dtos.AutomaticReportColumnSettingDto>>> MoveAutomaticReportColumnOrderLegacyAsync(int companyId, Vortex.Application.Dtos.MoveReportColumnOrderRequest request, string user, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.AutomaticReportColumnSettingDto>> UpdateAutomaticReportColumnShowLegacyAsync(int companyId, Vortex.Application.Dtos.UpdateReportColumnShowRequest request, string user, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.AutomaticReportColumnSettingDto>> UpdateAutomaticReportColumnAliasLegacyAsync(int companyId, Vortex.Application.Dtos.UpdateReportColumnAliasRequest request, string user, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.AutomaticReportScheduleLegacyDto>> LinkGenericReportToAutomaticReportLegacyAsync(int companyId, Vortex.Application.Dtos.LinkGenericReportRequest request, string user, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.AutomaticReportGenericParamValueDto>> SaveAutomaticReportGenericParamLegacyAsync(int companyId, Vortex.Application.Dtos.SaveGenericReportParamValueRequest request, string user, CancellationToken ct = default);

    Task<Result<IReadOnlyList<Vortex.Application.Dtos.GraphicGroupAdminDto>>> ListGraphicGroupsAdminLegacyAsync(int companyId, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.GraphicGroupAdminDto>> GetGraphicGroupAdminByIdLegacyAsync(int companyId, int id, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.GraphicGroupAdminDto>> SaveGraphicGroupAdminLegacyAsync(int companyId, Vortex.Application.Dtos.SaveGraphicGroupAdminRequest request, string user, CancellationToken ct = default);
    Task<Result<string>> DeleteGraphicGroupAdminLegacyAsync(int companyId, int id, string user, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.GraphicGroupDualListDto>> GetGraphicGroupChartsDualListLegacyAsync(int companyId, int groupId, string? universeFilter = null, string? assignedFilter = null, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.BatchGraphicGroupAssignmentResponseDto>> AssignChartsToGraphicGroupLegacyAsync(int companyId, Vortex.Application.Dtos.BatchGraphicGroupAssignmentRequest request, bool assignAll, string user, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.BatchGraphicGroupAssignmentResponseDto>> RemoveChartsFromGraphicGroupLegacyAsync(int companyId, Vortex.Application.Dtos.BatchGraphicGroupAssignmentRequest request, bool removeAll, string user, CancellationToken ct = default);

    // Wave 2 (L1147 brwReportesGenericos.aspx & L1148 brwreportesia.aspx)
    Task<Result<Vortex.Application.Features.AutomatedReportsBi.Dtos.GenericReportRunnerConfigWave02Dto>> GetGenericReportRunnerConfigWave02Async(int companyId, int reportId, CancellationToken ct = default);
    Task<Result<Vortex.Application.Features.AutomatedReportsBi.Dtos.ExecuteGenericReportChartWave02Response>> ExecuteGenericReportAndChartWave02Async(int companyId, Vortex.Application.Features.AutomatedReportsBi.Dtos.ExecuteGenericReportChartWave02Request request, CancellationToken ct = default);
    Task<Result<Vortex.Application.Features.AutomatedReportsBi.Dtos.ExecuteAiReportQueryWave02Response>> ExecuteAiReportQueryWave02Async(int companyId, Vortex.Application.Features.AutomatedReportsBi.Dtos.ExecuteAiReportQueryWave02Request request, CancellationToken ct = default);

    // Wave 4 (L1207 brwSolicitudReportesAsincronos.aspx)
    Task<Result<Vortex.Application.Dtos.AsyncReportsQueueWave04ResponseDto>> GetAsyncReportsQueueWave04Async(int companyId, string? status = null, string? search = null, System.DateTime? fromUtc = null, System.DateTime? toUtc = null, CancellationToken ct = default);
}
