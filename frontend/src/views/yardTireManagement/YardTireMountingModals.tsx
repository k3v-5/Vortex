import React from 'react';
import { Truck, Wrench } from 'lucide-react';
import {
  VortexModal,
  VortexInput,
  VortexSelect,
  VortexButton, useVortexI18n,
} from '../../components/vortex';
import { useYardTireState } from './useYardTireState';

type YardTireState = ReturnType<typeof useYardTireState>;

interface YardTireMountingModalsProps {
  state: YardTireState;
  handleMountTire: (e: React.FormEvent) => Promise<void>;
  handleDismountTire: (e: React.FormEvent) => Promise<void>;
}

export const YardTireMountingModals: React.FC<YardTireMountingModalsProps> = ({
  state,
  handleMountTire,
  handleDismountTire,
}) => {
  const { t: vt } = useVortexI18n();
  const {
    showMountModal,
    setShowMountModal,
    mountForm,
    setMountForm,
    tires,
    showDismountModal,
    setShowDismountModal,
    selectedMounting,
    dismountForm,
    setDismountForm,
    ids,
  } = state;

  return (
    <>
      {showMountModal && (
        <VortexModal
          isOpen={true}
          onClose={() => setShowMountModal(false)}
          title={
            <>
              <Truck className="w-5 h-5 text-[var(--vtx-semanticWarnText)]" />
              Montar Neumático en Unidad
            </>
          }
          maxWidthClass="max-w-lg"
        >
          <form onSubmit={handleMountTire} className="space-y-3">
            <VortexSelect
              id={ids.modalMountTireId}
              label="Seleccionar Llanta de Patio"
              required
              value={String(mountForm.tireInventoryId)}
              onChange={(val) => {
                const selId = Number(val);
                const selected = tires.find((t) => t.id === selId);
                setMountForm({
                  ...mountForm,
                  tireInventoryId: selId,
                  mountingTreadDepthMm: selected?.treadDepthMm || 0,
                });
              }}
              options={[
                { value: '0', label: 'Seleccione una llanta en stock...' },
                ...tires
                  .filter((t) => t.status === 'EN_PATIO_STOCK')
                  .map((t) => ({
                    value: String(t.id),
                    label: `${t.tireCode} - ${t.brand} ${t.model} (${t.tireCondition}, ${t.treadDepthMm} mm)`,
                  })),
              ]}
            />

            <div className="grid grid-cols-2 gap-3">
              <VortexInput
                id={ids.modalMountUnitId}
                label={vt('Económico Unidad')}
                required
                value={mountForm.unitEconomicNumber}
                onChange={(val) => setMountForm({ ...mountForm, unitEconomicNumber: val })}
              />
              <VortexInput
                id={ids.modalMountAxleId}
                label="Número de Eje (1 a 6)"
                type="number"
                min={1}
                max={6}
                required
                value={mountForm.axleNumber}
                onChange={(val) => setMountForm({ ...mountForm, axleNumber: Number(val) })}
              />
            </div>

            <div className="grid grid-cols-2 gap-3">
              <VortexSelect
                id={ids.modalMountPosId}
                label="Código de Posición"
                value={mountForm.positionCode}
                onChange={(val) => setMountForm({ ...mountForm, positionCode: val })}
                options={[
                  { value: 'E1-DIR-IZQ', label: 'E1-DIR-IZQ (Direccional Izq)' },
                  { value: 'E1-DIR-DER', label: 'E1-DIR-DER (Direccional Der)' },
                  { value: 'E2-TRAC-EXT-IZQ', label: 'E2-TRAC-EXT-IZQ (Tracción Ext Izq)' },
                  { value: 'E2-TRAC-INT-IZQ', label: 'E2-TRAC-INT-IZQ (Tracción Int Izq)' },
                  { value: 'E2-TRAC-INT-DER', label: 'E2-TRAC-INT-DER (Tracción Int Der)' },
                  { value: 'E2-TRAC-EXT-DER', label: 'E2-TRAC-EXT-DER (Tracción Ext Der)' },
                ]}
              />
              <VortexSelect
                id={ids.modalMountAxleTypeId}
                label="Tipo de Eje"
                value={mountForm.axleType}
                onChange={(val) => setMountForm({ ...mountForm, axleType: val })}
                options={[
                  { value: 'DIRECCION', label: 'DIRECCION (Prohibido Renovados)' },
                  { value: 'TRACCION', label: 'TRACCION' },
                  { value: 'ARRASTRE', label: 'ARRASTRE' },
                ]}
              />
            </div>

            <div className="grid grid-cols-2 gap-3">
              <VortexInput
                id={ids.modalMountOdoId}
                label="Odómetro al Montar (km)"
                type="number"
                required
                value={mountForm.mountingOdometerKm}
                onChange={(val) => setMountForm({ ...mountForm, mountingOdometerKm: Number(val) })}
              />
              <VortexInput
                id={ids.modalMountTreadId}
                label="Profundidad al Montar (mm)"
                type="number"
                step="0.1"
                required
                value={mountForm.mountingTreadDepthMm}
                onChange={(val) => setMountForm({ ...mountForm, mountingTreadDepthMm: Number(val) })}
              />
            </div>

            <div className="grid grid-cols-2 gap-3">
              <VortexInput
                id={ids.modalMountTechId}
                label="Técnico Montador"
                required
                value={mountForm.technicianName}
                onChange={(val) => setMountForm({ ...mountForm, technicianName: val })}
              />
              <VortexInput
                id={ids.modalMountTorqueId}
                label="Torque Calibrado (lb-ft)"
                type="number"
                step="1"
                required
                value={mountForm.calibratedTorqueFootPounds}
                onChange={(val) => setMountForm({ ...mountForm, calibratedTorqueFootPounds: Number(val) })}
              />
            </div>

            <VortexInput
              id={ids.modalMountWrenchId}
              label="Serie de Torquímetro (Calibración Digital)"
              value={mountForm.torqueWrenchSerial || ''}
              onChange={(val) => setMountForm({ ...mountForm, torqueWrenchSerial: val })}
              placeholder="ej. TORQ-DIG-CENAM-88"
            />

            <div className="flex justify-end gap-3 pt-3">
              <VortexButton
                variant="secondary"
                onClick={() => setShowMountModal(false)}
              >
                
                {vt('Cancelar')}
              </VortexButton>
              <VortexButton
                variant="primary"
                type="submit"
              >
                Registrar Montaje
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}

      {showDismountModal && selectedMounting && (
        <VortexModal
          isOpen={true}
          onClose={() => setShowDismountModal(false)}
          title={
            <>
              <Wrench className="w-5 h-5 text-[var(--vtx-semanticCritText)]" />
              Desmontar Llanta: {selectedMounting.tireCode}
            </>
          }
          maxWidthClass="max-w-md"
        >
          <form onSubmit={handleDismountTire} className="space-y-3">
            <div className="grid grid-cols-2 gap-3">
              <VortexInput
                id={ids.modalDismountOdoId}
                label="Odómetro Desmonte (km)"
                type="number"
                required
                value={dismountForm.dismountOdometerKm}
                onChange={(val) => setDismountForm({ ...dismountForm, dismountOdometerKm: Number(val) })}
              />
              <VortexInput
                id={ids.modalDismountTreadId}
                label="Milimetraje al Retirar (mm)"
                type="number"
                step="0.1"
                required
                value={dismountForm.dismountTreadDepthMm}
                onChange={(val) => setDismountForm({ ...dismountForm, dismountTreadDepthMm: Number(val) })}
              />
            </div>

            <VortexSelect
              id={ids.modalDismountReasonId}
              label="Motivo de Desmontaje"
              value={dismountForm.dismountReason}
              onChange={(val) => setDismountForm({ ...dismountForm, dismountReason: val })}
              options={[
                { value: 'DESGASTE_LIMITE_NOM068', label: 'DESGASTE_LIMITE_NOM068' },
                { value: 'ROTACION_PROGRAMADA', label: 'ROTACION_PROGRAMADA' },
                { value: 'CORTE_DANIO_ESTRUCTURAL', label: 'CORTE_DANIO_ESTRUCTURAL' },
                { value: 'ENVIO_A_RENOVADO', label: 'ENVIO_A_RENOVADO' },
              ]}
            />

            <VortexSelect
              id={ids.modalDismountDestId}
              label="Destino del Neumático"
              value={dismountForm.targetDestination}
              onChange={(val) => setDismountForm({ ...dismountForm, targetDestination: val })}
              options={[
                { value: 'EN_PATIO_STOCK', label: 'EN_PATIO_STOCK (Rack de Patio)' },
                { value: 'EN_PROCESO_RENOVADO', label: 'EN_PROCESO_RENOVADO (Casco para Planta)' },
                { value: 'BAJA_DESECHO', label: 'BAJA_DESECHO (Scrap / Baja Definitiva)' },
              ]}
            />

            <VortexInput
              id={ids.modalDismountTechId}
              label="Técnico que Desmonta"
              required
              value={dismountForm.dismountTechnicianName}
              onChange={(val) => setDismountForm({ ...dismountForm, dismountTechnicianName: val })}
            />

            <div className="flex justify-end gap-3 pt-3">
              <VortexButton
                variant="secondary"
                onClick={() => setShowDismountModal(false)}
              >
                
                {vt('Cancelar')}
              </VortexButton>
              <VortexButton
                variant="danger"
                type="submit"
              >
                Confirmar Desmontaje
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}
    </>
  );
};
