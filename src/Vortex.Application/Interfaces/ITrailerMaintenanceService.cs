using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Common.Results;
using Vortex.Application.Dtos;
using Vortex.Domain.Entities;

namespace Vortex.Application.Interfaces;

public interface ITrailerMaintenanceService
{
    Task<TrailerMaintenanceKpisDto> GetKpisAsync(CancellationToken ct = default);
    Task<PagedResult<TowingEquipmentDto>> GetPagedEquipmentsAsync(TrailerMaintenancePagedFilterRequest request, CancellationToken ct = default);
    Task<TowingEquipmentDto?> GetEquipmentByIdAsync(int id, CancellationToken ct = default);
    Task<TowingEquipmentDto> CreateEquipmentAsync(CreateTowingEquipmentRequest request, CancellationToken ct = default);
    Task<TowingEquipmentDto> UpdateEquipmentAsync(UpdateTowingEquipmentRequest request, CancellationToken ct = default);
    Task<bool> DeleteEquipmentAsync(int id, CancellationToken ct = default);
    Task<TowingEquipmentDto> ReactivateEquipmentAsync(int id, CancellationToken ct = default);

    Task<List<DollyCouplingAssignmentDto>> GetActiveCouplingsAsync(CancellationToken ct = default);
    Task<DollyCouplingAssignmentDto> CoupleDollyAsync(CreateDollyCouplingRequest request, CancellationToken ct = default);
    Task<DollyCouplingAssignmentDto> DecoupleDollyAsync(DecoupleDollyRequest request, CancellationToken ct = default);

    Task<List<EquipmentMaintenanceOrderDto>> GetMaintenanceOrdersAsync(int? equipmentId = null, MaintenanceOrderStatus? status = null, CancellationToken ct = default);
    Task<EquipmentMaintenanceOrderDto?> GetMaintenanceOrderByIdAsync(int id, CancellationToken ct = default);
    Task<EquipmentMaintenanceOrderDto> CreateMaintenanceOrderAsync(CreateEquipmentMaintenanceOrderRequest request, CancellationToken ct = default);
    Task<EquipmentMaintenanceOrderDto> UpdateOrderStatusAsync(UpdateEquipmentMaintenanceOrderStatusRequest request, CancellationToken ct = default);
    Task<EquipmentMaintenanceOrderDto> CertifyAndCloseOrderAsync(int orderId, string authorizer, CancellationToken ct = default);

    Task<List<MaintenanceTaskItemDto>> GetTasksByOrderIdAsync(int orderId, CancellationToken ct = default);
    Task<MaintenanceTaskItemDto> AddTaskItemAsync(CreateMaintenanceTaskItemRequest request, CancellationToken ct = default);
    Task<bool> CompleteTaskItemAsync(int taskId, string notes, CancellationToken ct = default);

    Task<List<ReeferTelemetryLogDto>> GetReeferTelemetryLogsAsync(int equipmentId, int limit = 50, CancellationToken ct = default);
    Task<ReeferTelemetryLogDto> RecordTelemetryAsync(RecordReeferTelemetryRequest request, CancellationToken ct = default);

    Task<List<EquipmentInspectionRecordDto>> GetInspectionsAsync(int equipmentId, CancellationToken ct = default);
    Task<EquipmentInspectionRecordDto> CreateInspectionAsync(CreateEquipmentInspectionRequest request, CancellationToken ct = default);

    Task<Result<TrailerDollyLegacyDto>> SaveTrailerDollyLegacyAsync(SaveTrailerDollyLegacyRequest request, CancellationToken ct = default);
    Task<Result<string>> DeleteTrailerDollyLegacyAsync(int companyId, int id, string user, CancellationToken ct = default);
    Task<Result<TrailerDollyLegacyDto>> GetTrailerDollyByIdLegacyAsync(int companyId, int id, CancellationToken ct = default);
    Task<Result<IReadOnlyList<TrailerDollyLegacyDto>>> GetTrailerDolliesLegacyAsync(int companyId, CancellationToken ct = default);
}
