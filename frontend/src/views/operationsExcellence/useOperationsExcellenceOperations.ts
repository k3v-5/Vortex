import { useState, useEffect, useCallback, useMemo } from 'react';
import { api, getActiveCompanyId, setActiveCompanyId } from '../../api/client';
import { useAuth } from '../../contexts/AuthContext';
import type { OperationsExcellenceKpiSummaryDto } from '../../types/modular-engine';
import {
  INITIAL_INCIDENT_FORM,
  INITIAL_CHECKLIST_FORM,
  INITIAL_EVIDENCE_FORM,
  INITIAL_SAVINGS_FORM,
  INITIAL_ADVANCE_FORM,
  INITIAL_SUPPLEMENT_FORM,
  INITIAL_HELP_FORM,
} from './operationsExcellenceInitialForms';

export function useOperationsExcellenceOperations(propCompanyId?: number) {
  const { user, availableCompanies, switchCompany } = useAuth();
  const [companyId, setCompanyId] = useState<number>(propCompanyId || getActiveCompanyId() || 1);

  const isPlatformOwner = Boolean(
    user?.isSuperAdmin ||
      user?.roles?.some((r: string) => r === 'SUPER_ADMIN' || r === 'PLATFORM_OWNER' || r === 'GLOBAL_ADMIN')
  );

  useEffect(() => {
    if (propCompanyId) {
      setCompanyId(propCompanyId);
    }
  }, [propCompanyId]);

  const handleCompanyChange = (newCompanyId: number) => {
    setCompanyId(newCompanyId);
    setActiveCompanyId(newCompanyId);
    void switchCompany(newCompanyId);
  };

  const companyOptions = useMemo(
    () =>
      availableCompanies.map((c) => ({
        value: String(c.id),
        label: c.name,
      })),
    [availableCompanies]
  );

  const [activeTab, setActiveTab] = useState<string>('incidencias_operativas');
  const [kpis, setKpis] = useState<OperationsExcellenceKpiSummaryDto | null>(null);
  const [isLoading, setIsLoading] = useState<boolean>(false);
  const [isSubmitting, setIsSubmitting] = useState<boolean>(false);
  const [error, setError] = useState<string | null>(null);
  const [modalError, setModalError] = useState<string | null>(null);
  const clearModalError = () => setModalError(null);

  const [isNewIncidentModalOpen, setIsNewIncidentModalOpenState] = useState<boolean>(false);
  const [isNewChecklistModalOpen, setIsNewChecklistModalOpenState] = useState<boolean>(false);
  const [isNewEvidenceModalOpen, setIsNewEvidenceModalOpenState] = useState<boolean>(false);
  const [isNewSavingsModalOpen, setIsNewSavingsModalOpenState] = useState<boolean>(false);
  const [isNewAdvanceModalOpen, setIsNewAdvanceModalOpenState] = useState<boolean>(false);
  const [isNewSupplementModalOpen, setIsNewSupplementModalOpenState] = useState<boolean>(false);
  const [isNewHelpArticleModalOpen, setIsNewHelpArticleModalOpenState] = useState<boolean>(false);

  const setIsNewIncidentModalOpen = (open: boolean) => { setModalError(null); setIsNewIncidentModalOpenState(open); };
  const setIsNewChecklistModalOpen = (open: boolean) => { setModalError(null); setIsNewChecklistModalOpenState(open); };
  const setIsNewEvidenceModalOpen = (open: boolean) => { setModalError(null); setIsNewEvidenceModalOpenState(open); };
  const setIsNewSavingsModalOpen = (open: boolean) => { setModalError(null); setIsNewSavingsModalOpenState(open); };
  const setIsNewAdvanceModalOpen = (open: boolean) => { setModalError(null); setIsNewAdvanceModalOpenState(open); };
  const setIsNewSupplementModalOpen = (open: boolean) => { setModalError(null); setIsNewSupplementModalOpenState(open); };
  const setIsNewHelpArticleModalOpen = (open: boolean) => { setModalError(null); setIsNewHelpArticleModalOpenState(open); };

  const [incidentForm, setIncidentForm] = useState(INITIAL_INCIDENT_FORM);
  const [checklistForm, setChecklistForm] = useState(INITIAL_CHECKLIST_FORM);
  const [evidenceForm, setEvidenceForm] = useState(INITIAL_EVIDENCE_FORM);
  const [savingsForm, setSavingsForm] = useState(INITIAL_SAVINGS_FORM);
  const [advanceForm, setAdvanceForm] = useState(INITIAL_ADVANCE_FORM);
  const [supplementForm, setSupplementForm] = useState(INITIAL_SUPPLEMENT_FORM);
  const [helpForm, setHelpForm] = useState(INITIAL_HELP_FORM);

  const loadData = useCallback(async () => {
    setIsLoading(true);
    setError(null);
    try {
      const kpiData = await api.operationsCompliance.getKpiSummary();
      setKpis(kpiData);
    } catch (err) {
      setError(err instanceof Error ? err.message : 'Error al cargar métricas de excelencia operativa.');
    } finally {
      setIsLoading(false);
    }
  }, []);

  useEffect(() => {
    void loadData();
  }, [loadData, companyId]);

  const handleCreateIncident = async () => {
    setIsSubmitting(true);
    setModalError(null);
    try {
      await api.operationsCompliance.createIncident({
        incidentFolio: incidentForm.incidentFolio || `INC-${Date.now().toString().slice(-6)}`,
        incidentType: incidentForm.incidentType,
        severityLevel: incidentForm.severityLevel,
        description: incidentForm.description,
        immediateActionTaken: incidentForm.immediateActionTaken,
        tractorEconomicNumber: incidentForm.tractorEconomicNumber,
        trailerEconomicNumber: incidentForm.trailerEconomicNumber,
        operatorName: incidentForm.operatorName,
        locationCorridor: incidentForm.locationCorridor,
        estimatedDamageCostMxn: parseFloat(incidentForm.estimatedDamageCostMxn) || 0,
      });
      setIsNewIncidentModalOpenState(false);
      await loadData();
    } catch (err) {
      setModalError(err instanceof Error ? err.message : 'Error al registrar incidencia operativa.');
    } finally {
      setIsSubmitting(false);
    }
  };

  const handleCreateChecklist = async () => {
    setIsSubmitting(true);
    setModalError(null);
    try {
      await api.operationsCompliance.createChecklist({
        checklistFolio: checklistForm.checklistFolio || `CHK-${Date.now().toString().slice(-6)}`,
        inspectionType: checklistForm.inspectionType,
        tractorEconomicNumber: checklistForm.tractorEconomicNumber,
        inspectorName: checklistForm.inspectorName,
        currentOdometerKm: parseFloat(checklistForm.currentOdometerKm) || 0,
        allTiresApproved: checklistForm.allTiresApproved,
        brakesSystemApproved: checklistForm.brakesSystemApproved,
        lightsElectricalApproved: checklistForm.lightsElectricalApproved,
        documentationCompleteApproved: checklistForm.documentationCompleteApproved,
        criticalDefectsCount: parseInt(checklistForm.criticalDefectsCount, 10) || 0,
        overallAssessment: checklistForm.overallAssessment,
        observations: checklistForm.observations,
      });
      setIsNewChecklistModalOpenState(false);
      await loadData();
    } catch (err) {
      setModalError(err instanceof Error ? err.message : 'Error al registrar checklist de inspección.');
    } finally {
      setIsSubmitting(false);
    }
  };

  const handleUploadEvidence = async () => {
    setIsSubmitting(true);
    setModalError(null);
    try {
      await api.operationsCompliance.uploadEvidence({
        moduleName: evidenceForm.moduleName,
        associatedRecordFolio: evidenceForm.associatedRecordFolio,
        fileName: evidenceForm.fileName,
        fileExtension: evidenceForm.fileExtension,
        fileSizeBytes: parseInt(evidenceForm.fileSizeBytes, 10) || 0,
        mimeType: evidenceForm.mimeType,
        storageRelativePath: evidenceForm.storageRelativePath,
        sha256Hash: evidenceForm.sha256Hash,
        documentCategory: evidenceForm.documentCategory,
      });
      setIsNewEvidenceModalOpenState(false);
      await loadData();
    } catch (err) {
      setModalError(err instanceof Error ? err.message : 'Error al cargar evidencia digital.');
    } finally {
      setIsSubmitting(false);
    }
  };

  const handleEnrollSavings = async () => {
    setIsSubmitting(true);
    setModalError(null);
    try {
      await api.operationsCompliance.enrollSavingsFund({
        savingsPeriodYear: parseInt(savingsForm.savingsPeriodYear, 10) || 2026,
        employeeId: parseInt(savingsForm.employeeId, 10) || 0,
        employeeFullName: savingsForm.employeeFullName,
        employeeTaxIdRfc: savingsForm.employeeTaxIdRfc,
        biweeklyContributionAmountMxn: parseFloat(savingsForm.biweeklyContributionAmountMxn) || 0,
        companyMatchingPercentage: parseFloat(savingsForm.companyMatchingPercentage) || 0,
      });
      setIsNewSavingsModalOpenState(false);
      await loadData();
    } catch (err) {
      setModalError(err instanceof Error ? err.message : 'Error al inscribir empleado en caja de ahorro.');
    } finally {
      setIsSubmitting(false);
    }
  };

  const handleConsolidateAdvances = async () => {
    setIsSubmitting(true);
    setModalError(null);
    try {
      await api.operationsCompliance.consolidateTravelAdvances({
        consolidationFolio: advanceForm.consolidationFolio || `ADV-${Date.now().toString().slice(-6)}`,
        operatorId: parseInt(advanceForm.operatorId, 10) || 0,
        operatorFullName: advanceForm.operatorFullName,
        unifiedRequestsCount: parseInt(advanceForm.unifiedRequestsCount, 10) || 1,
        totalUnifiedAmountMxn: parseFloat(advanceForm.totalUnifiedAmountMxn) || 0,
        disbursementBankClabe: advanceForm.disbursementBankClabe,
      });
      setIsNewAdvanceModalOpenState(false);
      await loadData();
    } catch (err) {
      setModalError(err instanceof Error ? err.message : 'Error al consolidar viáticos.');
    } finally {
      setIsSubmitting(false);
    }
  };

  const handleCreateSupplement = async () => {
    setIsSubmitting(true);
    setModalError(null);
    try {
      await api.operationsCompliance.createSupplement({
        baseAgreementId: parseInt(supplementForm.baseAgreementId, 10) || 0,
        supplementFolio: supplementForm.supplementFolio || `SUP-${Date.now().toString().slice(-6)}`,
        clientBusinessName: supplementForm.clientBusinessName,
        supplementType: supplementForm.supplementType,
        adjustedRateMxn: parseFloat(supplementForm.adjustedRateMxn) || 0,
        validFromUtc: supplementForm.validFromUtc,
        validToUtc: supplementForm.validToUtc,
        notes: supplementForm.notes,
      });
      setIsNewSupplementModalOpenState(false);
      await loadData();
    } catch (err) {
      setModalError(err instanceof Error ? err.message : 'Error al registrar adenda comercial.');
    } finally {
      setIsSubmitting(false);
    }
  };

  const handleCreateHelpArticle = async () => {
    setIsSubmitting(true);
    setModalError(null);
    try {
      await api.operationsCompliance.createHelpArticle({
        articleCode: helpForm.articleCode || `ART-${Date.now().toString().slice(-4)}`,
        title: helpForm.title,
        moduleSection: helpForm.moduleSection,
        contentHtml: helpForm.contentHtml,
        releaseVersion: helpForm.releaseVersion,
        isReleaseChangelog: helpForm.isReleaseChangelog,
        targetUserRole: helpForm.targetUserRole,
      });
      setIsNewHelpArticleModalOpenState(false);
      await loadData();
    } catch (err) {
      setModalError(err instanceof Error ? err.message : 'Error al publicar artículo de ayuda.');
    } finally {
      setIsSubmitting(false);
    }
  };

  return {
    companyId,
    isPlatformOwner,
    companyOptions,
    handleCompanyChange,
    activeTab,
    setActiveTab,
    kpis,
    isLoading,
    isSubmitting,
    error,
    setError,
    modalError,
    clearModalError,
    loadData,
    isNewIncidentModalOpen,
    setIsNewIncidentModalOpen,
    isNewChecklistModalOpen,
    setIsNewChecklistModalOpen,
    isNewEvidenceModalOpen,
    setIsNewEvidenceModalOpen,
    isNewSavingsModalOpen,
    setIsNewSavingsModalOpen,
    isNewAdvanceModalOpen,
    setIsNewAdvanceModalOpen,
    isNewSupplementModalOpen,
    setIsNewSupplementModalOpen,
    isNewHelpArticleModalOpen,
    setIsNewHelpArticleModalOpen,
    incidentForm,
    setIncidentForm,
    checklistForm,
    setChecklistForm,
    evidenceForm,
    setEvidenceForm,
    savingsForm,
    setSavingsForm,
    advanceForm,
    setAdvanceForm,
    supplementForm,
    setSupplementForm,
    helpForm,
    setHelpForm,
    handleCreateIncident,
    handleCreateChecklist,
    handleUploadEvidence,
    handleEnrollSavings,
    handleConsolidateAdvances,
    handleCreateSupplement,
    handleCreateHelpArticle,
  };
}
