import React from 'react';
import {
  VortexModal,
  VortexInput,
  VortexSelect,
  VortexCheckbox,
  VortexButton, useVortexI18n,
} from '../../components/vortex';
import {
  GeographicLocalityDto,
  CreateOrUpdateGeographicLocalityPayload,
} from '../../types/modular-engine';

export interface RouteHighwayLocalityModalProps {
  isOpen: boolean;
  onClose: () => void;
  editingLocality: GeographicLocalityDto | null;
  localityForm: CreateOrUpdateGeographicLocalityPayload;
  setLocalityForm: React.Dispatch<React.SetStateAction<CreateOrUpdateGeographicLocalityPayload>>;
  onSubmit: (e: React.FormEvent) => void;
}

export const RouteHighwayLocalityModal: React.FC<RouteHighwayLocalityModalProps> = ({
  isOpen,
  onClose,
  editingLocality,
  localityForm,
  setLocalityForm,
  onSubmit,
}) => {
  const { t } = useVortexI18n();
  if (!isOpen) return null;

  return (
    <VortexModal
      isOpen={isOpen}
      onClose={onClose}
      title={editingLocality ? 'Editar Localidad / Hub' : 'Nueva Localidad Georreferenciada'}
    >
      <form onSubmit={onSubmit} className="space-y-4">
        <div className="grid grid-cols-1 sm:grid-cols-2 gap-4">
          <VortexInput
            label="Código de Localidad *"
            type="text"
            required
            value={localityForm.localityCode}
            onChange={(val) => setLocalityForm({ ...localityForm, localityCode: val })}
          />
          <VortexInput
            label="Nombre de Localidad / Hub *"
            type="text"
            required
            value={localityForm.name}
            onChange={(val) => setLocalityForm({ ...localityForm, name: val })}
          />
        </div>

        <div className="grid grid-cols-1 sm:grid-cols-3 gap-4">
          <VortexInput
            label="Estado *"
            type="text"
            required
            value={localityForm.state}
            onChange={(val) => setLocalityForm({ ...localityForm, state: val })}
          />
          <VortexInput
            label="Municipio *"
            type="text"
            required
            value={localityForm.municipality}
            onChange={(val) => setLocalityForm({ ...localityForm, municipality: val })}
          />
          <VortexInput
            label="Código Postal *"
            type="text"
            required
            value={localityForm.postalCode}
            onChange={(val) => setLocalityForm({ ...localityForm, postalCode: val })}
          />
        </div>

        <div className="grid grid-cols-1 sm:grid-cols-3 gap-4">
          <VortexInput
            label="Latitud *"
            type="number"
            step="0.0001"
            required
            value={String(localityForm.latitude)}
            onChange={(val) => setLocalityForm({ ...localityForm, latitude: Number(val) })}
          />
          <VortexInput
            label="Longitud *"
            type="number"
            step="0.0001"
            required
            value={String(localityForm.longitude)}
            onChange={(val) => setLocalityForm({ ...localityForm, longitude: Number(val) })}
          />
          <VortexSelect
            label="Tipo de Hub *"
            value={localityForm.hubType}
            onChange={(val) => setLocalityForm({ ...localityForm, hubType: val })}
            options={[
              { value: 'TERMINAL', label: 'TERMINAL' },
              { value: 'PATIO', label: 'PATIO' },
              { value: 'CEDIS_CLIENTE', label: 'CEDIS_CLIENTE' },
              { value: 'GARITA_ADUANAL', label: 'GARITA_ADUANAL' },
              { value: 'CASETA_PEAJE', label: 'CASETA_PEAJE' },
            ]}
          />
        </div>

        <div className="p-3 bg-[var(--vtx-bgElevated)] rounded-lg border border-[var(--vtx-borderDefault)] space-y-3">
          <VortexCheckbox
            label="Habilitar Geocerca Operativa Automática"
            checked={localityForm.hasOperatingGeofence}
            onChange={(checked) => setLocalityForm({ ...localityForm, hasOperatingGeofence: checked })}
          />

          {localityForm.hasOperatingGeofence && (
            <div className="max-w-xs">
              <VortexInput
                label="Radio de Geocerca (metros)"
                type="number"
                step="50"
                value={String(localityForm.geofenceRadiusMeters || 500)}
                onChange={(val) => setLocalityForm({ ...localityForm, geofenceRadiusMeters: Number(val) })}
              />
            </div>
          )}
        </div>

        <div className="flex justify-end gap-2 pt-4 border-t border-[var(--vtx-borderDefault)]">
          <VortexButton variant="ghost" onClick={onClose}>
            
            {t('Cancelar')}
          </VortexButton>
          <VortexButton variant="primary" type="submit">
            Guardar Localidad
          </VortexButton>
        </div>
      </form>
    </VortexModal>
  );
};
