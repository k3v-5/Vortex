import React from 'react';
import {
  VortexModal,
  VortexInput,
  VortexSelect,
  VortexTextarea,
  VortexButton,
 useVortexI18n, } from '../../components/vortex';
import { usePayrollCompensationOperations } from './usePayrollCompensationOperations';

interface PayrollCompensationBonusAndSeveranceModalsProps {
  ops: ReturnType<typeof usePayrollCompensationOperations>;
}

export const PayrollCompensationBonusAndSeveranceModals: React.FC<PayrollCompensationBonusAndSeveranceModalsProps> = ({ ops }) => {
  const { t } = useVortexI18n();
  const {
    showCalcBonusModal,
    setShowCalcBonusModal,
    calcBonusForm,
    setCalcBonusForm,
    handleCalculateBonusBatch,
    showAdjustReceiptModal,
    setShowAdjustReceiptModal,
    selectedReceipt,
    adjustReceiptForm,
    setAdjustReceiptForm,
    handleAdjustReceipt,
    showCalcSeveranceModal,
    setShowCalcSeveranceModal,
    calcSeveranceForm,
    setCalcSeveranceForm,
    handleCalculateSeverance,
    showApproveSeveranceModal,
    setShowApproveSeveranceModal,
    selectedSettlement,
    approveSeveranceForm,
    setApproveSeveranceForm,
    handleApproveSeverance,
    showDisperseSeveranceModal,
    setShowDisperseSeveranceModal,
    disperseSeveranceForm,
    setDisperseSeveranceForm,
    handleDisperseSeverance,
  } = ops;

  return (
    <>
      <VortexModal
        isOpen={showCalcBonusModal}
        onClose={() => setShowCalcBonusModal(false)}
        title={t('Calcular Lote de Aguinaldo Anual')}
        maxWidthClass="max-w-2xl"
      >
        <div className="space-y-4 text-xs">
          <div>
            <label className="block text-[var(--vtx-textSecondary)] mb-1">{t('Ejercicio Fiscal')}</label>
            <VortexInput
              type="number"
              value={calcBonusForm.fiscalYear}
              onChange={(val) => setCalcBonusForm({ ...calcBonusForm, fiscalYear: parseInt(val) || 2026 })}
            />
          </div>
          <div>
            <label className="block text-[var(--vtx-textSecondary)] mb-1">Tipo de Cálculo</label>
            <VortexSelect
              value={calcBonusForm.calculationType}
              onChange={(val) => setCalcBonusForm({ ...calcBonusForm, calculationType: parseInt(val) || 1 })}
              options={[
                { value: 1, label: 'Fiscal Estándar (Art. 87 LFT / Art. 93 Exento 30 UMAs)' },
                { value: 2, label: 'Complementario Previsión Social (No Fiscal)' },
              ]}
            />
          </div>
          <div>
            <label className="block text-[var(--vtx-textSecondary)] mb-1">Fecha de Corte de Días Trabajados</label>
            <VortexInput
              type="date"
              value={calcBonusForm.cutoffDate}
              onChange={(val) => setCalcBonusForm({ ...calcBonusForm, cutoffDate: val })}
            />
          </div>
          <div>
            <label className="block text-[var(--vtx-textSecondary)] mb-1">Notas u Observaciones del Lote</label>
            <VortexTextarea
              value={calcBonusForm.notes || ''}
              onChange={(val) => setCalcBonusForm({ ...calcBonusForm, notes: val })}
              rows={2}
            />
          </div>
          <div className="flex justify-end gap-2 pt-2">
            <VortexButton variant="secondary" onClick={() => setShowCalcBonusModal(false)}>{t('Cancelar')}</VortexButton>
            <VortexButton variant="primary" onClick={handleCalculateBonusBatch}>Calcular Proyección</VortexButton>
          </div>
        </div>
      </VortexModal>

      <VortexModal
        isOpen={showAdjustReceiptModal}
        onClose={() => setShowAdjustReceiptModal(false)}
        title={`Ajuste Extraordinario: ${selectedReceipt?.employeeName || ''}`}
        maxWidthClass="max-w-2xl"
      >
        <div className="space-y-4 text-xs">
          <div>
            <label className="block text-[var(--vtx-textSecondary)] mb-1">Importe de Ajuste ($ MXN)</label>
            <VortexInput
              type="number"
              value={adjustReceiptForm.amount}
              onChange={(val) => setAdjustReceiptForm({ ...adjustReceiptForm, amount: parseFloat(val) || 0 })}
            />
          </div>
          <div>
            <label className="block text-[var(--vtx-textSecondary)] mb-1">Motivo o Justificación del Ajuste</label>
            <VortexInput
              value={adjustReceiptForm.reason}
              onChange={(val) => setAdjustReceiptForm({ ...adjustReceiptForm, reason: val })}
              placeholder={t('Ej. Gratificación por puntualidad o regularización de incapacidad')}
            />
          </div>
          <div className="flex justify-end gap-2 pt-2">
            <VortexButton variant="secondary" onClick={() => setShowAdjustReceiptModal(false)}>{t('Cancelar')}</VortexButton>
            <VortexButton variant="primary" onClick={handleAdjustReceipt}>Aplicar Ajuste</VortexButton>
          </div>
        </div>
      </VortexModal>

      <VortexModal
        isOpen={showCalcSeveranceModal}
        onClose={() => setShowCalcSeveranceModal(false)}
        title={t('Cálculo de Finiquito / Liquidación Laboral')}
        maxWidthClass="max-w-4xl"
      >
        <div className="grid grid-cols-1 sm:grid-cols-2 gap-4 text-xs">
          <div>
            <label className="block text-[var(--vtx-textSecondary)] mb-1">{t('Colaborador')}</label>
            <VortexInput
              value={calcSeveranceForm.employeeName}
              onChange={(val) => setCalcSeveranceForm({ ...calcSeveranceForm, employeeName: val })}
            />
          </div>
          <div>
            <label className="block text-[var(--vtx-textSecondary)] mb-1">Clave de Empleado</label>
            <VortexInput
              value={calcSeveranceForm.employeeNumber}
              onChange={(val) => setCalcSeveranceForm({ ...calcSeveranceForm, employeeNumber: val })}
            />
          </div>
          <div>
            <label className="block text-[var(--vtx-textSecondary)] mb-1">Fecha de Ingreso</label>
            <VortexInput
              type="date"
              value={calcSeveranceForm.hireDate}
              onChange={(val) => setCalcSeveranceForm({ ...calcSeveranceForm, hireDate: val })}
            />
          </div>
          <div>
            <label className="block text-[var(--vtx-textSecondary)] mb-1">Fecha de Baja / Rescisión</label>
            <VortexInput
              type="date"
              value={calcSeveranceForm.terminationDate}
              onChange={(val) => setCalcSeveranceForm({ ...calcSeveranceForm, terminationDate: val })}
            />
          </div>
          <div>
            <label className="block text-[var(--vtx-textSecondary)] mb-1">Causa de Separación</label>
            <VortexSelect
              value={calcSeveranceForm.reason}
              onChange={(val) => setCalcSeveranceForm({ ...calcSeveranceForm, reason: parseInt(val) || 1 })}
              options={[
                { value: 1, label: 'Renuncia Voluntaria (Partes proporcionales)' },
                { value: 2, label: 'Mutuo Acuerdo / Convenio de Terminación' },
                { value: 3, label: 'Rescisión Justificada sin Responsabilidad Patronal (Art. 47 LFT)' },
                { value: 4, label: 'Despido Injustificado (90 días SDI + 20 días/año + Prima Antigüedad)' },
                { value: 5, label: 'Término de Contrato por Obra / Tiempo Determinado' },
              ]}
            />
          </div>
          <div>
            <label className="block text-[var(--vtx-textSecondary)] mb-1">Salario Diario Base ($ MXN)</label>
            <VortexInput
              type="number"
              value={calcSeveranceForm.baseDailySalary}
              onChange={(val) => setCalcSeveranceForm({ ...calcSeveranceForm, baseDailySalary: parseFloat(val) || 0 })}
            />
          </div>
          <div>
            <label className="block text-[var(--vtx-textSecondary)] mb-1">Salario Diario Integrado SDI ($ MXN)</label>
            <VortexInput
              type="number"
              value={calcSeveranceForm.integratedDailySalary}
              onChange={(val) => setCalcSeveranceForm({ ...calcSeveranceForm, integratedDailySalary: parseFloat(val) || 0 })}
            />
          </div>
          <div>
            <label className="block text-[var(--vtx-textSecondary)] mb-1">Deducciones por Préstamos / Daños ($ MXN)</label>
            <VortexInput
              type="number"
              value={calcSeveranceForm.loansOrDamagesDeduction}
              onChange={(val) => setCalcSeveranceForm({ ...calcSeveranceForm, loansOrDamagesDeduction: parseFloat(val) || 0 })}
            />
          </div>
        </div>
        <div className="flex justify-end gap-2 pt-4">
          <VortexButton variant="secondary" onClick={() => setShowCalcSeveranceModal(false)}>{t('Cancelar')}</VortexButton>
          <VortexButton variant="primary" onClick={handleCalculateSeverance}>Calcular Finiquito</VortexButton>
        </div>
      </VortexModal>

      <VortexModal
        isOpen={showApproveSeveranceModal}
        onClose={() => setShowApproveSeveranceModal(false)}
        title={`Ratificación Legal: ${selectedSettlement?.settlementFolio || ''}`}
        maxWidthClass="max-w-2xl"
      >
        <div className="space-y-4 text-xs">
          <p className="text-[var(--vtx-textSecondary)]">
            Ingrese el número de acta formal emitida por la autoridad laboral competente para aprobar el finiquito de{' '}
            <strong className="text-[var(--vtx-textPrimary)]">{selectedSettlement?.employeeName}</strong> por un importe neto de{' '}
            <strong className="text-[var(--vtx-accentPrimary)]">${selectedSettlement?.netPayableAmount.toLocaleString('es-MX', { minimumFractionDigits: 2 })} MXN</strong>.
          </p>
          <div>
            <label className="block text-[var(--vtx-textSecondary)] mb-1">Autoridad Laboral</label>
            <VortexInput
              value={approveSeveranceForm.authority}
              onChange={(val) => setApproveSeveranceForm({ ...approveSeveranceForm, authority: val })}
            />
          </div>
          <div>
            <label className="block text-[var(--vtx-textSecondary)] mb-1">Número de Acta de Ratificación</label>
            <VortexInput
              value={approveSeveranceForm.actNumber}
              onChange={(val) => setApproveSeveranceForm({ ...approveSeveranceForm, actNumber: val })}
            />
          </div>
          <div>
            <label className="block text-[var(--vtx-textSecondary)] mb-1">Apoderado Legal Aprobador</label>
            <VortexInput
              value={approveSeveranceForm.approvedBy}
              onChange={(val) => setApproveSeveranceForm({ ...approveSeveranceForm, approvedBy: val })}
            />
          </div>
          <div className="flex justify-end gap-2 pt-2">
            <VortexButton variant="secondary" onClick={() => setShowApproveSeveranceModal(false)}>{t('Cancelar')}</VortexButton>
            <VortexButton variant="primary" onClick={handleApproveSeverance}>Registrar Ratificación</VortexButton>
          </div>
        </div>
      </VortexModal>

      <VortexModal
        isOpen={showDisperseSeveranceModal}
        onClose={() => setShowDisperseSeveranceModal(false)}
        title={`Dispersión Bancaria: ${selectedSettlement?.settlementFolio || ''}`}
        maxWidthClass="max-w-2xl"
      >
        <div className="space-y-4 text-xs">
          <p className="text-[var(--vtx-textSecondary)]">
            Confirmación de dispersión SPEI para{' '}
            <strong className="text-[var(--vtx-textPrimary)]">{selectedSettlement?.employeeName}</strong> por{' '}
            <strong className="text-[var(--vtx-accentPrimary)]">${selectedSettlement?.netPayableAmount.toLocaleString('es-MX', { minimumFractionDigits: 2 })} MXN</strong>.
          </p>
          <div>
            <label className="block text-[var(--vtx-textSecondary)] mb-1">Referencia Bancaria SPEI</label>
            <VortexInput
              value={disperseSeveranceForm.reference}
              onChange={(val) => setDisperseSeveranceForm({ ...disperseSeveranceForm, reference: val })}
            />
          </div>
          <div className="flex justify-end gap-2 pt-2">
            <VortexButton variant="secondary" onClick={() => setShowDisperseSeveranceModal(false)}>{t('Cancelar')}</VortexButton>
            <VortexButton variant="cryo" onClick={handleDisperseSeverance}>{t('Confirmar Dispersión')}</VortexButton>
          </div>
        </div>
      </VortexModal>
    </>
  );
};
