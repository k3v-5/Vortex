using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Application.Interfaces;

public interface IAdvancedTireRfidService
{
    Task<Result<AdvancedTireDashboardSummaryDto>> GetDashboardSummaryAsync(CancellationToken ct = default);

    Task<Result<IReadOnlyList<TireRfidPairingDto>>> GetRfidPairingsAsync(CancellationToken ct = default);
    Task<Result<TireRfidPairingDto>> PairRfidTagAsync(CreateTireRfidPairingDto dto, CancellationToken ct = default);
    Task<Result<TireRfidPairingDto>> CreateRfidGateScanAsync(RecordRfidScanDto dto, CancellationToken ct = default);

    Task<Result<IReadOnlyList<TireDismountRecordDto>>> GetDismountRecordsAsync(CancellationToken ct = default);
    Task<Result<TireDismountRecordDto>> CreateDismountRecordAsync(CreateTireDismountRecordDto dto, CancellationToken ct = default);

    Task<Result<IReadOnlyList<TireAxleWearAnalysisDto>>> GetAxleWearAnalysesAsync(CancellationToken ct = default);
    Task<Result<TireAxleWearAnalysisDto>> PerformAxleWearAnalysisAsync(CreateTireAxleWearAnalysisDto dto, CancellationToken ct = default);

    Task<Result<IReadOnlyList<TireCasingRetreadEvaluationDto>>> GetCasingEvaluationsAsync(CancellationToken ct = default);
    Task<Result<TireCasingRetreadEvaluationDto>> EvaluateCasingAsync(CreateTireCasingRetreadEvaluationDto dto, CancellationToken ct = default);

    Task<Result<IReadOnlyList<TireConditionCatalogDto>>> GetConditionsCatalogAsync(CancellationToken ct = default);
    Task<Result<TireConditionCatalogDto>> CreateConditionCatalogAsync(CreateTireConditionCatalogDto dto, CancellationToken ct = default);
    Task<Result<TireEntryConditionLegacyDto>> GetEntryConditionByIdLegacyAsync(int id, CancellationToken ct = default);
    Task<Result<TireEntryConditionLegacyDto>> SaveEntryConditionLegacyAsync(SaveTireEntryConditionLegacyDto dto, CancellationToken ct = default);
    Task<Result<string>> DeleteEntryConditionLegacyAsync(int id, string? user, CancellationToken ct = default);

    Task<Result<TireConditionLegacyDto>> GetTireConditionByIdLegacyAsync(int id, CancellationToken ct = default);
    Task<Result<TireConditionLegacyDto>> SaveTireConditionLegacyAsync(SaveTireConditionLegacyDto dto, CancellationToken ct = default);
    Task<Result<string>> DeleteTireConditionLegacyAsync(int id, string? user, CancellationToken ct = default);

    Task<Result<IReadOnlyList<TireSizeSpecificationCatalogDto>>> GetSizesCatalogAsync(CancellationToken ct = default);
    Task<Result<TireSizeSpecificationCatalogDto>> CreateSizeCatalogAsync(CreateTireSizeSpecificationCatalogDto dto, CancellationToken ct = default);

    Task<Result<IReadOnlyList<TireDamageTypeCatalogDto>>> GetDamageTypesCatalogAsync(CancellationToken ct = default);
    Task<Result<TireDamageTypeCatalogDto>> CreateDamageTypeCatalogAsync(CreateTireDamageTypeCatalogDto dto, CancellationToken ct = default);

    Task<Result<IReadOnlyList<TireBrandModelCatalogDto>>> GetBrandsCatalogAsync(CancellationToken ct = default);
    Task<Result<TireBrandModelCatalogDto>> CreateBrandCatalogAsync(CreateTireBrandModelCatalogDto dto, CancellationToken ct = default);
}
