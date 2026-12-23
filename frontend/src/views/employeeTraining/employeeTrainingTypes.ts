import type {
  TrainingCourseDto,
  CreateTrainingCourseRequest,
  TrainingModuleSessionDto,
  CreateTrainingModuleSessionRequest,
  CourseEnrollmentDto,
  CreateCourseEnrollmentRequest,
  RecordCourseAttendanceAndScoreRequest,
  CourseCertificationDto,
  IssueDc3CertificateRequest,
  EmployeeTrainingProfileDto,
  CreateEmployeeTrainingProfileRequest,
  ReleaseEmployeeToRouteRequest,
  CourseAttachmentEvidenceDto,
  CreateCourseAttachmentEvidenceRequest,
  TrainingMetricsSummaryDto,
  TrainingModality,
  TrainingEvidenceType,
} from '../../types/modular-engine';

export type {
  TrainingCourseDto,
  CreateTrainingCourseRequest,
  TrainingModuleSessionDto,
  CreateTrainingModuleSessionRequest,
  CourseEnrollmentDto,
  CreateCourseEnrollmentRequest,
  RecordCourseAttendanceAndScoreRequest,
  CourseCertificationDto,
  IssueDc3CertificateRequest,
  EmployeeTrainingProfileDto,
  CreateEmployeeTrainingProfileRequest,
  ReleaseEmployeeToRouteRequest,
  CourseAttachmentEvidenceDto,
  CreateCourseAttachmentEvidenceRequest,
  TrainingMetricsSummaryDto,
  TrainingModality,
  TrainingEvidenceType,
};

export type TrainingTabType = 'courses' | 'enrollments' | 'certifications' | 'escuelita' | 'evidence';

export interface EmployeeTrainingViewProps {
  companyId?: number;
}
