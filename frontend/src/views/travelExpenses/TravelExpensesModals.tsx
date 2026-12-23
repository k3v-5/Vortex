import React from 'react';
import { useAuth, formatSessionAuthorizer } from '../../contexts/AuthContext';
import { ShieldCheck, CreditCard, Lock } from 'lucide-react';
import {
  VortexModal,
  VortexInput,
  VortexSelect,
  VortexTextarea,
  VortexButton, useVortexI18n,
} from '../../components/vortex';
import { TravelExpensesState } from './useTravelExpensesState';
import { DisbursementMethod } from '../../types/modular-engine';

interface TravelExpensesModalsProps {
  state: TravelExpensesState;
  onCreateAdvance: (e: React.FormEvent) => Promise<void>;
  onAuthorizeAdvance: (e: React.FormEvent) => Promise<void>;
  onDisburseAdvance: (e: React.FormEvent) => Promise<void>;
}

export const TravelExpensesModals: React.FC<TravelExpensesModalsProps> = ({
  state,
  onCreateAdvance,
  onAuthorizeAdvance,
  onDisburseAdvance,
}) => {
  const { t } = useVortexI18n();
  const { user } = useAuth();
  const sessionAuthorizer = formatSessionAuthorizer(user);

  React.useEffect(() => {
    if (sessionAuthorizer && state.authForm.firstAuthorizer !== sessionAuthorizer) {
      state.setAuthForm({ ...state.authForm, firstAuthorizer: sessionAuthorizer });
    }
  }, [sessionAuthorizer, state.authForm.firstAuthorizer]);

  return (
    <>
      {state.isNewAdvanceModalOpen && (
        <VortexModal
          isOpen={true}
          onClose={() => state.setIsNewAdvanceModalOpen(false)}
          title="Nueva Solicitud de Anticipo de Viáticos"
          maxWidthClass="max-w-2xl"
        >
          <form onSubmit={onCreateAdvance} className="space-y-4">
            <div className="grid grid-cols-1 sm:grid-cols-2 gap-4">
              <div>
                <label className="text-xs font-semibold text-[var(--vtx-textSecondary)]">{t('No. Empleado')}</label>
                <VortexInput
                  required
                  value={state.newAdvanceForm.employeeNumber}
                  onChange={(val) =>
                    state.setNewAdvanceForm({ ...state.newAdvanceForm, employeeNumber: val })
                  }
                />
              </div>
              <div>
                <label className="text-xs font-semibold text-[var(--vtx-textSecondary)]">{t('Nombre del Operador')}</label>
                <VortexInput
                  required
                  value={state.newAdvanceForm.employeeFullName}
                  onChange={(val) =>
                    state.setNewAdvanceForm({ ...state.newAdvanceForm, employeeFullName: val })
                  }
                />
              </div>
              <div>
                <label className="text-xs font-semibold text-[var(--vtx-textSecondary)]">Tractor Económico</label>
                <VortexInput
                  value={state.newAdvanceForm.vehicleUnitCode}
                  onChange={(val) =>
                    state.setNewAdvanceForm({ ...state.newAdvanceForm, vehicleUnitCode: val })
                  }
                />
              </div>
              <div>
                <label className="text-xs font-semibold text-[var(--vtx-textSecondary)]">Folio de Asignación de Viaje</label>
                <VortexInput
                  value={state.newAdvanceForm.tripAssignmentFolio}
                  onChange={(val) =>
                    state.setNewAdvanceForm({ ...state.newAdvanceForm, tripAssignmentFolio: val })
                  }
                />
              </div>
              <div>
                <label className="text-xs font-semibold text-[var(--vtx-textSecondary)]">{t('Ciudad Origen')}</label>
                <VortexInput
                  value={state.newAdvanceForm.originCity}
                  onChange={(val) =>
                    state.setNewAdvanceForm({ ...state.newAdvanceForm, originCity: val })
                  }
                />
              </div>
              <div>
                <label className="text-xs font-semibold text-[var(--vtx-textSecondary)]">{t('Ciudad Destino')}</label>
                <VortexInput
                  value={state.newAdvanceForm.destinationCity}
                  onChange={(val) =>
                    state.setNewAdvanceForm({ ...state.newAdvanceForm, destinationCity: val })
                  }
                />
              </div>
              <div>
                <label className="text-xs font-semibold text-[var(--vtx-textSecondary)]">Días Estimados de Viaje</label>
                <VortexInput
                  type="number"
                  min={1}
                  value={String(state.newAdvanceForm.estimatedTripDays)}
                  onChange={(val) =>
                    state.setNewAdvanceForm({
                      ...state.newAdvanceForm,
                      estimatedTripDays: parseInt(val) || 1,
                    })
                  }
                />
              </div>
              <div>
                <label className="text-xs font-semibold text-[var(--vtx-textSecondary)]">Monto Solicitado (MXN)</label>
                <VortexInput
                  type="number"
                  min={1}
                  step={100}
                  value={String(state.newAdvanceForm.requestedAmount)}
                  onChange={(val) =>
                    state.setNewAdvanceForm({
                      ...state.newAdvanceForm,
                      requestedAmount: parseFloat(val) || 0,
                    })
                  }
                />
              </div>
            </div>

            <div>
              <label className="text-xs font-semibold text-[var(--vtx-textSecondary)]">Motivo y Justificación del Viaje</label>
              <VortexTextarea
                rows={2}
                required
                value={state.newAdvanceForm.purpose}
                onChange={(val) =>
                  state.setNewAdvanceForm({ ...state.newAdvanceForm, purpose: val })
                }
              />
            </div>

            <div className="flex justify-end gap-3 pt-4 border-t">
              <VortexButton
                type="button"
                variant="secondary"
                size="sm"
                onClick={() => state.setIsNewAdvanceModalOpen(false)}
              >
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton type="submit" variant="primary" size="sm">
                Registrar Solicitud
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}

      {state.isAuthorizeModalOpen && state.selectedAdvance && (
        <VortexModal
          isOpen={true}
          onClose={() => state.setIsAuthorizeModalOpen(false)}
          title={`Autorizar Anticipo ${state.selectedAdvance.folio}`}
          maxWidthClass="max-w-lg"
        >
          <form onSubmit={onAuthorizeAdvance} className="space-y-4">
            <div>
              <label className="text-xs font-semibold text-[var(--vtx-textSecondary)]">Monto a Autorizar (MXN)</label>
              <VortexInput
                type="number"
                min={1}
                required
                value={String(state.authForm.authorizedAmount)}
                onChange={(val) =>
                  state.setAuthForm({
                    ...state.authForm,
                    authorizedAmount: parseFloat(val) || 0,
                  })
                }
              />
            </div>

            <div>
              <label className="text-xs font-semibold text-[var(--vtx-textSecondary)]">Primer Autorizador (Jefe de Tráfico)</label>
              <VortexInput
                required
                readOnly
                disabled
                value={sessionAuthorizer}
              />
            </div>

            {state.selectedAdvance.requiresDualAuthorization && (
              <div className="bg-[var(--vtx-semanticCryoBg)] p-3 rounded-lg border border-[var(--vtx-semanticCryoBorder)] space-y-2">
                <div className="flex items-center gap-1.5 text-xs font-bold text-[var(--vtx-semanticCryoText)]">
                  <Lock className="w-3.5 h-3.5 text-[var(--vtx-semanticCryoText)]" />
                  <span>Doble Firma Ejecutiva Obligatoria</span>
                </div>
                <label className="text-xs font-semibold text-[var(--vtx-textSecondary)]">Segundo Autorizador (Finanzas/Dirección)</label>
                <VortexInput
                  required
                  value={state.authForm.secondAuthorizer || ''}
                  onChange={(val) =>
                    state.setAuthForm({ ...state.authForm, secondAuthorizer: val })
                  }
                />
                <p className="text-[11px] text-[var(--vtx-textMuted)]">
                  El primer y segundo autorizador deben ser personas independientes. Se generará un sello digital Control inmutable.
                </p>
              </div>
            )}

            <div>
              <label className="text-xs font-semibold text-[var(--vtx-textSecondary)]">{t('Notas de Autorización')}</label>
              <VortexTextarea
                rows={2}
                value={state.authForm.notes || ''}
                onChange={(val) => state.setAuthForm({ ...state.authForm, notes: val })}
              />
            </div>

            <div className="flex justify-end gap-3 pt-4 border-t">
              <VortexButton
                type="button"
                variant="secondary"
                size="sm"
                onClick={() => state.setIsAuthorizeModalOpen(false)}
              >
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton type="submit" variant="primary" size="sm">
                <ShieldCheck className="w-4 h-4 mr-2" />
                Emitir Firma y Autorizar
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}

      {state.isDisburseModalOpen && state.selectedAdvance && (
        <VortexModal
          isOpen={true}
          onClose={() => state.setIsDisburseModalOpen(false)}
          title={`Dispersión de Fondos - ${state.selectedAdvance.folio}`}
          maxWidthClass="max-w-lg"
        >
          <form onSubmit={onDisburseAdvance} className="space-y-4">
            <div>
              <label className="text-xs font-semibold text-[var(--vtx-textSecondary)]">{t('Método de Dispersión')}</label>
              <VortexSelect
                value={String(state.disburseForm.paymentMethod)}
                onChange={(val) =>
                  state.setDisburseForm({
                    ...state.disburseForm,
                    paymentMethod: parseInt(val),
                  })
                }
                options={[
                  { value: String(DisbursementMethod.SpeiTransfer), label: 'Transferencia Bancaria SPEI' },
                  { value: String(DisbursementMethod.TarjetaCorporativa), label: 'Tarjeta Corporativa de Viáticos' },
                  { value: String(DisbursementMethod.EfectivoCajaChica), label: 'Efectivo Caja Chica' },
                ]}
              />
            </div>

            <div className="grid grid-cols-2 gap-4">
              <div>
                <label className="text-xs font-semibold text-[var(--vtx-textSecondary)]">{t('Banco Receptor')}</label>
                <VortexInput
                  value={state.disburseForm.bankKey}
                  onChange={(val) =>
                    state.setDisburseForm({ ...state.disburseForm, bankKey: val })
                  }
                />
              </div>
              <div>
                <label className="text-xs font-semibold text-[var(--vtx-textSecondary)]">Cuenta o Tarjeta</label>
                <VortexInput
                  value={state.disburseForm.bankAccountNumber}
                  onChange={(val) =>
                    state.setDisburseForm({
                      ...state.disburseForm,
                      bankAccountNumber: val,
                    })
                  }
                />
              </div>
            </div>

            <div>
              <label className="text-xs font-semibold text-[var(--vtx-textSecondary)]">Monto a Dispersar (MXN)</label>
              <VortexInput
                type="number"
                min={1}
                required
                value={String(state.disburseForm.disbursedAmount)}
                onChange={(val) =>
                  state.setDisburseForm({
                    ...state.disburseForm,
                    disbursedAmount: parseFloat(val) || 0,
                  })
                }
              />
            </div>

            <div>
              <label className="text-xs font-semibold text-[var(--vtx-textSecondary)]">Referencia de Transacción SPEI</label>
              <VortexInput
                required
                value={state.disburseForm.transactionReference}
                onChange={(val) =>
                  state.setDisburseForm({
                    ...state.disburseForm,
                    transactionReference: val,
                  })
                }
              />
            </div>

            <div className="flex justify-end gap-3 pt-4 border-t">
              <VortexButton
                type="button"
                variant="secondary"
                size="sm"
                onClick={() => state.setIsDisburseModalOpen(false)}
              >
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton type="submit" variant="primary" size="sm">
                <CreditCard className="w-4 h-4 mr-2" />
                Aplicar Dispersión
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}
    </>
  );
};
