using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Features.WorkforceAttendance.DTOs;
using Vortex.Common.Results;

namespace Vortex.Application.Features.WorkforceAttendance.Services;

public interface IWorkforceAttendanceService
{

    Task<Result<WorkforceAttendanceKpisDto>> GetKpisAsync(int companyId, CancellationToken cancellationToken = default);

    Task<Result<IReadOnlyList<OvertimeWorkDto>>> GetPendingOvertimeAsync(int companyId, CancellationToken cancellationToken = default);
    Task<Result<OvertimeWorkDto>> RequestOvertimeAsync(int companyId, CreateOvertimeRequest request, CancellationToken cancellationToken = default);
    Task<Result<bool>> AuthorizeOvertimeAsync(int companyId, AuthorizeOvertimeRequest request, CancellationToken cancellationToken = default);

    Task<Result<IReadOnlyList<TeleworkHomeOfficeDto>>> GetPendingHomeOfficeAsync(int companyId, CancellationToken cancellationToken = default);
    Task<Result<TeleworkHomeOfficeDto>> RequestHomeOfficeAsync(int companyId, CreateHomeOfficeRequest request, CancellationToken cancellationToken = default);
    Task<Result<bool>> AuthorizeHomeOfficeAsync(int companyId, AuthorizeHomeOfficeRequest request, CancellationToken cancellationToken = default);

    Task<Result<IReadOnlyList<TimeOffRequestDto>>> GetPendingTimeOffAsync(int companyId, CancellationToken cancellationToken = default);
    Task<Result<TimeOffRequestDto>> RequestTimeOffAsync(int companyId, CreateTimeOffRequest request, CancellationToken cancellationToken = default);
    Task<Result<bool>> AuthorizeTimeOffAsync(int companyId, AuthorizeTimeOffRequest request, CancellationToken cancellationToken = default);

    Task<Result<IReadOnlyList<BiometricAttendanceLogDto>>> GetTodayPunchesAsync(int companyId, CancellationToken cancellationToken = default);
    Task<Result<BiometricAttendanceLogDto>> CreateBiometricPunchAsync(int companyId, RegisterBiometricPunchRequest request, CancellationToken cancellationToken = default);

    Task<Result<IReadOnlyList<PayrollDeductionDto>>> GetDeductionsAsync(int companyId, CancellationToken cancellationToken = default);
    Task<Result<PayrollDeductionDto>> CreateDeductionAsync(int companyId, CreateDeductionRequest request, CancellationToken cancellationToken = default);
    Task<Result<IReadOnlyList<WorkforceGroupDeductionDto>>> GetGroupDeductionRulesAsync(int companyId, CancellationToken cancellationToken = default);
    Task<Result<WorkforceGroupDeductionDto>> CreateGroupDeductionRuleAsync(int companyId, CreateWorkforceGroupDeductionRequest request, CancellationToken cancellationToken = default);

    Task<Result<IReadOnlyList<MinimumWageTabulatorDto>>> GetMinimumWageTabulatorsAsync(int companyId, CancellationToken cancellationToken = default);
    Task<Result<MinimumWageTabulatorDto>> CreateMinimumWageTabulatorAsync(int companyId, CreateMinimumWageTabulatorRequest request, CancellationToken cancellationToken = default);

    Task<Result<IReadOnlyList<EmployeeSeparationReasonDto>>> GetSeparationReasonsAsync(int companyId, CancellationToken cancellationToken = default);
    Task<Result<EmployeeSeparationReasonDto>> CreateSeparationReasonAsync(int companyId, CreateSeparationReasonRequest request, CancellationToken cancellationToken = default);
    Task<Result<EmployeeSeparationReasonDto>> GetSeparationReasonByIdAsync(int companyId, int id, CancellationToken cancellationToken = default);
    Task<Result<LegacySeparationReasonSaveResultDto>> SaveLegacySeparationReasonAsync(int companyId, SaveLegacySeparationReasonRequest request, CancellationToken cancellationToken = default);
    Task<Result<string>> DeleteLegacySeparationReasonAsync(int companyId, int id, string? user, CancellationToken cancellationToken = default);

