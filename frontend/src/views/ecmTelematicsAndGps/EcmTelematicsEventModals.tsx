import {
  VortexModal,
  VortexButton,
  VortexInput,
  VortexSelect,
  VortexTextarea,
 useVortexI18n, } from '../../components/vortex';
import {
  EcmCriticalEngineEventDto,
  LogCriticalEngineEventRequest,
  ResolveCriticalEventRequest,
} from '../../types/modular-engine';

interface EcmTelematicsEventModalsProps {
  showEventModal: boolean;
  onCloseEventModal: () => void;
  eventForm: LogCriticalEngineEventRequest;
  setEventForm: (f: LogCriticalEngineEventRequest) => void;
  onSubmitEvent: () => Promise<void>;

  showResolveEventModal: boolean;
  onCloseResolveEventModal: () => void;
  selectedEvent: EcmCriticalEngineEventDto | null;
  resolveEventForm: ResolveCriticalEventRequest;
  setResolveEventForm: (f: ResolveCriticalEventRequest) => void;
  onSubmitResolveEvent: () => Promise<void>;
}

export function EcmTelematicsEventModals({
  showEventModal,
  onCloseEventModal,
  eventForm,
  setEventForm,
  onSubmitEvent,
  showResolveEventModal,
  onCloseResolveEventModal,
  selectedEvent,
  resolveEventForm,
  setResolveEventForm,
  onSubmitResolveEvent,
}: EcmTelematicsEventModalsProps) {
  const { t } = useVortexI18n();
  return (
    <>
      {showEventModal && (
        <VortexModal
          isOpen={true}
          onClose={onCloseEventModal}
          title="Registrar Evento Crítico Telemático"
          maxWidthClass="max-w-md"
        >
          <div className="grid grid-cols-2 gap-3 text-sm">
            <VortexInput
              label="Unidad (ID)"
              type="number"
              value={eventForm.unitId}
              onChange={(val) => setEventForm({ ...eventForm, unitId: Number(val) })}
            />

            <VortexInput
              label="Operador (ID)"
              type="number"
              value={eventForm.driverId}
              onChange={(val) => setEventForm({ ...eventForm, driverId: Number(val) })}
            />

            <div className="col-span-2">
              <VortexSelect
                label="Tipo de Evento"
                value={eventForm.eventType}
                onChange={(val) => setEventForm({ ...eventForm, eventType: val })}
                options={[
                  { value: 'HardBraking', label: 'Frenada Brusca (Hard Braking)' },
                  { value: 'ExcessiveSpeed', label: 'Exceso de Velocidad' },
                  { value: 'HighRpm', label: 'Sobre-revolución de Motor (High RPM)' },
                  { value: 'HighCoolantTemperature', label: 'Alta Temperatura de Refrigerante' },
                  { value: 'LowOilPressure', label: 'Baja Presión de Aceite' },
                  { value: 'PanicButton', label: 'Botón de Pánico Activado' },
                  { value: 'LongIdlingWithoutMovement', label: 'Ralentí Prolongado sin Movimiento' },
                ]}
              />
            </div>

            <VortexInput
              label="Valor Registrado"
              type="number"
              step="0.1"
              value={eventForm.metricValue}
              onChange={(val) => setEventForm({ ...eventForm, metricValue: Number(val) })}
            />

            <VortexInput
              label="Límite Umbral"
              type="number"
              step="0.1"
              value={eventForm.thresholdLimit}
              onChange={(val) => setEventForm({ ...eventForm, thresholdLimit: Number(val) })}
            />

            <div className="col-span-2">
              <VortexInput
                label="Referencia Geográfica"
                value={eventForm.geographicReference}
                onChange={(val) => setEventForm({ ...eventForm, geographicReference: val })}
              />
            </div>
          </div>

          <div className="flex justify-end gap-3 pt-4 border-t border-[var(--vtx-borderStrong)] mt-4">
            <VortexButton
              variant="secondary"
              onClick={onCloseEventModal}
            >
              
              {t('Cancelar')}
            </VortexButton>
            <VortexButton
              variant="primary"
              onClick={onSubmitEvent}
            >
              Guardar Evento
            </VortexButton>
          </div>
        </VortexModal>
      )}

      {showResolveEventModal && selectedEvent && (
        <VortexModal
          isOpen={true}
          onClose={onCloseResolveEventModal}
          title="Resolver Evento Crítico de Motor"
          maxWidthClass="max-w-md"
        >
          <p className="text-xs text-[var(--vtx-textMuted)] mb-4">
            {selectedEvent.eventType} ({selectedEvent.metricValue} {selectedEvent.metricUnit}) en {selectedEvent.unitEconomicNumber}
          </p>

          <VortexTextarea
            label="Comentarios de Aclaración / Acción"
            value={resolveEventForm.resolutionComments}
            onChange={(val) => setResolveEventForm({ ...resolveEventForm, resolutionComments: val })}
            rows={4}
            placeholder={t('Indique acciones tomadas con el operador o reparación en taller...')}
          />

          <div className="flex justify-end gap-3 pt-4 border-t border-[var(--vtx-borderStrong)] mt-4">
            <VortexButton
              variant="secondary"
              onClick={onCloseResolveEventModal}
            >
              
              {t('Cancelar')}
            </VortexButton>
            <VortexButton
              variant="success"
              onClick={onSubmitResolveEvent}
            >
              Marcar como Resuelto
            </VortexButton>
          </div>
        </VortexModal>
      )}
    </>
  );
}
