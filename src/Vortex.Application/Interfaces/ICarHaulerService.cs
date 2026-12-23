using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Application.Interfaces
{
        public partial interface ICarHaulerService
    {

        Task<Result<CarHaulerCarrierDto>> CreateCarrierAsync(CreateCarHaulerCarrierRequest request, CancellationToken ct = default);
        Task<Result<CarHaulerCarrierDto>> GetCarrierByIdAsync(int carrierId, CancellationToken ct = default);
        Task<PagedResult<CarHaulerCarrierDto>> GetCarriersPagedAsync(int pageNumber, int pageSize, string? searchTerm = null, string? status = null, CancellationToken ct = default);

        Task<Result<VehicleVinMasterDto>> CreateVinMasterAsync(CreateVehicleVinMasterRequest request, CancellationToken ct = default);
        Task<Result<VehicleVinMasterDto>> GetVinMasterByIdAsync(int vinMasterId, CancellationToken ct = default);
        Task<Result<VehicleVinMasterDto>> GetVinMasterByVinAsync(string vin, CancellationToken ct = default);
        Task<PagedResult<VehicleVinMasterDto>> GetVinsPagedAsync(int pageNumber, int pageSize, string? searchTerm = null, string? status = null, int? dealershipId = null, bool? pendingInvoice = null, CancellationToken ct = default);
        Task<Result<VehicleVinMasterDto>> UpdateVinDealershipDestinationAsync(UpdateVinDealershipDestinationRequest request, CancellationToken ct = default);
        Task<Result<int>> ProcessUpdateVinDealershipAsync(BatchUpdateVinDealershipRequest request, CancellationToken ct = default);

        Task<Result<CarHaulerLoadingAssignmentDto>> CreateLoadingAssignmentAsync(CreateCarHaulerLoadingAssignmentRequest request, CancellationToken ct = default);
        Task<Result<CarHaulerLoadingAssignmentDto>> GetLoadingAssignmentByIdAsync(int assignmentId, CancellationToken ct = default);
        Task<PagedResult<CarHaulerLoadingAssignmentDto>> GetLoadingAssignmentsPagedAsync(int pageNumber, int pageSize, string? status = null, CancellationToken ct = default);
        Task<Result<CarHaulerStowagePositionDto>> StowVinInCarrierAsync(StowVinInCarrierRequest request, CancellationToken ct = default);
        Task<Result<CarHaulerStowagePositionDto>> UnstowVinFromCarrierAsync(UnstowVinFromCarrierRequest request, CancellationToken ct = default);

        Task<Result<AutomotiveAiagDamageClaimDto>> CreateAiagDamageClaimAsync(CreateAiagDamageClaimRequest request, CancellationToken ct = default);
        Task<Result<AutomotiveAiagDamageClaimDto>> GetAiagDamageClaimByIdAsync(int claimId, CancellationToken ct = default);
        Task<PagedResult<AutomotiveAiagDamageClaimDto>> GetAiagDamageClaimsPagedAsync(int pageNumber, int pageSize, string? vin = null, string? status = null, CancellationToken ct = default);
        Task<Result<AutomotiveAiagDamageClaimDto>> ApproveDamageClaimQualityAsync(ApproveDamageClaimQualityRequest request, CancellationToken ct = default);
        Task<Result<AutomotiveAiagDamageClaimDto>> AssessDriverDamageLiabilityAsync(AssessDriverDamageLiabilityRequest request, CancellationToken ct = default);
        Task<Result<AiagDamageEvidenceAttachmentDto>> CreateDamageEvidencePhotoAsync(AddDamageEvidencePhotoRequest request, CancellationToken ct = default);

        Task<PagedResult<VinDeliveryPreManifestDto>> GetDeliveryPreManifestsPagedAsync(int pageNumber, int pageSize, CancellationToken ct = default);
        Task<Result<VinDeliveryPreManifestDto>> CreateVinDeliveryPreManifestAsync(CreateVinDeliveryPreManifestRequest request, CancellationToken ct = default);
        Task<Result<VinDeliveryPreManifestDto>> CompleteVinDeliveryAsync(CompleteVinDeliveryRequest request, CancellationToken ct = default);

        Task<Result<FinishedVehicleKpisDto>> GetFinishedVehicleKpisAsync(int? companyId = null, CancellationToken ct = default);

        Task<Result<BitacoraVinDamageSummaryDto>> AddBitacoraVinDamagesAsync(AddBitacoraVinDamagesRequest request, CancellationToken ct = default);
        Task<Result<System.Collections.Generic.List<BitacoraVinDamageItemDto>>> GetBitacoraVinDamagesAsync(int bitacoraId, string? vin, int companyId, CancellationToken ct = default);
        Task<Result<string>> DeleteBitacoraVinDamageAsync(int damageId, int companyId, string user, CancellationToken ct = default);
        Task<Result<string>> DeleteBitacoraVinDamageAttachmentAsync(int attachmentId, int companyId, string user, CancellationToken ct = default);
        Task<System.Collections.Generic.List<string>> GetBitacoraVinDamageOriginsAsync(CancellationToken ct = default);
        Task<PagedResult<BitacoraVinDamageItemDto>> PickBitacoraVinDamagesAsync(string? filter, int companyId, int pageNumber = 1, int pageSize = 20, CancellationToken ct = default);

        // Sub-lot D-01.189: L1019 brwRegistroDanos.aspx
        Task<Result<System.Collections.Generic.IReadOnlyList<VinDamageBrowseItemLegacyDto>>> QueryVinDamagesLegacyAsync(int companyId, int? bitacoraId = null, int? dispatchOrderId = null, string? vin = null, string? search = null, CancellationToken ct = default);
        Task<Result<VinDamageBrowseItemLegacyDto>> ConfirmVinNoDamageLegacyAsync(ConfirmVinNoDamageLegacyRequest request, CancellationToken ct = default);
        Task<Result<string>> DeleteVinNoDamageConfirmationLegacyAsync(int companyId, int damageId, string confirmationType, string user, CancellationToken ct = default);

        // Sub-lot D-01.191: L1030 brwReporteadorHyundai.aspx
        Task<Result<System.Collections.Generic.IReadOnlyList<HyundaiEdiControlItemLegacyDto>>> QueryHyundaiEdiControlLegacyAsync(int companyId, string? vin = null, int? assignmentId = null, string? driverSearch = null, string? unitSearch = null, CancellationToken ct = default);
        Task<Result<int>> BatchMarkHyundaiEdiReportedLegacyAsync(BatchMarkHyundaiEdiReportedLegacyRequest request, CancellationToken ct = default);
    }
}
