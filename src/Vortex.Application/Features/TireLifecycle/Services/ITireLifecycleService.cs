using Vortex.Application.Features.TireLifecycle.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Application.Features.TireLifecycle.Services;

public interface ITireLifecycleService
{

    Task<Result<TireMaster>> CreateTireAsync(CreateTireMasterRequest request, CancellationToken ct = default);
    Task<Result<TireMaster>> UpdateTireAsync(UpdateTireMasterRequest request, CancellationToken ct = default);
    Task<Result<TireMaster>> GetTireByIdAsync(int id, CancellationToken ct = default);
    Task<Result<IReadOnlyList<TireMaster>>> GetAllTiresAsync(string? status = null, int? warehouseId = null, CancellationToken ct = default);

    Task<Result<TireAssignmentMount>> MountTireAsync(MountTireRequest request, CancellationToken ct = default);
    Task<Result<TireAssignmentMount>> UnmountTireAsync(UnmountTireRequest request, CancellationToken ct = default);
    Task<Result<IReadOnlyList<TireAssignmentMount>>> GetMountHistoryAsync(int tireId, CancellationToken ct = default);
    Task<Result<IReadOnlyList<TireAssignmentMount>>> GetCurrentUnitTiresAsync(int unitId, CancellationToken ct = default);

    Task<Result<TireLifecycleInspection>> CreateInspectionAsync(RecordTireLifecycleInspectionRequest request, CancellationToken ct = default);
    Task<Result<IReadOnlyList<TireLifecycleInspection>>> GetTireInspectionsAsync(int tireId, CancellationToken ct = default);

    Task<Result<TireProcessRetreadOrder>> CreateRetreadOrderAsync(CreateRetreadOrderRequest request, CancellationToken ct = default);
    Task<Result<TireProcessRetreadOrder>> ReceiveRetreadOrderAsync(ReceiveRetreadOrderRequest request, CancellationToken ct = default);
    Task<Result<IReadOnlyList<TireProcessRetreadOrder>>> GetRetreadOrdersAsync(string? status = null, CancellationToken ct = default);

    Task<Result<TireScrapDisposal>> ScrapTireAsync(ScrapTireRequest request, CancellationToken ct = default);
    Task<Result<IReadOnlyList<TireScrapDisposal>>> GetScrappedTiresAsync(CancellationToken ct = default);

    Task<Result<TireBrand>> CreateBrandAsync(CreateTireBrandRequest request, CancellationToken ct = default);
    Task<Result<IReadOnlyList<TireBrand>>> GetBrandsAsync(CancellationToken ct = default);
    Task<Result<TireSize>> CreateSizeAsync(CreateTireSizeRequest request, CancellationToken ct = default);
    Task<Result<IReadOnlyList<TireSize>>> GetSizesAsync(CancellationToken ct = default);
    Task<Result<TireModel>> CreateModelAsync(CreateTireModelRequest request, CancellationToken ct = default);
    Task<Result<IReadOnlyList<TireModel>>> GetModelsAsync(CancellationToken ct = default);
    Task<Result<TirePositionScheme>> CreatePositionSchemeAsync(CreateTirePositionSchemeRequest request, CancellationToken ct = default);
    Task<Result<IReadOnlyList<TirePositionScheme>>> GetPositionSchemesAsync(CancellationToken ct = default);
    Task<Result<TireDamageType>> CreateDamageTypeAsync(CreateTireDamageTypeRequest request, CancellationToken ct = default);
    Task<Result<IReadOnlyList<TireDamageType>>> GetDamageTypesAsync(CancellationToken ct = default);
    Task<Result<LegacyTireDamageClassificationResultDto>> GetDamageTypeByIdAsync(int id, CancellationToken ct = default);
    Task<Result<LegacyTireDamageClassificationResultDto>> SaveLegacyDamageTypeAsync(SaveLegacyTireDamageClassificationRequest request, string user, CancellationToken ct = default);
    Task<Result<string>> DeleteLegacyDamageTypeAsync(int id, string user, CancellationToken ct = default);

    Task<Result<IReadOnlyList<TireDamageClassificationDropdownItemDto>>> GetTireDamageClassificationDropdownAsync(int companyId, CancellationToken ct = default);
    Task<Result<IReadOnlyList<TireDamageCatalogLegacyItemDto>>> ListTireDamageCatalogLegacyAsync(int companyId, int? idFilter = null, string? nameFilter = null, CancellationToken ct = default);
    Task<Result<TireDamageCatalogLegacyItemDto>> GetTireDamageCatalogLegacyByIdAsync(int companyId, int id, CancellationToken ct = default);
    Task<Result<TireDamageCatalogLegacyItemDto>> SaveTireDamageCatalogLegacyAsync(int companyId, SaveTireDamageCatalogLegacyRequest request, string user, CancellationToken ct = default);
    Task<Result<string>> DeleteTireDamageCatalogLegacyAsync(int companyId, int id, string user, CancellationToken ct = default);

    Task<Result<DualPairingCheckResult>> CheckDualPairingAsync(DualPairingCheckRequest request, CancellationToken ct = default);
    Task<Result<TireLifecycleMetricsDto>> GetMetricsAsync(CancellationToken ct = default);

