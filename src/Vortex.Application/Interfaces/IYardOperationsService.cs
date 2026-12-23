using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Dtos;

namespace Vortex.Application.Interfaces;

public interface IYardOperationsService
{

    Task<IEnumerable<YardBayTerminalDto>> GetYardLocationsAsync(int? companyId = null, string? status = null, CancellationToken cancellationToken = default);
    Task<YardBayTerminalDto?> GetYardLocationByIdAsync(int id, int? companyId = null, CancellationToken cancellationToken = default);
    Task<YardBayTerminalDto> CreateYardLocationAsync(CreateYardBayTerminalDto dto, int? companyId = null, CancellationToken cancellationToken = default);
    Task<YardBayTerminalDto> UpdateYardLocationAsync(int id, UpdateYardBayTerminalDto dto, int? companyId = null, CancellationToken cancellationToken = default);

    Task<IEnumerable<YardBaySlotDto>> GetYardBaySlotsAsync(int yardLocationId, int? companyId = null, string? slotType = null, string? occupancyStatus = null, CancellationToken cancellationToken = default);
    Task<YardBaySlotDto?> GetYardBaySlotByIdAsync(int id, int? companyId = null, CancellationToken cancellationToken = default);
    Task<YardBaySlotDto> CreateYardBaySlotAsync(CreateYardBaySlotDto dto, int? companyId = null, CancellationToken cancellationToken = default);
    Task<YardBaySlotDto> UpdateYardBaySlotAsync(int id, UpdateYardBaySlotDto dto, int? companyId = null, CancellationToken cancellationToken = default);
    Task<YardBaySlotDto> AssignSlotOccupantAsync(int id, AssignSlotOccupantDto dto, int? companyId = null, CancellationToken cancellationToken = default);
    Task<YardBaySlotDto> ReleaseSlotAsync(int id, int? companyId = null, CancellationToken cancellationToken = default);

    Task<IEnumerable<YardGateAccessDto>> GetGateAccessesAsync(int? yardLocationId = null, int? companyId = null, string? accessType = null, CancellationToken cancellationToken = default);
    Task<YardGateAccessDto?> GetGateAccessByIdAsync(int id, int? companyId = null, CancellationToken cancellationToken = default);
    Task<YardGateAccessDto> CreateGateAccessAsync(CreateYardGateAccessDto dto, int? companyId = null, CancellationToken cancellationToken = default);

    Task<IEnumerable<YardMovementOrderDto>> GetMovementOrdersAsync(int? yardLocationId = null, int? companyId = null, string? status = null, CancellationToken cancellationToken = default);
    Task<YardMovementOrderDto?> GetMovementOrderByIdAsync(int id, int? companyId = null, CancellationToken cancellationToken = default);
    Task<YardMovementOrderDto> CreateMovementOrderAsync(CreateYardMovementOrderDto dto, int? companyId = null, CancellationToken cancellationToken = default);
    Task<YardMovementOrderDto> StartMovementOrderAsync(int id, StartMovementOrderDto dto, int? companyId = null, CancellationToken cancellationToken = default);
    Task<YardMovementOrderDto> CompleteMovementOrderAsync(int id, CompleteMovementOrderDto dto, int? companyId = null, CancellationToken cancellationToken = default);
    Task<YardMovementOrderDto> CancelMovementOrderAsync(int id, string? reason = null, int? companyId = null, CancellationToken cancellationToken = default);

    Task<IEnumerable<YardManeuverRateDto>> GetManeuverRatesAsync(int? companyId = null, string? status = null, CancellationToken cancellationToken = default);
    Task<YardManeuverRateDto> CreateManeuverRateAsync(CreateYardManeuverRateDto dto, int? companyId = null, CancellationToken cancellationToken = default);

    Task<YardOperationsDashboardSummaryDto> GetDashboardSummaryAsync(int? yardLocationId = null, int? companyId = null, CancellationToken cancellationToken = default);

    // Wave 1 (L1115 brwReporteMovimientosPatios.aspx)
    Task<Vortex.Common.Results.Result<YardMovementsReportResultLegacyDto>> QueryYardMovementsReportLegacyAsync(int companyId, DateTime? startDateUtc = null, DateTime? endDateUtc = null, string? orderOrBooking = null, string? movementReason = null, string? status = null, CancellationToken ct = default);

    // Wave 3 (L1189 Patio, L1190 Transfer, L1193 SolicitudesServicio)
    Task<Vortex.Common.Results.Result<YardMovementsTrackingReportWave03Dto>> QueryYardMovementsTrackingWave03Async(int companyId, string? status = null, string? trailerSearch = null, CancellationToken ct = default);
    Task<Vortex.Common.Results.Result<UpdateTrackingTrailerWave03Response>> UpdateYardMovementTrailerWave03Async(int companyId, int recordId, UpdateTrackingTrailerWave03Request request, CancellationToken ct = default);
    Task<Vortex.Common.Results.Result<TransferMovementsTrackingReportWave03Dto>> QueryTransferMovementsTrackingWave03Async(int companyId, string? status = null, string? trailerSearch = null, CancellationToken ct = default);
    Task<Vortex.Common.Results.Result<UpdateTrackingTrailerWave03Response>> UpdateTransferMovementTrailerWave03Async(int companyId, int recordId, UpdateTrackingTrailerWave03Request request, CancellationToken ct = default);
    Task<Vortex.Common.Results.Result<ServiceRequestsTrackingReportWave03Dto>> QueryServiceRequestsTrackingWave03Async(int companyId, string? unitSearch = null, string? alertLevel = null, CancellationToken ct = default);
    Task<Vortex.Common.Results.Result<UpdateTrackingTrailerWave03Response>> UpdateServiceRequestTrailerWave03Async(int companyId, int recordId, UpdateTrackingTrailerWave03Request request, CancellationToken ct = default);
}
