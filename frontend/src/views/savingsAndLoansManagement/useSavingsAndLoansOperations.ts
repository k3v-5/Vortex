import { useState } from 'react';
import { api } from '../../api/client';
import type {
  SavingsAndLoansLoanDto,
  SupplierCommercialAgreementDto,
} from './savingsAndLoansTypes';
import type { useSavingsAndLoansForms } from './useSavingsAndLoansForms';
import type { useSavingsAndLoansData } from './useSavingsAndLoansData';

interface UseSavingsAndLoansOperationsProps {
  selectedCompanyId: number;
  forms: ReturnType<typeof useSavingsAndLoansForms>;
  data: ReturnType<typeof useSavingsAndLoansData>;
}

export function useSavingsAndLoansOperations({
  selectedCompanyId,
  forms,
  data,
}: UseSavingsAndLoansOperationsProps) {
  const [actionLoading, setActionLoading] = useState<boolean>(false);

  const [isPeriodModalOpen, setIsPeriodModalOpen] = useState<boolean>(false);
  const [isEnrollModalOpen, setIsEnrollModalOpen] = useState<boolean>(false);
  const [isContributionModalOpen, setIsContributionModalOpen] = useState<boolean>(false);
  const [isLoanApplyModalOpen, setIsLoanApplyModalOpen] = useState<boolean>(false);
  const [isLoanAuthModalOpen, setIsLoanAuthModalOpen] = useState<boolean>(false);
  const [isLoanPaymentModalOpen, setIsLoanPaymentModalOpen] = useState<boolean>(false);
  const [isPaymentHistoryModalOpen, setIsPaymentHistoryModalOpen] = useState<boolean>(false);
  const [isSupportModalOpen, setIsSupportModalOpen] = useState<boolean>(false);
  const [isAgreementModalOpen, setIsAgreementModalOpen] = useState<boolean>(false);
  const [isRateModalOpen, setIsRateModalOpen] = useState<boolean>(false);

  const handleOpenLoanPayments = async (loan: SavingsAndLoansLoanDto) => {
    data.setError(null);
    try {
      await data.loadLoanPayments(loan.id);
      setIsPaymentHistoryModalOpen(true);
    } catch (err: any) {
      data.setError(err?.message || 'Error cargando amortizaciones');
    }
  };

  const handleOpenAgreementRates = async (agreement: SupplierCommercialAgreementDto) => {
    data.setError(null);
    try {
      await data.loadAgreementRates(agreement.id);
      forms.setRateForm(prev => ({ ...prev, agreementId: agreement.id }));
      setIsRateModalOpen(true);
    } catch (err: any) {
      data.setError(err?.message || 'Error cargando tarifas');
    }
  };

  const handleSavePeriod = async (e: React.FormEvent) => {
    e.preventDefault();
    data.setError(null);
    try {
      setActionLoading(true);
      await api.savingsAndLoans.savePeriod(forms.periodForm, selectedCompanyId);
      setIsPeriodModalOpen(false);
      await data.loadData();
    } catch (err: any) {
      data.setError(err?.message || 'Error guardando periodo');
    } finally {
      setActionLoading(false);
    }
  };

  const handleEnrollWorker = async (e: React.FormEvent) => {
    e.preventDefault();
    data.setError(null);
    try {
      setActionLoading(true);
      await api.savingsAndLoans.enrollWorker(forms.enrollForm, selectedCompanyId);
      setIsEnrollModalOpen(false);
      await data.loadData();
    } catch (err: any) {
      data.setError(err?.message || 'Error inscribiendo trabajador');
    } finally {
      setActionLoading(false);
    }
  };

  const handleRegisterContribution = async (e: React.FormEvent) => {
    e.preventDefault();
    data.setError(null);
    try {
      setActionLoading(true);
      await api.savingsAndLoans.registerContribution(forms.contributionForm, selectedCompanyId);
      setIsContributionModalOpen(false);
      await data.loadData();
    } catch (err: any) {
      data.setError(err?.message || 'Error registrando aportación');
    } finally {
      setActionLoading(false);
    }
  };

  const handleApplyLoan = async (e: React.FormEvent) => {
    e.preventDefault();
    data.setError(null);
    try {
      setActionLoading(true);
      await api.savingsAndLoans.applyLoan(forms.loanApplyForm, selectedCompanyId);
      setIsLoanApplyModalOpen(false);
      await data.loadData();
    } catch (err: any) {
      data.setError(err?.message || 'Error solicitando préstamo');
    } finally {
      setActionLoading(false);
    }
  };

  const handleAuthorizeLoan = async (e: React.FormEvent) => {
    e.preventDefault();
    data.setError(null);
    try {
      setActionLoading(true);
      await api.savingsAndLoans.authorizeLoan(forms.loanAuthForm, selectedCompanyId);
      setIsLoanAuthModalOpen(false);
      await data.loadData();
    } catch (err: any) {
      data.setError(err?.message || 'Error dictaminando préstamo');
    } finally {
      setActionLoading(false);
    }
  };

  const handleRegisterLoanPayment = async (e: React.FormEvent) => {
    e.preventDefault();
    data.setError(null);
    try {
      setActionLoading(true);
      await api.savingsAndLoans.registerLoanPayment(forms.loanPaymentForm, selectedCompanyId);
      setIsLoanPaymentModalOpen(false);
      if (data.selectedLoanId) {
        await data.loadLoanPayments(data.selectedLoanId);
      }
      await data.loadData();
    } catch (err: any) {
      data.setError(err?.message || 'Error registrando abono');
    } finally {
      setActionLoading(false);
    }
  };

  const handleSaveSupport = async (e: React.FormEvent) => {
    e.preventDefault();
    data.setError(null);
    try {
      setActionLoading(true);
      await api.savingsAndLoans.createEconomicSupport(forms.supportForm, selectedCompanyId);
      setIsSupportModalOpen(false);
      await data.loadData();
    } catch (err: any) {
      data.setError(err?.message || 'Error autorizando apoyo');
    } finally {
      setActionLoading(false);
    }
  };

  const handleSaveAgreement = async (e: React.FormEvent) => {
    e.preventDefault();
    data.setError(null);
    try {
      setActionLoading(true);
      await api.savingsAndLoans.saveSupplierAgreement(forms.agreementForm, selectedCompanyId);
      setIsAgreementModalOpen(false);
      await data.loadData();
    } catch (err: any) {
      data.setError(err?.message || 'Error guardando convenio');
    } finally {
      setActionLoading(false);
    }
  };

  const handleSaveRate = async (e: React.FormEvent) => {
    e.preventDefault();
    data.setError(null);
    try {
      setActionLoading(true);
      await api.savingsAndLoans.saveVehicleRate(forms.rateForm, selectedCompanyId);
      if (data.selectedAgreementId) {
        await data.loadAgreementRates(data.selectedAgreementId);
      }
      forms.setRateForm({
        id: null,
        agreementId: data.selectedAgreementId || 1,
        vehicleCategoryCode: '',
        vehicleCategoryName: '',
        agreedRate: 0,
        overtimeRatePerHour: 0,
        maneuverCost: 0,
        status: 'ACTIVO',
      });
    } catch (err: any) {
      data.setError(err?.message || 'Error guardando tarifa');
    } finally {
      setActionLoading(false);
    }
  };

  return {
    actionLoading,
    isPeriodModalOpen,
    setIsPeriodModalOpen,
    isEnrollModalOpen,
    setIsEnrollModalOpen,
    isContributionModalOpen,
    setIsContributionModalOpen,
    isLoanApplyModalOpen,
    setIsLoanApplyModalOpen,
    isLoanAuthModalOpen,
    setIsLoanAuthModalOpen,
    isLoanPaymentModalOpen,
    setIsLoanPaymentModalOpen,
    isPaymentHistoryModalOpen,
    setIsPaymentHistoryModalOpen,
    isSupportModalOpen,
    setIsSupportModalOpen,
    isAgreementModalOpen,
    setIsAgreementModalOpen,
    isRateModalOpen,
    setIsRateModalOpen,
    handleOpenLoanPayments,
    handleOpenAgreementRates,
    handleSavePeriod,
    handleEnrollWorker,
    handleRegisterContribution,
    handleApplyLoan,
    handleAuthorizeLoan,
    handleRegisterLoanPayment,
    handleSaveSupport,
    handleSaveAgreement,
    handleSaveRate,
  };
}
