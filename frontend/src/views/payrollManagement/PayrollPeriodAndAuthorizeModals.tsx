import React from 'react';
import {
  VortexModal,
  VortexButton,
  VortexInput,
  VortexSelect,
  VortexTextarea,
 useVortexI18n, } from '../../components/vortex';
import { PayrollPeriodType } from '../../types/modular-engine';

export interface PayrollPeriodAndAuthorizeModalsProps {
  showNewPeriodModal: boolean;
  setShowNewPeriodModal: (show: boolean) => void;
  newPeriodCode: string;
  setNewPeriodCode: (val: string) => void;
  newPeriodYear: number;
  setNewPeriodYear: (val: number) => void;
  newPeriodNumber: number;
  setNewPeriodNumber: (val: number) => void;
  newPeriodType: PayrollPeriodType;
  setNewPeriodType: (val: PayrollPeriodType) => void;
  newPeriodStart: string;
  setNewPeriodStart: (val: string) => void;
  newPeriodEnd: string;
  setNewPeriodEnd: (val: string) => void;
  newPeriodPayment: string;
  setNewPeriodPayment: (val: string) => void;
  newPeriodNotes: string;
  setNewPeriodNotes: (val: string) => void;
  handleCreatePeriod: (e: React.FormEvent) => void;

  showAuthorizeModal: boolean;
  setShowAuthorizeModal: (show: boolean) => void;
  authFirstUser: string;
  setAuthFirstUser: (val: string) => void;
  authSecondUser: string;
  setAuthSecondUser: (val: string) => void;
  handleAuthorizePeriod: (e: React.FormEvent) => void;
}

export const PayrollPeriodAndAuthorizeModals: React.FC<PayrollPeriodAndAuthorizeModalsProps> = ({
  showNewPeriodModal,
  setShowNewPeriodModal,
  newPeriodCode,
  setNewPeriodCode,
  newPeriodYear,
  setNewPeriodYear,
  newPeriodNumber,
  setNewPeriodNumber,
  newPeriodType,
  setNewPeriodType,
  newPeriodStart,
  setNewPeriodStart,
  newPeriodEnd,
  setNewPeriodEnd,
  newPeriodPayment,
  setNewPeriodPayment,
  newPeriodNotes,
  setNewPeriodNotes,
  handleCreatePeriod,
  showAuthorizeModal,
  setShowAuthorizeModal,
  authFirstUser,
  setAuthFirstUser,
  authSecondUser,
  setAuthSecondUser,
  handleAuthorizePeriod,
}) => {
  const { t } = useVortexI18n();
  return (
    <>
      {showNewPeriodModal && (
        <VortexModal
          isOpen={true}
          onClose={() => setShowNewPeriodModal(false)}
          title="Nuevo Periodo de Nómina"
          maxWidthClass="max-w-lg"
        >
          <form onSubmit={handleCreatePeriod} className="p-6 space-y-4">
            <div className="grid grid-cols-2 gap-3">
              <VortexInput
                label="Código de Periodo"
                value={newPeriodCode}
                onChange={(val: string) => setNewPeriodCode(val)}
                required
              />
              <VortexSelect
                label="Tipo de Periodo"
                value={newPeriodType}
                onChange={(val: string) => setNewPeriodType(val as PayrollPeriodType)}
                options={[
                  { value: 'Semanal', label: 'Semanal' },
                  { value: 'Catorcenal', label: 'Catorcenal' },
                  { value: 'Quincenal', label: 'Quincenal' },
                  { value: 'Mensual', label: 'Mensual' },
                ]}
              />
            </div>

            <div className="grid grid-cols-2 gap-3">
              <VortexInput
                label={t('Ejercicio Fiscal')}
                type="number"
                value={newPeriodYear}
                onChange={(val: string) => setNewPeriodYear(Number(val))}
                required
              />
              <VortexInput
                label="Número de Periodo"
                type="number"
                value={newPeriodNumber}
                onChange={(val: string) => setNewPeriodNumber(Number(val))}
                required
              />
            </div>

            <div className="grid grid-cols-3 gap-3">
              <VortexInput
                label={t('Fecha Inicio')}
                type="date"
                value={newPeriodStart}
                onChange={(val: string) => setNewPeriodStart(val)}
                required
              />
              <VortexInput
                label={t('Fecha Fin')}
                type="date"
                value={newPeriodEnd}
                onChange={(val: string) => setNewPeriodEnd(val)}
                required
              />
              <VortexInput
                label="Fecha Pago"
                type="date"
                value={newPeriodPayment}
                onChange={(val: string) => setNewPeriodPayment(val)}
                required
              />
            </div>

            <VortexTextarea
              label={t('Notas / Observaciones')}
              value={newPeriodNotes}
              onChange={(val: string) => setNewPeriodNotes(val)}
              rows={2}
            />

            <div className="flex justify-end gap-3 pt-3 border-t border-[var(--vtx-borderStrong)]">
              <VortexButton variant="secondary" type="button" onClick={() => setShowNewPeriodModal(false)}>
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton variant="primary" type="submit">
                Crear Periodo
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}

      {showAuthorizeModal && (
        <VortexModal
          isOpen={true}
          onClose={() => setShowAuthorizeModal(false)}
          title={t('Autorización Formal de Nómina')}
          maxWidthClass="max-w-md"
        >
          <form onSubmit={handleAuthorizePeriod} className="p-6 space-y-4">
            <VortexInput
              label="Primer Autorizador (Operaciones / RH)"
              value={authFirstUser}
              onChange={(val: string) => setAuthFirstUser(val)}
              required
            />

            <VortexInput
              label="Segundo Autorizador (Finanzas / Dirección / Auditoría)"
              value={authSecondUser}
              onChange={(val: string) => setAuthSecondUser(val)}
              placeholder={t('Firma mancomunada requerida por política de empresa')}
            />

            <div className="p-3 bg-[var(--vtx-bgSurface)] border border-[var(--vtx-borderStrong)] rounded-xl text-xs text-[var(--vtx-textMuted)]">
              Al autorizar, se generará una firma criptográfica Control inmutable que sella el total de sueldos netos para el periodo.
            </div>

            <div className="flex justify-end gap-3 pt-3 border-t border-[var(--vtx-borderStrong)]">
              <VortexButton variant="secondary" type="button" onClick={() => setShowAuthorizeModal(false)}>
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton variant="primary" type="submit">
                Firmar y Autorizar
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}
    </>
  );
};
