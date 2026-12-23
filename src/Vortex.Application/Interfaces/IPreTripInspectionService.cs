using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Application.Interfaces;

public interface IPreTripInspectionService
{
    Task<Result<PreTripVehicleInspectionResponseDto>> CreatePreTripInspectionAsync(RegisterPreTripInspectionDto dto, CancellationToken ct = default);
    Task<Result<PreTripVehicleInspectionResponseDto>> GetPreTripInspectionByIdAsync(int id, CancellationToken ct = default);
    Task<PagedResult<PreTripVehicleInspectionResponseDto>> GetPreTripInspectionsAsync(int companyId, string? unit, string? status, int page = 1, int pageSize = 20, CancellationToken ct = default);
    Task<Result<PreTripVehicleInspectionResponseDto>> ValidatePreTripInspectionValidityForDispatchAsync(int unitId, int companyId, CancellationToken ct = default);
    
    Task<Result<Security17PointInspectionResponseDto>> CreateSecurity17PointInspectionAsync(RegisterSecurity17PointInspectionDto dto, CancellationToken ct = default);
    Task<PagedResult<Security17PointInspectionResponseDto>> GetSecurity17PointInspectionsAsync(int companyId, string? trailer, int page = 1, int pageSize = 20, CancellationToken ct = default);
    
    Task<Result<SafetyChecklistTemplateResponseDto>> CreateSafetyChecklistTemplateAsync(CreateSafetyChecklistTemplateDto dto, CancellationToken ct = default);
    Task<IReadOnlyList<SafetyChecklistTemplateResponseDto>> GetSafetyChecklistTemplatesAsync(int companyId, string? vehicleType = null, CancellationToken ct = default);
    
    Task<Result<OperationalSafetyChecklistResponseDto>> ProcessOperationalSafetyChecklistAsync(ExecuteOperationalSafetyChecklistDto dto, CancellationToken ct = default);
    Task<PagedResult<OperationalSafetyChecklistResponseDto>> GetOperationalSafetyChecklistsAsync(int companyId, string? unit, int page = 1, int pageSize = 20, CancellationToken ct = default);
    
    Task<Result<VehicleSafetyEquipmentResponseDto>> CreateVehicleSafetyEquipmentAsync(CreateVehicleSafetyEquipmentDto dto, CancellationToken ct = default);
    Task<IReadOnlyList<VehicleSafetyEquipmentResponseDto>> GetVehicleSafetyEquipmentAsync(int companyId, string? category = null, CancellationToken ct = default);
    
    Task<Result<PreTripInspectionDashboardSummaryDto>> GetDashboardSummaryAsync(int companyId, CancellationToken ct = default);
}
