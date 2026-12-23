import React from 'react';
import {
  VortexModal,
  VortexInput,
  VortexTextarea,
  VortexButton, useVortexI18n,
} from '../../components/vortex';
import type { CloneFreightOrderDto } from '../../types/modular-engine';

interface FreightOrderCloneModalProps {
  isOpen: boolean;
  onClose: () => void;
  cloneForm: CloneFreightOrderDto;
  setCloneForm: React.Dispatch<React.SetStateAction<CloneFreightOrderDto>>;
  onCloneOrder: () => Promise<void>;
  loading: boolean;
}

export const FreightOrderCloneModal: React.FC<FreightOrderCloneModalProps> = ({
  isOpen,
  onClose,
  cloneForm,
  setCloneForm,
  onCloneOrder,
  loading,
}) => {
  const { t } = useVortexI18n();
  if (!isOpen) return null;

  return (
    <VortexModal
      isOpen={isOpen}
      onClose={onClose}
      title={<>Clonar Pedido de Carga a Nueva Fecha</>}
      maxWidthClass="max-w-md"
    >
      <div className="space-y-3 text-xs">
        <VortexInput
          label="Nueva Fecha Programada de Carga:"
          type="date"
          required
          value={cloneForm.targetScheduledLoadingDateUtc.split('T')[0]}
          onChange={(val) => setCloneForm({ ...cloneForm, targetScheduledLoadingDateUtc: val + 'T08:00:00Z' })}
        />

        <VortexInput
          label="Nueva Fecha Estimada de Entrega:"
          type="date"
          required
          value={cloneForm.targetEstimatedDeliveryDateUtc.split('T')[0]}
          onChange={(val) => setCloneForm({ ...cloneForm, targetEstimatedDeliveryDateUtc: val + 'T18:00:00Z' })}
        />

        <VortexInput
          label="Orden de Compra Cliente:"
          value={cloneForm.customerPurchaseOrder || ''}
          onChange={(val) => setCloneForm({ ...cloneForm, customerPurchaseOrder: val })}
        />

        <VortexTextarea
          label="Notas de Clonación:"
          rows={2}
          value={cloneForm.notes || ''}
          onChange={(val) => setCloneForm({ ...cloneForm, notes: val })}
        />

        <div className="flex justify-end gap-2 pt-3 border-t">
          <VortexButton
            variant="secondary"
            onClick={onClose}
          >
            
            {t('Cancelar')}
          </VortexButton>
          <VortexButton
            variant="primary"
            onClick={onCloneOrder}
            loading={loading} disabled={loading}
          >
            Duplicar y Generar Folio
          </VortexButton>
        </div>
      </div>
    </VortexModal>
  );
};
