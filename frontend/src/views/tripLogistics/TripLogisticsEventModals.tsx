import React from 'react';
import {
  CreateTripTrackingRecordRequest,
  CreateCargoLashingAssignmentRequest,
} from '../../types/modular-engine';
import {
  VortexModal,
  VortexButton,
  VortexInput,
  VortexSelect,
  VortexTextarea,
 useVortexI18n, } from '../../components/vortex';

export interface TripLogisticsEventModalsProps {
  isTrackingModalOpen: boolean;
  onCloseTracking: () => void;
  trackingForm: CreateTripTrackingRecordRequest;
  setTrackingForm: React.Dispatch<React.SetStateAction<CreateTripTrackingRecordRequest>>;
  onSubmitTracking: (e: React.FormEvent) => void;

  isLashingModalOpen: boolean;
  onCloseLashing: () => void;
  lashingForm: CreateCargoLashingAssignmentRequest;
  setLashingForm: React.Dispatch<React.SetStateAction<CreateCargoLashingAssignmentRequest>>;
  onSubmitLashing: (e: React.FormEvent) => void;
}

export const TripLogisticsEventModals: React.FC<TripLogisticsEventModalsProps> = ({
  isTrackingModalOpen,
  onCloseTracking,
  trackingForm,
  setTrackingForm,
  onSubmitTracking,
  isLashingModalOpen,
  onCloseLashing,
  lashingForm,
  setLashingForm,
  onSubmitLashing,
}) => {
  const { t } = useVortexI18n();
  return (
    <>
      <VortexModal
        isOpen={isTrackingModalOpen}
        onClose={onCloseTracking}
        title="Registrar Punto de Control & Odómetro en Ruta"
      >
        <form onSubmit={onSubmitTracking} className="space-y-4">
          <VortexInput
            label="Folio Bitácora Asociada"
            required
            value={trackingForm.folioBitacora}
            onChange={(val) => setTrackingForm({ ...trackingForm, folioBitacora: val })}
            placeholder={t('Ej. BIT-10452')}
          />

          <div className="grid grid-cols-2 gap-3">
            <VortexInput
              label="Ubicación Actual"
              required
              value={trackingForm.currentLocation}
              onChange={(val) => setTrackingForm({ ...trackingForm, currentLocation: val })}
              placeholder="Km 142 Autopista México-Qro"
            />
            <VortexInput
              label="Odómetro Capturado (KM)"
              type="number"
              min={0}
              value={trackingForm.odometerKm}
              onChange={(val) =>
                setTrackingForm({ ...trackingForm, odometerKm: parseFloat(val) || 0 })
              }
            />
          </div>

          <div className="grid grid-cols-2 gap-3">
            <VortexSelect
              label="Estatus Operativo"
              value={trackingForm.status}
              onChange={(val) => setTrackingForm({ ...trackingForm, status: val })}
              options={[
                { value: 'EN_TRANSITO', label: 'EN_TRANSITO' },
                { value: 'CARGANDO', label: 'CARGANDO' },
                { value: 'DESCARGANDO', label: 'DESCARGANDO' },
                { value: 'EN_RAMPA', label: 'EN_RAMPA' },
                { value: 'PERNOCTA', label: 'PERNOCTA' },
                { value: 'FIN_RUTA', label: 'FIN_RUTA' },
                { value: 'DETENIDO', label: 'DETENIDO' },
              ]}
            />
            <VortexInput
              label="Demora en Minutos"
              type="number"
              min={0}
              value={trackingForm.delayMinutes}
              onChange={(val) =>
                setTrackingForm({ ...trackingForm, delayMinutes: parseInt(val) || 0 })
              }
            />
          </div>

          <VortexTextarea
            label="Observaciones de Tráfico"
            rows={2}
            value={trackingForm.observations}
            onChange={(val) => setTrackingForm({ ...trackingForm, observations: val })}
            placeholder="Reporte de tráfico, retén o clima..."
          />

          <div className="flex justify-end gap-2 pt-4 border-t border-[var(--vtx-borderDefault)]">
            <VortexButton type="button" variant="secondary" onClick={onCloseTracking}>
              
              {t('Cancelar')}
            </VortexButton>
            <VortexButton variant="primary" type="submit">
              Registrar Evento
            </VortexButton>
          </div>
        </form>
      </VortexModal>

      <VortexModal
        isOpen={isLashingModalOpen}
        onClose={onCloseLashing}
        title={t('Asignación de Cuadrilla de Amarre y Trincado')}
      >
        <form onSubmit={onSubmitLashing} className="space-y-4">
          <VortexInput
            label="Nombre del Amarrador"
            required
            value={lashingForm.workerName}
            onChange={(val) => setLashingForm({ ...lashingForm, workerName: val })}
            placeholder="Ej. Roberto Sánchez"
          />

          <div className="grid grid-cols-2 gap-3">
            <VortexSelect
              label="Turno de Maniobra"
              value={lashingForm.shiftType}
              onChange={(val) => setLashingForm({ ...lashingForm, shiftType: val })}
              options={[
                { value: 'DIURNO', label: 'DIURNO' },
                { value: 'NOCTURNO', label: 'NOCTURNO' },
                { value: 'MIXTO', label: 'MIXTO' },
              ]}
            />
            <VortexInput
              label="Costo Mano Obra ($)"
              type="number"
              min={0}
              value={lashingForm.laborCost}
              onChange={(val) =>
                setLashingForm({ ...lashingForm, laborCost: parseFloat(val) || 0 })
              }
            />
          </div>

          <div className="flex justify-end gap-2 pt-4 border-t border-[var(--vtx-borderDefault)]">
            <VortexButton type="button" variant="secondary" onClick={onCloseLashing}>
              
              {t('Cancelar')}
            </VortexButton>
            <VortexButton variant="primary" type="submit">
              Guardar Amarre
            </VortexButton>
          </div>
        </form>
      </VortexModal>
    </>
  );
};
