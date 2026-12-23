import React from 'react';
import {
  VortexModal,
  VortexButton,
  VortexInput,
  VortexSelect,
  VortexTextarea,
  VortexCheckbox,
 useVortexI18n, } from '../../components/vortex';
import {
  CreateChartOfAccountPayload,
  ClosePeriodPayload,
  ReopenPeriodPayload,
} from '../../types/modular-engine';

interface AccountingPeriodAndAccountModalsProps {
  showAccountModal: boolean;
  setShowAccountModal: (v: boolean) => void;
  accountPayload: CreateChartOfAccountPayload;
  setAccountPayload: React.Dispatch<React.SetStateAction<CreateChartOfAccountPayload>>;
  handleCreateAccount: (e: React.FormEvent) => void;

  showCloseModal: boolean;
  setShowCloseModal: (v: boolean) => void;
  closePayload: ClosePeriodPayload;
  setClosePayload: React.Dispatch<React.SetStateAction<ClosePeriodPayload>>;
  handleClosePeriod: (e: React.FormEvent) => void;

  showReopenModal: boolean;
  setShowReopenModal: (v: boolean) => void;
  reopenPayload: ReopenPeriodPayload;
  setReopenPayload: React.Dispatch<React.SetStateAction<ReopenPeriodPayload>>;
  reopenUserRole: string;
  setReopenUserRole: (val: string) => void;
  handleReopenPeriod: (e: React.FormEvent) => void;
}

