using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Common.Results;
using Vortex.Application.Features.FuelDiesel.DTOs;

namespace Vortex.Application.Features.FuelDiesel.Services;

public partial interface IFuelDieselService
{
    Task<FuelDieselSummaryKpisDto> GetSummaryKpisAsync(CancellationToken cancellationToken = default);

    Task<List<FuelDispatchVoucherDto>> GetVouchersAsync(
        string? status = null,
        string? vehicleCode = null,
        int? driverId = null,
        CancellationToken cancellationToken = default);

    Task<FuelDispatchVoucherDto?> GetVoucherByIdAsync(int id, CancellationToken cancellationToken = default);

    Task<Result<FuelDispatchVoucherDto>> CreateVoucherAsync(
        CreateFuelDispatchVoucherRequest request,
        CancellationToken cancellationToken = default);

    Task<Result<FuelDispatchVoucherDto>> AuthorizeVoucherAsync(
        AuthorizeFuelVoucherRequest request,
        CancellationToken cancellationToken = default);

    Task<Result<FuelDispatchVoucherDto>> CancelVoucherAsync(
        int voucherId,
        string cancelledBy,
        string cancellationReason,
        CancellationToken cancellationToken = default);

    Task<List<FuelLoadingEventDto>> GetLoadingEventsAsync(
        string? status = null,
        string? tripFolio = null,
        CancellationToken cancellationToken = default);

    Task<Result<FuelLoadingEventDto>> CreateLoadingEventAsync(
        RegisterFuelLoadingEventRequest request,
        CancellationToken cancellationToken = default);

    Task<List<FuelGasStationDispensaryDto>> GetGasStationsAsync(
        bool? onlyActive = true,
        CancellationToken cancellationToken = default);

    Task<Result<FuelGasStationDispensaryDto>> CreateGasStationAsync(
        CreateGasStationRequest request,
        CancellationToken cancellationToken = default);

    Task<List<FuelPriceAgreementDto>> GetPriceAgreementsAsync(
        int? gasStationId = null,
        CancellationToken cancellationToken = default);

    Task<Result<FuelPriceAgreementDto>> CreatePriceAgreementAsync(
        CreatePriceAgreementRequest request,
        CancellationToken cancellationToken = default);

    Task<List<FuelInvoiceConciliationMatchDto>> GetConciliationMatchesAsync(
        string? matchStatus = null,
        CancellationToken cancellationToken = default);

    Task<Result<FuelInvoiceConciliationMatchDto>> ConciliateInvoiceAsync(
        ConciliateFuelInvoiceRequest request,
        CancellationToken cancellationToken = default);

    Task<Result<FuelInvoiceConciliationMatchDto>> PassToAccountsPayableAsync(
        PassToAccountsPayableRequest request,
        CancellationToken cancellationToken = default);

    Task<List<FuelTelemetryEcmComparisonDto>> GetTelemetryComparisonsAsync(
        string? vehicleCode = null,
        string? tripFolio = null,
        CancellationToken cancellationToken = default);

    Task<Result<FuelTelemetryEcmComparisonDto>> CreateEcmComparisonAsync(
        RegisterEcmTelemetryComparisonRequest request,
        CancellationToken cancellationToken = default);

    Task<Result<IReadOnlyList<Vortex.Application.Dtos.HondaFuelTariffCostingDto>>> ListHondaFuelTariffCostingsLegacyAsync(
        int companyId,
        CancellationToken cancellationToken = default);
    Task<Result<Vortex.Application.Dtos.HondaFuelTariffCostingDto>> GetHondaFuelTariffCostingByIdLegacyAsync(
        int companyId,
        int id,
        CancellationToken cancellationToken = default);
    Task<Result<Vortex.Application.Dtos.HondaFuelTariffCostingDto>> SaveHondaFuelTariffCostingLegacyAsync(
        int companyId,
        Vortex.Application.Dtos.SaveHondaFuelTariffCostingLegacyRequest request,
        string user,
        CancellationToken cancellationToken = default);
    Task<Result<string>> DeleteHondaFuelTariffCostingLegacyAsync(
        int companyId,
        int id,
        string user,
        CancellationToken cancellationToken = default);

