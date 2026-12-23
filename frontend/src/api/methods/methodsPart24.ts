// Vortex ERP - API methodsPart24
// Clean Code & SOLID modularity (< 400 lines)

import { request } from '../baseClient';
import type { ApproveEmployeeWorkIncidentRequest, ApprovePersonalLoanDto, ApproveVacationLeaveRequestDto, CreateEmployeeWorkIncidentRequest, CreateLoanAgreementTypeDto, CreateOfficialHolidayRequest, CreateOrUpdateVacationLeaveBalanceRequest, CreatePersonalLoanRequestDto, CreateVacationLeaveRequestDto, CreateVacationNonTakenSettlementRequest, CreateVehicleAccessoryAuditRequest, CreateWorkIncidentTypeRequest, EmployeePersonalLoanDto, EmployeeWorkIncidentDto, LoanAgreementTypeDto, OfficialHolidayCalendarDto, PagedResult, RejectPersonalLoanDto, RejectVacationLeaveRequestDto, SimulateLoanScheduleDto, SimulatedLoanScheduleResultDto, ToolEquipmentSummaryKpisDto, VacationIncidentSummaryKpisDto, VacationLeaveBalanceDto, VacationLeaveRequestDto, VacationLeaveStatus, VacationNonTakenSettlementDto, VehicleAccessoryAuditRecordDto, WorkIncidentTypeDto } from '../../types/modular-engine';

