import React from 'react';
import {
  VortexModal,
  VortexInput,
  VortexTextarea,
  VortexCheckbox,
  VortexButton,
 useVortexI18n, } from '../../components/vortex';
import type { ShippingOrderSpecializedState } from './useShippingOrderSpecializedState';

export interface ShippingOrderSpecializedPricingModalProps {
  state: ShippingOrderSpecializedState;
  onUpdatePricing: () => Promise<void>;
}

export const ShippingOrderSpecializedPricingModal: React.FC<ShippingOrderSpecializedPricingModalProps> = ({
  state,
  onUpdatePricing,
}) => {
  const { t } = useVortexI18n();
  const {
    isUpdatePricingOpen,
    setIsUpdatePricingOpen,
    selectedPricingItem,
    newSubtotal,
    setNewSubtotal,
    modificationReason,
    setModificationReason,
    isSpecialB1,
    setIsSpecialB1,
    loading,
  } = state;

  return (
    <VortexModal
      isOpen={isUpdatePricingOpen}
      onClose={() => setIsUpdatePricingOpen(false)}
      title={t('Ajuste y Modificación de Tarifa de Pedido')}
    >
      <div style={{ display: 'flex', flexDirection: 'column', gap: 16, padding: '8px 0' }}>
        <VortexInput
          label="Concepto de Cobro"
          readOnly
          value={`${selectedPricingItem?.chargeConceptCode || ''} - ${selectedPricingItem?.chargeConceptDescription || ''}`}
        />

        <div style={{ display: 'grid', gridTemplateColumns: '1fr 1fr', gap: 12 }}>
          <VortexInput
            label="Subtotal Anterior"
            readOnly
            value={`$${(selectedPricingItem?.subtotal || 0).toLocaleString('es-MX', { minimumFractionDigits: 2 })}`}
          />

          <VortexInput
            label="Nuevo Subtotal *"
            type="number"
            step="0.01"
            value={newSubtotal}
            onChange={(val) => setNewSubtotal(parseFloat(val) || 0)}
          />
        </div>

        <VortexTextarea
          label="Motivo o Justificación del Cambio *"
          rows={3}
          value={modificationReason}
          onChange={(val) => setModificationReason(val)}
          placeholder={t('Ej. Ajuste autorizado por gerencia comercial por cambio de volumen...')}
        />

        <VortexCheckbox
          label="Aplicar Tarifa Especial B1 (Cobro preferencial pactado)"
          checked={isSpecialB1}
          onChange={(checked) => setIsSpecialB1(checked)}
        />

        <div style={{ display: 'flex', justifyContent: 'flex-end', gap: 8, marginTop: 12 }}>
          <VortexButton variant="secondary" size="md" onClick={() => setIsUpdatePricingOpen(false)}>
            
            {t('Cancelar')}
          </VortexButton>
          <VortexButton
            variant="primary"
            size="md"
            onClick={onUpdatePricing}
            loading={loading} disabled={loading || newSubtotal <= 0}
          >
            Guardar Modificación
          </VortexButton>
        </div>
      </div>
    </VortexModal>
  );
};
