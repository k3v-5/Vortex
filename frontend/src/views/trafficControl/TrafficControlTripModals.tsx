import React from 'react';
import {
  VortexModal,
  VortexInput,
  VortexSelect,
  VortexCheckbox,
  VortexTextarea,
  VortexButton,
 useVortexI18n, } from '../../components/vortex';
import {
  MasterTrafficMonitoringItemDto,
  UpdateTrafficMonitoringStatusRequest,
  RecordTripTrackingLogRequest,
  TripReShipmentConfigurationDto,
  CreateTripReShipmentRequest,
  CompleteTripReShipmentRequest,
} from '../../types/modular-engine';

interface TrafficControlTripModalsProps {
  showStatusModal: boolean;
  onCloseStatusModal: () => void;
  statusForm: UpdateTrafficMonitoringStatusRequest;
  setStatusForm: React.Dispatch<React.SetStateAction<UpdateTrafficMonitoringStatusRequest>>;
  onSubmitStatus: (e: React.FormEvent) => void;
  selectedMonitoringItem: MasterTrafficMonitoringItemDto | null;

  showLogModal: boolean;
  onCloseLogModal: () => void;
  logForm: RecordTripTrackingLogRequest;
  setLogForm: React.Dispatch<React.SetStateAction<RecordTripTrackingLogRequest>>;
  onSubmitLog: (e: React.FormEvent) => void;

  showReShipmentModal: boolean;
  onCloseReShipmentModal: () => void;
  reShipmentForm: CreateTripReShipmentRequest;
  setReShipmentForm: React.Dispatch<React.SetStateAction<CreateTripReShipmentRequest>>;
  onSubmitReShipment: (e: React.FormEvent) => void;

  showCompleteModal: boolean;
  onCloseCompleteModal: () => void;
  completeForm: CompleteTripReShipmentRequest;
  setCompleteForm: React.Dispatch<React.SetStateAction<CompleteTripReShipmentRequest>>;
  onSubmitComplete: (e: React.FormEvent) => void;
  selectedReShipment: TripReShipmentConfigurationDto | null;
}

