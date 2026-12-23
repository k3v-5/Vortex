import { useState, useEffect, useCallback, FormEvent } from 'react';
import { api } from '../../api/client';
import { useAuth } from '../../contexts/AuthContext';
import type {
  TrainingCourseDto,
  CreateTrainingCourseRequest,
  TrainingModuleSessionDto,
  CreateTrainingModuleSessionRequest,
  CourseEnrollmentDto,
  CreateCourseEnrollmentRequest,
  RecordCourseAttendanceAndScoreRequest,
  IssueDc3CertificateRequest,
  EmployeeTrainingProfileDto,
  CreateEmployeeTrainingProfileRequest,
  ReleaseEmployeeToRouteRequest,
  CourseAttachmentEvidenceDto,
  CreateCourseAttachmentEvidenceRequest,
} from './employeeTrainingTypes';

interface UseEmployeeTrainingOperationsProps {
  selectedCompanyId: number;
  selectedCourse: TrainingCourseDto | null;
  setCourseSessions: React.Dispatch<React.SetStateAction<TrainingModuleSessionDto[]>>;
  setEnrollments: React.Dispatch<React.SetStateAction<CourseEnrollmentDto[]>>;
  setEvidences: React.Dispatch<React.SetStateAction<CourseAttachmentEvidenceDto[]>>;
  loadData: () => Promise<void>;
  setStatusMessage: (msg: { type: 'success' | 'error'; text: string } | null) => void;
}

