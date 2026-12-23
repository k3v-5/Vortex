import React from 'react';
import { AlertTriangle, CheckCircle2, Radio } from 'lucide-react';
import {
  VortexModal,
  VortexInput,
  VortexSelect,
  VortexTextarea,
  VortexCheckbox,
  VortexButton,
 useVortexI18n, } from '../../components/vortex';
import {
  TripTrackingControlMasterDto,
  TripTrackingIncidentLogDto,
  ReportTrackingIncidentRequest,
  ResolveTrackingIncidentRequest,
  IngestGpsPingRequest,
  CloseTripTrackingRequest,
} from '../../types/modular-engine';

export interface TripTrackingActionModalsProps {
  selectedTrip: TripTrackingControlMasterDto | null;
  selectedIncident: TripTrackingIncidentLogDto | null;
  loading: boolean;

  showIncidentModal: boolean;
  onCloseIncidentModal: () => void;
  incidentForm: ReportTrackingIncidentRequest;
  setIncidentForm: React.Dispatch<React.SetStateAction<ReportTrackingIncidentRequest>>;
  onSubmitIncident: (e: React.FormEvent) => void;

  showResolveModal: boolean;
  onCloseResolveModal: () => void;
  resolveForm: ResolveTrackingIncidentRequest;
  setResolveForm: React.Dispatch<React.SetStateAction<ResolveTrackingIncidentRequest>>;
  onSubmitResolve: (e: React.FormEvent) => void;

  showPingModal: boolean;
  onClosePingModal: () => void;
  pingForm: IngestGpsPingRequest;
  setPingForm: React.Dispatch<React.SetStateAction<IngestGpsPingRequest>>;
  onSubmitPing: (e: React.FormEvent) => void;

  showCloseModal: boolean;
  onCloseCloseModal: () => void;
  closeForm: CloseTripTrackingRequest;
  setCloseForm: React.Dispatch<React.SetStateAction<CloseTripTrackingRequest>>;
  onSubmitClose: (e: React.FormEvent) => void;
}

