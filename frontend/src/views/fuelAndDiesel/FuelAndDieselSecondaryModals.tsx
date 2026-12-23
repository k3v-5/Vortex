import React from 'react';
import {
  VortexModal,
  VortexButton,
  VortexInput,
  VortexSelect,
 useVortexI18n, } from '../../components/vortex';
import type { FuelProviderTypeEnum } from '../../types/modular-engine';
import type { FuelAndDieselState } from './useFuelAndDieselState';
import type { FuelAndDieselOperations } from './useFuelAndDieselOperations';

interface FuelAndDieselSecondaryModalsProps {
  state: FuelAndDieselState;
  ops: FuelAndDieselOperations;
}

export const FuelAndDieselSecondaryModals: React.FC<FuelAndDieselSecondaryModalsProps> = ({ state, ops }) => {
  const { t } = useVortexI18n();
  return (
    <>
      {/* 6. Modal de Importación de Layout */}
      {state.showImportLayoutModal && (
        <VortexModal
          isOpen={true}
          onClose={() => state.setShowImportLayoutModal(false)}
          title={t('Importar Layout Masivo de Estaciones')}
          maxWidthClass="max-w-lg"
        >
          <div className="mt-4 space-y-4">
            <div>
              <label className="block text-xs font-semibold text-[var(--vtx-textPrimary)] mb-1">Proveedor de Combustible *</label>
              <VortexSelect
                value={String(state.importLayoutForm.providerType)}
                onChange={(val) =>
                  state.setImportLayoutForm({
                    ...state.importLayoutForm,
                    providerType: Number(val) as FuelProviderTypeEnum,
                  })
                }
                options={[
                  { value: '1', label: 'Edenred Diésel México' },
                  { value: '2', label: 'Efectivale Combustible' },
                  { value: '3', label: 'Pemex Flotilla' },
                  { value: '4', label: 'Gasolinera Convenio Local' },
                ]}
              />
            </div>

            <div>
              <label className="block text-xs font-semibold text-[var(--vtx-textPrimary)] mb-1">Nombre de Archivo Layout (.csv / .txt)</label>
              <VortexInput
                required
                value={state.importLayoutForm.originalFileName}
                onChange={(val) => state.setImportLayoutForm({ ...state.importLayoutForm, originalFileName: val })}
              />
            </div>

            <div className="p-3 bg-[var(--vtx-semanticCryoBg)] border border-[var(--vtx-semanticCryoBorder)] rounded-lg text-xs text-[var(--vtx-semanticCryoText)] space-y-1">
              <div className="font-semibold">Registros de Prueba a Cargar ({state.importLayoutForm.records.length}):</div>
              {state.importLayoutForm.records.map((r, i) => (
                <div key={i} className="text-[11px] font-mono text-[var(--vtx-semanticCryoText)]">
                  • {r.unitCode} | {r.litersCharged} L | Ticket: {r.ticketNumber} | ${r.unitPrice}/L
                </div>
              ))}
            </div>

            <div className="flex items-center justify-end gap-3 pt-3 border-t border-[var(--vtx-borderDefault)]">
              <VortexButton
                variant="secondary"
                onClick={() => state.setShowImportLayoutModal(false)}
              >
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton
                variant="primary"
                loading={state.loading} disabled={state.loading}
                onClick={ops.handleImportLayout}
              >
                Procesar e Importar Lote
              </VortexButton>
            </div>
          </div>
        </VortexModal>
      )}

      {/* 7. Modal de Dispersión a Liquidación */}
      {state.showDisperseModal && (
        <VortexModal
          isOpen={true}
          onClose={() => state.setShowDisperseModal(false)}
          title={t('Dispersar Cargas a Liquidación')}
          maxWidthClass="max-w-md"
        >
          <div className="mt-4 space-y-4">
            <div className="text-xs text-[var(--vtx-textSecondary)] bg-[var(--vtx-semanticCryoBg)] border border-[var(--vtx-semanticCryoBorder)] p-3 rounded-lg space-y-1">
              <div>Cargas seleccionadas: <strong className="text-[var(--vtx-textPrimary)]">{state.selectedChargesForDispersion.length}</strong></div>
              <div>Se asignarán al folio de liquidación de viaje especificado.</div>
            </div>

            <div>
              <label className="block text-xs font-semibold text-[var(--vtx-textPrimary)] mb-1">Folio de Liquidación de Viaje *</label>
              <VortexInput
                required
                placeholder="Ej. LIQ-2026-0042"
                value={state.dispersionForm.settlementFolio}
                onChange={(val) => state.setDispersionForm({ ...state.dispersionForm, settlementFolio: val })}
              />
            </div>

            <div>
              <label className="block text-xs font-semibold text-[var(--vtx-textPrimary)] mb-1">Dispersado Por</label>
              <VortexInput
                required
                value={state.dispersionForm.dispersedBy}
                onChange={(val) => state.setDispersionForm({ ...state.dispersionForm, dispersedBy: val })}
              />
            </div>

            <div className="flex items-center justify-end gap-3 pt-3 border-t border-[var(--vtx-borderDefault)]">
              <VortexButton
                variant="secondary"
                onClick={() => state.setShowDisperseModal(false)}
              >
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton
                variant="primary"
                loading={state.loading} disabled={state.loading}
                onClick={ops.handleDisperse}
              >
                
                {t('Confirmar Dispersión')}
              </VortexButton>
            </div>
          </div>
        </VortexModal>
      )}

      {/* 8. Modal de Estación en Convenio */}
      {state.showStationModal && (
        <VortexModal
          isOpen={true}
          onClose={() => state.setShowStationModal(false)}
          title="Registrar Estación de Servicio Convenio"
          maxWidthClass="max-w-xl"
        >
          <div className="mt-4 space-y-4">
            <div className="grid grid-cols-1 sm:grid-cols-2 gap-4">
              <div>
                <label className="block text-xs font-semibold text-[var(--vtx-textPrimary)] mb-1">Código Estación *</label>
                <VortexInput
                  required
                  placeholder="Ej. EST-MTY-01"
                  value={state.stationForm.stationCode}
                  onChange={(val) => state.setStationForm({ ...state.stationForm, stationCode: val })}
                />
              </div>

              <div>
                <label className="block text-xs font-semibold text-[var(--vtx-textPrimary)] mb-1">Nombre Comercial *</label>
                <VortexInput
                  required
                  placeholder="Ej. Gasolinera El Crucero MTY"
                  value={state.stationForm.name}
                  onChange={(val) => state.setStationForm({ ...state.stationForm, name: val })}
                />
              </div>

              <div>
                <label className="block text-xs font-semibold text-[var(--vtx-textPrimary)] mb-1">Razón Social *</label>
                <VortexInput
                  required
                  value={state.stationForm.corporateName}
                  onChange={(val) => state.setStationForm({ ...state.stationForm, corporateName: val })}
                />
              </div>

              <div>
                <label className="block text-xs font-semibold text-[var(--vtx-textPrimary)] mb-1">RFC Fiscal *</label>
                <VortexInput
                  required
                  value={state.stationForm.taxIdRfc}
                  onChange={(val) => state.setStationForm({ ...state.stationForm, taxIdRfc: val.toUpperCase() })}
                />
              </div>

              <div className="sm:col-span-2">
                <label className="block text-xs font-semibold text-[var(--vtx-textPrimary)] mb-1">Dirección Completa *</label>
                <VortexInput
                  required
                  value={state.stationForm.address}
                  onChange={(val) => state.setStationForm({ ...state.stationForm, address: val })}
                />
              </div>

              <div>
                <label className="block text-xs font-semibold text-[var(--vtx-textPrimary)] mb-1">Ciudad *</label>
                <VortexInput
                  required
                  value={state.stationForm.city}
                  onChange={(val) => state.setStationForm({ ...state.stationForm, city: val })}
                />
              </div>

              <div>
                <label className="block text-xs font-semibold text-[var(--vtx-textPrimary)] mb-1">Estado *</label>
                <VortexInput
                  required
                  value={state.stationForm.state}
                  onChange={(val) => state.setStationForm({ ...state.stationForm, state: val })}
                />
              </div>

              <div>
                <label className="block text-xs font-semibold text-[var(--vtx-textPrimary)] mb-1">Precio Diésel Pactado ($) *</label>
                <VortexInput
                  type="number"
                  step="0.01"
                  required
                  value={String(state.stationForm.agreedDieselPrice)}
                  onChange={(val) => state.setStationForm({ ...state.stationForm, agreedDieselPrice: Number(val) })}
                />
              </div>

              <div>
                <label className="block text-xs font-semibold text-[var(--vtx-textPrimary)] mb-1">Descuento Corporativo / Litro ($)</label>
                <VortexInput
                  type="number"
                  step="0.01"
                  value={String(state.stationForm.corporateDiscountPerLiter)}
                  onChange={(val) => state.setStationForm({ ...state.stationForm, corporateDiscountPerLiter: Number(val) })}
                />
              </div>
            </div>

            <div className="flex items-center justify-end gap-3 pt-4 border-t border-[var(--vtx-borderDefault)]">
              <VortexButton
                variant="secondary"
                onClick={() => state.setShowStationModal(false)}
              >
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton
                variant="primary"
                loading={state.loading} disabled={state.loading}
                onClick={ops.handleSaveStation}
              >
                Guardar Estación
              </VortexButton>
            </div>
          </div>
        </VortexModal>
      )}
    </>
  );
};
