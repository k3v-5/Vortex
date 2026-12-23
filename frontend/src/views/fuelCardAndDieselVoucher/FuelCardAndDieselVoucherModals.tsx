import React from 'react';
import { Fuel, Send } from 'lucide-react';
import {
  VortexModal,
  VortexButton,
  VortexInput,
  VortexSelect,
 useVortexI18n, } from '../../components/vortex';
import type { FuelCardAndDieselVoucherState } from './useFuelCardAndDieselVoucherState';
import type { FuelCardAndDieselVoucherOperations } from './useFuelCardAndDieselVoucherOperations';

interface FuelCardAndDieselVoucherModalsProps {
  state: FuelCardAndDieselVoucherState;
  ops: FuelCardAndDieselVoucherOperations;
}

export const FuelCardAndDieselVoucherModals: React.FC<FuelCardAndDieselVoucherModalsProps> = ({
  state,
  ops,
}) => {
  const { t } = useVortexI18n();
  return (
    <>
      {state.showCreateVoucherModal && (
        <VortexModal
          isOpen={true}
          onClose={() => state.setShowCreateVoucherModal(false)}
          title={
            <div className="flex items-center gap-2">
              <Fuel className="w-5 h-5 text-[var(--vtx-semanticWarnText)]" />
              <span>Emisión de Vale de Combustible</span>
            </div>
          }
          maxWidthClass="max-w-lg"
        >
          <form onSubmit={ops.handleCreateVoucher} className="space-y-3 text-sm">
            <div className="grid grid-cols-2 gap-3">
              <VortexSelect
                label="Tipo de Vale"
                value={state.newVoucher.voucherType}
                onChange={(val) => state.setNewVoucher({ ...state.newVoucher, voucherType: val })}
                options={[
                  { value: 'AUTOCONSUMO_PATIO', label: 'AUTOCONSUMO_PATIO' },
                  { value: 'ESTACION_EXTERNA', label: 'ESTACION_EXTERNA' },
                  { value: 'TERMO_REEFER', label: 'TERMO_REEFER' },
                ]}
              />
              <VortexSelect
                label={t('Combustible')}
                value={state.newVoucher.fuelType}
                onChange={(val) => state.setNewVoucher({ ...state.newVoucher, fuelType: val })}
                options={[
                  { value: 'DIESEL', label: 'DIESEL' },
                  { value: 'DEF_UREA', label: 'DEF_UREA' },
                  { value: 'GASOLINA', label: 'GASOLINA' },
                ]}
              />
            </div>

            <VortexInput
              label={t('Nombre Operador')}
              required
              value={state.newVoucher.operatorName}
              onChange={(val) => state.setNewVoucher({ ...state.newVoucher, operatorName: val })}
            />

            <div className="grid grid-cols-2 gap-3">
              <VortexInput
                label={t('Unidad Tracto')}
                required
                value={state.newVoucher.tractorUnitCode}
                onChange={(val) => state.setNewVoucher({ ...state.newVoucher, tractorUnitCode: val })}
              />
              <VortexInput
                label="Unidad Termo / Reefer"
                placeholder={t('Opcional')}
                value={state.newVoucher.reeferUnitCode || ''}
                onChange={(val) => state.setNewVoucher({ ...state.newVoucher, reeferUnitCode: val })}
              />
            </div>

            <div className="grid grid-cols-2 gap-3">
              <VortexInput
                label={t('Litros Autorizados')}
                type="number"
                step="0.01"
                required
                value={state.newVoucher.authorizedLiters}
                onChange={(val) => state.setNewVoucher({ ...state.newVoucher, authorizedLiters: Number(val) })}
              />
              <VortexInput
                label="Precio x Litro"
                type="number"
                step="0.0001"
                required
                value={state.newVoucher.pricePerLiter}
                onChange={(val) => state.setNewVoucher({ ...state.newVoucher, pricePerLiter: Number(val) })}
              />
            </div>

            <div className="grid grid-cols-2 gap-3">
              <VortexInput
                label="Odómetro Anterior (km)"
                type="number"
                value={state.newVoucher.previousOdometerKm}
                onChange={(val) => state.setNewVoucher({ ...state.newVoucher, previousOdometerKm: Number(val) })}
              />
              <VortexInput
                label={t('Odómetro Actual (km)')}
                type="number"
                value={state.newVoucher.currentOdometerKm}
                onChange={(val) => state.setNewVoucher({ ...state.newVoucher, currentOdometerKm: Number(val) })}
              />
            </div>

            <VortexInput
              label="Estación / Patio de Despacho"
              value={state.newVoucher.stationOrVendorName || ''}
              onChange={(val) => state.setNewVoucher({ ...state.newVoucher, stationOrVendorName: val })}
            />

            <div className="flex justify-end gap-2 pt-3 border-t">
              <VortexButton
                type="button"
                variant="secondary"
                onClick={() => state.setShowCreateVoucherModal(false)}
              >
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton
                type="submit"
                variant="primary"
                loading={state.loading}
              >
                {state.loading ? 'Validando...' : 'Emitir Vale'}
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}

      {state.showDispatchVoucherModal && state.selectedVoucherForDispatch && (
        <VortexModal
          isOpen={true}
          onClose={() => state.setShowDispatchVoucherModal(false)}
          title={
            <div className="flex items-center gap-2">
              <Send className="w-5 h-5 text-[var(--vtx-semanticCryoText)]" />
              <span>Despacho de Combustible: {state.selectedVoucherForDispatch.folio}</span>
            </div>
          }
          maxWidthClass="max-w-md"
        >
          <form onSubmit={ops.handleDispatchVoucher} className="space-y-3 text-sm">
            <VortexInput
              label={t('Litros Despachados')}
              type="number"
              step="0.01"
              required
              value={state.dispatchData.dispatchedLiters}
              onChange={(val) => state.setDispatchData({ ...state.dispatchData, dispatchedLiters: Number(val) })}
            />
            <VortexInput
              label="Precio x Litro Final"
              type="number"
              step="0.0001"
              required
              value={state.dispatchData.pricePerLiter}
              onChange={(val) => state.setDispatchData({ ...state.dispatchData, pricePerLiter: Number(val) })}
            />
            <VortexInput
              label="Estación / Proveedor"
              value={state.dispatchData.stationOrVendorName || ''}
              onChange={(val) => state.setDispatchData({ ...state.dispatchData, stationOrVendorName: val })}
            />
            <div className="flex justify-end gap-2 pt-3 border-t">
              <VortexButton
                type="button"
                variant="secondary"
                onClick={() => state.setShowDispatchVoucherModal(false)}
              >
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton
                type="submit"
                variant="primary"
                loading={state.loading}
              >
                Confirmar Despacho
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}
    </>
  );
};
