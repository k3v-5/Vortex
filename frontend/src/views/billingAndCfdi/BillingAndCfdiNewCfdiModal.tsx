import React from 'react';
import {
  VortexModal,
  VortexInput,
  VortexSelect,
  VortexButton,
 useVortexI18n, } from '../../components/vortex';
import type { CreateCfdiDocumentRequest } from '../../types/modular-engine';

interface BillingAndCfdiNewCfdiModalProps {
  isOpen: boolean;
  onClose: () => void;
  newCfdi: CreateCfdiDocumentRequest;
  setNewCfdi: React.Dispatch<React.SetStateAction<CreateCfdiDocumentRequest>>;
  onSubmit: (e: React.FormEvent) => Promise<void>;
}

export const BillingAndCfdiNewCfdiModal: React.FC<BillingAndCfdiNewCfdiModalProps> = ({
  isOpen,
  onClose,
  newCfdi,
  setNewCfdi,
  onSubmit,
}) => {
  const { t } = useVortexI18n();
  return (
    <VortexModal
      isOpen={isOpen}
      onClose={onClose}
      title={t('Emitir Nuevo CFDI 4.0')}
      maxWidthClass="max-w-xl"
    >
      <form onSubmit={onSubmit} className="space-y-4">
        <div className="grid grid-cols-2 gap-4">
          <VortexInput
            label={t('Serie')}
            required
            value={newCfdi.serie}
            onChange={(val) => setNewCfdi({ ...newCfdi, serie: val })}
          />
          <VortexInput
            label={t('Folio')}
            required
            value={newCfdi.folio}
            onChange={(val) => setNewCfdi({ ...newCfdi, folio: val })}
          />
        </div>

        <VortexInput
          label={t('RFC Receptor')}
          required
          maxLength={13}
          value={newCfdi.rfcReceptor}
          onChange={(val) => setNewCfdi({ ...newCfdi, rfcReceptor: val })}
        />

        <VortexInput
          label="Razón Social Receptor"
          required
          value={newCfdi.razonSocialReceptor}
          onChange={(val) => setNewCfdi({ ...newCfdi, razonSocialReceptor: val })}
        />

        <div className="grid grid-cols-2 gap-4">
          <VortexInput
            label="Código Postal Receptor"
            required
            maxLength={5}
            value={newCfdi.domicilioFiscalReceptorCp}
            onChange={(val) => setNewCfdi({ ...newCfdi, domicilioFiscalReceptorCp: val })}
          />
          <VortexSelect
            label="Uso CFDI"
            value={newCfdi.usoCfdi}
            onChange={(val) => setNewCfdi({ ...newCfdi, usoCfdi: val })}
            options={[
              { value: 'G03', label: 'G03 - Gastos en general' },
              { value: 'G01', label: 'G01 - Adquisición de mercancías' },
              { value: 'CP01', label: 'CP01 - Pagos' },
              { value: 'S01', label: 'S01 - Sin efectos fiscales' },
            ]}
          />
        </div>

        <div className="grid grid-cols-3 gap-4">
          <VortexInput
            label="Subtotal (MXN)"
            type="number"
            required
            value={newCfdi.subtotal}
            onChange={(val) => setNewCfdi({ ...newCfdi, subtotal: Number(val) })}
          />
          <VortexInput
            label="IVA Trasladado"
            type="number"
            required
            value={newCfdi.impuestosTrasladados}
            onChange={(val) => setNewCfdi({ ...newCfdi, impuestosTrasladados: Number(val) })}
          />
          <VortexInput
            label="Retención IVA (4%)"
            type="number"
            required
            value={newCfdi.impuestosRetenidos}
            onChange={(val) => setNewCfdi({ ...newCfdi, impuestosRetenidos: Number(val) })}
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
            Crear Comprobante
          </VortexButton>
        </div>
      </form>
    </VortexModal>
  );
};
