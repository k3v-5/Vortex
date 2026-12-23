import { useState, useEffect, useMemo } from 'react';
import { api, getActiveCompanyId, setActiveCompanyId } from '../../api/client';
import { useAuth } from '../../contexts/AuthContext';
import { parseCsvRecords } from '../../utils/csv';
import {
  PayrollIncidentTypeDto,
  CreatePayrollIncidentTypeRequest,
  ClientOperationalIncidentTypeDto,
  CreateClientOperationalIncidentTypeRequest,
  IncidentAuthorizationEmailRuleDto,
  AguinaldoIncidentImpactConfigDto,
  IndividualScheduledBonusDeductionDto,
  CreateIndividualScheduledBonusDeductionRequest,
  IndividualBonusDeductionAdjustmentDto,
  ApplyIndividualAdjustmentRequest,
  PayrollConceptLayoutBatchDto,
  PayrollConceptLayoutItemDto,
  NonFiscalPayrollTreasuryDisbursementDto,
  CreateNonFiscalTreasuryDisbursementRequest,
  NonFiscalPayrollAccountPayableDto,
  DepartmentPayrollSummaryDto,
  CostCenterPayrollSummaryDto,
  PayrollIncidentsKpiSummaryDto,
} from '../../types/modular-engine';
import { PayrollIncidentsTabId, FeedbackMessage } from './types';

