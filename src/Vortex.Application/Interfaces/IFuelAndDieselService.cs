using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Application.Interfaces;

public interface IFuelAndDieselService
{
    Task<Result<FuelSummaryKpiDto>> GetSummaryKpisAsync(int companyId, CancellationToken ct = default);

    Task<Result<List<FuelVoucherDto>>> GetFuelVouchersAsync(int companyId, FuelVoucherFilterDto filter, CancellationToken ct = default);
    Task<Result<FuelVoucherDto>> GetFuelVoucherByIdAsync(int companyId, int id, CancellationToken ct = default);
    Task<Result<FuelVoucherDto>> CreateFuelVoucherAsync(CreateFuelVoucherDto dto, string user, CancellationToken ct = default);
    Task<Result<FuelVoucherDto>> AuthorizeFuelVoucherAsync(AuthorizeFuelVoucherDto dto, CancellationToken ct = default);
    Task<Result<bool>> CancelFuelVoucherAsync(CancelFuelVoucherDto dto, CancellationToken ct = default);

    Task<Result<List<FuelChargeDto>>> GetFuelChargesAsync(int companyId, FuelChargeFilterDto filter, CancellationToken ct = default);
    Task<Result<FuelChargeDto>> CreateFuelChargeAsync(RegisterFuelChargeDto dto, string user, CancellationToken ct = default);

    Task<Result<FuelLayoutImportBatchDto>> ImportFuelLayoutBatchAsync(ImportFuelLayoutBatchDto dto, CancellationToken ct = default);
    Task<Result<List<FuelLayoutImportBatchDto>>> GetFuelLayoutBatchesAsync(int companyId, CancellationToken ct = default);

    Task<Result<List<FuelVoucherChargeReconciliationDto>>> GetReconciliationsAsync(int companyId, CancellationToken ct = default);
    Task<Result<FuelVoucherChargeReconciliationDto>> ReconcileFuelChargeAsync(ReconcileFuelChargeDto dto, CancellationToken ct = default);

    Task<Result<int>> DisperseChargesToSettlementAsync(DisperseFuelToSettlementDto dto, CancellationToken ct = default);

    Task<Result<List<FuelStationConvenioDto>>> GetFuelStationsAsync(int companyId, bool? activeOnly = null, CancellationToken ct = default);
    Task<Result<FuelStationConvenioDto>> CreateFuelStationAsync(CreateFuelStationDto dto, string user, CancellationToken ct = default);
    Task<Result<FuelStationConvenioDto>> UpdateFuelStationAsync(int companyId, int id, CreateFuelStationDto dto, string user, CancellationToken ct = default);

    Task<Result<FuelTaxBreakdownResultDto>> CalculateFuelTaxBreakdownAsync(int companyId, DateTime referenceDate, string fuelType, FuelTaxBreakdownInputDto input, CancellationToken ct = default);
    Task<Result<LegacyDieselChargeResultDto>> SaveLegacyDieselChargeAsync(SaveLegacyDieselChargeRequest request, CancellationToken ct = default);
    Task<Result<string>> DeleteLegacyDieselChargeAsync(int companyId, int chargeId, string user, CancellationToken ct = default);
    Task<Result<TripLogDieselChargesReportDto>> GetTripLogDieselChargesWithGpsAsync(int companyId, int? tripId, string? tripFolio, CancellationToken ct = default);

    Task<Result<FuelPurchaseCostingLegacyDto?>> GetFuelPurchaseCostingByIdLegacyAsync(int companyId, int id, CancellationToken ct = default);
    Task<Result<FuelPurchaseCostingLegacyDto>> SaveFuelPurchaseCostingV1LegacyAsync(int companyId, SaveFuelPurchaseCostingHeaderLegacyRequest request, string user, CancellationToken ct = default);
    Task<Result<FuelPurchaseCostingLegacyDto>> SaveFuelPurchaseCostingV2LegacyAsync(int companyId, SaveFuelPurchaseCostingHeaderLegacyRequest request, string user, CancellationToken ct = default);
    Task<Result<string>> DeleteFuelPurchaseCostingLegacyAsync(int companyId, int id, string user, CancellationToken ct = default);
    Task<Result<List<FuelPurchaseCostingConventionItemDto>>> GetFuelPurchaseCostingDetailsV1LegacyAsync(int companyId, int idCosteo, CancellationToken ct = default);
    Task<Result<FuelPurchaseCostingConventionItemDto>> SaveFuelPurchaseCostingDetailV1LegacyAsync(int companyId, SaveFuelPurchaseCostingDetailV1Request request, string user, CancellationToken ct = default);
    Task<Result<string>> DeleteFuelPurchaseCostingDetailV1LegacyAsync(int companyId, int detailId, string user, CancellationToken ct = default);
    Task<Result<AgreementFuelEfficiencyLegacyDto>> GetAgreementEfficiencyLegacyAsync(int companyId, int agreementId, CancellationToken ct = default);
    Task<Result<List<FuelPurchaseCostingDetailV2Dto>>> GetFuelPurchaseCostingDetailsV2LegacyAsync(int companyId, int idCosteo, CancellationToken ct = default);
    Task<Result<FuelPurchaseCostingDetailV2Dto>> SaveFuelPurchaseCostingDetailV2LegacyAsync(int companyId, SaveFuelPurchaseCostingDetailV2Request request, string user, CancellationToken ct = default);
    Task<Result<string>> DeleteFuelPurchaseCostingDetailV2LegacyAsync(int companyId, int detailId, string user, CancellationToken ct = default);
    Task<Result<string>> DeleteAllFuelPurchaseCostingDetailsV2LegacyAsync(int companyId, int idCosteo, string user, CancellationToken ct = default);

    Task<Result<FuelDieselPriceLegacyDto>> SaveFuelDieselPriceLegacyAsync(SaveFuelDieselPriceLegacyRequest request, CancellationToken ct = default);
    Task<Result<string>> DeleteFuelDieselPriceLegacyAsync(int companyId, int id, string user, CancellationToken ct = default);
    Task<Result<FuelDieselPriceLegacyDto?>> GetFuelDieselPriceByIdLegacyAsync(int companyId, int id, CancellationToken ct = default);
    Task<Result<List<FuelDieselPriceLegacyDto>>> GetFuelDieselPricesLegacyAsync(int companyId, CancellationToken ct = default);

    Task<Result<Vortex.Application.Dtos.DieselDispensingStationLegacyDto>> SaveDieselDispensingStationLegacyAsync(Vortex.Application.Dtos.SaveDieselDispensingStationLegacyRequest request, CancellationToken ct = default);
    Task<Result<string>> DeleteDieselDispensingStationLegacyAsync(int companyId, int id, string user, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.DieselDispensingStationLegacyDto>> GetDieselDispensingStationByIdLegacyAsync(int companyId, int id, CancellationToken ct = default);
    Task<Result<System.Collections.Generic.IReadOnlyList<Vortex.Application.Dtos.DieselDispensingStationLegacyDto>>> GetDieselDispensingStationsLegacyAsync(int companyId, CancellationToken ct = default);

    // Sub-lot D-01.194: L1048 brwReporteCargasDiesel.aspx
    Task<Result<DieselFuelChargeReportResultLegacyDto>> QueryDieselFuelChargesReportLegacyAsync(int companyId, System.DateTime? startDateUtc = null, System.DateTime? endDateUtc = null, string? tripFolio = null, string? driverName = null, string? unitCode = null, string? stationName = null, int? chargeId = null, int? settledMode = null, decimal? minLiters = null, CancellationToken ct = default);
}
