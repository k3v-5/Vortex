import React, { useState, useEffect, useCallback } from 'react';
import { api, getActiveCompanyId, setActiveCompanyId } from '../../api/client';
import { useAuth } from '../../contexts/AuthContext';
import {
  WorkerClinicalHistoryDto,
  CreateWorkerClinicalHistoryPayload,
  WorkerMedicalPrescriptionDto,
  CreateWorkerPrescriptionPayload,
  WorkerTrainingCourseDto,
  CreateWorkforceTrainingCoursePayload,
  EnrollWorkerInCoursePayload,
  GradeCourseEnrollmentPayload,
  WorkerStaffingRequisitionDto,
  CreateStaffingRequisitionPayload,
  WorkerStaffingAssignmentDto,
  AssignWorkerToAreaPayload,
  WorkerIncidentAgreementDto,
  RegisterIncidentAgreementPayload,
  HealthAndQualityKpiSummaryDto,
} from '../../types/modular-engine';
import { OccupationalHealthTabId } from './types';

export function useOccupationalHealthOperations(propCompanyId?: number) {
  const { user, availableCompanies, switchCompany } = useAuth();
  const [companyId, setCompanyId] = useState<number>(propCompanyId || getActiveCompanyId() || 1);

  const isPlatformOwner = Boolean(
    user?.isSuperAdmin ||
      user?.roles?.some(
        (r: string) => r === 'SUPER_ADMIN' || r === 'PLATFORM_OWNER' || r === 'GLOBAL_ADMIN'
      )
  );

  const handleCompanyChange = (newCompanyId: number) => {
    setCompanyId(newCompanyId);
    setActiveCompanyId(newCompanyId);
    switchCompany(newCompanyId);
  };

  useEffect(() => {
    if (propCompanyId && propCompanyId !== companyId) {
      setCompanyId(propCompanyId);
    }
  }, [propCompanyId, companyId]);

  useEffect(() => {
    setActiveCompanyId(companyId);
  }, [companyId]);

  const [activeTab, setActiveTab] = useState<OccupationalHealthTabId>('clinical');
  const [loading, setLoading] = useState<boolean>(true);
  const [kpis, setKpis] = useState<HealthAndQualityKpiSummaryDto | null>(null);

  const [evaluations, setEvaluations] = useState<WorkerClinicalHistoryDto[]>([]);
  const [selectedEvaluation, setSelectedEvaluation] = useState<WorkerClinicalHistoryDto | null>(null);
  const [showNewEvaluationModal, setShowNewEvaluationModal] = useState<boolean>(false);
  const [evalFilterAptitude, setEvalFilterAptitude] = useState<string>('ALL');

  const [evalForm, setEvalForm] = useState<CreateWorkerClinicalHistoryPayload>({
    companyId, workerId: 0, workerEmployeeNumber: '', workerFullName: '', workerJobRole: '',
    evaluationDate: new Date().toISOString().split('T')[0], workerAge: 0, gender: 'M',
    bloodType: 'O+', responsibleDoctor: '', medicalLicenseNumber: '', systolicPressure: 0,
    diastolicPressure: 0, heartRateBpm: 0, glucoseMgDl: 0, weightKg: 0, heightCm: 0,
    visualAcuityLeftEye: 1.0, visualAcuityRightEye: 1.0, toxicologyResult: 1,
    toxicologySubstancesTested: '', requiresCorrectiveLenses: false, clinicalDiagnosis: '', medicalObservations: '',
  });

  const [prescriptions, setPrescriptions] = useState<WorkerMedicalPrescriptionDto[]>([]);
  const [showNewPrescriptionModal, setShowNewPrescriptionModal] = useState<boolean>(false);
  const [prescriptionForm, setPrescriptionForm] = useState<CreateWorkerPrescriptionPayload>({
    clinicalHistoryId: 0, medicationName: '', dosageAndFrequency: '',
    treatmentDurationDays: 5, instructions: '', contraindicatedForDriving: false,
  });

  const [courses, setCourses] = useState<WorkerTrainingCourseDto[]>([]);
  const [selectedCourse, setSelectedCourse] = useState<WorkerTrainingCourseDto | null>(null);
  const [showNewCourseModal, setShowNewCourseModal] = useState<boolean>(false);
  const [courseForm, setCourseForm] = useState<CreateWorkforceTrainingCoursePayload>({
    companyId, courseCode: '', courseName: '', description: '', instructorName: '',
    modality: 1, durationHours: 16, minimumPassingGrade: 0, targetDepartment: '',
    scheduledStartDate: new Date().toISOString().split('T')[0],
    scheduledEndDate: new Date(Date.now() + 3 * 86400000).toISOString().split('T')[0],
    trainingVenueLocation: '', stpsFormDc3Required: 'SI',
  });

  const [showEnrollModal, setShowEnrollModal] = useState<boolean>(false);
  const [enrollForm, setEnrollForm] = useState<EnrollWorkerInCoursePayload>({
    courseId: 0, workerId: 0, workerEmployeeNumber: '', workerFullName: '', workerJobRole: '',
  });

  const [showGradeModal, setShowGradeModal] = useState<boolean>(false);
  const [gradeForm, setGradeForm] = useState<GradeCourseEnrollmentPayload>({
    enrollmentId: 0, finalGrade: 85, attendancePercentage: 0, instructorComments: '',
  });

  const [requisitions, setRequisitions] = useState<WorkerStaffingRequisitionDto[]>([]);
  const [assignments, setAssignments] = useState<WorkerStaffingAssignmentDto[]>([]);
  const [showNewRequisitionModal, setShowNewRequisitionModal] = useState<boolean>(false);
  const [showNewAssignmentModal, setShowNewAssignmentModal] = useState<boolean>(false);
  const [requisitionForm, setRequisitionForm] = useState<CreateStaffingRequisitionPayload>({
    companyId, jobPositionTitle: '', requestingDepartment: '', vacanciesCount: 0,
    justificationReason: '', proposedSalaryRangeMin: 0, proposedSalaryRangeMax: 0,
  });
  const [assignmentForm, setAssignmentForm] = useState<AssignWorkerToAreaPayload>({
    companyId, workerId: 0, workerEmployeeNumber: '', workerFullName: '',
    assignmentAreaType: '', assignmentSpecificLocation: '',
    effectiveStartDate: new Date().toISOString().split('T')[0], supervisorWorkerName: '', remarks: '',
  });

  const [agreements, setAgreements] = useState<WorkerIncidentAgreementDto[]>([]);
  const [showNewAgreementModal, setShowNewAgreementModal] = useState<boolean>(false);
  const [agreementForm, setAgreementForm] = useState<RegisterIncidentAgreementPayload>({
    companyId, workerId: 0, workerEmployeeNumber: '', workerFullName: '',
    incidentDate: new Date().toISOString().split('T')[0], incidentCategory: '',
    descriptionOfFacts: '', settlementTerms: '', humanResourcesRepresentative: '', unionRepresentative: '',
  });

  const [actionMessage, setActionMessage] = useState<{
    text: string;
    type: 'success' | 'error';
  } | null>(null);

  const showNotification = (text: string, type: 'success' | 'error' = 'success') => {
    setActionMessage({ text, type });
    setTimeout(() => setActionMessage(null), 5000);
  };

  const loadPrescriptions = useCallback(async (evaluationId: number) => {
    try {
      const list = await api.healthAndQuality.getPrescriptionsByHistoryId(evaluationId);
      setPrescriptions(list);
    } catch {
      setPrescriptions([]);
    }
  }, []);

  const loadData = useCallback(async () => {
    setLoading(true);
    try {
      const [kpiRes, evalRes, courseRes, reqRes, assignRes, agreeRes] = await Promise.all([
        api.healthAndQuality.getKpiSummary(companyId),
        api.healthAndQuality.getEvaluations({ companyId, pageSize: 50 }),
        api.healthAndQuality.getCourses({ companyId, pageSize: 50 }),
        api.healthAndQuality.getRequisitions({ companyId, pageSize: 50 }),
        api.healthAndQuality.getAssignments({ companyId, pageSize: 50 }),
        api.healthAndQuality.getAgreements({ companyId, pageSize: 50 }),
      ]);

      setKpis(kpiRes);
      setEvaluations(evalRes.items);
      setCourses(courseRes.items);
      setRequisitions(reqRes.items);
      setAssignments(assignRes.items);
      setAgreements(agreeRes.items);

      if (evalRes.items.length > 0 && !selectedEvaluation) {
        setSelectedEvaluation(evalRes.items[0]);
        loadPrescriptions(evalRes.items[0].id);
      }
    } catch (err: unknown) {
      showNotification(
        err instanceof Error ? err.message : 'Error cargando datos de salud y calidad',
        'error'
      );
    } finally {
      setLoading(false);
    }
  }, [companyId, selectedEvaluation, loadPrescriptions]);

  useEffect(() => {
    loadData();
  }, [companyId, loadData]);

  const handleCreateEvaluation = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      const created = await api.healthAndQuality.registerEvaluation(evalForm, companyId);
      showNotification(`Evaluación registrada con éxito para ${created.workerFullName}`);
      setShowNewEvaluationModal(false);
      loadData();
    } catch (err: unknown) {
      showNotification(
        err instanceof Error ? err.message : 'Error al registrar evaluación médica',
        'error'
      );
    }
  };

  const handleCreatePrescription = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!prescriptionForm.clinicalHistoryId && selectedEvaluation) {
      prescriptionForm.clinicalHistoryId = selectedEvaluation.id;
    }
    try {
      const created = await api.healthAndQuality.issuePrescription(prescriptionForm, companyId);
      showNotification(`Receta médica ${created.prescriptionFolio} emitida`);
      setShowNewPrescriptionModal(false);
      if (selectedEvaluation) {
        loadPrescriptions(selectedEvaluation.id);
      }
    } catch (err: unknown) {
      showNotification(
        err instanceof Error ? err.message : 'Error al emitir receta médica',
        'error'
      );
    }
  };

  const handleCreateCourse = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      const created = await api.healthAndQuality.createCourse(courseForm, companyId);
      showNotification(`Curso "${created.courseName}" programado exitosamente`);
      setShowNewCourseModal(false);
      loadData();
    } catch (err: unknown) {
      showNotification(
        err instanceof Error ? err.message : 'Error al programar curso de capacitación',
        'error'
      );
    }
  };

  const handleEnrollWorker = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      const enrolled = await api.healthAndQuality.enrollWorker(enrollForm, companyId);
      showNotification(`Colaborador ${enrolled.workerFullName} inscrito satisfactoriamente`);
      setShowEnrollModal(false);
      loadData();
    } catch (err: unknown) {
      showNotification(
        err instanceof Error ? err.message : 'Error al inscribir colaborador',
        'error'
      );
    }
  };

  const handleGradeEnrollment = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      const graded = await api.healthAndQuality.gradeEnrollment(gradeForm, companyId);
      showNotification(
        `Evaluación asentada. Estatus: ${
          graded.enrollmentStatus === 3 ? 'Aprobado (DC-3 Generada)' : 'No Aprobado'
        }`
      );
      setShowGradeModal(false);
      loadData();
    } catch (err: unknown) {
      showNotification(err instanceof Error ? err.message : 'Error al calificar curso', 'error');
    }
  };

  const handleCreateRequisition = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      const created = await api.healthAndQuality.createRequisition(requisitionForm, companyId);
      showNotification(`Requisición ${created.requisitionFolio} registrada`);
      setShowNewRequisitionModal(false);
      loadData();
    } catch (err: unknown) {
      showNotification(
        err instanceof Error ? err.message : 'Error al registrar requisición',
        'error'
      );
    }
  };

  const handleAssignWorker = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      const created = await api.healthAndQuality.assignWorker(assignmentForm, companyId);
      showNotification(`Colaborador asignado al área ${created.assignmentAreaType}`);
      setShowNewAssignmentModal(false);
      loadData();
    } catch (err: unknown) {
      showNotification(
        err instanceof Error ? err.message : 'Error al asignar colaborador',
        'error'
      );
    }
  };

  const handleRegisterAgreement = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      const created = await api.healthAndQuality.registerAgreement(agreementForm, companyId);
      showNotification(`Acta administrativa ${created.agreementFolio} registrada y formalizada`);
      setShowNewAgreementModal(false);
      loadData();
    } catch (err: unknown) {
      showNotification(
        err instanceof Error ? err.message : 'Error al registrar acta de acuerdo',
        'error'
      );
    }
  };

  return {
    companyId,
    availableCompanies,
    isPlatformOwner,
    handleCompanyChange,
    activeTab,
    setActiveTab,
    loading,
    loadData,
    kpis,
    evaluations,
    selectedEvaluation,
    setSelectedEvaluation,
    showNewEvaluationModal,
    setShowNewEvaluationModal,
    evalFilterAptitude,
    setEvalFilterAptitude,
    evalForm,
    setEvalForm,
    prescriptions,
    loadPrescriptions,
    showNewPrescriptionModal,
    setShowNewPrescriptionModal,
    prescriptionForm,
    setPrescriptionForm,
    courses,
    selectedCourse,
    setSelectedCourse,
    showNewCourseModal,
    setShowNewCourseModal,
    courseForm,
    setCourseForm,
    showEnrollModal,
    setShowEnrollModal,
    enrollForm,
    setEnrollForm,
    showGradeModal,
    setShowGradeModal,
    gradeForm,
    setGradeForm,
    requisitions,
    assignments,
    showNewRequisitionModal,
    setShowNewRequisitionModal,
    showNewAssignmentModal,
    setShowNewAssignmentModal,
    requisitionForm,
    setRequisitionForm,
    assignmentForm,
    setAssignmentForm,
    agreements,
    showNewAgreementModal,
    setShowNewAgreementModal,
    agreementForm,
    setAgreementForm,
    actionMessage,
    handleCreateEvaluation,
    handleCreatePrescription,
    handleCreateCourse,
    handleEnrollWorker,
    handleGradeEnrollment,
    handleCreateRequisition,
    handleAssignWorker,
    handleRegisterAgreement,
  };
}
