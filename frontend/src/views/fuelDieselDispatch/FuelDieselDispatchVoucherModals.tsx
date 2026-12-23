import React from 'react';
import {
  VortexModal,
  VortexButton,
  VortexInput,
  VortexSelect,
  VortexTextarea,
 useVortexI18n, } from '../../components/vortex';
import type { FuelDieselDispatchState } from './useFuelDieselDispatchState';
import type { FuelDieselDispatchOperations } from './useFuelDieselDispatchOperations';

interface FuelDieselDispatchVoucherModalsProps {
  state: FuelDieselDispatchState;
  ops: FuelDieselDispatchOperations;
}

export const FuelDieselDispatchVoucherModals: React.FC<FuelDieselDispatchVoucherModalsProps> = ({
  state,
  ops,
}) => {
  const { t } = useVortexI18n();
  return (
    <>
      <VortexModal
        isOpen={state.isNewVoucherModalOpen}
        onClose={() => state.setIsNewVoucherModalOpen(false)}
        title={t('Emitir Vale de Despacho de Combustible')}
      >
        <form onSubmit={ops.handleCreateVoucher} className="space-y-4">
          <div className="grid grid-cols-2 gap-3">
            <div>
              <label className="block text-xs font-medium text-[var(--vtx-textSecondary)] mb-1">
                Código Unidad
              </label>
              <VortexInput
                required
                value={state.voucherForm.vehicleCode}
                onChange={(val) =>
                  state.setVoucherForm({ ...state.voucherForm, vehicleCode: val })
                }
              />
            </div>
            <div>
              <label className="block text-xs font-medium text-[var(--vtx-textSecondary)] mb-1">
                
                {t('Folio Viaje')}
              </label>
              <VortexInput
                required
                value={state.voucherForm.tripFolio}
                onChange={(val) =>
                  state.setVoucherForm({ ...state.voucherForm, tripFolio: val })
                }
              />
            </div>
          </div>

          <div>
            <label className="block text-xs font-medium text-[var(--vtx-textSecondary)] mb-1">
              Nombre Completo Operador
            </label>
            <VortexInput
              required
              value={state.voucherForm.driverFullName}
              onChange={(val) =>
                state.setVoucherForm({ ...state.voucherForm, driverFullName: val })
              }
            />
          </div>

          <div>
            <label className="block text-xs font-medium text-[var(--vtx-textSecondary)] mb-1">
              Estación de Carga Autorizada
            </label>
            <VortexSelect
              value={String(state.voucherForm.gasStationId)}
              onChange={(val) => {
                const sId = parseInt(val);
                const st = state.stations.find((s) => s.id === sId);
                state.setVoucherForm({
                  ...state.voucherForm,
                  gasStationId: sId,
                  gasStationName: st ? st.stationName : state.voucherForm.gasStationName,
                });
              }}
              options={state.stations.map((st) => ({
                value: String(st.id),
                label: `${st.stationCode} - ${st.stationName}`,
              }))}
            />
          </div>

          <div className="grid grid-cols-3 gap-3">
            <div>
              <label className="block text-xs font-medium text-[var(--vtx-textSecondary)] mb-1">
                Litros Solicitados
              </label>
              <VortexInput
                type="number"
                required
                step="1"
                value={String(state.voucherForm.requestedLiters)}
                onChange={(val) =>
                  state.setVoucherForm({
                    ...state.voucherForm,
                    requestedLiters: parseFloat(val) || 0,
                  })
                }
              />
            </div>
            <div>
              <label className="block text-xs font-medium text-[var(--vtx-textSecondary)] mb-1">
                Precio Unitario ($)
              </label>
              <VortexInput
                type="number"
                required
                step="0.01"
                value={String(state.voucherForm.unitPrice)}
                onChange={(val) =>
                  state.setVoucherForm({
                    ...state.voucherForm,
                    unitPrice: parseFloat(val) || 0,
                  })
                }
              />
            </div>
            <div>
              <label className="block text-xs font-medium text-[var(--vtx-textSecondary)] mb-1">
                Odómetro Actual
              </label>
              <VortexInput
                type="number"
                required
                value={String(state.voucherForm.odometerReading)}
                onChange={(val) =>
                  state.setVoucherForm({
                    ...state.voucherForm,
                    odometerReading: parseFloat(val) || 0,
                  })
                }
              />
            </div>
          </div>

          <div>
            <label className="block text-xs font-medium text-[var(--vtx-textSecondary)] mb-1">
              Observaciones / Justificación de Carga
            </label>
            <VortexTextarea
              rows={2}
              value={state.voucherForm.notes || ''}
              onChange={(val) =>
                state.setVoucherForm({ ...state.voucherForm, notes: val })
              }
            />
          </div>

          <div className="flex justify-end gap-2 pt-3 border-t border-[var(--vtx-borderDefault)]">
            <VortexButton
              variant="secondary"
              onClick={() => state.setIsNewVoucherModalOpen(false)}
            >
              
              {t('Cancelar')}
            </VortexButton>
            <VortexButton variant="primary" type="submit">
              
              {t('Emitir Vale')}
            </VortexButton>
          </div>
        </form>
      </VortexModal>

      <VortexModal
        isOpen={state.isAuthVoucherModalOpen}
        onClose={() => state.setIsAuthVoucherModalOpen(false)}
        title={`Autorizar Vale de Combustible: ${state.selectedVoucherForAuth?.folio}`}
      >
        <form onSubmit={ops.handleAuthorizeVoucherSubmit} className="space-y-4">
          <div className="bg-[var(--vtx-bgCanvas)] p-3 rounded border border-[var(--vtx-borderDefault)] space-y-1 text-xs">
            <p><strong>{t('Unidad:')}</strong> {state.selectedVoucherForAuth?.vehicleCode}</p>
            <p><strong>{t('Operador:')}</strong> {state.selectedVoucherForAuth?.driverFullName}</p>
            <p><strong>{t('Estación:')}</strong> {state.selectedVoucherForAuth?.gasStationName}</p>
            <p><strong>Litros Solicitados:</strong> {state.selectedVoucherForAuth?.requestedLiters} L</p>
          </div>

          <div>
            <label className="block text-xs font-medium text-[var(--vtx-textSecondary)] mb-1">
              Litros Confirmados / Aprobados
            </label>
            <VortexInput
              type="number"
              required
              step="1"
              value={String(state.authVoucherForm.approvedLiters)}
              onChange={(val) =>
                state.setAuthVoucherForm({
                  ...state.authVoucherForm,
                  approvedLiters: parseFloat(val) || 0,
                })
              }
            />
          </div>

          <div>
            <label className="block text-xs font-medium text-[var(--vtx-textSecondary)] mb-1">
              
              {t('Autorizado Por')}
            </label>
            <VortexInput
              required
              value={state.authVoucherForm.authorizedBy}
              onChange={(val) =>
                state.setAuthVoucherForm({ ...state.authVoucherForm, authorizedBy: val })
              }
            />
          </div>

          <div>
            <label className="block text-xs font-medium text-[var(--vtx-textSecondary)] mb-1">
              
              {t('Notas de Autorización')}
            </label>
            <VortexTextarea
              rows={2}
              value={state.authVoucherForm.notes || ''}
              onChange={(val) =>
                state.setAuthVoucherForm({ ...state.authVoucherForm, notes: val })
              }
            />
          </div>

          <div className="flex justify-end gap-2 pt-3 border-t border-[var(--vtx-borderDefault)]">
            <VortexButton
              variant="secondary"
              onClick={() => state.setIsAuthVoucherModalOpen(false)}
            >
              
              {t('Cerrar')}
            </VortexButton>
            <VortexButton variant="primary" type="submit">
              
              {t('Confirmar Autorización')}
            </VortexButton>
          </div>
        </form>
      </VortexModal>
    </>
  );
};
