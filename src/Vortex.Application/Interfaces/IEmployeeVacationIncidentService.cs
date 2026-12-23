using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Common.Results;
using Vortex.Application.Dtos;
using Vortex.Domain.Entities;

namespace Vortex.Application.Interfaces;

public interface IEmployeeVacationIncidentService
{

    Task<PagedResult<VacationLeaveBalanceDto>> GetBalancesPagedAsync(int companyId, string? searchTerm, int pageNumber, int pageSize, CancellationToken ct = default);
    Task<Result<VacationLeaveBalanceDto>> GetBalanceByEmployeeIdAsync(int employeeId, int companyId, CancellationToken ct = default);
    Task<Result<VacationLeaveBalanceDto>> CalculateOrUpdateBalanceAsync(CreateOrUpdateVacationLeaveBalanceRequest request, string currentUser, CancellationToken ct = default);

    Task<PagedResult<VacationLeaveRequestDto>> GetRequestsPagedAsync(int companyId, int? employeeId, VacationLeaveStatus? status, DateTime? fromDate, DateTime? toDate, int pageNumber, int pageSize, CancellationToken ct = default);
    Task<Result<VacationLeaveRequestDto>> GetRequestByIdAsync(int id, int companyId, CancellationToken ct = default);
    Task<Result<VacationLeaveRequestDto>> CreateVacationRequestAsync(CreateVacationLeaveRequestDto request, string currentUser, CancellationToken ct = default);
    Task<Result<VacationLeaveRequestDto>> ApproveVacationRequestAsync(ApproveVacationLeaveRequestDto request, string currentUser, CancellationToken ct = default);
    Task<Result<VacationLeaveRequestDto>> RejectVacationRequestAsync(RejectVacationLeaveRequestDto request, string currentUser, CancellationToken ct = default);

    Task<PagedResult<VacationNonTakenSettlementDto>> GetSettlementsPagedAsync(int companyId, int pageNumber, int pageSize, CancellationToken ct = default);
    Task<Result<VacationNonTakenSettlementDto>> CreateSettlementAsync(CreateVacationNonTakenSettlementRequest request, string currentUser, CancellationToken ct = default);

    Task<Result<IReadOnlyList<WorkIncidentTypeDto>>> GetIncidentTypesAsync(int companyId, CancellationToken ct = default);
    Task<Result<WorkIncidentTypeDto>> CreateIncidentTypeAsync(CreateWorkIncidentTypeRequest request, string currentUser, CancellationToken ct = default);

    Task<PagedResult<EmployeeWorkIncidentDto>> GetIncidentsPagedAsync(int companyId, int? employeeId, int? incidentTypeId, DateTime? fromDate, DateTime? toDate, int pageNumber, int pageSize, CancellationToken ct = default);
    Task<Result<EmployeeWorkIncidentDto>> CreateIncidentAsync(CreateEmployeeWorkIncidentRequest request, string currentUser, CancellationToken ct = default);
    Task<Result<EmployeeWorkIncidentDto>> ApproveIncidentAsync(ApproveEmployeeWorkIncidentRequest request, string currentUser, CancellationToken ct = default);

    Task<Result<IReadOnlyList<OfficialHolidayCalendarDto>>> GetHolidaysAsync(int companyId, int? fiscalYear, CancellationToken ct = default);
    Task<Result<OfficialHolidayCalendarDto>> CreateHolidayAsync(CreateOfficialHolidayRequest request, string currentUser, CancellationToken ct = default);

    Task<Result<VacationIncidentSummaryKpisDto>> GetSummaryKpisAsync(int companyId, CancellationToken ct = default);

    // Sub-lot D-01.204: L1107 brwReporteIncidencias.aspx (stp_reporteVacaciones_list)
    Task<Result<VacationIncidentsReportResultLegacyDto>> QueryVacationIncidentsReportLegacyAsync(int companyId, DateTime? startDateUtc = null, DateTime? endDateUtc = null, string? employeeName = null, string? recordKind = null, CancellationToken ct = default);

    // Wave 2 (L1141 brwReporteResumenIncidenciasOperadores.aspx)
    Task<Result<DriverIncidentsSummaryReportWave02Dto>> QueryDriverIncidentsSummaryWave02Async(int companyId, DateTime? startDateUtc = null, DateTime? endDateUtc = null, string? employeeSearch = null, string? incidentTypeCode = null, CancellationToken ct = default);

    // Wave 4 (L1217 brwTimeOFFAutoriza.aspx & L1233 brwVacacionesAutoriza.aspx)
    Task<Result<IReadOnlyList<LeaveAuthorizationRowWave04Dto>>> GetTimeOffAndVacationsAuthBrowserWave04Async(int companyId, string? mode = null, string? status = null, string? search = null, CancellationToken ct = default);
    Task<Result<LeaveAuthorizationResultWave04Dto>> ProcessLeaveAuthorizationWave04Async(int companyId, LeaveAuthorizationActionWave04Request request, string user = "system", CancellationToken ct = default);
}
