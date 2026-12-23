using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Application.Interfaces;

public interface IWorkshopExternalServicesService
{
    Task<Result<WorkshopExternalDashboardSummaryDto>> GetDashboardSummaryAsync(CancellationToken ct = default);

    Task<Result<IEnumerable<ExternalRepairWorkOrderDto>>> GetExternalWorkOrdersAsync(string? status, string? vendorRfc, CancellationToken ct = default);
    Task<Result<ExternalRepairWorkOrderDto>> GetExternalWorkOrderByIdAsync(int id, CancellationToken ct = default);
    Task<Result<ExternalRepairWorkOrderDto>> CreateExternalWorkOrderAsync(CreateExternalRepairWorkOrderDto dto, CancellationToken ct = default);
    Task<Result<ExternalRepairWorkOrderDto>> AuthorizeExternalWorkOrderAsync(AuthorizeExternalWorkOrderDto dto, CancellationToken ct = default);
    Task<Result<ExternalRepairWorkOrderDto>> CompleteExternalWorkOrderAsync(CompleteExternalWorkOrderDto dto, CancellationToken ct = default);

    Task<Result<IEnumerable<ShopBayAppointmentCalendarDto>>> GetAppointmentsAsync(string? status, int? workshopId, CancellationToken ct = default);
    Task<Result<ShopBayAppointmentCalendarDto>> CreateAppointmentAsync(CreateShopBayAppointmentDto dto, CancellationToken ct = default);
    Task<Result<ShopBayAppointmentCalendarDto>> ConfirmAppointmentAsync(ConfirmShopBayAppointmentDto dto, CancellationToken ct = default);
    Task<Result<ShopBayAppointmentCalendarDto>> ReceiveUnitAtShopBayAsync(ReceiveUnitAtShopBayDto dto, CancellationToken ct = default);

    Task<Result<IEnumerable<PreventativeMaintenanceScheduleDto>>> GetPreventativeSchedulesAsync(string? status, CancellationToken ct = default);
    Task<Result<PreventativeMaintenanceScheduleDto>> CreatePreventativeScheduleAsync(CreatePreventativeScheduleDto dto, CancellationToken ct = default);
    Task<Result<PreventativeMaintenanceScheduleDto>> UpdateOdometerPreventativeAsync(UpdateOdometerPreventativeDto dto, CancellationToken ct = default);

    Task<Result<IEnumerable<MaintenanceTaskStandardDto>>> GetMaintenanceTasksAsync(string? systemCode, CancellationToken ct = default);
    Task<Result<MaintenanceTaskStandardDto>> CreateMaintenanceTaskAsync(CreateMaintenanceTaskStandardDto dto, CancellationToken ct = default);

    Task<Result<IEnumerable<MaintenanceTaskRequiredSupplyDto>>> GetTaskSuppliesAsync(int taskId, CancellationToken ct = default);
    Task<Result<MaintenanceTaskRequiredSupplyDto>> CreateTaskSupplyAsync(CreateTaskRequiredSupplyDto dto, CancellationToken ct = default);

    Task<Result<ExternalMaintenanceInvoiceLegacyDto>> GetExternalMaintenanceInvoiceLegacyAsync(int companyId, int invoiceId, CancellationToken ct = default);
    Task<Result<ExternalMaintenanceInvoiceLegacyDto>> SaveExternalMaintenanceInvoiceLegacyAsync(SaveExternalMaintenanceInvoiceLegacyRequest request, CancellationToken ct = default);
    Task<Result<ExternalMaintenanceInvoiceLegacyDto>> RemoveExternalMaintenanceTaxLegacyAsync(int invoiceId, RemovePurchaseInvoiceTaxLegacyRequest request, CancellationToken ct = default);
    Task<Result<ExternalMaintenanceInvoiceLegacyDto>> SaveExternalMaintenancePolicyLineLegacyAsync(SaveExternalMaintenancePolicyLineRequest request, CancellationToken ct = default);
    Task<Result<ExternalMaintenanceInvoiceLegacyDto>> DeleteExternalMaintenancePolicyLineLegacyAsync(int companyId, int invoiceId, int lineId, string? user, CancellationToken ct = default);
    Task<Result<ExternalMaintenanceInvoiceLegacyDto>> RegenerateExternalMaintenancePolicyLegacyAsync(int invoiceId, RegeneratePayablePolicyLegacyRequest request, CancellationToken ct = default);
    Task<Result<ExternalMaintenanceInvoiceLegacyDto>> PostAndApplyExternalMaintenancePolicyLegacyAsync(int invoiceId, int companyId, string? user, CancellationToken ct = default);
    Task<Result<string>> DeleteExternalMaintenanceInvoiceLegacyAsync(int companyId, int invoiceId, string? user, CancellationToken ct = default);

    Task<Result<MaintenanceTaskSupplyHeaderLegacyDto>> GetMaintenanceTaskSupplyHeaderLegacyAsync(int companyId, int taskId, CancellationToken ct = default);
    Task<Result<IReadOnlyList<MaintenanceTaskSupplyLegacyItemDto>>> ListMaintenanceTaskSuppliesLegacyAsync(int companyId, int taskId, CancellationToken ct = default);
    Task<Result<SaveMaintenanceTaskSupplyLegacyResultDto>> SaveMaintenanceTaskSupplyLegacyAsync(int companyId, SaveMaintenanceTaskSupplyLegacyRequest request, string user, CancellationToken ct = default);
    Task<Result<string>> CancelMaintenanceTaskSupplyLegacyAsync(int companyId, int supplyId, string user, CancellationToken ct = default);

    Task<Result<MaintenanceTaskActionSupplyHeaderDto>> GetMaintenanceTaskActionSupplyHeaderLegacyAsync(int companyId, int taskId, int? actionTaskId, CancellationToken ct = default);
    Task<Result<IReadOnlyList<MaintenanceTaskActionSupplyItemDto>>> ListMaintenanceTaskActionSuppliesLegacyAsync(int companyId, int taskId, int? actionTaskId, CancellationToken ct = default);
    Task<Result<SaveMaintenanceTaskActionSupplyLegacyResultDto>> SaveMaintenanceTaskActionSupplyLegacyAsync(int companyId, SaveMaintenanceTaskActionSupplyLegacyRequest request, string user, CancellationToken ct = default);
    Task<Result<string>> CancelMaintenanceTaskActionSupplyLegacyAsync(int companyId, int supplyId, string user, CancellationToken ct = default);

    Task<Result<IReadOnlyList<ExternalMaintenanceServiceCatalogLegacyDto>>> ListExternalServiceCatalogLegacyAsync(int companyId, string? search = null, CancellationToken ct = default);
    Task<Result<ExternalMaintenanceServiceCatalogLegacyDto>> GetExternalServiceCatalogLegacyByIdAsync(int companyId, int id, CancellationToken ct = default);
    Task<Result<SaveExternalMaintenanceServiceCatalogResultDto>> SaveExternalServiceCatalogLegacyAsync(SaveExternalMaintenanceServiceCatalogRequest request, CancellationToken ct = default);
    Task<Result<string>> DeleteExternalServiceCatalogLegacyAsync(int companyId, int id, string user, CancellationToken ct = default);
}
