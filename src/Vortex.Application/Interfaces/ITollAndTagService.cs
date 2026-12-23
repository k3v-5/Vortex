using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Application.Interfaces;

public interface ITollAndTagService
{

    Task<IEnumerable<HighwayTollBoothDto>> GetTollBoothsAsync(int? companyId = null, string? status = null, CancellationToken cancellationToken = default);
    Task<HighwayTollBoothDto?> GetTollBoothByIdAsync(int id, int? companyId = null, CancellationToken cancellationToken = default);
    Task<HighwayTollBoothDto> CreateTollBoothAsync(CreateHighwayTollBoothDto dto, int? companyId = null, CancellationToken cancellationToken = default);
    Task<HighwayTollBoothDto> UpdateTollBoothAsync(int id, UpdateHighwayTollBoothDto dto, int? companyId = null, CancellationToken cancellationToken = default);

    Task<IEnumerable<ElectronicTollTagDto>> GetElectronicTollTagsAsync(int? companyId = null, string? status = null, CancellationToken cancellationToken = default);
    Task<ElectronicTollTagDto?> GetElectronicTollTagByIdAsync(int id, int? companyId = null, CancellationToken cancellationToken = default);
    Task<ElectronicTollTagDto> CreateElectronicTollTagAsync(CreateElectronicTollTagDto dto, int? companyId = null, CancellationToken cancellationToken = default);
    Task<ElectronicTollTagDto> UpdateElectronicTollTagAsync(int id, UpdateElectronicTollTagDto dto, int? companyId = null, CancellationToken cancellationToken = default);

    Task<IEnumerable<TollRouteConfigDto>> GetTollRouteConfigsAsync(int? companyId = null, string? status = null, CancellationToken cancellationToken = default);
    Task<TollRouteConfigDto?> GetTollRouteConfigByIdAsync(int id, int? companyId = null, CancellationToken cancellationToken = default);
    Task<TollRouteConfigDto> CreateTollRouteConfigAsync(CreateTollRouteConfigDto dto, int? companyId = null, CancellationToken cancellationToken = default);
    Task<TollRouteConfigDto> UpdateTollRouteConfigAsync(int id, UpdateTollRouteConfigDto dto, int? companyId = null, CancellationToken cancellationToken = default);

    Task<IEnumerable<TollCrossRecordDto>> GetTollCrossRecordsAsync(int? companyId = null, string? matchedStatus = null, string? tagNumber = null, CancellationToken cancellationToken = default);
    Task<TollCrossRecordDto?> GetTollCrossRecordByIdAsync(int id, int? companyId = null, CancellationToken cancellationToken = default);
    Task<TollCrossRecordDto> CreateTollCrossRecordAsync(CreateTollCrossRecordDto dto, int? companyId = null, CancellationToken cancellationToken = default);
    Task<TollCrossRecordDto> ReconcileTollCrossAsync(int id, ReconcileTollCrossDto dto, int? companyId = null, CancellationToken cancellationToken = default);
    Task<TollCrossRecordDto> AssociateSatInvoiceUuidAsync(int id, AssociateSatInvoiceUuidDto dto, int? companyId = null, CancellationToken cancellationToken = default);
    Task<TollCrossRecordDto> ApproveTollCrossForSettlementAsync(int id, int? companyId = null, CancellationToken cancellationToken = default);

    Task<IEnumerable<TollDisputeClaimDto>> GetTollDisputeClaimsAsync(int? companyId = null, string? claimStatus = null, CancellationToken cancellationToken = default);
    Task<TollDisputeClaimDto?> GetTollDisputeClaimByIdAsync(int id, int? companyId = null, CancellationToken cancellationToken = default);
    Task<TollDisputeClaimDto> CreateTollDisputeClaimAsync(CreateTollDisputeClaimDto dto, int? companyId = null, CancellationToken cancellationToken = default);
    Task<TollDisputeClaimDto> ResolveTollDisputeClaimAsync(int id, ResolveTollDisputeClaimDto dto, int? companyId = null, CancellationToken cancellationToken = default);

    Task<TollAndTagDashboardSummaryDto> GetDashboardSummaryAsync(int? companyId = null, CancellationToken cancellationToken = default);

    Task<Result<LegacyTollBoothResultDto>> SaveLegacyTollBoothAsync(SaveLegacyTollBoothRequest request, CancellationToken cancellationToken = default);
    Task<Result<string>> DeleteLegacyTollBoothAsync(int boothId, int? companyId = null, string? user = null, CancellationToken cancellationToken = default);
    Task<Result<UnreconciledTollCrossResultDto>> SaveUnreconciledTollCrossAsync(SaveUnreconciledTollCrossRequest request, CancellationToken cancellationToken = default);
    Task<Result<string>> DeleteUnreconciledTollCrossBatchAsync(IEnumerable<int> ids, int? companyId = null, string? user = null, CancellationToken cancellationToken = default);
}
