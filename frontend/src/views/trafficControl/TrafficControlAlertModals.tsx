import React from 'react';
import {
  VortexModal,
  VortexInput,
  VortexSelect,
  VortexTextarea,
  VortexButton,
 useVortexI18n, } from '../../components/vortex';
import {
  TripOperationalAlertDto,
  TriggerTripAlertRequest,
  ResolveTrafficAlertRequest,
} from '../../types/modular-engine';

export interface TrafficControlAlertModalsProps {
  showAlertModal: boolean;
  onCloseAlertModal: () => void;
  alertForm: TriggerTripAlertRequest;
  setAlertForm: React.Dispatch<React.SetStateAction<TriggerTripAlertRequest>>;
  onSubmitAlert: (e: React.FormEvent) => void;

  showResolveModal: boolean;
  onCloseResolveModal: () => void;
  resolveForm: ResolveTrafficAlertRequest;
  setResolveForm: React.Dispatch<React.SetStateAction<ResolveTrafficAlertRequest>>;
  onSubmitResolve: (e: React.FormEvent) => void;
  selectedAlert: TripOperationalAlertDto | null;
}

export const TrafficControlAlertModals: React.FC<TrafficControlAlertModalsProps> = ({
  showAlertModal,
  onCloseAlertModal,
  alertForm,
  setAlertForm,
  onSubmitAlert,
  showResolveModal,
  onCloseResolveModal,
  resolveForm,
  setResolveForm,
  onSubmitResolve,
  selectedAlert,
}) => {
  const { t } = useVortexI18n();
  return (
    <>
      {showAlertModal && (
        <VortexModal
          isOpen={showAlertModal}
          onClose={onCloseAlertModal}
          title={t('Detonar Alerta Operativa Manual')}
        >
          <form onSubmit={onSubmitAlert} className="space-y-4">
            <div className="grid grid-cols-2 gap-4">
              <VortexInput
                label="Código de Alerta"
                value={alertForm.alertCode}
                onChange={(val) => setAlertForm((prev) => ({ ...prev, alertCode: val }))}
                placeholder="ALT-OP-001"
                required
              />
              <VortexInput
                label="Unidad / Tractor"
                value={alertForm.unitCode}
                onChange={(val) => setAlertForm((prev) => ({ ...prev, unitCode: val }))}
                placeholder="T-100"
                required
              />
            </div>

            <div className="grid grid-cols-2 gap-4">
              <VortexSelect
                label={t('Categoría')}
                value={alertForm.alertCategory}
                onChange={(val) => setAlertForm((prev) => ({ ...prev, alertCategory: val }))}
                options={[
                  { value: 'BOTON_PANICO', label: 'BOTON_PANICO' },
                  { value: 'DESVIO_RUTA', label: 'DESVIO_RUTA' },
                  { value: 'PARADA_NO_AUTORIZADA', label: 'PARADA_NO_AUTORIZADA' },
                  { value: 'PERDIDA_SENAL_GPS', label: 'PERDIDA_SENAL_GPS' },
                  { value: 'EXCESO_VELOCIDAD', label: 'EXCESO_VELOCIDAD' },
                  { value: 'APERTURA_PUERTAS_INDEBIDA', label: 'APERTURA_PUERTAS_INDEBIDA' },
                  { value: 'DEMORA_CRITICA', label: 'DEMORA_CRITICA' },
                ]}
              />
              <VortexSelect
                label={t('Severidad')}
                value={alertForm.alertSeverity}
                onChange={(val) => setAlertForm((prev) => ({ ...prev, alertSeverity: val }))}
                options={[
                  { value: 'CRITICA', label: 'CRITICA' },
                  { value: 'ALTA', label: 'ALTA' },
                  { value: 'MEDIA', label: 'MEDIA' },
                  { value: 'BAJA', label: 'BAJA' },
                ]}
              />
            </div>

            <VortexInput
              label="Ubicación del Suceso"
              value={alertForm.location}
              onChange={(val) => setAlertForm((prev) => ({ ...prev, location: val }))}
              placeholder={t('Carretera Federal 57 Km 85')}
              required
            />

            <VortexTextarea
              label="Descripción del Evento"
              value={alertForm.description}
              onChange={(val) => setAlertForm((prev) => ({ ...prev, description: val }))}
              placeholder={t('Detalle circunstancial de la incidencia...')}
              required
            />

            <div className="flex justify-end gap-2 pt-2">
              <VortexButton variant="ghost" type="button" onClick={onCloseAlertModal}>
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton variant="primary" type="submit">
                Detonar Alerta
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}

      {showResolveModal && (
        <VortexModal
          isOpen={showResolveModal}
          onClose={onCloseResolveModal}
          title={`Resolver Incidencia: ${selectedAlert?.alertCode}`}
        >
          <form onSubmit={onSubmitResolve} className="space-y-4">
            <VortexInput
              label="Resuelto Por"
              value={resolveForm.resolvedBy}
              onChange={(val) => setResolveForm((prev) => ({ ...prev, resolvedBy: val }))}
              required
            />

            <VortexTextarea
              label="Acciones Correctivas y Notas de Cierre"
              value={resolveForm.resolutionNotes}
              onChange={(val) => setResolveForm((prev) => ({ ...prev, resolutionNotes: val }))}
              placeholder={t('Explicación detallada de la verificación telefónica, escolta o justificación operativa...')}
              required
            />

            <div className="flex justify-end gap-2 pt-2">
              <VortexButton variant="ghost" type="button" onClick={onCloseResolveModal}>
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton variant="primary" type="submit">
                Concluir y Cerrar Alerta
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}
    </>
  );
};
