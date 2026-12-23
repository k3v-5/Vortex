import React from 'react';
import {
  VortexModal,
  VortexButton,
  VortexInput,
  VortexTextarea,
 useVortexI18n, } from '../../components/vortex';
import type { FuelDieselDispatchState } from './useFuelDieselDispatchState';
import type { FuelDieselDispatchOperations } from './useFuelDieselDispatchOperations';

interface FuelDieselDispatchConciliationAndEcmModalsProps {
  state: FuelDieselDispatchState;
  ops: FuelDieselDispatchOperations;
}

export const FuelDieselDispatchConciliationAndEcmModals: React.FC<FuelDieselDispatchConciliationAndEcmModalsProps> = ({
  state,
  ops,
}) => {
  const { t } = useVortexI18n();
  return (
    <>
      <VortexModal
        isOpen={state.isConciliateModalOpen}
        onClose={() => state.setIsConciliateModalOpen(false)}
        title={`Conciliar Factura SAT: ${state.selectedLoadingForConciliation?.loadingFolio}`}
      >
        <form onSubmit={ops.handleConciliateSubmit} className="space-y-4">
          <div className="bg-[var(--vtx-bgCanvas)] p-3 rounded border border-[var(--vtx-borderDefault)] text-xs space-y-1">
            <p>
              <strong>{t('Unidad:')}</strong> {state.selectedLoadingForConciliation?.vehicleCode} -{' '}
              <strong>{t('Operador:')}</strong> {state.selectedLoadingForConciliation?.driverFullName}
            </p>
            <p>
              <strong>Litros Despachados:</strong> {state.selectedLoadingForConciliation?.litersLoaded} L -{' '}
              <strong>Importe Despacho:</strong> ${state.selectedLoadingForConciliation?.totalCost.toFixed(2)}
            </p>
          </div>

          <div className="grid grid-cols-2 gap-3">
            <div>
              <label className="block text-xs font-medium text-[var(--vtx-textSecondary)] mb-1">
                Folio Factura Proveedor
              </label>
              <VortexInput
                required
                value={state.conciliationForm.supplierInvoiceFolio}
                onChange={(val) =>
                  state.setConciliationForm({
                    ...state.conciliationForm,
                    supplierInvoiceFolio: val,
                  })
                }
              />
            </div>
            <div>
              <label className="block text-xs font-medium text-[var(--vtx-textSecondary)] mb-1">
                
                {t('RFC Emisor')}
              </label>
              <VortexInput
                required
                value={state.conciliationForm.supplierRfc}
                onChange={(val) =>
                  state.setConciliationForm({
                    ...state.conciliationForm,
                    supplierRfc: val,
                  })
                }
              />
            </div>
          </div>

          <div>
            <label className="block text-xs font-medium text-[var(--vtx-textSecondary)] mb-1">
              UUID Fiscal SAT (36 caracteres)
            </label>
            <VortexInput
              required
              className="font-mono"
              value={state.conciliationForm.fiscalUuid}
              onChange={(val) =>
                state.setConciliationForm({
                  ...state.conciliationForm,
                  fiscalUuid: val,
                })
              }
            />
          </div>

          <div className="grid grid-cols-2 gap-3">
            <div>
              <label className="block text-xs font-medium text-[var(--vtx-textSecondary)] mb-1">
                Litros Facturados
              </label>
              <VortexInput
                type="number"
                required
                step="0.01"
                value={String(state.conciliationForm.invoicedLiters)}
                onChange={(val) =>
                  state.setConciliationForm({
                    ...state.conciliationForm,
                    invoicedLiters: parseFloat(val) || 0,
                  })
                }
              />
            </div>
            <div>
              <label className="block text-xs font-medium text-[var(--vtx-textSecondary)] mb-1">
                Importe Facturado ($)
              </label>
              <VortexInput
                type="number"
                required
                step="0.01"
                value={String(state.conciliationForm.invoicedAmount)}
                onChange={(val) =>
                  state.setConciliationForm({
                    ...state.conciliationForm,
                    invoicedAmount: parseFloat(val) || 0,
                  })
                }
              />
            </div>
          </div>

          <div>
            <label className="block text-xs font-medium text-[var(--vtx-textSecondary)] mb-1">
              Observaciones de Conciliación
            </label>
            <VortexTextarea
              rows={2}
              value={state.conciliationForm.observations || ''}
              onChange={(val) =>
                state.setConciliationForm({
                  ...state.conciliationForm,
                  observations: val,
                })
              }
            />
          </div>

          <div className="flex justify-end gap-2 pt-3 border-t border-[var(--vtx-borderDefault)]">
            <VortexButton
              variant="secondary"
              onClick={() => state.setIsConciliateModalOpen(false)}
            >
              
              {t('Cancelar')}
            </VortexButton>
            <VortexButton variant="primary" type="submit">
              Ejecutar Conciliación SAT
            </VortexButton>
          </div>
        </form>
      </VortexModal>

      <VortexModal
        isOpen={state.isNewEcmModalOpen}
        onClose={() => state.setIsNewEcmModalOpen(false)}
        title={t('Registrar Comparativa Odómetro vs ECM')}
      >
        <form onSubmit={ops.handleRegisterEcm} className="space-y-4">
          <div className="grid grid-cols-2 gap-3">
            <div>
              <label className="block text-xs font-medium text-[var(--vtx-textSecondary)] mb-1">
                
                {t('Unidad')}
              </label>
              <VortexInput
                required
                value={state.ecmForm.vehicleCode}
                onChange={(val) =>
                  state.setEcmForm({ ...state.ecmForm, vehicleCode: val })
                }
              />
            </div>
            <div>
              <label className="block text-xs font-medium text-[var(--vtx-textSecondary)] mb-1">
                
                {t('Folio Viaje')}
              </label>
              <VortexInput
                required
                value={state.ecmForm.tripFolio}
                onChange={(val) =>
                  state.setEcmForm({ ...state.ecmForm, tripFolio: val })
                }
              />
            </div>
          </div>

          <div>
            <label className="block text-xs font-medium text-[var(--vtx-textSecondary)] mb-1">
              
              {t('Operador')}
            </label>
            <VortexInput
              required
              value={state.ecmForm.driverFullName}
              onChange={(val) =>
                state.setEcmForm({ ...state.ecmForm, driverFullName: val })
              }
            />
          </div>

          <div className="grid grid-cols-3 gap-3">
            <div>
              <label className="block text-xs font-medium text-[var(--vtx-textSecondary)] mb-1">
                Litros Bomba
              </label>
              <VortexInput
                type="number"
                required
                step="0.1"
                value={String(state.ecmForm.actualPumpLoadedLiters)}
                onChange={(val) =>
                  state.setEcmForm({
                    ...state.ecmForm,
                    actualPumpLoadedLiters: parseFloat(val) || 0,
                  })
                }
              />
            </div>
            <div>
              <label className="block text-xs font-medium text-[var(--vtx-textSecondary)] mb-1">
                Litros ECM
              </label>
              <VortexInput
                type="number"
                required
                step="0.1"
                value={String(state.ecmForm.ecmFuelConsumedLiters)}
                onChange={(val) =>
                  state.setEcmForm({
                    ...state.ecmForm,
                    ecmFuelConsumedLiters: parseFloat(val) || 0,
                  })
                }
              />
            </div>
            <div>
              <label className="block text-xs font-medium text-[var(--vtx-textSecondary)] mb-1">
                Rend. ECM (km/L)
              </label>
              <VortexInput
                type="number"
                required
                step="0.01"
                value={String(state.ecmForm.ecmEfficiencyKmL)}
                onChange={(val) =>
                  state.setEcmForm({
                    ...state.ecmForm,
                    ecmEfficiencyKmL: parseFloat(val) || 0,
                  })
                }
              />
            </div>
          </div>

          <div>
            <label className="block text-xs font-medium text-[var(--vtx-textSecondary)] mb-1">
              Diagnóstico / Observaciones Técnicas
            </label>
            <VortexTextarea
              rows={2}
              value={state.ecmForm.diagnosticNotes || ''}
              onChange={(val) =>
                state.setEcmForm({ ...state.ecmForm, diagnosticNotes: val })
              }
            />
          </div>

          <div className="flex justify-end gap-2 pt-3 border-t border-[var(--vtx-borderDefault)]">
            <VortexButton
              variant="secondary"
              onClick={() => state.setIsNewEcmModalOpen(false)}
            >
              
              {t('Cancelar')}
            </VortexButton>
            <VortexButton variant="primary" type="submit">
              Guardar Lectura ECM
            </VortexButton>
          </div>
        </form>
      </VortexModal>
    </>
  );
};
