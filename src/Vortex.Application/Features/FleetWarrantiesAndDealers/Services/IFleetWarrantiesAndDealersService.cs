using Vortex.Application.Features.FleetWarrantiesAndDealers.DTOs;
using Vortex.Common.Results;

namespace Vortex.Application.Features.FleetWarrantiesAndDealers.Services;

public interface IFleetWarrantiesAndDealersService
{
    Task<Result<FleetWarrantiesAndDealersKpiDto>> GetKpisAsync(int companyId, CancellationToken cancellationToken = default);

    Task<Result<IReadOnlyList<FleetOemWarrantyPolicyDto>>> GetPoliciesAsync(int companyId, string? filter = null, CancellationToken cancellationToken = default);
    Task<Result<FleetOemWarrantyPolicyDto>> CreatePolicyAsync(CreateWarrantyPolicyRequest request, CancellationToken cancellationToken = default);

    Task<Result<IReadOnlyList<FleetWarrantyClaimDto>>> GetClaimsAsync(int companyId, string? filter = null, CancellationToken cancellationToken = default);
    Task<Result<FleetWarrantyClaimDto>> CreateClaimAsync(CreateWarrantyClaimRequest request, CancellationToken cancellationToken = default);
    Task<Result<FleetWarrantyClaimDto>> SettleClaimAsync(SettleWarrantyClaimRequest request, CancellationToken cancellationToken = default);

    Task<Result<IReadOnlyList<AuthorizedDealerAgencyDto>>> GetDealersAsync(int companyId, string? filter = null, CancellationToken cancellationToken = default);
    Task<Result<AuthorizedDealerAgencyDto>> CreateDealerAsync(CreateDealerAgencyRequest request, CancellationToken cancellationToken = default);

    Task<Result<IReadOnlyList<DealerServiceAgreementDto>>> GetAgreementsAsync(int companyId, string? filter = null, CancellationToken cancellationToken = default);
    Task<Result<DealerServiceAgreementDto>> CreateAgreementAsync(CreateServiceAgreementRequest request, CancellationToken cancellationToken = default);

    Task<Result<IReadOnlyList<RecoveredWorkshopPartDto>>> GetRecoveredPartsAsync(int companyId, string? filter = null, CancellationToken cancellationToken = default);
    Task<Result<RecoveredWorkshopPartDto>> CreateRecoveredPartAsync(CreateRecoveredPartRequest request, CancellationToken cancellationToken = default);
    Task<Result<RecoveredWorkshopPartDto>> InspectRecoveredPartAsync(InspectRecoveredPartRequest request, CancellationToken cancellationToken = default);

    Task<Result<IReadOnlyList<VehicleVinWarrantyAssignmentDto>>> GetVinAssignmentsAsync(int companyId, string? filter = null, CancellationToken cancellationToken = default);
    Task<Result<VehicleVinWarrantyAssignmentDto>> CreateVinAssignmentAsync(CreateVinAssignmentRequest request, CancellationToken cancellationToken = default);

    Task<Result<AuthorizedDealerAgencyDto>> SaveDealerLegacyAsync(Vortex.Application.Dtos.SaveAuthorizedDealerLegacyRequest request, CancellationToken cancellationToken = default);
    Task<Result<string>> DeleteDealerLegacyAsync(int companyId, int dealerId, string user, CancellationToken cancellationToken = default);
    Task<Result<AuthorizedDealerAgencyDto>> GetDealerByIdLegacyAsync(int companyId, int dealerId, CancellationToken cancellationToken = default);

    Task<Result<IReadOnlyList<Vortex.Application.Dtos.ProductWarrantyLegacyDto>>> GetProductWarrantiesLegacyAsync(int companyId, int? unitId = null, CancellationToken cancellationToken = default);
    Task<Result<(string Message, Vortex.Application.Dtos.ProductWarrantyLegacyDto Data)>> SaveProductWarrantyLegacyAsync(Vortex.Application.Dtos.SaveProductWarrantyLegacyRequest request, CancellationToken cancellationToken = default);
    Task<Result<string>> DeleteProductWarrantyLegacyAsync(int companyId, int warrantyId, string user, CancellationToken cancellationToken = default);

    Task<Result<IReadOnlyList<Vortex.Application.Dtos.MaintenanceWarrantyLegacyDto>>> GetMaintenanceWarrantiesLegacyAsync(int companyId, int? unitId = null, CancellationToken cancellationToken = default);
    Task<Result<Vortex.Application.Dtos.MaintenanceWarrantyLegacyDto>> GetMaintenanceWarrantyByIdLegacyAsync(int companyId, int claimId, CancellationToken cancellationToken = default);
    Task<Result<(string Message, Vortex.Application.Dtos.MaintenanceWarrantyLegacyDto Data)>> SaveMaintenanceWarrantyLegacyAsync(Vortex.Application.Dtos.SaveMaintenanceWarrantyLegacyRequest request, CancellationToken cancellationToken = default);
    Task<Result<string>> DeleteMaintenanceWarrantyLegacyAsync(int companyId, int claimId, string user, CancellationToken cancellationToken = default);
    Task<Result<(string Message, Vortex.Application.Dtos.MaintenanceWarrantyPartItemLegacyDto Data)>> SaveMaintenanceWarrantyPartLegacyAsync(Vortex.Application.Dtos.SaveMaintenanceWarrantyPartLegacyRequest request, CancellationToken cancellationToken = default);
    Task<Result<string>> DeleteMaintenanceWarrantyPartLegacyAsync(int companyId, int detailId, string user, CancellationToken cancellationToken = default);
    Task<Result<IReadOnlyList<Vortex.Application.Dtos.UnitActiveWarrantyAlertDto>>> GetUnitActiveWarrantiesLegacyAsync(int companyId, int? unitId, string? unitNumber, int currentOdometerKm, CancellationToken cancellationToken = default);
}
