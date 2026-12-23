using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Common.Results;
using Vortex.Application.Dtos;

namespace Vortex.Application.Interfaces;

public interface IDriverShiftAndAvailabilityService
{

    Task<Result<DriverDailyAvailabilityRecordDto>> CreateDailyAvailabilityAsync(RegisterDriverDailyAvailabilityRequest request, CancellationToken ct = default);
    Task<Result<IReadOnlyList<DriverDailyAvailabilityRecordDto>>> GetDailyAvailabilityRecordsAsync(int companyId, DateTime? date = null, string? status = null, int? cellId = null, CancellationToken ct = default);

    Task<Result<DriverRestCycleNom087Dto>> EvaluateRestCycleAsync(EvaluateDriverRestCycleRequest request, CancellationToken ct = default);
    Task<Result<IReadOnlyList<DriverRestCycleNom087Dto>>> GetRestCyclesAsync(int companyId, int? driverId = null, bool? onlyViolations = null, CancellationToken ct = default);

    Task<Result<DriverAbsenceIncidentDto>> CreateAbsenceIncidentAsync(RegisterDriverAbsenceIncidentRequest request, CancellationToken ct = default);
    Task<Result<DriverAbsenceIncidentDto>> ApproveAbsenceIncidentAsync(ApproveDriverAbsenceIncidentRequest request, CancellationToken ct = default);
    Task<Result<IReadOnlyList<DriverAbsenceIncidentDto>>> GetAbsenceIncidentsAsync(int companyId, string? status = null, string? absenceType = null, CancellationToken ct = default);

    Task<Result<OperationalWorkCellDto>> CreateWorkCellAsync(CreateOperationalWorkCellRequest request, CancellationToken ct = default);
    Task<Result<IReadOnlyList<OperationalWorkCellDto>>> GetWorkCellsAsync(int companyId, bool? onlyActive = true, CancellationToken ct = default);
    Task<Result<DriverCellAssignmentDto>> AssignDriverToCellAsync(AssignDriverToCellRequest request, CancellationToken ct = default);
    Task<Result<IReadOnlyList<DriverCellAssignmentDto>>> GetCellAssignmentsAsync(int cellId, CancellationToken ct = default);

    Task<Result<DriverWeeklyShiftScheduleDto>> CreateWeeklyScheduleAsync(CreateDriverWeeklyShiftScheduleRequest request, CancellationToken ct = default);
    Task<Result<IReadOnlyList<DriverWeeklyShiftScheduleDto>>> GetWeeklySchedulesAsync(int companyId, int? year = null, int? week = null, int? driverId = null, CancellationToken ct = default);

    Task<Result<DriverAvailabilityKpisDto>> GetAvailabilityKpisAsync(int companyId, CancellationToken ct = default);

    Task<Result<IReadOnlyList<DriverAbsenceTypeLegacyDto>>> GetAbsenceTypesLegacyAsync(int companyId, string? filter = null, CancellationToken ct = default);
    Task<Result<DriverAbsenceTypeLegacyDto>> GetAbsenceTypeLegacyByIdAsync(int id, int companyId, CancellationToken ct = default);
    Task<Result<DriverAbsenceTypeLegacyDto>> SaveAbsenceTypeLegacyAsync(SaveDriverAbsenceTypeLegacyRequest request, CancellationToken ct = default);
    Task<Result<string>> DeleteAbsenceTypeLegacyAsync(int id, int companyId, string? user, CancellationToken ct = default);
}
