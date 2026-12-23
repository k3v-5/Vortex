using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Application.Interfaces;

public interface ITripInTransitAuditService
{
    Task<Result<TripInTransitSummaryDto>> GetTransitSummaryAsync(int companyId, CancellationToken ct = default);

    Task<Result<IReadOnlyList<TripInTransitModificationDto>>> GetModificationsAsync(
        int companyId, 
        int? tripAssignmentId = null, 
        string? status = null, 
        CancellationToken ct = default);

    Task<Result<TripInTransitModificationDto>> RequestTripModificationAsync(
        CreateTripInTransitModificationRequest request, 
        string currentUser, 
        CancellationToken ct = default);

    Task<Result<TripInTransitModificationDto>> AuthorizeTripModificationAsync(
        AuthorizeTripModificationRequest request, 
        CancellationToken ct = default);

    Task<Result<bool>> ReopenTripAsync(
        ReopenTripRequest request, 
        int companyId, 
        CancellationToken ct = default);

    Task<Result<IReadOnlyList<TripScheduleAdjustmentDto>>> GetScheduleAdjustmentsAsync(
        int companyId, 
        int? tripAssignmentId = null, 
        CancellationToken ct = default);

    Task<Result<TripScheduleAdjustmentDto>> AdjustTripScheduleAsync(
        CreateTripScheduleAdjustmentRequest request, 
        string currentUser, 
        CancellationToken ct = default);

    Task<Result<bool>> CancelRealArrivalAsync(
        CancelRealArrivalRequest request, 
        int companyId, 
        CancellationToken ct = default);

    Task<Result<IReadOnlyList<TripRequiredSupplyDto>>> GetRequiredSuppliesAsync(
        int companyId, 
        CancellationToken ct = default);

    Task<Result<TripRequiredSupplyDto>> GetRequiredSupplyByIdAsync(
        int id,
        int companyId, 
        CancellationToken ct = default);

    Task<Result<TripRequiredSupplyDto>> CreateRequiredSupplyAsync(
        CreateTripRequiredSupplyRequest request, 
        string currentUser, 
        CancellationToken ct = default);

    Task<Result<bool>> DeleteRequiredSupplyAsync(
        int id,
        int companyId, 
        string currentUser, 
        CancellationToken ct = default);

    Task<Result<IReadOnlyList<TripSupplyDispersionDto>>> GetSupplyDispersionsAsync(
        int companyId, 
        int? tripAssignmentId = null, 
        CancellationToken ct = default);

    Task<Result<TripSupplyDispersionDto>> DisperseSupplyToTripAsync(
        DisperseSupplyToTripRequest request, 
        CancellationToken ct = default);

    Task<Result<IReadOnlyList<TripMovementTypeDto>>> GetMovementTypesAsync(
        int companyId, 
        CancellationToken ct = default);

    Task<Result<TripMovementTypeDto>> CreateMovementTypeAsync(
        CreateTripMovementTypeRequest request, 
        string currentUser, 
        CancellationToken ct = default);

    Task<Result<IReadOnlyList<TripEmptyConceptDto>>> GetEmptyConceptsAsync(
        int companyId, 
        CancellationToken ct = default);

    Task<Result<TripEmptyConceptDto>> CreateEmptyConceptAsync(
        CreateTripEmptyConceptRequest request, 
        string currentUser, 
        CancellationToken ct = default);

    Task<Result<TripEmptyConceptLegacyDto>> GetEmptyConceptByIdLegacyAsync(
        int id,
        int companyId,
        CancellationToken ct = default);

    Task<Result<TripEmptyConceptLegacyDto>> SaveEmptyConceptLegacyAsync(
        SaveTripEmptyConceptLegacyRequest request,
        int companyId,
        CancellationToken ct = default);

    Task<Result<string>> DeleteEmptyConceptLegacyAsync(
        int id,
        int companyId,
        string? currentUser,
        CancellationToken ct = default);

    Task<Result<IReadOnlyList<TripInTransitAuditLogDto>>> GetAuditLogsAsync(
        int companyId, 
        int tripAssignmentId, 
        CancellationToken ct = default);

    Task<Result<TripInTransitAuditLogDto>> CreateAuditLogAsync(
        RecordTripAuditLogRequest request, 
        CancellationToken ct = default);

    Task<Result<bool>> ReleaseResourceAsync(
        ReleaseTripResourceRequest request, 
        CancellationToken ct = default);

    Task<Result<IReadOnlyList<TripMovementTypeLegacyDto>>> ListMovementTypesLegacyAsync(
        int companyId,
        string? filtro = null,
        CancellationToken ct = default);

    Task<Result<TripMovementTypeLegacyDto>> GetMovementTypeLegacyByIdAsync(
        int companyId,
        int id,
        CancellationToken ct = default);

    Task<Result<TripMovementTypeLegacyDto>> SaveMovementTypeLegacyAsync(
        int companyId,
        SaveTripMovementTypeLegacyRequest request,
        string user,
        CancellationToken ct = default);

    Task<Result<string>> DeleteMovementTypeLegacyAsync(
        int companyId,
        int id,
        string user,
        CancellationToken ct = default);

    Task<Result<PrintableTripBitacoraLegacyDto>> GetPrintableTripBitacoraLegacyAsync(
        int companyId,
        int assignmentOrderId,
        CancellationToken ct = default);

    Task<Result<PrintableTripBitacoraLegacyDto>> UpsertPrintableTripBitacoraDataLegacyAsync(
        SavePrintableTripBitacoraLegacyRequest request,
        CancellationToken ct = default);
}
