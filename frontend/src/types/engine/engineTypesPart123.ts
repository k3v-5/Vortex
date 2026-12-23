// Vortex ERP - Modular Engine Types Part 123
// Auto-partitioned for strict Clean Code & SOLID modularity (< 400 lines)

import type { EmployeeAddressDto } from './engineTypesPart122';

export interface EmployeeEmploymentRecordDto {
  id: number;
  companyId: number;
  employeeId: number;
  contractType: string;
  hireDate: string;
  originalHireDate?: string;
  terminationDate?: string;
  terminationReason?: string;
  dailyWage: number;
  integratedDailyWage: number;
  monthlyWage: number;
  paymentFrequency: string;
  workShift: string;
  workScheduleNotes?: string;
  workLocationOrYard?: string;
  jobDescription?: string;
}

export interface EmployeeSocialSecurityDto {
  id: number;
  companyId: number;
  employeeId: number;
  socialSecurityNumber: string;
  baseContributionSalarySbc: number;
  employerRegistrationNumber?: string;
  imssClinicNumber?: string;
  imssDelegation?: string;
  imssSubDelegation?: string;
  imssRegistrationDate?: string;
  hasInfonavitCredit: boolean;
  infonavitCreditNumber?: string;
  infonavitDiscountType?: string;
  infonavitDiscountFactor: number;
  satTaxRegimeCode: string;
}

export interface EmployeeDriverLicenseDto {
  id: number;
  companyId: number;
  employeeId: number;
  licenseNumber: string;
  licenseType: string;
  issueDate: string;
  expirationDate: string;
  issuingAuthority: string;
  endorsementHazMat: boolean;
  endorsementDoubleArticulated: boolean;
  medicalCertificateNumber?: string;
  medicalCertificateExpirationDate?: string;
  isExpired: boolean;
  isMedicalExpired: boolean;
}

export interface EmployeeBankAccountDto {
  id: number;
  companyId: number;
  employeeId: number;
  bankId: number;
  bankName: string;
  accountNumber: string;
  clabeNumber: string;
  debitCardNumber?: string;
  accountingAccountCode?: string;
  isPrimaryPayrollAccount: boolean;
  isVerified: boolean;
}

export interface EmployeeMasterDto {
  id: number;
  companyId: number;
  employeeNumber: string;
  firstName: string;
  middleName?: string;
  lastName: string;
  secondLastName?: string;
  fullName: string;
  nickname?: string;
  dateOfBirth: string;
  rfc: string;
  curp: string;
  gender: string;
  bloodType: string;
  maritalStatus: string;
  departmentId: number;
  departmentName: string;
  positionId: number;
  positionTitle: string;
  immediateSupervisorId?: number;
  immediateSupervisorName?: string;
  workerType: string;
  employmentStatus: string;
  isExternalContractor: boolean;
  isExecutive: boolean;
  isUnionMember: boolean;
  unionName?: string;
  digitalSignatureSha256?: string;
  photoBlobUrl?: string;
  address?: EmployeeAddressDto;
  employmentRecord?: EmployeeEmploymentRecordDto;
  socialSecurity?: EmployeeSocialSecurityDto;
  driverLicenses: EmployeeDriverLicenseDto[];
  bankAccounts: EmployeeBankAccountDto[];
}

export interface StaffRequisitionCandidateDto {
  id: number;
  staffRequisitionId: number;
  candidateName: string;
  candidateRfc: string;
  candidatePhone: string;
  candidateEmail?: string;
  yearsOfExperience: number;
  evaluationNotes?: string;
  status: string;
  isHired: boolean;
  hiredAtUtc?: string;
}

export interface StaffRequisitionDto {
  id: number;
  companyId: number;
  requisitionNumber: string;
  departmentId: number;
  departmentName: string;
  positionTitle: string;
  vacanciesRequested: number;
  vacanciesFilled: number;
  salaryRangeMin: number;
  salaryRangeMax: number;
  justification: string;
  requiredWorkerType: string;
  urgencyLevel: string;
  requestedBy: string;
  requestedAtUtc: string;
  status: string;
  approvedBy?: string;
  approvedAtUtc?: string;
  rejectionReason?: string;
  digitalSignatureHmacSha256?: string;
  candidates: StaffRequisitionCandidateDto[];
}

export interface ImssConfrontaReportItemDto {
  employeeId: number;
  employeeNumber: string;
  fullName: string;
  curp: string;
  socialSecurityNumber: string;
  systemSbc: number;
  imssSuaSbc: number;
  sbcVariance: number;
  systemStatus: string;
  imssStatus: string;
  hasDiscrepancy: boolean;
  discrepancyNotes: string;
}

export interface EmployeeKardexMovementDto {
  id: number;
  employeeId: number;
  movementType: string;
  movementDate: string;
  previousValue: string;
  newValue: string;
  reason: string;
  authorizedBy: string;
}

export interface CreateEmployeeMasterPayload {
  companyId: number;
  employeeNumber: string;
  firstName: string;
  middleName?: string;
  lastName: string;
  secondLastName?: string;
  nickname?: string;
  dateOfBirth: string;
  rfc: string;
  curp: string;
  gender: string;
  bloodType: string;
  maritalStatus: string;
  departmentId: number;
  departmentName: string;
  positionId: number;
  positionTitle: string;
  immediateSupervisorId?: number;
  immediateSupervisorName?: string;
  workerType: string;
  isExternalContractor: boolean;
  isExecutive: boolean;
  isUnionMember: boolean;
  unionName?: string;
  dailyWage: number;
  paymentFrequency: string;
  contractType: string;
  hireDate: string;
  socialSecurityNumber?: string;
  baseContributionSalarySbc?: number;
  street?: string;
  externalNumber?: string;
  postalCode?: string;
  municipality?: string;
  state?: string;
  mobilePhone?: string;
}

export interface UpdateEmployeeAddressPayload {
  companyId: number;
  employeeId: number;
  street: string;
  externalNumber: string;
  internalNumber?: string;
  neighborhood: string;
  locality?: string;
  municipality: string;
  state: string;
  country: string;
  postalCode: string;
  latitude?: number;
  longitude?: number;
  homePhone?: string;
  mobilePhone?: string;
  personalEmail?: string;
  workEmail?: string;
  emergencyContactName?: string;
  emergencyContactPhone?: string;
  emergencyContactRelationship?: string;
}
