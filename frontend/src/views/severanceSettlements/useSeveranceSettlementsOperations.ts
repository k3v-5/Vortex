import { useState } from 'react';
import { api } from '../../api/client';
import {
  PayrollEmployeeSeveranceDto,
  SeveranceEmployerObligationItemDto,
  CalculateEmployeeSeveranceRequest,
  CreateEmployeeTerminationRequest,
  CreateEmployeeTerminationCauseRequest,
  CreateSeveranceDisbursementRequest,
} from '../../types/modular-engine';
import { AuthFormState } from './types';

interface UseSeveranceSettlementsOperationsParams {
  selectedCompanyId: number;
  userName: string;
  setFeedback: (fb: { message: string; type: 'success' | 'error' } | null) => void;
  loadData: () => Promise<void>;
}

export function useSeveranceSettlementsOperations({
  selectedCompanyId,
  userName,
  setFeedback,
  loadData,
}: UseSeveranceSettlementsOperationsParams) {
  const [showCalcModal, setShowCalcModal] = useState<boolean>(false);
  const [showRequestModal, setShowRequestModal] = useState<boolean>(false);
  const [showCauseModal, setShowCauseModal] = useState<boolean>(false);
  const [showDisburseModal, setShowDisburseModal] = useState<boolean>(false);
  const [showAuthModal, setShowAuthModal] = useState<boolean>(false);
  const [showDetailModal, setShowDetailModal] = useState<boolean>(false);

  const [selectedSettlement, setSelectedSettlement] = useState<PayrollEmployeeSeveranceDto | null>(null);
  const [obligations, setObligations] = useState<SeveranceEmployerObligationItemDto[]>([]);

  const [calcForm, setCalcForm] = useState<CalculateEmployeeSeveranceRequest>({
    employeeId: 0,
    employeeCode: '',
    employeeFullName: '',
    departmentName: '',
    positionTitle: '',
    hireDate: '',
    terminationDate: new Date().toISOString().slice(0, 10),
    dailySalary: 0,
    integratedDailySalary: 0,
    terminationCauseId: 0,
    isFullSeveranceIndemnity: false,
    workedDaysInPeriod: 7,
    scheduledLoansDeduction: 0,
    otherDeductionsAmount: 0,
    nonFiscalCompensationBonus: 0,
    laborConciliationRatificationFolio: '',
  });

  const [requestForm, setRequestForm] = useState<CreateEmployeeTerminationRequest>({
    employeeId: 0,
    employeeCode: '',
    employeeFullName: '',
    departmentName: '',
    positionTitle: '',
    hireDate: '',
    terminationDate: new Date().toISOString().slice(0, 10),
    terminationCauseId: 0,
    resignationLetterProof: '',
    assetsReturned: true,
    assetsChecklistNotes: '',
  });

  const [causeForm, setCauseForm] = useState<CreateEmployeeTerminationCauseRequest>({
    code: '',
    description: '',
    legalBasisLft: '',
    isVoluntaryResignation: false,
    requiresSeveranceIndemnity: false,
    requiresSeniorityPremium: false,
  });

  const [authForm, setAuthForm] = useState<AuthFormState>({
    authorizedBy: userName,
    hmacToken: '',
    laborConciliationFolio: '',
  });

  const [disburseForm, setDisburseForm] = useState<CreateSeveranceDisbursementRequest>({
    severanceSettlementId: 0,
    disbursementType: 'Fiscal',
    paymentMethod: 'SPEI',
    bankAccountSource: '',
    employeeDestinationClabe: '',
    disbursedBy: userName,
  });

  const handleAuthorizeRequest = async (requestId: number) => {
    try {
      await api.severanceSettlements.authorizeTerminationRequest(selectedCompanyId, requestId, {
        requestId,
        approvalType: 'HR',
        approvedBy: userName,
        comments: '',
      });
      setFeedback({ message: 'Solicitud de baja autorizada correctamente.', type: 'success' });
      await loadData();
    } catch (err: any) {
      setFeedback({ message: err?.message || 'Error al autorizar solicitud', type: 'error' });
    }
  };

  const handleCalculateSettlement = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      await api.severanceSettlements.calculateSettlement(selectedCompanyId, calcForm);
      setFeedback({ message: 'Finiquito calculado e incorporado al registro.', type: 'success' });
      setShowCalcModal(false);
      await loadData();
    } catch (err: any) {
      setFeedback({ message: err?.message || 'Error al calcular finiquito', type: 'error' });
    }
  };

  const handleCreateRequest = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      await api.severanceSettlements.createTerminationRequest(selectedCompanyId, requestForm);
      setFeedback({ message: 'Solicitud de baja registrada exitosamente.', type: 'success' });
      setShowRequestModal(false);
      await loadData();
    } catch (err: any) {
      setFeedback({ message: err?.message || 'Error al registrar solicitud de baja', type: 'error' });
    }
  };

  const handleCreateCause = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      await api.severanceSettlements.createTerminationCause(selectedCompanyId, causeForm);
      setFeedback({ message: 'Causa de baja LFT creada.', type: 'success' });
      setShowCauseModal(false);
      await loadData();
    } catch (err: any) {
      setFeedback({ message: err?.message || 'Error al registrar causa de baja', type: 'error' });
    }
  };

  const openAuthModal = (settlement: PayrollEmployeeSeveranceDto) => {
    setSelectedSettlement(settlement);
    setAuthForm({
      authorizedBy: userName,
      hmacToken: '',
      laborConciliationFolio: settlement.laborConciliationRatificationFolio || '',
    });
    setShowAuthModal(true);
  };

  const handleAuthorizeSettlement = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!selectedSettlement) return;
    try {
      await api.severanceSettlements.authorizeSettlement(selectedCompanyId, selectedSettlement.id, {
        settlementId: selectedSettlement.id,
        authorizedBy: authForm.authorizedBy,
        hmacToken: authForm.hmacToken,
        laborConciliationFolio: authForm.laborConciliationFolio,
      });
      setFeedback({ message: 'Finiquito autorizado formalmente.', type: 'success' });
      setShowAuthModal(false);
      await loadData();
    } catch (err: any) {
      setFeedback({ message: err?.message || 'Error al autorizar finiquito', type: 'error' });
    }
  };

  const openDisburseModal = (settlement: PayrollEmployeeSeveranceDto) => {
    setSelectedSettlement(settlement);
    setDisburseForm({
      severanceSettlementId: settlement.id,
      disbursementType: 'Fiscal',
      paymentMethod: 'SPEI',
      bankAccountSource: '',
      employeeDestinationClabe: '',
      disbursedBy: userName,
    });
    setShowDisburseModal(true);
  };

  const handleExecuteDisbursement = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      await api.severanceSettlements.createTreasuryDisbursement(selectedCompanyId, disburseForm);
      setFeedback({ message: 'Dispersión bancaria SPEI realizada y liquidación marcada como dispersada.', type: 'success' });
      setShowDisburseModal(false);
      await loadData();
    } catch (err: any) {
      setFeedback({ message: err?.message || 'Error al dispersar finiquito', type: 'error' });
    }
  };

  const handleStampCfdi = async (settlementId: number) => {
    try {
      await api.severanceSettlements.stampCfdi(selectedCompanyId, settlementId, {
        settlementId,
        pacProvider: 'Edicom PAC CFDI 4.0',
      });
      setFeedback({ message: 'Recibo de finiquito timbrado exitosamente ante el SAT (CFDI 4.0).', type: 'success' });
      await loadData();
    } catch (err: any) {
      setFeedback({ message: err?.message || 'Error al timbrar recibo CFDI', type: 'error' });
    }
  };

  const handleViewDetail = async (settlement: PayrollEmployeeSeveranceDto) => {
    setSelectedSettlement(settlement);
    try {
      const obRes = await api.severanceSettlements.getEmployerObligations(selectedCompanyId, settlement.id);
      setObligations(obRes);
    } catch {
      setObligations([]);
    }
    setShowDetailModal(true);
  };

  return {
    showCalcModal,
    setShowCalcModal,
    showRequestModal,
    setShowRequestModal,
    showCauseModal,
    setShowCauseModal,
    showDisburseModal,
    setShowDisburseModal,
    showAuthModal,
    setShowAuthModal,
    showDetailModal,
    setShowDetailModal,
    selectedSettlement,
    obligations,
    calcForm,
    setCalcForm,
    requestForm,
    setRequestForm,
    causeForm,
    setCauseForm,
    authForm,
    setAuthForm,
    disburseForm,
    setDisburseForm,
    handleAuthorizeRequest,
    handleCalculateSettlement,
    handleCreateRequest,
    handleCreateCause,
    openAuthModal,
    handleAuthorizeSettlement,
    openDisburseModal,
    handleExecuteDisbursement,
    handleStampCfdi,
    handleViewDetail,
  };
}