export function useEmployeeTrainingOperations({
  selectedCompanyId,
  selectedCourse,
  setCourseSessions,
  setEnrollments,
  setEvidences,
  loadData,
  setStatusMessage,
}: UseEmployeeTrainingOperationsProps) {
  const { user } = useAuth();

  const [showCourseModal, setShowCourseModal] = useState<boolean>(false);
  const [showSessionModal, setShowSessionModal] = useState<boolean>(false);
  const [showEnrollModal, setShowEnrollModal] = useState<boolean>(false);
  const [showEvaluateModal, setShowEvaluateModal] = useState<boolean>(false);
  const [selectedEnrollmentForEval, setSelectedEnrollmentForEval] = useState<CourseEnrollmentDto | null>(null);
  const [showDc3Modal, setShowDc3Modal] = useState<boolean>(false);
  const [showEscuelitaModal, setShowEscuelitaModal] = useState<boolean>(false);
  const [showReleaseModal, setShowReleaseModal] = useState<boolean>(false);
  const [selectedProfileForRelease, setSelectedProfileForRelease] = useState<EmployeeTrainingProfileDto | null>(null);
  const [showEvidenceModal, setShowEvidenceModal] = useState<boolean>(false);

  const [courseForm, setCourseForm] = useState<CreateTrainingCourseRequest>({
    courseCode: '',
    courseName: '',
    description: '',
    standardTopicNorm: '',
    modality: 'Presencial',
    scheduledStartDateUtc: new Date().toISOString().substring(0, 10),
    scheduledEndDateUtc: new Date(Date.now() + 86400000 * 2).toISOString().substring(0, 10),
    totalSessionsCount: 0,
    totalDurationHours: 16,
    instructorName: '',
    instructorRfc: '',
    instructorStpsRegistrationKey: '',
    trainingInstitutionName: '',
    venueLocation: '',
    maxAttendeesCapacity: 0,
    totalCost: 0,
    issuesStpsDc3Certificate: true,
    certificateValidityMonths: 24,
    companyId: selectedCompanyId,
  });

  const [sessionForm, setSessionForm] = useState<CreateTrainingModuleSessionRequest>({
    trainingCourseId: 0,
    sessionOrderNumber: 1,
    topicTitle: '',
    sessionDateUtc: new Date().toISOString().substring(0, 10),
    startTime: '',
    endTime: '',
    durationHours: 4,
    sessionInstructorName: '',
    venueRoom: '',
    companyId: selectedCompanyId,
  });

  const [enrollForm, setEnrollForm] = useState<CreateCourseEnrollmentRequest>({
    trainingCourseId: 0,
    employeeId: 0,
    employeeNumber: '',
    employeeName: '',
    department: 'Operaciones',
    jobPosition: '',
    companyId: selectedCompanyId,
  });

  const [evalForm, setEvalForm] = useState<RecordCourseAttendanceAndScoreRequest>({
    enrollmentId: 0,
    attendedSessionsCount: 0,
    attendancePercentage: 0,
    evaluationScore: 0,
    remarks: '',
  });

  const [dc3Form, setDc3Form] = useState<IssueDc3CertificateRequest>({
    trainingCourseId: 0,
    employeeId: 0,
    employeeNumber: '',
    employeeName: '',
    employeeCurp: '',
    employeeOccupationCategory: '',
    finalGrade: 90,
    stpsTrainerRegistrationNumber: '',
    stpsTrainerRepresentativeSignature: '',
    companyLegalRepresentativeSignature: '',
    jointCommissionRepresentativeSignature: '',
    isCtpatEndorsed: false,
    companyId: selectedCompanyId,
  });

  const [escuelitaForm, setEscuelitaForm] = useState<CreateEmployeeTrainingProfileRequest>({
    employeeId: 0,
    employeeNumber: '',
    employeeName: '',
    department: 'Operaciones',
    programType: 'OperadorAprendizEscuelita',
    trainingStartDateUtc: new Date().toISOString().substring(0, 10),
    mentorInstructorName: '',
    classroomHoursCompleted: 0,
    simulatorHoursCompleted: 0,
    yardManeuverHoursCompleted: 0,
    supervisedRouteHoursCompleted: 0,
    hasPassedMedicalPsychophysicalExam: true,
    hasPassedToxicologyAntidopingExam: true,
    hasPassedCtpatBackgroundSecurityCheck: true,
    companyId: selectedCompanyId,
  });

  const [releaseForm, setReleaseForm] = useState<ReleaseEmployeeToRouteRequest>({
    employeeTrainingProfileId: 0,
    authorizingSupervisorUserId: '',
    finalReleaseNotes: '',
  });

  const [evidenceForm, setEvidenceForm] = useState<CreateCourseAttachmentEvidenceRequest>({
    trainingCourseId: 0,
    employeeId: null,
    employeeName: '',
    documentTitle: '',
    fileName: '',
    fileSizeBytes: 245000,
    contentType: '',
    storageFilePath: '',
    evidenceType: 'ConstanciaDc3Firmada',
    uploadedByUserId: '',
    companyId: selectedCompanyId,
  });

  useEffect(() => {
    setCourseForm(prev => ({ ...prev, companyId: selectedCompanyId }));
    setSessionForm(prev => ({ ...prev, companyId: selectedCompanyId }));
    setEnrollForm(prev => ({ ...prev, companyId: selectedCompanyId }));
    setDc3Form(prev => ({ ...prev, companyId: selectedCompanyId }));
    setEscuelitaForm(prev => ({ ...prev, companyId: selectedCompanyId }));
    setEvidenceForm(prev => ({ ...prev, companyId: selectedCompanyId }));
  }, [selectedCompanyId]);

  const handleCreateCourse = useCallback(async (e: FormEvent) => {
    e.preventDefault();
    try {
      await api.createTrainingCourse({ ...courseForm, companyId: selectedCompanyId });
      setStatusMessage({ type: 'success', text: 'Curso programado exitosamente.' });
      setShowCourseModal(false);
      await loadData();
    } catch (err: any) {
      setStatusMessage({ type: 'error', text: err.message || 'Error al crear curso.' });
    }
  }, [courseForm, selectedCompanyId, loadData, setStatusMessage]);

  const handleCreateSession = useCallback(async (e: FormEvent) => {
    e.preventDefault();
    if (!selectedCourse) return;
    try {
      await api.addCourseSession({
        ...sessionForm,
        trainingCourseId: selectedCourse.id,
        companyId: selectedCompanyId,
      });
      setStatusMessage({ type: 'success', text: 'Módulo/Sesión agregada exitosamente.' });
      setShowSessionModal(false);
      const sessions = await api.getCourseSessions(selectedCourse.id, selectedCompanyId);
      setCourseSessions(sessions);
    } catch (err: any) {
      setStatusMessage({ type: 'error', text: err.message || 'Error al agregar sesión.' });
    }
  }, [selectedCourse, sessionForm, selectedCompanyId, setCourseSessions, setStatusMessage]);

  const handleEnroll = useCallback(async (e: FormEvent) => {
    e.preventDefault();
    if (!selectedCourse) return;
    try {
      await api.enrollEmployee({
        ...enrollForm,
        trainingCourseId: selectedCourse.id,
        companyId: selectedCompanyId,
      });
      setStatusMessage({ type: 'success', text: 'Participante inscrito exitosamente.' });
      setShowEnrollModal(false);
      const enrolls = await api.getCourseEnrollments(selectedCourse.id, selectedCompanyId);
      setEnrollments(enrolls);
      await loadData();
    } catch (err: any) {
      setStatusMessage({ type: 'error', text: err.message || 'Error al inscribir participante.' });
    }
  }, [selectedCourse, enrollForm, selectedCompanyId, setEnrollments, loadData, setStatusMessage]);

  const handleEvaluate = useCallback(async (e: FormEvent) => {
    e.preventDefault();
    if (!selectedEnrollmentForEval) return;
    try {
      const res = await api.recordCourseAttendanceAndScore(
        { ...evalForm, enrollmentId: selectedEnrollmentForEval.id },
        selectedCompanyId
      );
      setStatusMessage({
        type: 'success',
        text: `Evaluación registrada. Estatus: ${res.status}. ${res.hasPassedCourse ? '¡ACREDITADO!' : 'NO ACREDITADO'}.`,
      });
      setShowEvaluateModal(false);
      if (selectedCourse) {
        const enrolls = await api.getCourseEnrollments(selectedCourse.id, selectedCompanyId);
        setEnrollments(enrolls);
      }
      await loadData();
    } catch (err: any) {
      setStatusMessage({ type: 'error', text: err.message || 'Error al registrar evaluación.' });
    }
  }, [selectedEnrollmentForEval, evalForm, selectedCompanyId, selectedCourse, setEnrollments, loadData, setStatusMessage]);

  const handleIssueDc3 = useCallback(async (e: FormEvent) => {
    e.preventDefault();
    try {
      const cert = await api.issueDc3Certificate({ ...dc3Form, companyId: selectedCompanyId });
      setStatusMessage({
        type: 'success',
        text: `Constancia DC-3 emitida con folio: ${cert.certificateFolio}. QR Hash generado.`,
      });
      setShowDc3Modal(false);
      await loadData();
    } catch (err: any) {
      setStatusMessage({ type: 'error', text: err.message || 'Error al emitir constancia DC-3.' });
    }
  }, [dc3Form, selectedCompanyId, loadData, setStatusMessage]);

  const handleCreateProfile = useCallback(async (e: FormEvent) => {
    e.preventDefault();
    try {
      await api.saveTrainingProfile({ ...escuelitaForm, companyId: selectedCompanyId });
      setStatusMessage({ type: 'success', text: 'Expediente de formación de aprendiz creado exitosamente.' });
      setShowEscuelitaModal(false);
      await loadData();
    } catch (err: any) {
      setStatusMessage({ type: 'error', text: err.message || 'Error al crear expediente.' });
    }
  }, [escuelitaForm, selectedCompanyId, loadData, setStatusMessage]);

  const handleReleaseToRoute = useCallback(async (e: FormEvent) => {
    e.preventDefault();
    if (!selectedProfileForRelease) return;
    try {
      await api.releaseEmployeeToRoute(
        { ...releaseForm, employeeTrainingProfileId: selectedProfileForRelease.id },
        selectedCompanyId
      );
      setStatusMessage({
        type: 'success',
        text: `¡Operador liberado a ruta autónoma exitosamente! Expediente actualizado.`,
      });
      setShowReleaseModal(false);
      await loadData();
    } catch (err: any) {
      setStatusMessage({ type: 'error', text: err.message || 'Error al autorizar liberación a ruta.' });
    }
  }, [selectedProfileForRelease, releaseForm, selectedCompanyId, loadData, setStatusMessage]);

  const handleAddEvidence = useCallback(async (e: FormEvent) => {
    e.preventDefault();
    if (!selectedCourse) return;
    try {
      await api.addCourseAttachment({
        ...evidenceForm,
        trainingCourseId: selectedCourse.id,
        companyId: selectedCompanyId,
      });
      setStatusMessage({ type: 'success', text: 'Evidencia documental adjuntada exitosamente.' });
      setShowEvidenceModal(false);
      const evs = await api.getCourseAttachments(undefined, selectedCompanyId);
      setEvidences(evs);
    } catch (err: any) {
      setStatusMessage({ type: 'error', text: err.message || 'Error al adjuntar evidencia.' });
    }
  }, [selectedCourse, evidenceForm, selectedCompanyId, setEvidences, setStatusMessage]);

  return {
    user,
    showCourseModal,
    setShowCourseModal,
    showSessionModal,
    setShowSessionModal,
    showEnrollModal,
    setShowEnrollModal,
    showEvaluateModal,
    setShowEvaluateModal,
    selectedEnrollmentForEval,
    setSelectedEnrollmentForEval,
    showDc3Modal,
    setShowDc3Modal,
    showEscuelitaModal,
    setShowEscuelitaModal,
    showReleaseModal,
    setShowReleaseModal,
    selectedProfileForRelease,
    setSelectedProfileForRelease,
    showEvidenceModal,
    setShowEvidenceModal,
    courseForm,
    setCourseForm,
    sessionForm,
    setSessionForm,
    enrollForm,
    setEnrollForm,
    evalForm,
    setEvalForm,
    dc3Form,
    setDc3Form,
    escuelitaForm,
    setEscuelitaForm,
    releaseForm,
    setReleaseForm,
    evidenceForm,
    setEvidenceForm,
    handleCreateCourse,
    handleCreateSession,
    handleEnroll,
    handleEvaluate,
    handleIssueDc3,
    handleCreateProfile,
    handleReleaseToRoute,
    handleAddEvidence,
  };
}
