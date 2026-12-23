import React from 'react';
import {
  VortexModal,
  VortexButton,
  VortexValidatedInput, useVortexI18n,
} from '../../components/vortex';
import { CompanyAccountingParameterDto } from './types';

interface ParamEditModalProps {
  isOpen: boolean;
  onClose: () => void;
  selectedParam: CompanyAccountingParameterDto | null;
  paramValue: string;
  setParamValue: (val: string) => void;
  onSubmit: (e: React.FormEvent) => void;
}

export const ParamEditModal: React.FC<ParamEditModalProps> = ({
  isOpen,
  onClose,
  selectedParam,
  paramValue,
  setParamValue,
  onSubmit,
}) => {
  const { t } = useVortexI18n();
  return (
    <VortexModal
      isOpen={isOpen}
      onClose={onClose}
      title={`Ajustar Parámetro: ${selectedParam?.parameterKey || ''}`}
      subtitle={selectedParam?.description || ''}
    >
      <form onSubmit={onSubmit} className="space-y-4">
        <VortexValidatedInput
          label="Valor del Parámetro"
          value={paramValue}
          onChange={(val) => setParamValue(val)}
          ruleType="REQUIRED"
        />

        {selectedParam?.possibleValues && (
          <p className="text-xs text-[color:var(--vtx-textMuted)]">
            Valores sugeridos: {selectedParam.possibleValues}
          </p>
        )}

        <div className="flex justify-end gap-3 pt-4 border-t border-[color:var(--vtx-borderDefault)]">
          <VortexButton variant="secondary" onClick={onClose}>
            
            {t('Cancelar')}
          </VortexButton>
          <VortexButton variant="primary" type="submit">
            Actualizar Parámetro
          </VortexButton>
        </div>
      </form>
    </VortexModal>
  );
};
