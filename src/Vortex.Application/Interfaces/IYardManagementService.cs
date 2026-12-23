using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Policies;

namespace Vortex.Application.Interfaces;

public partial interface IYardManagementService
{
    Task<PagedResult<YardLocationDto>> GetYardsAsync(int companyId, int pageNumber, int pageSize, CancellationToken ct = default);
    Task<Result<YardLocationDto>> GetYardByIdAsync(int id, CancellationToken ct = default);
    Task<Result<YardLocationDto>> CreateYardAsync(CreateYardLocationRequest request, CancellationToken ct = default);
    
    Task<PagedResult<YardGateEventDto>> GetGateEventsAsync(int companyId, int? yardId, string? eventType, int pageNumber, int pageSize, CancellationToken ct = default);
    Task<Result<YardGateEventDto>> CreateGateEventAsync(RegisterGateEventRequest request, CancellationToken ct = default);
    Task<Result<GateOutValidationResult>> ValidateGateOutAsync(int gateEventId, CancellationToken ct = default);
    
    Task<PagedResult<PhysicalInspectionRecordDto>> GetPhysicalInspectionsAsync(int companyId, int? yardId, int pageNumber, int pageSize, CancellationToken ct = default);
    Task<Result<PhysicalInspectionRecordDto>> GetPhysicalInspectionByIdAsync(int id, CancellationToken ct = default);
    Task<Result<PhysicalInspectionRecordDto>> CreatePhysicalInspectionAsync(CreatePhysicalInspectionRequest request, CancellationToken ct = default);
    
    Task<PagedResult<CtpatInspectionRecordDto>> GetCtpatInspectionsAsync(int companyId, int? yardId, int pageNumber, int pageSize, CancellationToken ct = default);
    Task<Result<CtpatInspectionRecordDto>> GetCtpatInspectionByIdAsync(int id, CancellationToken ct = default);
    Task<Result<CtpatInspectionRecordDto>> CreateCtpatInspectionAsync(CreateCtpatInspectionRequest request, CancellationToken ct = default);
    
    Task<PagedResult<YardMovementDto>> GetYardMovementsAsync(int companyId, int? yardId, int pageNumber, int pageSize, CancellationToken ct = default);
    Task<Result<YardMovementDto>> CreateYardMovementAsync(CreateYardMovementRequest request, CancellationToken ct = default);
    Task<Result<YardMovementDto>> UpdateYardMovementStatusAsync(int movementId, string newStatus, CancellationToken ct = default);
    
    Task<Result<YardDashboardSummaryDto>> GetDashboardSummaryAsync(int companyId, CancellationToken ct = default);

    Task<Result<YardMovementOperationResult>> SaveYardMovementLegacyAsync(SaveYardMovementLegacyRequest request, CancellationToken ct = default);
    Task<Result<YardMovementLegacyDto>> GetYardMovementLegacyByIdAsync(int companyId, int id, CancellationToken ct = default);
    Task<Result<string>> DeleteYardMovementLegacyAsync(int companyId, int id, string user, CancellationToken ct = default);
    Task<Result<YardEquipmentSearchResultDto>> FindYardTrailerByEconomicNumberLegacyAsync(int companyId, string economicNumber, CancellationToken ct = default);
    Task<Result<YardEquipmentSearchResultDto>> FindYardTractorByEconomicNumberLegacyAsync(int companyId, string economicNumber, CancellationToken ct = default);

    Task<Result<AdvancedYardContainerMovementResponseDto>> SaveAdvancedYardContainerMovementLegacyAsync(SaveAdvancedYardContainerMovementDto dto, CancellationToken ct = default);
    Task<Result<AdvancedYardContainerMovementResponseDto>> GetAdvancedYardContainerMovementByIdLegacyAsync(int companyId, int id, CancellationToken ct = default);
    Task<Result<string>> DeleteAdvancedYardContainerMovementLegacyAsync(int companyId, int id, string user, CancellationToken ct = default);
    Task<Result<IReadOnlyList<string>>> SearchAdvancedYardContainerMovementLegacyAsync(int companyId, string prefix, CancellationToken ct = default);

    Task<Result<IReadOnlyList<YardOriginDestinationLegacyDto>>> GetYardOriginDestinationsLegacyAsync(int companyId, CancellationToken ct = default);
    Task<Result<YardOriginDestinationLegacyDto>> GetYardOriginDestinationByIdLegacyAsync(int companyId, int id, CancellationToken ct = default);
    Task<Result<YardOriginDestinationLegacyDto>> SaveYardOriginDestinationLegacyAsync(SaveYardOriginDestinationLegacyRequest request, CancellationToken ct = default);
    Task<Result<string>> DeleteYardOriginDestinationLegacyAsync(int companyId, int id, string user, CancellationToken ct = default);
}
