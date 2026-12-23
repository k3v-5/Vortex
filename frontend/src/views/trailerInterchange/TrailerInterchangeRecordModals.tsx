import React from 'react';
import {
  VortexModal,
  VortexButton,
  VortexInput,
  VortexSelect,
  VortexTextarea, useVortexI18n
} from '../../components/vortex';
import { TrailerInterchangeState } from './useTrailerInterchangeState';

interface TrailerInterchangeRecordModalsProps {
  state: TrailerInterchangeState;
  onCreateInterchange: (e: React.FormEvent) => void;
  onCloseInterchange: (e: React.FormEvent) => void;
  formatCurrency: (amount: number) => string;
}

export const TrailerInterchangeRecordModals: React.FC<TrailerInterchangeRecordModalsProps> = ({
  state,
  onCreateInterchange,
  onCloseInterchange,
  formatCurrency
}) => {
  const { t } = useVortexI18n();
  return (
    <>
      {state.showInterchangeModal && (
        <VortexModal
          isOpen={true}
          onClose={() => state.setShowInterchangeModal(false)}
          title={<>Nuevo Intercambio EIR</>}
          subtitle={<>Equipment Interchange Receipt para remolques y cajas</>}
          maxWidthClass="max-w-xl"
        >
          <form onSubmit={onCreateInterchange} className="space-y-3 text-xs">
            <div className="grid grid-cols-2 gap-3">
              <VortexSelect
                label="Tipo de Intercambio*"
                value={state.interchangeForm.interchangeType}
                onChange={(val) => state.setInterchangeForm({ ...state.interchangeForm, interchangeType: val })}
                options={[
                  { label: 'Entrada a Patio', value: 'ENTRADA_PATIO' },
                  { label: 'Salida a Carretera', value: 'SALIDA_CARRETERA' },
                  { label: 'Transfer Cruce Binacional', value: 'TRANSFER_CROSS_BORDER' },
                  { label: 'Devolución a Línea', value: 'DEVOLUCION_LINEA' },
                ]}
              />
              <VortexSelect
                label="Línea Propietaria / SCAC*"
                value={state.interchangeForm.trailerLineOwnerId.toString()}
                onChange={(val) => state.setInterchangeForm({ ...state.interchangeForm, trailerLineOwnerId: Number(val) })}
                options={state.trailerLines.map((l) => ({
                  label: `${l.lineName} (${l.scacCode})`,
                  value: l.id.toString(),
                }))}
              />
            </div>

            <div className="grid grid-cols-3 gap-2">
              <VortexInput
                label="No. Remolque*"
                type="text"
                required
                placeholder="TR-53901"
                value={state.interchangeForm.trailerNumber}
                onChange={(val) => state.setInterchangeForm({ ...state.interchangeForm, trailerNumber: val.toUpperCase() })}
              />
              <VortexInput
                label="Placas*"
                type="text"
                required
                placeholder="R88291"
                value={state.interchangeForm.plateNumber}
                onChange={(val) => state.setInterchangeForm({ ...state.interchangeForm, plateNumber: val.toUpperCase() })}
              />
              <VortexInput
                label="Estado Placa"
                type="text"
                placeholder="TX"
                maxLength={10}
                value={state.interchangeForm.plateState}
                onChange={(val) => state.setInterchangeForm({ ...state.interchangeForm, plateState: val.toUpperCase() })}
              />
            </div>

            <div className="grid grid-cols-2 gap-3">
              <VortexInput
                label="Tracto Económico"
                type="text"
                placeholder="T-204"
                value={state.interchangeForm.tractorEconomicNumber}
                onChange={(val) => state.setInterchangeForm({ ...state.interchangeForm, tractorEconomicNumber: val.toUpperCase() })}
              />
              <VortexInput
                label="Nombre Operador / Transfer"
                type="text"
                placeholder="Juan Pérez Sánchez"
                value={state.interchangeForm.driverFullName}
                onChange={(val) => state.setInterchangeForm({ ...state.interchangeForm, driverFullName: val })}
              />
            </div>

            <div className="grid grid-cols-2 gap-3">
              <VortexInput
                label="No. Sello 1*"
                type="text"
                placeholder="SEAL-US-994821"
                value={state.interchangeForm.sealNumber1}
                onChange={(val) => state.setInterchangeForm({ ...state.interchangeForm, sealNumber1: val.toUpperCase() })}
              />
              <VortexSelect
                label="Estado del Sello*"
                value={state.interchangeForm.sealStatus}
                onChange={(val) => state.setInterchangeForm({ ...state.interchangeForm, sealStatus: val })}
                options={[
                  { label: 'INTACTO (Conforme)', value: 'INTACTO' },
                  { label: 'ROTO', value: 'ROTO' },
                  { label: 'ALTERADO (Alerta Seguridad)', value: 'ALTERADO' },
                  { label: 'SIN SELLO (Vacío)', value: 'SIN_SELLO' },
                ]}
              />
            </div>

            <div className="grid grid-cols-2 gap-3">
              <VortexInput
                label="Inspector EIR Responsable*"
                type="text"
                required
                value={state.interchangeForm.inspectorName}
                onChange={(val) => state.setInterchangeForm({ ...state.interchangeForm, inspectorName: val })}
              />
              <VortexInput
                label="Bahía de Inspección*"
                type="text"
                required
                value={state.interchangeForm.inspectionBay}
                onChange={(val) => state.setInterchangeForm({ ...state.interchangeForm, inspectionBay: val.toUpperCase() })}
              />
            </div>

            <VortexTextarea
              label={t('Observaciones')}
              rows={2}
              value={state.interchangeForm.notes || ''}
              onChange={(val) => state.setInterchangeForm({ ...state.interchangeForm, notes: val })}
            />

            <div className="flex justify-end gap-2 pt-3 border-t border-[var(--vtx-borderDefault)] border-[var(--vtx-borderStrong)]">
              <VortexButton
                variant="ghost"
                onClick={() => state.setShowInterchangeModal(false)}
              >
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton
                variant="primary"
                type="submit"
              >
                Firmar y Emitir EIR
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}

      {state.showCloseModal && (
        <VortexModal
          isOpen={true}
          onClose={() => state.setShowCloseModal(false)}
          title={<>Cerrar Intercambio EIR</>}
          maxWidthClass="max-w-sm"
        >
          <p className="text-xs text-[var(--vtx-textMuted)] mb-4">Confirmar fin de la maniobra de intercambio</p>

          <form onSubmit={onCloseInterchange} className="space-y-3 text-xs">
            <VortexInput
              label="Cerrado Por*"
              type="text"
              required
              value={state.closeForm.closedBy}
              onChange={(val) => state.setCloseForm({ ...state.closeForm, closedBy: val })}
            />
            <VortexTextarea
              label="Notas Finales de Cierre"
              rows={2}
              value={state.closeForm.finalNotes || ''}
              onChange={(val) => state.setCloseForm({ ...state.closeForm, finalNotes: val })}
            />
            <div className="flex justify-end gap-2 pt-2 border-t border-[var(--vtx-borderDefault)] border-[var(--vtx-borderStrong)]">
              <VortexButton
                variant="ghost"
                onClick={() => state.setShowCloseModal(false)}
              >
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton
                variant="primary"
                type="submit"
              >
                Confirmar Cierre
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}

      {state.selectedInterchangeDetail && (
        <VortexModal
          isOpen={true}
          onClose={() => state.setSelectedInterchangeDetail(null)}
          title={<>Acuse Oficial Equipment Interchange Receipt (EIR)</>}
          subtitle={<>Firma criptográfica, trazabilidad y estado de sellos</>}
          maxWidthClass="max-w-2xl"
        >
          <div className="space-y-4 text-xs text-[var(--vtx-textSecondary)]">
            <div className="grid grid-cols-2 sm:grid-cols-4 gap-2">
              <div className="p-2.5 bg-[var(--vtx-bgElevated)] rounded-lg">
                <span className="text-[var(--vtx-textMuted)] block text-[10px]">{t('Remolque')}</span>
                <span className="font-bold text-[var(--vtx-textPrimary)]">{state.selectedInterchangeDetail.trailerNumber}</span>
              </div>
              <div className="p-2.5 bg-[var(--vtx-bgElevated)] rounded-lg">
                <span className="text-[var(--vtx-textMuted)] block text-[10px]">Línea / SCAC</span>
                <span className="font-bold text-[var(--vtx-textPrimary)]">{state.selectedInterchangeDetail.scacCode}</span>
              </div>
              <div className="p-2.5 bg-[var(--vtx-bgElevated)] rounded-lg">
                <span className="text-[var(--vtx-textMuted)] block text-[10px]">{t('Placas')}</span>
                <span className="font-bold text-[var(--vtx-textPrimary)]">
                  {state.selectedInterchangeDetail.plateNumber} ({state.selectedInterchangeDetail.plateState})
                </span>
              </div>
              <div className="p-2.5 bg-[var(--vtx-bgElevated)] rounded-lg">
                <span className="text-[var(--vtx-textMuted)] block text-[10px]">Sello No. 1</span>
                <span className="font-mono font-bold text-[var(--vtx-textPrimary)]">{state.selectedInterchangeDetail.sealNumber1}</span>
              </div>
            </div>

            <div className="p-3 bg-[var(--vtx-bgElevated)] rounded-xl space-y-1">
              <div className="flex justify-between">
                <span className="text-[var(--vtx-textMuted)]">Inspector EIR:</span>
                <span className="font-bold text-[var(--vtx-textPrimary)]">{state.selectedInterchangeDetail.inspectorName}</span>
              </div>
              <div className="flex justify-between">
                <span className="text-[var(--vtx-textMuted)]">Operador / Línea Transfer:</span>
                <span className="font-medium text-[var(--vtx-textPrimary)]">
                  {state.selectedInterchangeDetail.driverFullName} ({state.selectedInterchangeDetail.transferCarrierName})
                </span>
              </div>
              <div className="flex justify-between">
                <span className="text-[var(--vtx-textMuted)]">Tracto Maniobrista:</span>
                <span className="font-mono text-[var(--vtx-textPrimary)]">{state.selectedInterchangeDetail.tractorEconomicNumber}</span>
              </div>
              <div className="flex justify-between">
                <span className="text-[var(--vtx-textMuted)]">Bahía de Inspección:</span>
                <span className="font-medium text-[var(--vtx-textPrimary)]">
                  {state.selectedInterchangeDetail.inspectionBay} ({state.selectedInterchangeDetail.yardLocationCode})
                </span>
              </div>
            </div>

            <div>
              <h4 className="font-bold text-[var(--vtx-textPrimary)] mb-2">
                Daños Reportados ({state.selectedInterchangeDetail.damages.length})
              </h4>
              <div className="space-y-2">
                {state.selectedInterchangeDetail.damages.map((d) => (
                  <div key={d.id} className="p-2.5 bg-[var(--vtx-semanticWarnBg)] border border-[var(--vtx-semanticWarnBorder)] rounded-lg flex justify-between items-center">
                    <div>
                      <span className="font-bold text-[var(--vtx-textPrimary)]">{d.damageLocation.replace('_', ' ')}:</span> {d.specificComponent}
                      <div className="text-[10px] text-[var(--vtx-textMuted)]">Severidad: {d.damageSeverity} • Responsable: {d.responsibleParty}</div>
                    </div>
                    <span className="font-mono font-bold text-[var(--vtx-semanticWarnText)]">{formatCurrency(d.estimatedRepairCostUsd)}</span>
                  </div>
                ))}
                {state.selectedInterchangeDetail.damages.length === 0 && (
                  <div className="p-3 bg-[var(--vtx-semanticOkBg)] text-[var(--vtx-semanticOkText)] rounded-lg text-center font-medium">
                    ✓ Remolque recibido en óptimas condiciones sin daños detectados.
                  </div>
                )}
              </div>
            </div>

            <div>
              <span className="text-[10px] text-[var(--vtx-textMuted)] block mb-0.5 font-semibold">Firma Criptográfica de Autorización</span>
              <div className="p-2 bg-[var(--vtx-bgElevated)] rounded font-mono text-[10px] text-[var(--vtx-textSecondary)] break-all select-all">
                {state.selectedInterchangeDetail.eirDigitalSignatureSha256}
              </div>
            </div>

            <div className="flex justify-end pt-3 border-t border-[var(--vtx-borderDefault)] border-[var(--vtx-borderStrong)]">
              <VortexButton
                variant="secondary"
                onClick={() => state.setSelectedInterchangeDetail(null)}
              >
                Cerrar Acuse
              </VortexButton>
            </div>
          </div>
        </VortexModal>
      )}
    </>
  );
};
