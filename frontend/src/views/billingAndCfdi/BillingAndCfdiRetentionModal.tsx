import React from 'react';
import {
  VortexModal,
  VortexInput,
  VortexSelect,
  VortexButton, useVortexI18n,
} from '../../components/vortex';
import type { CreateRetentionPaymentRequest } from '../../types/modular-engine';
import { computeFreightRetentionAmount } from '../../utils/fiscalTaxRates';

interface BillingAndCfdiRetentionModalProps {
  isOpen: boolean;
  onClose: () => void;
  newRetention: CreateRetentionPaymentRequest;
  setNewRetention: React.Dispatch<React.SetStateAction<CreateRetentionPaymentRequest>>;
  onSubmit: (e: React.FormEvent) => Promise<void>;
}

export const BillingAndCfdiRetentionModal: React.FC<BillingAndCfdiRetentionModalProps> = ({
  isOpen,
  onClose,
  newRetention,
  setNewRetention,
  onSubmit,
}) => {
  const { t } = useVortexI18n();
  return (
    <VortexModal
      isOpen={isOpen}
      onClose={onClose}
      title="Nueva Constancia de Retención SAT"
      maxWidthClass="max-w-lg"
    >
      <form onSubmit={onSubmit} className="space-y-4">
        <div className="grid grid-cols-2 gap-4">
          <VortexInput
            label={t('Folio Interno')}
            required
            value={newRetention.folioInt}
            onChange={(val) => setNewRetention({ ...newRetention, folioInt: val })}
          />
          <VortexSelect
            label="Clave Retención SAT"
            value={newRetention.cveRetenc}
            onChange={(val) => setNewRetention({ ...newRetention, cveRetenc: val })}
            options={[
              { value: '18', label: '18 - Servicios autotransporte federal (4% IVA)' },
              { value: '14', label: '14 - Dividendos o utilidades distribuidas' },
              { value: '26', label: '26 - Pagos a residentes en el extranjero' },
            ]}
          />
        </div>

        <VortexInput
          label={t('RFC Receptor')}
          required
          maxLength={13}
          value={newRetention.rfcReceptor}
          onChange={(val) => setNewRetention({ ...newRetention, rfcReceptor: val })}
        />

        <VortexInput
          label="Razón Social Receptor"
          required
          value={newRetention.nombreReceptor}
          onChange={(val) => setNewRetention({ ...newRetention, nombreReceptor: val })}
        />

        <div className="grid grid-cols-2 gap-4">
          <VortexInput
            label="Monto Operación (MXN)"
            type="number"
            required
            value={newRetention.montoTotOperacion}
            onChange={(val) => {
              const op = Number(val);
              const ret = computeFreightRetentionAmount(op);
              setNewRetention({
                ...newRetention,
                montoTotOperacion: op,
                montoTotGrav: op,
                baseRetencionIva: op,
                montoTotRet: ret,
              });
            }}
          />
          <VortexInput
            label="Retención (4% IVA)"
            type="number"
            required
            value={newRetention.montoTotRet}
            onChange={(val) =>
              setNewRetention({ ...newRetention, montoTotRet: Number(val) })
            }
          />
        </div>

        <div className="flex justify-end gap-2 pt-4 border-t border-[var(--vtx-borderDefault)]">
          <VortexButton
            variant="secondary"
            size="sm"
            onClick={onClose}
          >
            
            {t('Cancelar')}
          </VortexButton>
          <VortexButton
            type="submit"
            variant="primary"
            size="sm"
          >
            Guardar Retención
          </VortexButton>
        </div>
      </form>
    </VortexModal>
  );
};
