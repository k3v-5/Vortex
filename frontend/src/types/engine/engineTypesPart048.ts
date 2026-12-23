// Vortex ERP - Modular Engine Types Part 48
// Auto-partitioned for strict Clean Code & SOLID modularity (< 400 lines)

import type { TrainingEvidenceType } from './engineTypesPart046';

export interface CreateCourseAttachmentEvidenceRequest {
  trainingCourseId: number;
  employeeId?: number | null;
  employeeName?: string | null;
  documentTitle: string;
  fileName: string;
  fileSizeBytes: number;
  contentType: string;
  storageFilePath: string;
  evidenceType: TrainingEvidenceType;
  uploadedByUserId: string;
  companyId: number;
}

export interface TrainingMetricsSummaryDto {
  totalScheduledCourses: number;
  totalInTrainingEmployees: number;
  totalCertifiedOperatorsThisYear: number;
  totalEscuelitaApprentices: number;
  expiringCertificationsIn30Days: number;
  overallPassingRatePercentage: number;
}

export type SocialSecurityWorkerType = 'Permanente' | 'EventualCiudad' | 'EventualConstruccion' | number;

export type SocialSecurityWorkingDayType = 'Completa8h' | 'Reducida' | 'SemanaReducida' | number;

export type SocialSecurityEmployeeStatus = 'Activo' | 'Baja' | 'Incapacitado' | 'Pensionado' | number;

export type SocialSecurityMovementType = 'AltaReingreso' | 'BajaDefinitiva' | 'ModificacionSalarioSbc' | number;

export type SocialSecurityMovementTransmissionStatus = 'PendienteEnvio' | 'TransmitidoIdse' | 'AceptadoImss' | 'RechazadoConError' | number;

export type ImssDisabilityBranchType = 'RiesgoDeTrabajoRT' | 'EnfermedadGeneralEG' | 'MaternidadPrenatal' | 'MaternidadPostnatal' | 'AccidenteEnTrayecto' | number;

export type InfonavitDiscountType = 'PorcentajeSalario' | 'CuotaFijaPesos' | 'FactorDescuentoVsmUma' | number;

export type LoanRetentionStatus = 'Activo' | 'Suspendido' | 'Concluido' | 'Cancelado' | number;

export interface EmployeeSocialSecurityProfileDto {
  id: number;
  employeeId: number;
  employeeNumber: string;
  employeeName: string;
  curp: string;
  rfc: string;
  nss: string;
  employerRegistrationNumber: string;
  department: string;
  jobPosition: string;
  workerType: SocialSecurityWorkerType;
  workingDayType: SocialSecurityWorkingDayType;
  dailySalary: number;
  integrationFactor: number;
  baseContributionSalarySbc: number;
  affiliationDateUtc: string;
  lastSbcModificationDateUtc?: string | null;
  status: SocialSecurityEmployeeStatus;
  medicalClinicUmf: string;
  stateCodeImss: string;
  hasInfonavitCredit: boolean;
  hasFonacotCredit: boolean;
  remarks?: string | null;
  companyId: number;
}

export interface CreateEmployeeSocialSecurityProfileRequest {
  employeeId: number;
  employeeNumber: string;
  employeeName: string;
  curp: string;
  rfc: string;
  nss: string;
  employerRegistrationNumber: string;
  department: string;
  jobPosition: string;
  workerType: number;
  workingDayType: number;
  dailySalary: number;
  seniorityYears: number;
  affiliationDateUtc: string;
  medicalClinicUmf: string;
  stateCodeImss: string;
  hasInfonavitCredit: boolean;
  hasFonacotCredit: boolean;
  remarks?: string | null;
  companyId: number;
}

export interface UpdateEmployeeSocialSecurityProfileRequest {
  id: number;
  dailySalary: number;
  seniorityYears: number;
  workerType: number;
  workingDayType: number;
  medicalClinicUmf: string;
  hasInfonavitCredit: boolean;
  hasFonacotCredit: boolean;
  remarks?: string | null;
}

