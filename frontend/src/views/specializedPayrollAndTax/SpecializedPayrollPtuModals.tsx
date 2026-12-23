import React from 'react';
import { PieChart, DollarSign, Lock } from 'lucide-react';
import {
  VortexModal,
  VortexButton,
  VortexInput,
  VortexTextarea, useVortexI18n } from '../../components/vortex';
import { PtuProfitSharingCalculationDto } from '../../types/modular-engine';
import { useSpecializedPayrollForms } from './useSpecializedPayrollForms';

interface SpecializedPayrollPtuModalsProps {
  forms: ReturnType<typeof useSpecializedPayrollForms>;
  ptuRecords: PtuProfitSharingCalculationDto[];
  onCalculatePtu: (e: React.FormEvent) => Promise<void>;
  onAdjustPtu: (e: React.FormEvent) => Promise<void>;
  onDisbursePtu: (e: React.FormEvent) => Promise<void>;
}

export const SpecializedPayrollPtuModals: React.FC<SpecializedPayrollPtuModalsProps> = ({
  forms,
  ptuRecords,
  onCalculatePtu,
  onAdjustPtu,
  onDisbursePtu
}) => {
  const { t } = useVortexI18n();
  const {
    showCalculatePtuModal,
    setShowCalculatePtuModal,
    showAdjustPtuModal,
    setShowAdjustPtuModal,
    selectedPtuRecord,
    showDisbursePtuModal,
    setShowDisbursePtuModal,
    calcPtuForm,
    setCalcPtuForm,
    adjustPtuForm,
    setAdjustPtuForm,
    disbursePtuForm,
    setDisbursePtuForm
  } = forms;

  return (
    <>
      {showCalculatePtuModal && (
        <VortexModal
          isOpen={true}
          onClose={() => setShowCalculatePtuModal(false)}
          title={
            <>
              <PieChart className="w-4 h-4 text-[var(--vtx-semanticCryoText)]" />
              <span>Generar Reparto de PTU</span>
            </>
          }
          maxWidthClass="max-w-md"
        >
          <form onSubmit={onCalculatePtu} className="space-y-4 text-xs">
            <VortexInput
              label="Ejercicio Fiscal Generador"
              type="number"
              value={String(calcPtuForm.fiscalYear)}
              onChange={(val) => setCalcPtuForm({ ...calcPtuForm, fiscalYear: parseInt(val) || 0 })}
              required
            />

            <VortexInput
              label="Monto Total a Repartir ($)"
              type="number"
              step="0.01"
              value={String(calcPtuForm.totalDistributablePtuAmount)}
              onChange={(val) => setCalcPtuForm({ ...calcPtuForm, totalDistributablePtuAmount: parseFloat(val) || 0 })}
              required
            />

            <VortexTextarea
              label={t('Observaciones')}
              rows={2}
              value={calcPtuForm.notes ?? ''}
              onChange={(val) => setCalcPtuForm({ ...calcPtuForm, notes: val })}
            />

            <div className="flex justify-end gap-2 pt-2 border-t border-[var(--vtx-borderDefault)]">
              <VortexButton
                variant="secondary"
                onClick={() => setShowCalculatePtuModal(false)}
              >
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton
                type="submit"
                variant="primary"
                icon={PieChart}
              >
                Calcular PTU con Tope
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}

      {showAdjustPtuModal && selectedPtuRecord && (
        <VortexModal
          isOpen={true}
          onClose={() => setShowAdjustPtuModal(false)}
          title={<>Ajustar Factores PTU</>}
          subtitle={<>{selectedPtuRecord.employeeFullName} ({selectedPtuRecord.employeeNumber})</>}
          maxWidthClass="max-w-md"
        >
          <form onSubmit={onAdjustPtu} className="space-y-4 text-xs">
            <VortexInput
              label="Días Trabajados en el Ejercicio"
              type="number"
              value={String(adjustPtuForm.daysWorked)}
              onChange={(val) => setAdjustPtuForm({ ...adjustPtuForm, daysWorked: parseInt(val) || 0 })}
              required
            />

            <VortexInput
              label="Salario Devengado en el Año ($)"
              type="number"
              step="0.01"
              value={String(adjustPtuForm.annualSalary)}
              onChange={(val) => setAdjustPtuForm({ ...adjustPtuForm, annualSalary: parseFloat(val) || 0 })}
              required
            />

            <VortexInput
              label="Motivo del Ajuste"
              value={adjustPtuForm.reason}
              onChange={(val) => setAdjustPtuForm({ ...adjustPtuForm, reason: val })}
              required
            />

            <div className="flex justify-end gap-2 pt-2 border-t border-[var(--vtx-borderDefault)]">
              <VortexButton
                variant="secondary"
                onClick={() => setShowAdjustPtuModal(false)}
              >
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton
                type="submit"
                variant="primary"
              >
                Guardar y Recalcular
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}

      {showDisbursePtuModal && (
        <VortexModal
          isOpen={true}
          onClose={() => setShowDisbursePtuModal(false)}
          title={
            <>
              <DollarSign className="w-4 h-4 text-[var(--vtx-semanticOkText)]" />
              <span>Autorizar Dispersión de PTU</span>
            </>
          }
          maxWidthClass="max-w-md"
        >
          <form onSubmit={onDisbursePtu} className="space-y-4 text-xs">
            <div className="p-3 bg-[var(--vtx-bgCanvas)] rounded-xl border border-[var(--vtx-borderDefault)] space-y-1">
              <div className="flex justify-between text-[var(--vtx-textMuted)]">
                <span>Trabajadores Beneficiarios:</span>
                <strong className="text-[var(--vtx-textPrimary)] font-mono">{ptuRecords.length}</strong>
              </div>
              <div className="flex justify-between text-[var(--vtx-textMuted)]">
                <span>Total Neto PTU:</span>
                <strong className="text-[var(--vtx-semanticOkText)] font-mono">
                  ${ptuRecords.reduce((acc, p) => acc + p.netPtuPayable, 0).toLocaleString('es-MX', { minimumFractionDigits: 2 })}
                </strong>
              </div>
            </div>

            <div className="p-3 bg-[var(--vtx-semanticWarnBg)] border border-[var(--vtx-semanticWarnBorder)] rounded-xl space-y-1.5">
              <div className="flex items-center gap-2 text-[var(--vtx-semanticWarnText)] font-bold mb-1">
                <Lock className="w-3.5 h-3.5" />
                <span>Token Criptográfico de Autorización (Requerido según régimen de empresa)</span>
              </div>
              <VortexInput
                type="password"
                placeholder={t('Ingrese token de autorización')}
                value={disbursePtuForm.approvalToken}
                onChange={(val) => setDisbursePtuForm({ approvalToken: val })}
              />
            </div>

            <div className="flex justify-end gap-2 pt-2 border-t border-[var(--vtx-borderDefault)]">
              <VortexButton
                variant="secondary"
                onClick={() => setShowDisbursePtuModal(false)}
              >
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton
                type="submit"
                variant="primary"
                icon={DollarSign}
              >
                Dispersar PTU
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}
    </>
  );
};