export const TripTrackingActionModals: React.FC<TripTrackingActionModalsProps> = ({
  selectedTrip,
  selectedIncident,
  loading,
  showIncidentModal,
  onCloseIncidentModal,
  incidentForm,
  setIncidentForm,
  onSubmitIncident,
  showResolveModal,
  onCloseResolveModal,
  resolveForm,
  setResolveForm,
  onSubmitResolve,
  showPingModal,
  onClosePingModal,
  pingForm,
  setPingForm,
  onSubmitPing,
  showCloseModal,
  onCloseCloseModal,
  closeForm,
  setCloseForm,
  onSubmitClose,
}) => {
  const { t } = useVortexI18n();
  return (
    <>
      {showIncidentModal && selectedTrip && (
        <VortexModal
          isOpen={showIncidentModal}
          onClose={onCloseIncidentModal}
          title={
            <div className="flex items-center gap-2">
              <AlertTriangle className="w-5 h-5 text-[var(--vtx-semanticCritText)]" />
              <span>Reportar Incidente en Ruta ({selectedTrip.folio})</span>
            </div>
          }
          maxWidthClass="max-w-lg"
        >
          <form onSubmit={onSubmitIncident} className="space-y-4 mt-4 text-xs">
            <div>
              <label className="block text-xs font-medium opacity-80 mb-1">Tipo de Incidente</label>
              <VortexSelect
                value={incidentForm.incidentType}
                onChange={(v) =>
                  setIncidentForm((prev) => ({ ...prev, incidentType: v as any }))
                }
                options={[
                  { value: 'RetrasoCargaDescarga', label: 'Retraso en Carga o Descarga' },
                  { value: 'FallaMecanicaTracto', label: 'Falla Mecánica de Tractocamión' },
                  { value: 'PonchaduraNeumatico', label: 'Ponchadura de Neumático' },
                  { value: 'RetenCarreteroPolicial', label: 'Retén Carretero / Policial' },
                  { value: 'ClimaAdversoOBloqueo', label: 'Clima Adverso o Bloqueo Carretero' },
                  { value: 'DesvioRutaNoAutorizado', label: 'Desvío de Ruta No Autorizado' },
                  { value: 'PernoctaEnParadero', label: 'Pernocta en Paradero Autorizado' },
                  { value: 'BotonPanicoActivado', label: '¡Botón de Pánico Activado!' },
                  { value: 'AccidenteSiniestroVial', label: 'Accidente o Siniestro Vial' },
                ]}
              />
            </div>

            <div>
              <label className="block text-xs font-medium opacity-80 mb-1">{t('Severidad')}</label>
              <VortexSelect
                value={incidentForm.severity}
                onChange={(v) =>
                  setIncidentForm((prev) => ({ ...prev, severity: v as any }))
                }
                options={[
                  { value: 'Baja', label: 'Baja' },
                  { value: 'Media', label: 'Media' },
                  { value: 'Alta', label: 'Alta' },
                  { value: 'Critica', label: 'Crítica (Activa Alerta Roja)' },
                ]}
              />
            </div>

            <div>
              <label className="block text-xs font-medium opacity-80 mb-1">Detalle del Evento</label>
              <VortexTextarea
                rows={3}
                required
                value={incidentForm.description}
                onChange={(v) => setIncidentForm((prev) => ({ ...prev, description: v }))}
                placeholder={t('Describa la situación, kilometraje o motivo del evento...')}
              />
            </div>

            <div>
              <label className="block text-xs font-medium opacity-80 mb-1">Ubicación / Referencia</label>
              <VortexInput
                value={incidentForm.locationName}
                onChange={(v) => setIncidentForm((prev) => ({ ...prev, locationName: v }))}
              />
            </div>

            <div className="flex justify-end gap-3 pt-4 border-t border-[var(--vtx-borderStrong)]">
              <VortexButton
                type="button"
                variant="secondary"
                onClick={onCloseIncidentModal}
              >
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton
                type="submit"
                variant="danger"
                loading={loading} disabled={loading}
              >
                Registrar Alerta
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}

      {showResolveModal && selectedIncident && (
        <VortexModal
          isOpen={showResolveModal}
          onClose={onCloseResolveModal}
          title={
            <div className="flex items-center gap-2">
              <CheckCircle2 className="w-5 h-5 text-[var(--vtx-semanticOkText)]" />
              <span>Resolver Incidente #{selectedIncident.id}</span>
            </div>
          }
          maxWidthClass="max-w-lg"
        >
          <form onSubmit={onSubmitResolve} className="space-y-4 mt-4 text-xs">
            <p className="text-[var(--vtx-textSecondary)] bg-[var(--vtx-bgSurface)] p-3 rounded border border-[var(--vtx-borderStrong)]">
              <strong>Incidente:</strong> {selectedIncident.description}
            </p>

            <div>
              <label className="block text-xs font-medium opacity-80 mb-1">
                Notas de Solución y Dictamen Oficial
              </label>
              <VortexTextarea
                rows={3}
                required
                value={resolveForm.resolutionNotes}
                onChange={(v) => setResolveForm((prev) => ({ ...prev, resolutionNotes: v }))}
                placeholder={t('Detalle de confirmación telefónica, asistencia vial o resolución del evento...')}
              />
            </div>

            <div>
              <label className="block text-xs font-medium opacity-80 mb-1">Supervisor que Resuelve</label>
              <VortexInput
                required
                value={resolveForm.resolvedByUsername}
                onChange={(v) => setResolveForm((prev) => ({ ...prev, resolvedByUsername: v }))}
              />
            </div>

            <div className="flex justify-end gap-3 pt-4 border-t border-[var(--vtx-borderStrong)]">
              <VortexButton
                type="button"
                variant="secondary"
                onClick={onCloseResolveModal}
              >
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton
                type="submit"
                variant="success"
                loading={loading} disabled={loading}
              >
                Dictaminar y Desactivar Alerta
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}

      {showPingModal && selectedTrip && (
        <VortexModal
          isOpen={showPingModal}
          onClose={onClosePingModal}
          title={
            <div className="flex items-center gap-2">
              <Radio className="w-5 h-5 text-[var(--vtx-semanticCryoText)] animate-pulse" />
              <span>Ingesta Telemática de Ping GPS Satelital</span>
            </div>
          }
          maxWidthClass="max-w-lg"
        >
          <form onSubmit={onSubmitPing} className="space-y-4 mt-4 text-xs">
            <div className="grid grid-cols-2 gap-3">
              <div>
                <label className="block text-xs font-medium opacity-80 mb-1">Velocidad (km/h)</label>
                <VortexInput
                  type="number"
                  step="0.5"
                  required
                  value={String(pingForm.speedKph)}
                  onChange={(v) =>
                    setPingForm((prev) => ({ ...prev, speedKph: Number(v) }))
                  }
                />
              </div>
              <div>
                <label className="block text-xs font-medium opacity-80 mb-1">Nivel Combustible (%)</label>
                <VortexInput
                  type="number"
                  step="0.5"
                  required
                  value={String(pingForm.fuelLevelPercentage)}
                  onChange={(v) =>
                    setPingForm((prev) => ({ ...prev, fuelLevelPercentage: Number(v) }))
                  }
                />
              </div>
            </div>

            <div>
              <label className="block text-xs font-medium opacity-80 mb-1">
                Geocodificación / Dirección Inversa
              </label>
              <VortexInput
                value={pingForm.addressReverseGeocoded}
                onChange={(v) =>
                  setPingForm((prev) => ({ ...prev, addressReverseGeocoded: v }))
                }
              />
            </div>

            <div className="p-3 bg-[var(--vtx-semanticCritBg)] border border-[var(--vtx-semanticCritBorder)] rounded-lg">
              <VortexCheckbox
                checked={pingForm.panicButtonPressed}
                onChange={(checked) =>
                  setPingForm((prev) => ({ ...prev, panicButtonPressed: checked }))
                }
                label="Simular Activación de Botón de Pánico Físico"
              />
            </div>

            <div className="flex justify-end gap-3 pt-4 border-t border-[var(--vtx-borderStrong)]">
              <VortexButton
                type="button"
                variant="secondary"
                onClick={onClosePingModal}
              >
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton
                type="submit"
                variant="cryo"
                loading={loading} disabled={loading}
              >
                Enviar Ping Telemático
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}

      {showCloseModal && selectedTrip && (
        <VortexModal
          isOpen={showCloseModal}
          onClose={onCloseCloseModal}
          title={
            <div className="flex items-center gap-2">
              <CheckCircle2 className="w-5 h-5 text-[var(--vtx-semanticOkText)]" />
              <span>Cierre Oficial y Conclusión de Viaje</span>
            </div>
          }
          maxWidthClass="max-w-lg"
        >
          <form onSubmit={onSubmitClose} className="space-y-4 mt-4 text-xs">
            <div className="bg-[var(--vtx-bgSurface)] p-3 rounded border border-[var(--vtx-borderStrong)] space-y-1">
              <p>
                <strong>{t('Folio:')}</strong> {selectedTrip.folio}
              </p>
              <p>
                <strong>{t('Operador:')}</strong> {selectedTrip.employeeFullName}
              </p>
              <p>
                <strong>{t('Ruta:')}</strong> {selectedTrip.originCity} → {selectedTrip.destinationCity}
              </p>
            </div>

            <div>
              <label className="block text-xs font-medium opacity-80 mb-1">
                Firma Controlador de Monitoreo
              </label>
              <VortexInput
                required
                value={closeForm.firstControllerSignature}
                onChange={(v) =>
                  setCloseForm((prev) => ({ ...prev, firstControllerSignature: v }))
                }
              />
            </div>

            <div>
              <label className="block text-xs font-medium opacity-80 mb-1">
                Firma Supervisor de Tráfico
              </label>
              <VortexInput
                value={closeForm.secondSupervisorSignature || ''}
                onChange={(v) =>
                  setCloseForm((prev) => ({ ...prev, secondSupervisorSignature: v }))
                }
                placeholder={t('Firma del supervisor de tráfico')}
              />
            </div>

            <div>
              <label className="block text-xs font-medium opacity-80 mb-1">
                Notas de Cierre de Viaje
              </label>
              <VortexTextarea
                rows={2}
                value={closeForm.closureNotes}
                onChange={(v) => setCloseForm((prev) => ({ ...prev, closureNotes: v }))}
              />
            </div>

            <div className="flex justify-end gap-3 pt-4 border-t border-[var(--vtx-borderStrong)]">
              <VortexButton
                type="button"
                variant="secondary"
                onClick={onCloseCloseModal}
              >
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton
                type="submit"
                variant="success"
                loading={loading} disabled={loading}
              >
                Concluir Viaje y Generar Folio de Control
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}
    </>
  );
};
