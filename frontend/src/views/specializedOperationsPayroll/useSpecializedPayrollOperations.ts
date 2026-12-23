import { useState } from 'react';
import { api } from '../../api/client';
import {
  CreateOperatorSchoolPeriodRequest,
  CalculateCadetPayrollRequest,
  CreateCargoLashingPeriodRequest,
  CalculateCargoLashingPayrollRequest,
  UpsertProductivityBonusRequest,
  UpsertBenefitPackageRequest,
  UpsertFleetGroupDeductionRequest,
  CreateExtraordinaryReceiptRequest,
} from '../../types/modular-engine';

interface UseSpecializedPayrollOperationsProps {
  selectedCompanyId: number;
  selectedCadetPeriodId: number | null;
  selectedLashingPeriodId: number | null;
  setFeedbackMessage: (msg: { type: 'success' | 'error'; text: string } | null) => void;
  loadAllData: () => Promise<void>;
  handleCadetPeriodSelect: (periodId: number) => Promise<void>;
  handleLashingPeriodSelect: (periodId: number) => Promise<void>;
}

export function useSpecializedPayrollOperations({
  selectedCompanyId,
  selectedCadetPeriodId,
  selectedLashingPeriodId,
  setFeedbackMessage,
  loadAllData,
  handleCadetPeriodSelect,
  handleLashingPeriodSelect,
}: UseSpecializedPayrollOperationsProps) {
  const [soxSecurityTokenInput, setSoxSecurityTokenInput] = useState<string>('');

  // Cadet states
  const [isCadetPeriodModalOpen, setIsCadetPeriodModalOpen] = useState<boolean>(false);
  const [cadetPeriodForm, setCadetPeriodForm] = useState<CreateOperatorSchoolPeriodRequest>({
    fiscalYear: 2026,
    periodNumber: 2,
    periodName: '',
    startDate: '',
    endDate: '',
  });

  const [isCadetCalcModalOpen, setIsCadetCalcModalOpen] = useState<boolean>(false);
  const [cadetCalcForm, setCadetCalcForm] = useState<CalculateCadetPayrollRequest>({
    periodId: 0,
    operatorId: 0,
    operatorName: '',
    operatorEmployeeNumber: '',
    daysAttended: 0,
    daysAbsentUnjustified: 0,
    daysSuspended: 0,
    daysMedicalLeave: 0,
    simulatorEvaluationScore: 0,
    bankClabe: '',
  });

  // Lashing states
  const [isLashingPeriodModalOpen, setIsLashingPeriodModalOpen] = useState<boolean>(false);
  const [lashingPeriodForm, setLashingPeriodForm] = useState<CreateCargoLashingPeriodRequest>({
    fiscalYear: 2026,
    periodNumber: 2,
    periodName: '',
    startDate: '',
    endDate: '',
  });

  const [isLashingCalcModalOpen, setIsLashingCalcModalOpen] = useState<boolean>(false);
  const [lashingCalcForm, setLashingCalcForm] = useState<CalculateCargoLashingPayrollRequest>({
    periodId: 0,
    workerId: 0,
    workerName: '',
    employeeNumber: '',
    dayShiftsCompleted: 0,
    nightShiftsCompleted: 2,
    holidayShiftsCompleted: 0,
    hazmatLashingsCompleted: 0,
    bankClabe: '',
  });

  // Bonus states
  const [isBonusModalOpen, setIsBonusModalOpen] = useState<boolean>(false);
  const [bonusForm, setBonusForm] = useState<UpsertProductivityBonusRequest>({
    bonusCode: '',
    bonusName: '',
    positionCategory: '',
    calculationMetric: '',
    targetThreshold: 0,
    baseBonusAmount: 0,
    overachievementBonusAmount: 0,
    isTaxable: true,
    isActive: true,
  });

  // Benefit states
  const [isBenefitModalOpen, setIsBenefitModalOpen] = useState<boolean>(false);
  const [benefitForm, setBenefitForm] = useState<UpsertBenefitPackageRequest>({
    packageCode: '',
    packageName: '',
    applicableCategory: 'OPERATOR_FULL',
    groceryVoucherMonthlyAmount: 0,
    savingsFundEmployerMatchPercentage: 0,
    lifeInsuranceCoverageAmount: 0,
    transportationStipendDailyAmount: 0,
    majorMedicalInsuranceCoverage: 0,
    isActive: true,
  });

  // Deduction states
  const [isDeductionModalOpen, setIsDeductionModalOpen] = useState<boolean>(false);
  const [deductionForm, setDeductionForm] = useState<UpsertFleetGroupDeductionRequest>({
    deductionCode: '',
    deductionName: '',
    targetGroup: 'ALL_OPERATORS',
    deductionType: 'FIXED_AMOUNT',
    amountOrPercentage: 0,
    frequency: 'WEEKLY',
    satDeductionKey: '004',
    accountingAccountCode: '',
    requiresSoxTokenToModify: false,
    isActive: true,
    soxSecurityToken: '',
  });

  // Extraordinary states
  const [isExtraordinaryModalOpen, setIsExtraordinaryModalOpen] = useState<boolean>(false);
  const [extraordinaryForm, setExtraordinaryForm] = useState<CreateExtraordinaryReceiptRequest>({
    employeeId: 0,
    employeeName: '',
    employeeNumber: '',
    receiptType: '',
    linkedTripLiquidationId: 0,
    linkedLogbookId: undefined,
    totalPerceptions: 0,
    totalDeductions: 0,
    reasonDescription: '',
    soxSecurityToken: '',
  });

  // Handlers
  const handleCreateCadetPeriod = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      const newP = await api.specializedOperationsPayroll.createEscuelitaPeriod(selectedCompanyId, cadetPeriodForm);
      setFeedbackMessage({ type: 'success', text: `Periodo de Escuelita ${newP.periodFolio} creado exitosamente.` });
      setIsCadetPeriodModalOpen(false);
      await loadAllData();
      await handleCadetPeriodSelect(newP.id);
    } catch (err: any) {
      setFeedbackMessage({ type: 'error', text: err.message || 'Error al crear periodo de escuelita.' });
    }
  };

  const handleCalculateCadet = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!selectedCadetPeriodId) return;
    try {
      const rec = await api.specializedOperationsPayroll.calculateCadetPayroll(selectedCompanyId, {
        ...cadetCalcForm,
        periodId: selectedCadetPeriodId,
      });
      setFeedbackMessage({ type: 'success', text: `Recibo de cadete ${rec.operatorName} calculado: Neto $${rec.netPayment.toFixed(2)}` });
      setIsCadetCalcModalOpen(false);
      await handleCadetPeriodSelect(selectedCadetPeriodId);
      await loadAllData();
    } catch (err: any) {
      setFeedbackMessage({ type: 'error', text: err.message || 'Error al calcular nómina de cadete.' });
    }
  };

  const handleAuthorizeCadetPeriod = async () => {
    if (!selectedCadetPeriodId) return;
    try {
      await api.specializedOperationsPayroll.authorizeEscuelitaPeriod(selectedCompanyId, {
        periodId: selectedCadetPeriodId,
        soxSecurityToken: soxSecurityTokenInput,
      });
      setFeedbackMessage({ type: 'success', text: 'Periodo de Escuelita autorizado y firmado para dispersión bancaria.' });
      await handleCadetPeriodSelect(selectedCadetPeriodId);
      await loadAllData();
      setSoxSecurityTokenInput('');
    } catch (err: any) {
      setFeedbackMessage({ type: 'error', text: err.message || 'Error al autorizar periodo de escuelita.' });
    }
  };

  const handleCreateLashingPeriod = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      const newP = await api.specializedOperationsPayroll.createAmarradoresPeriod(selectedCompanyId, lashingPeriodForm);
      setFeedbackMessage({ type: 'success', text: `Periodo de Amarradores ${newP.periodFolio} creado con éxito.` });
      setIsLashingPeriodModalOpen(false);
      await loadAllData();
      await handleLashingPeriodSelect(newP.id);
    } catch (err: any) {
      setFeedbackMessage({ type: 'error', text: err.message || 'Error al crear periodo de amarradores.' });
    }
  };

  const handleCalculateLashing = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!selectedLashingPeriodId) return;
    try {
      const rec = await api.specializedOperationsPayroll.calculateLashingPayroll(selectedCompanyId, {
        ...lashingCalcForm,
        periodId: selectedLashingPeriodId,
      });
      setFeedbackMessage({ type: 'success', text: `Recibo de amarrador ${rec.workerName} calculado: Neto $${rec.netPayment.toFixed(2)}` });
      setIsLashingCalcModalOpen(false);
      await handleLashingPeriodSelect(selectedLashingPeriodId);
      await loadAllData();
    } catch (err: any) {
      setFeedbackMessage({ type: 'error', text: err.message || 'Error al calcular nómina de amarrador.' });
    }
  };

  const handleAuthorizeLashingPeriod = async () => {
    if (!selectedLashingPeriodId) return;
    try {
      await api.specializedOperationsPayroll.authorizeAmarradoresPeriod(selectedCompanyId, {
        periodId: selectedLashingPeriodId,
        soxSecurityToken: soxSecurityTokenInput,
      });
      setFeedbackMessage({ type: 'success', text: 'Periodo de Amarradores autorizado para dispersión bancaria.' });
      await handleLashingPeriodSelect(selectedLashingPeriodId);
      await loadAllData();
      setSoxSecurityTokenInput('');
    } catch (err: any) {
      setFeedbackMessage({ type: 'error', text: err.message || 'Error al autorizar periodo de amarradores.' });
    }
  };

  const handleSaveBonus = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      await api.specializedOperationsPayroll.upsertBonus(selectedCompanyId, bonusForm);
      setFeedbackMessage({ type: 'success', text: `Regla de bono ${bonusForm.bonusCode} guardada correctamente.` });
      setIsBonusModalOpen(false);
      await loadAllData();
    } catch (err: any) {
      setFeedbackMessage({ type: 'error', text: err.message || 'Error al guardar bono de productividad.' });
    }
  };

  const handleSaveBenefit = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      await api.specializedOperationsPayroll.upsertBenefit(selectedCompanyId, benefitForm);
      setFeedbackMessage({ type: 'success', text: `Paquete de prestaciones ${benefitForm.packageCode} guardado.` });
      setIsBenefitModalOpen(false);
      await loadAllData();
    } catch (err: any) {
      setFeedbackMessage({ type: 'error', text: err.message || 'Error al guardar prestaciones corporativas.' });
    }
  };

  const handleSaveDeduction = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      await api.specializedOperationsPayroll.upsertFleetDeduction(selectedCompanyId, deductionForm);
      setFeedbackMessage({ type: 'success', text: `Deducción grupal ${deductionForm.deductionCode} registrada.` });
      setIsDeductionModalOpen(false);
      await loadAllData();
    } catch (err: any) {
      setFeedbackMessage({ type: 'error', text: err.message || 'Error al guardar deducción masiva.' });
    }
  };

  const handleCreateExtraordinaryReceipt = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      const rec = await api.specializedOperationsPayroll.createExtraordinaryReceipt(selectedCompanyId, extraordinaryForm);
      setFeedbackMessage({ type: 'success', text: `Recibo extraordinario ${rec.receiptFolio} creado exitosamente.` });
      setIsExtraordinaryModalOpen(false);
      await loadAllData();
    } catch (err: any) {
      setFeedbackMessage({ type: 'error', text: err.message || 'Error al crear recibo extraordinario.' });
    }
  };

  const handleAuthorizeExtraordinaryReceipt = async (receiptId: number) => {
    try {
      const auth = await api.specializedOperationsPayroll.authorizeExtraordinaryReceipt(
        selectedCompanyId,
        receiptId,
        soxSecurityTokenInput
      );
      setFeedbackMessage({
        type: 'success',
        text: `Recibo ${auth.receiptFolio} autorizado con CFDI UUID ${auth.cfdiUuid?.substring(0, 8)}...`,
      });
      await loadAllData();
      setSoxSecurityTokenInput('');
    } catch (err: any) {
      setFeedbackMessage({ type: 'error', text: err.message || 'Error al autorizar recibo extraordinario.' });
    }
  };

  return {
    soxSecurityTokenInput,
    setSoxSecurityTokenInput,
    isCadetPeriodModalOpen,
    setIsCadetPeriodModalOpen,
    cadetPeriodForm,
    setCadetPeriodForm,
    isCadetCalcModalOpen,
    setIsCadetCalcModalOpen,
    cadetCalcForm,
    setCadetCalcForm,
    isLashingPeriodModalOpen,
    setIsLashingPeriodModalOpen,
    lashingPeriodForm,
    setLashingPeriodForm,
    isLashingCalcModalOpen,
    setIsLashingCalcModalOpen,
    lashingCalcForm,
    setLashingCalcForm,
    isBonusModalOpen,
    setIsBonusModalOpen,
    bonusForm,
    setBonusForm,
    isBenefitModalOpen,
    setIsBenefitModalOpen,
    benefitForm,
    setBenefitForm,
    isDeductionModalOpen,
    setIsDeductionModalOpen,
    deductionForm,
    setDeductionForm,
    isExtraordinaryModalOpen,
    setIsExtraordinaryModalOpen,
    extraordinaryForm,
    setExtraordinaryForm,
    handleCreateCadetPeriod,
    handleCalculateCadet,
    handleAuthorizeCadetPeriod,
    handleCreateLashingPeriod,
    handleCalculateLashing,
    handleAuthorizeLashingPeriod,
    handleSaveBonus,
    handleSaveBenefit,
    handleSaveDeduction,
    handleCreateExtraordinaryReceipt,
    handleAuthorizeExtraordinaryReceipt,
  };
}
