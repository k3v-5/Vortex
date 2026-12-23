import React, { useState } from 'react';
import { api } from '../../api/client';
import {
  CreateSavingsFundCycleDto,
  EmployeeSavingsAccountDto,
  EnrollEmployeeSavingsAccountDto,
  SavingsBeneficiaryDto,
  CreateSavingsBeneficiaryDto,
  CreateSavingsContributionDto,
  SavingsLoanDto,
  RequestSavingsLoanDto,
  AuthorizeSavingsLoanDto,
  DisburseSavingsLoanDto,
  SavingsLoanPaymentDto,
  RecordSavingsLoanPaymentDto,
} from './employeeSavingsFundTypes';

interface OperationsParams {
  selectedCompanyId: number;
  currentUser?: string;
  loadData: () => Promise<void>;
  setLoading: (loading: boolean) => void;
  setErrorMsg: (msg: string | null) => void;
  setSuccessMsg: (msg: string | null) => void;
  setBeneficiaries: (bens: SavingsBeneficiaryDto[]) => void;
  selectedAccountForBeneficiaries: EmployeeSavingsAccountDto | null;
  setSelectedAccountForBeneficiaries: (acc: EmployeeSavingsAccountDto | null) => void;
  selectedLoan: SavingsLoanDto | null;
  setSelectedLoan: (loan: SavingsLoanDto | null) => void;
  setSelectedLoanForPayments: (loan: SavingsLoanDto | null) => void;
  setLoanPayments: (pmts: SavingsLoanPaymentDto[]) => void;
}

