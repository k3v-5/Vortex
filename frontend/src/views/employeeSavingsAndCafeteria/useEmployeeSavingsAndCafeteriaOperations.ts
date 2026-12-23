import { useState } from 'react';
import { api } from '../../api/client';
import { useAuth } from '../../contexts/AuthContext';
import {
  CreateSavingsContributionRequest,
  CreateSavingsPeriodCycleRequest,
  EnrollAllEmployeesToSavingsCycleRequest,
  SavingsLoanApplicationDto,
  RequestSavingsLoanApplication,
  TripartiteApproveLoanRequest,
  RecordLoanPaymentRequest,
  CreateCafeteriaMenuItemRequest,
  IssueMealTicketRequest,
  CalculateOperatorAnnualDeductionRequest,
} from './employeeSavingsAndCafeteriaTypes';

export function useEmployeeSavingsAndCafeteriaOperations(
  selectedCompanyId: number,
  setFeedback: (fb: { message: string; type: 'success' | 'error' } | null) => void,
  loadData: () => Promise<void>
) {
  const { user } = useAuth();

  const [showContributionModal, setShowContributionModal] = useState<boolean>(false);
  const [showCycleModal, setShowCycleModal] = useState<boolean>(false);
  const [showEnrollAllModal, setShowEnrollAllModal] = useState<boolean>(false);
  const [showLoanModal, setShowLoanModal] = useState<boolean>(false);
  const [showApproveLoanModal, setShowApproveLoanModal] = useState<boolean>(false);
  const [showPaymentModal, setShowPaymentModal] = useState<boolean>(false);
  const [showMenuModal, setShowMenuModal] = useState<boolean>(false);
  const [showTicketModal, setShowTicketModal] = useState<boolean>(false);
  const [showConfirmTicketModal, setShowConfirmTicketModal] = useState<boolean>(false);
  const [showImssCalcModal, setShowImssCalcModal] = useState<boolean>(false);

  const [contributionForm, setContributionForm] = useState<CreateSavingsContributionRequest>({
    savingsAccountId: 0,
    employeeId: 0,
    contributionType: '',
    requestedAmount: 0,
    monthlySalary: 0,
    umaDailyValue: 0,
    notes: '',
  });

  const [cycleForm, setCycleForm] = useState<CreateSavingsPeriodCycleRequest>({
    cycleCode: '',
    cycleName: '',
    startDateUtc: '',
    endDateUtc: '',
    settlementDateUtc: '',
    maxMonthlySavingsAmount: 0,
    annualLoanInterestRatePercentage: 0,
    presidentUserId: 'USR_PRES',
    treasurerUserId: 'USR_TES',
    commissionerUserId: 'USR_COM',
    notes: '',
  });

  const [enrollForm, setEnrollForm] = useState<EnrollAllEmployeesToSavingsCycleRequest>({
    savingsCycleId: 0,
    defaultSavingsPercentage: 0,
    defaultFixedAmount: 0,
    savingsDeductionType: '',
  });

  const [loanForm, setLoanForm] = useState<RequestSavingsLoanApplication>({
    savingsAccountId: 0,
    employeeId: 0,
    principalAmount: 0,
    termInstallmentsCount: 0,
    deductionPeriodicity: '',
    loanType: 'ORDINARIO',
    notes: '',
  });

  const [selectedLoan, setSelectedLoan] = useState<SavingsLoanApplicationDto | null>(null);
  const [approveLoanForm, setApproveLoanForm] = useState<TripartiteApproveLoanRequest>({
    loanId: 0,
    approverRole: 'PRESIDENTE',
    approverUserId: 'USR_PRES',
    secretKey: 'VTX_SAVINGS_KEY',
    comments: '',
  });

  const [paymentForm, setPaymentForm] = useState<RecordLoanPaymentRequest>({
    loanId: 0,
    paymentAmount: 0,
    paymentSource: '',
    bankDepositReference: '',
    notes: '',
  });

  const [menuForm, setMenuForm] = useState<CreateCafeteriaMenuItemRequest>({
    itemCode: '',
    name: '',
    description: '',
    category: 'COMIDA',
    basePrice: 0,
    employerSubsidyPercentage: 0,
    displayOrder: 1,
  });

  const [ticketForm, setTicketForm] = useState<IssueMealTicketRequest>({
    employeeId: 0,
    isExternalGuest: false,
    externalGuestName: '',
    externalAuthorizedBy: '',
    menuItemId: 0,
    quantity: 0,
    currentUmaDaily: 108.57,
    diningHallLocation: '',
  });

  const [confirmTicketToken, setConfirmTicketToken] = useState<string>('');

  const [imssCalcForm, setImssCalcForm] = useState<CalculateOperatorAnnualDeductionRequest>({
    fiscalYear: 2026,
    employeeId: 0,
    totalDaysWorked: 0,
    dailyBaseWage: 0,
    dailyIntegratedWageSbc: 0,
    accumulatedSavingsWorker: 0,
    accumulatedCafeteriaWorker: 0,
    umaDaily: 108.57,
  });

  const handleCreateContribution = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      await api.savingsAndCafeteria.createContribution(contributionForm, selectedCompanyId);
      setFeedback({ message: 'Aportación registrada y calculada exitosamente conforme a LISR.', type: 'success' });
      setShowContributionModal(false);
      await loadData();
    } catch {
      setFeedback({ message: 'Error registrando aportación.', type: 'error' });
    }
  };

  const handleCreateCycle = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      await api.savingsAndCafeteria.createCycle(cycleForm, selectedCompanyId);
      setFeedback({ message: 'Periodo de caja de ahorro abierto exitosamente.', type: 'success' });
      setShowCycleModal(false);
      await loadData();
    } catch {
      setFeedback({ message: 'Error creando periodo de caja de ahorro.', type: 'error' });
    }
  };

  const handleEnrollAll = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      const res = await api.savingsAndCafeteria.enrollAllEmployees(enrollForm, selectedCompanyId);
      setFeedback({ message: `Afiliación masiva completada: ${res.enrolledCount} trabajadores dados de alta.`, type: 'success' });
      setShowEnrollAllModal(false);
      await loadData();
    } catch {
      setFeedback({ message: 'Error en afiliación masiva.', type: 'error' });
    }
  };

  const handleRequestLoan = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      await api.savingsAndCafeteria.requestLoan(loanForm, selectedCompanyId);
      setFeedback({ message: 'Solicitud de préstamo registrada y enviada a comité.', type: 'success' });
      setShowLoanModal(false);
      await loadData();
    } catch {
      setFeedback({ message: 'Error registrando solicitud de préstamo.', type: 'error' });
    }
  };

  const handleApproveLoan = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      await api.savingsAndCafeteria.tripartiteApproveLoan(approveLoanForm.loanId, approveLoanForm, selectedCompanyId);
      setFeedback({ message: 'Firma de comité registrada y validada con HMAC.', type: 'success' });
      setShowApproveLoanModal(false);
      await loadData();
    } catch {
      setFeedback({ message: 'Error dictaminando préstamo.', type: 'error' });
    }
  };

  const handleRecordPayment = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      await api.savingsAndCafeteria.recordLoanPayment(paymentForm.loanId, paymentForm, selectedCompanyId);
      setFeedback({ message: 'Abono a préstamo aplicado al saldo insoluto.', type: 'success' });
      setShowPaymentModal(false);
      await loadData();
    } catch {
      setFeedback({ message: 'Error registrando abono a préstamo.', type: 'error' });
    }
  };

  const handleCreateMenu = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      await api.savingsAndCafeteria.createMenuItem(menuForm, selectedCompanyId);
      setFeedback({ message: 'Platillo agregado al menú del comedor.', type: 'success' });
      setShowMenuModal(false);
      await loadData();
    } catch {
      setFeedback({ message: 'Error registrando menú de comedor.', type: 'error' });
    }
  };

  const handleIssueTicket = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      await api.savingsAndCafeteria.issueMealTicket(ticketForm, selectedCompanyId);
      setFeedback({ message: 'Boleto de comedor emitido con token QR seguro.', type: 'success' });
      setShowTicketModal(false);
      await loadData();
    } catch {
      setFeedback({ message: 'Error emitiendo boleto de comedor.', type: 'error' });
    }
  };

  const handleConfirmTicket = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      const diningHallLocation = prompt('Ubicación del comedor:') || '';
      if (!diningHallLocation) return;
      await api.savingsAndCafeteria.confirmMealTicket({
        ticketTokenOrQr: confirmTicketToken,
        confirmedBy: user?.fullName || user?.username || '',
        diningHallLocation,
      }, selectedCompanyId);
      setFeedback({ message: 'Consumo confirmado exitosamente. Token redimido.', type: 'success' });
      setShowConfirmTicketModal(false);
      setConfirmTicketToken('');
      await loadData();
    } catch {
      setFeedback({ message: 'Error confirmando consumo de ticket.', type: 'error' });
    }
  };

  const handleCalculateImss = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      await api.savingsAndCafeteria.calculateOperatorAnnualDeduction(imssCalcForm, selectedCompanyId);
      setFeedback({ message: 'Conciliación anual de previsión social y deducción IMSS calculada.', type: 'success' });
      setShowImssCalcModal(false);
      await loadData();
    } catch {
      setFeedback({ message: 'Error en cálculo de deducción anual.', type: 'error' });
    }
  };

  return {
    showContributionModal,
    setShowContributionModal,
    showCycleModal,
    setShowCycleModal,
    showEnrollAllModal,
    setShowEnrollAllModal,
    showLoanModal,
    setShowLoanModal,
    showApproveLoanModal,
    setShowApproveLoanModal,
    showPaymentModal,
    setShowPaymentModal,
    showMenuModal,
    setShowMenuModal,
    showTicketModal,
    setShowTicketModal,
    showConfirmTicketModal,
    setShowConfirmTicketModal,
    showImssCalcModal,
    setShowImssCalcModal,
    contributionForm,
    setContributionForm,
    cycleForm,
    setCycleForm,
    enrollForm,
    setEnrollForm,
    loanForm,
    setLoanForm,
    selectedLoan,
    setSelectedLoan,
    approveLoanForm,
    setApproveLoanForm,
    paymentForm,
    setPaymentForm,
    menuForm,
    setMenuForm,
    ticketForm,
    setTicketForm,
    confirmTicketToken,
    setConfirmTicketToken,
    imssCalcForm,
    setImssCalcForm,
    handleCreateContribution,
    handleCreateCycle,
    handleEnrollAll,
    handleRequestLoan,
    handleApproveLoan,
    handleRecordPayment,
    handleCreateMenu,
    handleIssueTicket,
    handleConfirmTicket,
    handleCalculateImss,
  };
}
