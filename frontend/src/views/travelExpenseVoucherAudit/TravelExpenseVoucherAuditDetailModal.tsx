import React from 'react';
import {
  VortexModal,
  VortexInput,
  VortexTextarea,
  VortexCheckbox,
  VortexButton,
 useVortexI18n, } from '../../components/vortex';
import { TravelExpenseVoucherAuditState } from './useTravelExpenseVoucherAuditState';

interface TravelExpenseVoucherAuditDetailModalProps {
  state: TravelExpenseVoucherAuditState;
  onAuditDetailSubmit: (e: React.FormEvent) => Promise<void>;
}

export const TravelExpenseVoucherAuditDetailModal: React.FC<TravelExpenseVoucherAuditDetailModalProps> = ({
  state,
  onAuditDetailSubmit,
}) => {
  const { t } = useVortexI18n();
  return (
    <VortexModal
      isOpen={state.isAuditDetailModalOpen}
      onClose={() => state.setIsAuditDetailModalOpen(false)}
      title={t('Dictamen de Auditoría Fiscal y Contable')}
    >
      <form onSubmit={onAuditDetailSubmit} className="space-y-4">
        {state.selectedDetailForAudit && (
          <div className="p-3 bg-[var(--vtx-bgCanvas)] rounded-lg border border-[var(--vtx-borderDefault)] text-xs space-y-1">
            <div>Partida - Folio: <strong>{state.selectedDetailForAudit.documentFolio}</strong></div>
            <div>{t('Proveedor:')} <strong>{state.selectedDetailForAudit.supplierName || 'Varios'}</strong> ({state.selectedDetailForAudit.supplierRfc})</div>
            <div>Monto Comprobado: <strong>${state.selectedDetailForAudit.netTotalAmount.toLocaleString('es-MX', { minimumFractionDigits: 2 })}</strong></div>
          </div>
        )}

        <div className="space-y-2">
          <VortexCheckbox
            label="Aprobado por Jefe Inmediato / Despacho Operativo"
            checked={state.auditDetailForm.isApprovedByImmediateBoss}
            onChange={(checked) =>
              state.setAuditDetailForm({
                ...state.auditDetailForm,
                isApprovedByImmediateBoss: checked,
              })
            }
          />
          <VortexCheckbox
            label="Aprobado por Contabilidad / Auditoría SAT"
            checked={state.auditDetailForm.isApprovedByAccounting}
            onChange={(checked) =>
              state.setAuditDetailForm({
                ...state.auditDetailForm,
                isApprovedByAccounting: checked,
              })
            }
          />
        </div>

        <div>
          <label className="block text-xs font-medium text-[var(--vtx-textSecondary)] mb-1">
            Monto Autorizado / Reconocido ($ MXN)
          </label>
          <VortexInput
            type="number"
            step="0.01"
            required
            value={String(state.auditDetailForm.authorizedAmount)}
            onChange={(val) =>
              state.setAuditDetailForm({
                ...state.auditDetailForm,
                authorizedAmount: parseFloat(val) || 0,
              })
            }
          />
        </div>

        <div>
          <label className="block text-xs font-medium text-[var(--vtx-textSecondary)] mb-1">
            
            {t('Auditor Responsable')}
          </label>
          <VortexInput
            required
            value={state.auditDetailForm.auditorName}
            onChange={(val) =>
              state.setAuditDetailForm({ ...state.auditDetailForm, auditorName: val })
            }
          />
        </div>

        <div>
          <label className="block text-xs font-medium text-[var(--vtx-textSecondary)] mb-1">
            Observaciones del Dictamen Fiscal
          </label>
          <VortexTextarea
            rows={2}
            value={state.auditDetailForm.notes}
            onChange={(val) =>
              state.setAuditDetailForm({ ...state.auditDetailForm, notes: val })
            }
          />
        </div>

        <div className="flex justify-end gap-2 pt-2 border-t border-[var(--vtx-borderDefault)]">
          <VortexButton variant="secondary" onClick={() => state.setIsAuditDetailModalOpen(false)}>
            
            {t('Cancelar')}
          </VortexButton>
          <VortexButton variant="primary" type="submit">
            Emitir Dictamen
          </VortexButton>
        </div>
      </form>
    </VortexModal>
  );
};