    Task<Result<PagedResult<Vortex.Application.Dtos.YardFuelSelfConsumptionMovementDto>>> ListSelfConsumptionMovementsLegacyAsync(
        int companyId,
        Vortex.Application.Dtos.YardFuelSelfConsumptionFilterDto filter,
        CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.YardFuelSummaryMetricsDto>> GetYardFuelSummaryMetricsLegacyAsync(
        int companyId,
        long warehouseId,
        CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.YardFuelSelfConsumptionMovementDto>> RegisterYardFuelAdjustmentLegacyAsync(
        int companyId,
        Vortex.Application.Dtos.CreateYardFuelAdjustmentRequest request,
        string username,
        CancellationToken ct = default);

    // Sub-lot D-01.129 Parity (L659: brwAutorizarCargaAutoConsumo.aspx)
    Task<PagedResult<Vortex.Application.Dtos.YardFuelSelfConsumptionItemDto>> SearchYardFuelSelfConsumptionRecordsAsync(
        Vortex.Application.Dtos.YardFuelSelfConsumptionSearchRequest request,
        CancellationToken ct = default);
    Task<Result<bool>> AuthorizeYardFuelSelfConsumptionAsync(
        Vortex.Application.Dtos.AuthorizeYardFuelSelfConsumptionRequest request,
        CancellationToken ct = default);
    Task<Result<int>> BatchAuthorizeYardFuelSelfConsumptionAsync(
        Vortex.Application.Dtos.BatchAuthorizeYardFuelSelfConsumptionRequest request,
        CancellationToken ct = default);
    Task<Result<bool>> DeauthorizeYardFuelSelfConsumptionAsync(
        Vortex.Application.Dtos.DeauthorizeYardFuelSelfConsumptionRequest request,
        CancellationToken ct = default);
    Task<Result<bool>> DeleteYardFuelSelfConsumptionAsync(
        Vortex.Application.Dtos.DeleteYardFuelSelfConsumptionRequest request,
        CancellationToken ct = default);

    // Sub-lot D-01.142 Parity (L735: brwconciliacioncombustiblecxp.aspx)
    Task<Result<List<Vortex.Application.Dtos.FuelPeriodCxPReconciliationLegacyDto>>> BrowseFuelPeriodCxPReconciliationsLegacyAsync(
        Vortex.Application.Dtos.FuelPeriodCxPReconciliationFilterRequest request,
        CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.FuelPeriodCxPReconciliationLegacyDto>> ExecuteFuelPeriodCxPReconciliationLegacyAsync(
        Vortex.Application.Dtos.ExecuteFuelPeriodCxPReconciliationRequest request,
        CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.FuelPeriodCxPReconciliationLegacyDto>> ApproveAndPassFuelPeriodToCxPLegacyAsync(
        Vortex.Application.Dtos.ApproveFuelPeriodCxPReconciliationRequest request,
        CancellationToken ct = default);

    // Sub-lot D-01.143 Parity (L742: brwConciliarCargasDieselConCxP.aspx & L743: brwConciliarCargasDieselFactura.aspx)
    Task<Result<FuelLoadingEventDto>> UpdateFuelLoadLitersOrPriceLegacyAsync(
        Vortex.Application.Dtos.UpdateFuelLoadLitersOrPriceLegacyRequest request,
        CancellationToken ct = default);
    Task<Result<List<Vortex.Application.Dtos.FuelLoadCxPLinkLegacyDto>>> ListFuelLoadsLinkedToCxPLegacyAsync(
        int companyId,
        int cxPInvoiceId,
        CancellationToken ct = default);
    Task<Result<List<Vortex.Application.Dtos.FuelLoadCxPLinkLegacyDto>>> LinkFuelLoadsToCxPLegacyAsync(
        Vortex.Application.Dtos.LinkFuelLoadsToCxPLegacyRequest request,
        CancellationToken ct = default);
    Task<Result<int>> UnlinkFuelLoadsFromCxPLegacyAsync(
        Vortex.Application.Dtos.UnlinkFuelLoadsFromCxPLegacyRequest request,
        CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.FuelInvoiceMarginEvaluationLegacyDto>> GetFuelInvoiceMarginEvaluationLegacyAsync(
        int companyId,
        int vendorInvoiceId,
        CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.FuelInvoiceMarginEvaluationLegacyDto>> UpdateFuelInvoiceCommissionLegacyAsync(
        Vortex.Application.Dtos.UpdateFuelInvoiceCommissionLegacyRequest request,
        CancellationToken ct = default);
    Task<Result<List<Vortex.Application.Dtos.FuelInvoiceChargeLinkLegacyDto>>> ListFuelLoadsLinkedToVendorInvoiceLegacyAsync(
        int companyId,
        int vendorInvoiceId,
        CancellationToken ct = default);
    Task<Result<List<Vortex.Application.Dtos.FuelInvoiceChargeLinkLegacyDto>>> LinkFuelLoadsToVendorInvoiceLegacyAsync(
        Vortex.Application.Dtos.LinkFuelLoadsToVendorInvoiceLegacyRequest request,
        CancellationToken ct = default);
    Task<Result<int>> UnlinkFuelLoadsFromVendorInvoiceLegacyAsync(
        Vortex.Application.Dtos.UnlinkFuelLoadsFromVendorInvoiceLegacyRequest request,
        CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.FuelInvoiceMarginEvaluationLegacyDto>> SendFuelInvoiceReconciliationToCxPLegacyAsync(
        Vortex.Application.Dtos.SendFuelInvoiceReconciliationToCxPLegacyRequest request,
        CancellationToken ct = default);

    // Sub-lot D-01.147 Parity (L766: brwConfirmacionCargaCombustible.aspx)
    Task<Result<Vortex.Application.Dtos.FuelChargeConfirmationReportLegacyDto>> QueryFuelChargeConfirmationsLegacyAsync(
        int companyId,
        string? unitNumber = null,
        string? operatorName = null,
        int? voucherId = null,
        DateTime? startDateUtc = null,
        DateTime? endDateUtc = null,
        CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.FuelChargeConfirmationLegacyDto>> ConfirmFuelChargeLegacyAsync(
        Vortex.Application.Dtos.ConfirmFuelChargeLegacyRequest request,
        CancellationToken ct = default);

    // Sub-lot D-01.148 Parity (L774: brwConfirmarTraspasosCargasAutoconsumoEntreAlmacen.aspx)
    Task<Result<List<Vortex.Application.Dtos.SelfConsumptionFuelTransferLegacyDto>>> ListSelfConsumptionFuelTransfersLegacyAsync(
        int companyId,
        string? status = null,
        int? destinationWarehouseId = null,
        DateTime? startDateUtc = null,
        DateTime? endDateUtc = null,
        CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.SelfConsumptionFuelTransferLegacyDto>> UpsertSelfConsumptionFuelTransferLegacyAsync(
        Vortex.Application.Dtos.UpsertSelfConsumptionFuelTransferLegacyRequest request,
        CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.SelfConsumptionFuelTransferLegacyDto>> ConfirmSelfConsumptionFuelTransferLegacyAsync(
        Vortex.Application.Dtos.ConfirmSelfConsumptionFuelTransferLegacyRequest request,
        CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.SelfConsumptionFuelTransferLegacyDto>> RejectSelfConsumptionFuelTransferLegacyAsync(
        Vortex.Application.Dtos.RejectSelfConsumptionFuelTransferLegacyRequest request,
        CancellationToken ct = default);

    // Sub-lot D-01.153 Parity (L804: brwdetallerendimientothermo.aspx)
    Task<Result<Vortex.Application.Dtos.ReeferEfficiencyDetailSummaryLegacyDto>> QueryReeferEfficiencyDetailReportLegacyAsync(
        int companyId,
        string? reeferEquipmentCode = null,
        string? trailerEconomicNumber = null,
        string? operatorName = null,
        string? efficiencyStatus = null,
        DateTime? startDateUtc = null,
        DateTime? endDateUtc = null,
        CancellationToken ct = default);

    // Sub-lot D-01.155 Parity (L813: brwdispensadorespatio.aspx)
    Task<Result<Vortex.Application.Dtos.YardFuelDispenserAuditSummaryLegacyDto>> QueryYardFuelDispenserAuditsLegacyAsync(
        int companyId,
        string? tankCode = null,
        string? dispenserHoseCode = null,
        string? economicNumber = null,
        string? efficiencyStatus = null,
        DateTime? startDateUtc = null,
        DateTime? endDateUtc = null,
        CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.YardFuelDispenserAuditLegacyDto>> RegisterYardFuelDispenserAuditLegacyAsync(
        Vortex.Application.Dtos.RegisterYardFuelDispenserAuditLegacyRequest request,
        CancellationToken ct = default);

    // Wave 4 (L1214, L1222, L1225, L1234, L1236)
    Task<Result<Vortex.Application.Features.FuelDiesel.Dtos.SelfConsumptionTanksBrowserWave04ResponseDto>> GetSelfConsumptionTanksBrowserWave04Async(int companyId, string? fuelType = null, string? status = null, CancellationToken ct = default);
    Task<Result<Vortex.Application.Features.FuelDiesel.Dtos.UreaWarehouseTransferResultWave04Dto>> TransferUreaWarehouseLitersWave04Async(int companyId, Vortex.Application.Features.FuelDiesel.Dtos.UreaWarehouseTransferWave04Request request, string user = "system", CancellationToken ct = default);
    Task<Result<IReadOnlyList<Vortex.Application.Features.FuelDiesel.Dtos.SelfConsumptionFuelTransferRowWave04Dto>>> GetSelfConsumptionTransfersWave04Async(int companyId, string? status = null, CancellationToken ct = default);
    Task<Result<Vortex.Application.Features.FuelDiesel.Dtos.SelfConsumptionFuelTransferRowWave04Dto>> CreateSelfConsumptionTransferWave04Async(int companyId, Vortex.Application.Features.FuelDiesel.Dtos.CreateSelfConsumptionTransferWave04Request request, string user = "system", CancellationToken ct = default);
    Task<Result<Vortex.Application.Features.FuelDiesel.Dtos.SelfConsumptionFuelTransferRowWave04Dto>> ConfirmSelfConsumptionTransferWave04Async(int companyId, Vortex.Application.Features.FuelDiesel.Dtos.ConfirmSelfConsumptionTransferWave04Request request, string user = "system", CancellationToken ct = default);
    Task<Result<string>> DeleteSelfConsumptionTransferWave04Async(int companyId, int transferRequestId, string user = "system", CancellationToken ct = default);
    Task<Result<IReadOnlyList<Vortex.Application.Features.FuelDiesel.Dtos.DieselVoucherBitacoraRowWave04Dto>>> GetDieselVouchersBitacoraWave04Async(int companyId, int? unitId = null, string? status = null, string? search = null, CancellationToken ct = default);
    Task<Result<IReadOnlyList<Vortex.Application.Features.FuelDiesel.Dtos.RouteFuelVoucherBrowserRowWave04Dto>>> GetRouteFuelVouchersBrowserWave04Async(int companyId, string? status = null, string? search = null, CancellationToken ct = default);

    // Wave 7 (L1483 pickAgregaValeDieselConvenioVenta)
    Task<Result<Vortex.Application.Dtos.LegacyPickActionResultWave07Dto>> GetOrModifyAgreementPreFuelVoucherWave07Async(int companyId, Vortex.Application.Dtos.AgreementPreFuelVoucherWave07Request request, string user = "system", CancellationToken ct = default);
}
