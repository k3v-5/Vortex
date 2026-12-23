import React from 'react';
import {
  VortexModal,
  VortexButton,
  VortexValidatedInput,
  VortexSelect,
  VortexCheckbox,
 useVortexI18n, } from '../../components/vortex';
import { NewConfigState } from './types';

interface NewConfigModalProps {
  isOpen: boolean;
  onClose: () => void;
  newConfig: NewConfigState;
  setNewConfig: React.Dispatch<React.SetStateAction<NewConfigState>>;
  onSubmit: (e: React.FormEvent) => void;
}

export const NewConfigModal: React.FC<NewConfigModalProps> = ({
  isOpen,
  onClose,
  newConfig,
  setNewConfig,
  onSubmit,
}) => {
  const { t } = useVortexI18n();
  return (
    <VortexModal
      isOpen={isOpen}
      onClose={onClose}
      title={t('Crear Configuración de Estado Financiero')}
      subtitle={t('Estructura formal para emisión de Balance General o Estado de Resultados conforme a NIF.')}
    >
      <form onSubmit={onSubmit} className="space-y-4">
        <VortexValidatedInput
          label="Nombre de la Configuración"
          value={newConfig.name}
          onChange={(val) => setNewConfig({ ...newConfig, name: val })}
          ruleType="REQUIRED"
        />

        <div>
          <label className="text-xs font-semibold text-[color:var(--vtx-textPrimary)] block mb-1">
            Tipo de Estado Financiero
          </label>
          <VortexSelect
            value={newConfig.statementType}
            onChange={(val) => setNewConfig({ ...newConfig, statementType: val })}
            className="w-full bg-[color:var(--vtx-bgElevated)] border border-[color:var(--vtx-borderDefault)] text-[var(--vtx-textPrimary)] rounded px-3 py-2 text-xs"
          >
            <option value="EstadoResultados">Estado de Resultados (P&L)</option>
            <option value="BalanceGeneral">Balance General (Situación Financiera)</option>
          </VortexSelect>
        </div>

        <div className="grid grid-cols-2 gap-3">
          <VortexValidatedInput
            label="Contador Público Titular"
            value={newConfig.accountantName}
            onChange={(val) => setNewConfig({ ...newConfig, accountantName: val })}
            ruleType="REQUIRED"
          />
          <VortexValidatedInput
            label="Cédula Profesional"
            value={newConfig.professionalLicense}
            onChange={(val) => setNewConfig({ ...newConfig, professionalLicense: val })}
            ruleType="REQUIRED"
          />
        </div>

        <div className="grid grid-cols-2 gap-3">
          <VortexValidatedInput
            label="Autoriza (CFO / Dirección)"
            value={newConfig.authorizerName}
            onChange={(val) => setNewConfig({ ...newConfig, authorizerName: val })}
            ruleType="REQUIRED"
          />
          <VortexValidatedInput
            label="Puesto de Quien Autoriza"
            value={newConfig.authorizerPosition}
            onChange={(val) => setNewConfig({ ...newConfig, authorizerPosition: val })}
            ruleType="REQUIRED"
          />
        </div>

        <VortexValidatedInput
          label="Leyenda Institucional de Reporte"
          value={newConfig.reportLegend}
          onChange={(val) => setNewConfig({ ...newConfig, reportLegend: val })}
          ruleType="REQUIRED"
        />

        <div className="flex items-center gap-2 pt-2">
          <VortexCheckbox
            id="chkBudget"
            checked={newConfig.compareAgainstBudget}
            onChange={(chk) => setNewConfig({ ...newConfig, compareAgainstBudget: chk })}
            label="Habilitar comparación mensual y anual contra Presupuesto Autorizado"
          />
        </div>

        <div className="flex justify-end gap-3 pt-4 border-t border-[color:var(--vtx-borderDefault)]">
          <VortexButton variant="secondary" onClick={onClose}>
            
            {t('Cancelar')}
          </VortexButton>
          <VortexButton variant="primary" type="submit">
            Guardar Estructura
          </VortexButton>
        </div>
      </form>
    </VortexModal>
  );
};
