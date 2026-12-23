// Vortex ERP - Modular Engine Types Part 163
// Auto-partitioned for strict Clean Code & SOLID modularity (< 400 lines)

export interface WorkerClinicalReviewDetailDto {
  id: number;
  clinicalHistoryId: number;
  categoryTypeId: number;
  categoryTypeName: string;
  subCategoryTypeId: number;
  subCategoryTypeName: string;
  isReviewed: boolean;
  hasFindings: boolean;
  findingsObservation: string;
  status: string;
}

export interface WorkerMedicalPrescriptionDto {
  id: number;
  clinicalHistoryId: number;
  prescriptionFolio: string;
  issuedDate: string;
  medicationName: string;
  dosageAndFrequency: string;
  treatmentDurationDays: number;
  instructions: string;
  contraindicatedForDriving: boolean;
  status: string;
}

export interface WorkerClinicalHistoryDto {
  id: number;
  companyId: number;
  workerId: number;
  workerEmployeeNumber: string;
  workerFullName: string;
  workerJobRole: string;
  evaluationDate: string;
  workerAge: number;
  gender: string;
  bloodType: string;
  responsibleDoctor: string;
  medicalLicenseNumber: string;
  systolicPressure: number;
  diastolicPressure: number;
  heartRateBpm: number;
  glucoseMgDl: number;
  weightKg: number;
  heightCm: number;
  bodyMassIndex: number;
  visualAcuityLeftEye: number;
  visualAcuityRightEye: number;
  aptitudeStatus: number; 
  toxicologyResult: number; 
  toxicologySubstancesTested: string;
  requiresCorrectiveLenses: boolean;
  nextEvaluationDueDate?: string | null;
  clinicalDiagnosis: string;
  medicalObservations: string;
  status: string;
  reviewDetails: WorkerClinicalReviewDetailDto[];
  prescriptions: WorkerMedicalPrescriptionDto[];
}

export interface CreateClinicalReviewDetailPayload {
  categoryTypeId: number;
  categoryTypeName: string;
  subCategoryTypeId: number;
  subCategoryTypeName: string;
  isReviewed: boolean;
  hasFindings: boolean;
  findingsObservation: string;
}

export interface CreateWorkerClinicalHistoryPayload {
  companyId: number;
  workerId: number;
  workerEmployeeNumber: string;
  workerFullName: string;
  workerJobRole: string;
  evaluationDate: string;
  workerAge: number;
  gender: string;
  bloodType: string;
  responsibleDoctor: string;
  medicalLicenseNumber: string;
  systolicPressure: number;
  diastolicPressure: number;
  heartRateBpm: number;
  glucoseMgDl: number;
  weightKg: number;
  heightCm: number;
  visualAcuityLeftEye: number;
  visualAcuityRightEye: number;
  toxicologyResult: number;
  toxicologySubstancesTested?: string;
  requiresCorrectiveLenses: boolean;
  clinicalDiagnosis: string;
  medicalObservations?: string;
  reviewDetails?: CreateClinicalReviewDetailPayload[];
}

export interface CreateWorkerPrescriptionPayload {
  clinicalHistoryId: number;
  medicationName: string;
  dosageAndFrequency: string;
  treatmentDurationDays: number;
  instructions: string;
  contraindicatedForDriving: boolean;
}

export interface WorkerTrainingCourseDto {
  id: number;
  companyId: number;
  courseCode: string;
  courseName: string;
  description: string;
  instructorName: string;
  modality: number; 
  durationHours: number;
  minimumPassingGrade: number;
  targetDepartment: string;
  scheduledStartDate: string;
  scheduledEndDate: string;
  trainingVenueLocation: string;
  stpsFormDc3Required: string;
  status: string;
  enrollmentsCount: number;
}

export interface CreateWorkforceTrainingCoursePayload {
  companyId: number;
  courseCode: string;
  courseName: string;
  description: string;
  instructorName: string;
  modality: number;
  durationHours: number;
  minimumPassingGrade: number;
  targetDepartment: string;
  scheduledStartDate: string;
  scheduledEndDate: string;
  trainingVenueLocation: string;
  stpsFormDc3Required: string;
}

export interface WorkerTrainingEnrollmentDto {
  id: number;
  courseId: number;
  courseCode: string;
  courseName: string;
  workerId: number;
  workerEmployeeNumber: string;
  workerFullName: string;
  workerJobRole: string;
  enrollmentStatus: number; 
  finalGrade: number;
  attendancePercentage: number;
  certificateFolioDc3?: string | null;
  certificationDate?: string | null;
  instructorComments?: string | null;
  status: string;
}

export interface EnrollWorkerInCoursePayload {
  courseId: number;
  workerId: number;
  workerEmployeeNumber: string;
  workerFullName: string;
  workerJobRole: string;
}

export interface GradeCourseEnrollmentPayload {
  enrollmentId: number;
  finalGrade: number;
  attendancePercentage: number;
  instructorComments?: string;
}

export interface WorkerStaffingRequisitionDto {
  id: number;
  companyId: number;
  requisitionFolio: string;
  jobPositionTitle: string;
  requestingDepartment: string;
  vacanciesCount: number;
  justificationReason: string;
  proposedSalaryRangeMin: number;
  proposedSalaryRangeMax: number;
  requisitionStatus: number; 
  approvedByUserName?: string | null;
  approvedAtUtc?: string | null;
  status: string;
}

export interface CreateStaffingRequisitionPayload {
  companyId: number;
  jobPositionTitle: string;
  requestingDepartment: string;
  vacanciesCount: number;
  justificationReason: string;
  proposedSalaryRangeMin: number;
  proposedSalaryRangeMax: number;
}

export interface WorkerStaffingAssignmentDto {
  id: number;
  companyId: number;
  workerId: number;
  workerEmployeeNumber: string;
  workerFullName: string;
  assignmentAreaType: string;
  assignmentSpecificLocation: string;
  effectiveStartDate: string;
  effectiveEndDate?: string | null;
  supervisorWorkerName: string;
  remarks: string;
  status: string;
}

export interface AssignWorkerToAreaPayload {
  companyId: number;
  workerId: number;
  workerEmployeeNumber: string;
  workerFullName: string;
  assignmentAreaType: string;
  assignmentSpecificLocation: string;
  effectiveStartDate: string;
  supervisorWorkerName: string;
  remarks: string;
}

export interface WorkerIncidentAgreementDto {
  id: number;
  companyId: number;
  agreementFolio: string;
  workerId: number;
  workerEmployeeNumber: string;
  workerFullName: string;
  incidentDate: string;
  agreementDate: string;
  incidentCategory: string;
  descriptionOfFacts: string;
  settlementTerms: string;
  humanResourcesRepresentative: string;
  unionRepresentative: string;
  status: string;
}
