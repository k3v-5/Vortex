// Vortex ERP - Modular Engine Types Part 32
// Auto-partitioned for strict Clean Code & SOLID modularity (< 400 lines)

import type { DisabilityStatus, DisabilityType, DrugAlcoholTestReason, DrugTestResultStatus, DrugTestType, MedicalExamType, MedicalFitnessStatus, Nom087FatigueStatus, SubstanceActionTaken } from './engineTypesPart031';

export interface DriverMedicalExamDto {
  id: number;
  companyId: number;
  examFolio: string;
  employeeId: number;
  employeeFullName: string;
  employeeRfc: string;
  employeeCurp: string;
  age: number;
  gender: string;
  examType: MedicalExamType;
  examDateUtc: string;
  expirationDateUtc: string;
  systolicBloodPressure: number;
  diastolicBloodPressure: number;
  heartRateBpm: number;
  fastingGlucoseMgDl?: number;
  weightKg: number;
  heightCm: number;
  bodyMassIndex: number;
  visualAcuityRightEye: string;
  visualAcuityLeftEye: string;
  correctiveLensesRequired: boolean;
  epworthSleepinessScore?: number;
  medicalFitnessResult: MedicalFitnessStatus;
  examiningPhysicianName: string;
  physicianProfessionalLicense: string;
  clinicalObservations: string;
  digitalSignatureHash?: string;
  criteriaCount: number;
}

export interface CreateDriverMedicalExamDto {
  companyId: number;
  employeeId: number;
  employeeFullName: string;
  employeeRfc: string;
  employeeCurp: string;
  age: number;
  gender: string;
  examType: MedicalExamType;
  examDateUtc: string;
  systolicBloodPressure: number;
  diastolicBloodPressure: number;
  heartRateBpm: number;
  fastingGlucoseMgDl?: number;
  weightKg: number;
  heightCm: number;
  visualAcuityRightEye: string;
  visualAcuityLeftEye: string;
  correctiveLensesRequired: boolean;
  epworthSleepinessScore?: number;
  examiningPhysicianName: string;
  physicianProfessionalLicense: string;
  clinicalObservations: string;
}

export interface MedicalExamCriterionDto {
  id: number;
  driverMedicalExamId: number;
  categoryName: string;
  criterionName: string;
  isNormal: boolean;
  findingNotes: string;
  requiresFollowUp: boolean;
}

export interface AddMedicalExamCriterionDto {
  categoryName: string;
  criterionName: string;
  isNormal: boolean;
  findingNotes: string;
  requiresFollowUp: boolean;
}

export interface DrugAlcoholTestRecordDto {
  id: number;
  companyId: number;
  testFolio: string;
  employeeId: number;
  employeeFullName: string;
  reason: DrugAlcoholTestReason;
  testType: DrugTestType;
  testDateUtc: string;
  breathAlcoholLevel: number;
  isAlcoholNegative: boolean;
  substancesDetectedSummary: string;
  resultStatus: DrugTestResultStatus;
  certifiedLaboratoryName: string;
  chainOfCustodyFolio: string;
  medicalReviewOfficerName: string;
  administrativeAction: SubstanceActionTaken;
  isClearinghouseReported: boolean;
}

export interface CreateDrugAlcoholTestDto {
  companyId: number;
  employeeId: number;
  employeeFullName: string;
  reason: DrugAlcoholTestReason;
  testType: DrugTestType;
  testDateUtc: string;
  breathAlcoholLevel: number;
  substancesDetectedSummary: string;
  resultStatus: DrugTestResultStatus;
  certifiedLaboratoryName: string;
  chainOfCustodyFolio: string;
  medicalReviewOfficerName: string;
  administrativeAction: SubstanceActionTaken;
  isClearinghouseReported: boolean;
}

