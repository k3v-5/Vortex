import React from 'react';
import { useAuth, formatSessionAuthorizer } from '../../contexts/AuthContext';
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

interface FuelAndDieselVoucherModalsProps {
  state: FuelAndDieselState;
  ops: FuelAndDieselOperations;
}

export const FuelAndDieselVoucherModals: React.FC<FuelAndDieselVoucherModalsProps> = ({ state, ops }) => {
  const { t } = useVortexI18n();
  const { user } = useAuth();
  const sessionAuthorizer = formatSessionAuthorizer(user);

  React.useEffect(() => {
    if (sessionAuthorizer && state.authVoucherForm.authorizedBy !== sessionAuthorizer) {
      state.setAuthVoucherForm({ ...state.authVoucherForm, authorizedBy: sessionAuthorizer });
    }
  }, [sessionAuthorizer, state.authVoucherForm.authorizedBy]);

  return (
    <>
      {/* 1. Modal de Creación de Vale */}
      {state.showCreateVoucherModal && (
        <VortexModal
          isOpen={true}
          onClose={() => state.setShowCreateVoucherModal(false)}
          title={t('Emitir Vale Electrónico de Combustible')}
          maxWidthClass="max-w-xl"
        >
          <div className="mt-4 space-y-4">
            <div className="grid grid-cols-1 sm:grid-cols-2 gap-4">
              <div>
                <label className="block text-xs font-semibold text-[var(--vtx-textPrimary)] mb-1">Unidad (Económico) *</label>
                <VortexInput
                  required
                  placeholder="Ej. T-101"
                  value={state.createVoucherForm.unitCode}
                  onChange={(val) => state.setCreateVoucherForm({ ...state.createVoucherForm, unitCode: val })}
                />
              </div>

              <div>
                <label className="block text-xs font-semibold text-[var(--vtx-textPrimary)] mb-1">Nombre Operador *</label>
                <VortexInput
                  required
                  placeholder="Nombre completo del chofer"
                  value={state.createVoucherForm.driverFullName}
                  onChange={(val) => state.setCreateVoucherForm({ ...state.createVoucherForm, driverFullName: val })}
                />
              </div>

              <div>
                <label className="block text-xs font-semibold text-[var(--vtx-textPrimary)] mb-1">Tipo de Combustible *</label>
                <VortexSelect
                  value={state.createVoucherForm.fuelType || 'Diesel'}
                  onChange={(val) => state.setCreateVoucherForm({ ...state.createVoucherForm, fuelType: val })}
                  options={[
                    { value: 'Diesel', label: 'Diésel Automotriz Regular' },
                    { value: 'Diesel Ultra Bajo Azufre (ULSD)', label: 'Diésel ULSD (Importación EPA)' },
                    { value: 'Urea Automotriz (DEF)', label: 'Urea Grado Automotriz (DEF)' },
                  ]}
                />
              </div>

              <div>
                <label className="block text-xs font-semibold text-[var(--vtx-textPrimary)] mb-1">Estación en Convenio *</label>
                <VortexSelect
                  value={String(state.createVoucherForm.stationId || '0')}
                  onChange={(val) => {
                    const stId = Number(val);
                    const selected = state.stations.find((s) => s.id === stId);
                    state.setCreateVoucherForm({
                      ...state.createVoucherForm,
                      stationId: stId,
                      stationName: selected?.name || '',
                      unitPrice: selected?.agreedDieselPrice || state.createVoucherForm.unitPrice,
                    });
                  }}
                  options={[
                    { value: '0', label: '-- Seleccione Estación --' },
                    ...state.stations.map((st) => ({
                      value: String(st.id),
                      label: `${st.name} (${st.stationCode})`,
                    })),
                  ]}
                />
              </div>

              <div>
                <label className="block text-xs font-semibold text-[var(--vtx-textPrimary)] mb-1">Litros Autorizados *</label>
                <VortexInput
                  type="number"
                  step="1"
                  min="1"
                  required
                  value={String(state.createVoucherForm.authorizedLiters)}
                  onChange={(val) => state.setCreateVoucherForm({ ...state.createVoucherForm, authorizedLiters: Number(val) })}
                />
              </div>

              <div>
                <label className="block text-xs font-semibold text-[var(--vtx-textPrimary)] mb-1">Precio Pactado / Litro ($) *</label>
                <VortexInput
                  type="number"
                  step="0.01"
                  required
                  value={String(state.createVoucherForm.unitPrice)}
                  onChange={(val) => state.setCreateVoucherForm({ ...state.createVoucherForm, unitPrice: Number(val) })}
                />
              </div>

              <div>
                <label className="block text-xs font-semibold text-[var(--vtx-textPrimary)] mb-1">Odómetro Actual (km) *</label>
                <VortexInput
                  type="number"
                  required
                  value={String(state.createVoucherForm.odometer)}
                  onChange={(val) => state.setCreateVoucherForm({ ...state.createVoucherForm, odometer: Number(val) })}
                />
              </div>

              <div className="flex flex-col justify-center">
                <div className="mt-4">
                  <VortexCheckbox
                    label="Permitir Tanque Lleno"
                    checked={state.createVoucherForm.isFullTankAllowed}
                    onChange={(checked) => state.setCreateVoucherForm({ ...state.createVoucherForm, isFullTankAllowed: checked })}
                  />
                </div>
              </div>
            </div>

            <div>
              <label className="block text-xs font-semibold text-[var(--vtx-textPrimary)] mb-1">Observaciones / Ruta</label>
              <VortexTextarea
                rows={2}
                value={state.createVoucherForm.notes || ''}
                onChange={(val) => state.setCreateVoucherForm({ ...state.createVoucherForm, notes: val })}
              />
            </div>

            <div className="p-3 bg-[var(--vtx-semanticWarnBg)] border border-[var(--vtx-semanticWarnBorder)] rounded-lg text-xs text-[var(--vtx-semanticWarnText)] flex items-center justify-between">
              <span>Total Estimado: <strong>${(state.createVoucherForm.authorizedLiters * state.createVoucherForm.unitPrice).toFixed(2)}</strong></span>
              <span className="font-mono text-[10px]">Cálculo automático de Hashing Control</span>
            </div>

            <div className="flex items-center justify-end gap-3 pt-4 border-t border-[var(--vtx-borderDefault)]">
              <VortexButton
                variant="secondary"
                onClick={() => state.setShowCreateVoucherModal(false)}
              >
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton
                variant="primary"
                loading={state.loading} disabled={state.loading}
                onClick={ops.handleCreateVoucher}
              >
                
                {t('Emitir Vale')}
              </VortexButton>
            </div>
          </div>
        </VortexModal>
      )}

      {/* 2. Modal de Autorización de Vale */}
      {state.showAuthorizeVoucherModal && state.selectedVoucher && (
        <VortexModal
          isOpen={true}
          onClose={() => state.setShowAuthorizeVoucherModal(false)}
          title={`Autorizar Vale ${state.selectedVoucher.folio}`}
          maxWidthClass="max-w-md"
        >
          <div className="mt-4 space-y-4">
            <div className="text-xs text-[var(--vtx-textSecondary)] space-y-1 bg-[var(--vtx-bgElevated)] p-3 rounded-lg border border-[var(--vtx-borderDefault)]">
              <div>{t('Unidad:')} <strong className="text-[var(--vtx-textPrimary)]">{state.selectedVoucher.unitCode}</strong> | Operador: <strong className="text-[var(--vtx-textPrimary)]">{state.selectedVoucher.driverFullName}</strong></div>
              <div>Litros: <strong>{state.selectedVoucher.authorizedLiters} L</strong> | Importe: <strong>${state.selectedVoucher.estimatedTotalAmount.toFixed(2)}</strong></div>
              <div>{t('Estación:')} <strong>{state.selectedVoucher.stationName}</strong></div>
            </div>

            <div>
              <label className="block text-xs font-semibold text-[var(--vtx-textPrimary)] mb-1">Autorizador</label>
              <VortexInput
                required
                readOnly
                disabled
                value={sessionAuthorizer}
              />
            </div>

            <div>
              <label className="block text-xs font-semibold text-[var(--vtx-textPrimary)] mb-1">Motivo / Notas de Aprobación</label>
              <VortexTextarea
                rows={2}
                value={state.authVoucherForm.reason || ''}
                onChange={(val) => state.setAuthVoucherForm({ ...state.authVoucherForm, reason: val })}
              />
            </div>

            <div className="flex items-center justify-end gap-3 pt-3 border-t border-[var(--vtx-borderDefault)]">
              <VortexButton
                variant="secondary"
                onClick={() => state.setShowAuthorizeVoucherModal(false)}
              >
                
                {t('Volver')}
              </VortexButton>
              <VortexButton
                variant="cryo"
                loading={state.loading} disabled={state.loading}
                onClick={ops.handleAuthorizeVoucher}
              >
                Aprobar y Timbrar Vale
              </VortexButton>
            </div>
          </div>
        </VortexModal>
      )}

      {/* 3. Modal de Cancelación de Vale */}
      {state.showCancelVoucherModal && state.selectedVoucher && (
        <VortexModal
          isOpen={true}
          onClose={() => state.setShowCancelVoucherModal(false)}
          title={`Cancelar Vale ${state.selectedVoucher.folio}`}
          maxWidthClass="max-w-md"
        >
          <div className="mt-4 space-y-4">
            <div>
              <label className="block text-xs font-semibold text-[var(--vtx-textPrimary)] mb-1">Motivo de Cancelación *</label>
              <VortexTextarea
                rows={3}
                required
                value={state.cancelVoucherForm.cancellationReason}
                onChange={(val) => state.setCancelVoucherForm({ ...state.cancelVoucherForm, cancellationReason: val })}
              />
            </div>

            <div>
              <label className="block text-xs font-semibold text-[var(--vtx-textPrimary)] mb-1">Usuario que Cancela</label>
              <VortexInput
                required
                value={state.cancelVoucherForm.user}
                onChange={(val) => state.setCancelVoucherForm({ ...state.cancelVoucherForm, user: val })}
              />
            </div>

            <div className="flex items-center justify-end gap-3 pt-3 border-t border-[var(--vtx-borderDefault)]">
              <VortexButton
                variant="secondary"
                onClick={() => state.setShowCancelVoucherModal(false)}
              >
                Regresar
              </VortexButton>
              <VortexButton
                variant="danger"
                loading={state.loading} disabled={state.loading}
                onClick={ops.handleCancelVoucher}
              >
                
                {t('Confirmar Cancelación')}
              </VortexButton>
            </div>
          </div>
        </VortexModal>
      )}
    </>
  );
};
