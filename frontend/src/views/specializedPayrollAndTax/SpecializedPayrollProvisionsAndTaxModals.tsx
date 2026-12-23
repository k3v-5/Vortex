import React from 'react';
import { Layers, Building2 } from 'lucide-react';
import {
  VortexModal,
  VortexButton,
  VortexInput,
  VortexSelect, useVortexI18n
} from '../../components/vortex';
import { useSpecializedPayrollForms } from './useSpecializedPayrollForms';

interface SpecializedPayrollProvisionsAndTaxModalsProps {
  forms: ReturnType<typeof useSpecializedPayrollForms>;
  onCreateProvision: (e: React.FormEvent) => Promise<void>;
  onUpsertStateTax: (e: React.FormEvent) => Promise<void>;
}

export const SpecializedPayrollProvisionsAndTaxModals: React.FC<SpecializedPayrollProvisionsAndTaxModalsProps> = ({
  forms,
  onCreateProvision,
  onUpsertStateTax
}) => {
  const { t } = useVortexI18n();
  const {
    showProvisionModal,
    setShowProvisionModal,
    showStateTaxModal,
    setShowStateTaxModal,
    provisionForm,
    setProvisionForm,
    stateTaxForm,
    setStateTaxForm
  } = forms;

  return (
    <>
      {showProvisionModal && (
        <VortexModal
          isOpen={true}
          onClose={() => setShowProvisionModal(false)}
          title={
            <>
              <Layers className="w-4 h-4 text-[var(--vtx-semanticCritText)]" />
              <span>Nueva Regla de Provisión de Pasivo</span>
            </>
          }
          maxWidthClass="max-w-md"
        >
          <form onSubmit={onCreateProvision} className="space-y-3 text-xs">
            <VortexInput
              label="Código de Provisión"
              value={provisionForm.provisionCode}
              onChange={(val) => setProvisionForm({ ...provisionForm, provisionCode: val })}
              required
            />

            <VortexInput
              label={t('Nombre')}
              value={provisionForm.name}
              onChange={(val) => setProvisionForm({ ...provisionForm, name: val })}
              required
            />

            <div className="grid grid-cols-2 gap-3">
              <VortexInput
                label="% Devengado Mensual"
                type="number"
                step="0.01"
                value={String(provisionForm.monthlyAccrualPercentage)}
                onChange={(val) => setProvisionForm({ ...provisionForm, monthlyAccrualPercentage: parseFloat(val) || 0 })}
                required
              />
              <VortexSelect
                label={t('Departamento')}
                value={provisionForm.departmentScope}
                onChange={(val) => setProvisionForm({ ...provisionForm, departmentScope: String(val) })}
                options={[
                  { value: 'TODOS', label: 'TODOS' },
                  { value: 'OPERACIONES', label: 'OPERACIONES' },
                  { value: 'ADMINISTRATIVO', label: 'ADMINISTRATIVO' },
                  { value: 'MANTENIMIENTO', label: 'MANTENIMIENTO' },
                ]}
              />
            </div>

            <div className="flex justify-end gap-2 pt-2 border-t border-[var(--vtx-borderDefault)]">
              <VortexButton
                variant="secondary"
                onClick={() => setShowProvisionModal(false)}
              >
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton
                type="submit"
                variant="primary"
              >
                Guardar Provisión
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}

      {showStateTaxModal && (
        <VortexModal
          isOpen={true}
          onClose={() => setShowStateTaxModal(false)}
          title={
            <>
              <Building2 className="w-4 h-4 text-[var(--vtx-semanticCritText)]" />
              <span>Configurar Tasa ISN Estatal</span>
            </>
          }
          maxWidthClass="max-w-md"
        >
          <form onSubmit={onUpsertStateTax} className="space-y-3 text-xs">
            <div className="grid grid-cols-2 gap-3">
              <VortexInput
                label="Código Estado"
                value={stateTaxForm.stateCode}
                onChange={(val) => setStateTaxForm({ ...stateTaxForm, stateCode: val })}
                required
              />
              <VortexInput
                label="Nombre Entidad"
                value={stateTaxForm.stateName}
                onChange={(val) => setStateTaxForm({ ...stateTaxForm, stateName: val })}
                required
              />
            </div>

            <div className="grid grid-cols-2 gap-3">
              <VortexInput
                label="Tasa ISN (%)"
                type="number"
                step="0.01"
                value={String(stateTaxForm.taxRatePercentage)}
                onChange={(val) => setStateTaxForm({ ...stateTaxForm, taxRatePercentage: parseFloat(val) || 0 })}
                required
              />
              <VortexInput
                label="Base Salarial Mensual ($)"
                type="number"
                step="0.01"
                value={String(stateTaxForm.monthlyEstimatedBase)}
                onChange={(val) => setStateTaxForm({ ...stateTaxForm, monthlyEstimatedBase: parseFloat(val) || 0 })}
                required
              />
            </div>

            <div className="flex justify-end gap-2 pt-2 border-t border-[var(--vtx-borderDefault)]">
              <VortexButton
                variant="secondary"
                onClick={() => setShowStateTaxModal(false)}
              >
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton
                type="submit"
                variant="primary"
              >
                Guardar Tasa ISN
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}
    </>
  );
};
