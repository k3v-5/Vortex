import React from 'react';
import {
  VortexModal,
  VortexButton,
  VortexInput,
  VortexSelect,
  VortexSpinner, useVortexI18n,
} from '../../components/vortex';
import { LookupPicker } from '../../components/modular/LookupPicker';
import type { FreightCommercialState } from './useFreightCommercialState';
import type { useFreightCommercialOperations } from './useFreightCommercialOperations';

interface FreightCommercialRefundModalProps {
  state: FreightCommercialState;
  operations: ReturnType<typeof useFreightCommercialOperations>;
}

export const FreightCommercialRefundModal: React.FC<FreightCommercialRefundModalProps> = ({ state, operations }) => {
  const { t } = useVortexI18n();
  const { showRefundModal, setShowRefundModal, refundForm, setRefundForm, actionLoading } = state;
  const { handleSaveRefund } = operations;

  return (
    <VortexModal
      isOpen={showRefundModal}
      onClose={() => setShowRefundModal(false)}
      title="Procesar Devolución de Depósito en Garantía"
    >
      <form onSubmit={handleSaveRefund} className="space-y-4">
        <div className="grid grid-cols-1 md:grid-cols-2 gap-4">
          <div>
            <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] mb-1">
              Folio Devolución
            </label>
            <VortexInput
              value={refundForm.refundFolio}
              onChange={val => setRefundForm({ ...refundForm, refundFolio: val.toUpperCase() })}
              required
            />
          </div>
          <div>
            <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] mb-1">
              Depósito en Garantía Origen
            </label>
            <LookupPicker
              lookupKey="pick-deposito-cliente-saldo"
              value={refundForm.customerFreightDepositId ? refundForm.customerFreightDepositId.toString() : ''}
              onSelect={item => {
                if (item) {
                  setRefundForm({
                    ...refundForm,
                    customerFreightDepositId: parseInt(item.id, 10),
                    customerName: item.description,
                  });
                }
              }}
            />
          </div>
        </div>

        <div className="grid grid-cols-1 md:grid-cols-2 gap-4">
          <div>
            <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] mb-1">
              Importe a Devolver (MXN)
            </label>
            <VortexInput
              type="number"
              step="0.01"
              value={refundForm.refundAmountMxn ? refundForm.refundAmountMxn.toString() : ''}
              onChange={val => setRefundForm({ ...refundForm, refundAmountMxn: parseFloat(val) || 0 })}
              required
            />
          </div>
          <div>
            <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] mb-1">
              CLABE Interbancaria Destino (18 dígitos)
            </label>
            <VortexInput
              maxLength={18}
              value={refundForm.customerDestinationAccountClabe}
              onChange={val => setRefundForm({ ...refundForm, customerDestinationAccountClabe: val })}
              required
            />
          </div>
        </div>

        <div className="grid grid-cols-1 md:grid-cols-2 gap-4">
          <div>
            <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] mb-1">
              Motivo de Devolución
            </label>
            <VortexSelect
              value={refundForm.refundReason}
              onChange={val => setRefundForm({ ...refundForm, refundReason: val })}
              options={[
                { value: 'TERMINACION_CONTRATO', label: 'Terminación de Contrato' },
                { value: 'EXCEDENTE_ANTICIPO', label: 'Excedente de Anticipo' },
                { value: 'CANCELACION_SERVICIO', label: 'Cancelación de Servicio' },
              ]}
            />
          </div>
          <div>
            <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] mb-1">
              Clave de Rastreo SPEI
            </label>
            <VortexInput
              value={refundForm.speiTrackingKey}
              onChange={val => setRefundForm({ ...refundForm, speiTrackingKey: val.toUpperCase() })}
            />
          </div>
        </div>

        <div className="flex justify-end gap-2 pt-4 border-t border-[var(--vtx-borderDefault)]">
          <VortexButton variant="secondary" onClick={() => setShowRefundModal(false)}>
            
            {t('Cancelar')}
          </VortexButton>
          <VortexButton variant="primary" type="submit" disabled={actionLoading}>
            {actionLoading ? <VortexSpinner size="sm" /> : 'Procesar Reembolso'}
          </VortexButton>
        </div>
      </form>
    </VortexModal>
  );
};
