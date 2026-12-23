import React from 'react';
import { Gauge, RotateCw } from 'lucide-react';
import {
  VortexModal,
  VortexInput,
  VortexSelect,
  VortexButton, useVortexI18n,
} from '../../components/vortex';
import { useYardTireState } from './useYardTireState';

type YardTireState = ReturnType<typeof useYardTireState>;

interface YardTireInspectionModalsProps {
  state: YardTireState;
  handleRecordInspection: (e: React.FormEvent) => Promise<void>;
  handleProcessRotation: (e: React.FormEvent) => Promise<void>;
}

export const YardTireInspectionModals: React.FC<YardTireInspectionModalsProps> = ({
  state,
  handleRecordInspection,
  handleProcessRotation,
}) => {
  const { t: vt } = useVortexI18n();
  const {
    showInspectionModal,
    setShowInspectionModal,
    inspForm,
    setInspForm,
    tires,
    showRotationModal,
    setShowRotationModal,
    rotForm,
    setRotForm,
    ids,
  } = state;

  return (
    <>
      {showInspectionModal && (
        <VortexModal
          isOpen={true}
          onClose={() => setShowInspectionModal(false)}
          title={
            <>
              <Gauge className="w-5 h-5 text-[var(--vtx-semanticWarnText)]" />
              Inspección Milimétrica de 3 Puntos & Presión
            </>
          }
          maxWidthClass="max-w-lg"
        >
          <form onSubmit={handleRecordInspection} className="space-y-3">
            <VortexSelect
              id={ids.modalInspTireId}
              label={vt('Neumático')}
              required
              value={String(inspForm.tireInventoryId)}
              onChange={(val) => {
                const selId = Number(val);
                const sel = tires.find((t) => t.id === selId);
                setInspForm({
                  ...inspForm,
                  tireInventoryId: selId,
                  unitEconomicNumber: sel?.currentUnitEconomicNumber || 'TRACTO-101',
                  positionCode: sel?.currentAxlePositionCode || 'E1-DIR-IZQ',
                });
              }}
              options={tires.map((t) => ({
                value: String(t.id),
                label: `${t.tireCode} - ${t.brand} (${t.status}, ${t.currentUnitEconomicNumber || 'PATIO'})`,
              }))}
            />

            <div className="grid grid-cols-3 gap-3">
              <VortexInput
                id={ids.modalInspUnitId}
                label={vt('Unidad')}
                required
                value={inspForm.unitEconomicNumber}
                onChange={(val) => setInspForm({ ...inspForm, unitEconomicNumber: val })}
              />
              <VortexInput
                id={ids.modalInspPosId}
                label="Posición"
                required
                value={inspForm.positionCode}
                onChange={(val) => setInspForm({ ...inspForm, positionCode: val })}
              />
              <VortexSelect
                id={ids.modalInspAxleTypeId}
                label="Eje"
                value={inspForm.axleType}
                onChange={(val) => setInspForm({ ...inspForm, axleType: val })}
                options={[
                  { value: 'DIRECCION', label: 'DIRECCION' },
                  { value: 'TRACCION', label: 'TRACCION' },
                  { value: 'ARRASTRE', label: 'ARRASTRE' },
                ]}
              />
            </div>

            <div className="p-3 bg-[var(--vtx-semanticWarnBg)] rounded-xl border border-[var(--vtx-semanticWarnBorder)] space-y-2">
              <span className="text-xs font-bold text-[var(--vtx-semanticWarnText)] block">
                Lecturas Profundímetro Digital (3 Puntos)
              </span>
              <div className="grid grid-cols-3 gap-3">
                <VortexInput
                  id={ids.modalInspOuterId}
                  label="Hombro Ext (mm)"
                  type="number"
                  step="0.1"
                  required
                  value={inspForm.outerShoulderDepthMm}
                  onChange={(val) => setInspForm({ ...inspForm, outerShoulderDepthMm: Number(val) })}
                />
                <VortexInput
                  id={ids.modalInspCenterId}
                  label="Centro (mm)"
                  type="number"
                  step="0.1"
                  required
                  value={inspForm.centerTreadDepthMm}
                  onChange={(val) => setInspForm({ ...inspForm, centerTreadDepthMm: Number(val) })}
                />
                <VortexInput
                  id={ids.modalInspInnerId}
                  label="Hombro Int (mm)"
                  type="number"
                  step="0.1"
                  required
                  value={inspForm.innerShoulderDepthMm}
                  onChange={(val) => setInspForm({ ...inspForm, innerShoulderDepthMm: Number(val) })}
                />
              </div>
            </div>

            <div className="grid grid-cols-2 gap-3">
              <VortexInput
                id={ids.modalInspPressureId}
                label="Presión TPMS (PSI)"
                type="number"
                step="1"
                required
                value={inspForm.tpmsMeasuredPressurePsi}
                onChange={(val) => setInspForm({ ...inspForm, tpmsMeasuredPressurePsi: Number(val) })}
              />
              <VortexInput
                id={ids.modalInspTempId}
                label="Temperatura (°C)"
                type="number"
                step="0.1"
                required
                value={inspForm.temperatureCelsius}
                onChange={(val) => setInspForm({ ...inspForm, temperatureCelsius: Number(val) })}
              />
            </div>

            <div className="grid grid-cols-2 gap-3">
              <VortexSelect
                id={ids.modalInspWearTypeId}
                label="Patrón de Desgaste"
                value={inspForm.irregularWearType}
                onChange={(val) => setInspForm({ ...inspForm, irregularWearType: val })}
                options={[
                  { value: 'NINGUNO', label: 'NINGUNO (Uniforme)' },
                  { value: 'DESGASTE_HOMBRO_INTERIOR', label: 'DESGASTE_HOMBRO_INTERIOR' },
                  { value: 'DESGASTE_HOMBRO_EXTERIOR', label: 'DESGASTE_HOMBRO_EXTERIOR' },
                  { value: 'ESCALONADO', label: 'ESCALONADO' },
                  { value: 'AHUECAMIENTO_CAMBER', label: 'AHUECAMIENTO_CAMBER' },
                ]}
              />
              <VortexSelect
                id={ids.modalInspActionId}
                label="Acción Sugerida"
                value={inspForm.actionTaken || 'CONTINUAR'}
                onChange={(val) => setInspForm({ ...inspForm, actionTaken: val })}
                options={[
                  { value: 'CONTINUAR', label: 'CONTINUAR' },
                  { value: 'PROGRAMAR_ROTACION', label: 'PROGRAMAR_ROTACION' },
                  { value: 'PROGRAMAR_DESMONTE', label: 'PROGRAMAR_DESMONTE' },
                  { value: 'CALIBRAR_PRESION', label: 'CALIBRAR_PRESION' },
                ]}
              />
            </div>

            <div className="grid grid-cols-2 gap-3">
              <VortexInput
                id={ids.modalInspTechId}
                label={vt('Inspector')}
                required
                value={inspForm.inspectorTechnicianName}
                onChange={(val) => setInspForm({ ...inspForm, inspectorTechnicianName: val })}
              />
              <VortexInput
                id={ids.modalInspOdoId}
                label={vt('Odómetro (km)')}
                type="number"
                required
                value={inspForm.odometerKm}
                onChange={(val) => setInspForm({ ...inspForm, odometerKm: Number(val) })}
              />
            </div>

            <div className="flex justify-end gap-3 pt-3">
              <VortexButton
                variant="secondary"
                onClick={() => setShowInspectionModal(false)}
              >
                
                {vt('Cancelar')}
              </VortexButton>
              <VortexButton
                variant="primary"
                type="submit"
              >
                Evaluar & Guardar
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}

      {showRotationModal && (
        <VortexModal
          isOpen={true}
          onClose={() => setShowRotationModal(false)}
          title={
            <>
              <RotateCw className="w-5 h-5 text-[var(--vtx-semanticWarnText)]" />
              Nueva Orden de Rotación
            </>
          }
          maxWidthClass="max-w-lg"
        >
          <form onSubmit={handleProcessRotation} className="space-y-3">
            <div className="grid grid-cols-2 gap-3">
              <VortexInput
                id={ids.modalRotUnitId}
                label={vt('Unidad')}
                required
                value={rotForm.unitEconomicNumber}
                onChange={(val) => setRotForm({ ...rotForm, unitEconomicNumber: val })}
              />
              <VortexInput
                id={ids.modalRotOdoId}
                label={vt('Odómetro (km)')}
                type="number"
                required
                value={rotForm.odometerKm}
                onChange={(val) => setRotForm({ ...rotForm, odometerKm: Number(val) })}
              />
            </div>

            <div className="grid grid-cols-2 gap-3">
              <VortexSelect
                id={ids.modalRotPatternId}
                label="Patrón de Rotación"
                value={rotForm.rotationPattern}
                onChange={(val) => setRotForm({ ...rotForm, rotationPattern: val })}
                options={[
                  { value: 'CRUZADA_X', label: 'CRUZADA_X (Tándem en X)' },
                  { value: 'LINEAL_MISMO_EJE', label: 'LINEAL_MISMO_EJE' },
                  { value: 'TRACCION_A_ARRASTRE', label: 'TRACCION_A_ARRASTRE' },
                ]}
              />
              <VortexInput
                id={ids.modalRotTorqueId}
                label="Torque de Apriete (lb-ft)"
                type="number"
                required
                value={rotForm.appliedTorqueFootPounds}
                onChange={(val) => setRotForm({ ...rotForm, appliedTorqueFootPounds: Number(val) })}
              />
            </div>

            <div className="grid grid-cols-2 gap-3">
              <VortexInput
                id={ids.modalRotTechId}
                label="Técnico Especialista"
                required
                value={rotForm.rotationTechnicianName}
                onChange={(val) => setRotForm({ ...rotForm, rotationTechnicianName: val })}
              />
              <VortexInput
                id={ids.modalRotWrenchId}
                label="Serie Torquímetro"
                value={rotForm.torqueWrenchSerial || ''}
                onChange={(val) => setRotForm({ ...rotForm, torqueWrenchSerial: val })}
              />
            </div>

            <div className="p-3 bg-[var(--vtx-bgElevated)] bg-[var(--vtx-bgSubtle)] rounded-xl space-y-2 border border-[var(--vtx-borderDefault)] border-[var(--vtx-borderStrong)]">
              <span className="text-xs font-bold text-[var(--vtx-textSecondary)] block">Movimiento de Rotación</span>
              <div className="grid grid-cols-3 gap-2">
                <VortexInput
                  id={ids.modalRotTireCode1}
                  label="Código Llanta"
                  value={rotForm.movements[0]?.tireCode || ''}
                  onChange={(val) => {
                    const m = [...rotForm.movements];
                    if (m[0]) m[0].tireCode = val;
                    setRotForm({ ...rotForm, movements: m });
                  }}
                />
                <VortexInput
                  id={ids.modalRotFromPos1}
                  label="De Posición"
                  value={rotForm.movements[0]?.fromPositionCode || ''}
                  onChange={(val) => {
                    const m = [...rotForm.movements];
                    if (m[0]) m[0].fromPositionCode = val;
                    setRotForm({ ...rotForm, movements: m });
                  }}
                />
                <VortexInput
                  id={ids.modalRotToPos1}
                  label="A Posición"
                  value={rotForm.movements[0]?.toPositionCode || ''}
                  onChange={(val) => {
                    const m = [...rotForm.movements];
                    if (m[0]) m[0].toPositionCode = val;
                    setRotForm({ ...rotForm, movements: m });
                  }}
                />
              </div>
            </div>

            <div className="flex justify-end gap-3 pt-3">
              <VortexButton
                variant="secondary"
                onClick={() => setShowRotationModal(false)}
              >
                
                {vt('Cancelar')}
              </VortexButton>
              <VortexButton
                variant="primary"
                type="submit"
              >
                Ejecutar Rotación
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}
    </>
  );
};
