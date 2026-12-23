import React from 'react';
import {
  VortexModal,
  VortexInput,
  VortexSelect,
  VortexCheckbox,
  VortexButton, useVortexI18n,
} from '../../components/vortex';
import {
  HighwaySegmentDto,
  RegisterMovementClassificationPayload,
  RegisterTrajectoryGeometryPayload,
  CreateRouteCheckpointPayload,
} from '../../types/modular-engine';

export interface RouteHighwaySecondaryModalsProps {
  showMovementModal: boolean;
  setShowMovementModal: (open: boolean) => void;
  movementForm: RegisterMovementClassificationPayload;
  setMovementForm: React.Dispatch<React.SetStateAction<RegisterMovementClassificationPayload>>;
  onSaveMovement: (e: React.FormEvent) => void;

  showTrajectoryModal: boolean;
  setShowTrajectoryModal: (open: boolean) => void;
  trajectoryForm: RegisterTrajectoryGeometryPayload;
  setTrajectoryForm: React.Dispatch<React.SetStateAction<RegisterTrajectoryGeometryPayload>>;
  onSaveTrajectory: (e: React.FormEvent) => void;

  showCheckpointModal: boolean;
  setShowCheckpointModal: (open: boolean) => void;
  checkpointForm: CreateRouteCheckpointPayload;
  setCheckpointForm: React.Dispatch<React.SetStateAction<CreateRouteCheckpointPayload>>;
  onSaveCheckpoint: (e: React.FormEvent) => void;

  segments: HighwaySegmentDto[];
}

