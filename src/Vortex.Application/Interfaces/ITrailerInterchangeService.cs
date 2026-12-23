using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Application.Interfaces;

public interface ITrailerInterchangeService
{
    Task<Result<TrailerInterchangeSummaryDto>> GetSummaryAsync(int companyId, CancellationToken ct = default);
    Task<PagedResult<TrailerInterchangeRecordDto>> GetInterchangesAsync(int companyId, int page, int pageSize, string? searchTerm = null, string? typeFilter = null, CancellationToken ct = default);
    Task<Result<TrailerInterchangeRecordDto>> GetInterchangeByIdAsync(int id, int companyId, CancellationToken ct = default);
    Task<Result<TrailerInterchangeRecordDto>> CreateInterchangeAsync(CreateTrailerInterchangeDto dto, CancellationToken ct = default);
    Task<Result<TrailerInterchangeRecordDto>> CloseInterchangeAsync(CloseTrailerInterchangeDto dto, CancellationToken ct = default);

    Task<Result<TrailerDamageRecordDto>> CreateDamageAsync(AddTrailerDamageDto dto, CancellationToken ct = default);
    Task<PagedResult<TrailerDamageRecordDto>> GetDamagesAsync(int companyId, int page, int pageSize, int? interchangeId = null, CancellationToken ct = default);

    Task<PagedResult<TrailerLineOwnerDto>> GetTrailerLinesAsync(int companyId, int page, int pageSize, CancellationToken ct = default);
    Task<Result<TrailerLineOwnerDto>> CreateTrailerLineAsync(CreateTrailerLineOwnerDto dto, CancellationToken ct = default);

    Task<PagedResult<ForeignTrailerYardMovementDto>> GetYardMovementsAsync(int companyId, int page, int pageSize, string? trailerNumber = null, CancellationToken ct = default);
    Task<Result<ForeignTrailerYardMovementDto>> CreateYardMovementAsync(RegisterYardMovementDto dto, CancellationToken ct = default);
    Task<Result<TrailerDemurrageResultDto>> CalculateDemurrageAsync(CalculateTrailerDemurrageDto dto, CancellationToken ct = default);

    Task<PagedResult<InterchangeAuthorizedTractorDto>> GetAuthorizedTractorsAsync(int companyId, int page, int pageSize, CancellationToken ct = default);
    Task<Result<InterchangeAuthorizedTractorDto>> CreateAuthorizedTractorAsync(RegisterAuthorizedTractorDto dto, CancellationToken ct = default);

    Task<List<TrailerAvailabilityDto>> GetTrailerAvailabilityAsync(int companyId, CancellationToken ct = default);

    Result<TrailerInterchangeDamageCatalogOptionsDto> GetInterchangeDamageCatalogOptionsLegacy();
    Task<Result<IReadOnlyList<TrailerInterchangeDamageCatalogItemDto>>> ListInterchangeDamageCatalogLegacyAsync(int companyId, string? search = null, CancellationToken ct = default);
    Task<Result<TrailerInterchangeDamageCatalogItemDto>> GetInterchangeDamageCatalogLegacyByIdAsync(int companyId, int id, CancellationToken ct = default);
    Task<Result<TrailerInterchangeDamageCatalogItemDto>> SaveInterchangeDamageCatalogLegacyAsync(int companyId, SaveTrailerInterchangeDamageCatalogRequest request, string user, CancellationToken ct = default);
    Task<Result<string>> DeleteInterchangeDamageCatalogLegacyAsync(int companyId, int id, string user, CancellationToken ct = default);

    Task<Result<BoxInspectionCatalogsLegacyDto>> GetBoxInspectionCatalogsLegacyAsync(int companyId, CancellationToken ct = default);
    Task<Result<IReadOnlyList<TrailerBoxInspectionSummaryItemDto>>> ListBoxInspectionsLegacyAsync(int companyId, string? filter = null, CancellationToken ct = default);
    Task<Result<TrailerBoxInspectionLegacyDto>> GetBoxInspectionByIdLegacyAsync(int companyId, int id, CancellationToken ct = default);
    Task<Result<TrailerBoxInspectionLegacyDto>> SaveBoxInspectionLegacyAsync(int companyId, SaveTrailerBoxInspectionLegacyRequest request, string user, CancellationToken ct = default);
    Task<Result<string>> DeleteBoxInspectionSlotMediaLegacyAsync(int companyId, int inspectionId, string sectionReference, int positionNumber, string user, CancellationToken ct = default);
    Task<Result<string>> DeleteBoxInspectionLegacyAsync(int companyId, int id, string user, CancellationToken ct = default);

    Task<Result<IReadOnlyList<TrailerLineLegacyDto>>> ListTrailerLinesLegacyAsync(int companyId, string? filter = null, CancellationToken ct = default);
    Task<Result<TrailerLineLegacyDto>> GetTrailerLineByIdLegacyAsync(int companyId, int id, CancellationToken ct = default);
    Task<Result<TrailerLineLegacyDto>> SaveTrailerLineLegacyAsync(int companyId, SaveTrailerLineLegacyRequest request, string user, CancellationToken ct = default);
    Task<Result<string>> DeleteTrailerLineLegacyAsync(int companyId, int id, string user, CancellationToken ct = default);

    Task<Result<ForeignTrailerMovementResponseDto>> SaveForeignTrailerMovementLegacyAsync(SaveForeignTrailerMovementDto dto, CancellationToken ct = default);
    Task<Result<ForeignTrailerMovementResponseDto>> GetForeignTrailerMovementByIdLegacyAsync(int companyId, int id, CancellationToken ct = default);
    Task<Result<string>> DeleteForeignTrailerMovementLegacyAsync(int companyId, int id, string user, CancellationToken ct = default);
    Task<Result<OriginDestinationDistributionDto>> GetOriginDestinationDistributionLegacyAsync(int companyId, int originId, int destinationId, CancellationToken ct = default);

    Task<Result<ForeignTrailerLarmontMovementResponseDto>> SaveForeignTrailerLarmontMovementLegacyAsync(SaveForeignTrailerLarmontMovementDto dto, CancellationToken ct = default);
    Task<Result<ForeignTrailerLarmontMovementResponseDto>> GetForeignTrailerLarmontMovementByIdLegacyAsync(int companyId, int id, CancellationToken ct = default);
    Task<Result<string>> DeleteForeignTrailerLarmontMovementLegacyAsync(int companyId, int id, string user, CancellationToken ct = default);
    Task<Result<OrderTrailerUnitDto>> GetOrderTrailerUnitLegacyAsync(int companyId, int idBitacora, CancellationToken ct = default);

    Task<Result<IReadOnlyList<TrailerExchangeUnitCatalogDto>>> ListExchangeUnitCatalogLegacyAsync(int companyId, string? filter = null, CancellationToken ct = default);
    Task<Result<TrailerExchangeUnitCatalogDto>> GetExchangeUnitCatalogByIdLegacyAsync(int companyId, int id, CancellationToken ct = default);
    Task<Result<TrailerExchangeUnitCatalogDto>> SaveExchangeUnitCatalogLegacyAsync(SaveTrailerExchangeUnitCatalogRequest request, string user, CancellationToken ct = default);
    Task<Result<string>> DeleteExchangeUnitCatalogLegacyAsync(int companyId, int id, string user, CancellationToken ct = default);
}
