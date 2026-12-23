using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Common.Results;
using Vortex.Application.Features.FixedAssets.Dtos;

namespace Vortex.Application.Features.FixedAssets.Services;

public interface IFixedAssetsService
{
    Task<Result<CapitalizableAssetDto>> CreateOrUpdateAssetAsync(
        int? id,
        CreateOrUpdateAssetPayload payload,
        CancellationToken cancellationToken = default);

    Task<Result<FixedAssetCategoryDto>> CreateCategoryAsync(
        CreateAssetCategoryPayload payload,
        CancellationToken cancellationToken = default);

    Task<Result<AssetTelemetryPositionDto>> IngestTelemetryPositionAsync(
        IngestTelemetryPositionPayload payload,
        CancellationToken cancellationToken = default);

    Task<Result<AssetBillingInvoiceDto>> CreateInvoiceAsync(
        RegisterAssetInvoicePayload payload,
        CancellationToken cancellationToken = default);

    Task<Result<AssetDepreciationPeriodDto>> CalculateDepreciationAsync(
        CalculateAssetDepreciationPayload payload,
        CancellationToken cancellationToken = default);

    Task<Result<CapitalizableAssetDetailDto>> GetAssetDetailAsync(
        int assetId,
        CancellationToken cancellationToken = default);

    Task<List<CapitalizableAssetDto>> GetAssetsAsync(
        int? categoryId = null,
        int? status = null,
        string? searchTerm = null,
        CancellationToken cancellationToken = default);

    Task<List<FixedAssetCategoryDto>> GetCategoriesAsync(
        CancellationToken cancellationToken = default);

    Task<List<AssetTelemetryPositionDto>> GetFleetPositionsAsync(
        CancellationToken cancellationToken = default);

    Task<List<AssetBillingInvoiceDto>> GetInvoicesAsync(
        bool? isExportUsa = null,
        CancellationToken cancellationToken = default);

    Task<FixedAssetsSummaryDto> GetSummaryAsync(
        CancellationToken cancellationToken = default);
}
