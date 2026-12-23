using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Common.Results;
using Vortex.Application.Features.TripSettlements.DTOs;

namespace Vortex.Application.Features.TripSettlements.Services;

public interface ITripSettlementService
{

    Task<Result<List<PartnerTripSettlementDto>>> GetSettlementsAsync(int companyId, string? status = null, CancellationToken cancellationToken = default);
    Task<Result<PartnerTripSettlementDto>> GetSettlementByIdAsync(int id, int companyId, CancellationToken cancellationToken = default);
    Task<Result<PartnerTripSettlementDto>> CreateSettlementAsync(CreatePartnerTripSettlementRequest request, CancellationToken cancellationToken = default);
    Task<Result<PartnerTripSettlementDto>> AuthorizeSettlementAsync(AuthorizePartnerTripSettlementRequest request, CancellationToken cancellationToken = default);
    Task<Result<bool>> CancelSettlementAsync(int id, string reason, int companyId, CancellationToken cancellationToken = default);

    Task<Result<List<CargoLasherReceiptDto>>> GetLasherReceiptsAsync(int companyId, string? status = null, CancellationToken cancellationToken = default);
    Task<Result<CargoLasherReceiptDto>> CreateLasherReceiptAsync(CreateCargoLasherReceiptRequest request, CancellationToken cancellationToken = default);
    Task<Result<CargoLasherReceiptGroupDto>> GroupLasherReceiptsAsync(GroupCargoLasherReceiptsRequest request, CancellationToken cancellationToken = default);

    Task<Result<List<CargoLasherConceptCatalogDto>>> GetLasherConceptsAsync(int companyId, CancellationToken cancellationToken = default);
    Task<Result<CargoLasherConceptCatalogDto>> GetLasherConceptByIdAsync(int id, int companyId, CancellationToken cancellationToken = default);
    Task<Result<CargoLasherConceptCatalogDto>> UpsertLasherConceptAsync(UpsertCargoLasherConceptRequest request, CancellationToken cancellationToken = default);
    Task<Result<bool>> DeleteLasherConceptAsync(int id, int companyId, CancellationToken cancellationToken = default);

    Task<Result<List<TreasurySettlementBankLayoutDto>>> GetTreasuryLayoutsAsync(int companyId, CancellationToken cancellationToken = default);
    Task<Result<TreasurySettlementBankLayoutDto>> GenerateTreasuryLayoutAsync(GenerateTreasuryLayoutRequest request, CancellationToken cancellationToken = default);

    Task<Result<IReadOnlyList<Vortex.Application.Dtos.LasherSettlementConceptLegacyDto>>> ListLasherConceptsLegacyAsync(int companyId, CancellationToken cancellationToken = default);
    Task<Result<Vortex.Application.Dtos.LasherSettlementConceptLegacyDto>> GetLasherConceptByIdLegacyAsync(int companyId, int id, CancellationToken cancellationToken = default);
    Task<Result<Vortex.Application.Dtos.LasherSettlementConceptLegacyDto>> SaveLasherConceptLegacyAsync(int companyId, Vortex.Application.Dtos.SaveLasherSettlementConceptLegacyRequest request, string user, CancellationToken cancellationToken = default);
    Task<Result<string>> DeleteLasherConceptLegacyAsync(int companyId, int id, string user, CancellationToken cancellationToken = default);
}
