import { useState } from 'react';
import type {
  CreateOrUpdateSavingsPeriodRequest,
  EnrollWorkerSavingsRequest,
  RegisterSavingsContributionRequest,
  ApplySavingsLoanRequest,
  AuthorizeSavingsLoanRequest,
  RegisterLoanPaymentRequest,
  CreateEconomicSupportRequest,
  CreateOrUpdateSupplierAgreementRequest,
  CreateOrUpdateVehicleRateRequest,
} from './savingsAndLoansTypes';

export function useSavingsAndLoansForms() {
  const currentYear = new Date().getFullYear();
  const currentMonth = new Date().getMonth() + 1;

  const [periodForm, setPeriodForm] = useState<CreateOrUpdateSavingsPeriodRequest>({
    id: null,
    periodCode: `PER-${currentYear}`,
    description: `Ejercicio Anual ${currentYear} Fondo y Caja de Ahorro`,
    startDate: `${currentYear}-01-01`,
    endDate: `${currentYear}-12-15`,
    settlementDate: `${currentYear}-12-18`,
    maxMonthlySavingsAmount: 0,
    annualInterestRate: 0,
    status: 'ACTIVO',
  });

  const [enrollForm, setEnrollForm] = useState<EnrollWorkerSavingsRequest>({
    id: null,
    savingsPeriodId: 0,
    workerId: 0,
    workerNumber: '',
    workerFullName: '',
    biweeklyContributionAmount: 0,
    workerSalary: 0,
    beneficiaryName: '',
    beneficiaryRelationship: '',
  });

  const [contributionForm, setContributionForm] = useState<RegisterSavingsContributionRequest>({
    accountId: 0,
    workerId: 0,
    contributionType: '',
    amount: 0,
    contributionDate: new Date().toISOString().slice(0, 10),
    payrollPeriodCode: `QNA-${currentMonth}-1`,
    notes: '',
  });

  const [loanApplyForm, setLoanApplyForm] = useState<ApplySavingsLoanRequest>({
    accountId: 0,
    workerId: 0,
    workerFullName: '',
    savingsPeriodId: 0,
    principalAmount: 0,
    numberOfInstallments: 0,
    loanType: 'ORDINARIO',
    notes: '',
  });

  const [loanAuthForm, setLoanAuthForm] = useState<AuthorizeSavingsLoanRequest>({
    loanId: 0,
    approve: true,
    authorizedBy: '',
    notes: '',
  });

  const [loanPaymentForm, setLoanPaymentForm] = useState<RegisterLoanPaymentRequest>({
    loanId: 0,
    workerId: 0,
    amountPaid: 0,
    paymentMethod: 'DESCUENTO_NOMINA',
    payrollPeriodCode: `QNA-${currentMonth}-1`,
    notes: '',
  });

  const [supportForm, setSupportForm] = useState<CreateEconomicSupportRequest>({
    id: null,
    supportCode: `APO-${currentYear}-001`,
    workerId: 0,
    workerFullName: '',
    supportType: 'FONDO_SINDICAL',
    totalAmountApproved: 0,
    monthlyRecoveryAmount: 650.0,
    isNonRefundable: false,
    approvedBy: '',
    justification: '',
  });

  const [agreementForm, setAgreementForm] = useState<CreateOrUpdateSupplierAgreementRequest>({
    id: null,
    agreementCode: `CNV-PROV-${currentYear}-01`,
    supplierId: 0,
    supplierName: '',
    startDate: `${currentYear}-01-01`,
    endDate: `${currentYear}-12-31`,
    currency: 'MXN',
    exchangeRate: 1.0,
    discountPercent: 0,
    creditDays: 30,
    category: 'REFACCIONES_LLANTAS',
    status: 'VIGENTE',
    notes: '',
  });

  const [rateForm, setRateForm] = useState<CreateOrUpdateVehicleRateRequest>({
    id: null,
    agreementId: 0,
    vehicleCategoryCode: '',
    vehicleCategoryName: '',
    agreedRate: 0,
    overtimeRatePerHour: 0,
    maneuverCost: 0,
    status: 'ACTIVO',
  });

  return {
    periodForm,
    setPeriodForm,
    enrollForm,
    setEnrollForm,
    contributionForm,
    setContributionForm,
    loanApplyForm,
    setLoanApplyForm,
    loanAuthForm,
    setLoanAuthForm,
    loanPaymentForm,
    setLoanPaymentForm,
    supportForm,
    setSupportForm,
    agreementForm,
    setAgreementForm,
    rateForm,
    setRateForm,
  };
}
