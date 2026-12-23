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

interface FreightCommercialDepositModalProps {
  state: FreightCommercialState;
  operations: ReturnType<typeof useFreightCommercialOperations>;
}

export const FreightCommercialDepositModal: React.FC<FreightCommercialDepositModalProps> = ({ state, operations }) => {
  const { t } = useVortexI18n();
  const { showDepositModal, setShowDepositModal, depositForm, setDepositForm, actionLoading } = state;
  const { handleSaveDeposit } = operations;

  return (
    <VortexModal
      isOpen={showDepositModal}
      onClose={() => setShowDepositModal(false)}
      title="Registrar Depósito de Cliente en Garantía"
    >
      <form onSubmit={handleSaveDeposit} className="space-y-4">
        <div className="grid grid-cols-1 md:grid-cols-2 gap-4">
          <div>
            <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] mb-1">
              Folio Depósito
            </label>
            <VortexInput
              value={depositForm.depositFolio}
              onChange={val => setDepositForm({ ...depositForm, depositFolio: val.toUpperCase() })}
              required
            />
          </div>
          <div>
            <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] mb-1">
              
              {t('Cliente / Razón Social')}
            </label>
            <LookupPicker
              lookupKey="pick-cliente"
              value={depositForm.customerId ? depositForm.customerId.toString() : ''}
              onSelect={item => {
                if (item) {
                  setDepositForm({
                    ...depositForm,
                    customerId: parseInt(item.id, 10),
                    customerName: item.description,
                  });
                }
              }}
            />
          </div>
        </div>

        <div className="grid grid-cols-1 md:grid-cols-3 gap-4">
          <div>
            <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] mb-1">
              Tipo de Depósito
            </label>
            <VortexSelect
              value={depositForm.depositType}
              onChange={val => setDepositForm({ ...depositForm, depositType: val })}
              options={[
                { value: 'GARANTIA_OPERATIVA', label: 'Garantía Operativa' },
                { value: 'ANTICIPO_FLETE', label: 'Anticipo de Flete' },
                { value: 'FONDO_REVOLVENTE', label: 'Fondo Revolvente' },
              ]}
            />
          </div>
          <div>
            <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] mb-1">
              Importe Depósito (MXN)
            </label>
            <VortexInput
              type="number"
              step="0.01"
              value={depositForm.totalDepositAmountMxn ? depositForm.totalDepositAmountMxn.toString() : ''}
              onChange={val => setDepositForm({ ...depositForm, totalDepositAmountMxn: parseFloat(val) || 0 })}
              required
            />
          </div>
          <div>
            <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] mb-1">
              Fecha de Recepción
            </label>
            <VortexInput
              type="date"
              value={depositForm.depositDateUtc}
              onChange={val => setDepositForm({ ...depositForm, depositDateUtc: val })}
              required
            />
          </div>
        </div>

        <div className="grid grid-cols-1 md:grid-cols-2 gap-4">
          <div>
            <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] mb-1">
              Cuenta Bancaria Concentradora
            </label>
            <VortexInput
              value={depositForm.bankAccountName}
              onChange={val => setDepositForm({ ...depositForm, bankAccountName: val })}
              required
            />
          </div>
          <div>
            <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] mb-1">
              Referencia / Clave SPEI
            </label>
            <VortexInput
              value={depositForm.bankReferenceTrackingCode}
              onChange={val => setDepositForm({ ...depositForm, bankReferenceTrackingCode: val.toUpperCase() })}
              required
            />
          </div>
        </div>

        <div>
          <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] mb-1">
            Notas y Observaciones
          </label>
          <VortexInput
            value={depositForm.notes || ''}
            onChange={val => setDepositForm({ ...depositForm, notes: val })}
          />
        </div>

        <div className="flex justify-end gap-2 pt-4 border-t border-[var(--vtx-borderDefault)]">
          <VortexButton variant="secondary" onClick={() => setShowDepositModal(false)}>
            
            {t('Cancelar')}
          </VortexButton>
          <VortexButton variant="primary" type="submit" disabled={actionLoading}>
            {actionLoading ? <VortexSpinner size="sm" /> : 'Registrar Depósito'}
          </VortexButton>
        </div>
      </form>
    </VortexModal>
  );
};