    Task<Result<IReadOnlyList<OperationalIncidentDto>>> GetOperationalIncidentsAsync(int companyId, CancellationToken cancellationToken = default);
    Task<Result<OperationalIncidentDto>> CreateOperationalIncidentAsync(int companyId, CreateOperationalIncidentRequest request, CancellationToken cancellationToken = default);
    Task<Result<IReadOnlyList<Vortex.Application.Dtos.HomeOfficeLegacyRecordDto>>> GetHomeOfficeHistoryLegacyAsync(int companyId, int? employeeId, int? year, CancellationToken cancellationToken = default);
    Task<Result<Vortex.Application.Dtos.HomeOfficeLegacyRecordDto>> SaveHomeOfficeLegacyAsync(int companyId, Vortex.Application.Dtos.SaveHomeOfficeLegacyRequest request, CancellationToken cancellationToken = default);
    Task<Result<string>> DeauthorizeOrDeleteHomeOfficeLegacyAsync(int companyId, int id, string? user, CancellationToken cancellationToken = default);
    Task<Result<Vortex.Application.Dtos.SendWorkforceAuthorizationEmailResultDto>> SendHomeOfficeAuthorizationEmailLegacyAsync(int companyId, int id, string? user, CancellationToken cancellationToken = default);
    Task<Result<IReadOnlyList<Vortex.Application.Dtos.OvertimeLegacyRecordDto>>> GetOvertimeHistoryLegacyAsync(int companyId, int? employeeId, int? year, CancellationToken cancellationToken = default);
    Task<Result<Vortex.Application.Dtos.OvertimeLegacyRecordDto>> SaveOvertimeLegacyAsync(int companyId, Vortex.Application.Dtos.SaveOvertimeLegacyRequest request, CancellationToken cancellationToken = default);
    Task<Result<string>> DeauthorizeOrDeleteOvertimeLegacyAsync(int companyId, int id, string? user, CancellationToken cancellationToken = default);
    Task<Result<Vortex.Application.Dtos.SendWorkforceAuthorizationEmailResultDto>> SendOvertimeAuthorizationEmailLegacyAsync(int companyId, int id, string? user, CancellationToken cancellationToken = default);

    Task<Result<IReadOnlyList<Vortex.Application.Dtos.PayrollWeekTypeOptionLegacyDto>>> ListPayrollWeekTypesLegacyAsync(int companyId, CancellationToken cancellationToken = default);
    Task<Result<IReadOnlyList<Vortex.Application.Dtos.PayrollWeekLegacyDto>>> ListPayrollWeeksLegacyAsync(int companyId, int? fiscalYear = null, int? weekTypeId = null, CancellationToken cancellationToken = default);
    Task<Result<Vortex.Application.Dtos.PayrollWeekLegacyDto>> GetPayrollWeekByIdLegacyAsync(int companyId, int id, CancellationToken cancellationToken = default);
    Task<Result<(string Message, Vortex.Application.Dtos.PayrollWeekLegacyDto Data)>> SavePayrollWeekLegacyAsync(int companyId, Vortex.Application.Dtos.SavePayrollWeekLegacyRequest request, string user, CancellationToken cancellationToken = default);
    Task<Result<string>> DeletePayrollWeekLegacyAsync(int companyId, int id, string user, CancellationToken cancellationToken = default);

    Task<Result<IReadOnlyList<Vortex.Application.Dtos.IncidentAuthorizationEmailOptionDto>>> GetIncidentAuthorizationEmailsLegacyAsync(int companyId, string? positionFilter = null, CancellationToken cancellationToken = default);
    Task<Result<Vortex.Application.Dtos.IncidentAuthorizationEmailOptionDto>> SaveIncidentAuthorizationEmailLegacyAsync(Vortex.Application.Dtos.SaveIncidentAuthorizationEmailRequest request, CancellationToken cancellationToken = default);
    Task<Result<Vortex.Application.Dtos.TimeOffEmployeeInfoDto>> GetTimeOffEmployeeInfoLegacyAsync(int companyId, int employeeId, CancellationToken cancellationToken = default);
    Task<Result<IReadOnlyList<Vortex.Application.Dtos.TimeOffLegacyRecordDto>>> GetTimeOffHistoryLegacyAsync(int companyId, int? employeeId = null, int? year = null, CancellationToken cancellationToken = default);
    Task<Result<Vortex.Application.Dtos.TimeOffLegacyRecordDto>> SaveTimeOffLegacyAsync(int companyId, Vortex.Application.Dtos.SaveTimeOffLegacyRequest request, CancellationToken cancellationToken = default);
    Task<Result<Vortex.Application.Dtos.TimeOffLegacyRecordDto>> DeauthorizeTimeOffLegacyAsync(Vortex.Application.Dtos.DeauthorizeTimeOffLegacyRequest request, CancellationToken cancellationToken = default);
    Task<Result<string>> DeleteTimeOffLegacyAsync(int companyId, int id, string? user, CancellationToken cancellationToken = default);
    Task<Result<Vortex.Application.Dtos.SendWorkforceAuthorizationEmailResultDto>> SendTimeOffAuthorizationEmailLegacyAsync(int companyId, int id, string? user, CancellationToken cancellationToken = default);
}
