import React from 'react';
import { CreditCard, FileCheck, Truck } from 'lucide-react';
import {
  VortexModal,
  VortexButton,
  VortexInput,
  VortexSelect,
  VortexTextarea, useVortexI18n,
} from '../../components/vortex';
import type { FuelCardAndDieselVoucherState } from './useFuelCardAndDieselVoucherState';
import type { FuelCardAndDieselVoucherOperations } from './useFuelCardAndDieselVoucherOperations';
import { computeVatAmount } from '../../utils/fiscalTaxRates';

interface FuelCardAndDieselCardAndManeuverModalsProps {
  state: FuelCardAndDieselVoucherState;
  ops: FuelCardAndDieselVoucherOperations;
}

export const FuelCardAndDieselCardAndManeuverModals: React.FC<FuelCardAndDieselCardAndManeuverModalsProps> = ({
  state,
  ops,
}) => {
  const { t } = useVortexI18n();
  return (
    <>
      {state.showCreateCardModal && (
        <VortexModal
          isOpen={true}
          onClose={() => state.setShowCreateCardModal(false)}
          title={
            <div className="flex items-center gap-2">
              <CreditCard className="w-5 h-5 text-[var(--vtx-semanticCryoText)]" />
              <span>Alta de Tarjeta de Combustible</span>
            </div>
          }
          maxWidthClass="max-w-md"
        >
          <form onSubmit={ops.handleCreateCard} className="space-y-3 text-sm">
            <VortexInput
              label="Número de Plástico / Tarjeta"
              required
              placeholder="7082-XXXX-XXXX-XXXX"
              value={state.newCard.cardNumber}
              onChange={(val) => state.setNewCard({ ...state.newCard, cardNumber: val })}
              className="font-mono"
            />
            <div className="grid grid-cols-2 gap-3">
              <VortexSelect
                label={t('Proveedor')}
                value={state.newCard.cardProvider}
                onChange={(val) => state.setNewCard({ ...state.newCard, cardProvider: val })}
                options={[
                  { value: 'EDENRED', label: 'EDENRED' },
                  { value: 'EFECTIVALE', label: 'EFECTIVALE' },
                  { value: 'SIVALE', label: 'SIVALE' },
                  { value: 'LOWES', label: 'LOWES' },
                  { value: 'OMNICOMBUSTIBLES', label: 'OMNICOMBUSTIBLES' },
                ]}
              />
              <VortexInput
                label="Alias / Referencia"
                value={state.newCard.cardAlias}
                onChange={(val) => state.setNewCard({ ...state.newCard, cardAlias: val })}
              />
            </div>
            <div className="grid grid-cols-2 gap-3">
              <VortexInput
                label="Límite Crédito ($)"
                type="number"
                value={state.newCard.creditLimit}
                onChange={(val) => state.setNewCard({ ...state.newCard, creditLimit: Number(val) })}
              />
              <VortexInput
                label="Límite Diario ($)"
                type="number"
                value={state.newCard.dailyLimit}
                onChange={(val) => state.setNewCard({ ...state.newCard, dailyLimit: Number(val) })}
              />
            </div>
            <div className="flex justify-end gap-2 pt-3 border-t">
              <VortexButton
                type="button"
                variant="secondary"
                onClick={() => state.setShowCreateCardModal(false)}
              >
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton
                type="submit"
                variant="primary"
                loading={state.loading}
              >
                Guardar Tarjeta
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}

      {state.showAssignCardModal && state.selectedCardForAssign && (
        <VortexModal
          isOpen={true}
          onClose={() => state.setShowAssignCardModal(false)}
          title={
            <div className="flex items-center gap-2">
              <CreditCard className="w-5 h-5 text-[var(--vtx-semanticCryoText)]" />
              <span>Asignación de Tarjeta: {state.selectedCardForAssign.cardNumber}</span>
            </div>
          }
          maxWidthClass="max-w-md"
        >
          <form onSubmit={ops.handleAssignCard} className="space-y-3 text-sm">
            <VortexInput
              label="Nombre Operador / Chofer"
              required
              value={state.assignData.assignedOperatorName || ''}
              onChange={(val) => state.setAssignData({ ...state.assignData, assignedOperatorName: val })}
            />
            <VortexInput
              label="Unidad Tracto Asignada"
              required
              value={state.assignData.assignedUnitCode || ''}
              onChange={(val) => state.setAssignData({ ...state.assignData, assignedUnitCode: val })}
            />
            <VortexInput
              label="Cuenta Dedicada / Flota"
              value={state.assignData.dedicatedAccountName}
              onChange={(val) => state.setAssignData({ ...state.assignData, dedicatedAccountName: val })}
            />
            <div className="flex justify-end gap-2 pt-3 border-t">
              <VortexButton
                type="button"
                variant="secondary"
                onClick={() => state.setShowAssignCardModal(false)}
              >
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton
                type="submit"
                variant="primary"
                loading={state.loading}
              >
                
                {t('Confirmar Asignación')}
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}

      {state.showCreateReconciliationModal && (
        <VortexModal
          isOpen={true}
          onClose={() => state.setShowCreateReconciliationModal(false)}
          title={
            <div className="flex items-center gap-2">
              <FileCheck className="w-5 h-5 text-[var(--vtx-semanticOkText)]" />
              <span>Conciliación Volumétrica y Fiscal</span>
            </div>
          }
          maxWidthClass="max-w-lg"
        >
          <form onSubmit={ops.handleCreateReconciliation} className="space-y-3 text-sm">
            <VortexSelect
              label="Vale de Combustible a Conciliar"
              value={String(state.newReconciliation.dieselFuelVoucherId)}
              onChange={(val) => {
                const vid = Number(val);
                const v = state.vouchers.find((item) => item.id === vid);
                state.setNewReconciliation({
                  ...state.newReconciliation,
                  dieselFuelVoucherId: vid,
                  invoicedLiters: v?.dispatchedLiters || v?.authorizedLiters || 0,
                  invoicedUnitPrice: v?.pricePerLiter || 0,
                  invoicedTotalAmount: v?.totalAmount || 0,
                  vendorName: v?.stationOrVendorName || '',
                });
              }}
              options={[
                { value: '0', label: 'Seleccione un vale pendiente de conciliar...' },
                ...state.vouchers
                  .filter((v) => v.status !== 'CANCELADO' && v.status !== 'CONCILIADO')
                  .map((v) => ({
                    value: String(v.id),
                    label: `${v.folio} - ${v.operatorName} (${v.tractorUnitCode}) - ${v.authorizedLiters} L`,
                  })),
              ]}
            />

            <VortexInput
              label="UUID Fiscal SAT (CFDI 4.0)"
              required
              placeholder="XXXXXXXX-XXXX-XXXX-XXXX-XXXXXXXXXXXX"
              value={state.newReconciliation.fuelInvoiceUuid}
              onChange={(val) => state.setNewReconciliation({ ...state.newReconciliation, fuelInvoiceUuid: val })}
              className="font-mono text-xs"
            />

            <div className="grid grid-cols-2 gap-3">
              <VortexInput
                label="Proveedor / Gasolinera"
                required
                value={state.newReconciliation.vendorName}
                onChange={(val) => state.setNewReconciliation({ ...state.newReconciliation, vendorName: val })}
              />
              <VortexInput
                label={t('RFC Proveedor')}
                required
                value={state.newReconciliation.vendorRfc}
                onChange={(val) => state.setNewReconciliation({ ...state.newReconciliation, vendorRfc: val.toUpperCase() })}
                className="uppercase"
              />
            </div>

            <div className="grid grid-cols-3 gap-3">
              <VortexInput
                label="Litros Facturados"
                type="number"
                step="0.01"
                required
                value={state.newReconciliation.invoicedLiters}
                onChange={(val) => {
                  const l = Number(val);
                  state.setNewReconciliation({
                    ...state.newReconciliation,
                    invoicedLiters: l,
                    invoicedTotalAmount: Number((l * state.newReconciliation.invoicedUnitPrice).toFixed(2)),
                  });
                }}
              />
              <VortexInput
                label="Precio Unitario ($)"
                type="number"
                step="0.0001"
                required
                value={state.newReconciliation.invoicedUnitPrice}
                onChange={(val) => {
                  const p = Number(val);
                  state.setNewReconciliation({
                    ...state.newReconciliation,
                    invoicedUnitPrice: p,
                    invoicedTotalAmount: Number((state.newReconciliation.invoicedLiters * p).toFixed(2)),
                  });
                }}
              />
              <VortexInput
                label="Total Factura ($)"
                type="number"
                step="0.01"
                required
                value={state.newReconciliation.invoicedTotalAmount}
                onChange={(val) => state.setNewReconciliation({ ...state.newReconciliation, invoicedTotalAmount: Number(val) })}
                className="font-semibold"
              />
            </div>

            <div className="flex justify-end gap-2 pt-3 border-t">
              <VortexButton
                type="button"
                variant="secondary"
                onClick={() => state.setShowCreateReconciliationModal(false)}
              >
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton
                type="submit"
                variant="primary"
                loading={state.loading}
              >
                Procesar Conciliación
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}

      {state.showCreateManeuverModal && (
        <VortexModal
          isOpen={true}
          onClose={() => state.setShowCreateManeuverModal(false)}
          title={
            <div className="flex items-center gap-2">
              <Truck className="w-5 h-5 text-[var(--vtx-semanticCritText)]" />
              <span>Emisión de Vale de Maniobra</span>
            </div>
          }
          maxWidthClass="max-w-md"
        >
          <form onSubmit={ops.handleCreateManeuver} className="space-y-3 text-sm">
            <VortexInput
              label={t('Ubicación / Patio')}
              required
              value={state.newManeuver.yardOrStationLocation}
              onChange={(val) => state.setNewManeuver({ ...state.newManeuver, yardOrStationLocation: val })}
            />
            <VortexInput
              label="Líder de Cuadrilla / Amarrador"
              required
              value={state.newManeuver.crewLeaderName}
              onChange={(val) => state.setNewManeuver({ ...state.newManeuver, crewLeaderName: val })}
            />
            <div className="grid grid-cols-2 gap-3">
              <VortexSelect
                label={t('Categoría')}
                value={state.newManeuver.maneuverCategory}
                onChange={(val) => state.setNewManeuver({ ...state.newManeuver, maneuverCategory: val })}
                options={[
                  { value: 'CARGA_DESCARGA', label: 'CARGA_DESCARGA' },
                  { value: 'AMARRE_ESTIBA', label: 'AMARRE_ESTIBA' },
                  { value: 'ACOPLAMIENTO', label: 'ACOPLAMIENTO' },
                  { value: 'MOVIMIENTO_PATIO', label: 'MOVIMIENTO_PATIO' },
                ]}
              />
              <VortexInput
                label="Monto Tarifa ($)"
                type="number"
                step="0.01"
                required
                value={state.newManeuver.rateAmount}
                onChange={(val) => {
                  const r = Number(val);
                  state.setNewManeuver({
                    ...state.newManeuver,
                    rateAmount: r,
                    taxAmount: computeVatAmount(r),
                  });
                }}
              />
            </div>
            <VortexTextarea
              label="Descripción de Maniobra"
              required
              rows={2}
              value={state.newManeuver.description}
              onChange={(val) => state.setNewManeuver({ ...state.newManeuver, description: val })}
            />
            <div className="flex justify-end gap-2 pt-3 border-t">
              <VortexButton
                type="button"
                variant="secondary"
                onClick={() => state.setShowCreateManeuverModal(false)}
              >
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton
                type="submit"
                variant="primary"
                loading={state.loading}
              >
                
                {t('Emitir Vale')}
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}
    </>
  );
};
