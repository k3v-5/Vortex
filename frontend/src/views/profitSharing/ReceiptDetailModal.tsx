import React from 'react';
import { AlertTriangle } from 'lucide-react';
import {
  VortexModal,
  VortexButton,
  VortexStatusBadge,
  VortexValidatedInput, useVortexI18n,
} from '../../components/vortex';
import type { ProfitSharingForms } from './useProfitSharingForms';

export interface ReceiptDetailModalProps {
  forms: ProfitSharingForms;
  onAddAdjustment: () => void;
}

export const ReceiptDetailModal: React.FC<ReceiptDetailModalProps> = ({
  forms,
  onAddAdjustment,
}) => {
  const { t } = useVortexI18n();
  const { selectedReceipt, isDetailModalOpen, setIsDetailModalOpen } = forms;

  return (
    <VortexModal
      isOpen={isDetailModalOpen}
      onClose={() => setIsDetailModalOpen(false)}
      title={`Detalle de Recibo de PTU: ${selectedReceipt?.folioNumber || ''}`}
    >
      {selectedReceipt && (
        <div className="space-y-4 text-xs">
          <div className="grid grid-cols-2 gap-3 p-3 rounded-lg bg-[color:var(--vtx-bgElevated)] border border-[color:var(--vtx-borderDefault)]">
            <div>
              <span className="text-[color:var(--vtx-textMuted)]">Trabajador:</span>
              <div className="font-bold text-[color:var(--vtx-textPrimary)]">{selectedReceipt.employeeFullName}</div>
              <div className="text-[11px] text-[color:var(--vtx-textMuted)]">{selectedReceipt.employeeNumber} &bull; {selectedReceipt.jobPosition}</div>
            </div>
            <div className="text-right">
              <span className="text-[color:var(--vtx-textMuted)]">Estatus Actual:</span>
              <div className="mt-1"><VortexStatusBadge status={selectedReceipt.status} /></div>
            </div>
          </div>

          <div className="grid grid-cols-3 gap-2 text-center">
            <div className="p-2.5 rounded-lg border border-[color:var(--vtx-borderDefault)]">
              <span className="text-[color:var(--vtx-textMuted)]">PTU Bruta</span>
              <div className="font-bold text-sm text-[color:var(--vtx-textPrimary)] font-mono">
                ${selectedReceipt.grossPtuPayable.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
              </div>
            </div>
            <div className="p-2.5 rounded-lg border border-[color:var(--vtx-borderDefault)]">
              <span className="text-[color:var(--vtx-textMuted)]">Retención ISR</span>
              <div className="font-bold text-sm text-[var(--vtx-semanticCritText)] font-mono">
                -${selectedReceipt.withheldIncomeTax.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
              </div>
            </div>
            <div className="p-2.5 rounded-lg border border-[var(--vtx-semanticOkBorder)] bg-[var(--vtx-semanticOkBg)]">
              <span className="text-[var(--vtx-semanticOkText)] font-semibold">{t('Neto a Pagar')}</span>
              <div className="font-bold text-sm text-[var(--vtx-semanticOkText)] font-mono">
                ${selectedReceipt.netPtuToPay.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
              </div>
            </div>
          </div>

          <div className="space-y-2">
            <h4 className="font-bold text-[color:var(--vtx-textPrimary)]">Conceptos del Recibo:</h4>
            <div className="divide-y divide-[color:var(--vtx-borderDefault)] border border-[color:var(--vtx-borderDefault)] rounded-lg">
              {selectedReceipt.items.map((i) => (
                <div key={i.id} className="p-2.5 flex items-center justify-between">
                  <div>
                    <div className="font-semibold text-[color:var(--vtx-textPrimary)]">{i.conceptDescription}</div>
                    <div className="text-[10px] text-[color:var(--vtx-textMuted)] font-mono">{i.conceptCode} &bull; SAT: {i.satConceptCode}</div>
                  </div>
                  <div className="text-right">
                    <div className={`font-mono font-bold ${i.itemType === 'PERCEPTION' ? 'text-[var(--vtx-semanticOkText)]' : 'text-[var(--vtx-semanticCritText)]'}`}>
                      {i.itemType === 'PERCEPTION' ? '+' : '-'}${i.amount.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
                    </div>
                    {i.isManualAdjustment && (
                      <div className="text-[10px] text-[var(--vtx-semanticWarnText)]">Ajustado: {i.adjustmentReason}</div>
                    )}
                  </div>
                </div>
              ))}
            </div>
          </div>

          {selectedReceipt.status === 'CALCULATED' && (
            <div className="p-3 rounded-lg border border-[var(--vtx-semanticWarnBorder)] bg-[var(--vtx-semanticWarnBg)] space-y-3">
              <h4 className="font-bold text-[var(--vtx-semanticWarnText)] flex items-center gap-1.5">
                <AlertTriangle className="w-4 h-4" /> Agregar Ajuste o Deducción Manual
              </h4>
              <div className="grid grid-cols-2 gap-2">
                <VortexValidatedInput
                  label="Código de Concepto"
                  value={forms.adjConceptCode}
                  ruleType="REQUIRED"
                  onChange={(val: string) => forms.setAdjConceptCode(val)}
                />
                <VortexValidatedInput
                  label={t('Descripción')}
                  value={forms.adjConceptDesc}
                  ruleType="REQUIRED"
                  onChange={(val: string) => forms.setAdjConceptDesc(val)}
                />
              </div>
              <div className="grid grid-cols-2 gap-2">
                <VortexValidatedInput
                  label="Importe ($)"
                  value={forms.adjAmount.toString()}
                  ruleType="REQUIRED"
                  onChange={(val: string) => forms.setAdjAmount(Number(val) || 0)}
                />
                <VortexValidatedInput
                  label="Motivo Justificado"
                  value={forms.adjReason}
                  ruleType="REQUIRED"
                  onChange={(val: string) => forms.setAdjReason(val)}
                />
              </div>
              <VortexButton
                variant="cryo"
                size="sm"
                className="w-full"
                onClick={onAddAdjustment}
              >
                Aplicar Ajuste
              </VortexButton>
            </div>
          )}
        </div>
      )}
    </VortexModal>
  );
};
