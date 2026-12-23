using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Features.SubcontractorCarriers.Dtos;
using Vortex.Common.Results;

namespace Vortex.Application.Features.SubcontractorCarriers;

public interface ISubcontractorCarrierService
{
    Task<Result<IReadOnlyList<SubcontractorCarrierDto>>> GetCarriersAsync(int companyId, CancellationToken ct = default);
    Task<Result<SubcontractorCarrierDto>> GetCarrierByIdAsync(int id, CancellationToken ct = default);
    Task<Result<SubcontractorCarrierDto>> CreateCarrierAsync(CreateSubcontractorCarrierRequest request, CancellationToken ct = default);
    Task<Result<SubcontractorCarrierDto>> UpdateCarrierAsync(UpdateSubcontractorCarrierRequest request, CancellationToken ct = default);

    Task<Result<IReadOnlyList<SubcontractorBankAccountDto>>> GetBankAccountsAsync(int carrierId, CancellationToken ct = default);
    Task<Result<SubcontractorBankAccountDto>> CreateBankAccountAsync(CreateSubcontractorBankAccountRequest request, CancellationToken ct = default);

    Task<Result<SubcontractorVehicleAssignmentDto>> AssignVehicleAsync(AssignSubcontractorVehicleRequest request, CancellationToken ct = default);

    Task<Result<IReadOnlyList<SubcontractorTripAgreementDto>>> GetTripAgreementsAsync(int companyId, CancellationToken ct = default);
    Task<Result<SubcontractorTripAgreementDto>> GetTripAgreementByIdAsync(int id, CancellationToken ct = default);
    Task<Result<SubcontractorTripAgreementDto>> CreateTripAgreementAsync(CreateSubcontractorTripAgreementRequest request, CancellationToken ct = default);

    Task<Result<IReadOnlyList<SubcontractorTripAdvanceDto>>> GetAdvancesByAgreementAsync(int agreementId, CancellationToken ct = default);
    Task<Result<SubcontractorTripAdvanceDto>> RequestAdvanceAsync(RequestSubcontractorAdvanceRequest request, CancellationToken ct = default);
    Task<Result<SubcontractorTripAdvanceDto>> AuthorizeAdvanceAsync(int advanceId, string authorizedByUser, CancellationToken ct = default);

    Task<Result<SubcontractorTripAgreementDto>> ReconcileTripInvoiceAsync(ReconcileTripInvoiceRequest request, CancellationToken ct = default);

    Task<Result<IReadOnlyList<SubcontractorLogisticsTrackingDto>>> GetTrackingHistoryAsync(int carrierId, int orderId, CancellationToken ct = default);
    Task<Result<SubcontractorLogisticsTrackingDto>> CreateTrackingEventAsync(CreateLogisticsTrackingRequest request, CancellationToken ct = default);

    Task<Result<SubcontractorDashboardKpisDto>> GetDashboardKpisAsync(int companyId, CancellationToken ct = default);

    Task<Result<Vortex.Application.Features.BeneficiaryMaster.Dtos.LegacyBankAccountCatalogsDto>> GetOwnerBankCatalogsLegacyAsync(int companyId, CancellationToken ct = default);
    Task<Result<IReadOnlyList<OwnerBankAccountLegacyDto>>> ListOwnerBankAccountsLegacyAsync(int companyId, int? ownerCarrierId, CancellationToken ct = default);
    Task<Result<OwnerBankAccountLegacyDto>> GetOwnerBankAccountLegacyByIdAsync(int companyId, int accountId, CancellationToken ct = default);
    Task<Result<OwnerBankAccountLegacyDto>> SaveOwnerBankAccountLegacyAsync(int companyId, SaveOwnerBankAccountLegacyRequest request, string user, CancellationToken ct = default);
    Task<Result<string>> DeleteOwnerBankAccountLegacyAsync(int companyId, int accountId, string user, CancellationToken ct = default);

    // Wave 2 (L1133 brwReportePedidosTransportistas.aspx)
    Task<Result<CarrierOrdersReportWave02Dto>> QueryCarrierOrdersReportWave02Async(int companyId, int? carrierId = null, string? orderFolio = null, string? status = null, string? currency = null, CancellationToken ct = default);
    Task<Result<CarrierOrderActionWave02Response>> RelateOrderCarrierWave02Async(int companyId, RelateOrderCarrierWave02Request request, CancellationToken ct = default);
    Task<Result<CarrierOrderActionWave02Response>> AuthorizeCarrierOrderWave02Async(int companyId, int agreementId, string? performedBy = null, CancellationToken ct = default);
    Task<Result<CarrierOrderActionWave02Response>> CancelCarrierOrderWave02Async(int companyId, int agreementId, string? performedBy = null, CancellationToken ct = default);
}