    Task<Result<Vortex.Application.Dtos.TireInspectionLegacyCatalogsDto>> GetTireInspectionLegacyCatalogsAsync(int companyId, CancellationToken ct = default);
    Task<Result<IReadOnlyList<Vortex.Application.Dtos.TireInspectionLegacyDetailDto>>> ListTireInspectionsLegacyAsync(int companyId, int? unitId = null, int? tireId = null, string? search = null, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.TireInspectionLegacyDetailDto>> GetTireInspectionLegacyByIdAsync(int companyId, int inspectionId, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.TireLastSnapshotLegacyDto>> GetTireLastSnapshotLegacyAsync(int companyId, int tireId, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.SaveTireInspectionLegacyResultDto>> SaveTireInspectionLegacyAsync(int companyId, Vortex.Application.Dtos.SaveTireInspectionLegacyRequest request, string user, CancellationToken ct = default);
    Task<Result<string>> DeleteTireInspectionLegacyAsync(int companyId, int inspectionId, string user, CancellationToken ct = default);

    Task<Result<Vortex.Application.Dtos.ValidateTireUniqueFolioResponse>> ValidateTireUniqueFolioLegacyAsync(int companyId, int folio, int? currentId = null, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.GetTireLastConsecutiveResponse>> GetTireLastConsecutiveLegacyAsync(int companyId, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.TireAssetLegacyDto>> GetTireAssetLegacyByIdAsync(int companyId, int id, CancellationToken ct = default);
    Task<Result<IReadOnlyList<Vortex.Application.Dtos.TireAssetLegacyDto>>> ListTireAssetsLegacyAsync(int companyId, string? search = null, int? warehouseId = null, int? statusId = null, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.TireAssetLegacyDto>> SaveTireAssetLegacyAsync(int companyId, Vortex.Application.Dtos.SaveTireAssetLegacyRequest request, string user, CancellationToken ct = default);
    Task<Result<string>> DeleteTireAssetLegacyAsync(int companyId, int id, string user, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.BulkUploadTiresLegacyResult>> BulkUploadTiresLegacyAsync(int companyId, Vortex.Application.Dtos.BulkUploadTiresLegacyRequest request, string user, CancellationToken ct = default);

    Task<Result<IReadOnlyList<Vortex.Application.Dtos.TireRetreadOrderLegacyDto>>> ListTireRetreadOrdersLegacyAsync(int companyId, string? status = null, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.TireRetreadOrderLegacyDto>> GetTireRetreadOrderByIdLegacyAsync(int companyId, int id, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.TireRetreadOrderLegacyDto>> GetTireRetreadOrderByTokenLegacyAsync(int companyId, string token, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.TireRetreadOrderLegacyDto>> SaveTireRetreadOrderLegacyAsync(int companyId, Vortex.Application.Dtos.SaveTireRetreadOrderLegacyRequest request, string user, CancellationToken ct = default);
    Task<Result<string>> CancelTireRetreadOrderLegacyAsync(int companyId, int id, string user, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.TireRetreadOrderDetailItemDto>> AddTireRetreadDetailItemLegacyAsync(int companyId, Vortex.Application.Dtos.AddTireRetreadDetailItemRequest request, string user, CancellationToken ct = default);
    Task<Result<string>> DeleteTireRetreadDetailItemLegacyAsync(int companyId, int id, string user, CancellationToken ct = default);

    Task<Result<IReadOnlyList<Vortex.Application.Dtos.TireBrandModelAssignmentLegacyDto>>> ListTireBrandAssignmentsLegacyAsync(int companyId, string? search = null, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.TireBrandModelAssignmentLegacyDto>> GetTireBrandAssignmentByIdLegacyAsync(int companyId, int id, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.TireBrandModelAssignmentLegacyDto>> SaveTireBrandAssignmentLegacyAsync(int companyId, Vortex.Application.Dtos.SaveTireBrandModelAssignmentLegacyRequest request, string user, CancellationToken ct = default);
    Task<Result<string>> DeleteTireBrandAssignmentLegacyAsync(int companyId, int id, string user, CancellationToken ct = default);
    Task<Result<IReadOnlyList<Vortex.Application.Dtos.TireConditionCatalogLegacyDto>>> ListTireConditionsLegacyAsync(int companyId, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.TireConditionCatalogLegacyDto>> SaveTireConditionLegacyAsync(int companyId, Vortex.Application.Dtos.SaveTireConditionLegacyRequest request, string user, CancellationToken ct = default);

    Task<Result<Vortex.Application.Dtos.TireBrandCatalogLegacyDto>> GetTireBrandCatalogLegacyByIdAsync(int companyId, int id, CancellationToken ct = default);
    Task<Result<IReadOnlyList<Vortex.Application.Dtos.TireBrandCatalogLegacyDto>>> ListTireBrandCatalogsLegacyAsync(int companyId, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.TireBrandCatalogLegacyDto>> SaveTireBrandCatalogLegacyAsync(int companyId, Vortex.Application.Dtos.SaveTireBrandCatalogLegacyRequest request, string user, CancellationToken ct = default);
    Task<Result<string>> DeleteTireBrandCatalogLegacyAsync(int companyId, int id, string user, CancellationToken ct = default);

    Task<Result<Vortex.Application.Dtos.TireSizeCatalogLegacyDto>> GetTireSizeCatalogLegacyByIdAsync(int companyId, int id, CancellationToken ct = default);
    Task<Result<IReadOnlyList<Vortex.Application.Dtos.TireSizeCatalogLegacyDto>>> ListTireSizesCatalogLegacyAsync(int companyId, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.TireSizeCatalogLegacyDto>> SaveTireSizeCatalogLegacyAsync(int companyId, Vortex.Application.Dtos.SaveTireSizeCatalogLegacyRequest request, string user, CancellationToken ct = default);
    Task<Result<string>> DeleteTireSizeCatalogLegacyAsync(int companyId, int id, string user, CancellationToken ct = default);

    Task<Result<Vortex.Application.Dtos.TireModelLegacyResponse>> GetTireModelLegacyByIdAsync(int companyId, int id, CancellationToken ct = default);
    Task<Result<IReadOnlyList<Vortex.Application.Dtos.TireModelLegacyResponse>>> ListTireModelsLegacyAsync(int companyId, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.TireModelLegacyOperationResult>> SaveTireModelLegacyAsync(int companyId, Vortex.Application.Dtos.SaveTireModelLegacyRequest request, string user, CancellationToken ct = default);
    Task<Result<string>> DeleteTireModelLegacyAsync(int companyId, int id, string user, CancellationToken ct = default);

    Task<Result<IReadOnlyList<Vortex.Application.Dtos.TirePositionLegacyDto>>> ListTirePositionsLegacyAsync(int companyId, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.TirePositionLegacyDto>> GetTirePositionLegacyByIdAsync(int companyId, int id, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.TirePositionLegacyOperationResult>> SaveTirePositionLegacyAsync(int companyId, Vortex.Application.Dtos.SaveTirePositionLegacyRequest request, string user, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.TirePositionLegacyOperationResult>> DeleteTirePositionLegacyAsync(int companyId, int id, string user, CancellationToken ct = default);

    Task<Result<IReadOnlyList<Vortex.Application.Dtos.TireUsageTypeLegacyDto>>> ListTireUsageTypesLegacyAsync(int companyId, int? idFilter = null, string? nombre = null, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.TireUsageTypeLegacyDto>> GetTireUsageTypeByIdLegacyAsync(int companyId, int id, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.TireUsageTypeLegacyDto>> SaveTireUsageTypeLegacyAsync(int companyId, Vortex.Application.Dtos.SaveTireUsageTypeLegacyRequest request, string user, CancellationToken ct = default);
    Task<Result<string>> DeleteTireUsageTypeLegacyAsync(int companyId, int id, string user, CancellationToken ct = default);

    Task<Result<IReadOnlyList<Vortex.Application.Dtos.TireTypeCatalogLegacyDto>>> ListTireTypesLegacyAsync(int companyId, int? id = null, string? nombre = null, string? marca = null, string? modelo = null, string? medida = null, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.TireTypeCatalogLegacyDto>> GetTireTypeByIdLegacyAsync(int companyId, int id, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.TireTypeCatalogLegacyDto>> SaveTireTypeLegacyAsync(int companyId, Vortex.Application.Dtos.SaveTireTypeCatalogLegacyRequest request, string user, CancellationToken ct = default);
    Task<Result<string>> DeleteTireTypeLegacyAsync(int companyId, int id, string user, CancellationToken ct = default);

    // Sub-lot D-01.204: L1108 brwReporteInspecciones.aspx (stp_InspeccionesReporte_Llantas_List_v2)
    Task<Result<Vortex.Application.Dtos.TireInspectionsReportResultLegacyDto>> QueryTireInspectionsReportLegacyAsync(int companyId, int? inspectionId = null, string? unitCode = null, string? tireEconomicNumber = null, string? positionCode = null, string? damageFilter = null, string? inspectorName = null, decimal? maxAverageDepthMm = null, System.DateTime? startDateUtc = null, System.DateTime? endDateUtc = null, CancellationToken ct = default);

    // Wave 1: L1113 brwReporteLlantas.aspx
    Task<Result<Vortex.Application.Dtos.TiresMasterReportResultLegacyDto>> QueryTiresMasterReportLegacyAsync(int companyId, int? tireId = null, string? warehouseName = null, string? economicNumber = null, string? status = null, string? treadPatternType = null, decimal? maxTreadDepthMm = null, decimal? minCost = null, System.DateTime? startDateUtc = null, System.DateTime? endDateUtc = null, CancellationToken ct = default);

    // Wave 3 (L1199 brwSemaforoLlantas)
    Task<Result<Vortex.Application.Dtos.TiresTrafficLightReportWave03Dto>> QueryTiresTrafficLightWave03Async(int companyId, string? colorFilter = null, string? unitCode = null, CancellationToken ct = default);
}
