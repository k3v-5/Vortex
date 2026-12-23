using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Common.Results;
using Vortex.Application.Dtos;

namespace Vortex.Application.Interfaces;

public interface ITripCashAdvanceService
{

    Task<Result<TripCashAdvanceDisbursementDto>> RequestOperatorAdvanceAsync(CreateTripCashAdvanceDisbursementRequest request, CancellationToken cancellationToken = default);
    Task<Result<TripCashAdvanceDisbursementDto>> AuthorizeOperatorAdvanceAsync(AuthorizeCashAdvanceRequest request, CancellationToken cancellationToken = default);
    Task<Result<List<TripCashAdvanceDisbursementDto>>> GetPendingDisbursementsAsync(int companyId, CancellationToken cancellationToken = default);
    Task<Result<string>> GenerateCashAdvanceVoucherAsync(int advanceId, CancellationToken cancellationToken = default);

    Task<Result<TreasuryDisbursementBatchDto>> GenerateTreasuryBatchAsync(GenerateTreasuryLayoutBatchRequest request, CancellationToken cancellationToken = default);
    Task<Result<TreasuryDisbursementBatchDto>> ConfirmBankDisbursementAsync(ApplyBankDisbursementConfirmationRequest request, CancellationToken cancellationToken = default);
    Task<Result<List<TreasuryDisbursementBatchDto>>> GetDisbursementBatchesAsync(int companyId, CancellationToken cancellationToken = default);

    Task<Result<VendorSubcontractorAdvanceDto>> RequestVendorAdvanceAsync(CreateVendorSubcontractorAdvanceRequest request, CancellationToken cancellationToken = default);
    Task<Result<VendorSubcontractorAdvanceDto>> AuthorizeVendorAdvanceAsync(AuthorizeVendorAdvanceRequest request, CancellationToken cancellationToken = default);
    Task<Result<List<VendorSubcontractorAdvanceDto>>> GetVendorAdvancesAsync(int companyId, string? status = null, CancellationToken cancellationToken = default);
    Task<Result<VendorSubcontractorAdvanceDto>> GetVendorAdvanceByIdAsync(int id, int companyId, CancellationToken cancellationToken = default);
    Task<Result<bool>> DeleteVendorAdvanceAsync(int id, int companyId, CancellationToken cancellationToken = default);
    Task<Result<bool>> SendVendorAdvanceAuthorizationNotificationAsync(int id, int companyId, CancellationToken cancellationToken = default);

    Task<Result<TeamDriverAdvanceSettlementDto>> CreateTeamDriverSettlementAsync(CreateTeamDriverAdvanceSettlementRequest request, CancellationToken cancellationToken = default);
    Task<Result<TeamDriverAdvanceSettlementDto>> ApplyTeamDriverSettlementAsync(int settlementId, string settledBy, CancellationToken cancellationToken = default);
    Task<Result<List<TeamDriverAdvanceSettlementDto>>> GetTeamDriverSettlementsAsync(int companyId, CancellationToken cancellationToken = default);

    Task<Result<RouteFixedCashAdvancePolicyDto>> UpdateFixedPolicyAsync(UpsertRouteFixedCashAdvancePolicyRequest request, CancellationToken cancellationToken = default);
    Task<Result<List<RouteFixedCashAdvancePolicyDto>>> GetFixedPoliciesAsync(int companyId, CancellationToken cancellationToken = default);
    Task<Result<RouteFixedCashAdvancePolicyDto>> GetFixedPolicyByIdAsync(int id, int companyId, CancellationToken cancellationToken = default);
    Task<Result<bool>> DeleteFixedPolicyAsync(int id, int companyId, CancellationToken cancellationToken = default);

    Task<Result<TripCashAdvanceKpisDto>> GetKpisAsync(int companyId, CancellationToken cancellationToken = default);
    Task<Result<List<CashAdvanceAuditLogDto>>> GetAuditLogsAsync(int companyId, string? entityName = null, CancellationToken cancellationToken = default);

    // Sub-lot D-01.191: L1033 brwReporteAnticiposGastosViaje.aspx
    Task<Result<TravelExpenseAdvanceReportResultLegacyDto>> QueryTravelExpenseAdvancesReportLegacyAsync(int companyId, System.DateTime? startDateUtc = null, System.DateTime? endDateUtc = null, string? operatorSearch = null, string? status = null, CancellationToken cancellationToken = default);

    // Sub-lot D-01.192: L1037 brwReporteAutorizacionAnticipoProveedor.aspx
    Task<Result<VendorAdvanceAuthorizationReportResultLegacyDto>> QueryVendorAdvanceAuthorizationsReportLegacyAsync(int companyId, int? advanceId = null, string? vendorFilter = null, string? status = null, CancellationToken cancellationToken = default);
    Task<Result<BatchAuthorizeVendorAdvancesResultLegacyDto>> BatchAuthorizeVendorAdvancesLegacyAsync(BatchAuthorizeVendorAdvancesLegacyRequest request, CancellationToken cancellationToken = default);
}
