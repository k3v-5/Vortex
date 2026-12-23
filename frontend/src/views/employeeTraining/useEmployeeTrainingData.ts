import { useState, useCallback, useEffect } from 'react';
import { api, setActiveCompanyId } from '../../api/client';
import type {
  TrainingCourseDto,
  TrainingModuleSessionDto,
  CourseEnrollmentDto,
  CourseCertificationDto,
  EmployeeTrainingProfileDto,
  CourseAttachmentEvidenceDto,
  TrainingMetricsSummaryDto,
} from './employeeTrainingTypes';

export function useEmployeeTrainingData(selectedCompanyId: number) {
  const [loading, setLoading] = useState<boolean>(false);
  const [statusMessage, setStatusMessage] = useState<{ type: 'success' | 'error'; text: string } | null>(null);

  const [metrics, setMetrics] = useState<TrainingMetricsSummaryDto>({
    totalScheduledCourses: 0,
    totalInTrainingEmployees: 0,
    totalCertifiedOperatorsThisYear: 0,
    totalEscuelitaApprentices: 0,
    expiringCertificationsIn30Days: 0,
    overallPassingRatePercentage: 0,
  });

  const [courses, setCourses] = useState<TrainingCourseDto[]>([]);
  const [selectedCourse, setSelectedCourse] = useState<TrainingCourseDto | null>(null);
  const [courseSessions, setCourseSessions] = useState<TrainingModuleSessionDto[]>([]);
  const [enrollments, setEnrollments] = useState<CourseEnrollmentDto[]>([]);
  const [certifications, setCertifications] = useState<CourseCertificationDto[]>([]);
  const [escuelitaProfiles, setEscuelitaProfiles] = useState<EmployeeTrainingProfileDto[]>([]);
  const [evidences, setEvidences] = useState<CourseAttachmentEvidenceDto[]>([]);

  const loadData = useCallback(async () => {
    setLoading(true);
    try {
      const [metricsData, coursesData, certsData, profilesData, evidenceData] = await Promise.all([
        api.getTrainingMetrics(selectedCompanyId),
        api.getTrainingCourses(selectedCompanyId),
        api.getCourseCertifications(selectedCompanyId),
        api.getTrainingProfiles(selectedCompanyId),
        api.getCourseAttachments(undefined, selectedCompanyId),
      ]);
      setMetrics(metricsData);
      setCourses(coursesData);
      setCertifications(certsData);
      setEscuelitaProfiles(profilesData);
      setEvidences(evidenceData);

      if (coursesData.length > 0) {
        const course = coursesData[0];
        setSelectedCourse(course);
        const [sessions, enrolls] = await Promise.all([
          api.getCourseSessions(course.id, selectedCompanyId),
          api.getCourseEnrollments(course.id, selectedCompanyId),
        ]);
        setCourseSessions(sessions);
        setEnrollments(enrolls);
      } else {
        setSelectedCourse(null);
        setCourseSessions([]);
        setEnrollments([]);
      }
    } catch (err: any) {
      setStatusMessage({ type: 'error', text: err.message || 'Error al cargar los datos de capacitación.' });
    } finally {
      setLoading(false);
    }
  }, [selectedCompanyId]);

  useEffect(() => {
    setActiveCompanyId(selectedCompanyId);
    loadData();
  }, [selectedCompanyId, loadData]);

  const handleSelectCourse = useCallback(async (course: TrainingCourseDto) => {
    setSelectedCourse(course);
    try {
      const [sessions, enrolls] = await Promise.all([
        api.getCourseSessions(course.id, selectedCompanyId),
        api.getCourseEnrollments(course.id, selectedCompanyId),
      ]);
      setCourseSessions(sessions);
      setEnrollments(enrolls);
    } catch (err: any) {
      setStatusMessage({ type: 'error', text: 'Error al cargar detalles del curso: ' + err.message });
    }
  }, [selectedCompanyId]);

  return {
    loading,
    statusMessage,
    setStatusMessage,
    metrics,
    courses,
    selectedCourse,
    setSelectedCourse,
    courseSessions,
    setCourseSessions,
    enrollments,
    setEnrollments,
    certifications,
    escuelitaProfiles,
    evidences,
    setEvidences,
    loadData,
    handleSelectCourse,
  };
}
