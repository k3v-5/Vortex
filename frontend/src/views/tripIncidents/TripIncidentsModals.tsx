import React from 'react';
import { VortexModal, VortexButton, VortexInput, VortexSelect, VortexTextarea, useVortexI18n } from '../../components/vortex';
import type {
  TripOperationalIncidentDto,
  CreateTripOperationalIncidentDto,
  UpdateTripOperationalIncidentStatusDto,
  ResolveTripOperationalIncidentDto,
} from '../../types/modular-engine';

export interface TripIncidentsModalsProps {
  showCreateIncidentModal: boolean;
  setShowCreateIncidentModal: (open: boolean) => void;
  incidentForm: CreateTripOperationalIncidentDto;
  setIncidentForm: React.Dispatch<React.SetStateAction<CreateTripOperationalIncidentDto>>;
  handleCreateIncident: (e: React.FormEvent) => Promise<void>;

  showStatusModal: boolean;
  setShowStatusModal: (open: boolean) => void;
  selectedIncident: TripOperationalIncidentDto | null;
  statusForm: UpdateTripOperationalIncidentStatusDto;
  setStatusForm: React.Dispatch<React.SetStateAction<UpdateTripOperationalIncidentStatusDto>>;
  handleUpdateStatus: (e: React.FormEvent) => Promise<void>;

  showResolveModal: boolean;
  setShowResolveModal: (open: boolean) => void;
  resolveForm: ResolveTripOperationalIncidentDto;
  setResolveForm: React.Dispatch<React.SetStateAction<ResolveTripOperationalIncidentDto>>;
  handleResolveIncident: (e: React.FormEvent) => Promise<void>;
}

