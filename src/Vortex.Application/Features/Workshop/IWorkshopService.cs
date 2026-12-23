using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Common.Results;

namespace Vortex.Application.Features.Workshop;

public partial interface IWorkshopService
{

    Task<Result<MaintenanceRoutinePlanDto>> CreateRoutinePlanAsync(CreateMaintenanceRoutinePlanRequest request, int? companyId = null, CancellationToken ct = default);
    Task<Result<IReadOnlyList<MaintenanceRoutinePlanDto>>> GetRoutinePlansAsync(int? companyId = null, CancellationToken ct = default);
    Task<Result<MaintenanceRoutinePlanDto>> GetRoutinePlanByIdAsync(int id, int? companyId = null, CancellationToken ct = default);

    Task<Result<WorkshopStandardTaskDto>> CreateStandardTaskAsync(CreateWorkshopStandardTaskRequest request, int? companyId = null, CancellationToken ct = default);
    Task<Result<IReadOnlyList<WorkshopStandardTaskDto>>> GetStandardTasksAsync(int? companyId = null, int? routinePlanId = null, CancellationToken ct = default);
    Task<Result<WorkshopStandardTaskDto>> GetStandardTaskByIdAsync(int id, int? companyId = null, CancellationToken ct = default);
    Task<Result<WorkshopStandardTaskDto>> UpdateStandardTaskAsync(int id, UpdateWorkshopStandardTaskRequest request, int? companyId = null, CancellationToken ct = default);
    Task<Result<bool>> DeleteStandardTaskAsync(int id, int? companyId = null, CancellationToken ct = default);

    Task<Result<WorkshopAppointmentDto>> CreateAppointmentAsync(CreateWorkshopAppointmentRequest request, int? companyId = null, CancellationToken ct = default);
    Task<Result<IReadOnlyList<WorkshopAppointmentDto>>> GetAppointmentsAsync(int? companyId = null, CancellationToken ct = default);
    Task<Result<WorkshopAppointmentDto>> UpdateAppointmentStatusAsync(int id, UpdateWorkshopAppointmentStatusRequest request, int? companyId = null, CancellationToken ct = default);

    Task<Result<ExternalWorkshopOrderDto>> CreateExternalOrderAsync(CreateExternalWorkshopOrderRequest request, int? companyId = null, CancellationToken ct = default);
    Task<Result<IReadOnlyList<ExternalWorkshopOrderDto>>> GetExternalOrdersAsync(int? companyId = null, CancellationToken ct = default);
    Task<Result<ExternalWorkshopOrderDto>> GetExternalOrderByIdAsync(int id, int? companyId = null, CancellationToken ct = default);
    Task<Result<ExternalWorkshopOrderDto>> AuthorizeExternalOrderAsync(int id, AuthorizeExternalWorkshopOrderRequest request, int? companyId = null, CancellationToken ct = default);
    Task<Result<ExternalWorkshopOrderDto>> ReceiveExternalOrderAsync(int id, ReceiveExternalWorkshopOrderRequest request, int? companyId = null, CancellationToken ct = default);

    Task<Result<WorkshopMechanicTimeLogDto>> StartTaskTimeLogAsync(StartWorkshopTaskTimeLogRequest request, int? companyId = null, CancellationToken ct = default);
    Task<Result<WorkshopMechanicTimeLogDto>> FinishTaskTimeLogAsync(int id, FinishWorkshopTaskTimeLogRequest request, int? companyId = null, CancellationToken ct = default);
    Task<Result<IReadOnlyList<WorkshopMechanicTimeLogDto>>> GetActiveTimeLogsAsync(int? companyId = null, CancellationToken ct = default);

    Task<Result<WorkshopDashboardSummaryDto>> GetDashboardSummaryAsync(int? companyId = null, CancellationToken ct = default);

    Task<Result<IReadOnlyList<WorkshopTechnicianHelperDto>>> GetTechnicianHelpersAsync(int leadTechnicianId, int? companyId = null, CancellationToken ct = default);
    Task<Result<WorkshopTechnicianHelperDto>> AssignTechnicianHelperAsync(AssignWorkshopHelperRequest request, int? companyId = null, string? user = null, CancellationToken ct = default);
    Task<Result<bool>> RemoveTechnicianHelperAssignmentAsync(int id, int? companyId = null, string? user = null, CancellationToken ct = default);

