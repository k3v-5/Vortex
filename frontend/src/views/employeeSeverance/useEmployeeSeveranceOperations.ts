import { useState, useMemo } from 'react';
import { api } from '../../api/client';
import { vortexConfirm } from '../../components/vortex';
import { useAuth } from '../../contexts/AuthContext';
import {
  EmployeeSeveranceSettlementDto,
  CalculateSeveranceSettlementDto,
  DisburseSeveranceSettlementDto,
  AddSeveranceDeductionDto,
  ScheduleCfcrlAgreementDto,
} from '../../types/modular-engine';

export function useEmployeeSeveranceOperations(
  selectedCompanyId: number,
  settlements: EmployeeSeveranceSettlementDto[],
  loadData: () => Promise<void>,
  showNotification: (message: string, type: 'success' | 'error') => void,
  setLoading: (loading: boolean) => void,
  setActiveTab: (tab: any) => void
) {
  const { user } = useAuth();

  const [searchTerm, setSearchTerm] = useState<string>('');
  const [statusFilter, setStatusFilter] = useState<string>('');
  const [terminationTypeFilter, setTerminationTypeFilter] = useState<string>('');

  const [selectedSettlement, setSelectedSettlement] = useState<EmployeeSeveranceSettlementDto | null>(null);
  const [showDetailModal, setShowDetailModal] = useState<boolean>(false);
  const [showDeductionModal, setShowDeductionModal] = useState<boolean>(false);
  const [showDisburseModal, setShowDisburseModal] = useState<boolean>(false);
  const [showAgreementModal, setShowAgreementModal] = useState<boolean>(false);

  const [calcForm, setCalcForm] = useState<CalculateSeveranceSettlementDto>({
    companyId: selectedCompanyId,
    employeeId: 0,
    employeeNumber: '',
    employeeFullName: '',
    department: '',
    jobPosition: '',
    hireDateUtc: '',
    terminationDateUtc: new Date().toISOString().split('T')[0] + 'T00:00:00Z',
    terminationType: 3,
    dailyBaseSalary: 0,
    integratedDailySalarySdi: 0,
    workedDaysPendingAmount: 0,
    notes: '',
  });

  const [simulationResult, setSimulationResult] = useState<EmployeeSeveranceSettlementDto | null>(null);

  const [deductionForm, setDeductionForm] = useState<AddSeveranceDeductionDto>({
    settlementId: 0,
    deductionConceptCode: '',
    conceptDescription: '',
    satDeductionCode: '',
    amount: 0,
    referenceDocumentNumber: '',
    isInfonavitOrLoan: true,
    notes: '',
  });

  const [disburseForm, setDisburseForm] = useState<DisburseSeveranceSettlementDto>({
    settlementId: 0,
    disbursedBy: '',
    bankDisbursementReference: '',
    notes: '',
  });

  const [agreementForm, setAgreementForm] = useState<ScheduleCfcrlAgreementDto>({
    settlementId: 0,
    cfcrlBranchOffice: '',
    conciliatorOfficialName: '',
    scheduledAudienciaUtc: new Date(Date.now() + 86400000 * 3).toISOString().slice(0, 16),
    notes: '',
  });

  const filteredSettlements = useMemo(() => {
    return settlements.filter((s) => {
      const q = searchTerm.toLowerCase();
      const matchesSearch =
        !searchTerm ||
        s.employeeFullName.toLowerCase().includes(q) ||
        s.employeeNumber.toLowerCase().includes(q) ||
        s.settlementFolio.toLowerCase().includes(q);
      const matchesStatus = !statusFilter || s.status === statusFilter;
      const matchesType = !terminationTypeFilter || s.terminationType === terminationTypeFilter;
      return matchesSearch && matchesStatus && matchesType;
    });
  }, [settlements, searchTerm, statusFilter, terminationTypeFilter]);

  const handleSimulateCalculation = async () => {
    try {
      setLoading(true);
      const res = await api.simulateSeveranceSettlement({
        ...calcForm,
        companyId: selectedCompanyId,
      });
      setSimulationResult(res);
      showNotification('Simulación de finiquito/liquidación calculada con éxito.', 'success');
    } catch (err: any) {
      showNotification(err.message || 'Error al simular cálculo.', 'error');
    } finally {
      setLoading(false);
    }
  };

  const handleSaveCalculation = async () => {
    try {
      setLoading(true);
      const res = await api.calculateSeveranceSettlement({
        ...calcForm,
        companyId: selectedCompanyId,
      });
      showNotification(`Liquidación generada con éxito con folio ${res.settlementFolio}.`, 'success');
      setSimulationResult(null);
      await loadData();
      setActiveTab('settlements');
    } catch (err: any) {
      showNotification(err.message || 'Error al guardar liquidación.', 'error');
    } finally {
      setLoading(false);
    }
  };

  const handleApprove = async (settlementId: number, isLegal: boolean) => {
    try {
      setLoading(true);
      await api.approveSeveranceSettlement(settlementId, {
        settlementId,
        approverUser: user?.fullName || user?.username || '',
        isLegalApproval: isLegal,
        notes: '',
      }, selectedCompanyId);

      showNotification(`Liquidación autorizada exitosamente (${isLegal ? 'Legal' : 'RRHH'}).`, 'success');
      await loadData();
    } catch (err: any) {
      showNotification(err.message || 'Error al aprobar liquidación.', 'error');
    } finally {
      setLoading(false);
    }
  };

  const handleOpenDisburseModal = (item: EmployeeSeveranceSettlementDto) => {
    setSelectedSettlement(item);
    setDisburseForm({
      settlementId: item.id,
      disbursedBy: user?.fullName || user?.username || '',
      bankDisbursementReference: '',
      notes: '',
    });
    setShowDisburseModal(true);
  };

  const handleConfirmDisburse = async () => {
    if (!selectedSettlement) return;
    try {
      setLoading(true);
      await api.disburseSeveranceSettlement(selectedSettlement.id, disburseForm, selectedCompanyId);
      showNotification(`Liquidación ${selectedSettlement.settlementFolio} dispersada vía SPEI con éxito.`, 'success');
      setShowDisburseModal(false);
      await loadData();
    } catch (err: any) {
      showNotification(err.message || 'Error al dispersar finiquito.', 'error');
    } finally {
      setLoading(false);
    }
  };

  const handleOpenDeductionModal = (item: EmployeeSeveranceSettlementDto) => {
    setSelectedSettlement(item);
    setDeductionForm({
      settlementId: item.id,
      deductionConceptCode: 'D-004',
      conceptDescription: 'Préstamo Fondo / Caja de Ahorro',
      satDeductionCode: '004',
      amount: 1000,
      referenceDocumentNumber: '',
      isInfonavitOrLoan: true,
      notes: '',
    });
    setShowDeductionModal(true);
  };

  const handleAddDeduction = async () => {
    if (!selectedSettlement) return;
    try {
      setLoading(true);
      await api.addSeveranceDeduction(selectedSettlement.id, deductionForm, selectedCompanyId);
      showNotification('Partida de deducción agregada y neto recalculado.', 'success');
      setShowDeductionModal(false);
      await loadData();
    } catch (err: any) {
      showNotification(err.message || 'Error al agregar deducción.', 'error');
    } finally {
      setLoading(false);
    }
  };

  const handleRemoveDeduction = async (settlementId: number, deductionId: number) => {
    if (!(await vortexConfirm('¿Está seguro de remover esta deducción del finiquito?', { tone: 'danger' }))) return;
    try {
      setLoading(true);
      await api.removeSeveranceDeduction(settlementId, deductionId, selectedCompanyId);
      showNotification('Deducción eliminada correctamente.', 'success');
      await loadData();
      if (selectedSettlement && selectedSettlement.id === settlementId) {
        const updated = await api.getSeveranceSettlementById(settlementId, selectedCompanyId);
        setSelectedSettlement(updated);
      }
    } catch (err: any) {
      showNotification(err.message || 'Error al eliminar deducción.', 'error');
    } finally {
      setLoading(false);
    }
  };

  const handleOpenAgreementModal = (item: EmployeeSeveranceSettlementDto) => {
    setSelectedSettlement(item);
    setAgreementForm({
      settlementId: item.id,
      cfcrlBranchOffice: '',
      conciliatorOfficialName: '',
      scheduledAudienciaUtc: new Date(Date.now() + 86400000 * 3).toISOString().slice(0, 16),
      notes: '',
    });
    setShowAgreementModal(true);
  };

  const handleScheduleAgreement = async () => {
    if (!selectedSettlement) return;
    try {
      setLoading(true);
      await api.scheduleCfcrlAgreement({
        ...agreementForm,
        settlementId: selectedSettlement.id,
      }, selectedCompanyId);
      showNotification('Cita ante el CFCRL programada exitosamente.', 'success');
      setShowAgreementModal(false);
      await loadData();
    } catch (err: any) {
      showNotification(err.message || 'Error al agendar cita CFCRL.', 'error');
    } finally {
      setLoading(false);
    }
  };

  const handleRatifyAgreement = async (agreementId: number) => {
    try {
      setLoading(true);
      await api.updateCfcrlAgreementStatus(agreementId, {
        agreementId,
        ratificationStatus: 2,
        digitalSignatureToken: '',
        signedSettlementLetterPdfToken: '',
        notes: 'Convenio ratificado de mutuo acuerdo con fe pública laboral.',
      }, selectedCompanyId);
      showNotification('Convenio ratificado formalmente ante la autoridad laboral.', 'success');
      await loadData();
    } catch (err: any) {
      showNotification(err.message || 'Error al ratificar convenio.', 'error');
    } finally {
      setLoading(false);
    }
  };

  return {
    searchTerm,
    setSearchTerm,
    statusFilter,
    setStatusFilter,
    terminationTypeFilter,
    setTerminationTypeFilter,
    selectedSettlement,
    setSelectedSettlement,
    showDetailModal,
    setShowDetailModal,
    showDeductionModal,
    setShowDeductionModal,
    showDisburseModal,
    setShowDisburseModal,
    showAgreementModal,
    setShowAgreementModal,
    calcForm,
    setCalcForm,
    simulationResult,
    setSimulationResult,
    deductionForm,
    setDeductionForm,
    disburseForm,
    setDisburseForm,
    agreementForm,
    setAgreementForm,
    filteredSettlements,
    handleSimulateCalculation,
    handleSaveCalculation,
    handleApprove,
    handleOpenDisburseModal,
    handleConfirmDisburse,
    handleOpenDeductionModal,
    handleAddDeduction,
    handleRemoveDeduction,
    handleOpenAgreementModal,
    handleScheduleAgreement,
    handleRatifyAgreement,
  };
}
