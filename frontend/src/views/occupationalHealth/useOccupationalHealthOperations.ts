import React, { useState, useEffect, useCallback } from 'react';
import { api, getActiveCompanyId, setActiveCompanyId } from '../../api/client';
import { useAuth } from '../../contexts/AuthContext';
import type {
  DriverMedicalExamDto,
  CreateDriverMedicalExamDto,
  AddMedicalExamCriterionDto,
  DrugAlcoholTestRecordDto,
  CreateDrugAlcoholTestDto,
  OccupationalDisabilityRecordDto,
  CreateOccupationalDisabilityDto,
  AuthorizeDisabilityDto,
  DriverFatigueAssessmentNOM087Dto,
  CreateFatigueAssessmentDto,
  OccupationalConsultationPrescriptionDto,
  CreateConsultationPrescriptionDto,
  OccupationalHealthSummaryDto,
  MedicalFitnessStatus,
  DrugTestResultStatus,
  DisabilityStatus,
  Nom087FatigueStatus,
} from '../../types/modular-engine';
import type { OccupationalHealthTab } from './types';

export function useOccupationalHealthOperations(propCompanyId?: number) {
  const { user, availableCompanies, switchCompany } = useAuth();
  const [companyId, setCompanyId] = useState<number>(propCompanyId ?? getActiveCompanyId());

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

  const [activeTab, setActiveTab] = useState<OccupationalHealthTab>('exams');
  const [loading, setLoading] = useState<boolean>(true);
  const [error, setError] = useState<string | null>(null);
  const [successMessage, setSuccessMessage] = useState<string | null>(null);
  const [summary, setSummary] = useState<OccupationalHealthSummaryDto | null>(null);

  const [exams, setExams] = useState<DriverMedicalExamDto[]>([]);
  const [examFilter, setExamFilter] = useState<string>('');
  const [examStatusFilter, setExamStatusFilter] = useState<string>('TODOS');
  const [selectedExam, setSelectedExam] = useState<DriverMedicalExamDto | null>(null);
  const [showExamModal, setShowExamModal] = useState<boolean>(false);
  const [showCriterionModal, setShowCriterionModal] = useState<boolean>(false);

  const [drugTests, setDrugTests] = useState<DrugAlcoholTestRecordDto[]>([]);
  const [drugFilter, setDrugFilter] = useState<string>('');
  const [drugStatusFilter, setDrugStatusFilter] = useState<string>('TODOS');
  const [showDrugModal, setShowDrugModal] = useState<boolean>(false);

  const [disabilities, setDisabilities] = useState<OccupationalDisabilityRecordDto[]>([]);
  const [disabilityFilter, setDisabilityFilter] = useState<string>('');
  const [disabilityStatusFilter, setDisabilityStatusFilter] = useState<string>('TODOS');
  const [selectedDisability, setSelectedDisability] =
    useState<OccupationalDisabilityRecordDto | null>(null);
  const [showDisabilityModal, setShowDisabilityModal] = useState<boolean>(false);
  const [showAuthModal, setShowAuthModal] = useState<boolean>(false);

  const [fatigueList, setFatigueList] = useState<DriverFatigueAssessmentNOM087Dto[]>([]);
  const [fatigueFilter, setFatigueFilter] = useState<string>('');
  const [fatigueStatusFilter, setFatigueStatusFilter] = useState<string>('TODOS');
  const [showFatigueModal, setShowFatigueModal] = useState<boolean>(false);

  const [prescriptions, setPrescriptions] = useState<OccupationalConsultationPrescriptionDto[]>([]);
  const [prescriptionFilter, setPrescriptionFilter] = useState<string>('');
  const [showPrescriptionModal, setShowPrescriptionModal] = useState<boolean>(false);

  const [examForm, setExamForm] = useState<CreateDriverMedicalExamDto>({
    companyId, employeeId: 0, employeeFullName: '', employeeRfc: '', employeeCurp: '',
    age: 0, gender: 'MASCULINO', examType: 'AnnualPeriodicSct',
    examDateUtc: new Date().toISOString(), systolicBloodPressure: 0, diastolicBloodPressure: 0,
    heartRateBpm: 0, fastingGlucoseMgDl: 0, weightKg: 0, heightCm: 0,
    visualAcuityRightEye: '', visualAcuityLeftEye: '', correctiveLensesRequired: false,
    epworthSleepinessScore: 0, examiningPhysicianName: '', physicianProfessionalLicense: '', clinicalObservations: '',
  });

  const [criterionForm, setCriterionForm] = useState<AddMedicalExamCriterionDto>({
    categoryName: '', criterionName: '', isNormal: true, findingNotes: '', requiresFollowUp: false,
  });

  const [drugForm, setDrugForm] = useState<CreateDrugAlcoholTestDto>({
    companyId, employeeId: 0, employeeFullName: '', reason: 'RandomPeriodic',
    testType: 'DrugUrinePanel5Sct', testDateUtc: new Date().toISOString(),
    breathAlcoholLevel: 0.0, substancesDetectedSummary: '', resultStatus: 'NegativeClean',
    certifiedLaboratoryName: '', chainOfCustodyFolio: '', medicalReviewOfficerName: '',
    administrativeAction: 'ClearedForDispatch', isClearinghouseReported: false,
  });

  const [disabilityForm, setDisabilityForm] = useState<CreateOccupationalDisabilityDto>({
    companyId, imssFolio: '', employeeId: 0, employeeFullName: '',
    disabilityType: 'WorkAccidentST7', startDate: new Date().toISOString().split('T')[0],
    endDate: new Date(Date.now() + 7 * 86400000).toISOString().split('T')[0],
    authorizedDays: 0, medicalDiagnosisCie10: '', treatingDoctorName: '',
    imssClinicNumber: '', hasAccidentInvestigationReport: true, subsidyPercentage: 0, clinicalEvidenceUrl: '',
  });

  const [authForm, setAuthForm] = useState<AuthorizeDisabilityDto>({
    authorizedByHrUser: '', approve: true, rejectionNotes: '',
  });

  const [fatigueForm, setFatigueForm] = useState<CreateFatigueAssessmentDto>({
    companyId, employeeId: 0, employeeFullName: '', vehicleEconomicNumber: '',
    consecutiveRestHours: 0, accumulatedDrivingHoursLast24: 0, breathAlcoholReading: 0.0,
    systolicBp: 0, diastolicBp: 0, fatigueScore: 0, inspectorOrDoctorName: '',
  });

  const [prescriptionForm, setPrescriptionForm] = useState<CreateConsultationPrescriptionDto>({
    companyId, employeeId: 0, employeeFullName: '', chiefComplaint: '',
    diagnosisCie10: '', prescribedMedications: '', isSedativeDrowsinessRisk: false,
    restDaysGiven: 0, treatingDoctorName: '', doctorLicenseNumber: '',
  });

  const loadData = useCallback(async () => {
    setLoading(true);
    setError(null);
    try {
      const sum = await api.getOccupationalHealthSummary(companyId);
      setSummary(sum);

      if (activeTab === 'exams') {
        const statusParam =
          examStatusFilter === 'TODOS' ? undefined : (examStatusFilter as MedicalFitnessStatus);
        setExams(
          await api.getDriverMedicalExams({
            companyId,
            filter: examFilter || undefined,
            status: statusParam,
          })
        );
      } else if (activeTab === 'drugs') {
        const statusParam =
          drugStatusFilter === 'TODOS' ? undefined : (drugStatusFilter as DrugTestResultStatus);
        setDrugTests(
          await api.getDrugAlcoholTests({
            companyId,
            filter: drugFilter || undefined,
            status: statusParam,
          })
        );
      } else if (activeTab === 'disabilities') {
        const statusParam =
          disabilityStatusFilter === 'TODOS'
            ? undefined
            : (disabilityStatusFilter as DisabilityStatus);
        setDisabilities(
          await api.getOccupationalDisabilities({
            companyId,
            filter: disabilityFilter || undefined,
            status: statusParam,
          })
        );
      } else if (activeTab === 'fatigue') {
        const statusParam =
          fatigueStatusFilter === 'TODOS' ? undefined : (fatigueStatusFilter as Nom087FatigueStatus);
        setFatigueList(
          await api.getFatigueAssessments({
            companyId,
            filter: fatigueFilter || undefined,
            status: statusParam,
          })
        );
      } else if (activeTab === 'prescriptions') {
        setPrescriptions(
          await api.getOccupationalPrescriptions({
            companyId,
            filter: prescriptionFilter || undefined,
          })
        );
      }
    } catch (err: unknown) {
      setError(err instanceof Error ? err.message : 'Error al cargar datos de medicina laboral');
    } finally {
      setLoading(false);
    }
  }, [
    companyId,
    activeTab,
    examFilter,
    examStatusFilter,
    drugFilter,
    drugStatusFilter,
    disabilityFilter,
    disabilityStatusFilter,
    fatigueFilter,
    fatigueStatusFilter,
    prescriptionFilter,
  ]);

  useEffect(() => {
    loadData();
    setExamForm((prev) => ({ ...prev, companyId }));
    setDrugForm((prev) => ({ ...prev, companyId }));
    setDisabilityForm((prev) => ({ ...prev, companyId }));
    setFatigueForm((prev) => ({ ...prev, companyId }));
    setPrescriptionForm((prev) => ({ ...prev, companyId }));
  }, [loadData, companyId]);

  const handleCreateExam = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      await api.createDriverMedicalExam({ ...examForm, companyId });
      setShowExamModal(false);
      setSuccessMessage('Examen médico psicofísico dictaminado y guardado exitosamente.');
      loadData();
    } catch (err: unknown) {
      setError(err instanceof Error ? err.message : 'Error al guardar el examen');
    }
  };

  const handleAddCriterion = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!selectedExam) return;
    try {
      await api.addMedicalExamCriterion(selectedExam.id, criterionForm);
      setShowCriterionModal(false);
      setSuccessMessage('Criterio clínico agregado al expediente médico.');
      loadData();
    } catch (err: unknown) {
      setError(err instanceof Error ? err.message : 'Error al agregar criterio');
    }
  };

  const handleCreateDrugTest = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      await api.createDrugAlcoholTest({ ...drugForm, companyId });
      setShowDrugModal(false);
      setSuccessMessage('Prueba toxicológica registrada y auditada con cadena de custodia.');
      loadData();
    } catch (err: unknown) {
      setError(err instanceof Error ? err.message : 'Error al guardar prueba antidoping');
    }
  };

  const handleCreateDisability = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      await api.createOccupationalDisability({ ...disabilityForm, companyId });
      setShowDisabilityModal(false);
      setSuccessMessage('Registro de incapacidad IMSS generado para validación de RH.');
      loadData();
    } catch (err: unknown) {
      setError(err instanceof Error ? err.message : 'Error al crear incapacidad');
    }
  };

  const handleAuthorizeDisability = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!selectedDisability) return;
    try {
      await api.authorizeOccupationalDisability(selectedDisability.id, authForm);
      setShowAuthModal(false);
      setSuccessMessage('Resolución de incapacidad emitida exitosamente por Recursos Humanos.');
      loadData();
    } catch (err: unknown) {
      setError(err instanceof Error ? err.message : 'Error al autorizar incapacidad');
    }
  };

  const handleCreateFatigue = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      await api.createFatigueAssessment({ ...fatigueForm, companyId });
      setShowFatigueModal(false);
      setSuccessMessage('Evaluación de fatiga Horas de Servicio completada y dictaminada.');
      loadData();
    } catch (err: unknown) {
      setError(err instanceof Error ? err.message : 'Error al evaluar fatiga');
    }
  };

  const handleCreatePrescription = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      await api.createOccupationalPrescription({ ...prescriptionForm, companyId });
      setShowPrescriptionModal(false);
      setSuccessMessage('Consulta médica y prescripción no sedante registradas.');
      loadData();
    } catch (err: unknown) {
      setError(err instanceof Error ? err.message : 'Error al crear receta');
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
    error,
    setError,
    successMessage,
    setSuccessMessage,
    summary,
    loadData,
    exams,
    examFilter,
    setExamFilter,
    examStatusFilter,
    setExamStatusFilter,
    selectedExam,
    setSelectedExam,
    showExamModal,
    setShowExamModal,
    showCriterionModal,
    setShowCriterionModal,
    drugTests,
    drugFilter,
    setDrugFilter,
    drugStatusFilter,
    setDrugStatusFilter,
    showDrugModal,
    setShowDrugModal,
    disabilities,
    disabilityFilter,
    setDisabilityFilter,
    disabilityStatusFilter,
    setDisabilityStatusFilter,
    selectedDisability,
    setSelectedDisability,
    showDisabilityModal,
    setShowDisabilityModal,
    showAuthModal,
    setShowAuthModal,
    fatigueList,
    fatigueFilter,
    setFatigueFilter,
    fatigueStatusFilter,
    setFatigueStatusFilter,
    showFatigueModal,
    setShowFatigueModal,
    prescriptions,
    prescriptionFilter,
    setPrescriptionFilter,
    showPrescriptionModal,
    setShowPrescriptionModal,
    examForm,
    setExamForm,
    criterionForm,
    setCriterionForm,
    drugForm,
    setDrugForm,
    disabilityForm,
    setDisabilityForm,
    authForm,
    setAuthForm,
    fatigueForm,
    setFatigueForm,
    prescriptionForm,
    setPrescriptionForm,
    handleCreateExam,
    handleAddCriterion,
    handleCreateDrugTest,
    handleCreateDisability,
    handleAuthorizeDisability,
    handleCreateFatigue,
    handleCreatePrescription,
  };
}
