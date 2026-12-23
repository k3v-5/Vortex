// Vortex ERP - Modular Engine Types Part 47
// Auto-partitioned for strict Clean Code & SOLID modularity (< 400 lines)

import type { CertificationResult, EnrollmentStatus, TrainingCourseStatus, TrainingEvidenceType, TrainingModality, TrainingProgramType } from './engineTypesPart046';

export interface TrainingCourseDto {
  id: number;
  courseCode: string;
  courseName: string;
  description: string;
  standardTopicNorm: string;
  modality: TrainingModality;
  status: TrainingCourseStatus;
  scheduledStartDateUtc: string;
  scheduledEndDateUtc: string;
  totalSessionsCount: number;
  totalDurationHours: number;
  instructorId?: number | null;
  instructorName: string;
  instructorRfc: string;
  instructorStpsRegistrationKey: string;
  trainingInstitutionName: string;
  venueLocation: string;
  maxAttendeesCapacity: number;
  enrolledCount: number;
  totalCost: number;
  issuesStpsDc3Certificate: boolean;
  certificateValidityMonths: number;
  companyId: number;
}

export interface CreateTrainingCourseRequest {
  courseCode: string;
  courseName: string;
  description: string;
  standardTopicNorm: string;
  modality: TrainingModality;
  scheduledStartDateUtc: string;
  scheduledEndDateUtc: string;
  totalSessionsCount: number;
  totalDurationHours: number;
  instructorId?: number | null;
  instructorName: string;
  instructorRfc: string;
  instructorStpsRegistrationKey: string;
  trainingInstitutionName: string;
  venueLocation: string;
  maxAttendeesCapacity: number;
  totalCost: number;
  issuesStpsDc3Certificate: boolean;
  certificateValidityMonths: number;
  companyId: number;
}

export interface UpdateTrainingCourseRequest {
  id: number;
  courseName: string;
  description: string;
  standardTopicNorm: string;
  modality: TrainingModality;
  status: TrainingCourseStatus;
  scheduledStartDateUtc: string;
  scheduledEndDateUtc: string;
  totalSessionsCount: number;
  totalDurationHours: number;
  instructorName: string;
  instructorRfc: string;
  instructorStpsRegistrationKey: string;
  trainingInstitutionName: string;
  venueLocation: string;
  maxAttendeesCapacity: number;
  totalCost: number;
  issuesStpsDc3Certificate: boolean;
  certificateValidityMonths: number;
}

export interface TrainingModuleSessionDto {
  id: number;
  trainingCourseId: number;
  sessionOrderNumber: number;
  topicTitle: string;
  sessionDateUtc: string;
  startTime: string;
  endTime: string;
  durationHours: number;
  sessionInstructorName: string;
  venueRoom: string;
  companyId: number;
}

export interface CreateTrainingModuleSessionRequest {
  trainingCourseId: number;
  sessionOrderNumber: number;
  topicTitle: string;
  sessionDateUtc: string;
  startTime: string;
  endTime: string;
  durationHours: number;
  sessionInstructorName: string;
  venueRoom: string;
  companyId: number;
}

export interface CourseEnrollmentDto {
  id: number;
  trainingCourseId: number;
  courseName: string;
  employeeId: number;
  employeeNumber: string;
  employeeName: string;
  department: string;
  jobPosition: string;
  enrollmentDateUtc: string;
  status: EnrollmentStatus;
  attendedSessionsCount: number;
  attendancePercentage: number;
  evaluationScore?: number | null;
  hasPassedCourse: boolean;
  remarks?: string | null;
  companyId: number;
}

export interface CreateCourseEnrollmentRequest {
  trainingCourseId: number;
  employeeId: number;
  employeeNumber: string;
  employeeName: string;
  department: string;
  jobPosition: string;
  companyId: number;
}

export interface RecordCourseAttendanceAndScoreRequest {
  enrollmentId: number;
  attendedSessionsCount: number;
  attendancePercentage: number;
  evaluationScore: number;
  remarks?: string | null;
}

export interface CourseCertificationDto {
  id: number;
  certificateFolio: string;
  trainingCourseId: number;
  courseName: string;
  employeeId: number;
  employeeNumber: string;
  employeeName: string;
  employeeCurp: string;
  employeeOccupationCategory: string;
  finalGrade: number;
  result: CertificationResult;
  issueDateUtc: string;
  expiryDateUtc: string;
  isExpired: boolean;
  stpsTrainerRegistrationNumber: string;
  stpsTrainerRepresentativeSignature: string;
  companyLegalRepresentativeSignature: string;
  jointCommissionRepresentativeSignature: string;
  digitalValidationQrHash: string;
  isCtpatEndorsed: boolean;
  companyId: number;
}

export interface IssueDc3CertificateRequest {
  trainingCourseId: number;
  employeeId: number;
  employeeNumber: string;
  employeeName: string;
  employeeCurp: string;
  employeeOccupationCategory: string;
  finalGrade: number;
  stpsTrainerRegistrationNumber: string;
  stpsTrainerRepresentativeSignature: string;
  companyLegalRepresentativeSignature: string;
  jointCommissionRepresentativeSignature: string;
  isCtpatEndorsed: boolean;
  companyId: number;
}

export interface EmployeeTrainingProfileDto {
  id: number;
  employeeId: number;
  employeeNumber: string;
  employeeName: string;
  department: string;
  programType: TrainingProgramType;
  trainingStartDateUtc: string;
  graduationDateUtc?: string | null;
  isGraduatedAndReleasedToSoloRoute: boolean;
  classroomHoursCompleted: number;
  simulatorHoursCompleted: number;
  yardManeuverHoursCompleted: number;
  supervisedRouteHoursCompleted: number;
  totalTrainingHoursCompleted: number;
  mentorInstructorEmployeeId?: number | null;
  mentorInstructorName?: string | null;
  hasPassedMedicalPsychophysicalExam: boolean;
  hasPassedToxicologyAntidopingExam: boolean;
  hasPassedCtpatBackgroundSecurityCheck: boolean;
  evaluationStatus: string;
  supervisorReleaseNotes?: string | null;
  companyId: number;
}

export interface CreateEmployeeTrainingProfileRequest {
  employeeId: number;
  employeeNumber: string;
  employeeName: string;
  department: string;
  programType: TrainingProgramType;
  trainingStartDateUtc: string;
  mentorInstructorEmployeeId?: number | null;
  mentorInstructorName?: string | null;
  classroomHoursCompleted?: number;
  simulatorHoursCompleted?: number;
  yardManeuverHoursCompleted?: number;
  supervisedRouteHoursCompleted?: number;
  hasPassedMedicalPsychophysicalExam: boolean;
  hasPassedToxicologyAntidopingExam: boolean;
  hasPassedCtpatBackgroundSecurityCheck: boolean;
  companyId: number;
}

export interface ReleaseEmployeeToRouteRequest {
  employeeTrainingProfileId: number;
  authorizingSupervisorUserId: string;
  finalReleaseNotes: string;
}

export interface CourseAttachmentEvidenceDto {
  id: number;
  trainingCourseId: number;
  courseName: string;
  employeeId?: number | null;
  employeeName?: string | null;
  documentTitle: string;
  fileName: string;
  fileSizeBytes: number;
  contentType: string;
  storageFilePath: string;
  evidenceType: TrainingEvidenceType;
  uploadedByUserId: string;
  uploadDateUtc: string;
  companyId: number;
}
