import React from 'react';
import {
  VortexModal,
  VortexButton,
  VortexInput,
  VortexSelect,
  VortexTextarea,
  VortexCheckbox,
 useVortexI18n, } from '../../components/vortex';
import type { FuelAndDieselState } from './useFuelAndDieselState';
import type { FuelAndDieselOperations } from './useFuelAndDieselOperations';

interface FuelAndDieselChargeModalsProps {
  state: FuelAndDieselState;
  ops: FuelAndDieselOperations;
}

export const FuelAndDieselChargeModals: React.FC<FuelAndDieselChargeModalsProps> = ({ state, ops }) => {
  const { t } = useVortexI18n();
  return (
    <>
      {/* 4. Modal de Registro de Carga Manual */}
      {state.showRegisterChargeModal && (
        <VortexModal
          isOpen={true}
          onClose={() => state.setShowRegisterChargeModal(false)}
          title="Registrar Carga de Diésel (Ticket / Estación)"
          maxWidthClass="max-w-xl"
        >
          <div className="mt-4 space-y-4">
            <div className="grid grid-cols-1 sm:grid-cols-2 gap-4">
              <div>
                <label className="block text-xs font-semibold text-[var(--vtx-textPrimary)] mb-1">No. Ticket / Factura *</label>
                <VortexInput
                  required
                  value={state.registerChargeForm.ticketNumber}
                  onChange={(val) => state.setRegisterChargeForm({ ...state.registerChargeForm, ticketNumber: val })}
                />
              </div>

              <div>
                <label className="block text-xs font-semibold text-[var(--vtx-textPrimary)] mb-1">No. Tarjeta / Tag Flotilla</label>
                <VortexInput
                  value={state.registerChargeForm.cardNumber || ''}
                  onChange={(val) => state.setRegisterChargeForm({ ...state.registerChargeForm, cardNumber: val })}
                />
              </div>

              <div>
                <label className="block text-xs font-semibold text-[var(--vtx-textPrimary)] mb-1">Unidad *</label>
                <VortexInput
                  required
                  value={state.registerChargeForm.unitCode}
                  onChange={(val) => state.setRegisterChargeForm({ ...state.registerChargeForm, unitCode: val })}
                />
              </div>

              <div>
                <label className="block text-xs font-semibold text-[var(--vtx-textPrimary)] mb-1">Operador *</label>
                <VortexInput
                  required
                  value={state.registerChargeForm.driverFullName}
                  onChange={(val) => state.setRegisterChargeForm({ ...state.registerChargeForm, driverFullName: val })}
                />
              </div>

              <div>
                <label className="block text-xs font-semibold text-[var(--vtx-textPrimary)] mb-1">Litros Surtidos *</label>
                <VortexInput
                  type="number"
                  step="0.01"
                  required
                  value={String(state.registerChargeForm.litersCharged)}
                  onChange={(val) => state.setRegisterChargeForm({ ...state.registerChargeForm, litersCharged: Number(val) })}
                />
              </div>

              <div>
                <label className="block text-xs font-semibold text-[var(--vtx-textPrimary)] mb-1">Precio Unitario ($) *</label>
                <VortexInput
                  type="number"
                  step="0.01"
                  required
                  value={String(state.registerChargeForm.unitPrice)}
                  onChange={(val) => state.setRegisterChargeForm({ ...state.registerChargeForm, unitPrice: Number(val) })}
                />
              </div>

              <div>
                <label className="block text-xs font-semibold text-[var(--vtx-textPrimary)] mb-1">Odómetro al Cargar (km) *</label>
                <VortexInput
                  type="number"
                  required
                  value={String(state.registerChargeForm.odometer)}
                  onChange={(val) => state.setRegisterChargeForm({ ...state.registerChargeForm, odometer: Number(val) })}
                />
              </div>

              <div>
                <label className="block text-xs font-semibold text-[var(--vtx-textPrimary)] mb-1">Vincular a Vale (Opcional)</label>
                <VortexSelect
                  value={String(state.registerChargeForm.fuelVoucherId || '')}
                  onChange={(val) => state.setRegisterChargeForm({ ...state.registerChargeForm, fuelVoucherId: val ? Number(val) : undefined })}
                  options={[
                    { value: '', label: '-- Sin Vincular / Carga Directa --' },
                    ...state.vouchers.map((v) => ({
                      value: String(v.id),
                      label: `${v.folio} - ${v.unitCode} (${v.authorizedLiters} L)`,
                    })),
                  ]}
                />
              </div>
            </div>

            <div className="p-3 bg-[var(--vtx-semanticOkBg)] border border-[var(--vtx-semanticOkBorder)] rounded-lg text-xs text-[var(--vtx-semanticOkText)] flex items-center justify-between">
              <span>Total Estimado: <strong>${(state.registerChargeForm.litersCharged * state.registerChargeForm.unitPrice).toFixed(2)}</strong></span>
              <span>Desglose fiscal: Subtotal + IEPS ($0.65/L) + IVA (16%)</span>
            </div>

            <div className="flex items-center justify-end gap-3 pt-4 border-t border-[var(--vtx-borderDefault)]">
              <VortexButton
                variant="secondary"
                onClick={() => state.setShowRegisterChargeModal(false)}
              >
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton
                variant="primary"
                loading={state.loading} disabled={state.loading}
                onClick={ops.handleRegisterCharge}
              >
                Guardar Carga
              </VortexButton>
            </div>
          </div>
        </VortexModal>
      )}

      {/* 5. Modal de Conciliación */}
      {state.showReconcileModal && (
        <VortexModal
          isOpen={true}
          onClose={() => state.setShowReconcileModal(false)}
          title={t('Conciliar Transacción de Combustible')}
          maxWidthClass="max-w-lg"
        >
          <div className="mt-4 space-y-4">
            <div>
              <label className="block text-xs font-semibold text-[var(--vtx-textPrimary)] mb-1">Seleccionar Vale de Combustible *</label>
              <VortexSelect
                value={String(state.reconcileForm.fuelVoucherId)}
                onChange={(val) => state.setReconcileForm({ ...state.reconcileForm, fuelVoucherId: Number(val) })}
                options={[
                  { value: '0', label: '-- Seleccione un Vale --' },
                  ...state.vouchers.map((v) => ({
                    value: String(v.id),
                    label: `${v.folio} - ${v.unitCode} (${v.authorizedLiters} L / $${v.estimatedTotalAmount.toFixed(2)})`,
                  })),
                ]}
              />
            </div>

            <div>
              <label className="block text-xs font-semibold text-[var(--vtx-textPrimary)] mb-1">Seleccionar Carga de Estación *</label>
              <VortexSelect
                value={String(state.reconcileForm.fuelChargeId)}
                onChange={(val) => state.setReconcileForm({ ...state.reconcileForm, fuelChargeId: Number(val) })}
                options={[
                  { value: '0', label: '-- Seleccione una Carga --' },
                  ...state.charges.map((c) => ({
                    value: String(c.id),
                    label: `${c.folio} - Ticket: ${c.ticketNumber} (${c.litersCharged} L / $${c.totalAmount.toFixed(2)})`,
                  })),
                ]}
              />
            </div>

            <div>
              <VortexCheckbox
                label="Cargar Excedente al Operador (Deducción en Liquidación)"
                checked={state.reconcileForm.chargeExcessToDriver}
                onChange={(checked) => state.setReconcileForm({ ...state.reconcileForm, chargeExcessToDriver: checked })}
              />
            </div>

            <div>
              <label className="block text-xs font-semibold text-[var(--vtx-textPrimary)] mb-1">Motivo de Discrepancia / Justificación</label>
              <VortexTextarea
                rows={2}
                value={state.reconcileForm.discrepancyReason || ''}
                onChange={(val) => state.setReconcileForm({ ...state.reconcileForm, discrepancyReason: val })}
                placeholder={t('Ej. Carga de calibración, variación de precio en bomba...')}
              />
            </div>

            <div className="flex items-center justify-end gap-3 pt-3 border-t border-[var(--vtx-borderDefault)]">
              <VortexButton
                variant="secondary"
                onClick={() => state.setShowReconcileModal(false)}
              >
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton
                variant="primary"
                loading={state.loading} disabled={state.loading || state.reconcileForm.fuelVoucherId === 0 || state.reconcileForm.fuelChargeId === 0}
                onClick={ops.handleReconcile}
              >
                Ejecutar Conciliación
              </VortexButton>
            </div>
          </div>
        </VortexModal>
      )}
    </>
  );
};