export const TripIncidentsModals: React.FC<TripIncidentsModalsProps> = (props) => {
  const { t } = useVortexI18n();
  const {
    showCreateIncidentModal,
    setShowCreateIncidentModal,
    incidentForm,
    setIncidentForm,
    handleCreateIncident,

    showStatusModal,
    setShowStatusModal,
    selectedIncident,
    statusForm,
    setStatusForm,
    handleUpdateStatus,

    showResolveModal,
    setShowResolveModal,
    resolveForm,
    setResolveForm,
    handleResolveIncident,
  } = props;

  return (
    <>
      {showCreateIncidentModal && (
        <VortexModal
          isOpen={true}
          onClose={() => setShowCreateIncidentModal(false)}
          title="Registrar Incidencia Operativa en Ruta"
          maxWidthClass="max-w-2xl"
        >
          <form onSubmit={handleCreateIncident} className="p-6 space-y-4 max-h-[80vh] overflow-y-auto">
            <div className="grid grid-cols-1 md:grid-cols-2 gap-4">
              <VortexInput
                label="Folio Orden / Viaje"
                required
                value={incidentForm.assignmentOrderFolio}
                onChange={(val) => setIncidentForm({ ...incidentForm, assignmentOrderFolio: val })}
              />

              <VortexInput
                label="Unidad / Económico"
                required
                value={incidentForm.unitEconomicNumber}
                onChange={(val) => setIncidentForm({ ...incidentForm, unitEconomicNumber: val })}
              />

              <VortexInput
                label="Remolque (Opcional)"
                value={incidentForm.trailerEconomicNumber ?? ''}
                onChange={(val) => setIncidentForm({ ...incidentForm, trailerEconomicNumber: val })}
              />

              <VortexInput
                label="Operador / Conductor"
                required
                value={incidentForm.operatorFullName}
                onChange={(val) => setIncidentForm({ ...incidentForm, operatorFullName: val })}
              />

              <VortexInput
                label="Cliente / Receptor"
                required
                value={incidentForm.customerName}
                onChange={(val) => setIncidentForm({ ...incidentForm, customerName: val })}
              />

              <VortexSelect
                label={t('Tipo de Incidencia')}
                value={incidentForm.incidentTypeCode}
                onChange={(val) => setIncidentForm({ ...incidentForm, incidentTypeCode: val })}
                options={[
                  { value: 'MEC_PONCHADURA', label: 'MEC_PONCHADURA • Ponchadura de Neumático' },
                  { value: 'VIAL_BLOQUEO', label: 'VIAL_BLOQUEO • Bloqueo Carretero / Tráfico' },
                  { value: 'CLI_ANDEN_DEMORA', label: 'CLI_ANDEN_DEMORA • Demora en Andén Destino' },
                  { value: 'SEG_VIOLACION_SELLO', label: 'SEG_VIOLACION_SELLO • Alerta Seguridad Seguridad' },
                  { value: 'CLIM_NEVADA_CIERRE', label: 'CLIM_NEVADA_CIERRE • Cierre por Clima Severo' },
                ]}
              />

              <div className="md:col-span-2">
                <VortexInput
                  label="Ubicación / Tramo Carretero"
                  required
                  value={incidentForm.incidentLocation}
                  onChange={(val) => setIncidentForm({ ...incidentForm, incidentLocation: val })}
                />
              </div>

              <VortexInput
                label="Demora Estimada (Minutos)"
                type="number"
                min={0}
                required
                value={incidentForm.estimatedDelayMinutes}
                onChange={(val) => setIncidentForm({ ...incidentForm, estimatedDelayMinutes: Number(val) })}
              />

              <VortexInput
                label="Costo Proyectado (MXN)"
                type="number"
                min={0}
                step={0.01}
                required
                value={incidentForm.estimatedEconomicCost}
                onChange={(val) => setIncidentForm({ ...incidentForm, estimatedEconomicCost: Number(val) })}
              />

              <div className="md:col-span-2">
                <VortexTextarea
                  label="Descripción del Incidente"
                  rows={2}
                  required
                  value={incidentForm.description}
                  onChange={(val) => setIncidentForm({ ...incidentForm, description: val })}
                />
              </div>

              <div className="md:col-span-2">
                <VortexTextarea
                  label="Acción Inmediata Implementada"
                  rows={2}
                  required
                  value={incidentForm.immediateActionTaken}
                  onChange={(val) => setIncidentForm({ ...incidentForm, immediateActionTaken: val })}
                />
              </div>
            </div>

            <div className="pt-4 border-t border-[var(--vtx-borderStrong)] flex items-center justify-end gap-3">
              <VortexButton
                variant="secondary"
                onClick={() => setShowCreateIncidentModal(false)}
              >
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton
                variant="primary"
                type="submit"
              >
                Guardar Incidencia
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}

      {showStatusModal && selectedIncident && (
        <VortexModal
          isOpen={true}
          onClose={() => setShowStatusModal(false)}
          title={t('Actualizar Estatus de Incidencia')}
          maxWidthClass="max-w-md"
        >
          <form onSubmit={handleUpdateStatus} className="p-6 space-y-4">
            <div>
              <span className="text-xs text-[var(--vtx-textMuted)]">Folio Seleccionado:</span>
              <p className="font-mono font-bold text-[var(--vtx-textPrimary)]">{selectedIncident.incidentFolio}</p>
            </div>

            <VortexSelect
              label="Nuevo Estatus"
              value={statusForm.newStatus}
              onChange={(val) => setStatusForm({ ...statusForm, newStatus: val })}
              options={[
                { value: 'ABIERTA', label: 'ABIERTA' },
                { value: 'EN_INVESTIGACION', label: 'EN INVESTIGACIÓN' },
                { value: 'DICTAMINADA', label: 'DICTAMINADA' },
                { value: 'CONCILIADA_CLIENTE', label: 'CONCILIADA CLIENTE' },
                { value: 'CANCELADA', label: 'CANCELADA' },
              ]}
            />

            <VortexTextarea
              label="Bitácora / Notas de Seguimiento"
              rows={3}
              required
              value={statusForm.notes}
              onChange={(val) => setStatusForm({ ...statusForm, notes: val })}
              placeholder={t('Detalles del seguimiento operativo...')}
            />

            <div className="pt-4 border-t border-[var(--vtx-borderStrong)] flex items-center justify-end gap-3">
              <VortexButton
                variant="secondary"
                onClick={() => setShowStatusModal(false)}
              >
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton
                variant="primary"
                type="submit"
              >
                Actualizar Estatus
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}

      {showResolveModal && selectedIncident && (
        <VortexModal
          isOpen={true}
          onClose={() => setShowResolveModal(false)}
          title={t('Cierre y Resolución de Incidencia')}
          maxWidthClass="max-w-lg"
        >
          <form onSubmit={handleResolveIncident} className="p-6 space-y-4">
            <div>
              <span className="text-xs text-[var(--vtx-textMuted)]">Incidencia a cerrar:</span>
              <p className="font-mono font-bold text-[var(--vtx-textPrimary)]">
                {selectedIncident.incidentFolio} • {selectedIncident.assignmentOrderFolio}
              </p>
            </div>

            <VortexSelect
              label="Categoría de Causa Raíz"
              value={resolveForm.rootCauseCategory}
              onChange={(val) => setResolveForm({ ...resolveForm, rootCauseCategory: val })}
              options={[
                { value: 'EQUIPO_VEHICULAR', label: 'EQUIPO VEHICULAR • Falla o desgaste mecánico' },
                { value: 'CONDICION_VIAL', label: 'CONDICIÓN VIAL • Carretera, peaje o accidente terceros' },
                { value: 'RETRASO_CLIENTE', label: 'RETRASO CLIENTE • Demora en andén / patio receptor' },
                { value: 'CLIMA_FUERZA_MAYOR', label: 'CLIMA FUERZA MAYOR • Fenómeno meteorológico severo' },
                { value: 'ERROR_HUMANO', label: 'ERROR HUMANO • Desvío de ruta u omisión de protocolo' },
              ]}
            />

            <VortexTextarea
              label="Minuta Ejecutiva de Resolución"
              rows={4}
              required
              value={resolveForm.resolutionSummary}
              onChange={(val) => setResolveForm({ ...resolveForm, resolutionSummary: val })}
              placeholder={t('Explique las acciones finales de remediación y liberación de viaje...')}
            />

            <div className="pt-4 border-t border-[var(--vtx-borderStrong)] flex items-center justify-end gap-3">
              <VortexButton
                variant="secondary"
                onClick={() => setShowResolveModal(false)}
              >
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton
                variant="success"
                type="submit"
              >
                Confirmar Resolución
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}
    </>
  );
};