export const RouteHighwaySecondaryModals: React.FC<RouteHighwaySecondaryModalsProps> = ({
  showMovementModal,
  setShowMovementModal,
  movementForm,
  setMovementForm,
  onSaveMovement,
  showTrajectoryModal,
  setShowTrajectoryModal,
  trajectoryForm,
  setTrajectoryForm,
  onSaveTrajectory,
  showCheckpointModal,
  setShowCheckpointModal,
  checkpointForm,
  setCheckpointForm,
  onSaveCheckpoint,
  segments,
}) => {
  const { t } = useVortexI18n();
  return (
    <>
      {showMovementModal && (
        <VortexModal
          isOpen={showMovementModal}
          onClose={() => setShowMovementModal(false)}
          title="Nueva Clasificación de Movimiento de Ruta"
        >
          <form onSubmit={onSaveMovement} className="space-y-4">
            <VortexInput
              label="Código de Clasificación *"
              type="text"
              required
              placeholder="ej. CAR-EXT-01"
              value={movementForm.classificationCode}
              onChange={(val) => setMovementForm({ ...movementForm, classificationCode: val })}
            />

            <VortexInput
              label="Descripción Operativa *"
              type="text"
              required
              placeholder="ej. Recorrido Cargado Directo Nacional"
              value={movementForm.description}
              onChange={(val) => setMovementForm({ ...movementForm, description: val })}
            />

            <div className="grid grid-cols-1 sm:grid-cols-3 gap-4">
              <VortexSelect
                label="Tipo de Movimiento *"
                value={movementForm.movementType}
                onChange={(val) => setMovementForm({ ...movementForm, movementType: val })}
                options={[
                  { value: 'CARGADO', label: 'CARGADO' },
                  { value: 'VACIO', label: 'VACIO' },
                  { value: 'POSICIONAMIENTO', label: 'POSICIONAMIENTO' },
                  { value: 'RETORNO', label: 'RETORNO' },
                  { value: 'TRANSITO_ADUANAL', label: 'TRANSITO_ADUANAL' },
                ]}
              />
              <VortexInput
                label="Factor Pago Operador *"
                type="number"
                step="0.05"
                required
                value={String(movementForm.driverPayRateMultiplier)}
                onChange={(val) => setMovementForm({ ...movementForm, driverPayRateMultiplier: Number(val) })}
              />
              <VortexInput
                label="Factor Diesel *"
                type="number"
                step="0.05"
                required
                value={String(movementForm.fuelAllowanceFactor)}
                onChange={(val) => setMovementForm({ ...movementForm, fuelAllowanceFactor: Number(val) })}
              />
            </div>

            <div className="p-3 bg-[var(--vtx-bgElevated)] rounded-lg border border-[var(--vtx-borderDefault)]">
              <VortexCheckbox
                label="Requiere Escolta de Seguridad Privada Autorizada"
                checked={movementForm.requiresAuthorizedSecurityEscort}
                onChange={(checked) => setMovementForm({ ...movementForm, requiresAuthorizedSecurityEscort: checked })}
              />
            </div>

            <div className="flex justify-end gap-2 pt-4 border-t border-[var(--vtx-borderDefault)]">
              <VortexButton variant="ghost" onClick={() => setShowMovementModal(false)}>
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton variant="primary" type="submit">
                Guardar Clasificación
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}

      {showTrajectoryModal && (
        <VortexModal
          isOpen={showTrajectoryModal}
          onClose={() => setShowTrajectoryModal(false)}
          title="Registrar Geometría Satelital de Trayectoria"
        >
          <form onSubmit={onSaveTrajectory} className="space-y-4">
            <VortexSelect
              label="Tramo Asociado *"
              value={String(trajectoryForm.segmentId)}
              onChange={(val) => setTrajectoryForm({ ...trajectoryForm, segmentId: Number(val) })}
              options={segments.map((seg) => ({
                value: String(seg.id),
                label: `${seg.segmentName} (${seg.segmentCode})`,
              }))}
            />

            <VortexInput
              label="Nombre de la Trayectoria *"
              type="text"
              required
              placeholder="ej. Corredor Directo Cuota Federal"
              value={trajectoryForm.trajectoryName}
              onChange={(val) => setTrajectoryForm({ ...trajectoryForm, trajectoryName: val })}
            />

            <div className="grid grid-cols-1 sm:grid-cols-2 gap-4">
              <VortexInput
                label="Origen Nombre *"
                type="text"
                required
                value={trajectoryForm.originName}
                onChange={(val) => setTrajectoryForm({ ...trajectoryForm, originName: val })}
              />
              <VortexInput
                label="Destino Nombre *"
                type="text"
                required
                value={trajectoryForm.destName}
                onChange={(val) => setTrajectoryForm({ ...trajectoryForm, destName: val })}
              />
            </div>

            <div className="grid grid-cols-1 sm:grid-cols-2 gap-4">
              <VortexInput
                label="Distancia (km) *"
                type="number"
                step="0.1"
                required
                value={String(trajectoryForm.distanceKm)}
                onChange={(val) => setTrajectoryForm({ ...trajectoryForm, distanceKm: Number(val) })}
              />
              <VortexInput
                label="Duración Estimada"
                type="text"
                placeholder="02:30"
                value={trajectoryForm.durationFormatted || ''}
                onChange={(val) => setTrajectoryForm({ ...trajectoryForm, durationFormatted: val })}
              />
            </div>

            <div className="flex justify-end gap-2 pt-4 border-t border-[var(--vtx-borderDefault)]">
              <VortexButton variant="ghost" onClick={() => setShowTrajectoryModal(false)}>
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton variant="primary" type="submit">
                Guardar Trayectoria
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}

      {showCheckpointModal && (
        <VortexModal
          isOpen={showCheckpointModal}
          onClose={() => setShowCheckpointModal(false)}
          title="Nuevo Punto de Control (Checkpoint) en Ruta"
        >
          <form onSubmit={onSaveCheckpoint} className="space-y-4">
            <VortexSelect
              label="Tramo Carretero Asociado *"
              value={String(checkpointForm.segmentId)}
              onChange={(val) => setCheckpointForm({ ...checkpointForm, segmentId: Number(val) })}
              options={segments.map((seg) => ({
                value: String(seg.id),
                label: `${seg.segmentName} (${seg.segmentCode})`,
              }))}
            />

            <VortexInput
              label="Nombre del Checkpoint *"
              type="text"
              required
              placeholder="ej. Parador Seguro Matehuala KM 170"
              value={checkpointForm.checkpointName}
              onChange={(val) => setCheckpointForm({ ...checkpointForm, checkpointName: val })}
            />

            <div className="grid grid-cols-1 sm:grid-cols-3 gap-4">
              <VortexInput
                label="Latitud *"
                type="number"
                step="0.0001"
                required
                value={String(checkpointForm.latitude)}
                onChange={(val) => setCheckpointForm({ ...checkpointForm, latitude: Number(val) })}
              />
              <VortexInput
                label="Longitud *"
                type="number"
                step="0.0001"
                required
                value={String(checkpointForm.longitude)}
                onChange={(val) => setCheckpointForm({ ...checkpointForm, longitude: Number(val) })}
              />
              <VortexInput
                label="Radio (m) *"
                type="number"
                step="50"
                required
                value={String(checkpointForm.radiusMeters)}
                onChange={(val) => setCheckpointForm({ ...checkpointForm, radiusMeters: Number(val) })}
              />
            </div>

            <div className="grid grid-cols-1 sm:grid-cols-2 gap-4">
              <VortexSelect
                label="Categoría Geocerca *"
                value={checkpointForm.geofenceCategory}
                onChange={(val) => setCheckpointForm({ ...checkpointForm, geofenceCategory: val })}
                options={[
                  { value: 'PARADOR_SEGURO', label: 'PARADOR_SEGURO' },
                  { value: 'CASETA_PEAJE', label: 'CASETA_PEAJE' },
                  { value: 'ZONA_ROJA', label: 'ZONA_ROJA' },
                  { value: 'ADUANA_FRONTERA', label: 'ADUANA_FRONTERA' },
                  { value: 'INSPECCION_SCT', label: 'INSPECCION_SCT' },
                ]}
              />
              <VortexInput
                label="Tiempo Máx Parada (min)"
                type="number"
                value={String(checkpointForm.maxDwellTimeMinutes)}
                onChange={(val) => setCheckpointForm({ ...checkpointForm, maxDwellTimeMinutes: Number(val) })}
              />
            </div>

            <div className="p-3 bg-[var(--vtx-bgElevated)] rounded-lg border border-[var(--vtx-borderDefault)]">
              <VortexCheckbox
                label="Punto de Reporte Obligatorio (Alerta en torre si el operador no reporta)"
                checked={checkpointForm.isMandatoryReport}
                onChange={(checked) => setCheckpointForm({ ...checkpointForm, isMandatoryReport: checked })}
              />
            </div>

            <div className="flex justify-end gap-2 pt-4 border-t border-[var(--vtx-borderDefault)]">
              <VortexButton variant="ghost" onClick={() => setShowCheckpointModal(false)}>
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton variant="primary" type="submit">
                Guardar Checkpoint
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}
    </>
  );
};