export interface SocialSecurityMovementDto {
  id: number;
  movementFolio: string;
  employeeId: number;
  employeeNumber: string;
  employeeName: string;
  curp: string;
  nss: string;
  employerRegistrationNumber: string;
  movementType: SocialSecurityMovementType;
  movementDateUtc: string;
  previousBaseContributionSalarySbc: number;
  newBaseContributionSalarySbc: number;
  separationCauseCode?: string | null;
  separationCauseDescription?: string | null;
  idseBatchLotFolio?: string | null;
  idseAcknowledgmentReceiptHash?: string | null;
  transmissionStatus: SocialSecurityMovementTransmissionStatus;
  transmissionDateUtc?: string | null;
  imssApprovalDateUtc?: string | null;
  transmissionErrorMessage?: string | null;
  transmittedByUserId: string;
  companyId: number;
}

export interface CreateSocialSecurityMovementRequest {
  employeeId: number;
  employeeNumber: string;
  employeeName: string;
  curp: string;
  nss: string;
  employerRegistrationNumber: string;
  movementType: number;
  movementDateUtc: string;
  previousBaseContributionSalarySbc: number;
  newBaseContributionSalarySbc: number;
  separationCauseCode?: string | null;
  separationCauseDescription?: string | null;
  transmittedByUserId: string;
  companyId: number;
}

export interface TransmitMovementIdseRequest {
  movementId: number;
  transmittedByUserId: string;
}

export interface ImssMedicalDisabilityDto {
  id: number;
  certificateFolio: string;
  employeeId: number;
  employeeNumber: string;
  employeeName: string;
  nss: string;
  disabilityBranch: ImssDisabilityBranchType;
  authorizedDaysCount: number;
  startDateUtc: string;
  endDateUtc: string;
  subsidizedPercentageByImss: number;
  isInitialDisability: boolean;
  companySubsidizesFirstThreeDays: boolean;
  companyAbsorbedAmount: number;
  hasPermanentSequelaeDischarge: boolean;
  stFormatNumber?: string | null;
  attendingDoctorName: string;
  medicalClinicUmf: string;
  status: string;
  diagnosisSummary?: string | null;
  companyId: number;
}

export interface CreateImssMedicalDisabilityRequest {
  certificateFolio: string;
  employeeId: number;
  employeeNumber: string;
  employeeName: string;
  nss: string;
  disabilityBranch: number;
  authorizedDaysCount: number;
  startDateUtc: string;
  endDateUtc: string;
  isInitialDisability: boolean;
  stFormatNumber?: string | null;
  attendingDoctorName: string;
  medicalClinicUmf: string;
  diagnosisSummary?: string | null;
  companyId: number;
}

export interface InfonavitLoanRetentionDto {
  id: number;
  loanCreditNumber: string;
  employeeId: number;
  employeeNumber: string;
  employeeName: string;
  nss: string;
  noticeRetentionFolio: string;
  noticeDateUtc: string;
  discountType: InfonavitDiscountType;
  discountValue: number;
  monthlyHousingInsuranceDeduction: number;
  accumulatedBimonthlyRetainedAmount: number;
  status: LoanRetentionStatus;
  suspensionNoticeDateUtc?: string | null;
  suspensionNoticeFolio?: string | null;
  remarks?: string | null;
  companyId: number;
}

export interface CreateInfonavitLoanRetentionRequest {
  loanCreditNumber: string;
  employeeId: number;
  employeeNumber: string;
  employeeName: string;
  nss: string;
  noticeRetentionFolio: string;
  noticeDateUtc: string;
  discountType: number;
  discountValue: number;
  monthlyHousingInsuranceDeduction: number;
  remarks?: string | null;
  companyId: number;
}

export interface FonacotRetentionCreditDto {
  id: number;
  creditNumber: string;
  employeeId: number;
  employeeNumber: string;
  employeeName: string;
  rfc: string;
  totalInstallmentsCount: number;
  currentInstallmentNumber: number;
  monthlyRetentionAmount: number;
  totalCreditAmount: number;
  totalRetainedSoFar: number;
  outstandingBalance: number;
  status: LoanRetentionStatus;
  confrontaDiscrepancyNotes?: string | null;
  companyId: number;
}
