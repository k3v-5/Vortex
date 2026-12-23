using Vortex.Application.Features.AssignmentOrders.DTOs;
using Vortex.Common.Results;

namespace Vortex.Application.Features.AssignmentOrders.Services;

public partial interface IAssignmentOrderService
{
    Task<Result<AssignmentOrderDetailsDto>> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<Result<IReadOnlyList<AssignmentOrderSummaryDto>>> ListAsync(int companyId, string? status = null, CancellationToken cancellationToken = default);
    Task<Result<int>> CreateAsync(CreateAssignmentOrderRequest request, string currentUser, CancellationToken cancellationToken = default);
    Task<Result<bool>> UpdateStatusAsync(int id, UpdateAssignmentOrderStatusRequest request, string currentUser, CancellationToken cancellationToken = default);
    Task<Result<bool>> DispatchAsync(int id, string currentUser, CancellationToken cancellationToken = default);

    Task<Result<Vortex.Application.Dtos.AssignmentOrderTripDetailResponse>> GetTripDetailReadOnlyAsync(int assignmentOrderId, bool useMiles, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.TripTollBoothItemDto>> SaveTripTollBoothAsync(Vortex.Application.Dtos.SaveTripTollBoothRequest request, string username, CancellationToken ct = default);
    Task<Result<bool>> DeleteTripTollBoothAsync(int id, string username, CancellationToken ct = default);
    Task<Result<bool>> ValidateTripTollBoothsAsync(int assignmentOrderId, string username, CancellationToken ct = default);
    Task<Result<bool>> UpdateTripRouteTollsAsync(Vortex.Application.Dtos.UpdateTripRouteTollsRequest request, string username, CancellationToken ct = default);
    Task<Result<bool>> UpdateReeferThermoHoursAsync(Vortex.Application.Dtos.UpdateReeferThermoHoursRequest request, string username, CancellationToken ct = default);
    Task<Result<int>> SaveFreightOrderExternalDataAsync(Vortex.Application.Dtos.SaveFreightOrderExternalDataRequest request, string username, CancellationToken ct = default);

    // Sub-lot D-01.176: L940 brwordenasignacion.aspx
    Task<Result<IReadOnlyList<AssignmentOrderSummaryDto>>> QueryAssignmentOrdersLegacyBrowseAsync(int companyId, string? folio = null, string? status = null, string? origin = null, string? destination = null, string? driverName = null, string? unitEconomic = null, CancellationToken ct = default);

    // Sub-lot D-01.179: L960 & L961 brwPedidosPendientesAsignar[_v2].aspx
    Task<Result<System.Collections.Generic.List<Vortex.Application.Dtos.PendingDispatchOrderLegacyDto>>> QueryPendingDispatchQueueLegacyAsync(int companyId, string? orderFolio = null, string? clientName = null, string? originName = null, string? destinationName = null, string? tripType = null, string? unitEconomicNumber = null, System.Threading.CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.PendingDispatchOrderLegacyDto>> SavePendingDispatchQueueOrderLegacyAsync(Vortex.Application.Dtos.SavePendingDispatchOrderLegacyRequest request, System.Threading.CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.PendingDispatchOrderLegacyDto>> ClearTeamFromDispatchOrderLegacyAsync(int companyId, int recordId, string? user = null, System.Threading.CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.PendingDispatchOrderLegacyDto>> ProgramDispatchOrderLegacyAsync(int companyId, int recordId, bool validateTollsCostRule = true, string? user = null, System.Threading.CancellationToken ct = default);
    Task<Result<bool>> DeletePendingDispatchOrderLegacyAsync(int companyId, int recordId, string comments, string? user = null, System.Threading.CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.DispatchOrderExecutionResultLegacyDto>> ExecuteDispatchOrderAndDocsLegacyAsync(int companyId, int recordId, bool validateOriginContinuity = true, string? user = null, System.Threading.CancellationToken ct = default);

    // Sub-lot D-01.182: L974-L977 brwPlanCargaGeneraPedidos[_v2] & brwPlanDeCarga[_v2]
    Task<Result<System.Collections.Generic.List<Vortex.Application.Dtos.LoadPlanOrderGenerationLegacyDto>>> QueryLoadPlanOrderGenerationLegacyAsync(int companyId, string? batchToken = null, string? agreementCode = null, string? originName = null, string? destinationName = null, string? bookingRef = null, string? trailerCode = null, string? unitCode = null, System.DateTime? startDateUtc = null, System.DateTime? endDateUtc = null, System.Threading.CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.GenerateLoadPlanOrdersResultLegacyDto>> GenerateLoadPlanOrdersLegacyAsync(Vortex.Application.Dtos.GenerateLoadPlanOrdersLegacyRequest request, System.Threading.CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.LoadPlanOrderGenerationLegacyDto>> SaveLoadPlanOrderInlineLegacyAsync(Vortex.Application.Dtos.SaveLoadPlanOrderInlineLegacyRequest request, System.Threading.CancellationToken ct = default);
    Task<Result<System.Collections.Generic.List<Vortex.Application.Dtos.LoadPlanOrderGenerationLegacyDto>>> SaveLoadPlanOrdersBatchLegacyAsync(Vortex.Application.Dtos.SaveLoadPlanOrdersBatchLegacyRequest request, System.Threading.CancellationToken ct = default);
    Task<Result<int>> DeleteLoadPlanOrdersLegacyAsync(int companyId, System.Collections.Generic.IReadOnlyList<int> ids, string? user = null, System.Threading.CancellationToken ct = default);

    Task<Result<Vortex.Application.Dtos.LoadPlanCalendarSummaryLegacyDto>> QueryLoadPlanCalendarSummaryLegacyAsync(int companyId, System.DateTime monthAnchorDateUtc, System.Threading.CancellationToken ct = default);
    Task<Result<System.Collections.Generic.List<Vortex.Application.Dtos.LoadPlanCalendarEntryLegacyDto>>> QueryLoadPlanCalendarGridLegacyAsync(int companyId, System.DateTime dateUtc, string? tripType = null, string? clientName = null, string? businessLine = null, string? subBusinessLine = null, string? originName = null, string? destinationName = null, string? trailerCode = null, string? loadConfirmation = null, string? pickUpNumber = null, string? tractorCode = null, string? operatorName = null, string? status = null, System.Threading.CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.LoadPlanCalendarEntryLegacyDto>> SaveLoadPlanCalendarEntryLegacyAsync(Vortex.Application.Dtos.SaveLoadPlanCalendarEntryLegacyRequest request, System.Threading.CancellationToken ct = default);
}
