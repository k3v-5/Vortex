import React from 'react';
import {
  VortexButton,
  VortexModal,
  VortexInput,
  VortexSelect,
  VortexTextarea,
  VortexCheckbox,
 useVortexI18n, } from '../../components/vortex';
import {
  CreateTripLogPayload,
  AddTripCheckpointPayload,
  AddTripObservationPayload,
  RecordRouteDeviationPayload,
} from '../../types/modular-engine';

interface OperationalTrackingCreateAndEventModalsProps {
  targetTripId: number | null;
  isCreateTripModalOpen: boolean;
  setIsCreateTripModalOpen: (open: boolean) => void;
  createTripForm: CreateTripLogPayload;
  setCreateTripForm: React.Dispatch<React.SetStateAction<CreateTripLogPayload>>;
  onCreateTrip: (e: React.FormEvent) => void;
  isCheckpointModalOpen: boolean;
  setIsCheckpointModalOpen: (open: boolean) => void;
  checkpointForm: AddTripCheckpointPayload;
  setCheckpointForm: React.Dispatch<React.SetStateAction<AddTripCheckpointPayload>>;
  onAddCheckpoint: (e: React.FormEvent) => void;
  isObservationModalOpen: boolean;
  setIsObservationModalOpen: (open: boolean) => void;
  observationForm: AddTripObservationPayload;
  setObservationForm: React.Dispatch<React.SetStateAction<AddTripObservationPayload>>;
  onAddObservation: (e: React.FormEvent) => void;
  isDeviationModalOpen: boolean;
  setIsDeviationModalOpen: (open: boolean) => void;
  deviationForm: RecordRouteDeviationPayload;
  setDeviationForm: React.Dispatch<React.SetStateAction<RecordRouteDeviationPayload>>;
  onRecordDeviation: (e: React.FormEvent) => void;
}