export interface OccupationalDisabilityRecordDto {
  id: number;
  companyId: number;
  imssFolio: string;
  employeeId: number;
  employeeFullName: string;
  disabilityType: DisabilityType;
  startDate: string;
  endDate: string;
  authorizedDays: number;
  medicalDiagnosisCie10: string;
  treatingDoctorName: string;
  imssClinicNumber: string;
  status: DisabilityStatus;
  authorizedByHrUser?: string;
  authorizedAtUtc?: string;
  hasAccidentInvestigationReport: boolean;
  subsidyPercentage: number;
  clinicalEvidenceUrl?: string;
}

export interface CreateOccupationalDisabilityDto {
  companyId: number;
  imssFolio: string;
  employeeId: number;
  employeeFullName: string;
  disabilityType: DisabilityType;
  startDate: string;
  endDate: string;
  authorizedDays: number;
  medicalDiagnosisCie10: string;
  treatingDoctorName: string;
  imssClinicNumber: string;
  hasAccidentInvestigationReport: boolean;
  subsidyPercentage: number;
  clinicalEvidenceUrl?: string;
}

export interface AuthorizeDisabilityDto {
  authorizedByHrUser: string;
  approve: boolean;
  rejectionNotes?: string;
}

export interface DriverFatigueAssessmentNOM087Dto {
  id: number;
  companyId: number;
  assessmentFolio: string;
  employeeId: number;
  employeeFullName: string;
  assessmentDateUtc: string;
  vehicleEconomicNumber: string;
  consecutiveRestHours: number;
  accumulatedDrivingHoursLast24: number;
  breathAlcoholReading: number;
  systolicBp: number;
  diastolicBp: number;
  fatigueScore: number;
  nom087ComplianceStatus: Nom087FatigueStatus;
  inspectorOrDoctorName: string;
  dispatchGateCleared: boolean;
}

export interface CreateFatigueAssessmentDto {
  companyId: number;
  employeeId: number;
  employeeFullName: string;
  vehicleEconomicNumber: string;
  consecutiveRestHours: number;
  accumulatedDrivingHoursLast24: number;
  breathAlcoholReading: number;
  systolicBp: number;
  diastolicBp: number;
  fatigueScore: number;
  inspectorOrDoctorName: string;
}

export interface OccupationalConsultationPrescriptionDto {
  id: number;
  companyId: number;
  prescriptionFolio: string;
  employeeId: number;
  employeeFullName: string;
  consultationDateUtc: string;
  chiefComplaint: string;
  diagnosisCie10: string;
  prescribedMedications: string;
  isSedativeDrowsinessRisk: boolean;
  restDaysGiven: number;
  treatingDoctorName: string;
  doctorLicenseNumber: string;
}

export interface CreateConsultationPrescriptionDto {
  companyId: number;
  employeeId: number;
  employeeFullName: string;
  chiefComplaint: string;
  diagnosisCie10: string;
  prescribedMedications: string;
  isSedativeDrowsinessRisk: boolean;
  restDaysGiven: number;
  treatingDoctorName: string;
  doctorLicenseNumber: string;
}

export interface OccupationalHealthSummaryDto {
  totalMedicalExams: number;
  activeDisabilitiesCount: number;
  totalDrugAlcoholTests: number;
  nom087GatePassesCount: number;
  totalFitDrivers: number;
  totalSuspendedDrivers: number;
}

export type EnvironmentalHologramType = 'Exento' | 'DobleCero_00' | 'Cero_0' | 'Uno_1' | 'Dos_2' | 'Rechazado';

export type VerificationInspectionStatus = 'Aprobado' | 'Condicionado' | 'Rechazado' | 'Vencido';

export type CleanTransportationProgramType = 'TransporteLimpioSemarnat' | 'EpaSmartWay' | 'DualCertified';

export type CleanTransportationAwardLevel = 'Excelente' | 'Bueno' | 'Aceptable' | 'EnProceso' | 'NoAprobado';

export type EnvironmentalCoverageType = 'ResponsabilidadAmbientalSCT' | 'DerrameSustanciasPeligrosas' | 'CompensacionBonosCarbono';
