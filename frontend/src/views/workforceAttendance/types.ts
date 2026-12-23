export interface WorkforceAttendanceViewProps {
  companyId?: number;
}

export interface OvertimeFormState {
  employeeId: number;
  employeeNumber: string;
  employeeFullName: string;
  department: string;
  shiftDate: string;
  hoursRequested: number;
  overtimeType: string;
  hourlyRateMxn: number;
  reason: string;
}

export interface HomeOfficeFormState {
  employeeId: number;
  employeeNumber: string;
  employeeFullName: string;
  department: string;
  workDate: string;
  reason: string;
  ipAddress: string;
  hasSignedAgreement: boolean;
  deliverablesSummary: string;
}

export interface TimeOffFormState {
  employeeId: number;
  employeeNumber: string;
  employeeFullName: string;
  leaveType: string;
  startDate: string;
  endDate: string;
  totalDays: number;
  isPaid: boolean;
  reason: string;
}

export interface PunchFormState {
  deviceId: string;
  deviceName: string;
  employeeId: number;
  employeeNumber: string;
  employeeFullName: string;
  checkType: string;
  verificationMethod: string;
  isManualOverride: boolean;
  overrideJustification: string;
}

export interface DeductionFormState {
  code: string;
  conceptName: string;
  isFixed: boolean;
  isGlobal: boolean;
  isPercentage: boolean;
  defaultAmountMxn: number;
  defaultPercentage: number;
  appliesToOperatorsOnly: boolean;
  satDeductionCode: string;
}

export interface IncidentFormState {
  incidentType: string;
  severity: string;
  reportedBy: string;
  incidentDate: string;
  description: string;
  resolutionNotes: string;
}