export const methodsPart24 = {
getVehicleAccessoryAudits: async (
    companyId: number,
    unitId?: number,
    fromDate?: string,
    toDate?: string,
    pageNumber = 1,
    pageSize = 20
  ): Promise<PagedResult<VehicleAccessoryAuditRecordDto>> => {
    const params = new URLSearchParams();
    params.append('companyId', companyId.toString());
    if (unitId) params.append('unitId', unitId.toString());
    if (fromDate) params.append('fromDate', fromDate);
    if (toDate) params.append('toDate', toDate);
    params.append('pageNumber', pageNumber.toString());
    params.append('pageSize', pageSize.toString());
    return request<PagedResult<VehicleAccessoryAuditRecordDto>>(`/employee-tool-equipment/audits?${params.toString()}`);
  },

createVehicleAccessoryAudit: async (payload: CreateVehicleAccessoryAuditRequest): Promise<VehicleAccessoryAuditRecordDto> => {
    return request<VehicleAccessoryAuditRecordDto>('/employee-tool-equipment/audits', {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

getToolEquipmentSummaryKpis: async (companyId: number): Promise<ToolEquipmentSummaryKpisDto> => {
    return request<ToolEquipmentSummaryKpisDto>(`/employee-tool-equipment/kpis?companyId=${companyId}`);
  },

getVacationLeaveBalances: async (
    companyId: number,
    searchTerm?: string,
    pageNumber = 1,
    pageSize = 20
  ): Promise<PagedResult<VacationLeaveBalanceDto>> => {
    const params = new URLSearchParams();
    params.append('companyId', companyId.toString());
    if (searchTerm) params.append('searchTerm', searchTerm);
    params.append('pageNumber', pageNumber.toString());
    params.append('pageSize', pageSize.toString());
    return request<PagedResult<VacationLeaveBalanceDto>>(`/employee-vacations/balances?${params.toString()}`);
  },

getVacationLeaveBalanceByEmployeeId: async (employeeId: number, companyId: number): Promise<VacationLeaveBalanceDto> => {
    return request<VacationLeaveBalanceDto>(`/employee-vacations/balances/${employeeId}?companyId=${companyId}`);
  },

calculateOrUpdateVacationLeaveBalance: async (payload: CreateOrUpdateVacationLeaveBalanceRequest): Promise<VacationLeaveBalanceDto> => {
    return request<VacationLeaveBalanceDto>('/employee-vacations/balances/calculate', {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

getVacationLeaveRequests: async (
    companyId: number,
    employeeId?: number,
    status?: VacationLeaveStatus,
    fromDate?: string,
    toDate?: string,
    pageNumber = 1,
    pageSize = 20
  ): Promise<PagedResult<VacationLeaveRequestDto>> => {
    const params = new URLSearchParams();
    params.append('companyId', companyId.toString());
    if (employeeId) params.append('employeeId', employeeId.toString());
    if (status) params.append('status', status.toString());
    if (fromDate) params.append('fromDate', fromDate);
    if (toDate) params.append('toDate', toDate);
    params.append('pageNumber', pageNumber.toString());
    params.append('pageSize', pageSize.toString());
    return request<PagedResult<VacationLeaveRequestDto>>(`/employee-vacations/requests?${params.toString()}`);
  },

getVacationLeaveRequestById: async (id: number, companyId: number): Promise<VacationLeaveRequestDto> => {
    return request<VacationLeaveRequestDto>(`/employee-vacations/requests/${id}?companyId=${companyId}`);
  },

createVacationLeaveRequest: async (payload: CreateVacationLeaveRequestDto): Promise<VacationLeaveRequestDto> => {
    return request<VacationLeaveRequestDto>('/employee-vacations/requests', {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

approveVacationLeaveRequest: async (payload: ApproveVacationLeaveRequestDto): Promise<VacationLeaveRequestDto> => {
    return request<VacationLeaveRequestDto>('/employee-vacations/requests/approve', {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

rejectVacationLeaveRequest: async (payload: RejectVacationLeaveRequestDto): Promise<VacationLeaveRequestDto> => {
    return request<VacationLeaveRequestDto>('/employee-vacations/requests/reject', {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

getVacationSettlements: async (
    companyId: number,
    pageNumber = 1,
    pageSize = 20
  ): Promise<PagedResult<VacationNonTakenSettlementDto>> => {
    const params = new URLSearchParams();
    params.append('companyId', companyId.toString());
    params.append('pageNumber', pageNumber.toString());
    params.append('pageSize', pageSize.toString());
    return request<PagedResult<VacationNonTakenSettlementDto>>(`/employee-vacations/settlements?${params.toString()}`);
  },

createVacationSettlement: async (payload: CreateVacationNonTakenSettlementRequest): Promise<VacationNonTakenSettlementDto> => {
    return request<VacationNonTakenSettlementDto>('/employee-vacations/settlements', {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

getWorkIncidentTypes: async (companyId: number): Promise<WorkIncidentTypeDto[]> => {
    return request<WorkIncidentTypeDto[]>(`/employee-vacations/incident-types?companyId=${companyId}`);
  },

createWorkIncidentType: async (payload: CreateWorkIncidentTypeRequest): Promise<WorkIncidentTypeDto> => {
    return request<WorkIncidentTypeDto>('/employee-vacations/incident-types', {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

getEmployeeWorkIncidents: async (
    companyId: number,
    employeeId?: number,
    incidentTypeId?: number,
    fromDate?: string,
    toDate?: string,
    pageNumber = 1,
    pageSize = 20
  ): Promise<PagedResult<EmployeeWorkIncidentDto>> => {
    const params = new URLSearchParams();
    params.append('companyId', companyId.toString());
    if (employeeId) params.append('employeeId', employeeId.toString());
    if (incidentTypeId) params.append('incidentTypeId', incidentTypeId.toString());
    if (fromDate) params.append('fromDate', fromDate);
    if (toDate) params.append('toDate', toDate);
    params.append('pageNumber', pageNumber.toString());
    params.append('pageSize', pageSize.toString());
    return request<PagedResult<EmployeeWorkIncidentDto>>(`/employee-vacations/incidents?${params.toString()}`);
  },

createEmployeeWorkIncident: async (payload: CreateEmployeeWorkIncidentRequest): Promise<EmployeeWorkIncidentDto> => {
    return request<EmployeeWorkIncidentDto>('/employee-vacations/incidents', {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

approveEmployeeWorkIncident: async (payload: ApproveEmployeeWorkIncidentRequest): Promise<EmployeeWorkIncidentDto> => {
    return request<EmployeeWorkIncidentDto>('/employee-vacations/incidents/approve', {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

getOfficialHolidays: async (companyId: number, fiscalYear?: number): Promise<OfficialHolidayCalendarDto[]> => {
    const params = new URLSearchParams();
    params.append('companyId', companyId.toString());
    if (fiscalYear) params.append('fiscalYear', fiscalYear.toString());
    return request<OfficialHolidayCalendarDto[]>(`/employee-vacations/holidays?${params.toString()}`);
  },

createOfficialHoliday: async (payload: CreateOfficialHolidayRequest): Promise<OfficialHolidayCalendarDto> => {
    return request<OfficialHolidayCalendarDto>('/employee-vacations/holidays', {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

getVacationIncidentSummaryKpis: async (companyId: number): Promise<VacationIncidentSummaryKpisDto> => {
    return request<VacationIncidentSummaryKpisDto>(`/employee-vacations/kpis?companyId=${companyId}`);
  },

getLoanAgreementTypes: async (companyId: number): Promise<LoanAgreementTypeDto[]> => {
    return request<LoanAgreementTypeDto[]>(`/employee-loans/agreement-types?companyId=${companyId}`);
  },

createLoanAgreementType: async (dto: CreateLoanAgreementTypeDto): Promise<LoanAgreementTypeDto> => {
    return request<LoanAgreementTypeDto>('/employee-loans/agreement-types', {
      method: 'POST',
      body: JSON.stringify(dto),
    });
  },

updateLoanAgreementType: async (id: number, dto: Partial<CreateLoanAgreementTypeDto> & { isActive?: boolean }): Promise<LoanAgreementTypeDto> => {
    return request<LoanAgreementTypeDto>(`/employee-loans/agreement-types/${id}`, {
      method: 'PUT',
      body: JSON.stringify(dto),
    });
  },

getPersonalLoans: async (companyId: number, status?: string, employeeId?: number): Promise<EmployeePersonalLoanDto[]> => {
    const params = new URLSearchParams();
    params.append('companyId', companyId.toString());
    if (status && status !== 'Todos') params.append('status', status);
    if (employeeId) params.append('employeeId', employeeId.toString());
    return request<EmployeePersonalLoanDto[]>(`/employee-loans?${params.toString()}`);
  },

getPersonalLoanById: async (id: number): Promise<EmployeePersonalLoanDto> => {
    return request<EmployeePersonalLoanDto>(`/employee-loans/${id}`);
  },

simulateLoanSchedule: async (dto: SimulateLoanScheduleDto): Promise<SimulatedLoanScheduleResultDto> => {
    return request<SimulatedLoanScheduleResultDto>('/employee-loans/simulate', {
      method: 'POST',
      body: JSON.stringify(dto),
    });
  },

createPersonalLoan: async (dto: CreatePersonalLoanRequestDto): Promise<EmployeePersonalLoanDto> => {
    return request<EmployeePersonalLoanDto>('/employee-loans', {
      method: 'POST',
      body: JSON.stringify(dto),
    });
  },

approvePersonalLoan: async (dto: ApprovePersonalLoanDto): Promise<EmployeePersonalLoanDto> => {
    return request<EmployeePersonalLoanDto>('/employee-loans/approve', {
      method: 'POST',
      body: JSON.stringify(dto),
    });
  },

rejectPersonalLoan: async (dto: RejectPersonalLoanDto): Promise<EmployeePersonalLoanDto> => {
    return request<EmployeePersonalLoanDto>('/employee-loans/reject', {
      method: 'POST',
      body: JSON.stringify(dto),
    });
  },
};