export const AccountingPeriodAndAccountModals: React.FC<AccountingPeriodAndAccountModalsProps> = ({
  showAccountModal,
  setShowAccountModal,
  accountPayload,
  setAccountPayload,
  handleCreateAccount,
  showCloseModal,
  setShowCloseModal,
  closePayload,
  setClosePayload,
  handleClosePeriod,
  showReopenModal,
  setShowReopenModal,
  reopenPayload,
  setReopenPayload,
  reopenUserRole,
  setReopenUserRole,
  handleReopenPeriod,
}) => {
  const { t } = useVortexI18n();
  return (
    <>
      {showAccountModal && (
        <VortexModal
          isOpen={true}
          onClose={() => setShowAccountModal(false)}
          title="Nueva Cuenta Contable SAT"
          maxWidthClass="max-w-md"
        >
          <form onSubmit={handleCreateAccount} className="space-y-3 text-sm">
            <div>
              <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] mb-1">No. Cuenta (ej. 102.01.005)</label>
              <VortexInput
                type="text"
                value={accountPayload.accountNumber}
                onChange={(val) => setAccountPayload({ ...accountPayload, accountNumber: val })}
                className="font-mono"
                required
              />
            </div>

            <div>
              <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] mb-1">{t('Nombre de la Cuenta')}</label>
              <VortexInput
                type="text"
                value={accountPayload.accountName}
                onChange={(val) => setAccountPayload({ ...accountPayload, accountName: val })}
                required
              />
            </div>

            <div className="grid grid-cols-2 gap-2">
              <div>
                <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] mb-1">Cód. SAT (Anexo 24)</label>
                <VortexInput
                  type="text"
                  value={accountPayload.satGroupingCode}
                  onChange={(val) => setAccountPayload({ ...accountPayload, satGroupingCode: val })}
                  className="font-mono"
                  required
                />
              </div>
              <div>
                <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] mb-1">{t('Nivel')}</label>
                <VortexInput
                  type="number"
                  value={accountPayload.accountLevel}
                  onChange={(val) => setAccountPayload({ ...accountPayload, accountLevel: Number(val) })}
                  min={1}
                  max={10}
                  required
                />
              </div>
            </div>

            <div>
              <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] mb-1">{t('Naturaleza')}</label>
              <VortexSelect
                value={accountPayload.nature}
                onChange={(val) => setAccountPayload({ ...accountPayload, nature: val })}
                options={[
                  { value: 'DEUDORA', label: 'DEUDORA' },
                  { value: 'ACREEDORA', label: 'ACREEDORA' },
                ]}
              />
            </div>

            <div className="flex justify-end gap-2 pt-2">
              <VortexButton
                type="button"
                variant="secondary"
                onClick={() => setShowAccountModal(false)}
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

      {showCloseModal && (
        <VortexModal
          isOpen={true}
          onClose={() => setShowCloseModal(false)}
          title={t('Cierre Mensual Fiscal')}
          maxWidthClass="max-w-md"
        >
          <form onSubmit={handleClosePeriod} className="space-y-3 text-sm">
            <p className="text-xs text-[var(--vtx-textMuted)]">
              El cierre fiscal bloquea el registro o alteración de pólizas contables en el periodo seleccionado.
            </p>

            <div className="grid grid-cols-2 gap-2">
              <div>
                <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] mb-1">{t('Ejercicio')}</label>
                <VortexInput
                  type="number"
                  value={closePayload.fiscalYear}
                  onChange={(val) => setClosePayload({ ...closePayload, fiscalYear: Number(val) })}
                  required
                />
              </div>
              <div>
                <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] mb-1">Mes Fiscal</label>
                <VortexSelect
                  value={closePayload.fiscalMonth}
                  onChange={(val) => setClosePayload({ ...closePayload, fiscalMonth: Number(val) })}
                  options={[
                    { value: 8, label: '08 - Agosto' },
                    { value: 9, label: '09 - Septiembre' },
                    { value: 10, label: '10 - Octubre' },
                  ]}
                />
              </div>
            </div>

            <div className="pt-2">
              <VortexCheckbox
                id="definitiveCheck"
                checked={closePayload.isDefinitiveClosure}
                onChange={(checked) => setClosePayload({ ...closePayload, isDefinitiveClosure: checked })}
                label="Cierre Definitivo (Irreversible bajo normativa fiscal)"
              />
            </div>

            <div className="flex justify-end gap-2 pt-3">
              <VortexButton
                type="button"
                variant="secondary"
                onClick={() => setShowCloseModal(false)}
              >
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton
                type="submit"
                variant="primary"
              >
                Ejecutar Cierre
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}

      {showReopenModal && (
        <VortexModal
          isOpen={true}
          onClose={() => setShowReopenModal(false)}
          title="Reapertura de Periodo Fiscal"
          maxWidthClass="max-w-md"
        >
          <form onSubmit={handleReopenPeriod} className="space-y-3 text-sm">
            <div>
              <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] mb-1">Rol que Autoriza</label>
              <VortexSelect
                value={reopenUserRole}
                onChange={(val) => setReopenUserRole(val)}
                options={[
                  { value: 'CONTRALOR', label: 'Contralor General' },
                  { value: 'DIRECCION_FINANCIERA', label: 'Dirección Financiera' },
                  { value: 'AUXILIAR', label: 'Auxiliar Contable (Sin facultad)' },
                ]}
              />
            </div>

            <div className="grid grid-cols-2 gap-2">
              <div>
                <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] mb-1">{t('Ejercicio')}</label>
                <VortexInput
                  type="number"
                  value={reopenPayload.fiscalYear}
                  onChange={(val) => setReopenPayload({ ...reopenPayload, fiscalYear: Number(val) })}
                  required
                />
              </div>
              <div>
                <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] mb-1">Mes</label>
                <VortexSelect
                  value={reopenPayload.fiscalMonth}
                  onChange={(val) => setReopenPayload({ ...reopenPayload, fiscalMonth: Number(val) })}
                  options={[
                    { value: 9, label: '09 - Septiembre' },
                    { value: 10, label: '10 - Octubre' },
                  ]}
                />
              </div>
            </div>

            <div>
              <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] mb-1">Justificación Auditoría</label>
              <VortexTextarea
                value={reopenPayload.reason}
                onChange={(val) => setReopenPayload({ ...reopenPayload, reason: val })}
                rows={3}
                required
              />
            </div>

            <div className="flex justify-end gap-2 pt-2">
              <VortexButton
                type="button"
                variant="secondary"
                onClick={() => setShowReopenModal(false)}
              >
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton
                type="submit"
                variant="primary"
              >
                Confirmar Reapertura
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}
    </>
  );
};
