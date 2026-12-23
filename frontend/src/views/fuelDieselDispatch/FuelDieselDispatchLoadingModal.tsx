import React from 'react';
import {
  VortexModal,
  VortexButton,
  VortexInput, useVortexI18n,
} from '../../components/vortex';
import type { FuelDieselDispatchState } from './useFuelDieselDispatchState';
import type { FuelDieselDispatchOperations } from './useFuelDieselDispatchOperations';

interface FuelDieselDispatchLoadingModalProps {
  state: FuelDieselDispatchState;
  ops: FuelDieselDispatchOperations;
}

export const FuelDieselDispatchLoadingModal: React.FC<FuelDieselDispatchLoadingModalProps> = ({
  state,
  ops,
}) => {
  const { t } = useVortexI18n();
  return (
    <VortexModal
      isOpen={state.isNewLoadingModalOpen}
      onClose={() => state.setIsNewLoadingModalOpen(false)}
      title="Registrar Carga de Combustible en Ruta"
    >
      <form onSubmit={ops.handleRegisterLoading} className="space-y-4">
        <div className="grid grid-cols-2 gap-3">
          <div>
            <label className="block text-xs font-medium text-[var(--vtx-textSecondary)] mb-1">
              
              {t('Unidad')}
            </label>
            <VortexInput
              required
              value={state.loadingForm.vehicleCode}
              onChange={(val) =>
                state.setLoadingForm({ ...state.loadingForm, vehicleCode: val })
              }
            />
          </div>
          <div>
            <label className="block text-xs font-medium text-[var(--vtx-textSecondary)] mb-1">
              
              {t('Folio Viaje')}
            </label>
            <VortexInput
              required
              value={state.loadingForm.tripFolio}
              onChange={(val) =>
                state.setLoadingForm({ ...state.loadingForm, tripFolio: val })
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
            value={state.loadingForm.driverFullName}
            onChange={(val) =>
              state.setLoadingForm({ ...state.loadingForm, driverFullName: val })
            }
          />
        </div>

        <div className="grid grid-cols-2 gap-3">
          <div>
            <label className="block text-xs font-medium text-[var(--vtx-textSecondary)] mb-1">
              Número de Ticket Bomba
            </label>
            <VortexInput
              required
              value={state.loadingForm.ticketNumber || ''}
              onChange={(val) =>
                state.setLoadingForm({ ...state.loadingForm, ticketNumber: val })
              }
            />
          </div>
          <div>
            <label className="block text-xs font-medium text-[var(--vtx-textSecondary)] mb-1">
              Tarjeta o Vale Electrónico
            </label>
            <VortexInput
              value={state.loadingForm.fuelCardNumber || ''}
              onChange={(val) =>
                state.setLoadingForm({ ...state.loadingForm, fuelCardNumber: val })
              }
            />
          </div>
        </div>

        <div className="grid grid-cols-2 gap-3">
          <div>
            <label className="block text-xs font-medium text-[var(--vtx-textSecondary)] mb-1">
              Litros Cargados
            </label>
            <VortexInput
              type="number"
              required
              step="0.01"
              value={String(state.loadingForm.litersLoaded)}
              onChange={(val) =>
                state.setLoadingForm({
                  ...state.loadingForm,
                  litersLoaded: parseFloat(val) || 0,
                })
              }
            />
          </div>
          <div>
            <label className="block text-xs font-medium text-[var(--vtx-textSecondary)] mb-1">
              Costo por Litro ($)
            </label>
            <VortexInput
              type="number"
              required
              step="0.01"
              value={String(state.loadingForm.costPerLiter)}
              onChange={(val) =>
                state.setLoadingForm({
                  ...state.loadingForm,
                  costPerLiter: parseFloat(val) || 0,
                })
              }
            />
          </div>
        </div>

        <div className="grid grid-cols-2 gap-3">
          <div>
            <label className="block text-xs font-medium text-[var(--vtx-textSecondary)] mb-1">
              Odómetro al Cargar (km)
            </label>
            <VortexInput
              type="number"
              required
              value={String(state.loadingForm.odometerAtLoading)}
              onChange={(val) =>
                state.setLoadingForm({
                  ...state.loadingForm,
                  odometerAtLoading: parseFloat(val) || 0,
                })
              }
            />
          </div>
          <div>
            <label className="block text-xs font-medium text-[var(--vtx-textSecondary)] mb-1">
              Odómetro Anterior (km)
            </label>
            <VortexInput
              type="number"
              value={
                state.loadingForm.previousOdometer !== undefined
                  ? String(state.loadingForm.previousOdometer)
                  : ''
              }
              onChange={(val) =>
                state.setLoadingForm({
                  ...state.loadingForm,
                  previousOdometer: parseFloat(val) || undefined,
                })
              }
            />
          </div>
        </div>

        <div className="flex justify-end gap-2 pt-3 border-t border-[var(--vtx-borderDefault)]">
          <VortexButton
            variant="secondary"
            onClick={() => state.setIsNewLoadingModalOpen(false)}
          >
            
            {t('Cancelar')}
          </VortexButton>
          <VortexButton variant="primary" type="submit">
            Guardar Carga
          </VortexButton>
        </div>
      </form>
    </VortexModal>
  );
};
