import React from 'react';
import {
  VortexModal,
  VortexButton,
  VortexInput,
  VortexSelect,
  VortexTextarea, useVortexI18n
} from '../../components/vortex';
import { TrailerInterchangeState } from './useTrailerInterchangeState';

interface TrailerInterchangeYardModalsProps {
  state: TrailerInterchangeState;
  onRegisterMovement: (e: React.FormEvent) => void;
  formatCurrency: (amount: number) => string;
}

export const TrailerInterchangeYardModals: React.FC<TrailerInterchangeYardModalsProps> = ({
  state,
  onRegisterMovement,
  formatCurrency
}) => {
  const { t } = useVortexI18n();
  return (
    <>
      {state.showMovementModal && (
        <VortexModal
          isOpen={true}
          onClose={() => state.setShowMovementModal(false)}
          title={<>Registrar Movimiento en Patio</>}
          subtitle={<>Trazabilidad de remolque, cambio de bahía o enganche</>}
          maxWidthClass="max-w-lg"
        >
          <form onSubmit={onRegisterMovement} className="space-y-3 text-xs">
            <div className="grid grid-cols-2 gap-2">
              <VortexInput
                label="No. Remolque / Caja*"
                type="text"
                required
                placeholder="SWFT-53109"
                value={state.movementForm.trailerNumber}
                onChange={(val) => state.setMovementForm({ ...state.movementForm, trailerNumber: val.toUpperCase() })}
              />
              <VortexSelect
                label="Línea Propietaria*"
                value={state.movementForm.trailerLineOwnerId.toString()}
                onChange={(val) => state.setMovementForm({ ...state.movementForm, trailerLineOwnerId: Number(val) })}
                options={state.trailerLines.map((line) => ({
                  label: `${line.lineName} (${line.scacCode})`,
                  value: line.id.toString(),
                }))}
              />
            </div>

            <div className="grid grid-cols-2 gap-2">
              <VortexSelect
                label="Tipo de Movimiento*"
                value={state.movementForm.movementType}
                onChange={(val) => state.setMovementForm({ ...state.movementForm, movementType: val })}
                options={[
                  { label: 'Entrada a Patio', value: 'ENTRADA_PATIO' },
                  { label: 'Cambio de Bahía', value: 'CAMBIO_BAHIA' },
                  { label: 'Enganche a Tracto', value: 'ENGANCHE_TRACTO' },
                  { label: 'Desenganche en Andén', value: 'DESENGANCHE' },
                  { label: 'Salida de Patio', value: 'SALIDA_PATIO' },
                ]}
              />
              <VortexInput
                label="Tracto Maniobra"
                type="text"
                placeholder="T-102"
                value={state.movementForm.tractorEconomicNumber || ''}
                onChange={(val) => state.setMovementForm({ ...state.movementForm, tractorEconomicNumber: val })}
              />
            </div>

            <div className="grid grid-cols-2 gap-2">
              <VortexInput
                label="Ubicación Origen"
                type="text"
                value={state.movementForm.sourceYardLocation}
                onChange={(val) => state.setMovementForm({ ...state.movementForm, sourceYardLocation: val })}
              />
              <VortexInput
                label="Bahía Origen"
                type="text"
                placeholder="B-01"
                value={state.movementForm.sourceBayNumber || ''}
                onChange={(val) => state.setMovementForm({ ...state.movementForm, sourceBayNumber: val })}
              />
            </div>

            <div className="grid grid-cols-2 gap-2">
              <VortexInput
                label="Ubicación Destino"
                type="text"
                value={state.movementForm.destinationYardLocation}
                onChange={(val) => state.setMovementForm({ ...state.movementForm, destinationYardLocation: val })}
              />
              <VortexInput
                label="Bahía Destino"
                type="text"
                placeholder="B-12"
                value={state.movementForm.destinationBayNumber || ''}
                onChange={(val) => state.setMovementForm({ ...state.movementForm, destinationBayNumber: val })}
              />
            </div>

            <VortexInput
              label="Operador de Maniobra"
              type="text"
              value={state.movementForm.driverFullName || ''}
              onChange={(val) => state.setMovementForm({ ...state.movementForm, driverFullName: val })}
            />

            <VortexTextarea
              label={t('Observaciones')}
              rows={2}
              value={state.movementForm.observations || ''}
              onChange={(val) => state.setMovementForm({ ...state.movementForm, observations: val })}
            />

            <div className="flex justify-end gap-2 pt-3 border-t border-[var(--vtx-borderDefault)] border-[var(--vtx-borderStrong)]">
              <VortexButton
                variant="ghost"
                onClick={() => state.setShowMovementModal(false)}
              >
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton
                variant="primary"
                type="submit"
              >
                
                {t('Registrar Movimiento')}
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}

      {state.showDemurrageModal && state.demurrageResult && (
        <VortexModal
          isOpen={true}
          onClose={() => state.setShowDemurrageModal(false)}
          title={<>Liquidación de Demoras Per Diem</>}
          subtitle={<>{t('Remolque')} {state.selectedMovementForDemurrage?.trailerNumber || state.demurrageResult.trailerNumber} ({state.selectedMovementForDemurrage?.lineName || state.demurrageResult.lineName})</>}
          maxWidthClass="max-w-md"
        >
          <div className="space-y-3 text-xs">
            <div className="p-3 bg-[var(--vtx-bgElevated)] bg-[var(--vtx-bgSubtle)] rounded-xl space-y-2">
              <div className="flex justify-between">
                <span className="text-[var(--vtx-textMuted)]">Días Totales en Patio:</span>
                <span className="font-bold text-[var(--vtx-textPrimary)]">{state.demurrageResult.daysInYard} días</span>
              </div>
              <div className="flex justify-between">
                <span className="text-[var(--vtx-textMuted)]">Días Libres Otorgados (Free Time):</span>
                <span className="font-bold text-[var(--vtx-semanticOkText)]">{state.demurrageResult.freeDaysGranted} días</span>
              </div>
              <div className="flex justify-between border-t border-[var(--vtx-borderDefault)] border-[var(--vtx-borderStrong)] pt-1">
                <span className="text-[var(--vtx-textMuted)]">Días Cobrables Excedentes:</span>
                <span className="font-bold text-[var(--vtx-semanticCritText)]">{state.demurrageResult.billableDemurrageDays} días</span>
              </div>
              <div className="flex justify-between">
                <span className="text-[var(--vtx-textMuted)]">Tarifa Diaria Per Diem:</span>
                <span className="font-mono">{formatCurrency(state.demurrageResult.dailyPerDiemRateUsd)} / día</span>
              </div>
              <div className="flex justify-between border-t border-[var(--vtx-borderDefault)] border-[var(--vtx-borderStrong)] pt-1.5 text-sm font-bold">
                <span className="text-[var(--vtx-textPrimary)]">Total Demoras a Cobrar:</span>
                <span className="text-[var(--vtx-semanticCritText)]">{formatCurrency(state.demurrageResult.totalDemurrageUsd)}</span>
              </div>
            </div>

            <div>
              <span className="text-[10px] text-[var(--vtx-textMuted)] block mb-0.5 font-semibold">Token de Control Fiscal Criptográfico Control</span>
              <div className="p-2 bg-[var(--vtx-bgElevated)] rounded font-mono text-[10px] text-[var(--vtx-textSecondary)] break-all select-all">
                {state.demurrageResult.calculationTokenSha256}
              </div>
            </div>

            <div className="flex justify-end pt-3 border-t border-[var(--vtx-borderDefault)] border-[var(--vtx-borderStrong)]">
              <VortexButton
                variant="secondary"
                onClick={() => state.setShowDemurrageModal(false)}
              >
                Aceptar
              </VortexButton>
            </div>
          </div>
        </VortexModal>
      )}
    </>
  );
};
