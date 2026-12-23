using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Common.Results;
using Vortex.Application.Dtos;

namespace Vortex.Application.Interfaces;

public interface IThirdPartyCarrierService
{
    Task<Result<PagedResult<ThirdPartyCarrierDto>>> GetCarriersAsync(int page, int pageSize, string? searchTerm = null, CancellationToken ct = default);
    Task<Result<ThirdPartyCarrierDto>> GetCarrierByIdAsync(int id, CancellationToken ct = default);
    Task<Result<ThirdPartyCarrierDto>> CreateCarrierAsync(CreateThirdPartyCarrierDto dto, CancellationToken ct = default);

    Task<Result<CarrierBankAccountDto>> CreateBankAccountAsync(CreateCarrierBankAccountDto dto, CancellationToken ct = default);
    Task<Result<IReadOnlyList<CarrierBankAccountDto>>> GetBankAccountsAsync(int carrierId, CancellationToken ct = default);

    Task<Result<CarrierAssignedEquipmentDto>> CreateEquipmentAsync(CreateCarrierAssignedEquipmentDto dto, CancellationToken ct = default);
    Task<Result<IReadOnlyList<CarrierAssignedEquipmentDto>>> GetEquipmentListAsync(int carrierId, CancellationToken ct = default);

    Task<Result<SubcontractedTripAssignmentDto>> AssignTripAsync(CreateSubcontractedTripAssignmentDto dto, CancellationToken ct = default);
    Task<Result<PagedResult<SubcontractedTripAssignmentDto>>> GetTripAssignmentsAsync(int page, int pageSize, string? status = null, CancellationToken ct = default);
    Task<Result<SubcontractedTripAssignmentDto>> CompleteDeliveryAsync(int assignmentId, DateTime deliveryDate, CancellationToken ct = default);

    Task<Result<CarrierFreightSettlementDto>> CreateSettlementAsync(CreateCarrierFreightSettlementDto dto, CancellationToken ct = default);
    Task<Result<CarrierFreightSettlementDto>> AuthorizeSettlementAsync(int settlementId, AuthorizeCarrierSettlementDto dto, CancellationToken ct = default);

    Task<Result<CarrierFreightSettlementDto>> DisburseSettlementAsync(int settlementId, DisburseSettlementDto dto, CancellationToken ct = default);
    Task<Result<PagedResult<CarrierFreightSettlementDto>>> GetSettlementsAsync(int page, int pageSize, string? status = null, CancellationToken ct = default);

    Task<Result<CarrierInvoiceReconciliationDto>> ReconcileInvoiceAsync(CreateInvoiceReconciliationDto dto, CancellationToken ct = default);
    Task<Result<PagedResult<CarrierInvoiceReconciliationDto>>> GetInvoiceReconciliationsAsync(int page, int pageSize, CancellationToken ct = default);

    Task<Result<ThirdPartyCarrierDashboardSummaryDto>> GetDashboardSummaryAsync(CancellationToken ct = default);