export const OperationalTrackingCreateAndEventModals: React.FC<OperationalTrackingCreateAndEventModalsProps> = ({
  targetTripId,
  isCreateTripModalOpen,
  setIsCreateTripModalOpen,
  createTripForm,
  setCreateTripForm,
  onCreateTrip,
  isCheckpointModalOpen,
  setIsCheckpointModalOpen,
  checkpointForm,
  setCheckpointForm,
  onAddCheckpoint,
  isObservationModalOpen,
  setIsObservationModalOpen,
  observationForm,
  setObservationForm,
  onAddObservation,
  isDeviationModalOpen,
  setIsDeviationModalOpen,
  deviationForm,
  setDeviationForm,
  onRecordDeviation,
}) => {
  const { t } = useVortexI18n();
  return (
    <>
      <VortexModal
        isOpen={isCreateTripModalOpen}
        onClose={() => setIsCreateTripModalOpen(false)}
        title={t('Crear Nueva Bitácora de Viaje Operativo')}
      >
        <form onSubmit={onCreateTrip} className="space-y-4">
          <div className="grid grid-cols-1 md:grid-cols-2 gap-4">
            <VortexInput
              label="Orden de Asignación ID *"
              type="number"
              required
              value={String(createTripForm.assignmentOrderId)}
              onChange={(val) => setCreateTripForm({ ...createTripForm, assignmentOrderId: parseInt(val) || 0 })}
            />
            <VortexInput
              label="N° Económico Unidad *"
              required
              value={createTripForm.unitEconomicNumber}
              onChange={(val) => setCreateTripForm({ ...createTripForm, unitEconomicNumber: val })}
            />
          </div>

          <div className="grid grid-cols-1 md:grid-cols-3 gap-4">
            <VortexInput
              label="Placas Remolque 1"
              value={createTripForm.trailer1Plate || ''}
              onChange={(val) => setCreateTripForm({ ...createTripForm, trailer1Plate: val })}
            />
            <VortexInput
              label="Placas Remolque 2"
              value={createTripForm.trailer2Plate || ''}
              onChange={(val) => setCreateTripForm({ ...createTripForm, trailer2Plate: val })}
            />
            <VortexInput
              label="Placas Dolly"
              value={createTripForm.dollyPlate || ''}
              onChange={(val) => setCreateTripForm({ ...createTripForm, dollyPlate: val })}
            />
          </div>

          <div className="grid grid-cols-1 md:grid-cols-2 gap-4">
            <VortexInput
              label="Nombre del Operador *"
              required
              value={createTripForm.operatorName}
              onChange={(val) => setCreateTripForm({ ...createTripForm, operatorName: val })}
            />
            <VortexInput
              label="Nombre de la Ruta *"
              required
              value={createTripForm.routeName}
              onChange={(val) => setCreateTripForm({ ...createTripForm, routeName: val })}
            />
          </div>

          <div className="grid grid-cols-1 md:grid-cols-2 gap-4">
            <VortexInput
              label="Origen *"
              required
              value={createTripForm.originName}
              onChange={(val) => setCreateTripForm({ ...createTripForm, originName: val })}
            />
            <VortexInput
              label="Destino *"
              required
              value={createTripForm.destinationName}
              onChange={(val) => setCreateTripForm({ ...createTripForm, destinationName: val })}
            />
          </div>

          <div className="grid grid-cols-1 md:grid-cols-2 gap-4">
            <VortexInput
              label="Odómetro Inicial (km) *"
              type="number"
              required
              value={String(createTripForm.initialOdometerKm)}
              onChange={(val) => setCreateTripForm({ ...createTripForm, initialOdometerKm: parseInt(val) || 0 })}
            />
            <div className="flex flex-col justify-center">
              <VortexCheckbox
                label="Unidad Refrigerada (Thermos)"
                checked={createTripForm.isRefrigerated}
                onChange={(checked) => setCreateTripForm({ ...createTripForm, isRefrigerated: checked })}
              />
            </div>
          </div>

          {createTripForm.isRefrigerated && (
            <VortexInput
              label="Setpoint de Temperatura (°C) *"
              type="number"
              step="0.5"
              value={String(createTripForm.reeferSetpointCelsius ?? -18)}
              onChange={(val) => setCreateTripForm({ ...createTripForm, reeferSetpointCelsius: parseFloat(val) || 0 })}
            />
          )}

          <VortexTextarea
            label="Observaciones / Comentarios de Apertura"
            rows={2}
            value={createTripForm.comments || ''}
            onChange={(val) => setCreateTripForm({ ...createTripForm, comments: val })}
          />

          <div className="flex justify-end gap-3 pt-3 border-t border-[var(--vtx-borderStrong)]">
            <VortexButton variant="ghost" onClick={() => setIsCreateTripModalOpen(false)}>
              
              {t('Cancelar')}
            </VortexButton>
            <VortexButton variant="primary" type="submit">
              Guardar Bitácora
            </VortexButton>
          </div>
        </form>
      </VortexModal>

      <VortexModal
        isOpen={isCheckpointModalOpen}
        onClose={() => setIsCheckpointModalOpen(false)}
        title={`Registrar Escala / Checkpoint — Viaje #${targetTripId}`}
      >
        <form onSubmit={onAddCheckpoint} className="space-y-4">
          <div className="grid grid-cols-1 md:grid-cols-2 gap-4">
            <VortexInput
              label="Nombre de la Ubicación *"
              required
              value={checkpointForm.locationName}
              onChange={(val) => setCheckpointForm({ ...checkpointForm, locationName: val })}
            />
            <VortexSelect
              label="Tipo de Checkpoint"
              value={checkpointForm.checkpointType}
              onChange={(val) => setCheckpointForm({ ...checkpointForm, checkpointType: val })}
              options={[
                { value: 'CASETA', label: 'Caseta de Peaje' },
                { value: 'DESCANSO', label: 'Parador / Descanso' },
                { value: 'REVISION', label: 'Punto de Revisión / Fitosanitario' },
                { value: 'COMBUSTIBLE', label: 'Carga de Combustible' },
                { value: 'DESTINO', label: 'Llegada a Destino / Cliente' },
              ]}
            />
          </div>

          <div className="grid grid-cols-1 md:grid-cols-2 gap-4">
            <VortexInput
              label="Odómetro al Paso (km)"
              type="number"
              value={String(checkpointForm.odometerAtCheckpointKm ?? 0)}
              onChange={(val) => setCheckpointForm({ ...checkpointForm, odometerAtCheckpointKm: parseInt(val) || 0 })}
            />
            <VortexInput
              label="Temperatura de Cabina / Caja (°C)"
              type="number"
              step="0.5"
              placeholder={t('Opcional')}
              value={
                checkpointForm.temperatureAtCheckpointCelsius !== undefined
                  ? String(checkpointForm.temperatureAtCheckpointCelsius)
                  : ''
              }
              onChange={(val) =>
                setCheckpointForm({ ...checkpointForm, temperatureAtCheckpointCelsius: val ? parseFloat(val) : undefined })
              }
            />
          </div>

          <VortexTextarea
            label="Notas y Observaciones del Paso"
            rows={2}
            value={checkpointForm.notes || ''}
            onChange={(val) => setCheckpointForm({ ...checkpointForm, notes: val })}
          />

          <div className="flex justify-end gap-3 pt-3 border-t border-[var(--vtx-borderStrong)]">
            <VortexButton variant="ghost" onClick={() => setIsCheckpointModalOpen(false)}>
              
              {t('Cancelar')}
            </VortexButton>
            <VortexButton variant="primary" type="submit">
              Confirmar Escala
            </VortexButton>
          </div>
        </form>
      </VortexModal>

      <VortexModal
        isOpen={isObservationModalOpen}
        onClose={() => setIsObservationModalOpen(false)}
        title={`Registrar Observación de Seguimiento — Viaje #${targetTripId}`}
      >
        <form onSubmit={onAddObservation} className="space-y-4">
          <div className="grid grid-cols-1 md:grid-cols-2 gap-4">
            <VortexSelect
              label="Tipo de Novedad"
              value={observationForm.observationType}
              onChange={(val) => setObservationForm({ ...observationForm, observationType: val })}
              options={[
                { value: 'TRAFICO', label: 'Tráfico Lento / Obra Vial' },
                { value: 'CLIMA', label: 'Clima Adverso / Lluvia / Niebla' },
                { value: 'MECANICO', label: 'Aviso Mecánico Menor' },
                { value: 'DOCUMENTACION', label: 'Revisión de Documentación' },
                { value: 'SEGURIDAD', label: 'Alerta de Seguridad / Retén' },
                { value: 'OTRO', label: 'Otro Comentario Operativo' },
              ]}
            />
            <VortexSelect
              label="Nivel de Urgencia"
              value={observationForm.urgencyLevel}
              onChange={(val) => setObservationForm({ ...observationForm, urgencyLevel: val })}
              options={[
                { value: 'BAJA', label: 'Baja' },
                { value: 'MEDIA', label: 'Media' },
                { value: 'ALTA', label: 'Alta' },
                { value: 'CRITICA', label: 'Crítica' },
              ]}
            />
          </div>

          <VortexTextarea
            label="Descripción Detallada *"
            required
            rows={3}
            value={observationForm.observationText}
            onChange={(val) => setObservationForm({ ...observationForm, observationText: val })}
          />

          <div className="flex justify-end gap-3 pt-3 border-t border-[var(--vtx-borderStrong)]">
            <VortexButton variant="ghost" onClick={() => setIsObservationModalOpen(false)}>
              
              {t('Cancelar')}
            </VortexButton>
            <VortexButton variant="primary" type="submit">
              Guardar Observación
            </VortexButton>
          </div>
        </form>
      </VortexModal>

      <VortexModal
        isOpen={isDeviationModalOpen}
        onClose={() => setIsDeviationModalOpen(false)}
        title={`Reportar Desvío de Trayectoria — Viaje #${targetTripId}`}
      >
        <form onSubmit={onRecordDeviation} className="space-y-4">
          <VortexInput
            label="Motivo del Desvío de Ruta *"
            required
            value={deviationForm.reason}
            onChange={(val) => setDeviationForm({ ...deviationForm, reason: val })}
          />

          <div className="grid grid-cols-1 md:grid-cols-3 gap-4">
            <VortexInput
              label="Desvío Estimado (km)"
              type="number"
              step="0.5"
              value={String(deviationForm.deviationKm)}
              onChange={(val) => setDeviationForm({ ...deviationForm, deviationKm: parseFloat(val) || 0 })}
            />
            <VortexInput
              label={t('Latitud GPS')}
              type="number"
              step="0.0001"
              value={String(deviationForm.latitude)}
              onChange={(val) => setDeviationForm({ ...deviationForm, latitude: parseFloat(val) || 0 })}
            />
            <VortexInput
              label={t('Longitud GPS')}
              type="number"
              step="0.0001"
              value={String(deviationForm.longitude)}
              onChange={(val) => setDeviationForm({ ...deviationForm, longitude: parseFloat(val) || 0 })}
            />
          </div>

          <VortexCheckbox
            label="Desvío Previamente Autorizado por Jefatura de Tráfico"
            checked={deviationForm.isAuthorized}
            onChange={(checked) => setDeviationForm({ ...deviationForm, isAuthorized: checked })}
          />

          <div className="flex justify-end gap-3 pt-3 border-t border-[var(--vtx-borderStrong)]">
            <VortexButton variant="ghost" onClick={() => setIsDeviationModalOpen(false)}>
              
              {t('Cancelar')}
            </VortexButton>
            <VortexButton variant="primary" type="submit">
              Asentar Desvío
            </VortexButton>
          </div>
        </form>
      </VortexModal>
    </>
  );
};
