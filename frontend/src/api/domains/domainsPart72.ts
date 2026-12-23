// Vortex ERP - API domainsPart72
// Clean Code & SOLID modularity (< 400 lines)

import { request } from '../baseClient';

export const domainsPart72 = {
workforceAttendance: {
    getKpis: async (companyId?: number): Promise<import('../../types/modular-engine').WorkforceAttendanceKpisDto> => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').WorkforceAttendanceKpisDto>(`/workforce-attendance/kpis${q}`);
    },
    getPendingOvertime: async (companyId?: number): Promise<import('../../types/modular-engine').OvertimeWorkDto[]> => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').OvertimeWorkDto[]>(`/workforce-attendance/overtime${q}`);
    },
    requestOvertime: async (payload: import('../../types/modular-engine').CreateOvertimeRequest, companyId?: number): Promise<import('../../types/modular-engine').OvertimeWorkDto> => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').OvertimeWorkDto>(`/workforce-attendance/overtime${q}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    authorizeOvertime: async (payload: import('../../types/modular-engine').AuthorizeOvertimeRequest, companyId?: number): Promise<{ success: boolean }> => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<{ success: boolean }>(`/workforce-attendance/overtime/authorize${q}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    getPendingHomeOffice: async (companyId?: number): Promise<import('../../types/modular-engine').TeleworkHomeOfficeDto[]> => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').TeleworkHomeOfficeDto[]>(`/workforce-attendance/home-office${q}`);
    },
    requestHomeOffice: async (payload: import('../../types/modular-engine').CreateHomeOfficeRequest, companyId?: number): Promise<import('../../types/modular-engine').TeleworkHomeOfficeDto> => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').TeleworkHomeOfficeDto>(`/workforce-attendance/home-office${q}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    authorizeHomeOffice: async (payload: import('../../types/modular-engine').AuthorizeHomeOfficeRequest, companyId?: number): Promise<{ success: boolean }> => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<{ success: boolean }>(`/workforce-attendance/home-office/authorize${q}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    getPendingTimeOff: async (companyId?: number): Promise<import('../../types/modular-engine').TimeOffRequestDto[]> => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').TimeOffRequestDto[]>(`/workforce-attendance/time-off${q}`);
    },
    requestTimeOff: async (payload: import('../../types/modular-engine').CreateTimeOffRequest, companyId?: number): Promise<import('../../types/modular-engine').TimeOffRequestDto> => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').TimeOffRequestDto>(`/workforce-attendance/time-off${q}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    authorizeTimeOff: async (payload: import('../../types/modular-engine').AuthorizeTimeOffRequest, companyId?: number): Promise<{ success: boolean }> => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<{ success: boolean }>(`/workforce-attendance/time-off/authorize${q}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    getTodayPunches: async (companyId?: number): Promise<import('../../types/modular-engine').BiometricAttendanceLogDto[]> => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').BiometricAttendanceLogDto[]>(`/workforce-attendance/biometric-punches${q}`);
    },
    recordBiometricPunch: async (payload: import('../../types/modular-engine').RegisterBiometricPunchRequest, companyId?: number): Promise<import('../../types/modular-engine').BiometricAttendanceLogDto> => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').BiometricAttendanceLogDto>(`/workforce-attendance/biometric-punches${q}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    getDeductions: async (companyId?: number): Promise<import('../../types/modular-engine').PayrollDeductionDto[]> => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').PayrollDeductionDto[]>(`/workforce-attendance/deductions${q}`);
    },
    createDeduction: async (payload: import('../../types/modular-engine').CreateDeductionRequest, companyId?: number): Promise<import('../../types/modular-engine').PayrollDeductionDto> => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').PayrollDeductionDto>(`/workforce-attendance/deductions${q}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    getGroupDeductionRules: async (companyId?: number): Promise<import('../../types/modular-engine').WorkforceGroupDeductionDto[]> => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').WorkforceGroupDeductionDto[]>(`/workforce-attendance/group-deduction-rules${q}`);
    },
    createGroupDeductionRule: async (payload: import('../../types/modular-engine').CreateWorkforceGroupDeductionRequest, companyId?: number): Promise<import('../../types/modular-engine').WorkforceGroupDeductionDto> => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').WorkforceGroupDeductionDto>(`/workforce-attendance/group-deduction-rules${q}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    getMinimumWages: async (companyId?: number): Promise<import('../../types/modular-engine').MinimumWageTabulatorDto[]> => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').MinimumWageTabulatorDto[]>(`/workforce-attendance/minimum-wages${q}`);
    },
    createMinimumWage: async (payload: import('../../types/modular-engine').CreateMinimumWageTabulatorRequest, companyId?: number): Promise<import('../../types/modular-engine').MinimumWageTabulatorDto> => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').MinimumWageTabulatorDto>(`/workforce-attendance/minimum-wages${q}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    getSeparationReasons: async (companyId?: number): Promise<import('../../types/modular-engine').EmployeeSeparationReasonDto[]> => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').EmployeeSeparationReasonDto[]>(`/workforce-attendance/separation-reasons${q}`);
    },
    createSeparationReason: async (payload: import('../../types/modular-engine').CreateSeparationReasonRequest, companyId?: number): Promise<import('../../types/modular-engine').EmployeeSeparationReasonDto> => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').EmployeeSeparationReasonDto>(`/workforce-attendance/separation-reasons${q}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    getOperationalIncidents: async (companyId?: number): Promise<import('../../types/modular-engine').OperationalIncidentDto[]> => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').OperationalIncidentDto[]>(`/workforce-attendance/operational-incidents${q}`);
    },
    createOperationalIncident: async (payload: import('../../types/modular-engine').CreateOperationalIncidentRequest, companyId?: number): Promise<import('../../types/modular-engine').OperationalIncidentDto> => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').OperationalIncidentDto>(`/workforce-attendance/operational-incidents${q}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
  },
};