    Task<Result<IReadOnlyList<FleetOwnerSummaryLegacyDto>>> ListFleetOwnersLegacyAsync(int companyId, string? search = null, CancellationToken ct = default);
    Task<Result<FleetOwnerDetailLegacyDto>> GetFleetOwnerLegacyByIdAsync(int companyId, int id, CancellationToken ct = default);
    Task<Result<FleetOwnerDetailLegacyDto>> SaveFleetOwnerLegacyAsync(SaveFleetOwnerLegacyRequest request, CancellationToken ct = default);
    Task<Result<string>> DeleteFleetOwnerLegacyAsync(int companyId, int id, string user, CancellationToken ct = default);
    Task<Result<IReadOnlyList<FleetOwnerAdditionalConceptDto>>> ListOwnerAdditionalConceptsAsync(int companyId, int ownerId, CancellationToken ct = default);
    Task<Result<FleetOwnerAdditionalConceptDto>> AddOwnerAdditionalConceptAsync(int companyId, SaveFleetOwnerAdditionalConceptRequest request, CancellationToken ct = default);
    Task<Result<string>> DeleteOwnerAdditionalConceptAsync(int companyId, int conceptId, string user, CancellationToken ct = default);
    Task<Result<IReadOnlyList<FleetOwnerLocalTripRateDto>>> ListOwnerLocalTripRatesAsync(int companyId, int ownerId, CancellationToken ct = default);
    Task<Result<FleetOwnerLocalTripRateDto>> AddOwnerLocalTripRateAsync(int companyId, SaveFleetOwnerLocalTripRateRequest request, CancellationToken ct = default);
    Task<Result<string>> DeleteOwnerLocalTripRateAsync(int companyId, int localTripId, string user, CancellationToken ct = default);
    Task<Result<IReadOnlyList<FleetOwnerBankAccountDto>>> ListOwnerBankAccountsAsync(int companyId, int ownerId, CancellationToken ct = default);
    Task<Result<FleetOwnerBankAccountDto>> AddOwnerBankAccountAsync(int companyId, SaveFleetOwnerBankAccountRequest request, CancellationToken ct = default);
    Task<Result<string>> DeleteOwnerBankAccountAsync(int companyId, int accountId, string user, CancellationToken ct = default);
    Task<Result<FleetOwnerCsdMetadataDto>> UploadOwnerCerAsync(int companyId, int ownerId, UploadFleetOwnerCsdFileRequest request, CancellationToken ct = default);
    Task<Result<FleetOwnerCsdMetadataDto>> UploadOwnerKeyAsync(int companyId, int ownerId, UploadFleetOwnerCsdFileRequest request, CancellationToken ct = default);
    Task<Result<FleetOwnerCsdMetadataDto>> SaveOwnerCsdPasswordAsync(int companyId, int ownerId, SaveFleetOwnerCsdPasswordRequest request, CancellationToken ct = default);
    Task<Result<(string FileName, byte[] Bytes)>> DownloadOwnerCsdFileAsync(int companyId, int ownerId, string fileType, CancellationToken ct = default);
    Task<Result<IReadOnlyList<FleetOwnerTemplateLinkDto>>> ListOwnerTemplateLinksAsync(int companyId, int ownerId, CancellationToken ct = default);
    Task<Result<FleetOwnerTemplateLinkDto>> AddOwnerTemplateLinkAsync(int companyId, AddFleetOwnerTemplateRequest request, CancellationToken ct = default);
    Task<Result<string>> DeleteOwnerTemplateLinkAsync(int companyId, int linkId, string user, CancellationToken ct = default);
    Task<Result<IReadOnlyList<FleetOwnerRuleSettingDto>>> ListOwnerRulesAsync(int companyId, int ownerId, CancellationToken ct = default);
    Task<Result<FleetOwnerRuleSettingDto>> ToggleOwnerRuleAsync(int companyId, int ownerId, ToggleFleetOwnerRuleRequest request, CancellationToken ct = default);
    Task<Result<IReadOnlyList<FleetOwnerDocumentAttachmentDto>>> ListOwnerAttachmentsAsync(int companyId, int ownerId, CancellationToken ct = default);
    Task<Result<string>> DeleteOwnerAttachmentAsync(int companyId, int attachmentId, string user, CancellationToken ct = default);
    Task<Result<bool>> ClearOwnerLogoAsync(int companyId, int ownerId, string user, CancellationToken ct = default);

    // Sub-lot D-01.189: L1021 brwRelacionaPedidoPropietario.aspx
    Task<Result<IReadOnlyList<OwnerOrderCandidateLegacyDto>>> QueryOrdersForOwnerLinkLegacyAsync(int companyId, int? ownerId = null, int? orderId = null, string? purchaseOrderRef = null, CancellationToken ct = default);
    Task<Result<IReadOnlyList<OwnerLinkedOrderLegacyDto>>> ListOwnerLinkedOrdersLegacyAsync(int companyId, int ownerId, int? orderId = null, string? purchaseOrderRef = null, CancellationToken ct = default);
    Task<Result<OwnerLinkedOrderLegacyDto>> LinkOrderToOwnerLegacyAsync(RelateOrderOwnerLegacyRequest request, CancellationToken ct = default);
    Task<Result<string>> UnlinkOrderFromOwnerLegacyAsync(RelateOrderOwnerLegacyRequest request, CancellationToken ct = default);
}
