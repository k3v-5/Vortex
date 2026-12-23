using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Features.ExtraordinaryExpensesAudit.Dtos;

namespace Vortex.Application.Features.ExtraordinaryExpensesAudit.Services;

public interface IExtraordinaryExpenseAuditService
{
    Task<ExtraordinaryExpenseAuditKpisDto> GetKpisAsync(int companyId, CancellationToken ct = default);
    Task<IReadOnlyList<ExtraordinaryExpenseReceiptDto>> GetReceiptsAsync(int companyId, int? driverId = null, CancellationToken ct = default);
    Task<ExtraordinaryExpenseReceiptDto?> GetReceiptByIdAsync(int id, CancellationToken ct = default);
    Task<ExtraordinaryExpenseReceiptDto> CreateReceiptAsync(CreateExtraordinaryExpenseReceiptRequest request, CancellationToken ct = default);
    Task<ExtraordinaryExpenseReceiptDto> AuthorizeReceiptAsync(AuthorizeExpenseReceiptRequest request, CancellationToken ct = default);
    Task<IReadOnlyList<TripSettlementAuditLogDto>> GetSettlementAuditLogsAsync(int companyId, int? tripAssignmentId = null, CancellationToken ct = default);
    Task<TripSettlementAuditLogDto> CreateSettlementAuditLogAsync(CreateTripSettlementAuditLogRequest request, CancellationToken ct = default);
    Task<IReadOnlyList<TripSettlementCommentDto>> GetSettlementCommentsAsync(int companyId, int tripAssignmentId, CancellationToken ct = default);
    Task<TripSettlementCommentDto> CreateSettlementCommentAsync(CreateTripSettlementCommentRequest request, CancellationToken ct = default);
    Task<IReadOnlyList<OperationCancellationReasonDto>> GetCancellationReasonsAsync(int companyId, string? moduleCategory = null, CancellationToken ct = default);
    Task<OperationCancellationReasonDto> CreateCancellationReasonAsync(CreateOperationCancellationReasonRequest request, CancellationToken ct = default);
    Task<IReadOnlyList<ReasonToExpenseConceptMappingDto>> GetReasonMappingsAsync(int companyId, CancellationToken ct = default);
    Task<ReasonToExpenseConceptMappingDto> CreateReasonMappingAsync(CreateReasonToExpenseConceptMappingRequest request, CancellationToken ct = default);
    Task<IReadOnlyList<OperationalStatusAuditLogDto>> GetStatusAuditLogsAsync(int companyId, string? entityType = null, int? entityId = null, CancellationToken ct = default);
    Task<OperationalStatusAuditLogDto> CreateStatusAuditLogAsync(CreateOperationalStatusAuditLogRequest request, CancellationToken ct = default);
    Task<IReadOnlyList<OperationalMovementCatalogTypeDto>> GetMovementTypesAsync(int companyId, CancellationToken ct = default);
    Task<OperationalMovementCatalogTypeDto> CreateMovementTypeAsync(CreateOperationalMovementCatalogTypeRequest request, CancellationToken ct = default);
    Task<IReadOnlyList<OperationalAccountMovementDto>> GetAccountMovementsAsync(int companyId, CancellationToken ct = default);
    Task<OperationalAccountMovementDto> CreateAccountMovementAsync(CreateOperationalAccountMovementRequest request, CancellationToken ct = default);
    Task<IReadOnlyList<AutomaticReplenishmentMovementDto>> GetReplenishmentsAsync(int companyId, CancellationToken ct = default);
    Task<AutomaticReplenishmentMovementDto> CreateReplenishmentAsync(CreateAutomaticReplenishmentMovementRequest request, CancellationToken ct = default);
    Task<AutomaticReplenishmentMovementDto> AuthorizeReplenishmentAsync(int id, string authorizedByUser, decimal approvedAmount, CancellationToken ct = default);
    Task<AutomaticReplenishmentMovementDto> DisapproveReplenishmentAsync(DisapproveReplenishmentRequest request, CancellationToken ct = default);

    Task<Vortex.Common.Results.Result<Vortex.Application.Dtos.ExtraordinaryExpenseReceiptLegacyHeaderDto>> GetExpenseReceiptLegacyByIdAsync(int companyId, int receiptId, IReadOnlyList<int>? excludeIds = null, CancellationToken ct = default);
    Task<Vortex.Common.Results.Result<Vortex.Application.Dtos.ExtraordinaryExpenseReceiptLegacyHeaderDto>> GetOperatorPendingExpenseItemsLegacyAsync(int companyId, int driverEmployeeId, int? receiptId = null, IReadOnlyList<int>? excludeIds = null, CancellationToken ct = default);
    Task<Vortex.Common.Results.Result<Vortex.Application.Dtos.ExtraordinaryExpenseReceiptLegacyHeaderDto>> SavePendingExpenseReceiptLegacyAsync(Vortex.Application.Dtos.SavePendingExtraordinaryReceiptLegacyRequest request, CancellationToken ct = default);
    Task<Vortex.Common.Results.Result<Vortex.Application.Dtos.ExtraordinaryExpenseReceiptLegacyHeaderDto>> MarkExpenseReceiptForPaymentSignatureAsync(int companyId, int receiptId, string user, bool lockAsPaidOrDeposited = false, CancellationToken ct = default);
    Task<Vortex.Common.Results.Result<string>> CancelExpenseReceiptLegacyAsync(int companyId, int receiptId, string user, CancellationToken ct = default);
    Task<Vortex.Common.Results.Result<string>> UnlinkExpenseFromReceiptLegacyAsync(int companyId, int receiptId, int expenseId, string user, CancellationToken ct = default);
    Task<Vortex.Common.Results.Result<string>> DeleteExtraordinaryExpenseItemLegacyAsync(int companyId, int expenseId, string user, CancellationToken ct = default);

    // Sub-lot D-01.190: L1026 brwRelacionMotivoConcepto.aspx
    Task<Vortex.Common.Results.Result<Vortex.Application.Dtos.ReasonConceptUniverseResultLegacyDto>> QueryReasonConceptUniverseLegacyAsync(int companyId, int expenseConceptId, string? search = null, CancellationToken ct = default);
    Task<Vortex.Common.Results.Result<IReadOnlyList<Vortex.Application.Dtos.ConceptLinkedReasonMappingLegacyDto>>> BatchAssignReasonsToConceptLegacyAsync(int companyId, Vortex.Application.Dtos.BatchAssignReasonsConceptLegacyRequest request, CancellationToken ct = default);
    Task<Vortex.Common.Results.Result<string>> BatchRemoveReasonConceptMappingsLegacyAsync(int companyId, Vortex.Application.Dtos.BatchRemoveReasonMappingsLegacyRequest request, CancellationToken ct = default);
}