    Task<Result<Vortex.Application.Dtos.MaintenanceCatalogLegacyDto>> GetMaintenanceCatalogLegacyByIdAsync(int companyId, int id, CancellationToken ct = default);
    Task<Result<IReadOnlyList<Vortex.Application.Dtos.MaintenanceCatalogLegacyDto>>> ListMaintenanceCatalogsLegacyAsync(int companyId, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.MaintenanceCatalogLegacyDto>> SaveMaintenanceCatalogLegacyAsync(int companyId, Vortex.Application.Dtos.SaveMaintenanceCatalogLegacyRequest request, string user, CancellationToken ct = default);
    Task<Result<string>> DeleteMaintenanceCatalogLegacyAsync(int companyId, int id, string user, CancellationToken ct = default);

    Task<Result<Vortex.Application.Dtos.RecoveredWorkshopMaterialDto>> RegisterRecoveredMaterialLegacyAsync(int companyId, Vortex.Application.Dtos.RegisterRecoveredMaterialRequest request, string user, CancellationToken ct = default);
    Task<Result<IReadOnlyList<Vortex.Application.Dtos.RecoveredWorkshopMaterialDto>>> ListRecoveredMaterialsLegacyAsync(int companyId, int? warehouseId = null, CancellationToken ct = default);

    Task<Result<Vortex.Application.Dtos.WorkshopMechanicalSystemOperationResultDto>> SaveWorkshopMechanicalSystemLegacyAsync(Vortex.Application.Dtos.SaveWorkshopMechanicalSystemLegacyDto request, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.WorkshopMechanicalSystemLegacyDto>> GetWorkshopMechanicalSystemByIdLegacyAsync(int companyId, int id, CancellationToken ct = default);
    Task<Result<string>> DeleteWorkshopMechanicalSystemLegacyAsync(int companyId, int id, string user, CancellationToken ct = default);

    Task<Result<Vortex.Application.Dtos.WorkshopMaintenanceTaskOperationResultDto>> SaveWorkshopMaintenanceTaskLegacyAsync(Vortex.Application.Dtos.SaveWorkshopMaintenanceTaskLegacyDto request, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.WorkshopMaintenanceTaskLegacyDto>> GetWorkshopMaintenanceTaskByIdLegacyAsync(int companyId, int id, CancellationToken ct = default);
    Task<Result<string>> DeleteWorkshopMaintenanceTaskLegacyAsync(int companyId, int id, string user, CancellationToken ct = default);

    Task<Result<Vortex.Application.Dtos.WorkshopPreventiveTaskOperationResultDto>> SaveWorkshopPreventiveTaskLegacyAsync(Vortex.Application.Dtos.SaveWorkshopPreventiveTaskLegacyDto request, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.WorkshopPreventiveTaskLegacyDto>> GetWorkshopPreventiveTaskByIdLegacyAsync(int companyId, int id, CancellationToken ct = default);
    Task<Result<string>> DeleteWorkshopPreventiveTaskLegacyAsync(int companyId, int id, string user, CancellationToken ct = default);
    Task<Result<IReadOnlyList<Vortex.Application.Dtos.WorkshopTaskActionDetailLegacyDto>>> ListWorkshopTaskActionDetailsLegacyAsync(int companyId, int taskId, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.WorkshopTaskActionDetailLegacyDto>> AddWorkshopTaskActionDetailLegacyAsync(Vortex.Application.Dtos.SaveWorkshopTaskActionDetailLegacyDto request, CancellationToken ct = default);
    Task<Result<string>> DeleteWorkshopTaskActionDetailLegacyAsync(int companyId, int detailId, string user, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.ReopenWorkshopOrderResultDto>> ReopenWorkshopOrderLegacyAsync(Vortex.Application.Dtos.ReopenWorkshopOrderLegacyDto request, CancellationToken ct = default);

    Task<Result<bool>> ValidatePreviousMaintenanceOdometerKmLegacyAsync(int companyId, Vortex.Application.Dtos.ValidateOdometerKmRequest request, CancellationToken ct = default);
    Task<Result<string>> ReopenMaintenanceOrderLegacyAsync(int companyId, Vortex.Application.Dtos.ReopenMaintenanceOrderRequest request, string user, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.BaseMaintenanceOrderLegacyDto>> SaveBaseMaintenanceOrderLegacyAsync(int companyId, Vortex.Application.Dtos.SaveBaseMaintenanceOrderLegacyRequest request, string user, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.BaseMaintenanceOrderLegacyDto>> GetBaseMaintenanceOrderByIdLegacyAsync(int companyId, int id, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.AppointmentWorkOrderLinkLegacyDto>> CreateMaintenanceOrderFromAppointmentLegacyAsync(int companyId, Vortex.Application.Dtos.CreateOrderFromAppointmentLegacyRequest request, string user, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.AppointmentWorkOrderLinkLegacyDto>> GetAppointmentWorkOrderLinkByIdLegacyAsync(int companyId, int id, CancellationToken ct = default);

    Task<Result<IReadOnlyList<Vortex.Application.Dtos.FleetUnitSubTypeItemDto>>> ListUnitSubTypesForServiceRequestLegacyAsync(int companyId, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.FleetUnitSubTypeItemDto>> SaveUnitSubTypeForServiceRequestLegacyAsync(int companyId, Vortex.Application.Dtos.SaveFleetUnitSubTypeRequest request, string user, CancellationToken ct = default);
    Task<Result<IReadOnlyList<Vortex.Application.Dtos.TrailerBoxLineItemDto>>> ListTrailerBoxLinesLegacyAsync(int companyId, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.TrailerBoxLineItemDto>> SaveTrailerBoxLineLegacyAsync(int companyId, Vortex.Application.Dtos.SaveTrailerBoxLineRequest request, string user, CancellationToken ct = default);
    Task<Result<IReadOnlyList<Vortex.Application.Dtos.AvailableTrailerPickDto>>> FindAvailableTrailersForServiceLegacyAsync(int companyId, string? filter = null, string? containerLine = null, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.ServicePlacementRequestDto>> SaveServicePlacementRequestLegacyAsync(int companyId, Vortex.Application.Dtos.SaveServicePlacementRequestLegacy request, string user, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.ServicePlacementRequestDto>> GetServicePlacementRequestByIdLegacyAsync(int companyId, int id, CancellationToken ct = default);
    Task<Result<IReadOnlyList<Vortex.Application.Dtos.ServicePlacementRequestDto>>> PickServicePlacementRequestsLegacyAsync(int companyId, string? filter = null, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.ServicePlacementRequestDto>> PlaceServiceRequestLegacyAsync(int companyId, int id, Vortex.Application.Dtos.PlaceServiceRequestPayload payload, string user, CancellationToken ct = default);
    Task<Result<string>> DeleteServicePlacementRequestLegacyAsync(int companyId, int id, string user, CancellationToken ct = default);
    Task<Result<IReadOnlyList<Vortex.Application.Dtos.ServicePlacementRequestDto>>> ReplicateServicePlacementRequestLegacyAsync(int companyId, int id, Vortex.Application.Dtos.ReplicateServicePlacementRequestPayload payload, string user, CancellationToken ct = default);

    Task<Result<IReadOnlyList<Vortex.Application.Dtos.WorkshopBaseOptionDto>>> ListOperatingBasesForWorkshopLegacyAsync(int companyId, CancellationToken ct = default);
    Task<Result<IReadOnlyList<Vortex.Application.Dtos.WorkshopFacilityLegacyDto>>> ListWorkshopFacilitiesLegacyAsync(int companyId, string? filter = null, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.WorkshopFacilityLegacyDto>> GetWorkshopFacilityByIdLegacyAsync(int companyId, int id, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.WorkshopFacilityLegacyDto>> SaveWorkshopFacilityLegacyAsync(int companyId, Vortex.Application.Dtos.SaveWorkshopFacilityLegacyRequest request, string user, CancellationToken ct = default);
    Task<Result<string>> DeleteWorkshopFacilityLegacyAsync(int companyId, int id, string user, CancellationToken ct = default);

    Task<Result<IReadOnlyList<Vortex.Application.Dtos.WorkshopTaskClassificationOptionDto>>> ListWorkshopTaskClassificationsDropdownLegacyAsync(int companyId, CancellationToken ct = default);
    Task<Result<IReadOnlyList<Vortex.Application.Dtos.WorkshopSimpleTaskLegacyDto>>> ListWorkshopSimpleTasksLegacyAsync(int companyId, string? filter = null, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.WorkshopSimpleTaskLegacyDto>> GetWorkshopSimpleTaskByIdLegacyAsync(int companyId, int id, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.WorkshopSimpleTaskLegacyDto>> SaveWorkshopSimpleTaskLegacyAsync(int companyId, Vortex.Application.Dtos.SaveWorkshopSimpleTaskLegacyRequest request, string user, CancellationToken ct = default);
    Task<Result<string>> DeleteWorkshopSimpleTaskLegacyAsync(int companyId, int id, string user, CancellationToken ct = default);

    Task<Result<IReadOnlyList<Vortex.Application.Dtos.MachineryTaskCatalogDto>>> ListMachineryTasksLegacyAsync(int companyId, string? filter = null, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.MachineryTaskCatalogDto>> GetMachineryTaskByIdLegacyAsync(int companyId, int id, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.MachineryTaskCatalogDto>> SaveMachineryTaskLegacyAsync(int companyId, Vortex.Application.Dtos.SaveMachineryTaskLegacyRequest request, string user, CancellationToken ct = default);
    Task<Result<string>> DeleteMachineryTaskLegacyAsync(int companyId, int id, string user, CancellationToken ct = default);

    Task<Result<IReadOnlyList<Vortex.Application.Dtos.ServiceTypeCatalogLegacyDto>>> ListServiceTypesLegacyAsync(int companyId, string? filtro = null, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.ServiceTypeCatalogLegacyDto>> GetServiceTypeLegacyByIdAsync(int companyId, int id, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.ServiceTypeCatalogLegacyDto>> SaveServiceTypeLegacyAsync(int companyId, Vortex.Application.Dtos.SaveServiceTypeCatalogLegacyRequest request, string user, CancellationToken ct = default);
    Task<Result<string>> DeleteServiceTypeLegacyAsync(int companyId, int id, string user, CancellationToken ct = default);

    Task<Result<Vortex.Application.Dtos.ActionPlanKanbanBoardDto>> GetActionPlanKanbanBoardLegacyAsync(int companyId, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.ActionPlanKanbanCardDto>> CreateActionPlanKanbanCardLegacyAsync(int companyId, Vortex.Application.Dtos.CreateActionPlanKanbanCardRequest request, string user, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.ActionPlanKanbanCardDto>> TransitionActionPlanKanbanCardLegacyAsync(int companyId, Vortex.Application.Dtos.TransitionActionPlanKanbanCardRequest request, string user, CancellationToken ct = default);
    Task<Result<IReadOnlyList<Vortex.Application.Dtos.FixedAssetTemplateBrowserRowDto>>> ListFixedAssetTemplatesBrowserLegacyAsync(int companyId, string? filtro = null, string? assetType = null, string? status = null, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.FixedAssetTemplateBrowserRowDto>> SaveFixedAssetTemplateLegacyAsync(int companyId, Vortex.Application.Dtos.SaveFixedAssetTemplateRequest request, string user, CancellationToken ct = default);

    Task<Result<IReadOnlyList<Vortex.Application.Dtos.DollyMaintenanceAlertRowDto>>> ListDollyMaintenanceAlertsLegacyAsync(int companyId, string? dollyNumber = null, string? operationalStatus = null, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.DollyMaintenanceAlertRowDto>> ResolveDollyMaintenanceAlertLegacyAsync(int companyId, int alertId, string actor, CancellationToken ct = default);
    Task<Result<IReadOnlyList<Vortex.Application.Dtos.TireWarehouseOptionDto>>> ListTireWarehousesLegacyAsync(int companyId, CancellationToken ct = default);
    Task<Result<IReadOnlyList<Vortex.Application.Dtos.TireWarehouseStockRowDto>>> ListTireWarehouseStockLegacyAsync(Vortex.Application.Dtos.TireWarehouseStockFilterRequest filter, CancellationToken ct = default);

    Task<Result<PagedResult<Vortex.Application.Dtos.PneumaticSystemAuditDto>>> ListPneumaticSystemAuditsLegacyAsync(int companyId, Vortex.Application.Dtos.PneumaticSystemAuditFilterDto filter, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.PneumaticSystemAuditDto>> CreatePneumaticSystemAuditLegacyAsync(int companyId, Vortex.Application.Dtos.CreatePneumaticSystemAuditRequest request, string username, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.PneumaticSystemSummaryMetricsDto>> GetPneumaticSystemSummaryMetricsLegacyAsync(int companyId, CancellationToken ct = default);

    // Sub-lot D-01.139: brwcertificacionnom068remolques (L716), brwchecklistdesigner (L719), brwchecklistmanager (L720)
    Task<Result<System.Collections.Generic.List<Vortex.Application.Dtos.TrailerNom068InspectionCertificateItemLegacyDto>>> GetTrailerNom068CertificatesAsync(int companyId, string? trailerNumber = null, bool? isApproved = null, string? stickerNumber = null, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.TrailerNom068InspectionCertificateItemLegacyDto>> SaveTrailerNom068CertificateAsync(Vortex.Application.Dtos.SaveTrailerNom068InspectionCertificateLegacyRequest request, CancellationToken ct = default);
    Task<Result<bool>> DeactivateTrailerNom068CertificateAsync(int companyId, int id, string user, CancellationToken ct = default);

    Task<Result<System.Collections.Generic.List<Vortex.Application.Dtos.DynamicChecklistTemplateItemLegacyDto>>> GetDynamicChecklistTemplatesAsync(int companyId, string? filter = null, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.DynamicChecklistTemplateItemLegacyDto>> GetDynamicChecklistTemplateByIdAsync(int companyId, int id, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.DynamicChecklistTemplateItemLegacyDto>> SaveDynamicChecklistTemplateAsync(Vortex.Application.Dtos.SaveDynamicChecklistTemplateLegacyRequest request, CancellationToken ct = default);
    Task<Result<bool>> DeleteDynamicChecklistTemplateAsync(Vortex.Application.Dtos.DeleteDynamicChecklistTemplateLegacyRequest request, CancellationToken ct = default);

    Task<Result<System.Collections.Generic.List<Vortex.Application.Dtos.DynamicChecklistCompletionItemLegacyDto>>> GetDynamicChecklistCompletionsAsync(int companyId, int? checklistTemplateId = null, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.DynamicChecklistCompletionItemLegacyDto>> GetDynamicChecklistCompletionByIdAsync(int companyId, int id, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.DynamicChecklistCompletionItemLegacyDto>> SaveDynamicChecklistCompletionAsync(Vortex.Application.Dtos.SaveDynamicChecklistCompletionLegacyRequest request, CancellationToken ct = default);
    Task<Result<bool>> DeleteDynamicChecklistCompletionAsync(Vortex.Application.Dtos.DeleteDynamicChecklistCompletionLegacyRequest request, CancellationToken ct = default);

    // Sub-lot D-01.140: brwCitasTallerCalendario (L722), brwcompletarchecklist (L727)
    Task<Result<Vortex.Application.Dtos.WorkshopCalendarMonthResultLegacyDto>> GetWorkshopCalendarMonthAsync(Vortex.Application.Dtos.WorkshopCalendarFilterLegacyRequest filter, CancellationToken ct = default);
    Task<Result<System.Collections.Generic.List<Vortex.Application.Dtos.WorkshopCalendarAppointmentItemLegacyDto>>> GetWorkshopCalendarAppointmentsListAsync(int companyId, System.DateTime? startDateUtc = null, System.DateTime? endDateUtc = null, string? workshopFilter = null, string? unitFilter = null, string? statusFilter = null, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.WorkshopCalendarAppointmentItemLegacyDto>> GetWorkshopCalendarAppointmentByIdAsync(int companyId, int id, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.WorkshopCalendarAppointmentItemLegacyDto>> SaveOrUpdateWorkshopCalendarAppointmentAsync(Vortex.Application.Dtos.SaveWorkshopCalendarAppointmentLegacyRequest request, CancellationToken ct = default);
    Task<Result<bool>> DeleteWorkshopCalendarAppointmentAsync(Vortex.Application.Dtos.DeleteWorkshopCalendarAppointmentLegacyRequest request, CancellationToken ct = default);

    Task<Result<Vortex.Application.Dtos.InteractiveChecklistFormLegacyDto>> GetInteractiveChecklistForCompletionAsync(int companyId, int templateId, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.DynamicChecklistProgressItemLegacyDto>> SaveChecklistDraftProgressAsync(Vortex.Application.Dtos.SaveChecklistDraftProgressLegacyRequest request, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.DynamicChecklistCompletionItemLegacyDto>> CompleteChecklistInteractiveAsync(Vortex.Application.Dtos.CompleteChecklistInteractiveLegacyRequest request, CancellationToken ct = default);

    // Sub-lot D-01.141: brwcompletechecklist.aspx (L728)
    Task<Result<Vortex.Application.Dtos.PositionalChecklistFormLegacyDto>> GetPositionalChecklistFormAsync(int companyId, int templateId, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.DynamicChecklistCompletionItemLegacyDto>> GeneratePositionalChecklistHtmlAsync(Vortex.Application.Dtos.CompletePositionalChecklistLegacyRequest request, CancellationToken ct = default);

    // Sub-lot D-01.145: brwConfiguracionPlantillaOrdenMtto.aspx (L757)
    Task<Result<System.Collections.Generic.List<Vortex.Application.Dtos.MaintenanceOrderPdfTemplateLinkLegacyDto>>> ListMaintenanceOrderPdfTemplatesLegacyAsync(int companyId, int? orderTypeId = null, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.MaintenanceOrderPdfTemplateLinkLegacyDto>> AssignMaintenanceOrderPdfTemplateLegacyAsync(Vortex.Application.Dtos.AssignMaintenanceOrderPdfTemplateLegacyRequest request, CancellationToken ct = default);
    Task<Result<bool>> DeleteMaintenanceOrderPdfTemplateLegacyAsync(int companyId, int linkId, string user, CancellationToken ct = default);

    // Sub-lot D-01.147: brwConfirmacionCitasTaller.aspx (L767)
    Task<Result<System.Collections.Generic.List<Vortex.Application.Dtos.WorkshopAppointmentConfirmationLegacyDto>>> ListWorkshopAppointmentConfirmationsLegacyAsync(int companyId, string? unitNumber = null, string? workshopName = null, System.DateTime? startDateUtc = null, System.DateTime? endDateUtc = null, string? status = null, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.WorkshopAppointmentConfirmationLegacyDto>> UpsertWorkshopAppointmentConfirmationLegacyAsync(Vortex.Application.Dtos.UpsertWorkshopAppointmentConfirmationLegacyRequest request, CancellationToken ct = default);
    Task<Result<System.Collections.Generic.List<Vortex.Application.Dtos.WorkshopAppointmentConfirmationLegacyDto>>> ProcessWorkshopAppointmentConfirmationsLegacyAsync(Vortex.Application.Dtos.ProcessWorkshopAppointmentConfirmationsLegacyRequest request, CancellationToken ct = default);

    // Sub-lot D-01.148: brwConfirmarRecepcionTaller.aspx (L771)
    Task<Result<System.Collections.Generic.List<Vortex.Application.Dtos.WorkshopPartReceiptLegacyDto>>> ListWorkshopPartReceiptsLegacyAsync(int companyId, string? itemCode = null, string? productName = null, string? warehouseName = null, bool? onlyPending = null, int? maintenanceOrderId = null, CancellationToken ct = default);
    Task<Result<int?>> GetAssignedWorkerForMaintenanceDetailLegacyAsync(int companyId, int maintenanceDetailId, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.WorkshopPartReceiptLegacyDto>> UpsertWorkshopPartReceiptLegacyAsync(Vortex.Application.Dtos.UpsertWorkshopPartReceiptLegacyRequest request, CancellationToken ct = default);
    Task<Result<System.Collections.Generic.List<Vortex.Application.Dtos.WorkshopPartReceiptLegacyDto>>> ConfirmWorkshopPartReceiptsBatchLegacyAsync(Vortex.Application.Dtos.ConfirmWorkshopPartReceiptsBatchLegacyRequest request, CancellationToken ct = default);
    Task<Result<bool>> CancelWorkshopPartReceiptLegacyAsync(int companyId, int receiptId, string user, CancellationToken ct = default);

    // Sub-lot D-01.154: brwdiagnosticofugasneumaticas.aspx (L810)
    Task<Result<System.Collections.Generic.List<Vortex.Application.Dtos.PneumaticAirLeakDiagnosticLegacyDto>>> ListPneumaticAirLeakDiagnosticsLegacyAsync(int companyId, string? unitNumber = null, string? severity = null, string? status = null, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.PneumaticAirLeakDiagnosticLegacyDto>> UpsertPneumaticAirLeakDiagnosticLegacyAsync(Vortex.Application.Dtos.UpsertPneumaticAirLeakDiagnosticLegacyRequest request, CancellationToken ct = default);

    // Sub-lot D-01.161: L849 brwHerramienta.aspx
    Task<Result<System.Collections.Generic.List<Vortex.Application.Dtos.AssignedToolLoanLegacyDto>>> ListAssignedToolLoansLegacyAsync(int companyId, string? bitacoraFolio = null, string? trailerNumber = null, string? workerName = null, System.DateTime? startDateUtc = null, System.DateTime? endDateUtc = null, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.AssignedToolLoanLegacyDto>> UpsertAssignedToolLoanLegacyAsync(Vortex.Application.Dtos.UpsertAssignedToolLoanLegacyRequest request, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.AssignedToolLoanLegacyDto>> ReturnAssignedToolLegacyAsync(Vortex.Application.Dtos.ReturnAssignedToolLegacyRequest request, CancellationToken ct = default);

    // Sub-lot D-01.162: L858 brwhistoricosuspensionesremolque.aspx
    Task<Result<System.Collections.Generic.List<Vortex.Application.Dtos.TrailerSuspensionHistoryLegacyDto>>> QueryTrailerSuspensionHistoryLegacyAsync(int companyId, string? trailerNumber = null, string? status = null, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.TrailerSuspensionHistoryLegacyDto>> UpsertTrailerSuspensionHistoryLegacyAsync(Vortex.Application.Dtos.UpsertTrailerSuspensionHistoryLegacyRequest request, CancellationToken ct = default);

    // Sub-lot D-01.164: L866 brwinspeccionesfrenosaire.aspx
    Task<Result<System.Collections.Generic.List<Vortex.Application.Dtos.TrailerAirBrakeInspectionLegacyDto>>> QueryTrailerAirBrakeInspectionsLegacyAsync(int companyId, string? trailerNumber = null, string? verdict = null, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.TrailerAirBrakeInspectionLegacyDto>> UpsertTrailerAirBrakeInspectionLegacyAsync(Vortex.Application.Dtos.UpsertTrailerAirBrakeInspectionLegacyRequest request, CancellationToken ct = default);

    // Sub-lot D-01.167: L886 brwllantas.aspx & L889 brwmantenimientoremolques.aspx
    Task<Result<Vortex.Application.Dtos.TireTreadInventorySummaryLegacyDto>> QueryTireTreadInventoryLegacyAsync(int companyId, string? filter = null, string? conditionStatus = null, string? brand = null, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.TireTreadInventoryLegacyDto>> UpsertTireTreadInventoryLegacyAsync(Vortex.Application.Dtos.UpsertTireTreadInventoryLegacyRequest request, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.TrailerMaintenanceOrderBrowserSummaryDto>> QueryTrailerMaintenanceOrdersBrowserLegacyAsync(int companyId, string? trailerNumber = null, string? status = null, string? maintenanceType = null, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.TrailerMaintenanceOrderBrowserDto>> UpsertTrailerMaintenanceOrderBrowserLegacyAsync(Vortex.Application.Dtos.UpsertTrailerMaintenanceOrderBrowserRequest request, CancellationToken ct = default);

    // Sub-lot D-01.173: L920 brwMttoBitacoraMaster.aspx & L921 brwMttoMonitoreoOrdenesAbiertas.aspx
    Task<Result<Vortex.Application.Dtos.WorkshopMasterBitacoraSummaryLegacyDto>> QueryWorkshopMasterBitacoraReportLegacyAsync(int companyId, System.DateTime? startDateUtc = null, System.DateTime? endDateUtc = null, string? timeInterval = null, string? groupByField = null, string? includeWorkshop = null, string? excludeWorkshop = null, string? includeUnit = null, string? excludeUnit = null, string? includeTask = null, string? excludeTask = null, string? includeMaintType = null, string? excludeMaintType = null, string? reportMode = null, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.WorkshopMasterBitacoraReportLegacyDto>> SaveWorkshopMasterBitacoraRecordLegacyAsync(Vortex.Application.Dtos.SaveWorkshopMasterBitacoraRecordLegacyRequest request, CancellationToken ct = default);

    Task<Result<System.Collections.Generic.List<Vortex.Application.Dtos.OpenMaintenanceOrderMonitorLegacyDto>>> QueryOpenMaintenanceOrdersMonitorLegacyAsync(int companyId, int? workOrderId = null, string? economicNumber = null, string? workshopName = null, System.DateTime? startDateUtc = null, System.DateTime? endDateUtc = null, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.OpenMaintenanceOrderMonitorLegacyDto>> SaveOpenMaintenanceOrderMonitorLegacyAsync(Vortex.Application.Dtos.SaveOpenMaintenanceOrderMonitorLegacyRequest request, CancellationToken ct = default);

    // Sub-lot D-01.177: L945 & L946 brwOrdenesMttoPendienteFacturar[_v2].aspx
    Task<Result<System.Collections.Generic.List<Vortex.Application.Dtos.BillableMaintenanceOrderLegacyDto>>> QueryBillableMaintenanceOrdersLegacyAsync(int companyId, System.DateTime? startDateUtc = null, System.DateTime? endDateUtc = null, bool pendingOnly = true, CancellationToken ct = default);
    Task<Result<System.Collections.Generic.List<Vortex.Application.Dtos.BillableMaintenanceExcelExportRowDto>>> QueryBillableMaintenanceExcelExportLegacyAsync(int companyId, System.DateTime? startDateUtc = null, System.DateTime? endDateUtc = null, bool pendingOnly = true, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.BillableMaintenanceOrderLegacyDto>> SaveBillableMaintenanceOrderLegacyAsync(Vortex.Application.Dtos.SaveBillableMaintenanceOrderLegacyRequest request, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.BillableMaintenanceOrderLegacyDto>> UpdateMaintenanceOrderQuotedHoursLegacyAsync(Vortex.Application.Dtos.UpdateMaintenanceOrderQuotedHoursLegacyRequest request, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.SendMaintenanceOrdersToBillingResultLegacyDto>> SendMaintenanceOrdersToBillingLegacyAsync(Vortex.Application.Dtos.SendMaintenanceOrdersToBillingLegacyRequest request, CancellationToken ct = default);

    // Sub-lot D-01.199: L1081 brwreportedesgastefrenosremolque.aspx
    Task<Result<Vortex.Application.Dtos.TrailerBrakeWearReportResultLegacyDto>> QueryTrailerBrakeWearReportLegacyAsync(int companyId, string? trailerNumber = null, string? verdict = null, bool onlyNonCompliant = false, decimal liningWearThresholdMm = 6.0m, CancellationToken ct = default);
}
