import React from 'react';
import {
  VortexModal,
  VortexInput,
  VortexSelect,
  VortexCheckbox,
  VortexButton,
 useVortexI18n, } from '../../components/vortex';
import { CreateElectronicAccountPayload } from './types';

interface AccountModalProps {
  isOpen: boolean;
  onClose: () => void;
  accountForm: CreateElectronicAccountPayload;
  setAccountForm: React.Dispatch<React.SetStateAction<CreateElectronicAccountPayload>>;
  onSubmit: (e: React.FormEvent) => Promise<void>;
}

export const ElectronicAccountingAccountModal: React.FC<AccountModalProps> = ({
  isOpen,
  onClose,
  accountForm,
  setAccountForm,
  onSubmit,
}) => {
  const { t } = useVortexI18n();
  return (
    <VortexModal
      isOpen={isOpen}
      onClose={onClose}
      title={t('Alta de Cuenta en Catálogo Maestro')}
      maxWidthClass="max-w-2xl"
    >
      <form onSubmit={onSubmit} className="space-y-4">
        <div className="grid grid-cols-1 sm:grid-cols-2 gap-4">
          <div>
            <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] mb-1">
              
              {t('Número de Cuenta')}
            </label>
            <VortexInput
              placeholder="ej. 1101-002-000"
              value={accountForm.accountNumber}
              onChange={(val) => setAccountForm({ ...accountForm, accountNumber: val })}
              size="sm"
            />
          </div>
          <div>
            <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] mb-1">
              
              {t('Nombre de la Cuenta')}
            </label>
            <VortexInput
              placeholder={t('Descripción de la cuenta')}
              value={accountForm.accountName}
              onChange={(val) => setAccountForm({ ...accountForm, accountName: val })}
              size="sm"
            />
          </div>
          <div>
            <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] mb-1">
              Tipo de Cuenta
            </label>
            <VortexSelect
              value={accountForm.accountType}
              onChange={(val) => setAccountForm({ ...accountForm, accountType: val })}
              size="sm"
              options={[
                { value: 'ACTIVO', label: 'ACTIVO' },
                { value: 'PASIVO', label: 'PASIVO' },
                { value: 'CAPITAL', label: 'CAPITAL' },
                { value: 'RESULTADOS_DEUDORAS', label: 'RESULTADOS (DEUDORA - COSTO/GASTO)' },
                { value: 'RESULTADOS_ACREEDORAS', label: 'RESULTADOS (ACREEDORA - INGRESO)' },
                { value: 'ORDEN', label: 'CUENTAS DE ORDEN' },
              ]}
            />
          </div>
          <div>
            <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] mb-1">
              Naturaleza Contable
            </label>
            <VortexSelect
              value={accountForm.nature}
              onChange={(val) => setAccountForm({ ...accountForm, nature: val })}
              size="sm"
              options={[
                { value: 'DEUDORA', label: 'DEUDORA' },
                { value: 'ACREEDORA', label: 'ACREEDORA' },
              ]}
            />
          </div>
          <div>
            <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] mb-1">
              Código Agrupador SAT (Anexo 24)
            </label>
            <VortexInput
              placeholder="ej. 102.01"
              value={accountForm.satGroupingCode || ''}
              onChange={(val) => setAccountForm({ ...accountForm, satGroupingCode: val })}
              size="sm"
            />
          </div>
          <div className="flex items-center gap-2 pt-6">
            <VortexCheckbox
              label="Cuenta afectable (permite registrar asientos directos)"
              checked={accountForm.isAffectable}
              onChange={(checked) => setAccountForm({ ...accountForm, isAffectable: checked })}
            />
          </div>
        </div>
        <div className="flex justify-end gap-2 pt-4 border-t border-[var(--vtx-borderDefault)]">
          <VortexButton variant="secondary" onClick={onClose}>
            
            {t('Cancelar')}
          </VortexButton>
          <VortexButton variant="primary" type="submit">
            
            {t('Guardar Cuenta')}
          </VortexButton>
        </div>
      </form>
    </VortexModal>
  );
};
