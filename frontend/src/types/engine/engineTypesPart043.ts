// Vortex ERP - Modular Engine Types Part 43
// Auto-partitioned for strict Clean Code & SOLID modularity (< 400 lines)

export interface PettyCashEvidenceAttachmentDto {
  id: number;
  pettyCashTransactionId: number;
  fileName: string;
  fileType: string;
  filePath: string;
  fileSizeBytes: number;
  documentFolio?: string;
  systemComments?: string;
  userComments?: string;
  status: string;
  createdAtUtc: string;
}

export interface UploadPettyCashEvidenceDto {
  pettyCashTransactionId: number;
  companyId: number;
  fileName: string;
  fileType: string;
  filePath: string;
  fileSizeBytes: number;
  documentFolio?: string;
  userComments?: string;
}

export interface EmployeeVacationBalanceResponseDto {
  id: number;
  companyId: number;
  employeeId: number;
  employeeNumber: string;
  employeeFullName: string;
  jobPosition: string;
  department: string;
  hireDateUtc: string;
  seniorityYears: number;
  entitledVacationDays: number;
  daysEnjoyed: number;
  daysPendingEnjoyment: number;
  dailyBaseSalary: number;
  vacationBonusPercentage: number;
  vacationBonusAmount: number;
  isActive: boolean;
  notes?: string;
  createdAtUtc: string;
}

export interface CreateEmployeeVacationBalanceDto {
  companyId: number;
  employeeId: number;
  employeeNumber: string;
  employeeFullName: string;
  jobPosition: string;
  department: string;
  hireDateUtc: string;
  dailyBaseSalary: number;
  notes?: string;
}

export interface EmployeeVacationRequestResponseDto {
  id: number;
  companyId: number;
  vacationBalanceId: number;
  employeeId: number;
  employeeFullName: string;
  requestFolio: string;
  startDateUtc: string;
  endDateUtc: string;
  returnToWorkDateUtc: string;
  daysRequested: number;
  vacationSalaryAmount: number;
  vacationBonusCalculated: number;
  substituteEmployeeId?: number;
  substituteEmployeeName?: string;
  status: 'Solicitada' | 'AprobadaJefe' | 'AutorizadaRH' | 'EnGoce' | 'Concluida' | 'Rechazada' | 'Cancelada' | string;
  approvedByManager?: string;
  approvedByManagerAtUtc?: string;
  authorizedByHR?: string;
  authorizedByHRAtUtc?: string;
  notes?: string;
  createdAtUtc: string;
}

export interface SubmitVacationRequestDto {
  companyId: number;
  vacationBalanceId: number;
  employeeId: number;
  employeeFullName: string;
  startDateUtc: string;
  endDateUtc: string;
  returnToWorkDateUtc: string;
  daysRequested: number;
  substituteEmployeeId?: number;
  substituteEmployeeName?: string;
  notes?: string;
}

export interface ApproveVacationRequestDto {
  requestId: number;
  approverName: string;
  approverRole: 'MANAGER' | 'HR' | string;
  action: 'APROBAR' | 'RECHAZAR' | string;
  notes?: string;
}

export interface EmployeeLaborIncidentResponseDto {
  id: number;
  companyId: number;
  employeeId: number;
  employeeNumber: string;
  employeeFullName: string;
  incidentFolio: string;
  incidentType: 'FaltaInjustificada' | 'FaltaJustificada' | 'PermisoConGoce' | 'PermisoSinGoce' | 'Retardo' | 'SuspensionDisciplinaria' | 'HorasExtras' | 'DescansoLaborado' | string;
  incidentDateUtc: string;
  totalDays: number;
  totalHours: number;
  reasonOrCause: string;
  satAbsenceCode?: string;
  imssAbsenceCode?: string;
  deductionOrBonusAmount: number;
  status: 'Pendiente' | 'Autorizada' | 'Rechazada' | 'AplicadaNomina' | string;
  authorizedBy?: string;
  authorizedAtUtc?: string;
  payrollPeriodId?: number;
  notes?: string;
  createdAtUtc: string;
}

export interface RegisterLaborIncidentDto {
  companyId: number;
  employeeId: number;
  employeeNumber: string;
  employeeFullName: string;
  incidentType: string;
  incidentDateUtc: string;
  totalDays: number;
  totalHours: number;
  reasonOrCause: string;
  satAbsenceCode?: string;
  imssAbsenceCode?: string;
  deductionOrBonusAmount: number;
  payrollPeriodId?: number;
  notes?: string;
}

export interface AuthorizeLaborIncidentDto {
  incidentId: number;
  authorizedBy: string;
  action: 'AUTORIZAR' | 'RECHAZAR' | string;
  notes?: string;
}

export interface EmployeeMedicalDisabilityResponseDto {
  id: number;
  companyId: number;
  employeeId: number;
  employeeFullName: string;
  nssNumber: string;
  imssCertificateFolio: string;
  disabilityType: 'RiesgoTrabajo' | 'EnfermedadGeneral' | 'Maternidad' | string;
  startDateUtc: string;
  endDateUtc: string;
  daysAuthorized: number;
  subsidizedPercentage: number;
  medicalDiagnostic: string;
  clinicOrHospital: string;
  status: 'Registrada' | 'ValidadaIMSS' | 'AltaMedica' | 'Rechazada' | string;
  isExtendedCertificate: boolean;
  validatedByHR?: string;
  validatedAtUtc?: string;
  notes?: string;
  createdAtUtc: string;
}

export interface RegisterMedicalDisabilityDto {
  companyId: number;
  employeeId: number;
  employeeFullName: string;
  nssNumber: string;
  imssCertificateFolio: string;
  disabilityType: string;
  startDateUtc: string;
  endDateUtc: string;
  daysAuthorized: number;
  subsidizedPercentage: number;
  medicalDiagnostic: string;
  clinicOrHospital: string;
  isExtendedCertificate: boolean;
  notes?: string;
}

export interface ValidateMedicalDisabilityDto {
  disabilityId: number;
  validatedByHR: string;
  action: 'VALIDAR' | 'RECHAZAR' | string;
  notes?: string;
}

export interface AnnualBonusResponseDto {
  id: number;
  companyId: number;
  fiscalYear: number;
  employeeId: number;
  employeeNumber: string;
  employeeFullName: string;
  hireDateUtc: string;
  daysWorkedInYear: number;
  dailyBaseSalary: number;
  entitledBonusDays: number;
  grossBonusAmount: number;
  exemptBonusAmount: number;
  taxableBonusAmount: number;
  isrWithholdingAmount: number;
  netBonusAmountToPay: number;
  status: 'CALCULADO' | 'AUTORIZADO' | 'DISPERSADO' | string;
  bankDisbursementReference?: string;
  disbursedAtUtc?: string;
  notes?: string;
  createdAtUtc: string;
}

export interface CalculateAnnualBonusDto {
  companyId: number;
  fiscalYear: number;
  employeeId: number;
  employeeNumber: string;
  employeeFullName: string;
  hireDateUtc: string;
  daysWorkedInYear: number;
  dailyBaseSalary: number;
  umaDailyValue: number;
  notes?: string;
}

export interface DisburseAnnualBonusDto {
  bonusId: number;
  bankDisbursementReference: string;
  notes?: string;
}
