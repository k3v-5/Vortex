import React from 'react';
import { useVortexTheme, VortexModal, VortexInput, VortexButton, useVortexI18n } from '../../components/vortex';
import type { TripSettlementState } from './useTripSettlementState';
import type { useTripSettlementOperations } from './useTripSettlementOperations';

interface TripSettlementNewModalProps {
  state: TripSettlementState;
  operations: ReturnType<typeof useTripSettlementOperations>;
}

export const TripSettlementNewModal: React.FC<TripSettlementNewModalProps> = ({ state, operations }) => {
  const { t } = useVortexI18n();
  const { tokens } = useVortexTheme();
  const { isNewSettlementModalOpen, setIsNewSettlementModalOpen, newSettlementForm, setNewSettlementForm, actionLoading } = state;
  const { handleCreateSettlement } = operations;

  return (
    <VortexModal
      tokens={tokens}
      isOpen={isNewSettlementModalOpen}
      onClose={() => setIsNewSettlementModalOpen(false)}
      title={t('Generar Nueva Liquidación de Socio Comercial')}
      maxWidthClass="max-w-3xl"
    >
      <form onSubmit={handleCreateSettlement} className="space-y-4">
        <div className="grid grid-cols-1 sm:grid-cols-2 gap-4">
          <div>
            <label className="text-xs font-semibold block mb-1">Nombre del Socio Comercial</label>
            <VortexInput
              value={newSettlementForm.partnerName}
              onChange={(val) => setNewSettlementForm((prev) => ({ ...prev, partnerName: val }))}
              size="sm"
            />
          </div>
          <div>
            <label className="text-xs font-semibold block mb-1">RFC del Socio</label>
            <VortexInput
              value={newSettlementForm.partnerTaxId}
              onChange={(val) => setNewSettlementForm((prev) => ({ ...prev, partnerTaxId: val }))}
              size="sm"
            />
          </div>
          <div>
            <label className="text-xs font-semibold block mb-1">Cuenta CLABE para Dispersión</label>
            <VortexInput
              value={newSettlementForm.bankAccountClabe}
              onChange={(val) => setNewSettlementForm((prev) => ({ ...prev, bankAccountClabe: val }))}
              size="sm"
            />
          </div>
          <div>
            <label className="text-xs font-semibold block mb-1">{t('Observaciones')}</label>
            <VortexInput
              value={newSettlementForm.remarks || ''}
              onChange={(val) => setNewSettlementForm((prev) => ({ ...prev, remarks: val }))}
              size="sm"
            />
          </div>
        </div>

        <div className="p-3 rounded-lg border text-xs text-[var(--vtx-textSecondary)] text-[var(--vtx-textMuted)]">
          <p className="font-semibold mb-1">Viaje inicial precargado para cálculo:</p>
          <p>Ruta: Monterrey → Querétaro | Flete: $38,000.00 | Comisión: 85% ($32,300.00) | Deducción Diésel: $6,200.00</p>
        </div>

        <div className="flex justify-end gap-2 pt-2">
          <VortexButton variant="ghost" onClick={() => setIsNewSettlementModalOpen(false)}>
            
            {t('Cerrar')}
          </VortexButton>
          <VortexButton variant="primary" type="submit" loading={actionLoading} disabled={actionLoading}>
            {actionLoading ? 'Generando...' : 'Crear Liquidación'}
          </VortexButton>
        </div>
      </form>
    </VortexModal>
  );
};
