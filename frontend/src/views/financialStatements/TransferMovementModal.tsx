import React from 'react';
import {
  VortexModal,
  VortexButton,
  VortexValidatedInput, useVortexI18n,
} from '../../components/vortex';
import { TransferDataState } from './types';

interface TransferMovementModalProps {
  isOpen: boolean;
  onClose: () => void;
  transferData: TransferDataState;
  setTransferData: React.Dispatch<React.SetStateAction<TransferDataState>>;
  onSubmit: (e: React.FormEvent) => void;
}

export const TransferMovementModal: React.FC<TransferMovementModalProps> = ({
  isOpen,
  onClose,
  transferData,
  setTransferData,
  onSubmit,
}) => {
  const { t } = useVortexI18n();
  return (
    <VortexModal
      isOpen={isOpen}
      onClose={onClose}
      title="Reclasificación y Traspaso de Partida Contable"
      subtitle="Transferencia y reclasificación de saldos entre cuentas contables con registro de auditoría."
    >
      <form onSubmit={onSubmit} className="space-y-4">
        <div className="grid grid-cols-2 gap-3">
          <VortexValidatedInput
            label="Cuenta de Origen"
            value={transferData.sourceAccountCode}
            onChange={(val) => setTransferData({ ...transferData, sourceAccountCode: val })}
            ruleType="REQUIRED"
          />
          <VortexValidatedInput
            label="Cuenta de Destino"
            value={transferData.targetAccountCode}
            onChange={(val) => setTransferData({ ...transferData, targetAccountCode: val })}
            ruleType="REQUIRED"
          />
        </div>

        <VortexValidatedInput
          label="Importe a Reclasificar (MXN)"
          value={transferData.amountMxn}
          onChange={(val) => setTransferData({ ...transferData, amountMxn: val })}
          ruleType="DECIMAL"
        />

        <VortexValidatedInput
          label="Justificación Contable de la Reclasificación"
          value={transferData.reclassificationReason}
          onChange={(val) => setTransferData({ ...transferData, reclassificationReason: val })}
          ruleType="REQUIRED"
        />

        <VortexValidatedInput
          label="Token HMAC de Aprobación Dual (Opcional / Requerido por política)"
          value={transferData.authorizationTokenHmac}
          onChange={(val) => setTransferData({ ...transferData, authorizationTokenHmac: val })}
          ruleType="CUSTOM"
        />

        <div className="flex justify-end gap-3 pt-4 border-t border-[color:var(--vtx-borderDefault)]">
          <VortexButton variant="secondary" onClick={onClose}>
            
            {t('Cancelar')}
          </VortexButton>
          <VortexButton variant="primary" type="submit">
            Ejecutar Traspaso Contable
          </VortexButton>
        </div>
      </form>
    </VortexModal>
  );
};
