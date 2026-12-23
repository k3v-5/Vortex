import React from 'react';
import {
  VortexModal,
  VortexButton,
  VortexValidatedInput,
 useVortexI18n, } from '../../components/vortex';
import { ClosePeriodState } from './types';

interface ClosePeriodModalProps {
  isOpen: boolean;
  onClose: () => void;
  closePeriodData: ClosePeriodState;
  setClosePeriodData: React.Dispatch<React.SetStateAction<ClosePeriodState>>;
  onSubmit: (e: React.FormEvent) => void;
}

export const ClosePeriodModal: React.FC<ClosePeriodModalProps> = ({
  isOpen,
  onClose,
  closePeriodData,
  setClosePeriodData,
  onSubmit,
}) => {
  const { t } = useVortexI18n();
  return (
    <VortexModal
      isOpen={isOpen}
      onClose={onClose}
      title={t('Cerrar Periodo Contable Mensual')}
      subtitle={t('El cierre congelará las pólizas y generará el hash criptográfico Control de auditoría.')}
    >
      <form onSubmit={onSubmit} className="space-y-4">
        <div className="p-3 bg-[color:var(--vtx-semanticWarnBg)] border border-[color:var(--vtx-semanticWarnBorder)] rounded-lg text-xs text-[color:var(--vtx-semanticWarnText)]">
          <strong>Atención:</strong> Una vez cerrado el mes, cualquier modificación requerirá reapertura autorizada por la
          Contraloría General conforme a las políticas corporativas y auditoría fiscal.
        </div>

        <div className="grid grid-cols-2 gap-3">
          <VortexValidatedInput
            label={t('Año Fiscal')}
            value={String(closePeriodData.fiscalYear)}
            onChange={(val) =>
              setClosePeriodData({ ...closePeriodData, fiscalYear: parseInt(val, 10) || 2026 })
            }
            ruleType="REQUIRED"
          />
          <VortexValidatedInput
            label="Mes a Cerrar (1-12)"
            value={String(closePeriodData.fiscalMonth)}
            onChange={(val) =>
              setClosePeriodData({ ...closePeriodData, fiscalMonth: parseInt(val, 10) || 10 })
            }
            ruleType="REQUIRED"
          />
        </div>

        <VortexValidatedInput
          label="Token de Firma de Autorización (Opcional / Requerido por política)"
          value={closePeriodData.authorizationTokenHmac}
          onChange={(val) =>
            setClosePeriodData({ ...closePeriodData, authorizationTokenHmac: val })
          }
          ruleType="CUSTOM"
        />

        <div className="flex justify-end gap-3 pt-4 border-t border-[color:var(--vtx-borderDefault)]">
          <VortexButton variant="secondary" onClick={onClose}>
            
            {t('Cancelar')}
          </VortexButton>
          <VortexButton variant="primary" type="submit">
            Confirmar Cierre de Periodo
          </VortexButton>
        </div>
      </form>
    </VortexModal>
  );
};