export const TrafficControlTripModals: React.FC<TrafficControlTripModalsProps> = ({
  showStatusModal,
  onCloseStatusModal,
  statusForm,
  setStatusForm,
  onSubmitStatus,
  selectedMonitoringItem,
  showLogModal,
  onCloseLogModal,
  logForm,
  setLogForm,
  onSubmitLog,
  showReShipmentModal,
  onCloseReShipmentModal,
  reShipmentForm,
  setReShipmentForm,
  onSubmitReShipment,
  showCompleteModal,
  onCloseCompleteModal,
  completeForm,
  setCompleteForm,
  onSubmitComplete,
  selectedReShipment,
}) => {
  const { t } = useVortexI18n();
  return (
    <>
      {showStatusModal && (
        <VortexModal
          isOpen={showStatusModal}
          onClose={onCloseStatusModal}
          title={`Actualizar Estatus de Monitoreo: ${selectedMonitoringItem?.tripFolio}`}
        >
          <form onSubmit={onSubmitStatus} className="space-y-4">
            <VortexSelect
              label="Estatus Operativo"
              value={statusForm.currentStatus}
              onChange={(val) => setStatusForm((prev) => ({ ...prev, currentStatus: val }))}
              options={[
                { value: 'EN_CARGA', label: 'EN_CARGA' },
                { value: 'EN_RUTA', label: 'EN_RUTA' },
                { value: 'EN_CHECKPOINT', label: 'EN_CHECKPOINT' },
                { value: 'DETENIDO_REVISION', label: 'DETENIDO_REVISION' },
                { value: 'EN_RAMPA_DESCARGA', label: 'EN_RAMPA_DESCARGA' },
                { value: 'ENTREGADO', label: 'ENTREGADO' },
                { value: 'ALERTA_ACTIVA', label: 'ALERTA_ACTIVA' },
              ]}
            />

            <div className="grid grid-cols-2 gap-4">
              <VortexInput
                label="Minutos de Retraso"
                type="number"
                min={0}
                value={statusForm.delayMinutes.toString()}
                onChange={(val) =>
                  setStatusForm((prev) => ({ ...prev, delayMinutes: parseInt(val, 10) || 0 }))
                }
              />
              <VortexInput
                label="Porcentaje de Avance (%)"
                type="number"
                min={0}
                max={100}
                value={statusForm.progressPercent.toString()}
                onChange={(val) =>
                  setStatusForm((prev) => ({ ...prev, progressPercent: parseFloat(val) || 0 }))
                }
              />
            </div>

            <VortexInput
              label="Última Ubicación Reportada"
              value={statusForm.lastReportLocation}
              onChange={(val) => setStatusForm((prev) => ({ ...prev, lastReportLocation: val }))}
              placeholder={t('Ej. Autopista 57D Km 120 Caseta Palmillas')}
              required
            />

            <div className="p-3 bg-[var(--vtx-semanticCritBg)] border border-[var(--vtx-semanticCritBorder)] rounded-md">
              <VortexCheckbox
                checked={statusForm.isPanicTriggered}
                onChange={(checked) =>
                  setStatusForm((prev) => ({ ...prev, isPanicTriggered: checked }))
                }
                label="Detonar Protocolo de Botón de Pánico / Emergencia"
              />
            </div>

            <div className="flex justify-end gap-2 pt-2">
              <VortexButton variant="ghost" type="button" onClick={onCloseStatusModal}>
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton variant="primary" type="submit">
                Guardar Actualización
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}

      {showLogModal && (
        <VortexModal
          isOpen={showLogModal}
          onClose={onCloseLogModal}
          title="Registrar Evento de Bitácora y Checkpoint"
        >
          <form onSubmit={onSubmitLog} className="space-y-4">
            <div className="grid grid-cols-2 gap-4">
              <VortexInput
                label={t('Folio de Viaje')}
                value={logForm.tripFolio}
                onChange={(val) => setLogForm((prev) => ({ ...prev, tripFolio: val }))}
                placeholder="VIAJE-2026-XXXX"
                required
              />
              <VortexInput
                label="Código de Tractor"
                value={logForm.unitCode}
                onChange={(val) => setLogForm((prev) => ({ ...prev, unitCode: val }))}
                placeholder="T-100"
                required
              />
            </div>

            <div className="grid grid-cols-2 gap-4">
              <VortexInput
                label={t('Operador')}
                value={logForm.operatorName}
                onChange={(val) => setLogForm((prev) => ({ ...prev, operatorName: val }))}
                placeholder="Nombre del operador"
                required
              />
              <VortexSelect
                label="Tipo de Evento"
                value={logForm.eventType}
                onChange={(val) => setLogForm((prev) => ({ ...prev, eventType: val }))}
                options={[
                  { value: 'SALIDA_ORIGEN', label: 'SALIDA_ORIGEN' },
                  { value: 'CHECKPOINT_PASO', label: 'CHECKPOINT_PASO' },
                  { value: 'PARADA_AUTORIZADA', label: 'PARADA_AUTORIZADA' },
                  { value: 'CARGA_COMBUSTIBLE', label: 'CARGA_COMBUSTIBLE' },
                  { value: 'LLEGADA_DESTINO', label: 'LLEGADA_DESTINO' },
                  { value: 'ENTREGA_CONCLUIDA', label: 'ENTREGA_CONCLUIDA' },
                ]}
              />
            </div>

            <VortexInput
              label="Punto de Control / Checkpoint"
              value={logForm.checkpointName}
              onChange={(val) => setLogForm((prev) => ({ ...prev, checkpointName: val }))}
              placeholder={t('Ej. Caseta Tepotzotlán / Parador San Pedro')}
              required
            />

            <div className="grid grid-cols-3 gap-3">
              <VortexInput
                label="Odómetro (KM)"
                type="number"
                value={logForm.odometerKm.toString()}
                onChange={(val) =>
                  setLogForm((prev) => ({ ...prev, odometerKm: parseFloat(val) || 0 }))
                }
              />
              <VortexInput
                label="Velocidad (KM/H)"
                type="number"
                value={logForm.speedKmh.toString()}
                onChange={(val) =>
                  setLogForm((prev) => ({ ...prev, speedKmh: parseFloat(val) || 0 }))
                }
              />
              <VortexInput
                label="Combustible (%)"
                type="number"
                min={0}
                max={100}
                value={logForm.fuelLevelPercent.toString()}
                onChange={(val) =>
                  setLogForm((prev) => ({ ...prev, fuelLevelPercent: parseFloat(val) || 0 }))
                }
              />
            </div>

            <VortexTextarea
              label={t('Observaciones')}
              value={logForm.comments}
              onChange={(val) => setLogForm((prev) => ({ ...prev, comments: val }))}
              placeholder={t('Detalles sobre el evento...')}
            />

            <div className="flex justify-end gap-2 pt-2">
              <VortexButton variant="ghost" type="button" onClick={onCloseLogModal}>
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton variant="primary" type="submit">
                Registrar en Bitácora
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}

      {showReShipmentModal && (
        <VortexModal
          isOpen={showReShipmentModal}
          onClose={onCloseReShipmentModal}
          title="Programar Reembarque / Transbordo de Carga"
        >
          <form onSubmit={onSubmitReShipment} className="space-y-4">
            <div className="grid grid-cols-2 gap-4">
              <VortexInput
                label="Folio de Reembarque"
                value={reShipmentForm.folio}
                onChange={(val) => setReShipmentForm((prev) => ({ ...prev, folio: val }))}
                placeholder="REEMB-2026-001"
                required
              />
              <VortexInput
                label="Viaje Origen"
                value={reShipmentForm.originalTripFolio}
                onChange={(val) => setReShipmentForm((prev) => ({ ...prev, originalTripFolio: val }))}
                placeholder="VIAJE-2026-XXXX"
                required
              />
            </div>

            <div className="grid grid-cols-2 gap-4">
              <VortexInput
                label="Unidad Emisora (Falla)"
                value={reShipmentForm.originUnitCode}
                onChange={(val) => setReShipmentForm((prev) => ({ ...prev, originUnitCode: val }))}
                placeholder="T-100"
                required
              />
              <VortexInput
                label="Unidad Receptora (Respaldo)"
                value={reShipmentForm.targetUnitCode}
                onChange={(val) => setReShipmentForm((prev) => ({ ...prev, targetUnitCode: val }))}
                placeholder="T-200"
                required
              />
            </div>

            <div className="grid grid-cols-2 gap-4">
              <VortexInput
                label="Terminal / Patio de Transbordo"
                value={reShipmentForm.transferTerminal}
                onChange={(val) => setReShipmentForm((prev) => ({ ...prev, transferTerminal: val }))}
                placeholder="Patio Querétaro Km 18"
                required
              />
              <VortexSelect
                label="Motivo de Transbordo"
                value={reShipmentForm.transferReason}
                onChange={(val) => setReShipmentForm((prev) => ({ ...prev, transferReason: val }))}
                options={[
                  { value: 'FALLA_MECANICA', label: 'FALLA_MECANICA' },
                  { value: 'SINIESTRO_COLISION', label: 'SINIESTRO_COLISION' },
                  { value: 'CAMBIO_OPERADOR_VENCIMIENTO', label: 'CAMBIO_OPERADOR_VENCIMIENTO' },
                  { value: 'OPTIMIZACION_LOGISTICA', label: 'OPTIMIZACION_LOGISTICA' },
                  { value: 'RELEVO_CRUCE_FRONTERIZO', label: 'RELEVO_CRUCE_FRONTERIZO' },
                ]}
              />
            </div>

            <div className="grid grid-cols-2 gap-4">
              <VortexInput
                label="Tarimas / Pallets"
                type="number"
                value={reShipmentForm.transferredPalletsCount.toString()}
                onChange={(val) =>
                  setReShipmentForm((prev) => ({
                    ...prev,
                    transferredPalletsCount: parseInt(val, 10) || 0,
                  }))
                }
              />
              <VortexInput
                label="Peso Transferido (Tons)"
                type="number"
                step="0.1"
                value={reShipmentForm.transferredWeightTons.toString()}
                onChange={(val) =>
                  setReShipmentForm((prev) => ({
                    ...prev,
                    transferredWeightTons: parseFloat(val) || 0,
                  }))
                }
              />
            </div>

            <div className="flex justify-end gap-2 pt-2">
              <VortexButton variant="ghost" type="button" onClick={onCloseReShipmentModal}>
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton variant="primary" type="submit">
                Autorizar Reembarque
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}

      {showCompleteModal && (
        <VortexModal
          isOpen={showCompleteModal}
          onClose={onCloseCompleteModal}
          title={`Completar Transbordo: ${selectedReShipment?.folio}`}
        >
          <form onSubmit={onSubmitComplete} className="space-y-4">
            <VortexInput
              label="Nuevo Folio de Viaje Generado"
              value={completeForm.newTripFolio}
              onChange={(val) => setCompleteForm((prev) => ({ ...prev, newTripFolio: val }))}
              required
            />

            <VortexTextarea
              label="Notas y Verificación de Sellos"
              value={completeForm.completedByNotes}
              onChange={(val) => setCompleteForm((prev) => ({ ...prev, completedByNotes: val }))}
              placeholder={t('Detalle de verificación de sellos fiscales y traspaso de carga...')}
              required
            />

            <div className="flex justify-end gap-2 pt-2">
              <VortexButton variant="ghost" type="button" onClick={onCloseCompleteModal}>
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton variant="primary" type="submit">
                Concluir Reembarque
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}
    </>
  );
};
