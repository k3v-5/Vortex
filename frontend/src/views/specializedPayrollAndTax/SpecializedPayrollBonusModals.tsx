import React from 'react';
import { Gift, DollarSign, Lock, RefreshCw } from 'lucide-react';
import {
  VortexModal,
  VortexButton,
  VortexInput,
  VortexSelect,
  VortexTextarea, useVortexI18n } from '../../components/vortex';
import { YearEndBonusCalculationDto } from '../../types/modular-engine';
import { useSpecializedPayrollForms } from './useSpecializedPayrollForms';

interface SpecializedPayrollBonusModalsProps {
  forms: ReturnType<typeof useSpecializedPayrollForms>;
  bonusRecords: YearEndBonusCalculationDto[];
  onCalculateBonus: (e: React.FormEvent) => Promise<void>;
  onAdjustBonus: (e: React.FormEvent) => Promise<void>;
  onDisburseBonus: (e: React.FormEvent) => Promise<void>;
}

export const SpecializedPayrollBonusModals: React.FC<SpecializedPayrollBonusModalsProps> = ({
  forms,
  bonusRecords,
  onCalculateBonus,
  onAdjustBonus,
  onDisburseBonus
}) => {
  const { t } = useVortexI18n();
  const {
    showCalculateBonusModal,
    setShowCalculateBonusModal,
    showAdjustBonusModal,
    setShowAdjustBonusModal,
    selectedBonusRecord,
    showDisburseBonusModal,
    setShowDisburseBonusModal,
    calcBonusForm,
    setCalcBonusForm,
    adjustBonusForm,
    setAdjustBonusForm,
    disburseBonusForm,
    setDisburseBonusForm
  } = forms;

  return (
    <>
      {showCalculateBonusModal && (
        <VortexModal
          isOpen={true}
          onClose={() => setShowCalculateBonusModal(false)}
          title={
            <>
              <Gift className="w-4 h-4 text-[var(--vtx-semanticWarnText)]" />
              <span>Generar Cálculo Masivo de Aguinaldo</span>
            </>
          }
          maxWidthClass="max-w-md"
        >
          <form onSubmit={onCalculateBonus} className="space-y-4 text-xs">
            <VortexInput
              label={t('Ejercicio Fiscal')}
              type="number"
              value={String(calcBonusForm.fiscalYear)}
              onChange={(val) => setCalcBonusForm({ ...calcBonusForm, fiscalYear: parseInt(val) || 0 })}
              required
            />

            <VortexInput
              label="Días de Aguinaldo (Opcional — Vacío aplica política de empresa)"
              type="number"
              placeholder={t('15 a 30 días según política contractual')}
              value={calcBonusForm.overrideStatutoryBonusDays != null ? String(calcBonusForm.overrideStatutoryBonusDays) : ''}
              onChange={(val) => setCalcBonusForm({ ...calcBonusForm, overrideStatutoryBonusDays: val ? parseInt(val) || 0 : null })}
            />

            <VortexTextarea
              label="Observaciones / Minuta"
              rows={2}
              value={calcBonusForm.notes ?? ''}
              onChange={(val) => setCalcBonusForm({ ...calcBonusForm, notes: val })}
            />

            <div className="flex justify-end gap-2 pt-2 border-t border-[var(--vtx-borderDefault)]">
              <VortexButton
                variant="secondary"
                onClick={() => setShowCalculateBonusModal(false)}
              >
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton
                type="submit"
                variant="primary"
                icon={RefreshCw}
              >
                Procesar Lote
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}

      {showAdjustBonusModal && selectedBonusRecord && (
        <VortexModal
          isOpen={true}
          onClose={() => setShowAdjustBonusModal(false)}
          title={<>Ajustar Aguinaldo de Trabajador</>}
          subtitle={<>{selectedBonusRecord.employeeFullName} ({selectedBonusRecord.employeeNumber})</>}
          maxWidthClass="max-w-md"
        >
          <form onSubmit={onAdjustBonus} className="space-y-4 text-xs">
            <div className="grid grid-cols-2 gap-3">
              <VortexInput
                label="Días Trabajados en el Año"
                type="number"
                value={String(adjustBonusForm.daysWorked)}
                onChange={(val) => setAdjustBonusForm({ ...adjustBonusForm, daysWorked: parseInt(val) || 0 })}
                required
              />
              <VortexInput
                label={t('Salario Diario')}
                type="number"
                step="0.01"
                value={String(adjustBonusForm.dailySalary)}
                onChange={(val) => setAdjustBonusForm({ ...adjustBonusForm, dailySalary: parseFloat(val) || 0 })}
                required
              />
            </div>

            <VortexInput
              label="Compensación / Bono No Fiscal Adicional ($)"
              type="number"
              step="0.01"
              value={String(adjustBonusForm.nonFiscalBonus)}
              onChange={(val) => setAdjustBonusForm({ ...adjustBonusForm, nonFiscalBonus: parseFloat(val) || 0 })}
              required
            />

            <VortexInput
              label="Motivo del Ajuste"
              value={adjustBonusForm.reason}
              onChange={(val) => setAdjustBonusForm({ ...adjustBonusForm, reason: val })}
              required
            />

            <div className="flex justify-end gap-2 pt-2 border-t border-[var(--vtx-borderDefault)]">
              <VortexButton
                variant="secondary"
                onClick={() => setShowAdjustBonusModal(false)}
              >
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton
                type="submit"
                variant="primary"
              >
                Guardar Ajuste
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}

      {showDisburseBonusModal && (
        <VortexModal
          isOpen={true}
          onClose={() => setShowDisburseBonusModal(false)}
          title={
            <>
              <DollarSign className="w-4 h-4 text-[var(--vtx-semanticOkText)]" />
              <span>Autorizar Dispersión de Aguinaldo</span>
            </>
          }
          maxWidthClass="max-w-md"
        >
          <form onSubmit={onDisburseBonus} className="space-y-4 text-xs">
            <div className="p-3 bg-[var(--vtx-bgCanvas)] rounded-xl border border-[var(--vtx-borderDefault)] space-y-1">
              <div className="flex justify-between text-[var(--vtx-textMuted)]">
                <span>Recibos a Dispersar:</span>
                <strong className="text-[var(--vtx-textPrimary)] font-mono">{bonusRecords.length} trabajadores</strong>
              </div>
              <div className="flex justify-between text-[var(--vtx-textMuted)]">
                <span>Total Neto Pagable:</span>
                <strong className="text-[var(--vtx-semanticOkText)] font-mono">
                  ${bonusRecords.reduce((acc, b) => acc + b.totalNetBonusPayable, 0).toLocaleString('es-MX', { minimumFractionDigits: 2 })}
                </strong>
              </div>
            </div>

            <VortexSelect
              label={t('Método de Pago')}
              value={disburseBonusForm.paymentMethod}
              onChange={(val) => setDisburseBonusForm({ ...disburseBonusForm, paymentMethod: String(val) })}
              options={[
                { value: 'SPEI', label: 'SPEI Masivo / Layout Bancario BBVA' },
                { value: 'CHEQUE', label: 'Cheque Nominativo' },
                { value: 'TRANSFERENCIA', label: 'Transferencia Interbancaria' },
              ]}
            />

            <div className="p-3 bg-[var(--vtx-semanticWarnBg)] border border-[var(--vtx-semanticWarnBorder)] rounded-xl space-y-1.5">
              <div className="flex items-center gap-2 text-[var(--vtx-semanticWarnText)] font-bold mb-1">
                <Lock className="w-3.5 h-3.5" />
                <span>Token Criptográfico de Aprobación (Requerido según régimen de empresa)</span>
              </div>
              <VortexInput
                type="password"
                placeholder={t('Ingrese token de autorización de tesorería')}
                value={disburseBonusForm.approvalToken}
                onChange={(val) => setDisburseBonusForm({ ...disburseBonusForm, approvalToken: val })}
              />
            </div>

            <div className="flex justify-end gap-2 pt-2 border-t border-[var(--vtx-borderDefault)]">
              <VortexButton
                variant="secondary"
                onClick={() => setShowDisburseBonusModal(false)}
              >
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton
                type="submit"
                variant="primary"
                icon={DollarSign}
              >
                
                {t('Confirmar Dispersión')}
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}
    </>
  );
};
