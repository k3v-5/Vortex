import React from 'react';
import {
  VortexModal,
  VortexButton,
  VortexInput,
  VortexSelect,
  VortexCheckbox,
  VortexTextarea, useVortexI18n,
} from '../../components/vortex';
import type {
  AccountingPeriodDto,
  DiotLayoutResultDto,
} from '../../types/modular-engine';
import type { NewAccountFormState } from './types';

interface GeneralLedgerAccountAndPeriodModalsProps {
  newAccountModalOpen: boolean;
  setNewAccountModalOpen: (open: boolean) => void;
  newAccountForm: NewAccountFormState;
  setNewAccountForm: React.Dispatch<React.SetStateAction<NewAccountFormState>>;
  handleCreateAccount: (e: React.FormEvent) => Promise<void>;
  periodLocksModal: AccountingPeriodDto | null;
  setPeriodLocksModal: React.Dispatch<React.SetStateAction<AccountingPeriodDto | null>>;
  handleUpdatePeriodLocks: (e: React.FormEvent) => Promise<void>;
  diotResultModal: DiotLayoutResultDto | null;
  setDiotResultModal: (res: DiotLayoutResultDto | null) => void;
  showToast: (text: string, type?: 'success' | 'error' | 'info') => void;
}

export const GeneralLedgerAccountAndPeriodModals: React.FC<GeneralLedgerAccountAndPeriodModalsProps> = ({
  newAccountModalOpen,
  setNewAccountModalOpen,
  newAccountForm,
  setNewAccountForm,
  handleCreateAccount,
  periodLocksModal,
  setPeriodLocksModal,
  handleUpdatePeriodLocks,
  diotResultModal,
  setDiotResultModal,
  showToast,
}) => {
  const { t } = useVortexI18n();
  return (
    <>
      {newAccountModalOpen && (
        <VortexModal
          isOpen={true}
          onClose={() => setNewAccountModalOpen(false)}
          title={<>Alta de Cuenta Contable</>}
          maxWidthClass="max-w-lg"
        >
          <form onSubmit={handleCreateAccount} className="space-y-3 text-sm">
            <div className="grid grid-cols-2 gap-3">
              <div>
                <label className="block text-xs text-[var(--vtx-textMuted)] mb-1">Código de Cuenta</label>
                <VortexInput
                  value={newAccountForm.accountCode}
                  onChange={(val) => setNewAccountForm((prev) => ({ ...prev, accountCode: val }))}
                  placeholder="ej. 601.02.001"
                />
              </div>
              <div>
                <label className="block text-xs text-[var(--vtx-textMuted)] mb-1">Código Agrupador SAT</label>
                <VortexInput
                  value={newAccountForm.satGroupCode}
                  onChange={(val) => setNewAccountForm((prev) => ({ ...prev, satGroupCode: val }))}
                  placeholder="ej. 601.02"
                />
              </div>
            </div>

            <div>
              <label className="block text-xs text-[var(--vtx-textMuted)] mb-1">{t('Nombre de la Cuenta')}</label>
              <VortexInput
                value={newAccountForm.accountName}
                onChange={(val) => setNewAccountForm((prev) => ({ ...prev, accountName: val }))}
              />
            </div>

            <div className="grid grid-cols-2 gap-3">
              <div>
                <label className="block text-xs text-[var(--vtx-textMuted)] mb-1">{t('Naturaleza')}</label>
                <VortexSelect
                  value={newAccountForm.nature}
                  onChange={(val) => setNewAccountForm((prev) => ({ ...prev, nature: Number(val) }))}
                  options={[
                    { value: 1, label: '1 - Deudora' },
                    { value: 2, label: '2 - Acreedora' },
                  ]}
                />
              </div>
              <div>
                <label className="block text-xs text-[var(--vtx-textMuted)] mb-1">{t('Clasificación')}</label>
                <VortexSelect
                  value={newAccountForm.classification}
                  onChange={(val) =>
                    setNewAccountForm((prev) => ({ ...prev, classification: Number(val) }))
                  }
                  options={[
                    { value: 1, label: '1 - Activo' },
                    { value: 2, label: '2 - Pasivo' },
                    { value: 3, label: '3 - Capital' },
                    { value: 5, label: '5 - Resultados Deudoras (Gastos)' },
                    { value: 4, label: '4 - Resultados Acreedoras (Ingresos)' },
                  ]}
                />
              </div>
            </div>

            <div className="flex items-center justify-end gap-3 pt-3 border-t border-[var(--vtx-borderStrong)]">
              <VortexButton
                type="button"
                variant="secondary"
                onClick={() => setNewAccountModalOpen(false)}
              >
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton
                type="submit"
                variant="primary"
              >
                
                {t('Guardar Cuenta')}
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}

      {periodLocksModal && (
        <VortexModal
          isOpen={true}
          onClose={() => setPeriodLocksModal(null)}
          title={
            <>
              Candados de Periodo {periodLocksModal.fiscalYear}-
              {String(periodLocksModal.fiscalMonth).padStart(2, '0')}
            </>
          }
          maxWidthClass="max-w-md"
        >
          <form onSubmit={handleUpdatePeriodLocks} className="space-y-3 text-sm">
            <div>
              <label className="block text-xs text-[var(--vtx-textMuted)] mb-1">Estatus del Periodo</label>
              <VortexSelect
                value={periodLocksModal.status}
                onChange={(val) =>
                  setPeriodLocksModal((prev) =>
                    prev ? { ...prev, status: Number(val) as 1 | 2 | 3 } : null
                  )
                }
                options={[
                  { value: 1, label: '1 - Abierto (Permite Afectación)' },
                  { value: 3, label: '3 - En Auditoría (Sólo Revisor)' },
                  { value: 2, label: '2 - Cerrado (Bloqueo Total)' },
                ]}
              />
            </div>

            <div className="space-y-2 pt-2">
              <VortexCheckbox
                checked={periodLocksModal.isBankingClosed}
                onChange={(checked) =>
                  setPeriodLocksModal((prev) =>
                    prev ? { ...prev, isBankingClosed: checked } : null
                  )
                }
                label="Bloquear módulo de Bancos / Tesorería"
              />
              <VortexCheckbox
                checked={periodLocksModal.isAccountsPayableClosed}
                onChange={(checked) =>
                  setPeriodLocksModal((prev) =>
                    prev ? { ...prev, isAccountsPayableClosed: checked } : null
                  )
                }
                label="Bloquear módulo de Cuentas por Pagar (CxP)"
              />
              <VortexCheckbox
                checked={periodLocksModal.isAccountsReceivableClosed}
                onChange={(checked) =>
                  setPeriodLocksModal((prev) =>
                    prev ? { ...prev, isAccountsReceivableClosed: checked } : null
                  )
                }
                label="Bloquear módulo de Cuentas por Cobrar (CxC)"
              />
              <VortexCheckbox
                checked={periodLocksModal.isPayrollClosed}
                onChange={(checked) =>
                  setPeriodLocksModal((prev) =>
                    prev ? { ...prev, isPayrollClosed: checked } : null
                  )
                }
                label="Bloquear módulo de Nómina"
              />
              <VortexCheckbox
                checked={periodLocksModal.isBillingClosed}
                onChange={(checked) =>
                  setPeriodLocksModal((prev) =>
                    prev ? { ...prev, isBillingClosed: checked } : null
                  )
                }
                label="Bloquear módulo de Facturación"
              />
            </div>

            <div className="flex items-center justify-end gap-3 pt-3 border-t border-[var(--vtx-borderStrong)]">
              <VortexButton
                type="button"
                variant="secondary"
                onClick={() => setPeriodLocksModal(null)}
              >
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton
                type="submit"
                variant="primary"
              >
                Actualizar Candados
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}

      {diotResultModal && (
        <VortexModal
          isOpen={true}
          onClose={() => setDiotResultModal(null)}
          title={<>Layout Generado DIOT (Formato A-29 SAT)</>}
          maxWidthClass="max-w-2xl"
        >
          <div className="space-y-2">
            <label className="block text-xs text-[var(--vtx-textMuted)]">
              Texto Delimitado por Plecas (|) para Carga Masiva SAT:
            </label>
            <VortexTextarea
              readOnly
              value={diotResultModal.pipeDelimitedLayoutText}
              rows={8}
            />
          </div>

          <div className="flex items-center justify-end gap-3 pt-2">
            <VortexButton
              variant="secondary"
              onClick={() => {
                navigator.clipboard.writeText(diotResultModal.pipeDelimitedLayoutText);
                showToast('Layout copiado al portapapeles.', 'success');
              }}
            >
              📋 Copiar al Portapapeles
            </VortexButton>
            <VortexButton
              variant="primary"
              onClick={() => setDiotResultModal(null)}
            >
              
              {t('Cerrar')}
            </VortexButton>
          </div>
        </VortexModal>
      )}
    </>
  );
};
