using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Application.Interfaces;

public interface ITireLifecycleTelemetryService
{
    Task<Result<List<TireAxleSchemePositionDto>>> GetAxleSchemePositionsAsync(string? vehicleConfiguration, CancellationToken ct = default);
    Task<Result<TireAxleSchemePositionDto>> CreateAxleSchemePositionAsync(CreateTireAxleSchemePositionDto dto, CancellationToken ct = default);
    Task<Result<List<TireModelDesignDto>>> GetModelDesignsAsync(string? brand, CancellationToken ct = default);
    Task<Result<TireModelDesignDto>> CreateModelDesignAsync(CreateTireModelDesignDto dto, CancellationToken ct = default);
    Task<Result<List<TireTechnicalSpecificationDto>>> GetTireSpecificationsAsync(string? condition, bool? isMounted, CancellationToken ct = default);
    Task<Result<TireTechnicalSpecificationDto>> CreateTireSpecificationAsync(CreateTireSpecificationDto dto, CancellationToken ct = default);
    Task<Result<TireTechnicalSpecificationDto>> MountTireAsync(MountTireRequestDto dto, CancellationToken ct = default);
    Task<Result<TireTechnicalSpecificationDto>> DismountTireAsync(DismountTireRequestDto dto, CancellationToken ct = default);
    Task<Result<List<TireDamageDiagnosisDto>>> GetDamageDiagnosesAsync(string? tireCode, CancellationToken ct = default);
    Task<Result<TireDamageDiagnosisDto>> CreateDamageDiagnosisAsync(CreateTireDamageDiagnosisDto dto, CancellationToken ct = default);
    Task<Result<List<TireRoadsideEmergencyServiceDto>>> GetRoadsideEmergencyServicesAsync(string? unitPlate, CancellationToken ct = default);
    Task<Result<TireRoadsideEmergencyServiceDto>> CreateRoadsideEmergencyServiceAsync(CreateRoadsideEmergencyServiceDto dto, CancellationToken ct = default);
    Task<Result<List<TireRetreadBatchItemDto>>> GetRetreadBatchItemsAsync(string? batchFolio, CancellationToken ct = default);
    Task<Result<TireRetreadBatchItemDto>> CreateRetreadBatchItemAsync(CreateRetreadBatchItemDto dto, CancellationToken ct = default);
    Task<Result<TireLifecycleDashboardSummaryDto>> GetDashboardSummaryAsync(CancellationToken ct = default);

    Task<Result<IReadOnlyList<TirePatchRepairTypeDto>>> ListTirePatchRepairTypesLegacyAsync(int companyId, CancellationToken ct = default);
    Task<Result<TirePatchRepairTypeDto>> SaveTirePatchRepairTypeLegacyAsync(int companyId, SaveTirePatchRepairTypeRequest request, string user, CancellationToken ct = default);
    Task<Result<IReadOnlyList<TireRoadsideRepairLegacyDto>>> ListRoadsideRepairsLegacyAsync(int companyId, int? operatorId = null, int? supplierId = null, CancellationToken ct = default);
    Task<Result<TireRoadsideRepairLegacyDto>> GetRoadsideRepairLegacyByIdAsync(int companyId, int id, CancellationToken ct = default);
    Task<Result<SaveTireRoadsideRepairLegacyResultDto>> SaveRoadsideRepairLegacyAsync(int companyId, SaveTireRoadsideRepairLegacyRequest request, string user, CancellationToken ct = default);
    Task<Result<string>> DeleteRoadsideRepairLegacyAsync(int companyId, int id, string user, CancellationToken ct = default);
}
