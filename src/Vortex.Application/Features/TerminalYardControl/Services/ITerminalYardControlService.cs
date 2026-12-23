using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Features.TerminalYardControl.DTOs;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Application.Features.TerminalYardControl.Services;

public interface ITerminalYardControlService
{
    Task<Result<List<TerminalYardFacilityDto>>> GetFacilitiesAsync(int companyId, CancellationToken ct = default);
    Task<Result<TerminalYardFacilityDto>> GetFacilityByIdAsync(int id, int companyId, CancellationToken ct = default);
    Task<Result<TerminalYardFacilityDto>> CreateFacilityAsync(CreateTerminalYardFacilityRequest request, int companyId, string user, CancellationToken ct = default);

    Task<Result<List<TerminalYardParkingSpotDto>>> GetParkingSpotsAsync(int facilityId, int companyId, CancellationToken ct = default);
    Task<Result<TerminalYardParkingSpotDto>> CreateParkingSpotAsync(CreateTerminalYardParkingSpotRequest request, int companyId, string user, CancellationToken ct = default);
    Task<Result<TerminalYardParkingSpotDto>> UpdateParkingSpotStatusAsync(UpdateTerminalParkingSpotStatusRequest request, int companyId, string user, CancellationToken ct = default);

    Task<Result<List<TerminalYardGateEventDto>>> GetGateAccessEventsAsync(int? facilityId, int companyId, DateTime? fromUtc, DateTime? toUtc, CancellationToken ct = default);
    Task<Result<TerminalYardGateEventDto>> CreateGateAccessAsync(RegisterTerminalGateAccessRequest request, int companyId, string user, CancellationToken ct = default);

    Task<Result<List<TerminalYardSpottingMovementDto>>> GetSpottingMovementsAsync(int? facilityId, int companyId, TerminalMovementStatus? status, CancellationToken ct = default);
    Task<Result<TerminalYardSpottingMovementDto>> CreateSpottingMovementAsync(CreateTerminalSpottingMovementRequest request, int companyId, string user, CancellationToken ct = default);
    Task<Result<TerminalYardSpottingMovementDto>> StartSpottingMovementAsync(int movementId, int companyId, string user, decimal? startOdometer, CancellationToken ct = default);
    Task<Result<TerminalYardSpottingMovementDto>> CompleteSpottingMovementAsync(CompleteTerminalSpottingMovementRequest request, int companyId, string user, CancellationToken ct = default);

    Task<Result<TerminalYardOperationExpenseDto>> CreateOperationExpenseAsync(RegisterTerminalOperationExpenseRequest request, int companyId, string user, CancellationToken ct = default);
    Task<Result<List<TerminalYardOperationExpenseDto>>> GetOperationExpensesByMovementAsync(int movementId, int companyId, CancellationToken ct = default);
    Task<Result<TerminalYardSummaryKpisDto>> GetSummaryKpisAsync(int companyId, int? facilityId, CancellationToken ct = default);
    Task<Result<List<TerminalYardLookupItem>>> GetYardLookupItemsAsync(string category, int companyId, CancellationToken ct = default);

    Task<Result<List<Vortex.Application.Dtos.YardExpenseConceptLegacyDto>>> GetYardExpenseConceptsLegacyAsync(int companyId, string? conceptType = null, CancellationToken ct = default);
    Task<Result<(string Message, Vortex.Application.Dtos.YardExpenseConceptLegacyDto Data)>> SaveYardExpenseConceptLegacyAsync(Vortex.Application.Dtos.SaveYardExpenseConceptLegacyRequest request, CancellationToken ct = default);
    Task<Result<string>> DeleteYardExpenseConceptLegacyAsync(int companyId, int id, string user, CancellationToken ct = default);

    Task<Result<Vortex.Application.Dtos.YardExpenseComplementsSummaryLegacyDto>> GetYardExpenseComplementsLegacyAsync(int companyId, int? operatorId = null, bool hideLiquidated = false, CancellationToken ct = default);
    Task<Result<(string Message, Vortex.Application.Dtos.YardExpenseComplementLegacyDto Data)>> SaveYardExpenseComplementLegacyAsync(Vortex.Application.Dtos.SaveYardExpenseComplementLegacyRequest request, CancellationToken ct = default);
    Task<Result<string>> DeleteYardExpenseComplementLegacyAsync(int companyId, int id, string user, CancellationToken ct = default);
    Task<Result<string>> AuthorizeYardExpenseComplementLegacyAsync(int companyId, int id, string user, CancellationToken ct = default);

    Task<Result<Vortex.Application.Dtos.YardTrackingCatalogsLegacyDto>> GetYardTrackingCatalogsLegacyAsync(int companyId, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.YardRouteCoordinatesLegacyDto>> GetLocationCoordinatesLegacyAsync(int companyId, int originId, int destinationId, CancellationToken ct = default);
    Task<Result<IReadOnlyList<Vortex.Application.Dtos.TerminalYardMovementTrackingLegacyDto>>> ListYardMovementTrackingsLegacyAsync(int companyId, bool historic = false, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.TerminalYardMovementTrackingLegacyDto>> GetYardMovementTrackingByIdLegacyAsync(int companyId, int id, CancellationToken ct = default);
    Task<Result<(string Message, Vortex.Application.Dtos.TerminalYardMovementTrackingLegacyDto Data)>> SaveYardMovementTrackingLegacyAsync(int companyId, Vortex.Application.Dtos.SaveYardMovementTrackingLegacyRequest request, string user, CancellationToken ct = default);
    Task<Result<(string Message, Vortex.Application.Dtos.TerminalYardMovementOrderLinkDto Data)>> AddYardMovementOrderLegacyAsync(int companyId, Vortex.Application.Dtos.AddYardMovementOrderLegacyRequest request, string user, CancellationToken ct = default);
    Task<Result<string>> DeleteYardMovementOrderLegacyAsync(int companyId, int orderLinkId, string user, CancellationToken ct = default);
    Task<Result<(string Message, Vortex.Application.Dtos.TerminalYardMovementExpenseItemLegacyDto Data)>> AddYardMovementExpenseLegacyAsync(int companyId, Vortex.Application.Dtos.AddYardMovementExpenseLegacyRequest request, string user, CancellationToken ct = default);
    Task<Result<string>> DeleteYardMovementExpenseLegacyAsync(int companyId, int expenseId, string user, CancellationToken ct = default);
    Task<Result<string>> DeleteYardMovementTrackingLegacyAsync(int companyId, int id, string user, CancellationToken ct = default);
}
