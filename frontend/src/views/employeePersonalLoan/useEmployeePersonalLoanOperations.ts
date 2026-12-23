import { useState, useCallback } from 'react';
import { api } from '../../api/client';
import {
  EmployeePersonalLoanDto,
  LoanAgreementTypeDto,
  PersonalLoanInstallmentDto,
  SimulatedLoanScheduleResultDto,
  CreatePersonalLoanRequestDto,
  CreateLoanAgreementTypeDto,
  CreateSalaryAdvanceDto,
  SettlementFormState
} from './employeePersonalLoanTypes';

interface UseEmployeePersonalLoanOperationsProps {
  selectedCompanyId: number;
  agreements: LoanAgreementTypeDto[];
  loadData: () => Promise<void>;
  showMessage: (text: string, type: 'success' | 'error') => void;
}

export function useEmployeePersonalLoanOperations({
  selectedCompanyId,
  agreements,
  loadData,
  showMessage
}: UseEmployeePersonalLoanOperationsProps) {
  const [showNewLoanModal, setShowNewLoanModal] = useState<boolean>(false);
  const [showDetailModal, setShowDetailModal] = useState<boolean>(false);
  const [selectedLoan, setSelectedLoan] = useState<EmployeePersonalLoanDto | null>(null);
  const [selectedInstallments, setSelectedInstallments] = useState<PersonalLoanInstallmentDto[]>([]);

  const [showApproveModal, setShowApproveModal] = useState<boolean>(false);
  const [showRejectModal, setShowRejectModal] = useState<boolean>(false);
  const [targetLoanId, setTargetLoanId] = useState<number | null>(null);
  const [approvalStage, setApprovalStage] = useState<'Supervisor' | 'Finance'>('Supervisor');
  const [approverUser, setApproverUser] = useState<string>('SUPERVISOR_01');
  const [approverRole, setApproverRole] = useState<string>('');
  const [rejectionReason, setRejectionReason] = useState<string>('');

  const [showNewAgreementModal, setShowNewAgreementModal] = useState<boolean>(false);
  const [showNewAdvanceModal, setShowNewAdvanceModal] = useState<boolean>(false);
  const [showSettlementModal, setShowSettlementModal] = useState<boolean>(false);

  const [newLoanForm, setNewLoanForm] = useState<CreatePersonalLoanRequestDto>({
    companyId: selectedCompanyId,
    employeeId: 0,
    employeeFullName: '',
    employeeRfc: '',
    employeePosition: '',
    employeeDailySalary: 0,
    loanAgreementTypeId: agreements.length > 0 ? agreements[0].id : 0,
    principalAmount: 0,
    totalInstallments: 0,
    deductionFrequency: 'Quincenal',
    startDateUtc: new Date().toISOString().split('T')[0],
    purposeNotes: '',
    createdBy: '',
  });

  const [simulationResult, setSimulationResult] = useState<SimulatedLoanScheduleResultDto | null>(null);

  const [newAgreementForm, setNewAgreementForm] = useState<CreateLoanAgreementTypeDto>({
    companyId: selectedCompanyId,
    code: '',
    conceptName: '',
    description: '',
    maxAmount: 0,
    maxInstallments: 16,
    defaultAnnualInterestRatePercentage: 0.0,
    deductionFrequency: 'Quincenal',
    requiresGuarantor: false,
    isFiscalDeductible: true,
    accountingExpenseAccountId: '',
  });

  const [newAdvanceForm, setNewAdvanceForm] = useState<CreateSalaryAdvanceDto>({
    companyId: selectedCompanyId,
    employeeId: 0,
    employeeFullName: '',
    employeePosition: '',
    employeeDailySalary: 0,
    advanceAmount: 0,
    advanceType: '',
    reason: '',
    scheduledDeductionPayrollDateUtc: new Date(Date.now() + 7 * 86400000).toISOString().split('T')[0],
    createdBy: '',
  });

  const [settlementForm, setSettlementForm] = useState<SettlementFormState>({
    loanId: 0,
    discount: 0,
    paymentMethod: 'DescuentoFiniquito',
    notes: '',
  });

  const [paymentAmount, setPaymentAmount] = useState<number>(0);
  const [selectedInstallmentId, setSelectedInstallmentId] = useState<number | null>(null);
  const [payrollFolio, setPayrollFolio] = useState<string>('');

  const handleSimulate = useCallback(async () => {
    try {
      const res = await api.simulateLoanSchedule({
        companyId: selectedCompanyId,
        employeeId: newLoanForm.employeeId,
        principalAmount: Number(newLoanForm.principalAmount),
        totalInstallments: Number(newLoanForm.totalInstallments),
        deductionFrequency: newLoanForm.deductionFrequency,
        loanAgreementTypeId: newLoanForm.loanAgreementTypeId,
        startDateUtc: newLoanForm.startDateUtc,
      });
      setSimulationResult(res);
    } catch (err: unknown) {
      const msg = err instanceof Error ? err.message : 'Error al simular corrida';
      showMessage(msg, 'error');
    }
  }, [selectedCompanyId, newLoanForm, showMessage]);

  const handleCreateLoan = useCallback(async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      await api.createPersonalLoan({
        ...newLoanForm,
        companyId: selectedCompanyId,
        principalAmount: Number(newLoanForm.principalAmount),
        totalInstallments: Number(newLoanForm.totalInstallments),
      });
      showMessage('¡Solicitud de préstamo y pagaré generados exitosamente!', 'success');
      setShowNewLoanModal(false);
      setSimulationResult(null);
      await loadData();
    } catch (err: unknown) {
      const msg = err instanceof Error ? err.message : 'Error al crear solicitud de préstamo';
      showMessage(msg, 'error');
    }
  }, [newLoanForm, selectedCompanyId, showMessage, loadData]);

  const handleOpenDetail = useCallback(async (loan: EmployeePersonalLoanDto) => {
    setSelectedLoan(loan);
    try {
      const insts = await api.getPersonalLoanInstallments(loan.id);
      setSelectedInstallments(insts);
      setShowDetailModal(true);
    } catch (err: unknown) {
      const msg = err instanceof Error ? err.message : 'Error al consultar cuotas de amortización';
      showMessage(msg, 'error');
    }
  }, [showMessage]);

  const handleApproveLoan = useCallback(async () => {
    if (!targetLoanId) return;
    try {
      await api.approvePersonalLoan({
        loanId: targetLoanId,
        approvalStage,
        approverUserId: approverUser,
        approverRole,
      });
      showMessage(`¡Préstamo autorizado en etapa '${approvalStage}' con firma digital Control!`, 'success');
      setShowApproveModal(false);
      await loadData();
    } catch (err: unknown) {
      const msg = err instanceof Error ? err.message : 'Error al autorizar préstamo';
      showMessage(msg, 'error');
    }
  }, [targetLoanId, approvalStage, approverUser, approverRole, showMessage, loadData]);

  const handleRejectLoan = useCallback(async () => {
    if (!targetLoanId || !rejectionReason.trim()) {
      showMessage('Debe especificar un motivo de rechazo', 'error');
      return;
    }
    try {
      await api.rejectPersonalLoan({
        loanId: targetLoanId,
        rejectorUserId: approverUser,
        rejectionReason,
      });
      showMessage('El préstamo ha sido rechazado y las cuotas pendientes han sido canceladas.', 'success');
      setShowRejectModal(false);
      setRejectionReason('');
      await loadData();
    } catch (err: unknown) {
      const msg = err instanceof Error ? err.message : 'Error al rechazar préstamo';
      showMessage(msg, 'error');
    }
  }, [targetLoanId, rejectionReason, approverUser, showMessage, loadData]);

  const handleRecordPayment = useCallback(async (instId: number) => {
    if (paymentAmount <= 0) {
      showMessage('Ingrese un monto válido a amortizar', 'error');
      return;
    }
    try {
      await api.recordInstallmentPayment({
        installmentId: instId,
        paymentAmount,
        payrollFolio: payrollFolio || 'NOM-MANUAL',
        notes: 'Abono manual registrado desde interfaz moderna',
        recordedBy: 'ADMIN_NÓMINA',
      });
      showMessage('¡Abono registrado con éxito en la cuota!', 'success');
      setSelectedInstallmentId(null);
      setPaymentAmount(0);
      if (selectedLoan) {
        const insts = await api.getPersonalLoanInstallments(selectedLoan.id);
        setSelectedInstallments(insts);
      }
      await loadData();
    } catch (err: unknown) {
      const msg = err instanceof Error ? err.message : 'Error al registrar abono';
      showMessage(msg, 'error');
    }
  }, [paymentAmount, payrollFolio, selectedLoan, showMessage, loadData]);

  const handleCreateAgreement = useCallback(async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      await api.createLoanAgreementType({
        ...newAgreementForm,
        companyId: selectedCompanyId,
        maxAmount: Number(newAgreementForm.maxAmount),
        maxInstallments: Number(newAgreementForm.maxInstallments),
        defaultAnnualInterestRatePercentage: Number(newAgreementForm.defaultAnnualInterestRatePercentage),
      });
      showMessage('¡Convenio o tipo de crédito creado exitosamente!', 'success');
      setShowNewAgreementModal(false);
      await loadData();
    } catch (err: unknown) {
      const msg = err instanceof Error ? err.message : 'Error al crear convenio';
      showMessage(msg, 'error');
    }
  }, [newAgreementForm, selectedCompanyId, showMessage, loadData]);

  const handleCreateAdvance = useCallback(async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      await api.createSalaryAdvance({
        ...newAdvanceForm,
        companyId: selectedCompanyId,
        advanceAmount: Number(newAdvanceForm.advanceAmount),
      });
      showMessage('¡Anticipo de sueldo registrado con folio oficial!', 'success');
      setShowNewAdvanceModal(false);
      await loadData();
    } catch (err: unknown) {
      const msg = err instanceof Error ? err.message : 'Error al solicitar anticipo';
      showMessage(msg, 'error');
    }
  }, [newAdvanceForm, selectedCompanyId, showMessage, loadData]);

  const handleApproveAdvance = useCallback(async (advId: number) => {
    try {
      await api.approveSalaryAdvance({
        advanceId: advId,
        approverUserId: 'SUPERVISOR_PATIO',
        approverRole: 'Jefe de Patio',
      });
      showMessage('¡Anticipo autorizado con acuse digital!', 'success');
      await loadData();
    } catch (err: unknown) {
      const msg = err instanceof Error ? err.message : 'Error al autorizar anticipo';
      showMessage(msg, 'error');
    }
  }, [showMessage, loadData]);

  const handleRejectAdvance = useCallback(async (advId: number) => {
    try {
      await api.rejectSalaryAdvance({
        advanceId: advId,
        rejectorUserId: 'SUPERVISOR_PATIO',
        rejectionReason: 'Exceso de compromisos en nómina',
      });
      showMessage('Anticipo rechazado.', 'success');
      await loadData();
    } catch (err: unknown) {
      const msg = err instanceof Error ? err.message : 'Error al rechazar anticipo';
      showMessage(msg, 'error');
    }
  }, [showMessage, loadData]);

  const handleExecuteSettlement = useCallback(async (e: React.FormEvent) => {
    e.preventDefault();
    if (!settlementForm.loanId) {
      showMessage('Seleccione un préstamo válido', 'error');
      return;
    }
    try {
      await api.executePersonalLoanSettlement({
        loanId: settlementForm.loanId,
        discountOrForgivenAmount: Number(settlementForm.discount),
        paymentMethod: settlementForm.paymentMethod,
        settlementNotes: settlementForm.notes,
        executedBy: 'AUDITOR_FINIQUITOS',
      });
      showMessage('¡Liquidación total y finiquito de pagaré ejecutado con firma digital!', 'success');
      setShowSettlementModal(false);
      await loadData();
    } catch (err: unknown) {
      const msg = err instanceof Error ? err.message : 'Error al ejecutar liquidación';
      showMessage(msg, 'error');
    }
  }, [settlementForm, showMessage, loadData]);

  return {
    showNewLoanModal,
    setShowNewLoanModal,
    showDetailModal,
    setShowDetailModal,
    selectedLoan,
    setSelectedLoan,
    selectedInstallments,
    setSelectedInstallments,
    showApproveModal,
    setShowApproveModal,
    showRejectModal,
    setShowRejectModal,
    targetLoanId,
    setTargetLoanId,
    approvalStage,
    setApprovalStage,
    approverUser,
    setApproverUser,
    approverRole,
    setApproverRole,
    rejectionReason,
    setRejectionReason,
    showNewAgreementModal,
    setShowNewAgreementModal,
    showNewAdvanceModal,
    setShowNewAdvanceModal,
    showSettlementModal,
    setShowSettlementModal,
    newLoanForm,
    setNewLoanForm,
    simulationResult,
    setSimulationResult,
    newAgreementForm,
    setNewAgreementForm,
    newAdvanceForm,
    setNewAdvanceForm,
    settlementForm,
    setSettlementForm,
    paymentAmount,
    setPaymentAmount,
    selectedInstallmentId,
    setSelectedInstallmentId,
    payrollFolio,
    setPayrollFolio,
    handleSimulate,
    handleCreateLoan,
    handleOpenDetail,
    handleApproveLoan,
    handleRejectLoan,
    handleRecordPayment,
    handleCreateAgreement,
    handleCreateAdvance,
    handleApproveAdvance,
    handleRejectAdvance,
    handleExecuteSettlement,
  };
}