export function useEmployeeSavingsFundOperations({
  selectedCompanyId,
  currentUser,
  loadData,
  setLoading,
  setErrorMsg,
  setSuccessMsg,
  setBeneficiaries,
  selectedAccountForBeneficiaries,
  setSelectedAccountForBeneficiaries,
  selectedLoan,
  setSelectedLoan,
  setSelectedLoanForPayments,
  setLoanPayments,
}: OperationsParams) {
  const [showCreateCycleModal, setShowCreateCycleModal] = useState<boolean>(false);
  const [showEnrollAccountModal, setShowEnrollAccountModal] = useState<boolean>(false);
  const [showBeneficiariesModal, setShowBeneficiariesModal] = useState<boolean>(false);
  const [showAddBeneficiaryModal, setShowAddBeneficiaryModal] = useState<boolean>(false);
  const [showAddContributionModal, setShowAddContributionModal] = useState<boolean>(false);
  const [showRequestLoanModal, setShowRequestLoanModal] = useState<boolean>(false);
  const [showAuthorizeLoanModal, setShowAuthorizeLoanModal] = useState<boolean>(false);
  const [showDisburseLoanModal, setShowDisburseLoanModal] = useState<boolean>(false);
  const [showLoanPaymentsModal, setShowLoanPaymentsModal] = useState<boolean>(false);
  const [showRecordPaymentModal, setShowRecordPaymentModal] = useState<boolean>(false);

  const [cycleForm, setCycleForm] = useState<CreateSavingsFundCycleDto>({
    cycleCode: '',
    cycleName: '',
    startDateUtc: new Date().toISOString().substring(0, 10),
    endDateUtc: new Date(new Date().setMonth(new Date().getMonth() + 11)).toISOString().substring(0, 10),
    settlementDateUtc: new Date(new Date().setMonth(new Date().getMonth() + 12)).toISOString().substring(0, 10),
    maxMonthlySavingsAmount: 0,
    annualLoanInterestRatePercentage: 0,
    presidentUserId: '',
    treasurerUserId: '',
    commissionerUserId: '',
    notes: '',
  });

  const [accountForm, setAccountForm] = useState<EnrollEmployeeSavingsAccountDto>({
    employeeId: 0,
    employeeFullName: '',
    employeeRfc: '',
    employeePosition: '',
    savingsCycleId: 0,
    savingsDeductionType: '',
    scheduledDeductionAmount: 0,
    notes: '',
  });

  const [beneficiaryForm, setBeneficiaryForm] = useState<CreateSavingsBeneficiaryDto>({
    savingsAccountId: 0,
    fullName: '',
    relationship: 'CONYUGE',
    age: 0,
    allocationPercentage: 0,
    contactPhone: '',
  });

  const [contributionForm, setContributionForm] = useState<CreateSavingsContributionDto>({
    savingsAccountId: 0,
    employeeId: 0,
    contributionType: '',
    contributionAmount: 0,
    paymentModule: 'NOMINA',
    payrollReceiptFolio: '',
    settlementFolio: '',
    notes: '',
  });

  const [loanForm, setLoanForm] = useState<RequestSavingsLoanDto>({
    savingsAccountId: 0,
    employeeId: 0,
    employeeFullName: '',
    principalAmount: 0,
    termInstallmentsCount: 0,
    deductionPeriodicity: '',
    loanType: 'ORDINARIO',
    notes: '',
  });

  const [authForm, setAuthForm] = useState<AuthorizeSavingsLoanDto>({
    committeeRole: 'PRESIDENTE',
    approverUserId: currentUser || 'PRESIDENTE_DIR',
    decision: 'APROBADO',
    rejectionReason: '',
  });

  const [disburseForm, setDisburseForm] = useState<DisburseSavingsLoanDto>({
    disbursementMethod: 'SPEI_BANCARIO',
    bankAccountOrFolio: '',
  });

  const [paymentForm, setPaymentForm] = useState<RecordSavingsLoanPaymentDto>({
    savingsLoanId: 0,
    principalAmount: 0,
    interestAmount: 0,
    paymentSource: '',
    bankDepositReference: '',
    payrollFolio: '',
    settlementFolio: '',
    notes: '',
  });

  const handleCreateCycle = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      setLoading(true);
      await api.createSavingsCycle(cycleForm, selectedCompanyId);
      setSuccessMsg(`Ciclo ${cycleForm.cycleCode} aperturado exitosamente.`);
      setShowCreateCycleModal(false);
      await loadData();
    } catch (err: any) {
      setErrorMsg(err.message || 'Error al registrar ciclo de ahorro.');
    } finally {
      setLoading(false);
    }
  };

  const handleEnrollAccount = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      setLoading(true);
      await api.enrollSavingsAccount(accountForm, selectedCompanyId);
      setSuccessMsg(`Cuenta de ahorro aperturada para ${accountForm.employeeFullName}.`);
      setShowEnrollAccountModal(false);
      await loadData();
    } catch (err: any) {
      setErrorMsg(err.message || 'Error al inscribir cuenta de ahorro.');
    } finally {
      setLoading(false);
    }
  };

  const handleOpenBeneficiaries = async (account: EmployeeSavingsAccountDto) => {
    try {
      setSelectedAccountForBeneficiaries(account);
      setBeneficiaryForm((prev) => ({ ...prev, savingsAccountId: account.id }));
      const bens = await api.getSavingsBeneficiaries(account.id, selectedCompanyId);
      setBeneficiaries(bens);
      setShowBeneficiariesModal(true);
    } catch (err: any) {
      setErrorMsg(err.message || 'Error al cargar beneficiarios de la cuenta.');
    }
  };

  const handleAddBeneficiary = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      if (!selectedAccountForBeneficiaries) return;
      setLoading(true);
      await api.createSavingsBeneficiary(beneficiaryForm, selectedCompanyId);
      setSuccessMsg(`Beneficiario ${beneficiaryForm.fullName} registrado.`);
      setShowAddBeneficiaryModal(false);
      const bens = await api.getSavingsBeneficiaries(selectedAccountForBeneficiaries.id, selectedCompanyId);
      setBeneficiaries(bens);
    } catch (err: any) {
      setErrorMsg(err.message || 'Error al registrar beneficiario.');
    } finally {
      setLoading(false);
    }
  };

  const handleRemoveBeneficiary = async (id: number) => {
    try {
      if (!selectedAccountForBeneficiaries) return;
      setLoading(true);
      await api.removeSavingsBeneficiary(id, selectedCompanyId);
      setSuccessMsg('Beneficiario revocado exitosamente.');
      const bens = await api.getSavingsBeneficiaries(selectedAccountForBeneficiaries.id, selectedCompanyId);
      setBeneficiaries(bens);
    } catch (err: any) {
      setErrorMsg(err.message || 'Error al revocar beneficiario.');
    } finally {
      setLoading(false);
    }
  };

  const handleAddContribution = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      setLoading(true);
      await api.createSavingsContribution(contributionForm, selectedCompanyId);
      setSuccessMsg(`Aportación por $${contributionForm.contributionAmount.toLocaleString('es-MX')} registrada correctamente.`);
      setShowAddContributionModal(false);
      await loadData();
    } catch (err: any) {
      setErrorMsg(err.message || 'Error al registrar aportación.');
    } finally {
      setLoading(false);
    }
  };

  const handleRequestLoan = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      setLoading(true);
      await api.requestSavingsLoan(loanForm, selectedCompanyId);
      setSuccessMsg(`Solicitud de préstamo por $${loanForm.principalAmount.toLocaleString('es-MX')} enviada a revisión.`);
      setShowRequestLoanModal(false);
      await loadData();
    } catch (err: any) {
      setErrorMsg(err.message || 'Error al solicitar préstamo.');
    } finally {
      setLoading(false);
    }
  };

  const handleOpenAuthorizeLoan = (loan: SavingsLoanDto) => {
    setSelectedLoan(loan);
    setAuthForm({
      committeeRole: 'PRESIDENTE',
      approverUserId: currentUser || 'PRESIDENTE_DIR',
      decision: 'APROBADO',
      rejectionReason: '',
    });
    setShowAuthorizeLoanModal(true);
  };

  const handleAuthorizeLoan = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      if (!selectedLoan) return;
      setLoading(true);
      await api.authorizeSavingsLoan(selectedLoan.id, authForm, selectedCompanyId);
      setSuccessMsg(`Firma de ${authForm.committeeRole} asentada correctamente en el préstamo ${selectedLoan.loanFolio}.`);
      setShowAuthorizeLoanModal(false);
      await loadData();
    } catch (err: any) {
      setErrorMsg(err.message || 'Error al asentar dictamen del comité.');
    } finally {
      setLoading(false);
    }
  };

  const handleOpenDisburseLoan = (loan: SavingsLoanDto) => {
    setSelectedLoan(loan);
    setDisburseForm({
      disbursementMethod: 'SPEI_BANCARIO',
      bankAccountOrFolio: '',
    });
    setShowDisburseLoanModal(true);
  };

  const handleDisburseLoan = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      if (!selectedLoan) return;
      setLoading(true);
      await api.disburseSavingsLoan(selectedLoan.id, disburseForm, selectedCompanyId);
      setSuccessMsg(`Préstamo ${selectedLoan.loanFolio} dispersado exitosamente.`);
      setShowDisburseLoanModal(false);
      await loadData();
    } catch (err: any) {
      setErrorMsg(err.message || 'Error al dispersar préstamo.');
    } finally {
      setLoading(false);
    }
  };

  const handleOpenLoanPayments = async (loan: SavingsLoanDto) => {
    try {
      setSelectedLoanForPayments(loan);
      const pmts = await api.getSavingsLoanPayments(loan.id, selectedCompanyId);
      setLoanPayments(pmts);
      setShowLoanPaymentsModal(true);
    } catch (err: any) {
      setErrorMsg(err.message || 'Error al cargar pagos del préstamo.');
    }
  };

  const handleOpenRecordPayment = (loan: SavingsLoanDto) => {
    setSelectedLoan(loan);
    const capitalAmt = Math.round((loan.installmentAmount * 0.9) * 100) / 100;
    const interestAmt = Math.round((loan.installmentAmount - capitalAmt) * 100) / 100;
    setPaymentForm({
      savingsLoanId: loan.id,
      principalAmount: capitalAmt,
      interestAmount: interestAmt,
      paymentSource: 'DESCUENTO_NOMINA',
      bankDepositReference: '',
      payrollFolio: 'NOM-2026-20',
      settlementFolio: '',
      notes: 'Descuento vía nómina',
    });
    setShowRecordPaymentModal(true);
  };

  const handleRecordPayment = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      setLoading(true);
      await api.recordSavingsLoanPayment(paymentForm, selectedCompanyId);
      setSuccessMsg('Abono a préstamo registrado exitosamente.');
      setShowRecordPaymentModal(false);
      await loadData();
    } catch (err: any) {
      setErrorMsg(err.message || 'Error al amortizar préstamo.');
    } finally {
      setLoading(false);
    }
  };

  return {
    showCreateCycleModal,
    setShowCreateCycleModal,
    showEnrollAccountModal,
    setShowEnrollAccountModal,
    showBeneficiariesModal,
    setShowBeneficiariesModal,
    showAddBeneficiaryModal,
    setShowAddBeneficiaryModal,
    showAddContributionModal,
    setShowAddContributionModal,
    showRequestLoanModal,
    setShowRequestLoanModal,
    showAuthorizeLoanModal,
    setShowAuthorizeLoanModal,
    showDisburseLoanModal,
    setShowDisburseLoanModal,
    showLoanPaymentsModal,
    setShowLoanPaymentsModal,
    showRecordPaymentModal,
    setShowRecordPaymentModal,
    cycleForm,
    setCycleForm,
    accountForm,
    setAccountForm,
    beneficiaryForm,
    setBeneficiaryForm,
    contributionForm,
    setContributionForm,
    loanForm,
    setLoanForm,
    authForm,
    setAuthForm,
    disburseForm,
    setDisburseForm,
    paymentForm,
    setPaymentForm,
    handleCreateCycle,
    handleEnrollAccount,
    handleOpenBeneficiaries,
    handleAddBeneficiary,
    handleRemoveBeneficiary,
    handleAddContribution,
    handleRequestLoan,
    handleOpenAuthorizeLoan,
    handleAuthorizeLoan,
    handleOpenDisburseLoan,
    handleDisburseLoan,
    handleOpenLoanPayments,
    handleOpenRecordPayment,
    handleRecordPayment,
  };
}
