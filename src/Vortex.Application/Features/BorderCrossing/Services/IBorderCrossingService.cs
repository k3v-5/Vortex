using Vortex.Common.Results;
using Vortex.Application.Features.BorderCrossing.DTOs;

namespace Vortex.Application.Features.BorderCrossing.Services;

public interface IBorderCrossingService
{
    Task<Result<IReadOnlyList<BorderCrossingTransferDto>>> GetTransfersAsync(int companyId, string? status = null, CancellationToken cancellationToken = default);

    Task<Result<BorderCrossingTransferDto>> GetTransferByIdAsync(int companyId, int id, CancellationToken cancellationToken = default);

    Task<Result<BorderCrossingTransferDto>> CreateTransferAsync(int companyId, CreateBorderCrossingRequest request, CancellationToken cancellationToken = default);

    Task<Result<BorderCrossingTransferDto>> UpdateTransferStatusAsync(int companyId, int id, string status, CancellationToken cancellationToken = default);

    Task<Result<BorderCrossingTransferDto>> MarkDryRunAsync(int companyId, MarkDryRunRequest request, CancellationToken cancellationToken = default);

    Task<Result<ProfitabilityExecutiveSummaryDto>> GetProfitabilitySummaryAsync(int companyId, CancellationToken cancellationToken = default);

    Task<Result<TripProfitabilityRecordDto>> CreateTripProfitabilityAsync(int companyId, CalculateTripProfitabilityRequest request, CancellationToken cancellationToken = default);

    Task<Result<Vortex.Application.Dtos.DeadheadMovementOperationResult>> MarkDeadheadMovementLegacyAsync(Vortex.Application.Dtos.MarkDeadheadMovementLegacyRequest request, CancellationToken cancellationToken = default);

    Task<Result<Vortex.Application.Dtos.DrayageTransferMovementOperationResultDto>> SaveDrayageTransferMovementLegacyAsync(Vortex.Application.Dtos.SaveDrayageTransferMovementLegacyDto request, CancellationToken cancellationToken = default);
    Task<Result<Vortex.Application.Dtos.DrayageTransferMovementLegacyDto>> GetDrayageTransferMovementByIdLegacyAsync(int companyId, int id, CancellationToken cancellationToken = default);
    Task<Result<string>> DeleteDrayageTransferMovementLegacyAsync(int companyId, int id, string user, CancellationToken cancellationToken = default);
    Task<Result<Vortex.Application.Dtos.DrayageTransferLookupResultDto>> FindTransferTrailerByEconomicNumberLegacyAsync(int companyId, string economicNumber, CancellationToken cancellationToken = default);
    Task<Result<Vortex.Application.Dtos.DrayageTransferLookupResultDto>> FindTransferTractorByEconomicNumberLegacyAsync(int companyId, string economicNumber, bool esPropio, CancellationToken cancellationToken = default);
    Task<Result<Vortex.Application.Dtos.DrayageTransferLookupResultDto>> FindTransferOrderByIdLegacyAsync(int companyId, int idPedido, CancellationToken cancellationToken = default);
    Task<Result<Vortex.Application.Dtos.DrayageTransferSegmentOperationResultDto>> SaveDrayageTransferSegmentLegacyAsync(Vortex.Application.Dtos.SaveDrayageTransferSegmentLegacyDto request, CancellationToken cancellationToken = default);
    Task<Result<IReadOnlyList<Vortex.Application.Dtos.DrayageTransferSegmentLegacyDto>>> GetDrayageTransferSegmentsLegacyAsync(int companyId, int idMovimientoTransfer, CancellationToken cancellationToken = default);
    Task<Result<string>> DeleteDrayageTransferSegmentLegacyAsync(int companyId, int id, string user, CancellationToken cancellationToken = default);
    Task<Result<string>> UpdateDrayageTransferTrailerLegacyAsync(Vortex.Application.Dtos.UpdateDrayageTransferTrailerLegacyDto request, CancellationToken cancellationToken = default);
}