export function usePayrollIncidentsOperations(propCompanyId?: number) {
  const { user, availableCompanies, switchCompany } = useAuth();
  const [companyId, setCompanyId] = useState<number>(propCompanyId || getActiveCompanyId() || 1);
  const isPlatformOwner = Boolean(
    user?.isSuperAdmin ||
      user?.roles?.some((r: string) => r === 'SUPER_ADMIN' || r === 'PLATFORM_OWNER' || r === 'GLOBAL_ADMIN')
  );

  useEffect(() => {
    if (propCompanyId) setCompanyId(propCompanyId);
  }, [propCompanyId]);

  const dynamicCompanyOptions = useMemo(
    () => availableCompanies.map((c) => ({ value: String(c.id), label: `${c.id} - ${c.name}` })),
    [availableCompanies]
  );

  const activeCompanyLabel = useMemo(
    () => availableCompanies.find((c) => c.id === companyId)?.name || `Empresa #${companyId}`,
    [availableCompanies, companyId]
  );

  const handleCompanyChange = (newCompanyId: number) => {
    setCompanyId(newCompanyId);
    setActiveCompanyId(newCompanyId);
    switchCompany(newCompanyId);
  };

  const [activeTab, setActiveTab] = useState<PayrollIncidentsTabId>('incidencias');
  const [loading, setLoading] = useState<boolean>(false);
  const [message, setMessage] = useState<FeedbackMessage | null>(null);

  const [kpis, setKpis] = useState<PayrollIncidentsKpiSummaryDto | null>(null);
  const [incidentTypes, setIncidentTypes] = useState<PayrollIncidentTypeDto[]>([]);
  const [clientIncidents, setClientIncidents] = useState<ClientOperationalIncidentTypeDto[]>([]);
  const [emailRules, setEmailRules] = useState<IncidentAuthorizationEmailRuleDto[]>([]);
  const [aguinaldoConfigs, setAguinaldoConfigs] = useState<AguinaldoIncidentImpactConfigDto[]>([]);

  const [scheduledList, setScheduledList] = useState<IndividualScheduledBonusDeductionDto[]>([]);
  const [selectedScheduled, setSelectedScheduled] = useState<IndividualScheduledBonusDeductionDto | null>(null);
  const [adjustmentsList, setAdjustmentsList] = useState<IndividualBonusDeductionAdjustmentDto[]>([]);

  const [layoutBatches, setLayoutBatches] = useState<PayrollConceptLayoutBatchDto[]>([]);
  const [selectedBatchItems, setSelectedBatchItems] = useState<PayrollConceptLayoutItemDto[]>([]);
  const [activeBatchId, setActiveBatchId] = useState<number | null>(null);

  const [disbursements, setDisbursements] = useState<NonFiscalPayrollTreasuryDisbursementDto[]>([]);
  const [accountsPayable, setAccountsPayable] = useState<NonFiscalPayrollAccountPayableDto[]>([]);
  const [deptSummaries, setDeptSummaries] = useState<DepartmentPayrollSummaryDto[]>([]);
  const [ccSummaries, setCcSummaries] = useState<CostCenterPayrollSummaryDto[]>([]);

  const [showIncidentModal, setShowIncidentModal] = useState<boolean>(false);
  const [showClientIncModal, setShowClientIncModal] = useState<boolean>(false);
  const [showScheduledModal, setShowScheduledModal] = useState<boolean>(false);
  const [showAdjustmentModal, setShowAdjustmentModal] = useState<boolean>(false);
  const [showDisbursementModal, setShowDisbursementModal] = useState<boolean>(false);
  const [showLayoutModal, setShowLayoutModal] = useState<boolean>(false);

  const [layoutImportFile, setLayoutImportFile] = useState<File | null>(null);
  const [layoutPeriodId, setLayoutPeriodId] = useState<number>(0);
  const [layoutPeriodCode, setLayoutPeriodCode] = useState<string>('');
  const [layoutType, setLayoutType] = useState<string>('Ordinario');

  const [newIncident, setNewIncident] = useState<CreatePayrollIncidentTypeRequest>({
    code: '',
    name: '',
    category: 'Absence',
    affectsSalary: true,
    affectsSeventhDay: true,
    affectsAguinaldo: true,
    requiresJustificationProof: false,
    generatesReturnToDepot: false,
    description: '',
  });

  const [newClientInc, setNewClientInc] = useState<CreateClientOperationalIncidentTypeRequest>({
    code: '',
    description: '',
    clientName: '',
    operationType: '',
    billingImpact: false,
  });

  const [newScheduled, setNewScheduled] = useState<CreateIndividualScheduledBonusDeductionRequest>({
    employeeId: 0,
    employeeCode: '',
    employeeFullName: '',
    conceptId: 0,
    conceptName: '',
    conceptType: '',
    totalOriginalAmount: 0,
    installmentAmount: 0,
    installmentsTotal: 0,
    frequency: 'Weekly',
    startDate: new Date().toISOString().split('T')[0],
    comments: '',
  });

  const [newAdjustment, setNewAdjustment] = useState<ApplyIndividualAdjustmentRequest>({
    scheduledBonusDeductionId: 0,
    adjustmentType: 'Credit',
    adjustmentAmount: 0,
    periodCode: '',
    reason: '',
    authorizedBy: '',
    hmacToken: '',
  });

  const [newDisbursement, setNewDisbursement] = useState<CreateNonFiscalTreasuryDisbursementRequest>({
    payrollPeriodId: 0,
    periodCode: '',
    disbursementDate: new Date().toISOString().split('T')[0],
    totalAmount: 0,
    bankAccountNumber: '',
    paymentMethod: 'InternalTransfer',
    disbursedBy: '',
    comments: '',
  });

  const loadData = async () => {
    setLoading(true);
    try {
      const [kpiRes, incRes, clIncRes, emailRes, agRes, schRes, layRes, dispRes, apRes, deptRes, ccRes] =
        await Promise.all([
          api.payrollIncidents.getKpiSummary(companyId),
          api.payrollIncidents.getIncidentTypes(companyId),
          api.payrollIncidents.getClientIncidentTypes(companyId),
          api.payrollIncidents.getEmailRules(companyId),
          api.payrollIncidents.getAguinaldoImpact(companyId),
          api.payrollIncidents.getScheduledBonusDeductions(companyId),
          api.payrollIncidents.getLayoutBatches(companyId),
          api.payrollIncidents.getTreasuryDisbursements(companyId),
          api.payrollIncidents.getAccountsPayable(companyId),
          api.payrollIncidents.getDepartmentSummaries(companyId),
          api.payrollIncidents.getCostCenterSummaries(companyId),
        ]);

      setKpis(kpiRes);
      setIncidentTypes(incRes);
      setClientIncidents(clIncRes);
      setEmailRules(emailRes);
      setAguinaldoConfigs(agRes);
      setScheduledList(schRes);
      setLayoutBatches(layRes);
      setDisbursements(dispRes);
      setAccountsPayable(apRes);
      setDeptSummaries(deptRes);
      setCcSummaries(ccRes);

      if (schRes.length > 0) {
        setSelectedScheduled(schRes[0]);
        const adjRes = await api.payrollIncidents.getAdjustmentsByScheduledId(schRes[0].id, companyId);
        setAdjustmentsList(adjRes);
      }
    } catch (err: any) {
      setMessage({ text: err?.message || 'Error cargando datos de nómina e incidencias', type: 'error' });
    } finally {
      setLoading(false);
    }
  };

  useEffect(() => {
    setActiveCompanyId(companyId);
    loadData();
  }, [companyId]);

  const handleSelectScheduled = async (item: IndividualScheduledBonusDeductionDto) => {
    setSelectedScheduled(item);
    try {
      const adjRes = await api.payrollIncidents.getAdjustmentsByScheduledId(item.id, companyId);
      setAdjustmentsList(adjRes);
    } catch (err: any) {
      setMessage({ text: err?.message || 'Error al cargar ajustes del concepto', type: 'error' });
    }
  };

  const handleViewBatchItems = async (batchId: number) => {
    setActiveBatchId(batchId);
    try {
      const items = await api.payrollIncidents.getLayoutBatchItems(batchId, companyId);
      setSelectedBatchItems(items);
    } catch (err: any) {
      setMessage({ text: err?.message || 'Error al cargar detalle del lote', type: 'error' });
    }
  };

  const handleCreateIncident = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      await api.payrollIncidents.createIncidentType(companyId, newIncident);
      setMessage({ text: 'Tipo de incidencia registrado exitosamente.', type: 'success' });
      setShowIncidentModal(false);
      loadData();
    } catch (err: any) {
      setMessage({ text: err.message || 'Error al registrar incidencia', type: 'error' });
    }
  };

  const handleCreateClientInc = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      await api.payrollIncidents.createClientIncidentType(companyId, newClientInc);
      setMessage({ text: 'Incidencia de cliente registrada exitosamente.', type: 'success' });
      setShowClientIncModal(false);
      loadData();
    } catch (err: any) {
      setMessage({ text: err.message || 'Error al registrar incidencia cliente', type: 'error' });
    }
  };

  const handleCreateScheduled = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      await api.payrollIncidents.createScheduledBonusDeduction(companyId, newScheduled);
      setMessage({ text: 'Concepto programado registrado con éxito.', type: 'success' });
      setShowScheduledModal(false);
      loadData();
    } catch (err: any) {
      setMessage({ text: err.message || 'Error al registrar concepto programado', type: 'error' });
    }
  };

  const handleApplyAdjustment = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!selectedScheduled) return;
    try {
      await api.payrollIncidents.applyAdjustment(companyId, {
        ...newAdjustment,
        scheduledBonusDeductionId: selectedScheduled.id,
      });
      setMessage({ text: 'Ajuste manual aplicado exitosamente.', type: 'success' });
      setShowAdjustmentModal(false);
      loadData();
    } catch (err: any) {
      setMessage({ text: err.message || 'Error al aplicar ajuste', type: 'error' });
    }
  };

  const handleProcessLayout = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!layoutImportFile) {
      setMessage({ text: 'Seleccione el archivo CSV del layout.', type: 'error' });
      return;
    }
    if (!layoutPeriodId || !layoutPeriodCode.trim()) {
      setMessage({ text: 'Indique el periodo de nómina y su código.', type: 'error' });
      return;
    }
    try {
      const records = parseCsvRecords(await layoutImportFile.text());
      if (records.length === 0) {
        setMessage({ text: 'El archivo no contiene registros.', type: 'error' });
        return;
      }
      await api.payrollIncidents.processLayoutBatch(companyId, {
        payrollPeriodId: layoutPeriodId,
        periodCode: layoutPeriodCode.trim(),
        fileName: layoutImportFile.name,
        layoutType,
        rows: records.map((record, index) => ({
          rowNumber: Number(record.rowNumber || index + 1),
          employeeCode: record.employeeCode || '',
          employeeFullName: record.employeeFullName || undefined,
          conceptCode: record.conceptCode || '',
          conceptName: record.conceptName || undefined,
          conceptType: record.conceptType || '',
          amount: Number(record.amount || 0),
          hoursOrDays: Number(record.hoursOrDays || 0),
          reference: record.reference || undefined,
        })),
      });
      setMessage({ text: 'Lote de layout procesado y validado con éxito.', type: 'success' });
      setShowLayoutModal(false);
      setLayoutImportFile(null);
      loadData();
    } catch (err: any) {
      setMessage({ text: err.message || 'Error procesando layout', type: 'error' });
    }
  };

  const handleCreateDisbursement = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      await api.payrollIncidents.createTreasuryDisbursement(companyId, newDisbursement);
      setMessage({ text: 'Dispersión de tesorería no fiscal ejecutada.', type: 'success' });
      setShowDisbursementModal(false);
      loadData();
    } catch (err: any) {
      setMessage({ text: err.message || 'Error dispersando tesorería', type: 'error' });
    }
  };

  return {
    isPlatformOwner,
    companyId,
    dynamicCompanyOptions,
    activeCompanyLabel,
    handleCompanyChange,
    activeTab,
    setActiveTab,
    loading,
    message,
    setMessage,
    kpis,
    incidentTypes,
    clientIncidents,
    emailRules,
    aguinaldoConfigs,
    scheduledList,
    selectedScheduled,
    adjustmentsList,
    layoutBatches,
    selectedBatchItems,
    activeBatchId,
    disbursements,
    accountsPayable,
    deptSummaries,
    ccSummaries,
    showIncidentModal,
    setShowIncidentModal,
    showClientIncModal,
    setShowClientIncModal,
    showScheduledModal,
    setShowScheduledModal,
    showAdjustmentModal,
    setShowAdjustmentModal,
    showDisbursementModal,
    setShowDisbursementModal,
    showLayoutModal,
    setShowLayoutModal,
    layoutImportFile,
    setLayoutImportFile,
    layoutPeriodId,
    setLayoutPeriodId,
    layoutPeriodCode,
    setLayoutPeriodCode,
    layoutType,
    setLayoutType,
    newIncident,
    setNewIncident,
    newClientInc,
    setNewClientInc,
    newScheduled,
    setNewScheduled,
    newAdjustment,
    setNewAdjustment,
    newDisbursement,
    setNewDisbursement,
    loadData,
    handleSelectScheduled,
    handleViewBatchItems,
    handleCreateIncident,
    handleCreateClientInc,
    handleCreateScheduled,
    handleApplyAdjustment,
    handleProcessLayout,
    handleCreateDisbursement,
  };
}
