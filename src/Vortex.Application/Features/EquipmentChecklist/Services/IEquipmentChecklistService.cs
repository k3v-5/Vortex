using Vortex.Application.Dtos;
using Vortex.Application.Features.EquipmentChecklist.DTOs;
using Vortex.Common.Results;

namespace Vortex.Application.Features.EquipmentChecklist.Services;

public interface IEquipmentChecklistService
{

    Task<Result<EquipmentChecklistKpisDto>> GetKpisAsync(int companyId, CancellationToken cancellationToken = default);

    Task<Result<IReadOnlyList<EquipmentChecklistTemplateDto>>> GetTemplatesAsync(int companyId, CancellationToken cancellationToken = default);
    Task<Result<EquipmentChecklistTemplateDto>> CreateTemplateAsync(int companyId, CreateEquipmentChecklistTemplateRequest request, CancellationToken cancellationToken = default);

    Task<Result<IReadOnlyList<EquipmentChecklistExecutionDto>>> GetExecutionsAsync(int companyId, CancellationToken cancellationToken = default);
    Task<Result<EquipmentChecklistExecutionDto>> CreateExecutionAsync(int companyId, CreateEquipmentChecklistExecutionRequest request, CancellationToken cancellationToken = default);
    Task<Result<EquipmentChecklistExecutionDto>> ApproveExecutionAsync(int companyId, ApproveEquipmentChecklistRequest request, CancellationToken cancellationToken = default);

    Task<Result<IReadOnlyList<EquipmentActionPlanDto>>> GetActionPlansAsync(int companyId, CancellationToken cancellationToken = default);
    Task<Result<EquipmentActionPlanDto>> CreateActionPlanAsync(int companyId, CreateEquipmentActionPlanRequest request, CancellationToken cancellationToken = default);
    Task<Result<EquipmentActionPlanDto>> ResolveActionPlanAsync(int companyId, ResolveEquipmentActionPlanRequest request, CancellationToken cancellationToken = default);

    Task<Result<IReadOnlyList<WorkshopTaskMasterDto>>> GetTaskMastersAsync(int companyId, CancellationToken cancellationToken = default);
    Task<Result<WorkshopTaskMasterDto>> CreateTaskMasterAsync(int companyId, CreateWorkshopTaskMasterRequest request, CancellationToken cancellationToken = default);

    Task<Result<IReadOnlyList<TaskClassificationDto>>> GetTaskClassificationsAsync(int companyId, CancellationToken cancellationToken = default);
    Task<Result<LegacyTaskClassificationDto>> GetLegacyTaskClassificationByIdAsync(int companyId, int id, CancellationToken cancellationToken = default);
    Task<Result<LegacyTaskClassificationDto>> SaveLegacyTaskClassificationAsync(int companyId, SaveLegacyTaskClassificationRequest request, CancellationToken cancellationToken = default);
    Task<Result<string>> DeleteLegacyTaskClassificationAsync(int companyId, int id, string? user, CancellationToken cancellationToken = default);

    Task<Result<IReadOnlyList<PreventativeClassificationDto>>> GetPreventativeClassificationsAsync(int companyId, CancellationToken cancellationToken = default);
    Task<Result<LegacyPreventativeClassificationDto>> GetLegacyPreventativeClassificationByIdAsync(int companyId, int id, CancellationToken cancellationToken = default);
    Task<Result<LegacyPreventativeClassificationDto>> SaveLegacyPreventativeClassificationAsync(int companyId, SaveLegacyPreventativeClassificationRequest request, CancellationToken cancellationToken = default);
    Task<Result<string>> DeleteLegacyPreventativeClassificationAsync(int companyId, int id, string? user, CancellationToken cancellationToken = default);

    Task<Result<IReadOnlyList<ScheduledTaskAssignmentDto>>> GetScheduledTasksAsync(int companyId, CancellationToken cancellationToken = default);
    Task<Result<ScheduledTaskAssignmentDto>> CreateScheduledTaskAsync(int companyId, CreateScheduledTaskAssignmentRequest request, CancellationToken cancellationToken = default);

    Task<Result<IReadOnlyList<WorkshopToolItemDto>>> GetToolsAsync(int companyId, CancellationToken cancellationToken = default);
    Task<Result<WorkshopToolItemDto>> CreateToolAsync(int companyId, CreateWorkshopToolItemRequest request, CancellationToken cancellationToken = default);
    Task<Result<ToolAssignmentRecordDto>> AssignToolAsync(int companyId, AssignToolRequest request, CancellationToken cancellationToken = default);
    Task<Result<ToolAssignmentRecordDto>> ReturnToolAsync(int companyId, ReturnToolRequest request, CancellationToken cancellationToken = default);

