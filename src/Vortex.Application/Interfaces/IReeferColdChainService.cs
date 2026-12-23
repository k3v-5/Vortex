using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Application.Interfaces;

public interface IReeferColdChainService
{

    Task<Result<ReeferColdChainDashboardSummaryDto>> GetDashboardSummaryAsync(int companyId, CancellationToken ct = default);

    Task<Result<ReeferUnitAssetDto>> CreateReeferUnitAssetAsync(CreateReeferUnitAssetDto dto, int companyId, string user, CancellationToken ct = default);
    Task<PagedResult<ReeferUnitAssetDto>> GetReeferUnitAssetsAsync(int companyId, int page = 1, int pageSize = 20, string? search = null, CancellationToken ct = default);
    Task<Result<ReeferUnitAssetDto>> GetReeferUnitAssetByIdAsync(int id, int companyId, CancellationToken ct = default);

    Task<Result<ColdChainTripOrderDto>> CreateColdChainTripOrderAsync(CreateColdChainTripOrderDto dto, int companyId, string user, CancellationToken ct = default);
    Task<PagedResult<ColdChainTripOrderDto>> GetColdChainTripOrdersAsync(int companyId, int page = 1, int pageSize = 20, string? status = null, string? cargoType = null, CancellationToken ct = default);
    Task<Result<ColdChainTripOrderDto>> GetColdChainTripOrderByIdAsync(int id, int companyId, CancellationToken ct = default);
    Task<Result<ColdChainTripOrderDto>> CertifyPreCoolingAsync(int tripOrderId, int companyId, string certifiedBy, CancellationToken ct = default);

    Task<Result<ReeferTemperatureTelemetryDto>> IngestReeferTelemetryAsync(IngestReeferTelemetryDto dto, int companyId, string user, CancellationToken ct = default);
    Task<PagedResult<ReeferTemperatureTelemetryDto>> GetTelemetryHistoryByTripAsync(int tripOrderId, int companyId, int page = 1, int pageSize = 50, CancellationToken ct = default);

    Task<Result<ReeferFuelVoucherAndEfficiencyDto>> CreateReeferFuelVoucherAsync(RegisterReeferFuelVoucherDto dto, int companyId, string user, CancellationToken ct = default);
    Task<PagedResult<ReeferFuelVoucherAndEfficiencyDto>> GetFuelVouchersAsync(int companyId, int page = 1, int pageSize = 20, CancellationToken ct = default);

    Task<Result<PreCoolingInspectionCertificateDto>> CreatePreCoolingCertificateAsync(CreatePreCoolingInspectionCertificateDto dto, int companyId, string user, CancellationToken ct = default);
    Task<PagedResult<PreCoolingInspectionCertificateDto>> GetPreCoolingCertificatesAsync(int companyId, int page = 1, int pageSize = 20, CancellationToken ct = default);

    Task<Result<ReeferUnitAssetDto>> UpdateReeferUnitAssetLegacyAsync(UpdateReeferUnitAssetLegacyRequest dto, int companyId, string user, CancellationToken ct = default);
    Task<Result<string>> DeleteReeferUnitAssetLegacyAsync(int id, int companyId, string user, CancellationToken ct = default);
    Task<Result<IReadOnlyList<FleetUnitSubTypeClassLegacyDto>>> GetUnitSubTypeClassesLegacyAsync(int companyId, CancellationToken ct = default);
    Task<Result<FleetUnitSubTypeClassLegacyDto>> SaveUnitSubTypeClassLegacyAsync(SaveFleetUnitSubTypeClassLegacyRequest request, int companyId, string user, CancellationToken ct = default);
    Task<Result<string>> DeleteUnitSubTypeClassLegacyAsync(int id, int companyId, string user, CancellationToken ct = default);
    Task<Result<IReadOnlyList<ReeferUnitSubTypeLegacyDto>>> GetReeferUnitSubTypesLegacyAsync(int companyId, bool onlyRefrigerated = true, CancellationToken ct = default);
    Task<Result<ReeferUnitSubTypeLegacyDto>> SaveReeferUnitSubTypeLegacyAsync(SaveReeferUnitSubTypeLegacyRequest request, int companyId, string user, CancellationToken ct = default);
    Task<Result<string>> DeleteReeferUnitSubTypeLegacyAsync(int id, int companyId, string user, CancellationToken ct = default);

    Task<Result<IReadOnlyList<ReeferDieselLogLegacyDto>>> QueryThermoTripMonitoringLegacyAsync(QueryThermoTripMonitoringLegacyRequest request, CancellationToken ct = default);
    Task<Result<ReeferDieselLogLegacyDto>> GetDieselThermoHoursLegacyAsync(int companyId, int assignmentOrderId, int? trailerId, CancellationToken ct = default);
    Task<Result<ReeferDieselLogLegacyDto>> SaveDieselThermoHoursLegacyAsync(SaveDieselThermoHoursLegacyRequest request, CancellationToken ct = default);
    Task<Result<ReeferDieselLogLegacyDto>> UpdateThermoTripMilestoneLegacyAsync(UpdateThermoTripMilestoneLegacyRequest request, CancellationToken ct = default);
    Task<Result<SettleDieselThermoResultLegacyDto>> SettleDieselThermoLogsLegacyAsync(SettleDieselThermoLogsLegacyRequest request, CancellationToken ct = default);

    // Wave 4 (L1215 brwtelemetriatemperaturas.aspx)
    Task<Result<ReeferTempTelemetryBrowserWave04ResponseDto>> GetTemperatureTelemetryBrowserWave04Async(int companyId, string? reeferEquipmentCode = null, System.DateTime? fromUtc = null, System.DateTime? toUtc = null, CancellationToken ct = default);
}
