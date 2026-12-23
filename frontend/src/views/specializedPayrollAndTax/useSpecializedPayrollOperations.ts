import React from 'react';
import { api } from '../../api/client';
import {
  AdjustYearEndBonusRecordRequest,
  DisburseYearEndBonusBatchRequest,
  AdjustPtuRecordRequest,
  DisbursePtuBatchRequest,
  YearEndBonusCalculationDto,
  PtuProfitSharingCalculationDto
} from '../../types/modular-engine';
import { useSpecializedPayrollForms } from './useSpecializedPayrollForms';
import { SpecializedPayrollFeedback } from './specializedPayrollTypes';

interface SpecializedPayrollOperationsProps {
  selectedCompanyId: number;
  fiscalYearFilter: number;
  actorName: string;
  bonusRecords: YearEndBonusCalculationDto[];
  ptuRecords: PtuProfitSharingCalculationDto[];
  forms: ReturnType<typeof useSpecializedPayrollForms>;
  loadData: () => Promise<void>;
  setFeedbackMessage: (msg: SpecializedPayrollFeedback | null) => void;
}

export function useSpecializedPayrollOperations({
  selectedCompanyId,
  fiscalYearFilter,
  actorName,
  bonusRecords,
  ptuRecords,
  forms,
  loadData,
  setFeedbackMessage
}: SpecializedPayrollOperationsProps) {
  const handleCalculateBonusBatch = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      await api.specializedPayroll.calculateYearEndBonusBatch(selectedCompanyId, forms.calcBonusForm, actorName);
      setFeedbackMessage({ type: 'success', text: `Cálculo de aguinaldo para el ejercicio ${forms.calcBonusForm.fiscalYear} generado exitosamente.` });
      forms.setShowCalculateBonusModal(false);
      await loadData();
    } catch (err: unknown) {
      const msg = err instanceof Error ? err.message : 'Error en cálculo de aguinaldos';
      setFeedbackMessage({ type: 'error', text: msg });
    }
  };

  const handleAdjustBonusSubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!forms.selectedBonusRecord) return;
    try {
      const payload: AdjustYearEndBonusRecordRequest = {
        recordId: forms.selectedBonusRecord.id,
        daysWorkedInYear: forms.adjustBonusForm.daysWorked,
        dailySalary: forms.adjustBonusForm.dailySalary,
        nonFiscalBonusAmount: forms.adjustBonusForm.nonFiscalBonus,
        reason: forms.adjustBonusForm.reason
      };
      await api.specializedPayroll.adjustYearEndBonusRecord(selectedCompanyId, payload, actorName);
      setFeedbackMessage({ type: 'success', text: `Aguinaldo de ${forms.selectedBonusRecord.employeeFullName} ajustado correctamente.` });
      forms.setShowAdjustBonusModal(false);
      await loadData();
    } catch (err: unknown) {
      const msg = err instanceof Error ? err.message : 'Error al ajustar aguinaldo';
      setFeedbackMessage({ type: 'error', text: msg });
    }
  };

  const handleDisburseBonusSubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      const payload: DisburseYearEndBonusBatchRequest = {
        fiscalYear: fiscalYearFilter,
        recordIds: bonusRecords.map((b) => b.id),
        paymentMethod: forms.disburseBonusForm.paymentMethod,
        approvalToken: forms.disburseBonusForm.approvalToken || undefined
      };
      const res = await api.specializedPayroll.disburseYearEndBonusBatch(selectedCompanyId, payload, actorName);
      setFeedbackMessage({ type: 'success', text: `Dispersión autorizada para ${res.disbursedCount} recibos de aguinaldo.` });
      forms.setShowDisburseBonusModal(false);
      await loadData();
    } catch (err: unknown) {
      const msg = err instanceof Error ? err.message : 'Error al autorizar dispersión de aguinaldos';
      setFeedbackMessage({ type: 'error', text: msg });
    }
  };

  const handleCalculatePtuSubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      await api.specializedPayroll.calculatePtuBatch(selectedCompanyId, forms.calcPtuForm, actorName);
      setFeedbackMessage({ type: 'success', text: `Reparto de utilidades PTU ejercicio ${forms.calcPtuForm.fiscalYear} generado con éxito.` });
      forms.setShowCalculatePtuModal(false);
      await loadData();
    } catch (err: unknown) {
      const msg = err instanceof Error ? err.message : 'Error al calcular PTU';
      setFeedbackMessage({ type: 'error', text: msg });
    }
  };

  const handleAdjustPtuSubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!forms.selectedPtuRecord) return;
    try {
      const payload: AdjustPtuRecordRequest = {
        recordId: forms.selectedPtuRecord.id,
        daysWorkedInFiscalYear: forms.adjustPtuForm.daysWorked,
        annualAccruedSalary: forms.adjustPtuForm.annualSalary,
        reason: forms.adjustPtuForm.reason
      };
      await api.specializedPayroll.adjustPtuRecord(selectedCompanyId, payload, actorName);
      setFeedbackMessage({ type: 'success', text: `PTU de ${forms.selectedPtuRecord.employeeFullName} recalculado correctamente.` });
      forms.setShowAdjustPtuModal(false);
      await loadData();
    } catch (err: unknown) {
      const msg = err instanceof Error ? err.message : 'Error al ajustar PTU';
      setFeedbackMessage({ type: 'error', text: msg });
    }
  };

  const handleDisbursePtuSubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      const payload: DisbursePtuBatchRequest = {
        fiscalYear: fiscalYearFilter - 1,
        recordIds: ptuRecords.map((p) => p.id),
        approvalToken: forms.disbursePtuForm.approvalToken || undefined
      };
      const res = await api.specializedPayroll.disbursePtuBatch(selectedCompanyId, payload, actorName);
      setFeedbackMessage({ type: 'success', text: `Dispersión autorizada para ${res.disbursedCount} recibos de PTU.` });
      forms.setShowDisbursePtuModal(false);
      await loadData();
    } catch (err: unknown) {
      const msg = err instanceof Error ? err.message : 'Error al dispersar PTU';
      setFeedbackMessage({ type: 'error', text: msg });
    }
  };

  const handleRegisterAlimonySubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      await api.specializedPayroll.registerCourtOrderedAlimony(selectedCompanyId, forms.alimonyForm, actorName);
      setFeedbackMessage({ type: 'success', text: 'Orden judicial de pensión alimenticia registrada y programada en nómina.' });
      forms.setShowAlimonyModal(false);
      await loadData();
    } catch (err: unknown) {
      const msg = err instanceof Error ? err.message : 'Error al registrar pensión alimenticia';
      setFeedbackMessage({ type: 'error', text: msg });
    }
  };

  const handleRegisterFonacotCreditSubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      await api.specializedPayroll.registerFonacotCredit(selectedCompanyId, forms.fonacotCreditForm, actorName);
      setFeedbackMessage({ type: 'success', text: `Crédito FONACOT ${forms.fonacotCreditForm.creditNumber} registrado.` });
      forms.setShowFonacotCreditModal(false);
      await loadData();
    } catch (err: unknown) {
      const msg = err instanceof Error ? err.message : 'Error al registrar crédito FONACOT';
      setFeedbackMessage({ type: 'error', text: msg });
    }
  };

  const handleImportFonacotLayoutSubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      const res = await api.specializedPayroll.importFonacotLayoutBatch(selectedCompanyId, forms.fonacotImportForm, actorName);
      setFeedbackMessage({ type: 'success', text: `Cédula de confronta FONACOT importada (${res.discrepancyStatus}). Discrepancia: $${res.discrepancyAmount.toFixed(2)}.` });
      forms.setShowFonacotImportModal(false);
      await loadData();
    } catch (err: unknown) {
      const msg = err instanceof Error ? err.message : 'Error al importar cédula FONACOT';
      setFeedbackMessage({ type: 'error', text: msg });
    }
  };

  const handleCreateProvisionSubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      await api.specializedPayroll.createPayrollProvisionRule(selectedCompanyId, forms.provisionForm, actorName);
      setFeedbackMessage({ type: 'success', text: `Regla de provisión ${forms.provisionForm.name} creada.` });
      forms.setShowProvisionModal(false);
      await loadData();
    } catch (err: unknown) {
      const msg = err instanceof Error ? err.message : 'Error al registrar regla de provisión';
      setFeedbackMessage({ type: 'error', text: msg });
    }
  };

  const handleUpsertStateTaxSubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      await api.specializedPayroll.upsertStateTaxRate(selectedCompanyId, forms.stateTaxForm, actorName);
      setFeedbackMessage({ type: 'success', text: `Tasa de ISN para ${forms.stateTaxForm.stateName} guardada exitosamente.` });
      forms.setShowStateTaxModal(false);
      await loadData();
    } catch (err: unknown) {
      const msg = err instanceof Error ? err.message : 'Error al guardar tasa de ISN';
      setFeedbackMessage({ type: 'error', text: msg });
    }
  };

  return {
    handleCalculateBonusBatch,
    handleAdjustBonusSubmit,
    handleDisburseBonusSubmit,
    handleCalculatePtuSubmit,
    handleAdjustPtuSubmit,
    handleDisbursePtuSubmit,
    handleRegisterAlimonySubmit,
    handleRegisterFonacotCreditSubmit,
    handleImportFonacotLayoutSubmit,
    handleCreateProvisionSubmit,
    handleUpsertStateTaxSubmit
  };
}
