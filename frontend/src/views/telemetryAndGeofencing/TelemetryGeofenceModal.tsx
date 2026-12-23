import React from 'react';
import {
  VortexModal,
  VortexButton,
  VortexInput,
  VortexSelect,
  VortexCheckbox,
} from '../../components/vortex';
import {
  CreateGeofencePayload,
  GEOFENCE_CATEGORIES,
} from './types';

interface TelemetryGeofenceModalProps {
  isOpen: boolean;
  loading: boolean;
  newGeofence: CreateGeofencePayload;
  setNewGeofence: (geo: CreateGeofencePayload) => void;
  onClose: () => void;
  onSubmit: (e: React.FormEvent) => void;
}

export const TelemetryGeofenceModal: React.FC<TelemetryGeofenceModalProps> = ({
  isOpen,
  loading,
  newGeofence,
  setNewGeofence,
  onClose,
  onSubmit,
}) => {
  if (!isOpen) return null;

  return (
    <VortexModal
      isOpen={true}
      onClose={onClose}
      title={<>Registrar New Geofence</>}
      maxWidthClass="max-w-lg"
    >
      <p className="text-xs text-[var(--vtx-textMuted)] mb-4">
        Define geographic center coordinates, operational radius, and speed compliance thresholds.
      </p>

      <form onSubmit={onSubmit} className="space-y-4">
        <div className="grid grid-cols-2 gap-3">
          <div>
            <label className="text-xs font-semibold text-[var(--vtx-textSecondary)]">Code</label>
            <VortexInput
              type="text"
              required
              placeholder="ej. GEO-GDL-01"
              value={newGeofence.geofenceCode}
              onChange={val => setNewGeofence({ ...newGeofence, geofenceCode: val })}
            />
          </div>

          <div>
            <label className="text-xs font-semibold text-[var(--vtx-textSecondary)]">Category</label>
            <VortexSelect
              value={newGeofence.category}
              onChange={val => setNewGeofence({ ...newGeofence, category: val })}
              options={GEOFENCE_CATEGORIES}
            />
          </div>
        </div>

        <div>
          <label className="text-xs font-semibold text-[var(--vtx-textSecondary)]">Descriptive Name</label>
          <VortexInput
            type="text"
            required
            placeholder="ej. Patio Guadalajara Periférico Sur"
            value={newGeofence.name}
            onChange={val => setNewGeofence({ ...newGeofence, name: val })}
          />
        </div>

        <div className="grid grid-cols-3 gap-3">
          <div>
            <label className="text-xs font-semibold text-[var(--vtx-textSecondary)]">Latitude</label>
            <VortexInput
              type="number"
              step="any"
              required
              value={newGeofence.centerLatitude.toString()}
              onChange={val => setNewGeofence({ ...newGeofence, centerLatitude: parseFloat(val) || 0 })}
            />
          </div>

          <div>
            <label className="text-xs font-semibold text-[var(--vtx-textSecondary)]">Longitude</label>
            <VortexInput
              type="number"
              step="any"
              required
              value={newGeofence.centerLongitude.toString()}
              onChange={val => setNewGeofence({ ...newGeofence, centerLongitude: parseFloat(val) || 0 })}
            />
          </div>

          <div>
            <label className="text-xs font-semibold text-[var(--vtx-textSecondary)]">Radius (m)</label>
            <VortexInput
              type="number"
              required
              value={newGeofence.radiusMeters.toString()}
              onChange={val => setNewGeofence({ ...newGeofence, radiusMeters: parseFloat(val) || 0 })}
            />
          </div>
        </div>

        <div>
          <label className="text-xs font-semibold text-[var(--vtx-textSecondary)]">Límite de Speed Máximo (km/h)</label>
          <VortexInput
            type="number"
            value={(newGeofence.speedLimitKmH ?? 20).toString()}
            onChange={val => setNewGeofence({ ...newGeofence, speedLimitKmH: parseFloat(val) || 0 })}
          />
        </div>

        <div className="flex items-center gap-6 pt-2">
          <VortexCheckbox
            label="Alert on Entry"
            checked={newGeofence.alertOnEntry}
            onChange={checked => setNewGeofence({ ...newGeofence, alertOnEntry: checked })}
          />

          <VortexCheckbox
            label="Alert on Exit"
            checked={newGeofence.alertOnExit}
            onChange={checked => setNewGeofence({ ...newGeofence, alertOnExit: checked })}
          />
        </div>

        <div className="flex justify-end gap-3 pt-4 border-t border-[var(--vtx-borderDefault)] border-[var(--vtx-borderStrong)]">
          <VortexButton
            type="button"
            variant="secondary"
            onClick={onClose}
          >
            Cancel
          </VortexButton>
          <VortexButton
            type="submit"
            variant="primary"
            loading={loading} disabled={loading}
          >
            Save Geofence
          </VortexButton>
        </div>
      </form>
    </VortexModal>
  );
};