    Task<Result<IReadOnlyList<YardContainerInventoryDto>>> GetContainersAsync(int companyId, CancellationToken cancellationToken = default);
    Task<Result<YardContainerInventoryDto>> CreateContainerAsync(int companyId, CreateYardContainerInventoryRequest request, CancellationToken cancellationToken = default);

    Task<Result<IReadOnlyList<ServiceRequestTicketDto>>> GetServiceRequestsAsync(int companyId, CancellationToken cancellationToken = default);
    Task<Result<ServiceRequestTicketDto>> CreateServiceRequestAsync(int companyId, CreateServiceRequestTicketRequest request, CancellationToken cancellationToken = default);

    Task<Result<IReadOnlyList<AssemblyPreparationBundleDto>>> GetAssemblyBundlesAsync(int companyId, CancellationToken cancellationToken = default);
    Task<Result<AssemblyPreparationBundleDto>> CreateAssemblyBundleAsync(int companyId, CreateAssemblyPreparationBundleRequest request, CancellationToken cancellationToken = default);

    Task<Result<List<EquipmentToolHandoverLegacyDto>>> GetToolHandoversLegacyAsync(int companyId, int? unitId = null, CancellationToken cancellationToken = default);
    Task<Result<EquipmentToolHandoverLegacyDto>> GetToolHandoverByIdLegacyAsync(int companyId, int idEntrega, CancellationToken cancellationToken = default);
    Task<Result<EquipmentToolHandoverLegacyDto>> SaveToolHandoverLegacyAsync(int companyId, SaveEquipmentToolHandoverLegacyRequest request, CancellationToken cancellationToken = default);
    Task<Result<EquipmentToolHandoverAttachmentDto>> AttachHandoverPhotoLegacyAsync(int companyId, UploadEquipmentHandoverAttachmentLegacyRequest request, CancellationToken cancellationToken = default);

    Task<Result<ContainerLegacyCatalogsDto>> GetContainerLegacyCatalogsAsync(int companyId, CancellationToken cancellationToken = default);
    Task<Result<IReadOnlyList<ContainerInventoryLegacyDetailDto>>> SearchContainersLegacyAsync(int companyId, SearchContainerInventoryLegacyRequest filter, CancellationToken cancellationToken = default);
    Task<Result<SaveContainerInventoryLegacyResultDto>> SaveContainerLegacyAsync(int companyId, SaveContainerInventoryLegacyRequest request, string user, CancellationToken cancellationToken = default);
    Task<Result<ContainerInventoryLegacyDetailDto>> UpdateContainerEntryDateLegacyAsync(int companyId, int id, UpdateContainerEntryDateLegacyRequest request, string user, CancellationToken cancellationToken = default);
    Task<Result<string>> CancelContainerLegacyAsync(int companyId, int id, string user, CancellationToken cancellationToken = default);
    Task<Result<IReadOnlyList<ContainerInventoryAttachmentDto>>> GetContainerAttachmentsLegacyAsync(int companyId, int containerId, CancellationToken cancellationToken = default);
    Task<Result<ContainerInventoryAttachmentDto>> AddContainerAttachmentLegacyAsync(int companyId, int containerId, AddContainerAttachmentLegacyRequest request, string user, CancellationToken cancellationToken = default);
    Task<Result<string>> DeleteContainerAttachmentLegacyAsync(int companyId, int containerId, int attachmentId, string user, CancellationToken cancellationToken = default);

    // Sub-lot D-01.189: L1020 brwRegistroHerramienta.aspx
    Task<Result<IReadOnlyList<WarehouseAvailableToolLegacyDto>>> QueryWarehouseAvailableToolsLegacyAsync(int companyId, string? warehouseLocation = null, string? filter = null, CancellationToken cancellationToken = default);
    Task<Result<IReadOnlyList<WorkerAssignedToolLegacyDto>>> ListWorkerAssignedToolsLegacyAsync(int companyId, string workerName, CancellationToken cancellationToken = default);
    Task<Result<BatchToolTransferResultLegacyDto>> ExecuteBatchToolTransferLegacyAsync(int companyId, BatchToolTransferLegacyRequest request, CancellationToken cancellationToken = default);
}
