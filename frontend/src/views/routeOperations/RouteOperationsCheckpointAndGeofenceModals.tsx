import React from 'react';
import {
  VortexModal,
  VortexInput,
  VortexSelect,
  VortexCheckbox,
  VortexButton,
 useVortexI18n, } from '../../components/vortex';
import {
  CreateRouteCheckpointRequest,
  CreateRouteGeofenceRequest,
} from '../../types/modular-engine';

export interface RouteOperationsCheckpointAndGeofenceModalsProps {
  showCheckpointModal: boolean;
  setShowCheckpointModal: (open: boolean) => void;
  newCheckpointForm: CreateRouteCheckpointRequest;
  setNewCheckpointForm: React.Dispatch<React.SetStateAction<CreateRouteCheckpointRequest>>;
  onAddCheckpoint: (e: React.FormEvent) => void;

  showGeofenceModal: boolean;
  setShowGeofenceModal: (open: boolean) => void;
  newGeofenceForm: CreateRouteGeofenceRequest;
  setNewGeofenceForm: React.Dispatch<React.SetStateAction<CreateRouteGeofenceRequest>>;
  onAddGeofence: (e: React.FormEvent) => void;

  loading: boolean;
}

export const RouteOperationsCheckpointAndGeofenceModals: React.FC<RouteOperationsCheckpointAndGeofenceModalsProps> = ({
  showCheckpointModal,
  setShowCheckpointModal,
  newCheckpointForm,
  setNewCheckpointForm,
  onAddCheckpoint,
  showGeofenceModal,
  setShowGeofenceModal,
  newGeofenceForm,
  setNewGeofenceForm,
  onAddGeofence,
  loading,
}) => {
  const { t } = useVortexI18n();
  const checkpointTypeOptions = [
    { value: 'TollPlaza', label: 'Caseta de Peaje' },
    { value: 'AuthorizedRestStop', label: 'Paradero Autorizado' },
    { value: 'SctInspectionPoint', label: 'Inspección SCT' },
    { value: 'MilitaryPoliceCheck', label: 'Retén Militar/Guardia' },
  ];

  const geofenceTypeOptions = [
    { value: 'CorridorBuffer', label: 'Buffer Corredor Seguro' },
    { value: 'AuthorizedRestArea', label: 'Área de Descanso Autorizada' },
    { value: 'HighRiskZone', label: 'Zona de Riesgo Crítico' },
    { value: 'TollPlazaArea', label: 'Zona Caseta de Cobro' },
  ];

  const actionOnDeviationOptions = [
    { value: 'LogWarning', label: 'Registrar Advertencia' },
    { value: 'AlertDispatcher', label: 'Alerta Prioritaria a Torre de Control' },
    { value: 'CriticalClientNotice', label: 'Notificación Inmediata a Cliente' },
    { value: 'SafeEngineImmobilization', label: 'Protocolo Inmovilización Segura de Motor' },
  ];

  return (
    <>
      {showCheckpointModal && (
        <VortexModal
          isOpen={showCheckpointModal}
          onClose={() => setShowCheckpointModal(false)}
          title={t('Agregar Checkpoint o Paradero')}
          maxWidthClass="max-w-lg"
        >
          <form onSubmit={onAddCheckpoint} className="space-y-4 text-xs">
            <div className="grid grid-cols-2 gap-4">
              <div>
                <label className="block text-[var(--vtx-textSecondary)] font-medium mb-1">Código *</label>
                <VortexInput
                  required
                  value={newCheckpointForm.checkpointCode}
                  onChange={(val) => setNewCheckpointForm({ ...newCheckpointForm, checkpointCode: val })}
                />
              </div>
              <div>
                <label className="block text-[var(--vtx-textSecondary)] font-medium mb-1">Tipo *</label>
                <VortexSelect
                  value={newCheckpointForm.checkpointType}
                  onChange={(val) => setNewCheckpointForm({ ...newCheckpointForm, checkpointType: val })}
                  options={checkpointTypeOptions}
                />
              </div>
            </div>

            <div>
              <label className="block text-[var(--vtx-textSecondary)] font-medium mb-1">Nombre Descriptivo *</label>
              <VortexInput
                required
                value={newCheckpointForm.name}
                onChange={(val) => setNewCheckpointForm({ ...newCheckpointForm, name: val })}
              />
            </div>

            <div className="grid grid-cols-2 gap-4">
              <div>
                <label className="block text-[var(--vtx-textSecondary)] font-medium mb-1">Latitud *</label>
                <VortexInput
                  type="number"
                  step="0.0001"
                  required
                  value={String(newCheckpointForm.latitude)}
                  onChange={(val) => setNewCheckpointForm({ ...newCheckpointForm, latitude: parseFloat(val) || 0 })}
                />
              </div>
              <div>
                <label className="block text-[var(--vtx-textSecondary)] font-medium mb-1">Longitud *</label>
                <VortexInput
                  type="number"
                  step="0.0001"
                  required
                  value={String(newCheckpointForm.longitude)}
                  onChange={(val) => setNewCheckpointForm({ ...newCheckpointForm, longitude: parseFloat(val) || 0 })}
                />
              </div>
            </div>

            <div className="grid grid-cols-2 gap-2 pt-2">
              <VortexCheckbox
                label="Guardia Armada"
                checked={newCheckpointForm.hasArmedSecurityGuard}
                onChange={(checked) => setNewCheckpointForm({ ...newCheckpointForm, hasArmedSecurityGuard: checked })}
              />
              <VortexCheckbox
                label="CCTV 24/7"
                checked={newCheckpointForm.hasCctvSurveillance}
                onChange={(checked) => setNewCheckpointForm({ ...newCheckpointForm, hasCctvSurveillance: checked })}
              />
              <VortexCheckbox
                label="Estacionamiento Seguro"
                checked={newCheckpointForm.hasSafeParking}
                onChange={(checked) => setNewCheckpointForm({ ...newCheckpointForm, hasSafeParking: checked })}
              />
              <VortexCheckbox
                label="Estación Diésel"
                checked={newCheckpointForm.hasFuelStation}
                onChange={(checked) => setNewCheckpointForm({ ...newCheckpointForm, hasFuelStation: checked })}
              />
            </div>

            <div className="flex justify-end gap-3 pt-4 border-t border-[var(--vtx-borderDefault)]">
              <VortexButton
                variant="ghost"
                type="button"
                onClick={() => setShowCheckpointModal(false)}
              >
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton
                type="submit"
                variant="primary"
                loading={loading} disabled={loading}
              >
                Agregar Checkpoint
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}

      {showGeofenceModal && (
        <VortexModal
          isOpen={showGeofenceModal}
          onClose={() => setShowGeofenceModal(false)}
          title={t('Configurar Geocerca Satelital')}
          maxWidthClass="max-w-lg"
        >
          <form onSubmit={onAddGeofence} className="space-y-4 text-xs">
            <div className="grid grid-cols-2 gap-4">
              <div>
                <label className="block text-[var(--vtx-textSecondary)] font-medium mb-1">Código Geocerca *</label>
                <VortexInput
                  required
                  value={newGeofenceForm.geofenceCode}
                  onChange={(val) => setNewGeofenceForm({ ...newGeofenceForm, geofenceCode: val })}
                />
              </div>
              <div>
                <label className="block text-[var(--vtx-textSecondary)] font-medium mb-1">Tipo *</label>
                <VortexSelect
                  value={newGeofenceForm.geofenceType}
                  onChange={(val) => setNewGeofenceForm({ ...newGeofenceForm, geofenceType: val })}
                  options={geofenceTypeOptions}
                />
              </div>
            </div>

            <div>
              <label className="block text-[var(--vtx-textSecondary)] font-medium mb-1">Nombre *</label>
              <VortexInput
                required
                value={newGeofenceForm.name}
                onChange={(val) => setNewGeofenceForm({ ...newGeofenceForm, name: val })}
              />
            </div>

            <div className="grid grid-cols-2 gap-4">
              <div>
                <label className="block text-[var(--vtx-textSecondary)] font-medium mb-1">Radio (Metros) *</label>
                <VortexInput
                  type="number"
                  required
                  value={String(newGeofenceForm.radiusMeters)}
                  onChange={(val) => setNewGeofenceForm({ ...newGeofenceForm, radiusMeters: parseInt(val) || 500 })}
                />
              </div>
              <div>
                <label className="block text-[var(--vtx-textSecondary)] font-medium mb-1">Desviación Máx (m) *</label>
                <VortexInput
                  type="number"
                  required
                  value={String(newGeofenceForm.maxAllowedDeviationMeters)}
                  onChange={(val) => setNewGeofenceForm({ ...newGeofenceForm, maxAllowedDeviationMeters: parseInt(val) || 300 })}
                />
              </div>
            </div>

            <div>
              <label className="block text-[var(--vtx-textSecondary)] font-medium mb-1">Acción ante Desviación *</label>
              <VortexSelect
                value={newGeofenceForm.actionOnDeviation}
                onChange={(val) => setNewGeofenceForm({ ...newGeofenceForm, actionOnDeviation: val })}
                options={actionOnDeviationOptions}
              />
            </div>

            <div className="flex justify-end gap-3 pt-4 border-t border-[var(--vtx-borderDefault)]">
              <VortexButton
                variant="ghost"
                type="button"
                onClick={() => setShowGeofenceModal(false)}
              >
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton
                type="submit"
                variant="primary"
                loading={loading} disabled={loading}
              >
                Guardar Geocerca
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}
    </>
  );
};
