import { useState } from 'react';
import {
  CalculateYearEndBonusRequest,
  CalculatePtuBatchRequest,
  RegisterCourtOrderedAlimonyRequest,
  RegisterFonacotCreditRequest,
  ImportFonacotLayoutBatchRequest,
  CreatePayrollProvisionRuleRequest,
  UpsertStatePayrollTaxRateRequest,
  YearEndBonusCalculationDto,
  PtuProfitSharingCalculationDto
} from '../../types/modular-engine';
import {
  AdjustBonusFormState,
  DisburseBonusFormState,
  AdjustPtuFormState,
  DisbursePtuFormState
} from './specializedPayrollTypes';

export function useSpecializedPayrollForms() {
  const [showCalculateBonusModal, setShowCalculateBonusModal] = useState<boolean>(false);
  const [showAdjustBonusModal, setShowAdjustBonusModal] = useState<boolean>(false);
  const [selectedBonusRecord, setSelectedBonusRecord] = useState<YearEndBonusCalculationDto | null>(null);
  const [showDisburseBonusModal, setShowDisburseBonusModal] = useState<boolean>(false);

  const [showCalculatePtuModal, setShowCalculatePtuModal] = useState<boolean>(false);
  const [showAdjustPtuModal, setShowAdjustPtuModal] = useState<boolean>(false);
  const [selectedPtuRecord, setSelectedPtuRecord] = useState<PtuProfitSharingCalculationDto | null>(null);
  const [showDisbursePtuModal, setShowDisbursePtuModal] = useState<boolean>(false);

  const [showAlimonyModal, setShowAlimonyModal] = useState<boolean>(false);
  const [showFonacotCreditModal, setShowFonacotCreditModal] = useState<boolean>(false);
  const [showFonacotImportModal, setShowFonacotImportModal] = useState<boolean>(false);
  const [showProvisionModal, setShowProvisionModal] = useState<boolean>(false);
  const [showStateTaxModal, setShowStateTaxModal] = useState<boolean>(false);

  const [calcBonusForm, setCalcBonusForm] = useState<CalculateYearEndBonusRequest>({
    fiscalYear: 2026,
    notes: ''
  });

  const [adjustBonusForm, setAdjustBonusForm] = useState<AdjustBonusFormState>({
    daysWorked: 365,
    dailySalary: 850,
    nonFiscalBonus: 0,
    reason: ''
  });

  const [disburseBonusForm, setDisburseBonusForm] = useState<DisburseBonusFormState>({
    paymentMethod: 'SPEI',
    approvalToken: ''
  });

  const [calcPtuForm, setCalcPtuForm] = useState<CalculatePtuBatchRequest>({
    fiscalYear: 2025,
    totalDistributablePtuAmount: 0,
    notes: ''
  });

  const [adjustPtuForm, setAdjustPtuForm] = useState<AdjustPtuFormState>({
    daysWorked: 350,
    annualSalary: 280000,
    reason: ''
  });

  const [disbursePtuForm, setDisbursePtuForm] = useState<DisbursePtuFormState>({
    approvalToken: ''
  });

  const [alimonyForm, setAlimonyForm] = useState<RegisterCourtOrderedAlimonyRequest>({
    employeeId: 0,
    courtOrderNumber: '',
    familyCourtName: '',
    beneficiaryName: '',
    discountType: 'PORCENTAJE',
    discountPercentage: 0,
    fixedDiscountAmount: 0.00,
    applyToOrdinaries: true,
    applyToBonusAndPtu: true,
    payInCash: false,
    beneficiaryBankName: '',
    beneficiaryAccountNumber: '',
    beneficiaryClabe: '',
    observations: '',
    approvalToken: ''
  });

  const [fonacotCreditForm, setFonacotCreditForm] = useState<RegisterFonacotCreditRequest>({
    employeeId: 0,
    creditNumber: '',
    monthlyRetentionAmount: 0,
    totalCreditAmount: 0,
    totalTermsMonths: 24,
    remarks: ''
  });

  const [fonacotImportForm, setFonacotImportForm] = useState<ImportFonacotLayoutBatchRequest>({
    year: 2026,
    month: 10,
    fileName: '',
    totalBilledByFonacot: 0,
    totalCreditsCount: 0
  });

  const [provisionForm, setProvisionForm] = useState<CreatePayrollProvisionRuleRequest>({
    provisionCode: '',
    name: '',
    description: '',
    monthlyAccrualPercentage: 1.50,
    accountingAccountCode: '',
    liabilityAccountCode: '',
    departmentScope: 'OPERACIONES',
    autoGenerateMonthlyLedgerPolicy: true
  });

  const [stateTaxForm, setStateTaxForm] = useState<UpsertStatePayrollTaxRateRequest>({
    stateCode: '',
    stateName: '',
    taxRatePercentage: 0,
    appliesToBonuses: true,
    appliesToOvertime: true,
    appliesToFoodVouchersExempt: false,
    monthlyEstimatedBase: 0
  });

  const openAdjustBonus = (record: YearEndBonusCalculationDto) => {
    setSelectedBonusRecord(record);
    setAdjustBonusForm({
      daysWorked: record.daysWorkedInYear,
      dailySalary: record.dailySalary,
      nonFiscalBonus: record.nonFiscalBonusAmount,
      reason: 'Ajuste de días y compensación extraordinaria'
    });
    setShowAdjustBonusModal(true);
  };

  const openAdjustPtu = (record: PtuProfitSharingCalculationDto) => {
    setSelectedPtuRecord(record);
    setAdjustPtuForm({
      daysWorked: record.daysWorkedInFiscalYear,
      annualSalary: record.annualAccruedSalary,
      reason: 'Ajuste de días trabajados reconocidos'
    });
    setShowAdjustPtuModal(true);
  };

  return {
    showCalculateBonusModal,
    setShowCalculateBonusModal,
    showAdjustBonusModal,
    setShowAdjustBonusModal,
    selectedBonusRecord,
    setSelectedBonusRecord,
    showDisburseBonusModal,
    setShowDisburseBonusModal,
    showCalculatePtuModal,
    setShowCalculatePtuModal,
    showAdjustPtuModal,
    setShowAdjustPtuModal,
    selectedPtuRecord,
    setSelectedPtuRecord,
    showDisbursePtuModal,
    setShowDisbursePtuModal,
    showAlimonyModal,
    setShowAlimonyModal,
    showFonacotCreditModal,
    setShowFonacotCreditModal,
    showFonacotImportModal,
    setShowFonacotImportModal,
    showProvisionModal,
    setShowProvisionModal,
    showStateTaxModal,
    setShowStateTaxModal,
    calcBonusForm,
    setCalcBonusForm,
    adjustBonusForm,
    setAdjustBonusForm,
    disburseBonusForm,
    setDisburseBonusForm,
    calcPtuForm,
    setCalcPtuForm,
    adjustPtuForm,
    setAdjustPtuForm,
    disbursePtuForm,
    setDisbursePtuForm,
    alimonyForm,
    setAlimonyForm,
    fonacotCreditForm,
    setFonacotCreditForm,
    fonacotImportForm,
    setFonacotImportForm,
    provisionForm,
    setProvisionForm,
    stateTaxForm,
    setStateTaxForm,
    openAdjustBonus,
    openAdjustPtu
  };
}
